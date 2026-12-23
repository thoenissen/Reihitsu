using System.Collections.Generic;
using System.Linq;

using Bunit;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Playground.Pages;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Contains component tests for the <see cref="Home"/> page under a burst of <c>input</c> events that all reach the page
/// before work it deferred for an earlier event can run (<see cref="PlaygroundMarkup.InputBurst{TComponent}"/>), as queued
/// events reach it in a browser while it is busy, for example under key repeat. Each test asserts the state of the page once
/// it has finished that work: the same state a page shows that received the events one at a time. None of them shows
/// whether the page coalesced the events, only that the final state is right however it handled them
/// </summary>
[TestClass]
public class InputBurstTests
{
    #region Constants

    /// <summary>
    /// The example the page opens with
    /// </summary>
    private const string ExampleSource = "public class Sample{public int Add(int a,int b){return a+b;}}";

    /// <summary>
    /// The formatted example: the output of PLAY-003's example
    /// </summary>
    private const string FormattedExampleSource = "public class Sample\n{\n    public int Add(int a, int b)\n    {\n        return a + b;\n    }\n}";

    /// <summary>
    /// The input of PLAY-006's second example
    /// </summary>
    private const string MissingSemicolonAndBraceSource = "public class Sample{public int Add(int a,int b){return a+b}";

    /// <summary>
    /// The input of the PLAY-008 example
    /// </summary>
    private const string UnsupportedSource = "class C\n{\n    void M()\n    {\n        int /* c */ a = 1;\n    }\n}";

    /// <summary>
    /// The kind of source with a syntax error
    /// </summary>
    private const string Errors = "errors";

    /// <summary>
    /// The kind of source with an unsupported shape
    /// </summary>
    private const string Unsupported = "unsupported";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The message lines of PLAY-006's second example
    /// </summary>
    private static readonly string[] _missingSemicolonAndBraceLines = [
                                                                          "The input contains syntax errors and was left unchanged.",
                                                                          "line 1, column 59 — CS1002: ; expected",
                                                                          "line 1, column 60 — CS1513: } expected"
                                                                      ];

    /// <summary>
    /// The marks of PLAY-006's second example (PLAY-014)
    /// </summary>
    private static readonly string[] _missingSemicolonAndBraceMarks = ["58:}", "59:"];

    /// <summary>
    /// The message lines of the PLAY-008 example
    /// </summary>
    private static readonly string[] _unsupportedLines = ["The input contains syntax the formatter does not support and was left unchanged: line 5, column 13 — a comment between a variable declaration's own tokens."];

    /// <summary>
    /// The mark of the PLAY-008 example (PLAY-014)
    /// </summary>
    private static readonly string[] _unsupportedMarks = ["41:/* c */"];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies that after a burst that opens and closes a delimited comment in front of code, which recolours the code behind
    /// it, the coloured copy is the one a fresh page shows for the burst's last text, and that every render during the burst
    /// writes the text of the event just received into the text area, never an older one
    /// </summary>
    /// <param name="count">The number of events in the burst</param>
    /// <param name="lineEnding">The line ending of the text</param>
    [TestMethod]
    [DataRow(2, "\n")]
    [DataRow(3, "\n")]
    [DataRow(5, "\n")]
    [DataRow(2, "\r\n")]
    [DataRow(3, "\r\n")]
    [DataRow(5, "\r\n")]
    [Requirement("PLAY-002")]
    [Requirement("PLAY-011")]
    public void BurstShowsTheLastTextAsAFreshPageAndNeverWritesBackAnOlderText(int count, string lineEnding)
    {
        var code = string.Join(lineEnding, "class C", "{", "    int a = 1;", "    string b = \"x\";", "}", string.Empty);
        var texts = new[] { "/", "/*", "/* x", "/* x*", "/* x*/" }.Take(count)
                                                                  .Select(prefix => prefix + code)
                                                                  .ToList();

        using (var context = new BunitContext())
        {
            var page = context.Render<Home>();
            var rendersBefore = page.RenderCount;
            var states = PlaygroundMarkup.InputBurst(page, texts);

            AssertRendersWroteTheLatestText(states, texts, rendersBefore);

            PlaygroundMarkup.Settle(page);

            Assert.AreEqual(ToMarkupValue(texts[^1]),
                            page.Find("#playground-input").GetAttribute("value"),
                            "Once the page is done, the text area must hold the burst's last text.");
            AssertCopyMatchesFreshPage(context, page, texts[^1]);
        }
    }

