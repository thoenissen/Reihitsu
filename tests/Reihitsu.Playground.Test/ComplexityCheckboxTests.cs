using System.Collections.Generic;
using System.Linq;

using AngleSharp.Dom;

using Bunit;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains component tests for the checkbox "Show cognitive complexity" and for where the page shows the lines about the
/// cognitive complexity
/// </summary>
[TestClass]
public class ComplexityCheckboxTests
{
    #region Methods

    /// <summary>
    /// Verifies that the page shows the checkbox with its label next to the "Format" button, below the editors
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-016")]
    public void CheckboxStandsNextToTheFormatButton()
    {
        using (var page = new ComplexityPage())
        {
            var checkbox = page.Checkbox;
            var label = checkbox.Closest("label") ?? page.Page.Find($"label[for='{checkbox.Id}']");
            var button = page.Page.Find("button");
            var neighbours = new[] { button.PreviousElementSibling, button.NextElementSibling };

            Assert.AreEqual("Show cognitive complexity", label.TextContent.Trim());
            Assert.AreEqual("Format", button.TextContent);
            Assert.Contains(neighbour => neighbour != null
                                         && neighbour.QuerySelector("#playground-input") == null
                                         && (neighbour.Matches("input[type='checkbox']")
                                             || neighbour.QuerySelector("input[type='checkbox']") != null),
                            neighbours,
                            "The checkbox must stand next to the button.");
        }
    }

    /// <summary>
    /// Verifies the specification example: the checkbox is unticked on load and the page shows neither a note nor a line; ticking
    /// it shows the note of the example's method, and unticking it removes the note, all without a press of "Format"
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-016")]
    [Requirement("PLAY-019")]
    public void SpecExampleTickingShowsTheNotesAndUntickingRemovesThem()
    {
        using (var page = new ComplexityPage())
        {
            Assert.IsFalse(page.Checkbox.HasAttribute("checked"), "The checkbox must be unticked on load.");
            Assert.IsEmpty(page.GetRows());
            Assert.AreEqual(string.Empty, page.Line);

            page.Tick();

            Assert.AreEqual("Add: total 0 |     public int Add(int a, int b)", page.GetNotes());
            Assert.AreEqual(string.Empty, page.Line);

            page.Untick();

            Assert.IsEmpty(page.GetRows());

            page.Tick();

            Assert.AreEqual("Add: total 0 |     public int Add(int a, int b)", page.GetNotes(), "The notes must appear at once.");
        }
    }

    /// <summary>
    /// Verifies that the page loads nothing in order to show the notes, neither at the first tick nor later, also for marked code
    /// and for names it does not know, and that it shows no line on the way to them
    /// </summary>
    /// <param name="source">The input</param>
    /// <param name="expected">The lines that carry notes</param>
    [TestMethod]
    [Requirement("PLAY-016")]
    [Requirement("PLAY-022")]
    [DataRow(ComplexitySamples.Sum, ComplexitySamples.SumNotes, DisplayName = "known names")]
    [DataRow(ComplexitySamples.Marked, ComplexitySamples.MarkedNotes, DisplayName = "marked code")]
    [DataRow(ComplexitySamples.Unknown, ComplexitySamples.UnknownNotes, DisplayName = "unknown names")]
    public void NotesAppearWithoutALoadAndWithoutALine(string source, string expected)
    {
        using (var page = new ComplexityPage())
        {
            var lines = new List<string>();

            page.Page.OnMarkupUpdated += (_, _) =>
                                         {
                                             lock (lines)
                                             {
                                                 lines.Add(page.Line);
                                             }
                                         };

            page.Format(source);
            page.Tick();

            Assert.AreEqual(expected, page.GetNotes());

            page.Untick();
            page.Tick();
            page.Format(ComplexitySamples.Limit);

            Assert.IsNotEmpty(page.GetRows());
            Assert.IsEmpty(page.Site.Requests, "The page must not load anything.");

            lock (lines)
            {
                Assert.IsNotEmpty(lines);
                Assert.IsTrue(lines.TrueForAll(line => line.Length == 0), $"The page must show no line: {string.Join(" | ", lines)}");
            }
        }
    }

    /// <summary>
    /// Verifies that neither ticking nor unticking the checkbox changes the input, the output, the message box, or the marks
    /// </summary>
    /// <param name="source">The input</param>
    [TestMethod]
    [Requirement("PLAY-016")]
    [DataRow("public class Sample{public int Add(int a,int b){return a+b}", DisplayName = "syntax errors")]
    [DataRow(ComplexitySamples.Unsupported, DisplayName = "unsupported syntax")]
    [DataRow("// <auto-generated/>\nclass C{int M(int a){return a;}}", DisplayName = "generated")]
    public void CheckboxChangesNothingButTheNotes(string source)
    {
        using (var page = new ComplexityPage())
        {
            page.Format(source);

            var before = Read(page);

            page.Tick();

            Assert.AreEqual(before, Read(page));

            page.Untick();

            Assert.AreEqual(before, Read(page));
        }

        static string Read(ComplexityPage page)
        {
            return string.Join("\n---\n",
                               page.Page.Find("#playground-input").GetAttribute("value"),
                               page.Output,
                               string.Join("\n", PlaygroundMarkup.GetMessageLines(page.Page)),
                               string.Join("\n", PlaygroundMarkup.GetMarks(PlaygroundMarkup.GetInputCopy(page.Page))));
        }
    }

