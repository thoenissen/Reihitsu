using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Components;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Microsoft.Extensions.DependencyInjection;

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
    private PlaygroundHighlighting _outputHighlighting;

    /// <summary>
    /// The lines of the message describing why the input was left unchanged; empty when the last format formatted it
    /// </summary>
    private List<string> _messageLines = [];

    /// <summary>
    /// The input coloured by its syntax tree, with the marks of the last format until the first change of the input (PLAY-014)
    /// </summary>
    private PlaygroundHighlighting _inputHighlighting;

    /// <summary>
    /// What the page showed when it decided to render last; the page skips a render while this is the same
    /// (<see cref="ShouldRender"/>)
    /// </summary>
    private (PlaygroundHighlighting Input, bool IsComplexityShown, PlaygroundComplexity Complexity, string ComplexityLine) _renderedState;

    /// <summary>
    /// Whether an input event is being handled: its own text is highlighted at once, and the handling then lets input events
    /// queued meanwhile arrive; a later input event only records its change and leaves its highlighting to that handling
    /// </summary>
    private bool _isInputHighlightingDeferred;

    /// <summary>
    /// Whether the input changed since its last highlighting by an input event left to the deferred handling
    /// </summary>
    private bool _isInputHighlightPending;

    /// <summary>
    /// Whether the checkbox for the cognitive complexity is ticked (PLAY-016)
    /// </summary>
    private bool _isComplexityShown;

    /// <summary>
    /// Whether the output is code whose cognitive complexity RH2009 would compute: neither code with a syntax error nor code
    /// marked as generated (PLAY-021)
    /// </summary>
    private bool _isOutputScored;

    /// <summary>
    /// Whether the output holds a member to score, as far as the code tells without the type information (PLAY-023)
    /// </summary>
    private bool _hasMemberToScore;

    /// <summary>
    /// The cognitive complexity of the output; <see langword="null"/> while it is not counted
    /// </summary>
    private PlaygroundComplexity _complexity;

    /// <summary>
    /// The .NET type information; <see langword="null"/> until it is downloaded (PLAY-023)
    /// </summary>
    private IReadOnlyList<MetadataReference> _typeInformation;

    /// <summary>
    /// Whether the type information is being downloaded
    /// </summary>
    private bool _isDownloading;

    /// <summary>
    /// Whether the last download of the type information failed
    /// </summary>
    private bool _hasDownloadFailed;

    /// <summary>
    /// Whether the cognitive complexity is being counted
    /// </summary>
    private bool _isCounting;

    /// <summary>
    /// Whether a count was finished before, so that the next one is short and the page waits for it with its rendering
    /// </summary>
    private bool _hasCounted;

    #endregion // Fields

    #region Properties

    /// <summary>
    /// The services of the page. The client for the type information is taken from them only for the download, so the page
    /// formats without it
    /// </summary>
    [Inject]
    private IServiceProvider Services { get; set; }

    #endregion // Properties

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
    /// Formats the current input and updates the output, the message, and the input's marks, and drops the cognitive complexity
    /// of the last output; the input's colours then follow its latest text, so a change an input event left to the deferred
    /// highlighting is covered
    /// </summary>
    private void FormatInput()
    {
        var result = PlaygroundFormatter.Format(_input);
        var errors = result.Errors ?? [];

        List<TextSpan> marks;

        _outputHighlighting = PlaygroundHighlighter.Highlight(result.Text, []);
        _isOutputScored = errors.Count == 0 && result.IsGenerated == false;
        _hasMemberToScore = PlaygroundComplexityCounter.HasMemberToScore(_outputHighlighting.Tree);
        _complexity = null;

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
    /// Formats the current input and counts the cognitive complexity of the new output while it is shown
    /// </summary>
    /// <returns>A task that completes when the output and its notes are there</returns>
    private Task FormatAndCount()
    {
        FormatInput();

        return CountComplexity();
    }

    /// <summary>
    /// Shows the cognitive complexity of the output after the checkbox was ticked. The first tick, and a tick after a failed
    /// download, downloads the type information (PLAY-023)
    /// </summary>
    /// <returns>A task that completes when the notes are there or the download failed</returns>
    private async Task OnComplexityToggled()
    {
        _hasDownloadFailed = false;

        if (_isComplexityShown == false
            || _isDownloading)
        {
            return;
        }

        if (_typeInformation == null)
        {
            _isDownloading = true;

            try
            {
                _typeInformation = await PlaygroundTypeInformation.DownloadAsync(Services.GetRequiredService<HttpClient>());
            }
            catch (Exception exception) when (exception is HttpRequestException or InvalidDataException or OperationCanceledException)
            {
                _hasDownloadFailed = true;
            }
            finally
            {
                _isDownloading = false;
            }
        }

        await CountComplexity();
    }

    /// <summary>
    /// Counts the cognitive complexity of the output when the page shows it and has not counted it yet, and again when
    /// another output replaces it meanwhile. A call during a count leaves the new output to that count
    /// </summary>
    /// <returns>A task that completes when the output shown is counted</returns>
    private async Task CountComplexity()
    {
        if (_isCounting)
        {
            return;
        }

        _isCounting = true;

        try
        {
            while (_isComplexityShown
                   && _typeInformation != null
                   && _isOutputScored
                   && _hasMemberToScore
                   && _complexity == null)
            {
                var output = _outputHighlighting;
                var complexity = await PlaygroundComplexityCounter.CountAsync(output.Tree, _typeInformation);

                if (ReferenceEquals(output, _outputHighlighting))
                {
                    _complexity = complexity;
                    _hasCounted = true;
                }
            }
        }
        finally
        {
            _isCounting = false;
        }
    }

    /// <summary>
    /// Gets the line about the cognitive complexity: why the output has no notes, or that a total can differ (PLAY-021,
    /// PLAY-023, PLAY-024)
    /// </summary>
    /// <returns>The line, or <see langword="null"/> when there is nothing to say</returns>
    private string GetComplexityLine()
    {
        if (_isComplexityShown == false
            || _isOutputScored == false)
        {
            return null;
        }

        if (_hasMemberToScore == false
            || _complexity?.Rows.Count == 0)
        {
            return "This code has no member that RH2009 scores.";
        }

        if (_complexity != null)
        {
            return _complexity.CanDiffer
                       ? "Some types in this code are unknown here, so a total can differ from the one RH2009 computes in your project."
                       : null;
        }

        return _hasDownloadFailed
                   ? "The .NET type information could not be loaded, so the complexity is not shown."
                   : "Loading .NET type information…";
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
        // The notes appear together with the output they belong to, so the page keeps what it shows while it counts. Before
        // the first count, which takes longer, it shows the line that says why there are no notes yet
        if (_isCounting
            && _hasCounted
            && _isComplexityShown)
        {
            return false;
        }

        // Every format and every highlighting replaces the input's highlighting, so it stands for the output, the message,
        // and the coloured copy too. An input event left to the deferred highlighting changes only the input's text, which the
        // text area already shows, so the page renders only when the highlighting or what it shows about the cognitive
        // complexity changed
        var state = (_inputHighlighting, _isComplexityShown, _complexity, GetComplexityLine());

        if (state == _renderedState)
        {
            return false;
        }

        _renderedState = state;

        return true;
    }

    #endregion // ComponentBase
}