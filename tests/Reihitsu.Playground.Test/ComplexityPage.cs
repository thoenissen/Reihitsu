using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;

using AngleSharp.Dom;

using Bunit;

using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Playground.Pages;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Drives a rendered <see cref="Home"/> page with the checkbox "Show cognitive complexity" and reads what it shows about the
/// cognitive complexity. The contract these tests rely on, besides that of <see cref="PlaygroundMarkup"/>:
/// <list type="bullet">
/// <item>
/// <description>
/// The page gets the .NET type information through the <see cref="HttpClient"/> its service provider holds, whose base address
/// is the page's own, and asks for that service only once the checkbox is ticked. It keeps the type information for as long as
/// the page or its service provider lives, not in a static member.
/// </description>
/// </item>
/// <item><description>The checkbox is the only <c>input[type=checkbox]</c> and reacts to its <c>change</c> event.</description></item>
/// <item>
/// <description>
/// The margin is one element <c>.playground-notes</c> in the output's column, in front of the output's text and outside
/// <c>#playground-output</c>; it exists only while a line has a note. Its child elements are rows: the n-th row stands at the
/// output's n-th line, and the row of a line without a note has no text. The text of a row is its notes in full, each in an
/// element <c>.playground-note</c>, with <c>", "</c> between them.
/// </description>
/// </item>
/// <item>
/// <description>
/// Exactly one element of the margin, the margin itself included, is a tab stop (<c>tabindex="0"</c>): the margin as a whole, or
/// the current line of notes; anything else in it that takes the focus has <c>tabindex="-1"</c>. Exactly one element of the
/// margin has <c>aria-current="true"</c>, also while the margin does not have the focus: the current line of notes, whose text
/// is all the notes of its row. The component handles the <c>keydown</c> event of the tab stop, with the keys
/// <c>ArrowDown</c> and <c>ArrowUp</c>. It may call JavaScript, to move the focus or to scroll, and must not need an answer.
/// </description>
/// </item>
/// <item>
/// <description>
/// A click or tap on a note makes its line the current one, on the <c>focus</c> the browser gives to the closest element around
/// the note that has a <c>tabindex</c>, or on the click itself.
/// </description>
/// </item>
/// <item><description>A line about the complexity is the text of an element with the role <c>status</c>; without a line, that element is missing or empty.</description></item>
/// </list>
/// </summary>
internal sealed class ComplexityPage : IDisposable
{
    #region Constants

    /// <summary>
    /// The line shown while the .NET type information is downloaded
    /// </summary>
    internal const string LoadingLine = "Loading .NET type information…";

    /// <summary>
    /// The line shown when the download failed
    /// </summary>
    internal const string FailedLine = "The .NET type information could not be loaded, so the complexity is not shown.";

    /// <summary>
    /// The line shown when an unknown type can change a total
    /// </summary>
    internal const string UnknownTypesLine = "Some types in this code are unknown here, so a total can differ from the one RH2009 computes in your project.";

    /// <summary>
    /// The line shown when no member is judged
    /// </summary>
    internal const string NoMemberLine = "This code has no member that RH2009 scores.";

    /// <summary>
    /// Selects the checkbox
    /// </summary>
    private const string CheckboxSelector = "input[type='checkbox']";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The longest time a test waits for the page; only a page that never reaches the state takes it
    /// </summary>
    private static readonly TimeSpan _patience = TimeSpan.FromSeconds(60);

    /// <summary>
    /// The test context
    /// </summary>
    private readonly BunitContext _context = new();

    /// <summary>
    /// What the last "Format" gives; <see langword="null"/> until it is pressed
    /// </summary>
    private PlaygroundFormatResult? _formatted;

