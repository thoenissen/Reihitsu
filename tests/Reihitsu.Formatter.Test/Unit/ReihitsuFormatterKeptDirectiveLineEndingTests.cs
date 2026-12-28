using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests for the line breaks of the directive lines in uncompiled code that stay as written, because the disabled text of the file
/// holds the opening of a string that can span lines: they neither decide the line ending of the file nor are they rewritten
/// </summary>
[TestClass]
public class ReihitsuFormatterKeptDirectiveLineEndingTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the spec example: the line breaks of the directive lines in a string of another build are the more frequent ones,
    /// but do not count, so the file stays as written
    /// </summary>
    /// <param name="endOfLine">The line break of the lines without a marker</param>
    /// <param name="markedEndOfLine">The line break of the lines that end in <c>¶</c></param>
    [TestMethod]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    [Requirement("FMT-PIPE-007")]
    [Requirement("FMT-PIPE-044")]
    public void LineBreaksOfKeptDirectiveLinesDoNotDecideTheLineEnding(string endOfLine, string markedEndOfLine)
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                                 string _s = @"¶
                             #pragma warning disable X¶
                             #pragma warning restore X¶
                             #nullable enable¶
                             #nullable disable¶
                             #region A¶
                             #endregion // A¶
                             ";
                             #endif
                                 int _a;
                             }
                             """;

        var text = WriteMarkedEndOfLines(input, endOfLine, markedEndOfLine);

        AssertFormatted(text, text);
    }

    /// <summary>
    /// Verifies the other side of the spec example: a regular string is no opening, so the line breaks of the disabled text and of
    /// the directive lines count, and every other line gets theirs
    /// </summary>
    /// <param name="endOfLine">The line break of the lines without a marker</param>
    /// <param name="markedEndOfLine">The line break of the lines that end in <c>¶</c></param>
    [TestMethod]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    [Requirement("FMT-PIPE-007")]
    [Requirement("FMT-PIPE-044")]
    public void LineBreaksOfDirectiveLinesBelowARegularStringDecideTheLineEnding(string endOfLine, string markedEndOfLine)
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                                 string _s = "a";¶
                             #pragma warning disable X¶
                             #pragma warning restore X¶
                             #nullable enable¶
                             #nullable disable¶
                             #region A¶
                             #endregion // A¶
                             #endif
                                 int _a;
                             }
                             """;

        AssertFormatted(WriteMarkedEndOfLines(input, endOfLine, markedEndOfLine), WriteMarkedEndOfLines(input, markedEndOfLine, markedEndOfLine));
    }

    /// <summary>
    /// Verifies the spec example: the <c>#pragma</c> line in a string of another build keeps its line break, whichever terminator
    /// it is
    /// </summary>
    /// <param name="endOfLine">The line break of the lines without a marker</param>
    /// <param name="markedEndOfLine">The line break of the lines that end in <c>¶</c></param>
    [TestMethod]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    [DataRow("\n", "\r")]
    [DataRow("\n", "\u2028")]
    [Requirement("FMT-EOL-002")]
    [Requirement("FMT-PIPE-044")]
    public void LineBreakOfADirectiveLineInsideAStringOfAnotherBuildStays(string endOfLine, string markedEndOfLine)
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                                 string _s = @"
                             #pragma warning disable X¶
                             ";
                             #endif
                                 int _a;
                             }
                             """;

        var text = WriteMarkedEndOfLines(input, endOfLine, markedEndOfLine);

        AssertFormatted(text, text);
    }

    /// <summary>
    /// Verifies the other side: a regular string is no opening, so the <c>#pragma</c> line in the uncompiled branch gets the line
    /// ending of the file
    /// </summary>
    /// <param name="endOfLine">The line break of the lines without a marker</param>
    /// <param name="markedEndOfLine">The line break of the lines that end in <c>¶</c></param>
    [TestMethod]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    [DataRow("\n", "\r")]
    [DataRow("\n", "\u2028")]
    [Requirement("FMT-EOL-002")]
    [Requirement("FMT-PIPE-044")]
    public void LineBreakOfADirectiveLineBelowARegularStringIsRewritten(string endOfLine, string markedEndOfLine)
    {
        const string input = """
                             class C
                             {
                             #if NEVER
                                 string _s = "a";
                             #pragma warning disable X¶
                             #endif
                                 int _a;
                             }
                             """;

        AssertFormatted(WriteMarkedEndOfLines(input, endOfLine, markedEndOfLine), WriteMarkedEndOfLines(input, endOfLine, endOfLine));
    }

    /// <summary>
    /// Makes line terminators visible, so an assertion message shows which one differs
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text with its line terminators escaped</returns>
    private static string Escape(string text)
    {
        return text.Replace("\r", "\\r", StringComparison.Ordinal)
                   .Replace("\n", "\\n", StringComparison.Ordinal)
                   .Replace("\u2028", "\\u2028", StringComparison.Ordinal);
    }

    /// <summary>
    /// Writes the line break of every line that ends in the marker <c>¶</c> as the marked one, without the marker, and every other line
    /// break as the unmarked one
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="endOfLine">The line break of the lines without a marker</param>
    /// <param name="markedEndOfLine">The line break of the lines with a marker</param>
    /// <returns>The text with both line breaks</returns>
    private static string WriteMarkedEndOfLines(string text, string endOfLine, string markedEndOfLine)
    {
        return NormalizeLineEndings(text, "\n").Replace("¶\n", "¶", StringComparison.Ordinal)
                                               .Replace("\n", endOfLine, StringComparison.Ordinal)
                                               .Replace("¶", markedEndOfLine, StringComparison.Ordinal);
    }

    /// <summary>
    /// Verifies the text of the formatted source after the first and after a second pass
    /// </summary>
    /// <param name="source">The source</param>
    /// <param name="expected">The expected text</param>
    private void AssertFormatted(string source, string expected)
    {
        var text = source;

        for (var pass = 1; pass <= 2; pass++)
        {
            var result = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken),
                                                            cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(result.Unsupported, "The formatter must not refuse the source.");

            text = result.Output
                         .GetRoot(TestContext.CancellationToken)
                         .ToFullString();

            Assert.AreEqual(Escape(expected), Escape(text), $"Mismatch in pass {pass}.");
        }
    }

    #endregion // Methods
}