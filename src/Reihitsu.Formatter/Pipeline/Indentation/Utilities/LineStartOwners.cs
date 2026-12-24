using System.Collections.Generic;
using System.Runtime.CompilerServices;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.Indentation.Utilities;

/// <summary>
/// Names, for each token that is first on its line, the innermost construct around it that lays out the lines inside it, as
/// decided by <see cref="ConstructDelimiterUtilities.IsOwningConstruct"/>. The tree is walked once, so the lists around a line
/// need not look at the code between them and the line each for itself
/// </summary>
internal sealed class LineStartOwners
{
    #region Fields

    /// <summary>
    /// The owners of each tree, collected once per tree
    /// </summary>
    private static readonly ConditionalWeakTable<SyntaxTree, LineStartOwners> _owners = new();

    /// <summary>
    /// The tokens that are first on their line, in text order, each with its line and its owner
    /// </summary>
    private readonly List<(SyntaxToken Token, int Line, SyntaxNode Owner)> _lineStarts = [];

    /// <summary>
    /// The innermost owning construct at or around each node already asked, or <see langword="null"/>
    /// </summary>
    private readonly Dictionary<SyntaxNode, SyntaxNode> _ownersByNode = [];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="tree">The syntax tree</param>
    private LineStartOwners(SyntaxTree tree)
    {
        foreach (var token in tree.GetRoot().DescendantTokens().Where(LayoutComputer.IsFirstOnLine))
        {
            _lineStarts.Add((token, LayoutComputer.GetLine(token), FindOwner(token)));
        }

        _ownersByNode.Clear();
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the owners of a syntax tree
    /// </summary>
    /// <param name="tree">The syntax tree</param>
    /// <returns>The owners</returns>
    public static LineStartOwners For(SyntaxTree tree)
    {
        return _owners.GetValue(tree, static syntaxTree => new LineStartOwners(syntaxTree));
    }

    /// <summary>
    /// Gets the lines that start inside an element behind its first token and that no construct inside the element lays out
    /// </summary>
    /// <param name="element">The element</param>
    /// <returns>The 0-based line numbers, in text order</returns>
    public IEnumerable<int> GetLinesOf(SyntaxNode element)
    {
        var span = element.Span;

        for (var index = FindFirstBehind(span.Start); index < _lineStarts.Count && _lineStarts[index].Token.SpanStart < span.End; index++)
        {
            if (IsInside(_lineStarts[index].Owner, element) == false)
            {
                yield return _lineStarts[index].Line;
            }
        }
    }

    /// <summary>
    /// Determines whether a construct around a token of an element stands inside the element
    /// </summary>
    /// <param name="owner">The construct, or <see langword="null"/></param>
    /// <param name="element">The element</param>
    /// <returns><see langword="true"/> if the construct is a node inside the element; the element itself is not</returns>
    private static bool IsInside(SyntaxNode owner, SyntaxNode element)
    {
        if (owner == null
            || element.FullSpan.Contains(owner.FullSpan) == false)
        {
            return false;
        }

        if (owner.FullSpan != element.FullSpan)
        {
            return true;
        }

        // Of two nodes with the same code, the one further up is the outer one
        for (var node = owner.Parent; node != null && node.FullSpan == element.FullSpan; node = node.Parent)
        {
            if (node == element)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Finds the innermost construct around a token that lays out the token's line. The answer of every node on the way up is
    /// remembered, so the nodes of the tree are walked once
    /// </summary>
    /// <param name="token">The token</param>
    /// <returns>The construct, or <see langword="null"/> when there is none</returns>
    private SyntaxNode FindOwner(SyntaxToken token)
    {
        // A collection expression owns every line inside it but the one its opening bracket starts
        var first = token.Parent is CollectionExpressionSyntax collection && token == collection.OpenBracketToken
                        ? collection.Parent
                        : token.Parent;
        var walked = new List<SyntaxNode>();
        SyntaxNode owner = null;

        for (var node = first; node != null; node = node.Parent)
        {
            if (_ownersByNode.TryGetValue(node, out owner))
            {
                break;
            }

            walked.Add(node);

            if (ConstructDelimiterUtilities.IsOwningConstruct(node, token))
            {
                owner = node;

                break;
            }
        }

        foreach (var node in walked)
        {
            _ownersByNode[node] = owner;
        }

        return owner;
    }

    /// <summary>
    /// Finds the first token in the list that starts behind a position
    /// </summary>
    /// <param name="position">The position</param>
    /// <returns>The index of the token, or the number of tokens when none does</returns>
    private int FindFirstBehind(int position)
    {
        var low = 0;
        var high = _lineStarts.Count;

        while (low < high)
        {
            var middle = (low + high) / 2;

            if (_lineStarts[middle].Token.SpanStart > position)
            {
                high = middle;
            }
            else
            {
                low = middle + 1;
            }
        }

        return low;
    }

    #endregion // Methods
}