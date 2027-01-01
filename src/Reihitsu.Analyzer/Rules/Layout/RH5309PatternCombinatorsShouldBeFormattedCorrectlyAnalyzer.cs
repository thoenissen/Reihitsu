using System.Collections.Generic;
using System.Runtime.CompilerServices;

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
/// RH5309: Pattern combinators should be formatted correctly
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5309";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The joined-construct fact (FMT-PIPE-024) of every node a search for it has passed. Chains of one expression stand below
    /// the same ancestors, which nest as deep as the expression has operands, so each ancestor is searched only once
    /// </summary>
    private static readonly ConditionalWeakTable<SyntaxNode, StrongBox<bool>> _joinedConstructFacts = new();

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a node is a pattern or a part of one that holds further patterns
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns><see langword="true"/> if the node is a pattern, a subpattern, or a pattern clause</returns>
    private static bool IsPartOfPattern(SyntaxNode node)
    {
        return node is PatternSyntax or SubpatternSyntax or PositionalPatternClauseSyntax or PropertyPatternClauseSyntax;
    }

    /// <summary>
    /// Determines whether a binary pattern lies inside another one, at any depth
    /// </summary>
    /// <param name="pattern">Binary pattern</param>
    /// <returns><see langword="true"/> if another binary pattern holds the pattern</returns>
    private static bool LiesInBinaryPattern(BinaryPatternSyntax pattern)
    {
        var parent = pattern.Parent;

        while (parent is not BinaryPatternSyntax
               && IsPartOfPattern(parent))
        {
            parent = parent.Parent;
        }

        return parent is BinaryPatternSyntax;
    }

    /// <summary>
    /// Determines whether two tokens of the document stand on different lines
    /// </summary>
    /// <param name="openToken">Opening token</param>
    /// <param name="closeToken">Closing token</param>
    /// <returns><see langword="true"/> if the tokens stand on different lines</returns>
    private static bool StandOnDifferentLines(SyntaxToken openToken, SyntaxToken closeToken)
    {
        return SyntaxTokenPositionUtilities.GetLine(openToken) != SyntaxTokenPositionUtilities.GetLine(closeToken);
    }

    /// <summary>
    /// Determines whether a combinator stands above the delimiter of a right pattern that starts a line of its own
    /// (FMT-BREAK-022), with no comment, directive, or disabled text between the two (RH5309-003)
    /// </summary>
    /// <param name="binary">Binary pattern of the combinator</param>
    /// <param name="isIntroducedByCaseLabel">Whether a <c>case</c> label introduces the chain</param>
    /// <returns><see langword="true"/> if the delimiter stands on its own line rightly</returns>
    private static bool StandsAboveOwnLineDelimiter(BinaryPatternSyntax binary, bool isIntroducedByCaseLabel)
    {
        var rightFirstToken = binary.Right.GetFirstToken();

        return SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(binary.OperatorToken, rightFirstToken) == false
               && PatternLineStartUtilities.StartsOwnLineBehindCombinator(rightFirstToken, isIntroducedByCaseLabel, StandOnDifferentLines);
    }

    /// <summary>
    /// Gets the column of every combinator of a chain (RH5309-002): that of the <c>is</c> when the chain is the pattern of an
    /// <c>is</c> expression, and otherwise that of the first token of the combinator's own left pattern
    /// </summary>
    /// <param name="chain">Binary patterns of the chain, in text order</param>
    /// <param name="isPattern">The <c>is</c> expression whose pattern the chain is, or <see langword="null"/></param>
    /// <returns>The columns, by binary pattern</returns>
    private static Dictionary<BinaryPatternSyntax, int> GetColumns(List<BinaryPatternSyntax> chain, IsPatternExpressionSyntax isPattern)
    {
        var columns = new Dictionary<BinaryPatternSyntax, int>();
        var isColumn = isPattern == null
                           ? 0
                           : SyntaxTokenPositionUtilities.GetColumn(isPattern.IsKeyword);

        foreach (var binary in chain)
        {
            // A left operand that is a binary pattern starts with the same token and stands in front in the chain, so the first
            // token of a long chain is searched only once
            if (isPattern != null)
            {
                columns[binary] = isColumn;
            }
            else if (binary.Left is BinaryPatternSyntax left)
            {
                columns[binary] = columns[left];
            }
            else
            {
                columns[binary] = SyntaxTokenPositionUtilities.GetColumn(binary.Left.GetFirstToken());
            }
        }

        return columns;
    }

    /// <summary>
    /// Determines whether a chain stands in a <c>for</c> header or a tuple, where only a line break wraps it (RH5309-004). The
    /// search ends at the first node whose answer an earlier search has found
    /// </summary>
    /// <param name="chainRoot">Outermost binary pattern of the chain</param>
    /// <returns><see langword="true"/> if the chain stands in such a construct</returns>
    private static bool IsInJoinedConstruct(BinaryPatternSyntax chainRoot)
    {
        var passedNodes = new List<SyntaxNode>();
        SyntaxNode node = chainRoot;
        StrongBox<bool> fact;

        while (_joinedConstructFacts.TryGetValue(node, out fact) == false)
        {
            passedNodes.Add(node);

            if (JoinedConstructScopeUtilities.DecideFromParent(node) is { } isJoined)
            {
                fact = new StrongBox<bool>(isJoined);

                break;
            }

            node = node.Parent;
        }

        foreach (var passedNode in passedNodes)
        {
            _joinedConstructFacts.GetValue(passedNode, _ => fact);
        }

        return fact.Value;
    }

    /// <summary>
    /// Analyzing the chains of an outermost binary pattern and of every pattern inside it
    /// </summary>
    /// <param name="context">Context</param>
    private void OnBinaryPattern(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not BinaryPatternSyntax pattern
            || LiesInBinaryPattern(pattern)
            || SyntaxNodeUtilities.IsSingleLine(pattern))
        {
            return;
        }

        foreach (var chainRoot in pattern.DescendantNodesAndSelf(IsPartOfPattern)
                                         .OfType<BinaryPatternSyntax>()
                                         .Where(static binary => binary.Parent is not BinaryPatternSyntax))
        {
            CheckChain(context, chainRoot);
        }
    }

    /// <summary>
    /// Checks every combinator of a chain
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="chainRoot">Outermost binary pattern of the chain</param>
    private void CheckChain(SyntaxNodeAnalysisContext context, BinaryPatternSyntax chainRoot)
    {
        var chain = PatternChainUtilities.GetChain(chainRoot);
        var columns = GetColumns(chain, chainRoot.Parent as IsPatternExpressionSyntax);
        var isIntroducedByCaseLabel = PatternLineStartUtilities.IsIntroducedByCaseLabel(chainRoot, false);
        var isWrapped = PatternChainUtilities.HasLineBreakNextToCombinator(chain)
                        || (PatternChainUtilities.HasMultiLinePatternNextToCombinator(chain, StandOnDifferentLines)
                            && IsInJoinedConstruct(chainRoot) == false);

        foreach (var binary in chain)
        {
            // A line break inside a comment separates no tokens, so a token behind the end of a comment stands on the line on which
            // the comment starts (SHARED-COMMENT-012). The tokens next to the combinator are read instead of the spans of the
            // patterns, because the start of a span is searched through every left pattern of a long chain
            var isBelowLeft = SyntaxTriviaUtilities.AreSeparatedByEndOfLine(binary.Left.GetLastToken(), binary.OperatorToken);
            var isAboveRight = SyntaxTriviaUtilities.AreSeparatedByEndOfLine(binary.OperatorToken, binary.Right.GetFirstToken());
            var isMisplaced = isBelowLeft
                                  ? CommentPositionUtilities.StartsLineInColumn(binary.OperatorToken, columns[binary]) == false
                                    || (isAboveRight
                                        && StandsAboveOwnLineDelimiter(binary, isIntroducedByCaseLabel) == false)
                                  : isAboveRight || isWrapped;

            if (isMisplaced)
            {
                context.ReportDiagnostic(CreateDiagnostic(binary.OperatorToken.GetLocation()));
            }
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnBinaryPattern, SyntaxKind.AndPattern, SyntaxKind.OrPattern);
    }

    #endregion // DiagnosticAnalyzer
}