    /// <summary>
    /// Verifies that a change of the input does not touch the notes and that the next "Format" replaces them with the output
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-017")]
    public void NotesFollowTheOutputAndNotTheInput()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Sum))
        {
            PlaygroundMarkup.Type(page.Page, "int x;" + ComplexitySamples.Sum);

            Assert.AreEqual(ComplexitySamples.SumNotes, page.GetNotes());

            page.Format(ComplexitySamples.Marked);

            Assert.AreEqual(ComplexitySamples.MarkedNotes, page.GetNotes());
        }
    }

    /// <summary>
    /// Verifies that "Format" replaces the output and the notes together: the page never shows the one with the notes of the
    /// other, nor without notes, while it counts
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-017")]
    public void FormatReplacesTheOutputAndTheNotesTogether()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Sum))
        {
            var states = new List<string>();

            page.Page.OnMarkupUpdated += (_, _) =>
                                         {
                                             lock (states)
                                             {
                                                 states.Add(page.GetNotes());
                                             }
                                         };

            page.Format(ComplexitySamples.Marked);

            lock (states)
            {
                Assert.AreSequenceEqual(new[] { ComplexitySamples.SumNotes, ComplexitySamples.MarkedNotes },
                                        states.Prepend(ComplexitySamples.SumNotes).Distinct().ToList());
            }
        }
    }

    /// <summary>
    /// Verifies the specification example: the line that no member is scored is announced as a status below the button, not as an
    /// alert and without a message box, and unticking the checkbox removes it
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-025")]
    public void SpecExampleLineIsAStatusBelowTheButton()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.NoMember))
        {
            Assert.AreEqual(ComplexityPage.NoMemberLine, page.Line);
            Assert.IsEmpty(page.Page.FindAll(".playground-message"));
            Assert.IsEmpty(page.Page.FindAll("[role='alert']"));

            AssertLineFollows(page, "button", "The line must stand below the button.");

            page.Untick();

            Assert.AreEqual(string.Empty, page.Line);
        }
    }

    /// <summary>
    /// Verifies the specification example: with a message box, the line stands below the box and outside it
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-025")]
    public void SpecExampleLineStandsBelowTheMessageBox()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.UnsupportedWithoutMember))
        {
            var box = page.Page.Find(".playground-message");

            PlaygroundMarkup.AssertBelowFormatButton(box);

            Assert.AreEqual("alert", box.GetAttribute("role"));
            Assert.HasCount(1, PlaygroundMarkup.GetMessageLines(page.Page));
            Assert.AreEqual(ComplexityPage.NoMemberLine, page.Line);
            Assert.IsNull(GetStatus(page).Closest(".playground-message"), "The line must stand outside the message box.");

            AssertLineFollows(page, ".playground-message", "The line must stand below the message box.");
        }
    }

    /// <summary>
    /// Verifies that assistive technology can read every note in full: no note, the longest included, and no box around it is
    /// hidden from it, and the note's text is the whole note
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-025")]
    public void NotesAreReadableByAssistiveTechnology()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Flat))
        {
            var notes = page.Page.FindAll(".playground-note");

            Assert.AreEqual("Validate: total 17, not reported: nothing is nested", notes[0].TextContent.Trim());

            foreach (var note in notes)
            {
                Assert.IsNull(note.Closest("[aria-hidden='true'], [hidden], [inert]"), "A note must not be hidden from assistive technology.");
            }
        }
    }

    /// <summary>
    /// Verifies the specification example: the margin has the accessible name a screen reader says when the margin gets the
    /// focus, and the current line of notes, which stands inside the margin, keeps its own text as what is read
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-025")]
    public void SpecExampleMarginIsNamedForAssistiveTechnology()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Sum))
        {
            var margin = page.Page.Find(".playground-notes");

            Assert.AreEqual("Cognitive complexity", PlaygroundMarkup.GetAccessibleName(page.Page, margin));
            Assert.AreEqual("_step: total 0", page.GetCurrentNotes());
            Assert.IsEmpty(margin.QuerySelectorAll("[aria-label], [aria-labelledby]"), "No other name must replace the text of a line of notes.");
        }
    }

    /// <summary>
    /// Gets the element that shows the line about the complexity
    /// </summary>
    /// <param name="page">The page</param>
    /// <returns>The element</returns>
    private static IElement GetStatus(ComplexityPage page)
    {
        return page.Page.FindAll("[role='status']").Single(element => element.TextContent.Trim().Length > 0);
    }

    /// <summary>
    /// Asserts that the line about the complexity stands behind another element in the document
    /// </summary>
    /// <param name="page">The page</param>
    /// <param name="selector">Selects the element that must stand in front of the line</param>
    /// <param name="message">The message of a failure</param>
    private static void AssertLineFollows(ComplexityPage page, string selector, string message)
    {
        var document = PlaygroundStyles.CreateDocument(page.Page.Markup, false);
        var elements = document.QuerySelectorAll("*").ToList();
        var line = document.QuerySelectorAll("[role='status']").Single(element => element.TextContent.Trim().Length > 0);

        Assert.IsGreaterThan(elements.IndexOf(document.QuerySelector(selector)), elements.IndexOf(line), message);
    }

    #endregion // Methods
}