    /// <summary>
    /// Whether the checkbox is ticked
    /// </summary>
    private bool _isTicked;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor. Renders the page, served by <see cref="Site"/>
    /// </summary>
    internal ComplexityPage()
    {
        _context.Services.AddSingleton(_ => new HttpClient(Site)
                                            {
                                                BaseAddress = PlaygroundSite.Address
                                            });

        // The margin may move the focus and scroll through JavaScript, which only a browser runs
        _context.JSInterop.Mode = JSRuntimeMode.Loose;

        Page = _context.Render<Home>();
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// The site the page is served from
    /// </summary>
    internal PlaygroundSite Site { get; } = new();

    /// <summary>
    /// The rendered page
    /// </summary>
    internal IRenderedComponent<Home> Page { get; }

    /// <summary>
    /// The checkbox
    /// </summary>
    internal IElement Checkbox
    {
        get
        {
            var boxes = Page.FindAll(CheckboxSelector);

            Assert.HasCount(1, boxes, "The page must show one checkbox.");

            return boxes[0];
        }
    }

    /// <summary>
    /// The line about the complexity below the button, or an empty string
    /// </summary>
    internal string Line => string.Join(" | ",
                                        Page.FindAll("[role='status']")
                                            .Select(element => element.TextContent.Trim())
                                            .Where(text => text.Length > 0));

    /// <summary>
    /// The text of the output
    /// </summary>
    internal string Output => PlaygroundMarkup.GetOutputText(Page);

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Renders the page, formats a source, ticks the checkbox, and waits until the download is done
    /// </summary>
    /// <param name="source">The source</param>
    /// <returns>The page</returns>
    internal static ComplexityPage Show(string source)
    {
        var page = new ComplexityPage();

        try
        {
            page.Format(source);
            page.Tick();
            page.WaitForDownload();
        }
        catch
        {
            page.Dispose();

            throw;
        }

        return page;
    }

    /// <summary>
    /// Shows a source and gets the notes of its output as <see cref="GetNotes"/> does
    /// </summary>
    /// <param name="source">The source</param>
    /// <returns>The notes</returns>
    internal static string ShowNotes(string source)
    {
        using (var page = Show(source))
        {
            return page.GetNotes();
        }
    }

    /// <summary>
    /// Shows a source and gets the text of its notes, line by line
    /// </summary>
    /// <param name="source">The source</param>
    /// <returns>The notes of each line that has one</returns>
    internal static string[] ShowNoteTexts(string source)
    {
        using (var page = Show(source))
        {
            return page.GetNoteTexts();
        }
    }

    /// <summary>
    /// Enters a text into the input, presses "Format", and waits until the page shows the new output and, with the checkbox
    /// ticked, what it says about its complexity
    /// </summary>
    /// <param name="source">The text</param>
    internal void Format(string source)
    {
        _formatted = PlaygroundFormatter.Format(source);

        PlaygroundMarkup.Format(Page, source);
        WaitForCount();
    }

    /// <summary>
    /// Presses "Format" with the input as it is, and waits until the page shows the result. The output and its notes can be the
    /// same as before, so they do not tell when the page is done; it renders again only then, because it skips every rendering
    /// while it counts
    /// </summary>
    internal void FormatAgain()
    {
        var rendersBefore = Page.RenderCount;

        Page.Find("button").Click();

        Assert.IsTrue(SpinWait.SpinUntil(() => Page.InvokeAsync(() => Page.RenderCount > rendersBefore && IsUpToDate()).GetAwaiter().GetResult(),
                                         _patience),
                      "The page must render the result of \"Format\".");
    }

    /// <summary>
    /// Ticks the checkbox, and waits until the page shows the notes of the output or a line that says why there are none
    /// </summary>
    internal void Tick()
    {
        Checkbox.Change(true);
        _isTicked = true;

        PlaygroundMarkup.Settle(Page);
        WaitForCount();
    }

    /// <summary>
    /// Unticks the checkbox
    /// </summary>
    internal void Untick()
    {
        Checkbox.Change(false);
        _isTicked = false;

        PlaygroundMarkup.Settle(Page);
    }

    /// <summary>
    /// Presses a key in the margin's tab stop
    /// </summary>
    /// <param name="key">The key</param>
    /// <param name="times">How often the key is pressed</param>
    internal void Press(string key, int times = 1)
    {
        for (var press = 0; press < times; press++)
        {
            GetMarginStop().KeyDown(key);
            PlaygroundMarkup.Settle(Page);
        }
    }

    /// <summary>
    /// Clicks or taps a note, with the events a browser raises for it: it gives the focus to the closest element around the note
    /// that can have it
    /// </summary>
    /// <param name="text">The text of the note, which only one note has</param>
    internal void Tap(string text)
    {
        Raise(FindNote, "onmousedown", new MouseEventArgs());
        Raise(FindFocusTarget, "onfocus", new FocusEventArgs());
        Raise(FindFocusTarget, "onfocusin", new FocusEventArgs());
        Raise(FindNote, "onclick", new MouseEventArgs());

        IElement FindNote()
        {
            return Page.FindAll(".playground-note").Single(note => note.TextContent.Trim() == text);
        }

        IElement FindFocusTarget()
        {
            var target = FindNote().Closest("[tabindex]");

            Assert.IsNotNull(target?.Closest(".playground-notes"), "A click on a note must move the focus into the margin.");

            return target;
        }
    }

    /// <summary>
    /// Moves the focus out of the margin, as Tab on its tab stop does
    /// </summary>
    internal void LeaveMargin()
    {
        Raise(GetMarginStop, "onblur", new FocusEventArgs());
        Raise(GetMarginStop, "onfocusout", new FocusEventArgs());
    }

    /// <summary>
    /// Moves the focus into the margin, as Tab in front of it or Shift+Tab behind it does: to its tab stop
    /// </summary>
    internal void EnterMargin()
    {
        Raise(GetMarginStop, "onfocus", new FocusEventArgs());
        Raise(GetMarginStop, "onfocusin", new FocusEventArgs());
    }

    /// <summary>
    /// Gets the notes of the current line, and asserts that the margin marks one whole line of notes as the current one and that
    /// its tab stop is this line or the margin as a whole
    /// </summary>
    /// <returns>The notes</returns>
    internal string GetCurrentNotes()
    {
        var margin = Page.Find(".playground-notes");
        var marked = margin.QuerySelectorAll("[aria-current='true']");

        Assert.HasCount(1, marked, "The margin must mark exactly one line of notes as the current one.");

        var row = margin.Children.Single(row => row.Contains(marked[0]));
        var stop = GetMarginStop();

        Assert.IsNotEmpty(row.TextContent.Trim(), "A line without notes must not be the current one.");
        Assert.AreEqual(row.TextContent.Trim(), marked[0].TextContent.Trim(), "The whole line of notes must be marked.");
        Assert.IsTrue(stop.ClassList.Contains("playground-notes") || row.Contains(stop),
                      $"The tab stop must be the margin or its current line: {stop.OuterHtml}");

        return marked[0].TextContent.Trim();
    }

    /// <summary>
    /// Waits until the page no longer shows the line about a running download
    /// </summary>
    internal void WaitForDownload()
    {
        Page.WaitForState(() => Line != LoadingLine, _patience);
    }

    /// <summary>
    /// Waits until the page shows a line about the complexity
    /// </summary>
    /// <param name="line">The line</param>
    internal void WaitForLine(string line)
    {
        Page.WaitForState(() => Line == line, _patience);
    }

    /// <summary>
    /// Waits until the site has answered every request, and until the page has finished the work it queued meanwhile
    /// </summary>
    internal void WaitForAnswers()
    {
        Assert.IsTrue(SpinWait.SpinUntil(() => Site.IsIdle, _patience), "The site must answer every request.");

        PlaygroundMarkup.Settle(Page);
    }

    /// <summary>
    /// Waits until the site was asked for at least one file more
    /// </summary>
    /// <param name="count">The number of requests before</param>
    internal void WaitForRequestAfter(int count)
    {
        Assert.IsTrue(SpinWait.SpinUntil(() => Site.Requests.Count > count, _patience), "The page must ask the site for the type information.");
    }

    /// <summary>
    /// Gets the notes of each line of the output, the one of a line without a note empty
    /// </summary>
    /// <returns>The notes; empty when the page shows no margin</returns>
    internal string[] GetRows()
    {
        var margins = Page.FindAll(".playground-notes");

        if (margins.Count == 0)
        {
            return [];
        }

        Assert.HasCount(1, margins, "The page must show one margin.");
        Assert.IsNull(margins[0].Closest("#playground-output"), "The margin must not be part of the output's text.");

        var rows = margins[0].Children.Select(row => row.TextContent.Trim()).ToArray();

        foreach (var row in margins[0].Children)
        {
            Assert.AreEqual(string.Join(", ", row.QuerySelectorAll(".playground-note").Select(note => note.TextContent.Trim())),
                            row.TextContent.Trim(),
                            "A row must show its notes separated by a comma and a space.");
        }

        Assert.IsTrue(Array.Exists(rows, row => row.Length > 0), "Without a note, the page must show no margin.");
        Assert.IsLessThanOrEqualTo(Output.Split('\n').Length, rows.Length, "The margin must not have more rows than the output has lines.");

        return rows;
    }

    /// <summary>
    /// Gets the text of the notes of each line that has one
    /// </summary>
    /// <returns>The notes, line by line</returns>
    internal string[] GetNoteTexts()
    {
        return Array.FindAll(GetRows(), row => row.Length > 0);
    }

    /// <summary>
    /// Gets the lines that carry notes the way the spec writes them: the notes, filled up to the longest one, a bar, and the
    /// line's code
    /// </summary>
    /// <param name="select">Selects the lines by their notes; <see langword="null"/> for every line that has a note</param>
    /// <returns>The lines</returns>
    internal string GetNotes(Predicate<string> select = null)
    {
        var code = Output.Split('\n');
        var lines = new List<(string Notes, string Code)>();

        foreach (var (index, notes) in GetRows().Index())
        {
            if (notes.Length > 0
                && select?.Invoke(notes) != false)
            {
                lines.Add((notes, code[index].TrimEnd('\r')));
            }
        }

        var width = lines.Select(line => line.Notes.Length).DefaultIfEmpty().Max();

        return string.Join("\n", lines.Select(line => $"{line.Notes.PadRight(width)} | {line.Code}"));
    }

    /// <summary>
    /// Gets every total the page shows, with the one-based number of its line
    /// </summary>
    /// <returns>The line and the total of each scored member, in the order of the code</returns>
    internal List<(int Line, int Total)> GetTotals()
    {
        const string marker = ": total ";

        var totals = new List<(int Line, int Total)>();

        foreach (var (index, row) in GetRows().Index())
        {
            for (var start = row.IndexOf(marker, StringComparison.Ordinal);
                 start >= 0;
                 start = row.IndexOf(marker, start + 1, StringComparison.Ordinal))
            {
                var digits = row.Substring(start + marker.Length).TakeWhile(char.IsAsciiDigit).ToArray();

                totals.Add((index + 1, int.Parse(digits, System.Globalization.CultureInfo.InvariantCulture)));
            }
        }

        return totals;
    }

    /// <summary>
    /// Raises an event, which may have no handler: which of a browser's events the page listens to is its own choice
    /// </summary>
    /// <param name="find">Finds the element; an event before this one may have replaced it</param>
    /// <param name="name">The name of the event</param>
    /// <param name="args">The data of the event</param>
    private void Raise(Func<IElement> find, string name, EventArgs args)
    {
        try
        {
            find().TriggerEvent(name, args);
        }
        catch (MissingEventHandlerException)
        {
            // Without a handler, the event changes nothing
        }

        PlaygroundMarkup.Settle(Page);
    }

    /// <summary>
    /// Gets the one element of the margin, the margin itself included, that is a stop in the tab order
    /// </summary>
    /// <returns>The element</returns>
    private IElement GetMarginStop()
    {
        var stops = Page.FindAll(".playground-notes, .playground-notes *").Where(PlaygroundMarkup.IsTabStop).ToList();

        Assert.HasCount(1, stops, "The margin must be one tab stop.");

        return stops[0];
    }

    /// <summary>
    /// Waits until the page is done with what the last action started, as far as the site lets it: the count runs outside the
    /// renderer's dispatcher. The state is read on the dispatcher, so no rendering changes it meanwhile
    /// </summary>
    private void WaitForCount()
    {
        Assert.IsTrue(SpinWait.SpinUntil(() => Page.InvokeAsync(IsUpToDate).GetAwaiter().GetResult(), _patience),
                      "The page must show the new output with its notes, or a line that says why there are none.");
    }

    /// <summary>
    /// Checks whether the page shows the result of the last "Format" and, with the checkbox ticked, notes or a line, unless the
    /// output is one without either: code with a syntax error, or marked as generated. The line about the download is final only
    /// while the site still has to answer
    /// </summary>
    /// <returns><see langword="true"/> when the page is up to date</returns>
    private bool IsUpToDate()
    {
        if (_formatted != null
            && Output != _formatted.Value.Text)
        {
            return false;
        }

        if (_isTicked == false
            || _formatted?.IsGenerated == true
            || _formatted?.Errors?.Count > 0)
        {
            return true;
        }

        return Line switch
               {
                   LoadingLine => Site.IsIdle == false,
                   "" => Page.FindAll(".playground-notes").Count > 0,
                   _ => true
               };
    }

    #endregion // Methods

    #region IDisposable

    /// <inheritdoc/>
    public void Dispose()
    {
        _context.Dispose();
        Site.Dispose();
    }

    #endregion // IDisposable
}