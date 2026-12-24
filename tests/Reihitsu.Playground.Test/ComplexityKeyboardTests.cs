using System.Linq;

using Bunit;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains tests for the keyboard in the margin that shows the complexity notes: its place in the tab order and the line of
/// notes the arrow keys make the current one. Where the focus really goes, the scrolling, and the look of the current line exist
/// only in a browser
/// </summary>
[TestClass]
public class ComplexityKeyboardTests
{
    #region Constants

    /// <summary>
    /// A code whose only line of notes is that of its method
    /// </summary>
    private const string OneLineOfNotes = "class C{int M(){return 1;}}";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that the margin is one stop between the output pane and the "Format" button, however many lines have notes, and
    /// that it does not keep the browser from moving the focus on Tab
    /// </summary>
    /// <param name="source">The code</param>
    [TestMethod]
    [Requirement("PLAY-017")]
    [DataRow(OneLineOfNotes, DisplayName = "one line of notes")]
    [DataRow(ComplexitySamples.Sum, DisplayName = "seven lines of notes")]
    [DataRow(ComplexitySamples.Members, DisplayName = "many members")]
    public void SpecExampleMarginIsOneTabStopBetweenTheOutputAndTheButton(string source)
    {
        using (var page = ComplexityPage.Show(source))
        {
            Assert.AreSequenceEqual(new[] { "input", "output pane", "margin", "Format" }, GetTabOrder(page));

            // Blazor prevents the default action of every key or of none, and that of Tab is to move the focus
            Assert.DoesNotContain("blazor:onkeydown:preventdefault", page.Page.Markup.ToLowerInvariant(), "Tab must leave the margin.");
        }
    }

    /// <summary>
    /// Verifies that the "Format" button follows the output pane in the tab order while there is no margin: with the checkbox
    /// unticked, and without any note
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-017")]
    public void SpecExampleWithoutAMarginTheButtonFollowsTheOutput()
    {
        var expected = new[] { "input", "output pane", "Format" };

        using (var page = ComplexityPage.Show(ComplexitySamples.NoMember))
        {
            Assert.AreSequenceEqual(expected, GetTabOrder(page));

            page.Format(ComplexitySamples.Sum);
            page.Untick();

            Assert.AreSequenceEqual(expected, GetTabOrder(page));
        }
    }

    /// <summary>
    /// Verifies the specification example: the first line of notes is the current one, the down arrow key makes each next line of
    /// notes the current one and passes over the lines without notes, the up arrow key goes back, and the notes stay as they are
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-017")]
    public void SpecExampleArrowKeysMoveTheCurrentLineOfNotes()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Sum))
        {
            var lines = new[]
                        {
                            "_step: total 0",
                            "Sum: total 10",
                            "+1 foreach",
                            "+2 if (nesting 1), +1 &&",
                            "+1 else",
                            "+3 ?: (nesting 2)",
                            "+2 if (nesting 1)"
                        };

            Assert.AreEqual(lines[0], page.GetCurrentNotes());

            foreach (var line in lines.Skip(1))
            {
                page.Press("ArrowDown");

                Assert.AreEqual(line, page.GetCurrentNotes());
            }

            foreach (var line in lines.SkipLast(1).Reverse())
            {
                page.Press("ArrowUp");

                Assert.AreEqual(line, page.GetCurrentNotes());
            }

            Assert.AreEqual(ComplexitySamples.SumNotes, page.GetNotes());
        }
    }

    /// <summary>
    /// Verifies that the arrow keys change nothing at the first and at the last line of notes, however often they are pressed: the
    /// next press the other way moves by one line
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-017")]
    public void ArrowKeysStopAtTheFirstAndTheLastLineOfNotes()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Sum))
        {
            page.Press("ArrowUp", 2);

            Assert.AreEqual("_step: total 0", page.GetCurrentNotes());

            page.Press("ArrowDown");

            Assert.AreEqual("Sum: total 10", page.GetCurrentNotes());

            page.Press("ArrowDown", 7);

            Assert.AreEqual("+2 if (nesting 1)", page.GetCurrentNotes());

            page.Press("ArrowUp");

            Assert.AreEqual("+3 ?: (nesting 2)", page.GetCurrentNotes());
        }
    }

    /// <summary>
    /// Verifies that a margin with one line of notes keeps it as the current one
    /// </summary>
    /// <param name="key">The key</param>
    [TestMethod]
    [Requirement("PLAY-017")]
    [DataRow("ArrowDown")]
    [DataRow("ArrowUp")]
    public void ArrowKeysKeepTheOnlyLineOfNotes(string key)
    {
        using (var page = ComplexityPage.Show(OneLineOfNotes))
        {
            page.Press(key);

            Assert.AreEqual("M: total 0", page.GetCurrentNotes());
        }
    }

    /// <summary>
    /// Verifies that the first line of notes is the current one again after "Format" shows new notes, also when those have fewer
    /// lines than the one that was current
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-017")]
    public void NewNotesStartAtTheirFirstLine()
    {
        using (var page = ComplexityPage.Show(ComplexitySamples.Sum))
        {
            page.Press("ArrowDown", 6);

            Assert.AreEqual("+2 if (nesting 1)", page.GetCurrentNotes());

            page.Format(ComplexitySamples.Marked);

            Assert.AreEqual("Second: total 1", page.GetCurrentNotes());

            page.Press("ArrowDown");

            Assert.AreEqual("+1 ?:", page.GetCurrentNotes());
        }
    }

    /// <summary>
    /// Gets the stops of the tab order from the input to the "Format" button, by their role on the page
    /// </summary>
    /// <param name="page">The page</param>
    /// <returns>The stops</returns>
    private static string[] GetTabOrder(ComplexityPage page)
    {
        var stops = page.Page.FindAll("*").Where(PlaygroundMarkup.IsTabStop).ToList();

        // A positive index would move an element in front of all others
        Assert.IsTrue(stops.TrueForAll(stop => (stop.GetAttribute("tabindex") ?? "0") == "0"), "The tab order must be the order of the document.");

        var names = stops.ConvertAll(stop => stop switch
                                             {
                                                 { Id: "playground-input" } => "input",
                                                 _ when stop.TextContent == "Format" => "Format",
                                                 _ when stop.Closest(".playground-notes") != null => "margin",
                                                 _ when stop.QuerySelector("#playground-output") != null
                                                        || stop.Id == "playground-output" => "output pane",
                                                 _ => stop.OuterHtml
                                             });

        return [.. names.Take(names.IndexOf("Format") + 1)];
    }

    #endregion // Methods
}