using System.Collections.Generic;

using Microsoft.CodeAnalysis.Text;

using Reihitsu.Formatter.Data;

namespace Reihitsu.Formatter.Pipeline.Core.WidthWrap;

/// <summary>
/// A line whose code is longer than the maximum line length. It receives the break points of which it is a line, in the order of
/// a walk that reaches every construct before the constructs inside it, and selects the ones that break
/// </summary>
internal sealed class OverlongLine
{
    #region Fields

    /// <summary>
    /// The break points the line received
    /// </summary>
    private readonly List<WidthConstruct> _breakPoints = [];

    /// <summary>
    /// The position of the first character on the line that belongs to code and is no whitespace in front of it
    /// </summary>
    private readonly int _codeStart;

    /// <summary>
    /// The position at which the code of the line ends
    /// </summary>
    private readonly int _codeEnd;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="span">The span of the line, without its line break</param>
    /// <param name="codeStart">The position of the first character on the line that belongs to code and is no whitespace in front of it</param>
    /// <param name="codeEnd">The position at which the code of the line ends</param>
    /// <param name="startsInsideToken">Whether the line starts inside a token, so the layout does not indent it</param>
    public OverlongLine(TextSpan span, int codeStart, int codeEnd, bool startsInsideToken)
    {
        Span = span;
        StartsInsideToken = startsInsideToken;
        _codeStart = codeStart;
        _codeEnd = codeEnd;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// The span of the line, without its line break
    /// </summary>
    public TextSpan Span { get; }

    /// <summary>
    /// Whether the line starts inside a token, so the layout does not indent it
    /// </summary>
    public bool StartsInsideToken { get; }

    /// <summary>
    /// The number of pairs of braces around the line whose code is indented by one level each
    /// </summary>
    public int BraceDepth { get; set; }

    /// <summary>
    /// Whether the line lies inside a break point as a whole. No construct behind that one in the walk can break first on the line,
    /// so the line receives none of them; what they move lies inside that break point or behind it on its last line
    /// </summary>
    public bool IsCovered { get; private set; }

    /// <summary>
    /// The break points of the line the walk reached
    /// </summary>
    public IReadOnlyList<WidthConstruct> BreakPoints => _breakPoints;

    /// <summary>
    /// The leftmost column in which the layout can put code of the line that starts a line
    /// </summary>
    private int MinimumColumn => BraceDepth * FormattingContext.IndentSize;

    /// <summary>
    /// The leftmost column in which the code the line starts with can stand: the text of a string literal is not indented, and
    /// that of a raw string literal moves with the literal
    /// </summary>
    private int MinimumStartColumn => StartsInsideToken ? 0 : MinimumColumn;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Adds a break point of the line
    /// </summary>
    /// <param name="construct">The break point</param>
    public void Add(WidthConstruct construct)
    {
        _breakPoints.Add(construct);
        IsCovered = construct.Span.Start <= Span.Start
                    && construct.Span.End >= Span.End;
    }

    /// <summary>
    /// Selects the break points of the line that break: the one that breaks first (FMT-BREAK-079 to FMT-BREAK-081, FMT-BREAK-098)
    /// and, as long as the resulting lines are longer than the maximum in every column in which the layout can put them, the ones
    /// that break after it. Breaking those now saves a run of the phases for each of them and changes no output. A line that a
    /// break can move has no first one, as its column is not known, and only breaks when it is too long in every column. What is
    /// not certain is left to the next run
    /// </summary>
    /// <param name="outermost">The break points of the document that lie inside no other one, in text order</param>
    /// <param name="brokenConstructs">The break points that already break; receives the selected ones</param>
    /// <param name="isMoved">Whether a break can move the line</param>
    /// <param name="keepsBreakPointsInFront">Whether a break point in front of a selected one waits for the next run</param>
    /// <param name="maximumLineLength">The maximum line length</param>
    /// <returns>The selected break points</returns>
    public List<WidthConstruct> SelectBreakPoints(List<WidthConstruct> outermost,
                                                  HashSet<WidthConstruct> brokenConstructs,
                                                  bool isMoved,
                                                  bool keepsBreakPointsInFront,
                                                  int maximumLineLength)
    {
        var selected = new List<WidthConstruct>();
        var pieces = new Stack<LinePiece>();
        var isMeasured = isMoved == false && _breakPoints.Exists(brokenConstructs.Contains) == false;

        PushPieces(CreatePiece(isMeasured), outermost, brokenConstructs, pieces);

        while (pieces.Count > 0)
        {
            var piece = pieces.Pop();

            // Code behind a construct that goes on from the line in front can still be cut off from it by a break in that construct
            if (isMeasured == false
                && piece.BreakPoints.Count > 1
                && piece.BreakPoints[0].Span.Start < Span.Start)
            {
                piece.StartAt(piece.BreakPoints[0].Span.End, MinimumColumn);
            }

            if (piece.BreakPoints.Count == 0
                || piece.Length <= maximumLineLength)
            {
                continue;
            }

            var breakPoint = SelectFirst(piece.BreakPoints);

            isMeasured = false;
            selected.Add(breakPoint);
            brokenConstructs.Add(breakPoint);
            RemoveSelected(piece, breakPoint, keepsBreakPointsInFront);
            PushPieces(piece, [breakPoint], brokenConstructs, pieces);
        }

        return selected;
    }

    /// <summary>
    /// Selects the break point that breaks first of those that lie inside no other one: the parameter list of a primary
    /// constructor (FMT-BREAK-081), or else the last one (FMT-BREAK-079, FMT-BREAK-080), but one in the pattern of a <c>case</c>
    /// label before those in the label's guard (FMT-BREAK-098)
    /// </summary>
    /// <param name="breakPoints">The break points, in text order; at least one</param>
    /// <returns>The break point</returns>
    private static WidthConstruct SelectFirst(List<WidthConstruct> breakPoints)
    {
        var last = breakPoints[breakPoints.Count - 1];

        if (last.Surroundings.GuardedLabel is { } label)
        {
            var inFrontOfGuard = breakPoints.FindLast(breakPoint => breakPoint.Span.Start < label.WhenClause.SpanStart);

            return inFrontOfGuard?.Span.Start >= label.Pattern.SpanStart
                       ? inFrontOfGuard
                       : last;
        }

        // Nothing on its line that can be wrapped stands in front of such a parameter list
        return breakPoints[0].BreaksFirst
                   ? breakPoints[0]
                   : last;
    }

    /// <summary>
    /// Finds the first of the items in text order that satisfies a condition every item behind it satisfies as well
    /// </summary>
    /// <typeparam name="TItem">The type of the items</typeparam>
    /// <param name="items">The items</param>
    /// <param name="isBehind">The condition</param>
    /// <returns>The index of the item, or the number of items when none satisfies the condition</returns>
    private static int FindFirst<TItem>(IReadOnlyList<TItem> items, Func<TItem, bool> isBehind)
    {
        var low = 0;
        var high = items.Count;

        while (low < high)
        {
            var middle = (low + high) / 2;

            if (isBehind(items[middle]))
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

    /// <summary>
    /// Creates the piece that is the whole line
    /// </summary>
    /// <param name="isMeasured">Whether the line keeps its column, or else can stand in any column the layout can put it in</param>
    /// <returns>The piece, still without break points</returns>
    private LinePiece CreatePiece(bool isMeasured)
    {
        if (isMeasured)
        {
            return new LinePiece(Span.Start, _codeEnd, 0, []);
        }

        return new LinePiece(_codeStart, _codeEnd, MinimumStartColumn, []);
    }

    /// <summary>
    /// Takes a selected break point from its piece, together with the code whose line depends on the break: the code behind the
    /// construct, and the code in front of the delimiter of a list that gets one element per line because of the break
    /// </summary>
    /// <param name="piece">The piece</param>
    /// <param name="breakPoint">The break point</param>
    /// <param name="keepsBreakPointsInFront">Whether a break point in front of the selected one waits for the next run</param>
    private void RemoveSelected(LinePiece piece, WidthConstruct breakPoint, bool keepsBreakPointsInFront)
    {
        piece.EndAt(breakPoint.Span.End);

        if (breakPoint.Surroundings.ElementSpan is { } elementSpan)
        {
            piece.StartAt(elementSpan.Start, MinimumColumn);
        }

        if (keepsBreakPointsInFront)
        {
            piece.BreakPoints.Clear();
        }
        else
        {
            piece.BreakPoints.RemoveAt(piece.BreakPoints.Count - 1);
        }

        // A construct that starts on a line in front moves this line when it breaks
        if (breakPoint.Span.Start < Span.Start)
        {
            piece.StartAt(_codeStart, MinimumStartColumn);
        }
    }

    /// <summary>
    /// Splits a piece at the gaps of the constructs that break, and gives every resulting piece its break points
    /// </summary>
    /// <param name="piece">The piece</param>
    /// <param name="constructs">The constructs behind the break points the piece already has, in text order</param>
    /// <param name="brokenConstructs">The break points that already break</param>
    /// <param name="pieces">Receives the pieces</param>
    private void PushPieces(LinePiece piece, List<WidthConstruct> constructs, HashSet<WidthConstruct> brokenConstructs, Stack<LinePiece> pieces)
    {
        var breakPoints = new List<WidthConstruct>();
        var breaks = new List<(int End, int Start)>();

        CollectBreaks(constructs, brokenConstructs, breakPoints, breaks);
        breaks.Sort();

        var breakPointCount = breakPoints.Count;

        for (var index = breaks.Count - 1; index >= 0; index--)
        {
            var firstBehind = breakPointCount;
            var (end, start) = breaks[index];

            while (firstBehind > 0
                   && breakPoints[firstBehind - 1].Span.Start >= start)
            {
                firstBehind--;
            }

            if (firstBehind < breakPointCount)
            {
                pieces.Push(new LinePiece(start, piece.End, MinimumColumn, breakPoints.GetRange(firstBehind, breakPointCount - firstBehind)));
            }

            breakPointCount = firstBehind;
            piece.End = Math.Min(piece.End, end);
        }

        piece.BreakPoints.AddRange(breakPoints.Take(breakPointCount));
        pieces.Push(piece);
    }

    /// <summary>
    /// Collects the gaps on the line that the constructs that break get a line break in, and the break points of the line inside no
    /// other one that is not broken
    /// </summary>
    /// <param name="constructs">The constructs to start from, in text order</param>
    /// <param name="brokenConstructs">The break points that already break</param>
    /// <param name="breakPoints">Receives the break points that do not break yet, in text order</param>
    /// <param name="breaks">Receives the end of the line in front of each line break and the start of the line behind it</param>
    private void CollectBreaks(List<WidthConstruct> constructs,
                               HashSet<WidthConstruct> brokenConstructs,
                               List<WidthConstruct> breakPoints,
                               List<(int End, int Start)> breaks)
    {
        var pending = new Stack<(List<WidthConstruct> Constructs, int Index)>();

        pending.Push((constructs, FindFirst(constructs, construct => construct.Span.End > Span.Start)));

        while (pending.Count > 0)
        {
            var (siblings, siblingIndex) = pending.Pop();

            if (siblingIndex == siblings.Count
                || siblings[siblingIndex].Span.Start >= Span.End)
            {
                continue;
            }

            var construct = siblings[siblingIndex];

            pending.Push((siblings, siblingIndex + 1));

            if (brokenConstructs.Contains(construct) == false)
            {
                breakPoints.Add(construct);

                continue;
            }

            if (construct.BreaksBehindItsDelimiter
                && construct.Span.Start > Span.Start)
            {
                breaks.Add((construct.Span.Start - 1, construct.Span.Start));
            }

            for (var index = FindFirst(construct.UnbrokenGaps, gap => gap.Right.SpanStart > Span.Start);
                 index < construct.UnbrokenGaps.Count && construct.UnbrokenGaps[index].Left.Span.End < Span.End;
                 index++)
            {
                breaks.Add((construct.UnbrokenGaps[index].Left.Span.End, construct.UnbrokenGaps[index].Right.SpanStart));
            }

            pending.Push((construct.InnerBreakPoints, FindFirst(construct.InnerBreakPoints, inner => inner.Span.End > Span.Start)));
        }
    }

    #endregion // Methods
}