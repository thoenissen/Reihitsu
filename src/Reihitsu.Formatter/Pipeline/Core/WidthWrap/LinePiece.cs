using System.Collections.Generic;

namespace Reihitsu.Formatter.Pipeline.Core.WidthWrap;

/// <summary>
/// The part of a line over the maximum that stays on one line once the constructs selected so far are broken
/// </summary>
internal sealed class LinePiece
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="start">The position at which the piece starts</param>
    /// <param name="end">The position at which its code ends</param>
    /// <param name="column">The column in which the piece starts, or the leftmost one in which the layout can put it</param>
    /// <param name="breakPoints">The break points of the piece that lie inside no other one that is not broken, in text order</param>
    public LinePiece(int start, int end, int column, List<WidthConstruct> breakPoints)
    {
        Start = start;
        End = end;
        BreakPoints = breakPoints;
        Column = column;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// The position at which the piece starts
    /// </summary>
    public int Start { get; private set; }

    /// <summary>
    /// The position at which the code of the piece ends
    /// </summary>
    public int End { get; set; }

    /// <summary>
    /// The column in which the piece starts, or the leftmost one in which the layout can put it
    /// </summary>
    public int Column { get; private set; }

    /// <summary>
    /// The break points of the piece that lie inside no other one that is not broken, in text order
    /// </summary>
    public List<WidthConstruct> BreakPoints { get; }

    /// <summary>
    /// The length the line of the piece has at least
    /// </summary>
    public int Length => Column + End - Start;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Leaves out the code and the break points of the piece in front of a position
    /// </summary>
    /// <param name="position">The position</param>
    /// <param name="minimumColumn">The leftmost column in which the layout can put the rest</param>
    public void StartAt(int position, int minimumColumn)
    {
        if (position > Start)
        {
            Start = position;
            Column = minimumColumn;

            var firstBehind = BreakPoints.FindIndex(breakPoint => breakPoint.Span.Start >= position);

            BreakPoints.RemoveRange(0, firstBehind < 0 ? BreakPoints.Count : firstBehind);
        }
    }

    /// <summary>
    /// Leaves out the code and the break points of the piece behind a position
    /// </summary>
    /// <param name="position">The position</param>
    public void EndAt(int position)
    {
        if (position < End)
        {
            End = position;

            var lastInFront = BreakPoints.FindLastIndex(breakPoint => breakPoint.Span.Start < position);

            BreakPoints.RemoveRange(lastInFront + 1, BreakPoints.Count - lastInFront - 1);
        }
    }

    #endregion // Methods
}