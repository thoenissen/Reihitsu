using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;

using AngleSharp.Dom;

using Bunit;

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
    /// Enters a text into the input and presses "Format"
    /// </summary>
    /// <param name="source">The text</param>
    internal void Format(string source)
    {
        PlaygroundMarkup.Format(Page, source);
    }

    /// <summary>
    /// Ticks the checkbox
    /// </summary>
    internal void Tick()
    {
        Checkbox.Change(true);
        PlaygroundMarkup.Settle(Page);
    }

    /// <summary>
    /// Unticks the checkbox
    /// </summary>
    internal void Untick()
    {
        Checkbox.Change(false);
        PlaygroundMarkup.Settle(Page);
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