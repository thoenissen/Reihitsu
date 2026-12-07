using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Components;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Formatter;

namespace Reihitsu.Playground.Pages;

/// <summary>
/// Code-behind for the playground home page
/// </summary>
public partial class Home
{
    #region Fields

    /// <summary>
    /// Example C# source shown on first load, before the user edits it
    /// </summary>
    private const string ExampleSource = "public class Sample{public int Add(int a,int b){return a+b;}}";

    /// <summary>
    /// The user-entered C# source
    /// </summary>
    private string _input = ExampleSource;

    /// <summary>
    /// The most recently formatted output, coloured by its syntax tree
    /// </summary>
    private RenderFragment _outputContent;

    /// <summary>
    /// The lines of the message describing why the input was left unchanged; empty when the last format formatted it
    /// </summary>
    private List<string> _messageLines = [];

    /// <summary>
    /// The input coloured by its syntax tree, with the marks of the last format until the first change of the input (PLAY-014)
    /// </summary>
    private PlaygroundHighlighting _inputHighlighting;

    /// <summary>
    /// The highlighting of the input the page showed when it decided to render last; the page skips a render while the
    /// highlighting is the same (<see cref="ShouldRender"/>)
    /// </summary>
    private PlaygroundHighlighting _renderedInputHighlighting;

    /// <summary>
    /// Whether an input event is being handled: its own text is highlighted at once, and the handling then lets input events
    /// queued meanwhile arrive; a later input event only records its change and leaves its highlighting to that handling
    /// </summary>
    private bool _isInputHighlightingDeferred;

    /// <summary>
    /// Whether the input changed since its last highlighting by an input event left to the deferred handling
    /// </summary>
    private bool _isInputHighlightPending;

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Formats the one-based line and column of the first character of a location, a tab counted as one column
    /// (PLAY-006, PLAY-008)
    /// </summary>
    /// <param name="location">The location</param>
    /// <returns>The text <c>line &lt;line&gt;, column &lt;column&gt;</c></returns>
    private static string FormatPosition(Location location)
    {
        var start = location.GetLineSpan().StartLinePosition;

        return $"line {start.Line + 1}, column {start.Character + 1}";
    }

    /// <summary>
    /// Creates the message for an input the formatter refuses as unsupported, with the one-based line and column of the
    /// shape's first character and the reason the formatter gives (PLAY-008)
    /// </summary>
    /// <param name="unsupported">The shape the formatter refused the input for</param>
    /// <returns>The message</returns>
    private static string CreateUnsupportedMessage(UnsupportedSyntax unsupported)
    {
        return $"The input contains syntax the formatter does not support and was left unchanged: {FormatPosition(unsupported.Location)} — {unsupported.Reason}.";
    }

    /// <summary>
    /// Creates the message line of one syntax error, with the parser's message in English (PLAY-006)
    /// </summary>
    /// <param name="error">The error</param>
    /// <returns>The message line</returns>
    private static string CreateErrorLine(Diagnostic error)
    {
        return $"{FormatPosition(error.Location)} — {error.Id}: {error.GetMessage(CultureInfo.InvariantCulture)}";
    }

    /// <summary>
    /// Formats the current input and updates the output, the message, and the input's marks; the input's colours then follow
    /// its latest text, so a change an input event left to the deferred highlighting is covered
    /// </summary>
    private void FormatInput()
    {
        var result = PlaygroundFormatter.Format(_input);
        var errors = result.Errors ?? [];

        List<TextSpan> marks;

        _outputContent = PlaygroundHighlighter.Highlight(result.Text, []).Content;

        if (result.Formatted)
        {
            _messageLines = [];
            marks = [];
        }
        else if (result.Unsupported != null)
        {
            _messageLines = [CreateUnsupportedMessage(result.Unsupported)];
            marks = [PlaygroundHighlighter.GetMarkSpan(result.Unsupported.Location.SourceSpan, _input)];
        }
        else if (result.IsGenerated)
        {
            // The formatter reports no location for generated input, so nothing is marked (PLAY-014)
            _messageLines = ["The input is marked as generated and was left unchanged."];
            marks = [];
        }
        else if (result.HoldsHiddenCode)
        {
            // The formatter reports no location for hidden code, so nothing is marked (PLAY-014)
            _messageLines = ["The input contains code hidden in another build configuration and was left unchanged."];
            marks = [];
        }
        else
        {
            _messageLines = ["The input contains syntax errors and was left unchanged.", .. errors.Select(CreateErrorLine)];
            marks = errors.Select(error => PlaygroundHighlighter.GetMarkSpan(error.Location.SourceSpan, _input))
                          .ToList();
        }

        _inputHighlighting = PlaygroundHighlighter.Highlight(_input, marks, _inputHighlighting);

        // The format coloured the latest text, so a change an input event recorded is covered
        _isInputHighlightPending = false;
    }

    /// <summary>
    /// Colours the input again without marks
    /// </summary>
    private void HighlightInput()
    {
        _inputHighlighting = PlaygroundHighlighter.Highlight(_input, [], _inputHighlighting);
    }

    /// <summary>
    /// Colours the input again at a change of it and removes every mark, because a mark can point at code it was not about
    /// after an edit; the message stays until the next format (PLAY-014). The first change is coloured at once. Changes whose
    /// input events reach the page before its handling finishes, as queued events do while the page is busy, are coalesced:
    /// each only records the change, and the handling colours the latest text once after them, again until no change is
    /// left, so a backlog costs one highlighting instead of one per event. A format in between colours the text itself, and
    /// the handling then leaves the format's marks in place
    /// </summary>
    /// <returns>A task that completes when the input's colours follow its latest text</returns>
    private async Task OnInputChanged()
    {
        if (_isInputHighlightingDeferred)
        {
            _isInputHighlightPending = true;

            return;
        }

        _isInputHighlightingDeferred = true;

        try
        {
            HighlightInput();

            // Yielding renders the highlighting and lets input events queued meanwhile reach the page first
            await Task.Yield();

            while (_isInputHighlightPending)
            {
                _isInputHighlightPending = false;

                HighlightInput();
                StateHasChanged();

                await Task.Yield();
            }
        }
        finally
        {
            _isInputHighlightingDeferred = false;
        }
    }

    #endregion // Methods

    #region ComponentBase

    /// <inheritdoc/>
    protected override void OnInitialized()
    {
        FormatInput();
    }

    /// <inheritdoc/>
    protected override bool ShouldRender()
    {
        // Every format and every highlighting replaces the input's highlighting, and they are the only changes of the output,
        // the message, and the coloured copy. An input event left to the deferred highlighting changes only the input's text,
        // which the text area already shows, so the page renders only when the highlighting changed
        if (ReferenceEquals(_inputHighlighting, _renderedInputHighlighting))
        {
            return false;
        }

        _renderedInputHighlighting = _inputHighlighting;

        return true;
    }

    #endregion // ComponentBase
}