using System.Collections.Generic;

using Microsoft.CodeAnalysis;

namespace Reihitsu.Analyzer.Rules.Clarity;

/// <summary>
/// What <see cref="RH3002OperatorSpanUtilities"/> has already read of one syntax tree
/// </summary>
internal sealed class RH3002OperatorSpanCache
{
    #region Properties

    /// <summary>
    /// Operator positions of the spans already scanned, by the node that owns the span and its opening bracket
    /// </summary>
    internal Dictionary<(SyntaxNode BracketOwner, SyntaxToken Opener), (List<int> LessThanPositions, int LatestJoiningGreaterThan)> Spans { get; } = [];

    /// <summary>
    /// Own bracket tokens of the nodes already looked at
    /// </summary>
    internal Dictionary<SyntaxNode, List<SyntaxToken>> Brackets { get; } = [];

    /// <summary>
    /// Links of the nodes already looked at: the owner of the nearest bracket pair or holder around the node, its opening bracket, and the nearest enclosing opening parenthesis
    /// </summary>
    internal Dictionary<SyntaxNode, (SyntaxNode SpanOwner, SyntaxToken Opener, int EnclosingOpener, bool IsInStructuredTrivia)> Ancestries { get; } = [];

    /// <summary>
    /// Answers already given for the spans above a link, by link and enclosing opening parenthesis
    /// </summary>
    internal Dictionary<(SyntaxNode SpanOwner, SyntaxToken Opener, int EnclosingOpener), bool> SpansAbove { get; } = [];

    #endregion // Properties
}