    /// <summary>
    /// Verifies that a burst of half-typed code changes neither the output nor the message box, during the burst and once the
    /// page is done
    /// </summary>
    /// <param name="count">The number of events in the burst</param>
    [TestMethod]
    [DataRow(2)]
    [DataRow(3)]
    [Requirement("PLAY-004")]
    public void BurstDoesNotChangeTheOutput(int count)
    {
        var texts = new[] { "class C{", "class C{int", "class C{int x" }.Take(count)
                                                                        .ToList();

        using (var context = new BunitContext())
        {
            var page = context.Render<Home>();

            Assert.AreEqual(FormattedExampleSource, PlaygroundMarkup.GetOutputText(page));

            var states = PlaygroundMarkup.InputBurst(page, texts);

            foreach (var state in states)
            {
                Assert.AreEqual(FormattedExampleSource, state.Output, "Typing must not change the output.");
            }

            PlaygroundMarkup.Settle(page);

            Assert.AreEqual(FormattedExampleSource, PlaygroundMarkup.GetOutputText(page), "Typing must not change the output.");
            Assert.IsEmpty(page.FindAll(".playground-message"), "Typing must not show a message.");
        }
    }

    /// <summary>
    /// Verifies that a burst after a format that set marks, ending in a text the format did not see, removes every mark and
    /// leaves the message box as it is
    /// </summary>
    /// <param name="kind">The kind of the formatted source: <see cref="Errors"/> or <see cref="Unsupported"/></param>
    /// <param name="count">The number of events in the burst</param>
    [TestMethod]
    [DataRow(Errors, 2)]
    [DataRow(Errors, 3)]
    [DataRow(Unsupported, 2)]
    [DataRow(Unsupported, 3)]
    [Requirement("PLAY-013")]
    [Requirement("PLAY-014")]
    public void BurstAfterAFormatThatSetMarksRemovesEveryMark(string kind, int count)
    {
        var source = GetSource(kind);
        var texts = new[] { "i", "in", "int" }.Take(count)
                                              .Select(prefix => prefix + source)
                                              .ToList();

        AssertBurstAfterMarksRemovesThem(source, texts);
    }

    /// <summary>
    /// Verifies that a burst after a format that set marks, which inserts text and deletes it again so it ends in the text the
    /// format saw, still removes every mark, because the text changed, and leaves the message box as it is
    /// </summary>
    /// <param name="kind">The kind of the formatted source: <see cref="Errors"/> or <see cref="Unsupported"/></param>
    /// <param name="count">The number of events in the burst</param>
    [TestMethod]
    [DataRow(Errors, 2)]
    [DataRow(Errors, 3)]
    [DataRow(Unsupported, 2)]
    [DataRow(Unsupported, 3)]
    [Requirement("PLAY-013")]
    [Requirement("PLAY-014")]
    public void BurstThatEndsInTheFormattedTextStillRemovesEveryMark(string kind, int count)
    {
        var source = GetSource(kind);
        var texts = count == 2
                        ? new List<string>
                          {
                              "x" + source,
                              source
                          }
                        : ["x" + source, "xy" + source, source];

        AssertBurstAfterMarksRemovesThem(source, texts);
    }

    /// <summary>
    /// Verifies that "Format" pressed while the events of a burst ending in input with syntax errors are not yet finished
    /// formats the burst's last text and shows its message, and that its marks are shown and stay once the page is done
    /// </summary>
    /// <param name="count">The number of events in the burst</param>
    /// <param name="startWithMarks">Whether a format of other input set marks before the burst</param>
    [TestMethod]
    [DataRow(1, false)]
    [DataRow(2, false)]
    [DataRow(3, false)]
    [DataRow(1, true)]
    [DataRow(2, true)]
    [DataRow(3, true)]
    [Requirement("PLAY-004")]
    [Requirement("PLAY-006")]
    [Requirement("PLAY-014")]
    public void FormatPressedDuringABurstMarksTheErrorsOfTheLastText(int count, bool startWithMarks)
    {
        AssertFormatDuringBurstMarksTheLastText(MissingSemicolonAndBraceSource,
                                                startWithMarks ? UnsupportedSource : null,
                                                count,
                                                _missingSemicolonAndBraceLines,
                                                _missingSemicolonAndBraceMarks);
    }

