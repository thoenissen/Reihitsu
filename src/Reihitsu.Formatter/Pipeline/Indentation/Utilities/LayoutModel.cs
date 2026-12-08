using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Pipeline.Indentation.Contributors;

namespace Reihitsu.Formatter.Pipeline.Indentation.Utilities;

/// <summary>
/// Maps first-on-line tokens (identified by line number) to their desired indentation column.
/// The layout model is the output of the compute phase and input to the apply phase.
/// <para>
/// The columns that contributors read and write are the columns a line has in the output of the indentation phase.
/// After placing every line, the phase moves the lines of multi-line raw string literals by the shifts
/// <see cref="RawStringLineShifts"/> computes from this model; the model stores each line's column before that move,
/// which is the indentation the rewriter writes, and converts with the same shift the phase then applies to the line.
/// Outside such literals both columns are the same.
/// </para>
/// <para>
/// A column is never below 0 after the move, and that floor applies to the column after the move only
/// (<see cref="GetColumnAfterRawStringShift"/>): a moved line may hold a column below 0 before the move, as when it is
/// aligned to an anchor on a line the move does not carry that stands left of the move's distance.
/// </para>
/// <para>
/// Each layout also records the token the line is laid out from, its anchor (FMT-INDENT-030), when the writer measures the
/// line from one (<see cref="TokenLayout.Anchor"/>); the last write of a line decides it. The layout-only mode reads it to
/// move a later line of a part that keeps its code with the token it hangs from (FMT-PIPE-035), instead of predicting
/// which token a contributor laid the line out from.
/// </para>
/// <para>
/// Lines that a token starts inside an interpolation hole of a multi-line interpolated raw string are placed only by
/// constructs inside that hole; the others keep their column and move only with the literal.
/// </para>
/// </summary>
internal sealed class LayoutModel
{
    #region Fields

    /// <summary>
    /// Maps line numbers to their desired token layout (column and source)
    /// </summary>
    private readonly Dictionary<int, TokenLayout> _layouts = [];

    /// <summary>
    /// Maps each line that a token starts inside an interpolation hole of a multi-line interpolated raw string to
    /// the innermost such hole and to the column the line's first token has before indentation
    /// </summary>
    private readonly Dictionary<int, (InterpolationSyntax Hole, int Column)> _rawStringHoleLines = [];

    /// <summary>
    /// Lines of <see cref="_rawStringHoleLines"/> that a construct inside their hole has placed
    /// </summary>
    private readonly HashSet<int> _placedRawStringHoleLines = [];

    /// <summary>
    /// Maps each line to the alignment contributors whose <see cref="Set"/> placed it
    /// </summary>
    private readonly Dictionary<int, HashSet<Type>> _alignmentContributors = [];

    /// <summary>
    /// Maps each line that only a fallback placed (<see cref="SetUnlessPlaced"/>) to the alignment contributor that wrote it
    /// </summary>
    private readonly Dictionary<int, Type> _fallbackContributors = [];

    /// <summary>
    /// Lines that keep the whitespace in front of them as written (<see cref="SetKeepingWhitespace"/>)
    /// </summary>
    private readonly HashSet<int> _linesKeepingWhitespace = [];

    /// <summary>
    /// The moves of the lines of multi-line raw string literals, or <see langword="null"/> when the tree holds no
    /// such literal
    /// </summary>
    private RawStringLineShifts _rawStringLineShifts;

    /// <summary>
    /// Gets the column a literal's first token has once its line is placed, before any raw string literal's line moves
    /// </summary>
    private Func<SyntaxToken, int> _getColumnBeforeRawStringShift;

    /// <summary>
    /// The first token of the target the target-position fact marks, or <see langword="default"/> when the root has none
    /// </summary>
    private SyntaxToken _targetFirstToken;

    /// <summary>
    /// The column of <see cref="_targetFirstToken"/> in its document
    /// </summary>
    private int _targetFirstTokenColumn;

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Number of entries in the layout model
    /// </summary>
    public int Count => _layouts.Count;

