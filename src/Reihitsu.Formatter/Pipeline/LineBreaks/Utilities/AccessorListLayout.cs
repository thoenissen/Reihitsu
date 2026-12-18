using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

/// <summary>
/// Lays out the accessor list of a property or an indexer: a simple auto-accessor list collapses to a single
/// line on the line the declaration ends on, an auto-accessor list with an attribute on an accessor stays on the line of a
/// declaration that is on one line, and every other accessor list is laid out over several lines with each accessor
/// starting its own line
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
    /// Lays out the accessor list of the given property or indexer declaration, apart from an auto-accessor list with an
    /// attribute on an accessor, which <see cref="ApplyToAttributedAccessorList"/> lays out
    /// </summary>
    /// <typeparam name="TNode">The declaration type</typeparam>
    /// <param name="node">The property or indexer declaration</param>
    /// <returns>The declaration with its accessor list laid out</returns>
    /// <remarks>
    /// An unattributed auto-accessor list collapses onto the line the declaration ends on, the line of the token in front
    /// of its opening brace, whether the declaration is on one line or stays over several lines, so the lines in front of
    /// that token do not count (FMT-BREAK-024). The precheck refuses an input with a comment, a directive, or disabled text
    /// in the gap in front of the opening brace of such a list (FMT-UNSUP-025), so the collapse never meets one there. The
    /// initializer of a property follows the accessor list and is laid out by other subphases, so a multi-line initializer
    /// does not keep the list apart. An attribute on an accessor makes the auto-accessor list no longer simple: whether it
    /// stays on the declaration's line depends on the lines the phase gives the declaration, which rewriters that run after
    /// this layout still join, so this method leaves such a list as it is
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
            return SyntaxNodeUtilities.HasAttributedAccessor(accessorList)
                       ? node
                       : CollapseAutoAccessorList(node);
        }

        return LayOutOverSeveralLines(node);
    }

    /// <summary>
    /// Lays out an auto-accessor list with an attribute on an accessor: it stays on its line while the declaration, from its
    /// first token behind its own attribute lists through the list's closing brace, is on one line, and is laid out over
    /// several lines otherwise (FMT-BREAK-024). Every other accessor list is returned unchanged
    /// </summary>
    /// <typeparam name="TNode">The declaration type</typeparam>
    /// <param name="node">The property or indexer declaration</param>
    /// <returns>The declaration with its attributed accessor list laid out</returns>
    /// <remarks>
    /// The accessor pass of the attribute placement calls this after the rewriters of the phase that join line breaks have
    /// run, and before it shapes and places the accessors' attribute lists. The declaration is judged on the lines the phase
    /// gives it at that point: a line break the phase still holds counts, also one it removes afterwards, and the placement
    /// then works on a list that is either single-line or laid out. What follows the list, such as an initializer, does not
    /// count
    /// </remarks>
    public TNode ApplyToAttributedAccessorList<TNode>(TNode node)
        where TNode : BasePropertyDeclarationSyntax
    {
        var accessorList = node.AccessorList;

        if (accessorList == null
            || accessorList.OpenBraceToken.IsMissing
            || LineBreakDetection.ShouldNormalizeAccessorListBraces(accessorList)
            || SyntaxNodeUtilities.HasAttributedAccessor(accessorList) == false
            || SyntaxNodeUtilities.IsSingleLineExcludingAttributeLists(node))
        {
            return node;
        }

        return LayOutOverSeveralLines(node);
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

    /// <summary>
    /// Lays out an accessor list over several lines: its braces on lines of their own and each accessor starting its own line
    /// </summary>
    /// <typeparam name="TNode">The declaration type</typeparam>
    /// <param name="node">The property or indexer declaration with an accessor list</param>
    /// <returns>The declaration with its accessor list over several lines</returns>
    private TNode LayOutOverSeveralLines<TNode>(TNode node)
        where TNode : BasePropertyDeclarationSyntax
    {
        node = _bracePlacer.NormalizeOwnedBraces(node,
                                                 static declaration => declaration.AccessorList.OpenBraceToken,
                                                 static declaration => declaration.AccessorList.CloseBraceToken);

        return _bracePlacer.EnsureAccessorsStartOnSeparateLines(node, static declaration => declaration.AccessorList);
    }

    #endregion // Methods
}