    /// <summary>
    /// Verifies that "Format" pressed while the events of a burst ending in input with an unsupported shape are not yet
    /// finished formats the burst's last text and shows its message, and that its mark is shown and stays once the page is
    /// done
    /// </summary>
    /// <param name="count">The number of events in the burst</param>
    /// <param name="startWithMarks">Whether a format of other input set marks before the burst</param>
    [TestMethod]
    [DataRow(1, false)]
    [DataRow(2, false)]
    [DataRow(3, false)]
    [DataRow(1, true)]
    [DataRow(2, true)]
    [DataRow(3, true)]
    [Requirement("PLAY-004")]
    [Requirement("PLAY-008")]
    [Requirement("PLAY-014")]
    public void FormatPressedDuringABurstMarksTheUnsupportedShapeOfTheLastText(int count, bool startWithMarks)
    {
        AssertFormatDuringBurstMarksTheLastText(UnsupportedSource,
                                                startWithMarks ? MissingSemicolonAndBraceSource : null,
                                                count,
                                                _unsupportedLines,
                                                _unsupportedMarks);
    }

    /// <summary>
    /// Verifies that "Format" pressed while the events of a burst ending in valid input are not yet finished shows the
    /// formatted burst's last text with no message and no mark, and a coloured copy as a fresh page shows the text
    /// </summary>
    /// <param name="count">The number of events in the burst</param>
    /// <param name="startWithMarks">Whether a format of input with syntax errors set marks and a message before the burst</param>
    [TestMethod]
    [DataRow(1, false)]
    [DataRow(2, false)]
    [DataRow(3, false)]
    [DataRow(1, true)]
    [DataRow(2, true)]
    [DataRow(3, true)]
    [Requirement("PLAY-004")]
    [Requirement("PLAY-006")]
    [Requirement("PLAY-011")]
    [Requirement("PLAY-014")]
    public void FormatPressedDuringABurstFormatsTheLastValidText(int count, bool startWithMarks)
    {
        using (var context = new BunitContext())
        {
            var page = context.Render<Home>();

            if (startWithMarks)
            {
                PlaygroundMarkup.Format(page, MissingSemicolonAndBraceSource);

                Assert.IsNotEmpty(page.FindAll(".playground-mark"), "The format before the burst must set marks.");
            }

            PlaygroundMarkup.InputBurst(page, GetTypingOfTheEnd(ExampleSource, count), () => page.Find("button").Click());
            PlaygroundMarkup.Settle(page);

            Assert.AreEqual(FormattedExampleSource, PlaygroundMarkup.GetOutputText(page), "\"Format\" must format the burst's last text.");
            Assert.IsEmpty(page.FindAll(".playground-message"), "A successful format must remove the message.");
            Assert.IsEmpty(page.FindAll(".playground-mark"), "A successful format must leave no mark.");
            AssertCopyMatchesFreshPage(context, page, ExampleSource);
        }
    }

    /// <summary>
    /// Verifies that an input event that follows a "Format" pressed while the events of a burst are not yet finished, and
    /// reaches the page before that work is done, removes every mark the format set and colours the copy as a fresh page
    /// colours the last text, while the output and the message stay those of the format
    /// </summary>
    /// <param name="kind">The kind of the formatted source: <see cref="Errors"/> or <see cref="Unsupported"/></param>
    /// <param name="count">The number of events in the burst before "Format"</param>
    [TestMethod]
    [DataRow(Errors, 1)]
    [DataRow(Errors, 2)]
    [DataRow(Errors, 3)]
    [DataRow(Unsupported, 1)]
    [DataRow(Unsupported, 2)]
    [DataRow(Unsupported, 3)]
    [Requirement("PLAY-004")]
    [Requirement("PLAY-011")]
    [Requirement("PLAY-013")]
    [Requirement("PLAY-014")]
    public void InputAfterAFormatPressedDuringABurstRemovesEveryMark(string kind, int count)
    {
        var source = GetSource(kind);
        var before = kind == Errors ? UnsupportedSource : MissingSemicolonAndBraceSource;
        var expectedLines = kind == Errors ? _missingSemicolonAndBraceLines : _unsupportedLines;
        var lastText = source + " x";

        using (var context = new BunitContext())
        {
            var page = context.Render<Home>();

            PlaygroundMarkup.Format(page, before);

            Assert.IsNotEmpty(page.FindAll(".playground-mark"), "The format before the burst must set marks.");

            PlaygroundMarkup.InputBurst(page,
                                        GetTypingOfTheEnd(source, count),
                                        () =>
                                        {
                                            page.Find("button").Click();

                                            Assert.IsNotEmpty(page.FindAll(".playground-mark"), "The format during the burst must set marks.");

                                            page.Find("#playground-input").Input(lastText);
                                        });
            PlaygroundMarkup.Settle(page);

            Assert.AreEqual(source, PlaygroundMarkup.GetOutputText(page), "Typing after \"Format\" must not change the output.");
            Assert.AreSequenceEqual(expectedLines,
                                    PlaygroundMarkup.GetMessageLines(page),
                                    "Typing after \"Format\" must not change the message box. Actual: "
                                    + string.Join(" | ", PlaygroundMarkup.GetMessageLines(page)));
            Assert.IsEmpty(page.FindAll(".playground-mark"), "A change of the text after \"Format\" must remove every mark.");
            AssertCopyMatchesFreshPage(context, page, lastText);
        }
    }

