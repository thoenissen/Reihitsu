using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

/// <summary>
/// Lays out the accessor list of a property or an indexer: a simple auto-accessor list collapses to a single
/// line on the line the declaration ends on, a single-line declaration whose auto accessors carry attributes stays
/// on its line, and every other accessor list is laid out over several lines with each accessor starting its own line
/// </summary>
internal sealed class AccessorListLayout
{
    #region Fields

    /// <summary>
    /// The brace placer
    /// </summary>
    private readonly BracePlacer _bracePlacer;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="bracePlacer">The brace placer</param>
    public AccessorListLayout(BracePlacer bracePlacer)
    {
        _bracePlacer = bracePlacer;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Lays out the accessor list of the given property or indexer declaration
    /// </summary>
    /// <typeparam name="TNode">The declaration type</typeparam>
    /// <param name="node">The property or indexer declaration</param>
    /// <returns>The declaration with its accessor list laid out</returns>
    /// <remarks>
    /// An attribute on an accessor makes the auto-accessor list no longer simple: RH5530/RH5531 own that
    /// accessor's attribute layout instead, so the list is never collapsed. It stays on its line while the
    /// declaration occupies a single line — the same condition under which <c>AttributeTargetFormattingRewriter</c>
    /// keeps the accessor attributes inline — and is laid out like every other list otherwise, so the attribute
    /// placement that follows never meets a list that is neither single-line nor laid out. An unattributed list
    /// collapses onto the line the declaration ends on, the line of the token in front of its opening brace, whether
    /// the declaration is on one line or stays over several lines, so the lines in front of that token do not count
    /// (FMT-BREAK-024). A comment, a directive, or disabled text in the gap in front of the opening brace
    /// (<see cref="SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia"/>) is not crossed: such a list is laid out
    /// like every other list. The initializer of a property follows the accessor list and is laid out by other
    /// subphases, so a multi-line initializer does not keep the list apart.
    /// </remarks>
    public TNode Apply<TNode>(TNode node)
        where TNode : BasePropertyDeclarationSyntax
    {
        var accessorList = node.AccessorList;

        if (accessorList == null || accessorList.OpenBraceToken.IsMissing)
        {
            return node;
        }

        if (LineBreakDetection.ShouldNormalizeAccessorListBraces(accessorList) == false)
        {
            if (SyntaxNodeUtilities.HasAttributedAccessor(accessorList))
            {
                if (SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists(node))
                {
                    return node;
                }
            }
            else if (SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(SyntaxTokenNavigationUtilities.GetPreviousToken(accessorList.OpenBraceToken),
                                                                           accessorList.OpenBraceToken) == false)
            {
                return CollapseAutoAccessorList(node);
            }
        }

        node = _bracePlacer.NormalizeOwnedBraces(node,
                                                 static declaration => declaration.AccessorList.OpenBraceToken,
                                                 static declaration => declaration.AccessorList.CloseBraceToken);

        return _bracePlacer.EnsureAccessorsStartOnSeparateLines(node, static declaration => declaration.AccessorList);
    }

    /// <summary>
    /// Collapses a multi-line auto-accessor list to a single line. Each join writes the minimal separator (FMT-BREAK-031),
    /// so modifiers such as <c>protected</c> and <c>internal</c> on two lines stay two keywords, and every gap that is
    /// already on one line keeps its whitespace; the spaces inside the list are the horizontal-spacing phase's
    /// (FMT-SPACE-022)
    /// </summary>
    /// <typeparam name="TNode">The declaration type</typeparam>
    /// <param name="node">The property or indexer declaration with an auto-accessor list that holds no comment, no directive, and no accessor attribute</param>
    /// <returns>The declaration with a single-line accessor list</returns>
    private static TNode CollapseAutoAccessorList<TNode>(TNode node)
        where TNode : BasePropertyDeclarationSyntax
    {
        var updatedNode = LineBreakTriviaUtilities.CollapseTokenToSameLine(node, node.AccessorList.OpenBraceToken);

        updatedNode = CollapseAccessorTokensToSingleLine(updatedNode);

        return LineBreakTriviaUtilities.CollapseTokenToSameLine(updatedNode, updatedNode.AccessorList.CloseBraceToken);
    }

    /// <summary>
    /// Collapses each accessor's modifiers, keyword, and semicolon onto the accessor line. The accessors carry no attribute
    /// lists: a list with an attributed accessor is never collapsed
    /// </summary>
    /// <typeparam name="TNode">The declaration type</typeparam>
    /// <param name="updatedNode">The declaration whose accessors are collapsed</param>
    /// <returns>The declaration with each accessor collapsed onto a single line</returns>
    private static TNode CollapseAccessorTokensToSingleLine<TNode>(TNode updatedNode)
        where TNode : BasePropertyDeclarationSyntax
    {
        for (var accessorIndex = 0; accessorIndex < updatedNode.AccessorList.Accessors.Count; accessorIndex++)
        {
            var accessor = updatedNode.AccessorList.Accessors[accessorIndex];

            // Modifiers precede the keyword, so an accessor such as "private set;" carries the line break and the
            // indentation on its modifier rather than on its keyword. Collapsing only the keyword would leave that
            // indentation behind as stray spacing that a second pass has to clean up.
            for (var modifierIndex = 0; modifierIndex < accessor.Modifiers.Count; modifierIndex++)
            {
                updatedNode = LineBreakTriviaUtilities.CollapseTokenToSameLine(updatedNode, accessor.Modifiers[modifierIndex]);
                accessor = updatedNode.AccessorList.Accessors[accessorIndex];
            }

            updatedNode = LineBreakTriviaUtilities.CollapseTokenToSameLine(updatedNode, accessor.Keyword);
            accessor = updatedNode.AccessorList.Accessors[accessorIndex];

            if (accessor.SemicolonToken.IsMissing == false)
            {
                updatedNode = LineBreakTriviaUtilities.CollapseTokenToSameLine(updatedNode, accessor.SemicolonToken);
            }
        }

        return updatedNode;
    }

    #endregion // Methods
}