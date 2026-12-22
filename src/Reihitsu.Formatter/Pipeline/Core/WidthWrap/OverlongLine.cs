using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Formatter.Pipeline.Core.WidthWrap;

/// <summary>
/// A line whose code is longer than the maximum line length. It receives the constructs that have an unbroken gap on it, in the
/// order of a walk that reaches every construct before the constructs inside it, and selects the break point that breaks first
/// </summary>
internal sealed class OverlongLine
{
    #region Fields

    /// <summary>
    /// The break points of the line, held back or not
    /// </summary>
    private readonly List<WidthConstruct> _breakPoints = [];

    /// <summary>
    /// The end of the furthest-reaching construct so far that holds back the break points inside it
    /// </summary>
    private int _holdingEnd;

    /// <summary>
    /// The start of the last construct that holds back the break points in front of it
    /// </summary>
    private int _lastHoldingStart;

    /// <summary>
    /// The last break point that lies inside no other one, or <see langword="null"/>
    /// </summary>
    private WidthConstruct _lastOutermost;

    /// <summary>
    /// The break point that breaks before every other one, or <see langword="null"/>
    /// </summary>
    private WidthConstruct _breakingFirst;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="span">The span of the line, without its line break</param>
    public OverlongLine(TextSpan span)
    {
        Span = span;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// The span of the line, without its line break
    /// </summary>
    public TextSpan Span { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Adds a construct that has an unbroken gap on the line
    /// </summary>
    /// <param name="construct">The construct</param>
    public void Add(WidthConstruct construct)
    {
        if (construct.IsBreakPoint == false)
        {
            _holdingEnd = Math.Max(_holdingEnd, construct.Span.End);
            _lastHoldingStart = construct.Span.Start;
        }
        else
        {
            _breakPoints.Add(construct);
            Select(construct);
        }
    }

    /// <summary>
    /// Gets the gaps of every break point of the line. While the line has a break point that breaks, any of them may still break
    /// before the line is laid out for good, so a line that one of them moves is not measured yet
    /// </summary>
    /// <returns>The gaps, in text order</returns>
    public IReadOnlyList<(SyntaxToken Left, SyntaxToken Right)> GetGapsOfBreakPoints()
    {
        return _breakPoints.SelectMany(static breakPoint => breakPoint.UnbrokenGaps)
                           .OrderBy(static gap => gap.Right.SpanStart)
                           .ToList();
    }

    /// <summary>
    /// Selects the break point of the line that breaks first (FMT-BREAK-079 to FMT-BREAK-081). A construct that is not wrapped
    /// by length holds back every break point in front of it and inside it (FMT-BREAK-086); when it stands behind the last
    /// break point inside no other one, it stands behind all of them
    /// </summary>
    /// <returns>The break point, or <see langword="null"/> when the line has none that is not held back</returns>
    public WidthConstruct SelectBreakPoint()
    {
        if (_breakingFirst != null)
        {
            return _breakingFirst;
        }

        return _lastOutermost?.Span.End <= _lastHoldingStart
                   ? null
                   : _lastOutermost;
    }

    /// <summary>
    /// Takes a break point into account for the selection of the one that breaks first
    /// </summary>
    /// <param name="construct">The break point</param>
    private void Select(WidthConstruct construct)
    {
        if (construct.BreaksFirst)
        {
            _breakingFirst = construct;
        }
        else if (construct.Span.End > _holdingEnd
                 && (_lastOutermost == null || construct.Span.Start >= _lastOutermost.Span.End))
        {
            // Every construct reached so far starts no later than this one, so one that ends no earlier contains it. Of the
            // break points inside no other one, the last on the line breaks first (FMT-BREAK-079, FMT-BREAK-080)
            _lastOutermost = construct;
        }
    }

    #endregion // Methods
}