    /// <summary>
    /// Verifies that a null character typed within a burst is kept in the coloured copy, as the browser shows it
    /// </summary>
    [TestMethod]
    [Requirement("PLAY-010")]
    public void NullCharacterTypedWithinABurstIsKeptInTheCopy()
    {
        var texts = new[] { "class C { string s = \"a\"; }", "class C { string s = \"a\0\"; }", "class C { string s = \"a\0b\"; }" };

        using (var context = new BunitContext())
        {
            var page = context.Render<Home>();

            PlaygroundMarkup.InputBurst(page, texts);
            PlaygroundMarkup.Settle(page);

            var copy = PlaygroundMarkup.GetInputCopy(PlaygroundBrowserDocument.Build(context, page)).TextContent;

            Assert.AreEqual(ToCodes(texts[^1]), ToCodes(copy), "The copy must show every character of the burst's last text unchanged.");
        }
    }

    /// <summary>
    /// Gets the source of a kind
    /// </summary>
    /// <param name="kind">The kind: <see cref="Errors"/> or <see cref="Unsupported"/></param>
    /// <returns>The source</returns>
    private static string GetSource(string kind)
    {
        return kind == Errors ? MissingSemicolonAndBraceSource : UnsupportedSource;
    }

    /// <summary>
    /// Gets the texts of typing the last characters of a source, one character per event, so the last text is the source
    /// </summary>
    /// <param name="source">The source</param>
    /// <param name="count">The number of events</param>
    /// <returns>The input's text after each event</returns>
    private static List<string> GetTypingOfTheEnd(string source, int count)
    {
        return Enumerable.Range(0, count)
                         .Select(index => source.Substring(0, source.Length - (count - 1 - index)))
                         .ToList();
    }

    /// <summary>
    /// Formats a source that sets marks, dispatches a burst, and asserts once the page is done that no mark is left, the
    /// message box is unchanged, and the coloured copy is the one a fresh page shows for the burst's last text
    /// </summary>
    /// <param name="source">The formatted source</param>
    /// <param name="texts">The input's text after each event of the burst</param>
    private static void AssertBurstAfterMarksRemovesThem(string source, IReadOnlyList<string> texts)
    {
        using (var context = new BunitContext())
        {
            var page = context.Render<Home>();

            PlaygroundMarkup.Format(page, source);

            var lines = PlaygroundMarkup.GetMessageLines(page);

            Assert.IsNotEmpty(page.FindAll(".playground-mark"), "The format must set marks.");

            PlaygroundMarkup.InputBurst(page, texts);
            PlaygroundMarkup.Settle(page);

            Assert.IsEmpty(page.FindAll(".playground-mark"), "A change of the text must remove every mark.");
            Assert.AreSequenceEqual(lines, PlaygroundMarkup.GetMessageLines(page), "Editing must not change the message box.");
            AssertCopyMatchesFreshPage(context, page, texts[^1]);
        }
    }

