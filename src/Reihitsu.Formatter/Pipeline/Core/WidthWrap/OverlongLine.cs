using System.Collections.Generic;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Formatter.Pipeline.Core.WidthWrap;

/// <summary>
/// A line whose code is longer than the maximum line length. It receives the break points of which it is a line, in the order of
/// a walk that reaches every construct before the constructs inside it, and selects the one that breaks first
/// </summary>
internal sealed class OverlongLine
{
    #region Fields

    /// <summary>
    /// The break points of the line
    /// </summary>
    private readonly List<WidthConstruct> _breakPoints = [];

    /// <summary>
    /// The last break point that lies inside no other one, or <see langword="null"/>
    /// </summary>
    private WidthConstruct _lastOutermost;

    /// <summary>
    /// The break point that breaks before every other one, or <see langword="null"/>
    /// </summary>
    private WidthConstruct _breakingFirst;

    /// <summary>
    /// The end of a <c>when</c> guard whose break points wait for the one in the pattern in front of it
    /// </summary>
    private int _waitingGuardEnd;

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

    /// <summary>
    /// Whether the line lies inside a break point as a whole. No construct behind that one in the walk can break first on the line,
    /// so the line receives none of them; what they move lies inside that break point or behind it on its last line
    /// </summary>
    public bool IsCovered { get; private set; }

    /// <summary>
    /// The break points of the line the walk reached
    /// </summary>
    public IReadOnlyList<WidthConstruct> BreakPoints => _breakPoints;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Adds a break point of the line and takes it into account for the selection of the one that breaks first
    /// </summary>
    /// <param name="construct">The break point</param>
    public void Add(WidthConstruct construct)
    {
        _breakPoints.Add(construct);
        IsCovered = construct.Span.Start <= Span.Start
                    && construct.Span.End >= Span.End;

        if (construct.BreaksFirst)
        {
            _breakingFirst = construct;
        }
        else if (construct.Span.Start >= _waitingGuardEnd
                 && (_lastOutermost == null || construct.Span.Start >= _lastOutermost.Span.End))
        {
            // Every construct reached so far starts no later than this one, so one that ends no earlier contains it. Of the
            // break points inside no other one, the last on the line breaks first (FMT-BREAK-079, FMT-BREAK-080)
            _lastOutermost = construct;
        }
    }

    /// <summary>
    /// Lets the break points of a <c>case</c> label's guard wait when the pattern in front of it has one on the line, as the
    /// pattern breaks first (FMT-BREAK-098). The walk reaches the guard behind the pattern and in front of the code in it
    /// </summary>
    /// <param name="label">The label</param>
    public void ReachGuard(CasePatternSwitchLabelSyntax label)
    {
        if (_lastOutermost?.Span.Start >= label.Pattern.SpanStart)
        {
            _waitingGuardEnd = label.WhenClause.Span.End;
        }
    }

    /// <summary>
    /// Selects the break point of the line that breaks first (FMT-BREAK-079 to FMT-BREAK-081, FMT-BREAK-098)
    /// </summary>
    /// <returns>The break point, or <see langword="null"/> when the line has none</returns>
    public WidthConstruct SelectBreakPoint()
    {
        return _breakingFirst ?? _lastOutermost;
    }

    #endregion // Methods
}