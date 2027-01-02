using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Core;

/// <summary>
/// Shared line and column policy for position-sensitive analyzers and formatting phases. The indentation surfaces on
/// both sides of the package — the RH5204 analyzer and the formatter's layout pass — have to agree on which token owns
/// a line before they can agree on where that line starts, so the ownership question is answered once here rather than
/// once per engine
/// </summary>
public static class SyntaxTokenPositionUtilities
{
    #region Methods

    /// <summary>
    /// Gets the 0-based line number of a token
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns>Line number</returns>
    public static int GetLine(SyntaxToken token)
    {
        return token.GetLocation().GetLineSpan().StartLinePosition.Line;
    }

    /// <summary>
    /// Gets the 0-based column of a token
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns>Column</returns>
    public static int GetColumn(SyntaxToken token)
    {
        return token.GetLocation().GetLineSpan().StartLinePosition.Character;
    }

    /// <summary>
    /// Determines whether a token is the <c>;</c> that ends an extern alias directive, a using directive, or the head of a
    /// file-scoped namespace, behind which the next extern alias directive, using directive, or file attribute list starts
    /// a line of its own (FMT-BREAK-064, RH5114-001, RH5119-001, SHARED-ATTR-031)
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns><see langword="true"/> if the token ends such an element; otherwise, <see langword="false"/></returns>
    public static bool EndsHeaderElement(SyntaxToken token)
    {
        return token.IsKind(SyntaxKind.SemicolonToken)
               && token.Parent is ExternAliasDirectiveSyntax or UsingDirectiveSyntax or FileScopedNamespaceDeclarationSyntax;
    }

    /// <summary>
    /// Gets the token under which the braces of an anonymous function's block stand (FMT-INDENT-028, FMT-INDENT-031): the
    /// <c>async</c> keyword of an async function, otherwise the parameter of a simple lambda, the opening parenthesis of a
    /// parenthesized lambda's parameter list, or the <c>delegate</c> keyword of an anonymous method. What stands in front of
    /// that token, such as a <c>static</c> modifier or a lambda's return type, does not count
    /// </summary>
    /// <param name="anonymousFunction">The lambda or anonymous method</param>
    /// <returns>The anchor token</returns>
    public static SyntaxToken GetBlockAnchorToken(AnonymousFunctionExpressionSyntax anonymousFunction)
    {
        if (anonymousFunction.AsyncKeyword.IsKind(SyntaxKind.AsyncKeyword))
        {
            return anonymousFunction.AsyncKeyword;
        }

        return anonymousFunction switch
               {
                   SimpleLambdaExpressionSyntax lambda => lambda.Parameter.Identifier,
                   ParenthesizedLambdaExpressionSyntax lambda => lambda.ParameterList.OpenParenToken,
                   _ => ((AnonymousMethodExpressionSyntax)anonymousFunction).DelegateKeyword
               };
    }

    /// <summary>
    /// Gets the labeled statement whose label is the first label on the line on which a statement's first token stands
    /// (FMT-PIPE-041); the label itself is that labeled statement's identifier. The labeled statements
    /// around the statement are walked outward while the colon of each stands on the line of the first token of the
    /// statement it labels, a comment between the two included; the label of the outermost one counted is the first label on
    /// the line. A label on an earlier line, also one whose statement stands behind the closing line of a multi-line
    /// comment that started behind its colon, is not on that line. What stands in front of the first label, such as a
    /// <c>case</c> label or another statement, does not count
    /// </summary>
    /// <param name="statement">The statement. Must belong to a syntax tree</param>
    /// <returns>The labeled statement of the first label on the line, or <see langword="null"/> when the statement does not stand on the line of its label's colon or has no label</returns>
    public static LabeledStatementSyntax GetFirstLabelOnLine(StatementSyntax statement)
    {
        LabeledStatementSyntax firstLabel = null;

        while (statement.Parent is LabeledStatementSyntax labeledStatement
               && GetLine(labeledStatement.ColonToken) == GetLine(statement.GetFirstToken()))
        {
            firstLabel = labeledStatement;
            statement = labeledStatement;
        }

        return firstLabel;
    }

