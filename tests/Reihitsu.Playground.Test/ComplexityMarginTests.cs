using System;
using System.Linq;

using AngleSharp.Dom;

using Bunit;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains tests for the margin that shows the complexity notes, read from the rendered markup and the computed style of the
/// Playground's stylesheet. The width of the margin, the place of a note on the screen, and the cut itself exist only in a
/// browser
/// </summary>
[TestClass]
public class ComplexityMarginTests
{
    #region Constants

    /// <summary>
    /// The note of <see cref="ComplexitySamples.Flat"/> that is longer than the margin
    /// </summary>
    private const string LongNote = "Validate: total 17, not reported: nothing is nested";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: each line shows its notes, every other line none, and the output's text stays the
    /// code; under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">The line ending of the input</param>
    [TestMethod]
    [Requirement("PLAY-017")]
    [Requirement("PLAY-018")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public void SpecExampleShowsTheNotesLeftOfTheirLines(string endOfLine)
    {
        var source = ComplexitySamples.Sum.Replace("\n", endOfLine, StringComparison.Ordinal);

        using (var page = ComplexityPage.Show(source))
        {
            Assert.AreEqual(ComplexitySamples.SumNotes, page.GetNotes());
            Assert.AreEqual(source, page.Output, "The notes must not become part of the output's text.");
        }
    }

    /// <summary>
    /// Verifies that the margin stands in the output's column in front of the code, and that selecting the output leaves the
    /// notes out
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-017")]
    public void MarginStandsInFrontOfTheCodeAndIsNotSelected()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Sum))
        {
            foreach (var dark in new[] { false, true })
            {
                var document = PlaygroundStyles.CreateDocument(page.Page.Markup, dark);
                var column = document.QuerySelector("#playground-output").Closest(".playground-column");
                var elements = column.QuerySelectorAll("*").ToList();
                var margin = column.QuerySelector(".playground-notes");

                Assert.IsNotNull(margin, "The margin must stand in the output's column.");
                Assert.IsLessThan(elements.FindIndex(element => element.Id == "playground-output"),
                                  elements.IndexOf(margin),
                                  "The margin must stand in front of the code.");

                foreach (var element in margin.QuerySelectorAll("*").Prepend(margin).Where(element => element.TextContent.Trim().Length > 0))
                {
                    Assert.IsTrue(IsUnselectable(document, element, margin), $"A note must not be selected with the output: {element.OuterHtml}");
                }
            }
        }
    }

    /// <summary>
    /// Verifies that the page shows no margin when no line has a note
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-017")]
    public void WithoutNotesThereIsNoMargin()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Sum))
        {
            Assert.IsNotEmpty(page.Page.FindAll(".playground-notes"));

            page.Format(ComplexitySamples.NoMember);

            Assert.IsEmpty(page.Page.FindAll(".playground-notes"));
        }
    }

    /// <summary>
    /// Verifies that the notes of a line stay on one line and are cut off with an ellipsis where the margin ends
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-017")]
    public void LongNotesAreCutOffWithAnEllipsis()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Flat))
        {
            var document = PlaygroundStyles.CreateDocument(page.Page.Markup, false);
            var row = GetLongRow(document);
            var cut = row.QuerySelectorAll("*")
                         .Prepend(row)
                         .FirstOrDefault(element => PlaygroundStyles.GetComputed(document, element, "text-overflow") == "ellipsis");

            Assert.IsNotNull(cut, "The notes of a line must be cut off with an ellipsis.");
            Assert.IsTrue(PlaygroundStyles.GetComputed(document, cut, "overflow-x") is "hidden" or "clip"
                          || PlaygroundStyles.GetComputed(document, cut, "overflow") is "hidden" or "clip",
                          "Only a box that hides its overflow shows an ellipsis.");
            Assert.IsTrue(PlaygroundStyles.GetComputed(document, cut, "white-space") is "pre" or "nowrap", "The notes of a line must not wrap.");
        }
    }

    /// <summary>
    /// Verifies that the stylesheet has a rule for a line of notes that is pointed at and one for the current line while the
    /// margin has the focus, and that a tap reaches a long line that is not the current one: it takes the focus, or it becomes
    /// the current line
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-017")]
    public void LongNotesAreReachedByPointerTapAndKeyboard()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Flat))
        {
            var rules = PlaygroundStyles.GetRulesNaming("playground-note");

            Assert.IsTrue(Array.Exists(rules, rule => rule.Contains(":hover", StringComparison.Ordinal)),
                          "A note that is pointed at must be shown in full.");
            Assert.IsTrue(Array.Exists(rules, rule => rule.Contains(":focus", StringComparison.Ordinal)),
                          "The current line must be shown in full while the margin has the focus.");

            page.Press("ArrowDown");

            Assert.AreNotEqual(LongNote, page.GetCurrentNotes());

            if (GetLongRow(PlaygroundStyles.CreateDocument(page.Page.Markup, false)).QuerySelector("[tabindex]") == null)
            {
                page.Page.FindAll(".playground-note").Single(note => note.TextContent == LongNote).Click();
                PlaygroundMarkup.Settle(page.Page);

                Assert.AreEqual(LongNote, page.GetCurrentNotes(), "A tapped line of notes must be shown in full.");
            }
        }
    }

    /// <summary>
    /// Verifies that the margin stays in place when the code scrolls sideways and moves with it when it scrolls up or down: the
    /// margin sticks to the left edge of the box that scrolls both, or only the code lies in the box that scrolls sideways; and
    /// the box that scrolls the output up and down holds both
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-017")]
    public void OnlyTheCodeScrollsSideways()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Sum))
        {
            var document = PlaygroundStyles.CreateDocument(page.Page.Markup, false);
            var margin = document.QuerySelector(".playground-notes");
            var scroller = document.QuerySelector("#playground-output");

            while (PlaygroundStyles.GetComputed(document, scroller, "overflow-x") is not ("auto" or "scroll"))
            {
                scroller = scroller.ParentElement;

                Assert.IsNotNull(scroller, "The output must scroll horizontally.");
            }

            if (scroller.Contains(margin))
            {
                Assert.AreEqual("sticky", PlaygroundStyles.GetComputed(document, margin, "position"), "The margin must stay in place.");
                Assert.IsTrue(PlaygroundStyles.GetComputed(document, margin, "left") is "0" or "0px", "The margin must stay at the left edge.");
            }

            Assert.IsTrue(PlaygroundMarkup.GetOutputPane(document).Contains(margin), "The margin must scroll up and down with the code.");
        }
    }

    /// <summary>
    /// Gets the row of the note that is longer than the margin
    /// </summary>
    /// <param name="document">The document</param>
    /// <returns>The row</returns>
    private static IElement GetLongRow(IDocument document)
    {
        return document.QuerySelector(".playground-notes")
                       .Children
                       .Single(row => row.TextContent.Trim() == LongNote);
    }

    /// <summary>
    /// Checks whether an element, or a box around it up to the margin, computes <c>user-select</c> to <c>none</c>; a child takes
    /// the value of its parent unless it has its own
    /// </summary>
    /// <param name="document">The styled document</param>
    /// <param name="element">The element</param>
    /// <param name="margin">The margin</param>
    /// <returns><see langword="true"/> when the element's text cannot be selected</returns>
    private static bool IsUnselectable(IDocument document, IElement element, IElement margin)
    {
        for (var current = element; current != null; current = current == margin ? null : current.ParentElement)
        {
            var value = PlaygroundStyles.GetComputed(document, current, "user-select");

            if (value is not ("" or "auto"))
            {
                return value == "none";
            }
        }

        return false;
    }

    #endregion // Methods
}