using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Data.Enumerations;
using Reihitsu.Formatter.Extensions;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Applies line-break rules for argument and parameter lists, for the base list of a type, and for the orderings of an
/// <c>orderby</c> clause
/// </summary>
internal sealed class LineBreakListRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The formatting context
    /// </summary>
    private readonly FormattingContext _context;

    /// <summary>
    /// The cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    /// <summary>
    /// Attribute formatting that runs later in the same line-break pass; used to read a list element as that pass emits it
    /// </summary>
    private readonly AttributeTargetFormattingRewriter _attributeFormatter;

    /// <summary>
    /// Chain layout that runs later in the same line-break pass; used to read a list element as that pass emits it
    /// </summary>
    private readonly ChainLineBreakRewriter _chainFormatter;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public LineBreakListRewriter(FormattingContext context,
                                 CancellationToken cancellationToken)
    {
        _context = context;
        _cancellationToken = cancellationToken;
        _attributeFormatter = new AttributeTargetFormattingRewriter(context, cancellationToken);
        _chainFormatter = new ChainLineBreakRewriter(context, cancellationToken);
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a bracketed argument list holds an index (<see cref="SyntaxNodeUtilities.IsIndexArgumentList"/>),
    /// the lists whose arguments may be collapsed onto one line. The formatting root has no parent, so for the root the
    /// facts the entry point captured from the document answer instead
    /// </summary>
    /// <param name="originalNode">The bracketed argument list as it entered this visit</param>
    /// <param name="rootConstruct">The facts about the construct the formatting root stands in</param>
    /// <returns><see langword="true"/> if the list holds an index</returns>
    internal static bool IsElementAccessArgumentList(BracketedArgumentListSyntax originalNode, RootConstructs rootConstruct)
    {
        return SyntaxNodeUtilities.IsIndexArgumentList(originalNode)
               || rootConstruct.IsRootIn(originalNode, RootConstructs.ElementAccessArguments);
    }

    /// <summary>
    /// Collapses a parameter-list opener — the opening parenthesis, or the opening bracket of an indexer's parameter list
    /// (FMT-BREAK-011) — when the owning declaration contains the previous token whose trailing trivia owns the line
    /// break. This is the single collapse policy for every parameter-list owner covered by
    /// <c>RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer</c>'s <c>ParameterListParentPolicy</c>, for indexers, and
    /// for a parenthesized lambda with an explicit return type (FMT-BREAK-045):
    /// unlike a policy scoped to the parameter list alone, resolving the previous token from the owning declaration
    /// reaches it even when a type-parameter list separates the declaration token from the opening parenthesis. The owner
    /// holds both tokens of the gap, and the precheck refuses an input that holds a comment, a directive, or disabled text
    /// there (FMT-UNSUP-017), so the gap holds only whitespace and line breaks
    /// </summary>
    /// <typeparam name="TNode">The parameter-list owner type</typeparam>
    /// <param name="node">The parameter-list owner</param>
    /// <param name="parameterList">The parameter list to normalize</param>
    /// <returns>The updated owner</returns>
    internal static TNode CollapseOwnedOpenParenToDeclarationLine<TNode>(TNode node,
                                                                         BaseParameterListSyntax parameterList)
        where TNode : SyntaxNode
    {
        var openParenToken = GetOpenToken(parameterList);
        var previousToken = SyntaxTokenNavigationUtilities.GetPreviousToken(openParenToken);

        if (previousToken == default
            || previousToken.IsKind(SyntaxKind.None)
            || TokenGapUtilities.HasLineBreakBetween(previousToken, openParenToken) == false)
        {
            return node;
        }

        var newPreviousToken = previousToken.WithTrailingTrivia(LineBreakTriviaUtilities.CreateJoinedTrailingTrivia(previousToken, openParenToken));
        var newOpenParen = LineBreakTriviaUtilities.RemoveLeadingEndOfLineAndWhitespace(openParenToken);

        return node.ReplaceTokens([previousToken, openParenToken],
                                  (original, _) => original == previousToken
                                                       ? newPreviousToken
                                                       : newOpenParen);
    }

    /// <summary>
    /// Returns the opening delimiter of a parameter list: the opening parenthesis, or the opening bracket of an indexer's
    /// parameter list
    /// </summary>
    /// <param name="parameterList">The parameter list</param>
    /// <returns>The opening delimiter</returns>
    private static SyntaxToken GetOpenToken(BaseParameterListSyntax parameterList)
    {
        return parameterList is BracketedParameterListSyntax bracketedParameterList
                   ? bracketedParameterList.OpenBracketToken
                   : ((ParameterListSyntax)parameterList).OpenParenToken;
    }

    /// <summary>
    /// Returns the closing delimiter of a parameter list: the closing parenthesis, or the closing bracket of an indexer's
    /// parameter list
    /// </summary>
    /// <param name="parameterList">The parameter list</param>
    /// <returns>The closing delimiter</returns>
    private static SyntaxToken GetCloseToken(BaseParameterListSyntax parameterList)
    {
        return parameterList is BracketedParameterListSyntax bracketedParameterList
                   ? bracketedParameterList.CloseBracketToken
                   : ((ParameterListSyntax)parameterList).CloseParenToken;
    }

    /// <summary>
    /// Collapses the first element of a list to the same line as the opening delimiter
    /// when it currently starts on a new line
    /// </summary>
    /// <typeparam name="TNode">The list syntax node type</typeparam>
    /// <param name="node">The list node</param>
    /// <param name="firstElementToken">The first token of the first element, or <see langword="default"/> when the list is empty</param>
    /// <returns>The list with the first element collapsed</returns>
    private static TNode CollapseFirstElementToSameLine<TNode>(TNode node,
                                                               SyntaxToken firstElementToken)
        where TNode : SyntaxNode
    {
        if (firstElementToken == default
            || firstElementToken.IsKind(SyntaxKind.None)
            || LineBreakTriviaUtilities.HasLeadingEndOfLine(firstElementToken) == false)
        {
            return node;
        }

        return LineBreakTriviaUtilities.CollapseTokenToSameLine(node, firstElementToken);
    }

    /// <summary>
    /// Collapses the opening parenthesis of a parameter list onto the declaration line
    /// </summary>
    /// <param name="node">The parameter list node</param>
    /// <returns>The updated parameter list</returns>
    private static ParameterListSyntax CollapseOpenParenToDeclarationLine(ParameterListSyntax node)
    {
        if (TokenLocator.TryGetPreviousToken(node, node.OpenParenToken, out var previousToken) == false
            || TokenGapUtilities.HasLineBreakBetween(previousToken, node.OpenParenToken) == false)
        {
            return node;
        }

        if (LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, node.OpenParenToken))
        {
            return node;
        }

        var newPreviousToken = previousToken.WithTrailingTrivia(LineBreakTriviaUtilities.CreateJoinedTrailingTrivia(previousToken,
                                                                                                                    node.OpenParenToken));
        var newOpenParen = LineBreakTriviaUtilities.RemoveLeadingEndOfLineAndWhitespace(node.OpenParenToken);

        if (TokenContainmentUtilities.ContainsToken(node, previousToken) == false)
        {
            return node.WithOpenParenToken(newOpenParen);
        }

        return node.ReplaceTokens([previousToken, node.OpenParenToken],
                                  (original, _) => original == previousToken
                                                       ? newPreviousToken
                                                       : newOpenParen);
    }

    /// <summary>
    /// Collapses the closing parenthesis — or the closing bracket of an indexer's parameter list — onto the final
    /// parameter line
    /// </summary>
    /// <typeparam name="TList">The parameter list type</typeparam>
    /// <param name="node">The parameter list node</param>
    /// <returns>The updated parameter list</returns>
    private static TList CollapseCloseParenToParameterLine<TList>(TList node)
        where TList : BaseParameterListSyntax
    {
        var closeToken = GetCloseToken(node);

        if (TokenLocator.TryGetPreviousToken(node, closeToken, out var previousToken) == false
            || TokenGapUtilities.HasLineBreakBetween(previousToken, closeToken) == false)
        {
            return node;
        }

        if (LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, closeToken))
        {
            return node;
        }

        var newPreviousToken = previousToken.WithTrailingTrivia(LineBreakTriviaUtilities.CreateJoinedTrailingTrivia(previousToken, closeToken));
        var newCloseParen = LineBreakTriviaUtilities.RemoveLeadingEndOfLineAndWhitespace(closeToken);

        return node.ReplaceTokens([previousToken, closeToken],
                                  (original, _) => original == previousToken
                                                       ? newPreviousToken
                                                       : newCloseParen);
    }

    /// <summary>
    /// Joins every gap of a delimited list — opening delimiter to first element, the elements, the separators, and last
    /// element to closing delimiter — onto one line. The caller has decided that the list may be joined
    /// </summary>
    /// <typeparam name="TNode">The list syntax node type</typeparam>
    /// <typeparam name="TElement">The type of the elements in the list</typeparam>
    /// <param name="node">The list node after its elements were visited</param>
    /// <param name="getElements">Reads the current elements from the (possibly already updated) node</param>
    /// <param name="getCloseToken">Reads the current closing delimiter from the (possibly already updated) node</param>
    /// <returns>The joined list</returns>
    private static TNode JoinDelimitedListOntoOneLine<TNode, TElement>(TNode node,
                                                                       Func<TNode, SeparatedSyntaxList<TElement>> getElements,
                                                                       Func<TNode, SyntaxToken> getCloseToken)
        where TNode : SyntaxNode
        where TElement : SyntaxNode
    {
        var elements = getElements(node);

        if (elements.Count > 0)
        {
            node = CollapseFirstElementToSameLine(node, elements[0].GetFirstToken());
            elements = getElements(node);
        }

        for (var elementIndex = 1; elementIndex < elements.Count; elementIndex++)
        {
            var firstToken = elements[elementIndex].GetFirstToken();

            if (LineBreakTriviaUtilities.HasLeadingEndOfLine(firstToken))
            {
                node = LineBreakTriviaUtilities.CollapseTokenToSameLine(node, firstToken);
                elements = getElements(node);
            }
        }

        for (var separatorIndex = 0; separatorIndex < elements.SeparatorCount; separatorIndex++)
        {
            var separator = elements.GetSeparator(separatorIndex);

            if (LineBreakTriviaUtilities.HasLeadingEndOfLine(separator) || LineBreakTriviaUtilities.HasTrailingEndOfLine(separator))
            {
                node = LineBreakTriviaUtilities.CollapseTokenToSameLine(node, separator);
                elements = getElements(node);
            }
        }

        var closeToken = getCloseToken(node);

        if (LineBreakTriviaUtilities.HasLeadingEndOfLine(closeToken))
        {
            node = LineBreakTriviaUtilities.CollapseTokenToSameLine(node, closeToken);
        }

        return node;
    }

    /// <summary>
    /// Ensures that all arguments start on their own line once the argument list is multi-line or an argument signals a split
    /// </summary>
    /// <param name="node">The argument list node</param>
    /// <param name="endOfLine">The end-of-line sequence to insert when splitting arguments</param>
    /// <returns>The argument list with arguments on separate lines</returns>
    private ArgumentListSyntax EnsureArgumentsOnSeparateLines(ArgumentListSyntax node,
                                                              string endOfLine)
    {
        if (node.Arguments.Count <= 1)
        {
            return node;
        }

        return EnsureSeparatorsHaveEndOfLine(node, node.Arguments, endOfLine);
    }

    /// <summary>
    /// Determines whether a bracketed argument list can be safely collapsed to one line
    /// </summary>
    /// <param name="originalNode">The bracketed argument list as it entered this visit</param>
    /// <param name="node">The bracketed argument list node after its elements were visited</param>
    /// <returns><see langword="true"/> if collapsing is safe; otherwise, <see langword="false"/></returns>
    /// <remarks>
    /// The interior-scoped check is deliberate. The collapse only rewrites the gaps between the
    /// brackets - opening bracket to first argument, the separators, and last argument to closing
    /// bracket - so a comment trailing the closing bracket is never crossed and must not force the
    /// list apart. RH5307 applies the same interior-scoped guard in its analyzer and its code fix, so
    /// all three surfaces agree on the decision, including for the equivalent auto-property collapse.
    /// The owner is read from the original node, because a list rebuilt by visiting its elements no
    /// longer has a parent (<see cref="IsElementAccessArgumentList"/>)
    /// </remarks>
    private bool CanSafelyCollapseBracketedArguments(BracketedArgumentListSyntax originalNode,
                                                     BracketedArgumentListSyntax node)
    {
        if (IsElementAccessArgumentList(originalNode, _context.RootConstruct) == false)
        {
            return false;
        }

        return CanSafelyCollapseInteriorList(node, node.Arguments);
    }

    /// <summary>
    /// Determines whether a delimited list can be safely collapsed to one line by rewriting only its
    /// interior gaps
    /// </summary>
    /// <typeparam name="TElement">The type of the elements in the list</typeparam>
    /// <param name="node">The list node after its elements were visited</param>
    /// <param name="elements">The list's elements</param>
    /// <returns><see langword="true"/> if collapsing is safe; otherwise, <see langword="false"/></returns>
    /// <remarks>
    /// Shared by every interior-scoped collapse in this rewriter: bracketed indexer arguments, an indexer's
    /// bracketed parameter list, and every angle-bracket list (type argument, type parameter, function-pointer
    /// parameter). Callers that also restrict which owning construct is eligible check that separately before calling this.
    /// An element blocks the collapse only when it spans lines as this pass leaves it (FMT-BREAK-063), so the decision
    /// matches the one taken on the formatted output
    /// </remarks>
    private bool CanSafelyCollapseInteriorList<TElement>(SyntaxNode node,
                                                         SeparatedSyntaxList<TElement> elements)
        where TElement : SyntaxNode
    {
        return SyntaxNodeUtilities.InteriorContainsCommentOrDirective(node) == false
               && elements.Any(SpansLinesAfterThisPass) == false;
    }

    /// <summary>
    /// Collapses bracketed indexer arguments onto a single line when safe
    /// </summary>
    /// <param name="originalNode">The bracketed argument list as it entered this visit</param>
    /// <param name="node">The bracketed argument list node after its elements were visited</param>
    /// <returns>The updated bracketed argument list</returns>
    private BracketedArgumentListSyntax CollapseBracketedArgumentsToSingleLine(BracketedArgumentListSyntax originalNode,
                                                                               BracketedArgumentListSyntax node)
    {
        if (LineBreakDetection.IsMultiLine(node) == false || CanSafelyCollapseBracketedArguments(originalNode, node) == false)
        {
            return node;
        }

        return JoinDelimitedListOntoOneLine(node,
                                            static bracketedArgumentList => bracketedArgumentList.Arguments,
                                            static bracketedArgumentList => bracketedArgumentList.CloseBracketToken);
    }

    /// <summary>
    /// Determines whether a list element spans lines as this line-break pass leaves it (FMT-BREAK-063). This is the one
    /// judgment of that question for every list this rewriter lays out. A line break that a later join of this pass removes
    /// does not count, and a line break this pass keeps or writes does.
    /// <see cref="AttributeTargetFormattingRewriter"/> and <see cref="ChainLineBreakRewriter"/> run after this rewriter in
    /// the same pass, so the element is read once the attribute lists inside it are placed (FMT-BREAK-027, FMT-BREAK-062)
    /// and its member-access chains are laid out (<see cref="IsMultiLineAfterChainLayout"/>); a list decided on the
    /// element as written would only settle on the next pass. An interpolation that cannot hold a line break (FMT-BREAK-044)
    /// is read as written: neither the lists nor the attribute lists inside it are laid out, so no line break the phase
    /// withholds there counts
    /// </summary>
    /// <param name="element">The list element after its own lists were visited</param>
    /// <returns><see langword="true"/> if the element spans multiple lines after this pass; otherwise, <see langword="false"/></returns>
    private bool SpansLinesAfterThisPass(SyntaxNode element)
    {
        return element.DescendantNodes().OfType<AttributeListSyntax>().Any()
                   ? IsMultiLineAfterChainLayout(_attributeFormatter.Visit(element))
                   : IsMultiLineAfterChainLayout(element);
    }

    /// <summary>
    /// Determines whether a list element spans multiple lines once its member-access chains are laid out (FMT-BREAK-019):
    /// the line breaks of a member access that the chain layout joins (FMT-BREAK-020, SHARED-CHAIN-003, SHARED-CHAIN-006)
    /// count for nothing, and the line breaks it writes in front of later links of a wrapped chain (SHARED-CHAIN-005)
    /// count as written ones (FMT-BREAK-061). <see cref="ChainLineBreakRewriter"/> runs after this rewriter in the same
    /// pass, so a list decided on the element as written would only settle on the next pass. Only
    /// <see cref="SpansLinesAfterThisPass"/> asks it
    /// </summary>
    /// <param name="element">The list element</param>
    /// <returns><see langword="true"/> if the element spans multiple lines after the chain layout; otherwise, <see langword="false"/></returns>
    /// <remarks>
    /// The chain layout never wraps a chain that is not wrapped already, so an element written on one line stays on one line
    /// and is not laid out
    /// </remarks>
    private bool IsMultiLineAfterChainLayout(SyntaxNode element)
    {
        return LineBreakDetection.IsMultiLine(element)
               && LineBreakDetection.IsMultiLine(_chainFormatter.Visit(element));
    }

    /// <summary>
    /// Collapses a wrapped angle-bracket list (type arguments, type parameters, or function pointer parameters)
    /// onto a single line when safe
    /// </summary>
    /// <typeparam name="TNode">The list syntax node type</typeparam>
    /// <typeparam name="TElement">The type of the elements in the list</typeparam>
    /// <param name="node">The list node after its elements were visited</param>
    /// <param name="getElements">Reads the current elements from the (possibly already updated) node</param>
    /// <param name="getCloseToken">Reads the current closing delimiter from the (possibly already updated) node</param>
    /// <returns>The updated list</returns>
    private TNode CollapseDelimitedListToSingleLine<TNode, TElement>(TNode node,
                                                                     Func<TNode, SeparatedSyntaxList<TElement>> getElements,
                                                                     Func<TNode, SyntaxToken> getCloseToken)
        where TNode : SyntaxNode
        where TElement : SyntaxNode
    {
        if (LineBreakDetection.IsMultiLine(node) == false || CanSafelyCollapseInteriorList(node, getElements(node)) == false)
        {
            return node;
        }

        return JoinDelimitedListOntoOneLine(node, getElements, getCloseToken);
    }

    /// <summary>
    /// Ensures that all arguments start on their own line once the attribute argument list is multi-line or an argument signals a split
    /// </summary>
    /// <param name="node">The attribute argument list node</param>
    /// <param name="endOfLine">The end-of-line sequence to insert when splitting arguments</param>
    /// <returns>The attribute argument list with arguments on separate lines</returns>
    private AttributeArgumentListSyntax EnsureAttributeArgumentsOnSeparateLines(AttributeArgumentListSyntax node,
                                                                                string endOfLine)
    {
        if (node.Arguments.Count <= 1)
        {
            return node;
        }

        return EnsureSeparatorsHaveEndOfLine(node, node.Arguments, endOfLine);
    }

    /// <summary>
    /// Ensures that all parameters start on their own line once the parameter list — parenthesized, or an indexer's
    /// bracketed one — is multi-line or a parameter signals a split
    /// </summary>
    /// <typeparam name="TList">The parameter list type</typeparam>
    /// <param name="node">The parameter list node</param>
    /// <param name="endOfLine">The end-of-line sequence to insert when splitting parameters</param>
    /// <returns>The parameter list with parameters on separate lines</returns>
    private TList EnsureParametersOnSeparateLines<TList>(TList node,
                                                         string endOfLine)
        where TList : BaseParameterListSyntax
    {
        if (node.Parameters.Count <= 1)
        {
            return node;
        }

        return EnsureSeparatorsHaveEndOfLine(node, node.Parameters, endOfLine);
    }

    /// <summary>
    /// Ensures that each separator in a separated syntax list has a trailing end-of-line trivia
    /// once two elements start on different lines or an element signals a split, including an element that
    /// attribute formatting later in this pass spreads over several lines (FMT-BREAK-012). It runs after the commas
    /// that start a line were moved behind their elements, so no separator starts a line here. A first element that a comment, a directive, or
    /// disabled text keeps off the line of the opening delimiter cannot join that line, starts its own line, and
    /// so makes the list multi-line, one element per line. The line break is appended to the separator's trailing
    /// trivia, behind any block comment there (<see cref="LineBreakTriviaUtilities.EndLineInFrontOf"/>); whitespace in
    /// front of it is kept as written, and the cleanup phase removes whitespace at the end of a line (FMT-BREAK-029)
    /// </summary>
    /// <typeparam name="TNode">The type of the containing syntax node</typeparam>
    /// <typeparam name="TElement">The type of the elements in the separated list</typeparam>
    /// <param name="node">The containing syntax node</param>
    /// <param name="list">The separated syntax list to process</param>
    /// <param name="endOfLine">The end-of-line sequence to add after separators that need splitting</param>
    /// <returns>The node with updated separators</returns>
    private TNode EnsureSeparatorsHaveEndOfLine<TNode, TElement>(TNode node,
                                                                 SeparatedSyntaxList<TElement> list,
                                                                 string endOfLine)
        where TNode : SyntaxNode
        where TElement : SyntaxNode
    {
        var hasElementSplitSignal = HasElementSplitSignal(list);

        if (LineBreakDetection.IsMultiLine(node) == false && hasElementSplitSignal == false)
        {
            return node;
        }

        var hasSeparatorLineBreak = false;
        var tokensToReplace = new List<SyntaxToken>();
        var replacementMap = new Dictionary<SyntaxToken, SyntaxToken>();

        for (var separatorIndex = 0; separatorIndex < list.SeparatorCount; separatorIndex++)
        {
            var separator = list.GetSeparator(separatorIndex);
            var nextElement = list[separatorIndex + 1];
            var nextFirstToken = nextElement.GetFirstToken();

            if (LineBreakTriviaUtilities.HasTrailingEndOfLine(separator)
                || LineBreakTriviaUtilities.HasLeadingEndOfLine(nextFirstToken))
            {
                hasSeparatorLineBreak = true;

                continue;
            }

            tokensToReplace.Add(separator);
            replacementMap[separator] = separator.WithTrailingTrivia(LineBreakTriviaUtilities.EndLineInFrontOf(separator, nextFirstToken, endOfLine));
        }

        if ((hasElementSplitSignal == false && hasSeparatorLineBreak == false) || tokensToReplace.Count == 0)
        {
            return node;
        }

        return node.ReplaceTokens(tokensToReplace, (original, _) => replacementMap[original]);
    }

    /// <summary>
    /// Determines whether any element in a separated list already signals that the outer list should split
    /// </summary>
    /// <typeparam name="TElement">The type of the elements in the separated list</typeparam>
    /// <param name="list">The separated syntax list to inspect</param>
    /// <returns><see langword="true"/> if any element already signals an outer split; otherwise, <see langword="false"/></returns>
    /// <remarks>
    /// An element signals the split when it starts a line, or when it spans lines as this pass leaves it
    /// (<see cref="SpansLinesAfterThisPass"/>): a line break that a later join of this pass removes counts for nothing
    /// (FMT-BREAK-061, FMT-BREAK-062), and an element that attribute formatting spreads over several lines signals the split
    /// </remarks>
    private bool HasElementSplitSignal<TElement>(SeparatedSyntaxList<TElement> list)
        where TElement : SyntaxNode
    {
        return list.Any(element => LineBreakTriviaUtilities.HasLeadingEndOfLine(element.GetFirstToken())
                                   || SpansLinesAfterThisPass(element));
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitAnonymousMethodExpression(AnonymousMethodExpressionSyntax node)
    {
        node = (AnonymousMethodExpressionSyntax)base.VisitAnonymousMethodExpression(node);

        return node?.ParameterList == null
                   ? node
                   : CollapseOwnedOpenParenToDeclarationLine(node, node.ParameterList);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        node = (ClassDeclarationSyntax)base.VisitClassDeclaration(node);

        return node?.ParameterList == null
                   ? node
                   : CollapseOwnedOpenParenToDeclarationLine(node, node.ParameterList);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitExtensionBlockDeclaration(ExtensionBlockDeclarationSyntax node)
    {
        node = (ExtensionBlockDeclarationSyntax)base.VisitExtensionBlockDeclaration(node);

        return node == null
                   ? null
                   : CollapseOwnedOpenParenToDeclarationLine(node, node.ParameterList);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitInterfaceDeclaration(InterfaceDeclarationSyntax node)
    {
        node = (InterfaceDeclarationSyntax)base.VisitInterfaceDeclaration(node);

        return node?.ParameterList == null
                   ? node
                   : CollapseOwnedOpenParenToDeclarationLine(node, node.ParameterList);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitStructDeclaration(StructDeclarationSyntax node)
    {
        node = (StructDeclarationSyntax)base.VisitStructDeclaration(node);

        return node?.ParameterList == null
                   ? node
                   : CollapseOwnedOpenParenToDeclarationLine(node, node.ParameterList);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitRecordDeclaration(RecordDeclarationSyntax node)
    {
        node = (RecordDeclarationSyntax)base.VisitRecordDeclaration(node);

        return node?.ParameterList == null
                   ? node
                   : CollapseOwnedOpenParenToDeclarationLine(node, node.ParameterList);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitUnionDeclaration(UnionDeclarationSyntax node)
    {
        node = (UnionDeclarationSyntax)base.VisitUnionDeclaration(node);

        return node?.ParameterList == null
                   ? node
                   : CollapseOwnedOpenParenToDeclarationLine(node, node.ParameterList);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitOperatorDeclaration(OperatorDeclarationSyntax node)
    {
        node = (OperatorDeclarationSyntax)base.VisitOperatorDeclaration(node);

        return node == null
                   ? null
                   : CollapseOwnedOpenParenToDeclarationLine(node, node.ParameterList);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitParenthesizedLambdaExpression(ParenthesizedLambdaExpressionSyntax node)
    {
        node = (ParenthesizedLambdaExpressionSyntax)base.VisitParenthesizedLambdaExpression(node);

        // The opening parenthesis joins the line of an explicit return type (FMT-BREAK-045), also inside a list element,
        // where ListElementInteriorJoinRewriter leaves this gap to this rewriter; without a return type, the gap in front of
        // the parenthesis belongs to the requirements that own it (FMT-BREAK-011, FMT-BREAK-015, FMT-BREAK-041)
        return node?.ReturnType == null
                   ? node
                   : CollapseOwnedOpenParenToDeclarationLine(node, node.ParameterList);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitArgumentList(ArgumentListSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (ArgumentListSyntax)base.VisitArgumentList(node);

        if (node == null)
        {
            return null;
        }

        node = CollapseFirstElementToSameLine(node, node.Arguments.Count > 0 ? node.Arguments[0].GetFirstToken() : default);
        node = LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine(node,
                                                                                static argumentList => argumentList.Arguments,
                                                                                _context.EndOfLine);

        return EnsureArgumentsOnSeparateLines(node, _context.EndOfLine);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The first base type joins the line of the base list's colon (FMT-BREAK-042), unless a comment, a directive, or
    /// disabled text in that gap keeps it below the colon (FMT-BREAK-001), and every comma that starts a line moves behind the
    /// base type in front of it (FMT-BREAK-038). The line breaks in front of the later base types stay as written
    /// </remarks>
    public override SyntaxNode VisitBaseList(BaseListSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (BaseListSyntax)base.VisitBaseList(node);

        if (node == null)
        {
            return null;
        }

        node = CollapseFirstElementToSameLine(node, node.Types.Count > 0 ? node.Types[0].GetFirstToken() : default);

        return LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine(node, static baseList => baseList.Types, _context.EndOfLine);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// The orderings stand on one line or on one line each (FMT-BREAK-075). The clause is wrapped when an ordering spans lines
    /// as this pass leaves it, when a comment, a directive, or disabled text keeps a line break behind a comma
    /// (FMT-BREAK-001), or when the wrap by width broke it (<see cref="WidthWrapMarks"/>, FMT-BREAK-088). A wrapped clause gets a line break behind every comma that has none and keeps the blank lines of the
    /// others; every other clause loses the line breaks behind its commas. The gap in front of a comma on a later line than its
    /// ordering's end holds only whitespace and line breaks, because the precheck refuses a comment, a directive, or disabled
    /// text there (FMT-UNSUP-009), and is joined in both cases. The gap in front of a comma on the ordering's line can hold a
    /// comment, and this method leaves that gap as it is
    /// </remarks>
    public override SyntaxNode VisitOrderByClause(OrderByClauseSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (OrderByClauseSyntax)base.VisitOrderByClause(node);

        if (node == null)
        {
            return null;
        }

        var orderings = node.Orderings;
        var gaps = orderings.GetSeparators()
                            .Select((comma,
                                     index) => (PreviousToken: orderings[index].GetLastToken(), Comma: comma, NextToken: orderings[index + 1].GetFirstToken()))
                            .ToList();
        var isWrapped = WidthWrapMarks.IsMarked(node)
                        || gaps.Exists(static gap => SyntaxTriviaUtilities.AreSeparatedByEndOfLine(gap.Comma, gap.NextToken)
                                                     && LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(gap.Comma, gap.NextToken))
                        || (gaps.Count > 0 && orderings.Any(SpansLinesAfterThisPass));
        var joinedGaps = gaps.Select(static gap => (gap.PreviousToken, Token: gap.Comma));
        Dictionary<SyntaxToken, SyntaxToken> lineBreaks = null;

        if (isWrapped)
        {
            lineBreaks = gaps.Where(static gap => SyntaxTriviaUtilities.AreSeparatedByEndOfLine(gap.Comma, gap.NextToken) == false)
                             .ToDictionary(static gap => gap.Comma,
                                           gap => gap.Comma.WithTrailingTrivia(LineBreakTriviaUtilities.AppendEndOfLine(gap.Comma.TrailingTrivia,
                                                                                                                        _context.EndOfLine)));
        }
        else
        {
            joinedGaps = joinedGaps.Concat(gaps.Select(static gap => (gap.Comma, gap.NextToken)));
        }

        return LineBreakTriviaUtilities.JoinGaps(node,
                                                 joinedGaps.Where(static gap => SyntaxTriviaUtilities.AreSeparatedByEndOfLine(gap.PreviousToken,
                                                                                                                              gap.Token)),
                                                 lineBreaks);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitBracketedArgumentList(BracketedArgumentListSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        var originalNode = node;

        node = (BracketedArgumentListSyntax)base.VisitBracketedArgumentList(node);

        if (node == null)
        {
            return null;
        }

        node = CollapseBracketedArgumentsToSingleLine(originalNode, node);

        return node;
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitAttributeArgumentList(AttributeArgumentListSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (AttributeArgumentListSyntax)base.VisitAttributeArgumentList(node);

        if (node == null)
        {
            return null;
        }

        node = CollapseFirstElementToSameLine(node, node.Arguments.Count > 0 ? node.Arguments[0].GetFirstToken() : default);
        node = LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine(node,
                                                                                static attributeArgumentList => attributeArgumentList.Arguments,
                                                                                _context.EndOfLine);

        return EnsureAttributeArgumentsOnSeparateLines(node, _context.EndOfLine);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitParameterList(ParameterListSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        var isParenthesizedLambdaParameterList = node.Parent is ParenthesizedLambdaExpressionSyntax;

        node = (ParameterListSyntax)base.VisitParameterList(node);

        if (node == null)
        {
            return null;
        }

        // A parenthesized lambda has no declaration in front of its parameter list: the gap in front of its opening
        // parenthesis belongs to the code around the lambda, which joins it or leaves it as written (FMT-BREAK-011)
        if (isParenthesizedLambdaParameterList == false)
        {
            node = CollapseOpenParenToDeclarationLine(node);
        }

        node = CollapseFirstElementToSameLine(node, node.Parameters.Count > 0 ? node.Parameters[0].GetFirstToken() : default);
        node = LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine(node,
                                                                                static parameterList => parameterList.Parameters,
                                                                                _context.EndOfLine);
        node = CollapseCloseParenToParameterLine(node);

        return EnsureParametersOnSeparateLines(node, _context.EndOfLine);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitBracketedParameterList(BracketedParameterListSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (BracketedParameterListSyntax)base.VisitBracketedParameterList(node);

        if (node == null)
        {
            return null;
        }

        // A wrapped indexer parameter list is joined onto one line unless a comment, a directive, or disabled text
        // inside it, or a parameter that still spans lines once this pass is done, keeps it apart (FMT-BREAK-058)
        if (LineBreakDetection.IsMultiLine(node)
            && CanSafelyCollapseInteriorList(node, node.Parameters))
        {
            return JoinDelimitedListOntoOneLine(node,
                                                static bracketedParameterList => bracketedParameterList.Parameters,
                                                static bracketedParameterList => bracketedParameterList.CloseBracketToken);
        }

        // A list that is not joined is laid out as every other parameter list: it hugs its declaration (FMT-BREAK-011);
        // its opening bracket joins `this` where the indexer declaration is visited. Its parameters decide whether it is
        // multi-line: a line break behind the opening bracket alone leaves it on one line (FMT-BREAK-012)
        node = CollapseFirstElementToSameLine(node, node.Parameters.Count > 0 ? node.Parameters[0].GetFirstToken() : default);
        node = LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine(node,
                                                                                static bracketedParameterList => bracketedParameterList.Parameters,
                                                                                _context.EndOfLine);
        node = CollapseCloseParenToParameterLine(node);

        return EnsureParametersOnSeparateLines(node, _context.EndOfLine);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitTypeArgumentList(TypeArgumentListSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (TypeArgumentListSyntax)base.VisitTypeArgumentList(node);

        return node == null
                   ? null
                   : CollapseDelimitedListToSingleLine(node,
                                                       static typeArgumentList => typeArgumentList.Arguments,
                                                       static typeArgumentList => typeArgumentList.GreaterThanToken);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitTypeParameterList(TypeParameterListSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (TypeParameterListSyntax)base.VisitTypeParameterList(node);

        return node == null
                   ? null
                   : CollapseDelimitedListToSingleLine(node,
                                                       static typeParameterList => typeParameterList.Parameters,
                                                       static typeParameterList => typeParameterList.GreaterThanToken);
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitFunctionPointerParameterList(FunctionPointerParameterListSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        node = (FunctionPointerParameterListSyntax)base.VisitFunctionPointerParameterList(node);

        return node == null
                   ? null
                   : CollapseDelimitedListToSingleLine(node,
                                                       static functionPointerParameterList => functionPointerParameterList.Parameters,
                                                       static functionPointerParameterList => functionPointerParameterList.GreaterThanToken);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// An interpolation that cannot hold a line break stays as written (FMT-BREAK-044). Its lists are not laid out, so a line
    /// break the phase withholds there does not count for a list around the interpolated string
    /// (<see cref="SpansLinesAfterThisPass"/>)
    /// </remarks>
    public override SyntaxNode VisitInterpolation(InterpolationSyntax node)
    {
        return StringInterpolationUtilities.IsInsideSingleLineInterpolation(node, _context.LanguageVersion)
                   ? node
                   : base.VisitInterpolation(node);
    }

    #endregion // CSharpSyntaxVisitor
}