    /// <summary>
    /// Determines whether a statement behind a label has a comment in front of the anchor its block is laid out from, for
    /// which the RH3208, RH5120, RH5121, and RH5403 code fixes are withheld (RH3208-003, RH5120-006, RH5121-005,
    /// RH5403-003). The anchor is the first label on the
    /// line of the statement's first token (<see cref="GetFirstLabelOnLine"/>), or that token when no colon of the labels
    /// around the statement stands on its line. A comment counts when it stands in the gap directly in front of the anchor
    /// and ends on the anchor's line, and either the anchor is a label or the comment begins on the line of the colon of
    /// one of the labels around the statement. Only a <c>/* */</c> or <c>/** */</c> comment can end in front of a token
    /// on its line
    /// </summary>
    /// <param name="statement">The statement. Must belong to a syntax tree</param>
    /// <returns><see langword="true"/> if the statement is the statement of a labeled statement, directly or through further labeled statements, and such a comment stands in front of its anchor; otherwise, <see langword="false"/></returns>
    public static bool HasCommentInFrontOfLabelAnchor(StatementSyntax statement)
    {
        if (statement.Parent is not LabeledStatementSyntax)
        {
            return false;
        }

        var firstLabel = GetFirstLabelOnLine(statement);
        var anchor = firstLabel?.Identifier ?? statement.GetFirstToken();
        var anchorLine = GetLine(anchor);

        foreach (var trivia in anchor.GetPreviousToken().TrailingTrivia.Concat(anchor.LeadingTrivia))
        {
            if ((trivia.IsKind(SyntaxKind.MultiLineCommentTrivia) || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                && GetLineOfPosition(anchor.SyntaxTree, trivia.Span.End) == anchorLine
                && (firstLabel != null || BeginsOnALabelColonLine(statement, GetLineOfPosition(anchor.SyntaxTree, trivia.SpanStart))))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether a token is the first token on its line: a token with text that no other token with text precedes
    /// on its line. A line break separates it from the token with text in front of it (<see cref="SyntaxTriviaUtilities.AreSeparatedByEndOfLine"/>),
    /// whichever trivia carries that line break — an end-of-line trivia, or the line break that ends a <c>///</c> comment,
    /// a directive, or disabled text — or no token precedes it. A comment may stand in front of it on its line; a line break
    /// inside the text of a multi-line comment does not count, so a token behind the closing line of such a comment is not
    /// first on its line. A token without text, such as an omitted type argument or the end of the file, is never first on
    /// its line, and a token behind one is judged against the token with text in front of it (SHARED-BLANK-008). The answer
    /// depends on trivia kinds and on the line terminators of the trivia text, never on the line ending of the file
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns><see langword="true"/> if the token is the first token on its line; otherwise, <see langword="false"/></returns>
    public static bool IsFirstOnLine(SyntaxToken token)
    {
        if (token.IsKind(SyntaxKind.None)
            || token.Span.IsEmpty)
        {
            return false;
        }

        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(token);

        if (previousToken.IsKind(SyntaxKind.None))
        {
            return true;
        }

        return SyntaxTriviaUtilities.AreSeparatedByEndOfLine(previousToken, token);
    }

    /// <summary>
    /// Determines whether a token starts its line (SHARED-BLANK-008): it has text, and nothing but whitespace stands between
    /// it and the last line break in front of it, whichever trivia carries that line break. A comment in front of it on
    /// its line, or the closing line of a multi-line comment, means the token does not start its line. Without a preceding
    /// token and without a line break in front of it, the token starts its line when nothing but whitespace precedes it
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns><see langword="true"/> if the token starts its line; otherwise, <see langword="false"/></returns>
    public static bool StartsLine(SyntaxToken token)
    {
        if (token.IsKind(SyntaxKind.None)
            || token.Span.IsEmpty)
        {
            return false;
        }

        return TokenGapAnalysis.StartsLineAtLeadingTriviaIndex(token, token.LeadingTrivia.Count);
    }

    /// <summary>
    /// Determines whether a token stands behind the closing line of a delimited comment that spans several lines and lies
    /// in the token's leading trivia, on the line that comment ends on (SHARED-COMMENT-012). Such a comment belongs to the
    /// line it starts on, so the token does not start its line even though a line break precedes it in the gap
    /// </summary>
    /// <param name="token">The token to inspect</param>
    /// <returns><see langword="true"/> if the token stands behind a multi-line comment's closing line; otherwise, <see langword="false"/></returns>
    public static bool IsBehindMultiLineCommentTail(SyntaxToken token)
    {
        return SyntaxTriviaUtilities.EndsOnClosingLineOfComment(token.LeadingTrivia);
    }

    /// <summary>
    /// Determines whether a line is the line of the colon of one of the labels around a statement
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <param name="line">0-based line number</param>
    /// <returns><see langword="true"/> if the colon of a labeled statement that holds the statement, directly or through further labeled statements, stands on the line; otherwise, <see langword="false"/></returns>
    private static bool BeginsOnALabelColonLine(StatementSyntax statement, int line)
    {
        for (var node = statement.Parent as LabeledStatementSyntax; node != null; node = node.Parent as LabeledStatementSyntax)
        {
            if (GetLine(node.ColonToken) == line)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Gets the 0-based line number of a position
    /// </summary>
    /// <param name="syntaxTree">Syntax tree</param>
    /// <param name="position">Position</param>
    /// <returns>Line number</returns>
    private static int GetLineOfPosition(SyntaxTree syntaxTree, int position)
    {
        return syntaxTree.GetLineSpan(new TextSpan(position, 0)).StartLinePosition.Line;
    }

    #endregion // Methods
}