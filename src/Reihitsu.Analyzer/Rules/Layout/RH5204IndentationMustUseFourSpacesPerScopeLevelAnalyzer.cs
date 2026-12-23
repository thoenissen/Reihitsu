using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5204: Indentation must use 4 spaces per scope level
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5204";

    /// <summary>
    /// Indent size
    /// </summary>
    private const int IndentSize = SyntaxIndentationUtilities.IndentSize;

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Builds the expected indentation by line. Shared with the code fix so that the analyzer and the fix use a single
    /// indentation policy and the fix always converges
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <returns>Expected indentation by line</returns>
    public static Dictionary<int, (int Indentation, Location Location)> BuildExpectedIndentationMap(SyntaxNode root)
    {
        var expectedIndentationByLine = new Dictionary<int, (int Indentation, Location Location)>();

        ComputeBlockIndentation(root, 0, expectedIndentationByLine);
        AlignCommentIndentation(root, expectedIndentationByLine);

        return expectedIndentationByLine;
    }

    /// <summary>
    /// Aligns comments that start their line to the indentation of the token they precede. A documentation comment that
    /// Roslyn files as leading trivia of the token but that is written behind the preceding code shares that code's line,
    /// whose indentation belongs to the code; the formatter's comment alignment uses the same predicate. A token behind the
    /// closing line of a multi-line comment does not start its line (SHARED-BLANK-008): its expected indentation still
    /// aligns the comment, but its own line is not checked
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="expectedIndentationByLine">Expected indentation by line</param>
    private static void AlignCommentIndentation(SyntaxNode root, Dictionary<int, (int Indentation, Location Location)> expectedIndentationByLine)
    {
        foreach (var token in root.DescendantTokens())
        {
            var tokenLine = SyntaxTokenPositionUtilities.GetLine(token);

            if (expectedIndentationByLine.TryGetValue(tokenLine, out var expectation) == false)
            {
                continue;
            }

            var alignColumn = expectation.Indentation;

            if (token.IsKind(SyntaxKind.CloseBraceToken))
            {
                alignColumn += IndentSize;
            }

            var endsMultiLineCommentOnLine = AlignLeadingComments(token, tokenLine, alignColumn, expectedIndentationByLine);

            if (endsMultiLineCommentOnLine
                && expectation.Location.SourceSpan == token.Span)
            {
                expectedIndentationByLine.Remove(tokenLine);
            }
        }
    }

    /// <summary>
    /// Aligns the comments in a token's leading trivia that start their line to the given column
    /// </summary>
    /// <param name="token">Token</param>
    /// <param name="tokenLine">Line of the token</param>
    /// <param name="alignColumn">Column the comments are aligned to</param>
    /// <param name="expectedIndentationByLine">Expected indentation by line</param>
    /// <returns><see langword="true"/> when a multi-line comment that starts on an earlier line ends on the token's line</returns>
    private static bool AlignLeadingComments(SyntaxToken token,
                                             int tokenLine,
                                             int alignColumn,
                                             Dictionary<int, (int Indentation, Location Location)> expectedIndentationByLine)
    {
        var leadingTrivia = token.LeadingTrivia;
        var endsMultiLineCommentOnLine = false;

        for (var triviaIndex = 0; triviaIndex < leadingTrivia.Count; triviaIndex++)
        {
            var trivia = leadingTrivia[triviaIndex];

            if (SyntaxTriviaUtilities.IsCommentTrivia(trivia) == false)
            {
                continue;
            }

            var lineSpan = trivia.GetLocation().GetLineSpan();
            var commentLine = lineSpan.StartLinePosition.Line;

            endsMultiLineCommentOnLine |= (trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
                                           || trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                                          && commentLine < tokenLine
                                          && lineSpan.EndLinePosition.Line == tokenLine;

            if (commentLine != tokenLine
                && TokenGapAnalysis.StartsLineAtLeadingTriviaIndex(token, triviaIndex))
            {
                expectedIndentationByLine[commentLine] = (alignColumn, CommentPositionUtilities.GetCommentLocation(trivia));
            }
        }

        return endsMultiLineCommentOnLine;
    }

    /// <summary>
    /// Computes block indentation recursively
    /// </summary>
    /// <param name="node">Current node</param>
    /// <param name="indentLevel">Current indent level</param>
    /// <param name="expectedIndentationByLine">Expected indentation by line</param>
    private static void ComputeBlockIndentation(SyntaxNode node,
                                                int indentLevel,
                                                Dictionary<int, (int Indentation, Location Location)> expectedIndentationByLine)
    {
        if (node is BlockSyntax { Parent: AnonymousFunctionExpressionSyntax })
        {
            return;
        }

        foreach (var child in node.ChildNodesAndTokens())
        {
            var childIndent = SyntaxIndentationUtilities.GetChildIndentLevel(node, child, indentLevel);

            if (child.IsToken)
            {
                var token = child.AsToken();

                SetDirectiveIndentation(token, node, indentLevel, expectedIndentationByLine);
                SetTokenIndentation(token, childIndent, expectedIndentationByLine);

                continue;
            }

            ComputeBlockIndentation(child.AsNode(), childIndent, expectedIndentationByLine);
        }
    }

    /// <summary>
    /// Determines whether a first-on-line token should participate in scope indentation analysis
    /// </summary>
    /// <param name="token">Token</param>
    /// <returns><see langword="true"/> if the token begins a scope-relevant line</returns>
    private static bool ShouldAnalyzeToken(SyntaxToken token)
    {
        if (token.IsKind(SyntaxKind.OpenBraceToken) || token.IsKind(SyntaxKind.CloseBraceToken))
        {
            return token.Parent != null && SyntaxIndentationUtilities.IsIndentingScope(token.Parent);
        }

        if (token.Parent == null || token.Parent.GetFirstToken() != token)
        {
            return false;
        }

        return token.Parent is BaseNamespaceDeclarationSyntax
               || token.Parent is MemberDeclarationSyntax
               || token.Parent is EnumMemberDeclarationSyntax
               || token.Parent is StatementSyntax
               || token.Parent is AccessorDeclarationSyntax
               || token.Parent is ElseClauseSyntax
               || token.Parent is CatchClauseSyntax
               || token.Parent is FinallyClauseSyntax
               || token.Parent is SwitchLabelSyntax;
    }

    /// <summary>
    /// Sets the indentation for region directives. A directive inside a branch the compiler skipped is left where the
    /// author wrote it, matching the formatter's <c>LayoutComputer.SetDirectiveIndentation</c>: the code
    /// around it is untouched disabled text, so re-indenting the directive alone would half-format a region nobody
    /// compiles. The analyzer and the formatter therefore leave identical input unchanged
    /// </summary>
    /// <param name="token">Token</param>
    /// <param name="parent">Syntax node that owns the token</param>
    /// <param name="indentLevel">Current indent level</param>
    /// <param name="expectedIndentationByLine">Expected indentation by line</param>
    private static void SetDirectiveIndentation(SyntaxToken token,
                                                SyntaxNode parent,
                                                int indentLevel,
                                                Dictionary<int, (int Indentation, Location Location)> expectedIndentationByLine)
    {
        foreach (var trivia in token.LeadingTrivia)
        {
            if (SyntaxTriviaUtilities.IsRegionDirective(trivia) == false
                || SyntaxTriviaUtilities.IsInactiveDirective(trivia))
            {
                continue;
            }

            var directiveIndentLevel = SyntaxIndentationUtilities.GetTriviaIndentLevel(parent, trivia, indentLevel);
            var directiveLine = trivia.GetLocation().GetLineSpan().StartLinePosition.Line;

            expectedIndentationByLine[directiveLine] = (directiveIndentLevel * IndentSize, trivia.GetLocation());
        }
    }

    /// <summary>
    /// Sets the indentation for first-on-line tokens
    /// </summary>
    /// <param name="token">Token</param>
    /// <param name="indentLevel">Indent level</param>
    /// <param name="expectedIndentationByLine">Expected indentation by line</param>
    private static void SetTokenIndentation(SyntaxToken token,
                                            int indentLevel,
                                            Dictionary<int, (int Indentation, Location Location)> expectedIndentationByLine)
    {
        if (SyntaxTokenPositionUtilities.IsFirstOnLine(token)
            && ShouldAnalyzeToken(token))
        {
            expectedIndentationByLine[SyntaxTokenPositionUtilities.GetLine(token)] = (indentLevel * IndentSize, token.GetLocation());
        }
    }

    /// <summary>
    /// Tries to read the indentation at the start of a line
    /// </summary>
    /// <param name="lineText">Line text</param>
    /// <param name="indentation">Indentation width</param>
    /// <returns><see langword="true"/> if the line uses only spaces for indentation</returns>
    private static bool TryGetActualIndentation(string lineText, out int indentation)
    {
        var firstSignificantIndex = 0;
        indentation = 0;

        while (firstSignificantIndex < lineText.Length)
        {
            var currentCharacter = lineText[firstSignificantIndex];

            if (currentCharacter == '\uFEFF')
            {
                firstSignificantIndex++;

                continue;
            }

            if (currentCharacter == ' ')
            {
                indentation++;
                firstSignificantIndex++;

                continue;
            }

            if (currentCharacter == '\t')
            {
                return false;
            }

            if (char.IsWhiteSpace(currentCharacter))
            {
                indentation++;
                firstSignificantIndex++;

                continue;
            }

            return true;
        }

        return false;
    }

    /// <summary>
    /// Analyzes the syntax tree
    /// </summary>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(SyntaxTreeAnalysisContext context)
    {
        var root = context.Tree.GetRoot(context.CancellationToken);
        var sourceText = context.Tree.GetText(context.CancellationToken);
        var stringLineIndices = FormattingTextAnalysisUtilities.GetStringLineIndices(root, sourceText);
        var expectedIndentationByLine = BuildExpectedIndentationMap(root);

        foreach (var pair in expectedIndentationByLine)
        {
            if (stringLineIndices.Contains(pair.Key))
            {
                continue;
            }

            var line = sourceText.Lines[pair.Key];
            var lineText = FormattingTextAnalysisUtilities.GetLineText(sourceText, line);

            if (string.IsNullOrWhiteSpace(lineText))
            {
                continue;
            }

            if (TryGetActualIndentation(lineText, out var actualIndentation) == false
                || actualIndentation == pair.Value.Indentation)
            {
                continue;
            }

            context.ReportDiagnostic(CreateDiagnostic(pair.Value.Location));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxTreeAction(OnSyntaxTree);
    }

    #endregion // DiagnosticAnalyzer
}