    /// <summary>
    /// Dispatches a burst that types the end of a source the formatter leaves unchanged with a message, presses "Format" in
    /// the same work item, and asserts once the page is done the output, the message, and the marks of the source
    /// </summary>
    /// <param name="source">The source</param>
    /// <param name="before">A source to format before the burst, so its marks are shown when the burst starts; or <see langword="null"/></param>
    /// <param name="count">The number of events in the burst</param>
    /// <param name="expectedLines">The message lines of the source</param>
    /// <param name="expectedMarks">The marks of the source</param>
    private static void AssertFormatDuringBurstMarksTheLastText(string source,
                                                                string before,
                                                                int count,
                                                                string[] expectedLines,
                                                                string[] expectedMarks)
    {
        using (var context = new BunitContext())
        {
            var page = context.Render<Home>();

            if (before != null)
            {
                PlaygroundMarkup.Format(page, before);

                Assert.IsNotEmpty(page.FindAll(".playground-mark"), "The format before the burst must set marks.");
            }

            PlaygroundMarkup.InputBurst(page, GetTypingOfTheEnd(source, count), () => page.Find("button").Click());
            PlaygroundMarkup.Settle(page);

            var copy = PlaygroundMarkup.GetInputCopy(page);

            Assert.AreEqual(source, PlaygroundMarkup.GetOutputText(page), "\"Format\" must show the burst's last text unchanged.");
            Assert.AreSequenceEqual(expectedLines,
                                    PlaygroundMarkup.GetMessageLines(page),
                                    "Actual: " + string.Join(" | ", PlaygroundMarkup.GetMessageLines(page)));
            Assert.AreEqual(source, copy.TextContent, "The coloured copy must hold the burst's last text.");
            Assert.AreSequenceEqual(expectedMarks,
                                    PlaygroundMarkup.GetMarks(copy),
                                    "The marks of the format must stay once the page is done. Actual: "
                                    + string.Join(" | ", PlaygroundMarkup.GetMarks(copy)));
        }
    }

    /// <summary>
    /// Asserts that every render of the page during a burst wrote the text of the event received last before it into the
    /// text area: an event after which the page's render count grew must show its own text as the text area's <c>value</c>,
    /// and at least one event must have been rendered, so the assertion is not vacuous
    /// </summary>
    /// <param name="states">The state of the page after each event of the burst</param>
    /// <param name="texts">The input's text after each event of the burst</param>
    /// <param name="rendersBefore">The page's render count before the burst</param>
    private static void AssertRendersWroteTheLatestText(IReadOnlyList<(string Value, string Output, int Renders)> states,
                                                        IReadOnlyList<string> texts,
                                                        int rendersBefore)
    {
        Assert.HasCount(texts.Count, states);

        var renders = rendersBefore;
        var renderedEvents = 0;

        for (var index = 0; index < texts.Count; index++)
        {
            if (states[index].Renders > renders)
            {
                renderedEvents++;

                Assert.AreEqual(ToMarkupValue(texts[index]),
                                states[index].Value,
                                $"The render after event {index + 1} of the burst must write that event's text into the text area, not an older one.");
            }

            renders = states[index].Renders;
        }

        Assert.IsGreaterThan(0, renderedEvents, "The page must render during the burst.");
    }

    /// <summary>
    /// Asserts that the coloured copy of a page that carries no marks is the one a freshly rendered page shows for the text,
    /// both read through the same HTML parser
    /// </summary>
    /// <param name="context">The test context</param>
    /// <param name="page">The page</param>
    /// <param name="text">The input's text</param>
    private static void AssertCopyMatchesFreshPage(BunitContext context, IRenderedComponent<Home> page, string text)
    {
        var copy = PlaygroundMarkup.GetInputCopy(page);
        var fresh = context.Render(builder =>
                                   {
                                       builder.OpenElement(0, "pre");
                                       builder.AddContent(1, PlaygroundHighlighter.Highlight(text, []).Content);
                                       builder.CloseElement();
                                   })
                           .Find("pre")
                           .InnerHtml;

        Assert.AreEqual(text, copy.TextContent, "The coloured copy must hold the input's text.");
        Assert.AreEqual(fresh, copy.InnerHtml, "The copy must be the one a fresh page shows for the burst's last text.");
    }

    /// <summary>
    /// Gets an attribute value as bUnit's markup reads it: its HTML parser turns a carriage return and line feed into a line
    /// feed, so a text with CR LF line endings is compared with its line feeds
    /// </summary>
    /// <param name="text">The text written into the attribute</param>
    /// <returns>The text as the markup reads it</returns>
    private static string ToMarkupValue(string text)
    {
        return text.Replace("\r\n", "\n");
    }

    /// <summary>
    /// Writes a text as its code units in hexadecimal
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The code units</returns>
    private static string ToCodes(string text)
    {
        return string.Join(" ", text.Select(character => ((int)character).ToString("X4", System.Globalization.CultureInfo.InvariantCulture)));
    }

    #endregion // Methods
}