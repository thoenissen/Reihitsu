using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Applies line-break rules for assignments, equals-value clauses, and the other <c>=</c> tokens FMT-BREAK-016 names
/// </summary>
internal sealed class LineBreakAssignmentRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    public LineBreakAssignmentRewriter(CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Joins the gap behind a token: removes the end-of-line and the whitespace around it from the token's trailing trivia
    /// and writes the minimal separator in front of the token that moves onto its line (FMT-BREAK-031). The spaces of the
    /// joined gap are left to the horizontal-spacing phase
    /// </summary>
    /// <param name="token">The token in front of the gap</param>
    /// <param name="nextToken">The token behind the gap</param>
    /// <returns>The normalized token</returns>
    private static SyntaxToken NormalizeTrailingTriviaToSameLine(SyntaxToken token, SyntaxToken nextToken)
    {
        return token.WithTrailingTrivia(LineBreakTriviaUtilities.CreateJoinedTrailingTrivia(token, nextToken));
    }

    /// <summary>
    /// Moves a token onto the same line as the previous token by removing its leading end-of-line and whitespace. The
    /// separator in the gap is written into the previous token's trailing trivia
    /// (<see cref="NormalizeTrailingTriviaToSameLine"/>)
    /// </summary>
    /// <param name="token">The token to normalize</param>
    /// <returns>The normalized token</returns>
    private static SyntaxToken NormalizeLeadingTriviaToSameLine(SyntaxToken token)
    {
        return LineBreakTriviaUtilities.RemoveLeadingEndOfLineAndWhitespace(token);
    }

    /// <summary>
    /// Keeps the opening delimiter of a collection expression, and the opening brace of an initializer of any kind — one
    /// with elements, members, entries through an index, or none — on the same line as the assignment operator
    /// (FMT-BREAK-016). This is the one owner of that gap: it removes both the line break behind the operator and the line
    /// breaks and indentation in front of the delimiter, blank lines included, and writes the minimal separator. The gap
    /// holds no comment, directive, or disabled text: the precheck refuses an input that holds one there (FMT-UNSUP-020)
    /// </summary>
    /// <param name="node">The assignment expression to normalize</param>
    /// <returns>The updated assignment expression</returns>
    private static AssignmentExpressionSyntax NormalizeDelimitedValueAssignment(AssignmentExpressionSyntax node)
    {
        if (node.Right is not (CollectionExpressionSyntax or InitializerExpressionSyntax)
            || LineBreakTriviaUtilities.HasTrailingEndOfLine(node.OperatorToken) == false)
        {
            return node;
        }

        var operatorToken = node.OperatorToken;
        var openDelimiter = node.Right.GetFirstToken();
        var newOperatorToken = NormalizeTrailingTriviaToSameLine(operatorToken, openDelimiter);
        var newOpenDelimiter = LineBreakTriviaUtilities.RemoveLeadingEndOfLineAndWhitespace(openDelimiter);

        return node.ReplaceTokens([operatorToken, openDelimiter],
                                  (original, _) => original == operatorToken
                                                       ? newOperatorToken
                                                       : newOpenDelimiter);
    }

    /// <summary>
    /// Moves an assignment operator onto the preceding token's line
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the operator</typeparam>
    /// <param name="node">The syntax node to normalize</param>
    /// <param name="operatorToken">The assignment operator</param>
    /// <returns>The updated syntax node</returns>
    private static TNode NormalizeOperatorPlacement<TNode>(TNode node, SyntaxToken operatorToken)
        where TNode : SyntaxNode
    {
        if (LineBreakTriviaUtilities.HasLeadingEndOfLine(operatorToken) == false)
        {
            return node;
        }

        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(operatorToken);

        if (LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, operatorToken))
        {
            return node;
        }

        var newOperatorToken = NormalizeLeadingTriviaToSameLine(operatorToken);

        if (previousToken != default
            && previousToken.IsKind(SyntaxKind.None) == false
            && LineBreakTriviaUtilities.HasTrailingEndOfLine(previousToken))
        {
            var newPreviousToken = NormalizeTrailingTriviaToSameLine(previousToken, operatorToken);

            return node.ReplaceTokens([previousToken, operatorToken],
                                      (original, _) => original == previousToken
                                                           ? newPreviousToken
                                                           : newOperatorToken);
        }

        return node.ReplaceToken(operatorToken, newOperatorToken);
    }

    /// <summary>
    /// Moves an assignment operator — <c>=</c> or any compound assignment operator, such as <c>+=</c> or <c>??=</c> — onto
    /// the target line (FMT-BREAK-016, FMT-PIPE-014)
    /// </summary>
    /// <param name="node">The assignment expression to normalize</param>
    /// <returns>The updated assignment expression</returns>
    private static AssignmentExpressionSyntax NormalizeAssignmentOperatorPlacement(AssignmentExpressionSyntax node)
    {
        return NormalizeOperatorPlacement(node, node.OperatorToken);
    }

    /// <summary>
    /// Moves an assignment value onto the operator line, for <c>=</c> and every compound assignment operator alike
    /// (FMT-BREAK-016, FMT-PIPE-014). The gap behind the operator holds no comment, directive, or disabled text: the precheck
    /// refuses an input that holds one there (FMT-UNSUP-020)
    /// </summary>
    /// <param name="node">The assignment expression to normalize</param>
    /// <returns>The updated assignment expression</returns>
    private static AssignmentExpressionSyntax NormalizeAssignmentValuePlacement(AssignmentExpressionSyntax node)
    {
        if (node.Right is CollectionExpressionSyntax
            || node.Right is InitializerExpressionSyntax
            || LineBreakTriviaUtilities.HasTrailingEndOfLine(node.OperatorToken) == false)
        {
            return node;
        }

        var rightFirstToken = node.Right.GetFirstToken();

        if (rightFirstToken == default || LineBreakTriviaUtilities.HasLeadingEndOfLine(rightFirstToken) == false)
        {
            return node;
        }

        var operatorToken = node.OperatorToken;
        var newOperatorToken = NormalizeTrailingTriviaToSameLine(operatorToken, rightFirstToken);
        var newRightFirstToken = LineBreakTriviaUtilities.RemoveLeadingEndOfLineAndWhitespace(rightFirstToken);

        return node.ReplaceTokens([operatorToken, rightFirstToken],
                                  (original, _) => original == operatorToken
                                                       ? newOperatorToken
                                                       : newRightFirstToken);
    }

    /// <summary>
    /// Keeps a collection expression on the same line as the equals token. The gap behind the <c>=</c> holds no comment,
    /// directive, or disabled text: the precheck refuses an input that holds one there (FMT-UNSUP-020)
    /// </summary>
    /// <param name="node">The equals-value clause to normalize</param>
    /// <returns>The updated equals-value clause</returns>
    private static EqualsValueClauseSyntax NormalizeCollectionExpressionEqualsValue(EqualsValueClauseSyntax node)
    {
        if (node.Value is not CollectionExpressionSyntax
            || LineBreakTriviaUtilities.HasTrailingEndOfLine(node.EqualsToken) == false)
        {
            return node;
        }

        var equalsToken = node.EqualsToken;
        var openBracket = node.Value.GetFirstToken();
        var newEqualsToken = NormalizeTrailingTriviaToSameLine(equalsToken, openBracket);
        var newOpenBracket = LineBreakTriviaUtilities.RemoveLeadingEndOfLineAndWhitespace(openBracket);

        return node.ReplaceTokens([equalsToken, openBracket],
                                  (original, _) => original == equalsToken
                                                       ? newEqualsToken
                                                       : newOpenBracket);
    }

    /// <summary>
    /// Moves an equals-value clause value onto the equals line. The gap behind the <c>=</c> holds no comment, directive, or
    /// disabled text: the precheck refuses an input that holds one there (FMT-UNSUP-020)
    /// </summary>
    /// <param name="node">The equals-value clause to normalize</param>
    /// <returns>The updated equals-value clause</returns>
    private static EqualsValueClauseSyntax NormalizeEqualsValuePlacement(EqualsValueClauseSyntax node)
    {
        if (node.Value is CollectionExpressionSyntax
            || LineBreakTriviaUtilities.HasTrailingEndOfLine(node.EqualsToken) == false)
        {
            return node;
        }

        var valueFirstToken = node.Value.GetFirstToken();

        if (valueFirstToken == default || LineBreakTriviaUtilities.HasLeadingEndOfLine(valueFirstToken) == false)
        {
            return node;
        }

        var equalsToken = node.EqualsToken;
        var newEqualsToken = NormalizeTrailingTriviaToSameLine(equalsToken, valueFirstToken);
        var newValueFirstToken = LineBreakTriviaUtilities.RemoveLeadingEndOfLineAndWhitespace(valueFirstToken);

        return node.ReplaceTokens([equalsToken, valueFirstToken],
                                  (original, _) => original == equalsToken
                                                       ? newEqualsToken
                                                       : newValueFirstToken);
    }

    /// <summary>
    /// Moves a variable initializer equals token onto the declarator line
    /// </summary>
    /// <param name="node">The variable declarator to normalize</param>
    /// <returns>The updated variable declarator</returns>
    private static VariableDeclaratorSyntax NormalizeVariableInitializerOperatorPlacement(VariableDeclaratorSyntax node)
    {
        return node.Initializer == null
                   ? node
                   : NormalizeOperatorPlacement(node, node.Initializer.EqualsToken);
    }

    /// <summary>
    /// Moves a property initializer equals token onto the declaration line
    /// </summary>
    /// <param name="node">The property declaration to normalize</param>
    /// <returns>The updated property declaration</returns>
    private static PropertyDeclarationSyntax NormalizePropertyInitializerOperatorPlacement(PropertyDeclarationSyntax node)
    {
        return node.Initializer == null
                   ? node
                   : NormalizeOperatorPlacement(node, node.Initializer.EqualsToken);
    }

    /// <summary>
    /// Moves an enum member's equals token onto the line of the member's name (FMT-BREAK-016)
    /// </summary>
    /// <param name="node">The enum member declaration to normalize</param>
    /// <returns>The updated enum member declaration</returns>
    private static EnumMemberDeclarationSyntax NormalizeEnumMemberValueOperatorPlacement(EnumMemberDeclarationSyntax node)
    {
        return node.EqualsValue == null
                   ? node
                   : NormalizeOperatorPlacement(node, node.EqualsValue.EqualsToken);
    }

    /// <summary>
    /// Moves the value behind an <c>=</c> onto the line of the <c>=</c>, whatever the value is (FMT-BREAK-016). No gap it joins
    /// holds a comment, a directive, or disabled text: the precheck refuses an input that holds one behind the <c>=</c> of an
    /// anonymous-object member or of a <c>let</c> clause (FMT-UNSUP-017), or of a using alias (FMT-UNSUP-022)
    /// </summary>
    /// <typeparam name="TNode">The syntax node type containing the <c>=</c> and the value</typeparam>
    /// <param name="node">The node to normalize</param>
    /// <param name="equalsToken">The <c>=</c></param>
    /// <param name="value">The value behind it</param>
    /// <returns>The updated node</returns>
    private static TNode NormalizeValuePlacement<TNode>(TNode node, SyntaxToken equalsToken, ExpressionSyntax value)
        where TNode : SyntaxNode
    {
        var valueFirstToken = value.GetFirstToken();

        if (SyntaxTriviaUtilities.AreSeparatedByEndOfLine(equalsToken, valueFirstToken) == false)
        {
            return node;
        }

        return LineBreakTriviaUtilities.JoinGaps(node, [(equalsToken, valueFirstToken)]);
    }

    /// <summary>
    /// Keeps the name, the <c>=</c>, and the value of an anonymous-object member declarator on one line (FMT-BREAK-016)
    /// </summary>
    /// <param name="node">The anonymous-object member declarator to normalize</param>
    /// <returns>The updated anonymous-object member declarator</returns>
    private static AnonymousObjectMemberDeclaratorSyntax NormalizeAnonymousObjectMember(AnonymousObjectMemberDeclaratorSyntax node)
    {
        if (node.NameEquals == null)
        {
            return node;
        }

        node = NormalizeOperatorPlacement(node, node.NameEquals.EqualsToken);

        return NormalizeValuePlacement(node, node.NameEquals.EqualsToken, node.Expression);
    }

    /// <summary>
    /// Keeps the identifier, the <c>=</c>, and the value of a <c>let</c> clause on one line (FMT-BREAK-016)
    /// </summary>
    /// <param name="node">The <c>let</c> clause to normalize</param>
    /// <returns>The updated <c>let</c> clause</returns>
    private static LetClauseSyntax NormalizeLetClause(LetClauseSyntax node)
    {
        node = NormalizeOperatorPlacement(node, node.EqualsToken);

        return NormalizeValuePlacement(node, node.EqualsToken, node.Expression);
    }

    /// <summary>
    /// Keeps the alias name, the <c>=</c>, and the start of the target of a using alias on one line (FMT-BREAK-016). The
    /// <c>=</c> keeps its line when the gap in front of it holds a comment, a directive, or disabled text (FMT-BREAK-001); the
    /// gap behind it holds none, because the precheck refuses an input that holds one there (FMT-UNSUP-022)
    /// </summary>
    /// <param name="node">The using directive to normalize</param>
    /// <returns>The updated using directive</returns>
    private static UsingDirectiveSyntax NormalizeUsingAlias(UsingDirectiveSyntax node)
    {
        if (node.Alias == null)
        {
            return node;
        }

        node = NormalizeOperatorPlacement(node, node.Alias.EqualsToken);

        return NormalizeValuePlacement(node, node.Alias.EqualsToken, node.NamespaceOrType);
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitAnonymousObjectMemberDeclarator(AnonymousObjectMemberDeclaratorSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (AnonymousObjectMemberDeclaratorSyntax)base.VisitAnonymousObjectMemberDeclarator(node);

        return node == null
                   ? null
                   : NormalizeAnonymousObjectMember(node);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitLetClause(LetClauseSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (LetClauseSyntax)base.VisitLetClause(node);

        return node == null
                   ? null
                   : NormalizeLetClause(node);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitAssignmentExpression(AssignmentExpressionSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (AssignmentExpressionSyntax)base.VisitAssignmentExpression(node);

        if (node == null)
        {
            return null;
        }

        node = NormalizeDelimitedValueAssignment(node);
        node = NormalizeAssignmentOperatorPlacement(node);

        return NormalizeAssignmentValuePlacement(node);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitEqualsValueClause(EqualsValueClauseSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (EqualsValueClauseSyntax)base.VisitEqualsValueClause(node);

        if (node == null)
        {
            return null;
        }

        node = NormalizeCollectionExpressionEqualsValue(node);

        return NormalizeEqualsValuePlacement(node);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitEnumMemberDeclaration(EnumMemberDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (EnumMemberDeclarationSyntax)base.VisitEnumMemberDeclaration(node);

        if (node == null)
        {
            return null;
        }

        return NormalizeEnumMemberValueOperatorPlacement(node);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitPropertyDeclaration(PropertyDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (PropertyDeclarationSyntax)base.VisitPropertyDeclaration(node);

        if (node == null)
        {
            return null;
        }

        return NormalizePropertyInitializerOperatorPlacement(node);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitUsingDirective(UsingDirectiveSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (UsingDirectiveSyntax)base.VisitUsingDirective(node);

        return node == null
                   ? null
                   : NormalizeUsingAlias(node);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitVariableDeclarator(VariableDeclaratorSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (VariableDeclaratorSyntax)base.VisitVariableDeclarator(node);

        if (node == null)
        {
            return null;
        }

        return NormalizeVariableInitializerOperatorPlacement(node);
    }

    #endregion // CSharpSyntaxVisitor
}