    /// <summary>
    /// The node whose alignment contributors are writing to the model, or <see langword="null"/> while block
    /// indentation and comment alignment write to it. It decides the outcome of <see cref="Set"/> and
    /// <see cref="ShiftRange"/> for a line of an interpolation hole of a multi-line interpolated raw string: a write
    /// while a node inside that hole is set places the line, a write while a node outside it is set is ignored, and a
    /// write while none is set only stands in until a construct inside the hole places the line
    /// </summary>
    public SyntaxNode Contributor { get; set; }

    /// <summary>
    /// The alignment contributor that is writing to the model, or <see langword="null"/> while block indentation, the
    /// shift to the root's document column, and comment alignment write to it. Every line an accepted <see cref="Set"/>
    /// places while it is set is recorded for that contributor (<see cref="GetAlignmentContributors"/>)
    /// </summary>
    public ILayoutContributor AlignmentContributor { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Uses the moves of the lines of multi-line raw string literals to convert between the column a line has in the
    /// output of the indentation phase and the indentation the rewriter writes before the move
    /// </summary>
    /// <param name="rawStringLineShifts">The moves of the lines of multi-line raw string literals</param>
    /// <param name="getColumnBeforeRawStringShift">Gets the column a token has once its line is placed, before any raw string literal's line moves</param>
    public void UseRawStringLineShifts(RawStringLineShifts rawStringLineShifts, Func<SyntaxToken, int> getColumnBeforeRawStringShift)
    {
        _rawStringLineShifts = rawStringLineShifts.IsEmpty ? null : rawStringLineShifts;
        _getColumnBeforeRawStringShift = getColumnBeforeRawStringShift;
    }

    /// <summary>
    /// Uses the target-position fact (FMT-PIPE-024): the lines of the target are laid out as if its first token stood in the given
    /// column, whatever line and column the earlier phases left it in within the root; a target that starts its line has that
    /// token put into the column by the entry point's write-back of the leading trivia (FMT-PIPE-017)
    /// </summary>
    /// <param name="targetFirstToken">The first token of the target, in the root this model lays out</param>
    /// <param name="column">The column of that token in its document</param>
    public void UseTargetFirstToken(SyntaxToken targetFirstToken, int column)
    {
        _targetFirstToken = targetFirstToken;
        _targetFirstTokenColumn = column;
    }

    /// <summary>
    /// Gets the first token of the target the target-position fact marks, and the column it stands in
    /// </summary>
    /// <param name="targetFirstToken">The first token of the target</param>
    /// <param name="column">The column of that token in its document</param>
    /// <returns><see langword="true"/> if the root has such a target; otherwise, <see langword="false"/></returns>
    public bool TryGetTargetFirstToken(out SyntaxToken targetFirstToken, out int column)
    {
        targetFirstToken = _targetFirstToken;
        column = _targetFirstTokenColumn;

        return targetFirstToken.RawKind != 0;
    }

    /// <summary>
    /// Gets the number of columns the indentation phase moves the given line after placing it. The same shift converts
    /// the columns of this model and moves the line, so the move is computed once. A line that keeps its whitespace as
    /// written (<see cref="SetKeepingWhitespace"/>) does not move, also inside a raw string literal, so the column of such
    /// a line has one owner
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <returns>The number of columns; zero for a line outside multi-line raw string literals and for a line that keeps its whitespace</returns>
    public int GetRawStringShift(int lineNumber)
    {
        if (_linesKeepingWhitespace.Contains(lineNumber))
        {
            return 0;
        }

        return _rawStringLineShifts?.GetShift(lineNumber, _getColumnBeforeRawStringShift) ?? 0;
    }

    /// <summary>
    /// Gets the column a line has after the indentation phase moved the lines of multi-line raw string literals, from
    /// the column it has before that move. This is the one place where a line's column is floored at 0, and the floor
    /// applies to the column after the move: a line that moves keeps a column below 0 before the move whenever the move
    /// carries it to 0 or further right
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <param name="columnBeforeShift">The column the line has before the move</param>
    /// <returns>The column after the move, at least 0</returns>
    public int GetColumnAfterRawStringShift(int lineNumber, int columnBeforeShift)
    {
        return FloorColumn(columnBeforeShift + GetRawStringShift(lineNumber));
    }

    /// <summary>
    /// Sets the desired layout for a token on the given line.
    /// Later calls override earlier ones (alignment overrides block indentation). The layout's column is the column
    /// the line has in the output of the indentation phase, floored at 0 (<see cref="GetColumnAfterRawStringShift"/>). A line of an interpolation hole is placed by the write of a
    /// contributor of a node inside that hole, and ignores the write of a contributor of a node outside it
    /// (<see cref="Contributor"/>)
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <param name="layout">The desired layout</param>
    public void Set(int lineNumber, TokenLayout layout)
    {
        if (AcceptsWrite(lineNumber) == false)
        {
            return;
        }

        RecordPlacement(lineNumber);
        RecordAlignmentContributor(lineNumber);

        _layouts[lineNumber] = ToLayoutBeforeRawStringShift(layout.Column, layout.Source, layout.Anchor, GetRawStringShift(lineNumber));
    }

    /// <summary>
    /// Sets the layout of a line that keeps its column and the whitespace in front of it as written, such as a line inside
    /// a part that keeps its code and keeps its column there (FMT-PIPE-035): the layout's column is the column the line is
    /// written in, which a line laid out from a token on it reads, and the rewriter writes the line's whitespace as it is,
    /// also in front of a directive. The line does not move with a raw string literal it stands in
    /// (<see cref="GetRawStringShift"/>)
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <param name="layout">The layout, with the column the line is written in</param>
    public void SetKeepingWhitespace(int lineNumber, TokenLayout layout)
    {
        _linesKeepingWhitespace.Add(lineNumber);

        Set(lineNumber, layout);
    }

    /// <summary>
    /// Determines whether a line keeps the whitespace in front of it as written (<see cref="SetKeepingWhitespace"/>)
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <returns><see langword="true"/> if the line keeps its whitespace</returns>
    public bool KeepsWhitespace(int lineNumber)
    {
        return _linesKeepingWhitespace.Contains(lineNumber);
    }

    /// <summary>
    /// Sets a fallback layout for a line: it places the line only while no alignment contributor has placed it through
    /// <see cref="Set"/>, and a later <see cref="Set"/> takes the line over. A contributor uses it for a line it aligns only
    /// because no construct on the line lays the line out itself, such as a line that continues a list element, so the
    /// construct that does lay the line out is its only owner
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <param name="layout">The fallback layout</param>
    public void SetUnlessPlaced(int lineNumber, TokenLayout layout)
    {
        if (_alignmentContributors.ContainsKey(lineNumber)
            || AcceptsWrite(lineNumber) == false)
        {
            return;
        }

        RecordPlacement(lineNumber);

        if (AlignmentContributor != null)
        {
            _fallbackContributors[lineNumber] = AlignmentContributor.GetType();
        }

        _layouts[lineNumber] = ToLayoutBeforeRawStringShift(layout.Column, layout.Source, layout.Anchor, GetRawStringShift(lineNumber));
    }

    /// <summary>
    /// Sets the layout of a continuation line (FMT-INDENT-034): it places the line only while no other alignment contributor
    /// has placed it, neither through <see cref="Set"/> nor through <see cref="SetUnlessPlaced"/>, so every other requirement
    /// that places the line takes it over, also in a later sweep. The continuation contributor runs first in every sweep, so a
    /// contributor that places the line later in the same sweep overrides it, and the continuation layout no longer writes the
    /// line in the sweeps after it
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <param name="layout">The continuation layout</param>
    public void SetContinuation(int lineNumber, TokenLayout layout)
    {
        if (_alignmentContributors.ContainsKey(lineNumber)
            || (_fallbackContributors.TryGetValue(lineNumber, out var fallbackContributor) && fallbackContributor != AlignmentContributor?.GetType())
            || AcceptsWrite(lineNumber) == false)
        {
            return;
        }

        RecordPlacement(lineNumber);

        if (AlignmentContributor != null)
        {
            _fallbackContributors[lineNumber] = AlignmentContributor.GetType();
        }

        _layouts[lineNumber] = ToLayoutBeforeRawStringShift(layout.Column, layout.Source, layout.Anchor, GetRawStringShift(lineNumber));
    }

    /// <summary>
    /// Gets the alignment contributors that placed the line while the alignment sweeps ran: the contributors whose
    /// <see cref="Set"/> placed it, or, when none did, the contributor whose fallback (<see cref="SetUnlessPlaced"/>) placed
    /// it. A contributor that only moved the line with a range (<see cref="ShiftRange"/>) is not counted
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <returns>The types of the contributors that placed the line; empty when none did</returns>
    public IReadOnlyCollection<Type> GetAlignmentContributors(int lineNumber)
    {
        if (_alignmentContributors.TryGetValue(lineNumber, out var contributors))
        {
            return contributors;
        }

        return _fallbackContributors.TryGetValue(lineNumber, out var fallbackContributor)
                   ? [fallbackContributor]
                   : [];
    }

    /// <summary>
    /// Registers a line that a token starts inside an interpolation hole of a multi-line interpolated raw string.
    /// Such a line keeps the column it has, and moves only with the literal, unless a construct inside the hole
    /// places it. Registering a line again replaces the hole, so registering outer holes first leaves the innermost
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <param name="hole">The innermost interpolation hole of a multi-line interpolated raw string around the line</param>
    /// <param name="column">The column at which the line's text starts before the literal's lines move</param>
    public void RegisterRawStringHoleLine(int lineNumber, InterpolationSyntax hole, int column)
    {
        _rawStringHoleLines[lineNumber] = (hole, column);
    }

    /// <summary>
    /// Gets the column the line has in the output of the indentation phase, after the phase moved the lines of
    /// multi-line raw string literals: the layout's column, or, for a line of an interpolation hole that no construct
    /// inside the hole placed, its registered column
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <param name="column">The column if the line has one</param>
    /// <returns><see langword="true"/> if the line has a column; otherwise, <see langword="false"/></returns>
    public bool TryGetPlacedColumn(int lineNumber, out int column)
    {
        if (TryGetPlacedColumnBeforeRawStringShift(lineNumber, out var columnBeforeShift) == false)
        {
            column = 0;

            return false;
        }

        column = GetColumnAfterRawStringShift(lineNumber, columnBeforeShift);

        return true;
    }

    /// <summary>
    /// Gets the column the line has once it is placed, before the lines of multi-line raw string literals move: the
    /// layout's column, or, for a line of an interpolation hole that no construct inside the hole placed, its
    /// registered column. A line that moves can have a column below 0 here (<see cref="GetColumnAfterRawStringShift"/>)
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <param name="column">The column if the line has one</param>
    /// <returns><see langword="true"/> if the line has a column; otherwise, <see langword="false"/></returns>
    public bool TryGetPlacedColumnBeforeRawStringShift(int lineNumber, out int column)
    {
        if (IsUnplacedRawStringHoleLine(lineNumber, out var holeLine))
        {
            column = holeLine.Column;

            return true;
        }

        if (_layouts.TryGetValue(lineNumber, out var layout))
        {
            column = layout.Column;

            return true;
        }

        column = 0;

        return false;
    }

    /// <summary>
    /// Gets the column of the line's layout in the output of the indentation phase, also for a line of an
    /// interpolation hole whose layout only stands in until a construct inside the hole places it. A contributor that
    /// moves a range of lines relative to the layout of its first line reads that layout here
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <param name="column">The column if the line has a layout</param>
    /// <returns><see langword="true"/> if the line has a layout; otherwise, <see langword="false"/></returns>
    public bool TryGetLayoutColumn(int lineNumber, out int column)
    {
        if (_layouts.TryGetValue(lineNumber, out var layout) == false)
        {
            column = 0;

            return false;
        }

        column = GetColumnAfterRawStringShift(lineNumber, layout.Column);

        return true;
    }

    /// <summary>
    /// Removes the layout of every line of an interpolation hole that no construct inside the hole placed, so the
    /// line keeps its whitespace and moves only with the literal
    /// </summary>
    public void ReleaseUnplacedRawStringHoleLines()
    {
        foreach (var lineNumber in _rawStringHoleLines.Keys.Where(lineNumber => _placedRawStringHoleLines.Contains(lineNumber) == false))
        {
            _layouts.Remove(lineNumber);
        }
    }

    /// <summary>
    /// Tries to get the layout for the given line number. Its column is the column before the lines of multi-line raw
    /// string literals move, which is below 0 for a line that only the move carries to its column
    /// (<see cref="GetColumnAfterRawStringShift"/>)
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <param name="layout">The layout if found</param>
    /// <returns><see langword="true"/> if a layout was found; otherwise, <see langword="false"/></returns>
    public bool TryGetLayout(int lineNumber, out TokenLayout layout)
    {
        return _layouts.TryGetValue(lineNumber, out layout);
    }

    /// <summary>
    /// Tries to get the layout for the given token by looking up its line number
    /// </summary>
    /// <param name="token">The syntax token</param>
    /// <param name="layout">The layout if found</param>
    /// <returns><see langword="true"/> if a layout was found; otherwise, <see langword="false"/></returns>
    public bool TryGetLayout(SyntaxToken token, out TokenLayout layout)
    {
        var lineNumber = token.GetLocation().GetLineSpan().StartLinePosition.Line;

        return _layouts.TryGetValue(lineNumber, out layout);
    }

    /// <summary>
    /// Captures the current column of every entry, so a later state can be compared against it.
    /// Only the columns are captured: the <see cref="TokenLayout.Source"/> label is a debug aid and
    /// two states that differ only in which contributor last wrote the same column are equivalent.
    /// The captured column is the one contributors read (<see cref="TryGetPlacedColumnBeforeRawStringShift"/>): for a
    /// line of an interpolation hole that no construct inside the hole placed, its registered column. So a construct
    /// that places such a line without changing its layout's column still changes the state whenever the line's
    /// column changes by being placed
    /// </summary>
    /// <returns>A snapshot mapping line numbers to their currently desired column</returns>
    public Dictionary<int, int> CaptureColumns()
    {
        var columns = new Dictionary<int, int>(_layouts.Count);

        foreach (var entry in _layouts)
        {
            columns[entry.Key] = GetCapturedColumn(entry.Key, entry.Value);
        }

        return columns;
    }

    /// <summary>
    /// Determines whether every entry still holds the column it held in the given snapshot, as
    /// <see cref="CaptureColumns"/> captures it
    /// </summary>
    /// <param name="columns">A snapshot previously returned by <see cref="CaptureColumns"/></param>
    /// <returns><see langword="true"/> if no column changed and no entry was added; otherwise, <see langword="false"/></returns>
    public bool MatchesColumns(Dictionary<int, int> columns)
    {
        if (_layouts.Count != columns.Count)
        {
            return false;
        }

        foreach (var entry in _layouts)
        {
            if (columns.TryGetValue(entry.Key, out var column) == false
                || column != GetCapturedColumn(entry.Key, entry.Value))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Shifts the column of all existing entries within the specified line range by the given delta. The shifted column
    /// is floored at 0 after the lines of multi-line raw string literals move (<see cref="GetColumnAfterRawStringShift"/>),
    /// not before. A line of an interpolation hole is placed when the contributor shifting the range belongs to a node
    /// inside that hole, and skipped when it belongs to a node outside it (<see cref="Contributor"/>). The range places
    /// its lines whether or not the delta changes their columns: a delta of 0 means the lines already stand where the
    /// contributor puts them, not that it leaves them unplaced. A range given an anchor makes it the anchor of every line it
    /// places, since the lines move with that token; otherwise each line keeps its anchor
    /// </summary>
    /// <param name="startLine">The inclusive start line</param>
    /// <param name="endLine">The inclusive end line</param>
    /// <param name="delta">The column offset to apply (positive shifts right, negative shifts left)</param>
    /// <param name="source">The source identifier for the shifted entries</param>
    /// <param name="anchor">The token the range is laid out from, which becomes the anchor of every line the range places; with <see langword="default"/>, each line keeps its anchor</param>
    public void ShiftRange(int startLine, int endLine, int delta, string source, SyntaxToken anchor = default)
    {
        var keysToUpdate = _layouts.Keys
                                   .Where(key => key >= startLine && key <= endLine)
                                   .ToList();

        foreach (var key in keysToUpdate)
        {
            if (AcceptsWrite(key) == false)
            {
                continue;
            }

            RecordPlacement(key);

            var lineAnchor = anchor.RawKind != 0
                                 ? anchor
                                 : _layouts[key].Anchor;

            if (delta == 0)
            {
                _layouts[key] = new TokenLayout(_layouts[key].Column, _layouts[key].Source, lineAnchor);

                continue;
            }

            var shift = GetRawStringShift(key);

            _layouts[key] = ToLayoutBeforeRawStringShift(_layouts[key].Column + delta + shift, source, lineAnchor, shift);
        }
    }

    /// <summary>
    /// Floors a column after the lines of multi-line raw string literals moved at 0
    /// </summary>
    /// <param name="columnAfterShift">The column after the move</param>
    /// <returns>The column, at least 0</returns>
    private static int FloorColumn(int columnAfterShift)
    {
        return Math.Max(0, columnAfterShift);
    }

    /// <summary>
    /// Creates the layout the model stores for a line from the column the line has after the lines of multi-line raw
    /// string literals moved: that column floored at 0, less the line's move
    /// </summary>
    /// <param name="columnAfterShift">The column after the move</param>
    /// <param name="source">The source identifier of the layout</param>
    /// <param name="anchor">The token the line is laid out from, or <see langword="default"/></param>
    /// <param name="shift">The line's move, as <see cref="GetRawStringShift"/> gives it</param>
    /// <returns>The layout with the column before the move</returns>
    private static TokenLayout ToLayoutBeforeRawStringShift(int columnAfterShift, string source, SyntaxToken anchor, int shift)
    {
        return new TokenLayout(FloorColumn(columnAfterShift) - shift, source, anchor);
    }

    /// <summary>
    /// Gets the column <see cref="CaptureColumns"/> captures for an entry: the registered column of a line of an
    /// interpolation hole that no construct inside the hole placed, and the layout's column otherwise
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <param name="layout">The line's layout</param>
    /// <returns>The column contributors read for the line</returns>
    private int GetCapturedColumn(int lineNumber, TokenLayout layout)
    {
        return IsUnplacedRawStringHoleLine(lineNumber, out var holeLine)
                   ? holeLine.Column
                   : layout.Column;
    }

    /// <summary>
    /// Determines whether the line is a line of an interpolation hole that no construct inside the hole placed
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <param name="holeLine">The hole around the line and the column of its first token</param>
    /// <returns><see langword="true"/> if the line is such a line; otherwise, <see langword="false"/></returns>
    private bool IsUnplacedRawStringHoleLine(int lineNumber, out (InterpolationSyntax Hole, int Column) holeLine)
    {
        return _rawStringHoleLines.TryGetValue(lineNumber, out holeLine)
               && _placedRawStringHoleLines.Contains(lineNumber) == false;
    }

    /// <summary>
    /// Determines whether a write to the line is accepted. A line outside interpolation holes accepts every write.
    /// A line of a hole accepts the writes of block indentation and comment alignment, whose column only stands in
    /// until a construct inside the hole places the line, and the writes of a contributor of a node inside the hole;
    /// it ignores a contributor of a node outside the hole, whose column does not move with the literal
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    /// <returns><see langword="true"/> if the write is accepted; otherwise, <see langword="false"/></returns>
    private bool AcceptsWrite(int lineNumber)
    {
        return Contributor == null
               || _rawStringHoleLines.TryGetValue(lineNumber, out var holeLine) == false
               || holeLine.Hole.Span.Contains(Contributor.Span);
    }

    /// <summary>
    /// Records that the current alignment contributor placed the line, when one is writing
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    private void RecordAlignmentContributor(int lineNumber)
    {
        if (AlignmentContributor == null)
        {
            return;
        }

        if (_alignmentContributors.TryGetValue(lineNumber, out var contributors) == false)
        {
            contributors = [];
            _alignmentContributors[lineNumber] = contributors;
        }

        contributors.Add(AlignmentContributor.GetType());
    }

    /// <summary>
    /// Records that an accepted write placed the line, when it is a line of an interpolation hole and a contributor of
    /// a node inside that hole wrote it. A placed line keeps its layout when <see cref="ReleaseUnplacedRawStringHoleLines"/> runs
    /// </summary>
    /// <param name="lineNumber">The 0-based line number</param>
    private void RecordPlacement(int lineNumber)
    {
        if (Contributor != null
            && _rawStringHoleLines.ContainsKey(lineNumber))
        {
            _placedRawStringHoleLines.Add(lineNumber);
        }
    }

    #endregion // Methods
}