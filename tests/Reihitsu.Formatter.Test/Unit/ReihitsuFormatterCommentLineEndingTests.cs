using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests for the line breaks inside block comments and inside disabled text: they count when the file's line ending is detected, and
/// they are written in it, apart from those of disabled text that can hold a string that spans lines
/// </summary>
[TestClass]
public class ReihitsuFormatterCommentLineEndingTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the spec example: in an LF file, a CRLF and a lone <c>\r</c> inside block comments become LF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-EOL-005")]
    public async Task ForeignLineBreaksInsideBlockCommentsBecomeTheFilesLineEnding()
    {
        const string input = "class C\n{\n    /* a\r\n       b */\n    int x;\n\n    int y; /* c\r d */\n}";
        const string expected = "class C\n{\n    /* a\n       b */\n    int x;\n\n    int y; /* c\n d */\n}";

        await AssertFormatted(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: in an LF file, the CRLF line breaks of disabled text become LF, that of its last line included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-EOL-006")]
    public async Task ForeignLineBreaksInsideDisabledTextBecomeTheFilesLineEnding()
    {
        const string input = "class C\n{\n    int _a;\n#if NEVER\n    int   _b;\r\n    string _s = \"c\";\r\n#endif\n}";
        const string expected = "class C\n{\n    int _a;\n#if NEVER\n    int   _b;\n    string _s = \"c\";\n#endif\n}";

        await AssertFormatted(input, expected);
    }

    /// <summary>
    /// Verifies that every line terminator other than CRLF inside a block comment above a member, behind code, between two tokens, and at
    /// the end of the file, and inside disabled text becomes CRLF in a CRLF file
    /// </summary>
    /// <param name="terminator">The line terminator inside the comments and the disabled text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-EOL-005")]
    [Requirement("FMT-EOL-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r", DisplayName = "Lone CR")]
    [DataRow("\u0085", DisplayName = "U+0085")]
    [DataRow("\u2028", DisplayName = "U+2028")]
    [DataRow("\u2029", DisplayName = "U+2029")]
    public async Task EveryTerminatorInsideACommentOrDisabledTextBecomesCarriageReturnLineFeedInACarriageReturnLineFeedFile(string terminator)
    {
        const string template = "class C\r\n{\r\n    /* a¤       b */\r\n    int _a; /* c¤ d */\r\n\r\n#if NEVER\r\n    int   _b;¤    int _c;\r\n#endif\r\n\r\n    void M()\r\n    {\r\n        M(1, /* e¤ f */\r\n          2);\r\n    }\r\n}\r\n\r\n/* g¤   h */";

        await AssertFormatted(template.Replace("¤", terminator, StringComparison.Ordinal),
                              template.Replace("¤", "\r\n", StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies that the line breaks inside disabled text that holds a verbatim string stay as written, and that a block comment of the
    /// same file gets the file's line ending
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-EOL-005")]
    [Requirement("FMT-PIPE-043")]
    public async Task LineBreaksInsideDisabledTextWithAVerbatimStringStay()
    {
        const string input = "class C\n{\n    /* one\r\n       two */\n#if NEVER\n    string _s = @\"a\r\nb\";\r\n#endif\n    int _c;\n#if OTHER\n    int _d;\r\n#endif\n}";
        const string expected = "class C\n{\n    /* one\n       two */\n#if NEVER\n    string _s = @\"a\r\nb\";\r\n#endif\n    int _c;\n#if OTHER\n    int _d;\r\n#endif\n}";

        await AssertFormatted(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: five CRLF line breaks inside a block comment outnumber four LF outside it, so every line break of the
    /// result is CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-EOL-005")]
    [Requirement("FMT-PIPE-007")]
    public async Task LineBreaksInsideABlockCommentDecideTheFilesLineEnding()
    {
        const string input = "class C\n{\n    /* a\r\n       b\r\n       c\r\n       d\r\n       e\r\n       f */\n    int _a;\n}";
        const string expected = "class C\r\n{\r\n    /* a\r\n       b\r\n       c\r\n       d\r\n       e\r\n       f */\r\n    int _a;\r\n}";

        await AssertFormatted(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: one CRLF inside a block comment against four LF outside it leaves LF the file's line ending
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-EOL-005")]
    [Requirement("FMT-PIPE-007")]
    public async Task SingleForeignLineBreakInsideABlockCommentDoesNotDecideTheFilesLineEnding()
    {
        const string input = "class C\n{\n    /* a\r\n       b */\n    int _a;\n}";
        const string expected = "class C\n{\n    /* a\n       b */\n    int _a;\n}";

        await AssertFormatted(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: six CRLF line breaks inside disabled text outnumber five LF outside it, so every line break of the
    /// result is CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-EOL-006")]
    [Requirement("FMT-PIPE-007")]
    public async Task LineBreaksInsideDisabledTextDecideTheFilesLineEnding()
    {
        const string input = "class C\n{\n    int _a;\n#if NEVER\n    int _b;\r\n    int _c;\r\n    int _d;\r\n    int _e;\r\n    int _f;\r\n    int _g;\r\n#endif\n}";
        const string expected = "class C\r\n{\r\n    int _a;\r\n#if NEVER\r\n    int _b;\r\n    int _c;\r\n    int _d;\r\n    int _e;\r\n    int _f;\r\n    int _g;\r\n#endif\r\n}";

        await AssertFormatted(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: with a verbatim string in the disabled text, its line breaks do not count, and the file is left
    /// unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-007")]
    [Requirement("FMT-PIPE-043")]
    public async Task LineBreaksInsideDisabledTextWithAVerbatimStringDoNotDecideTheFilesLineEnding()
    {
        const string input = "class C\n{\n    int _a;\n#if NEVER\n    int _b;\r\n    int _c;\r\n    int _d;\r\n    int _e;\r\n    int _f;\r\n    string _g = @\"g\";\r\n#endif\n}";

        await AssertFormatted(input, input);
    }

    /// <summary>
    /// Verifies the spec example: four CRLF line breaks inside a verbatim string do not count against three LF outside it, and the file is
    /// left unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-EOL-004")]
    [Requirement("FMT-PIPE-007")]
    public async Task LineBreaksInsideAVerbatimStringDoNotDecideTheFilesLineEnding()
    {
        const string input = "class C\n{\n    string _s = @\"a\r\nb\r\nc\r\nd\r\ne\";\n}";

        await AssertFormatted(input, input);
    }

    /// <summary>
    /// Verifies the spec example: a file whose only line break stands inside a block comment gets that line break everywhere, on every
    /// machine, so a second pass leaves it unchanged
    /// </summary>
    /// <param name="lineBreak">The line break inside the comment</param>
    /// <param name="endOfLine">The line ending of the result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-PIPE-007")]
    [DataRow("\r\n", "\r\n", DisplayName = "CRLF")]
    [DataRow("\n", "\n", DisplayName = "LF")]
    [DataRow("\r", "\n", DisplayName = "Lone CR")]
    [DataRow("\u2028", "\n", DisplayName = "U+2028")]
    public async Task OnlyLineBreakOfAFileInsideABlockCommentIsItsLineEnding(string lineBreak, string endOfLine)
    {
        const string template = "enum E { A } /* a¶   b */";
        const string expected = "enum E¶{¶    A¶} /* a¶   b */";

        await AssertFormatted(template.Replace("¶", lineBreak, StringComparison.Ordinal),
                              expected.Replace("¶", endOfLine, StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies that a file whose line breaks stand only inside a block comment, or inside one and behind the last line of the file, keeps
    /// them in every pass, wherever in the file the comment stands
    /// </summary>
    /// <param name="file">The file, which is laid out already</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-PIPE-007")]
    [DataRow("/* a\n   b */", DisplayName = "Nothing but the comment")]
    [DataRow("using System; /* a\n   b */", DisplayName = "Using directive")]
    [DataRow("namespace N; /* a\n   b */", DisplayName = "Namespace")]
    [DataRow("class C; /* a\n   b */", DisplayName = "Class")]
    [DataRow("class C; /* a\n            b */", DisplayName = "Behind a class")]
    [DataRow("M(); /* a\n        b */", DisplayName = "Behind a top-level statement")]
    public async Task LineBreakInsideTheOnlyCommentOfAOneLineFileStays(string file)
    {
        foreach (var lineBreak in _lineEndings)
        {
            var expected = file.Replace("\n", lineBreak, StringComparison.Ordinal);

            await AssertFormatted(expected, expected);
            await AssertFormatted($"{expected}{lineBreak}", expected);
        }
    }

    /// <summary>
    /// Makes line terminators visible, so an assertion message shows which one differs
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The text with its line terminators escaped</returns>
    private static string Escape(string text)
    {
        return text.Replace("\r", "\\r")
                   .Replace("\n", "\\n")
                   .Replace("\u0085", "\\u0085")
                   .Replace("\u2028", "\\u2028")
                   .Replace("\u2029", "\\u2029");
    }

    /// <summary>
    /// Formats the input with <see cref="ReihitsuFormatter.FormatSyntaxTree"/> and <see cref="ReihitsuFormatter.FormatDocumentAsync"/>,
    /// verifies the output byte for byte, verifies that formatting the output again leaves it unchanged, and verifies that no phase
    /// run alone changes it (FMT-PIPE-027)
    /// </summary>
    /// <param name="input">The input text</param>
    /// <param name="expected">The expected output</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertFormatted(string input, string expected)
    {
        var output = FormatTree(input);

        Assert.AreEqual(Escape(expected), Escape(output.ToString()), "Unexpected output of FormatSyntaxTree.");
        Assert.AreEqual(Escape(expected), Escape(FormatTree(output.ToString()).ToString()), "FormatSyntaxTree is not idempotent.");
        Assert.AreEqual(Escape(expected), Escape(await FormatDocument(input)), "Unexpected output of FormatDocumentAsync.");

        PhaseStabilityCheck.AssertNoPhaseChanges(output);
    }

    /// <summary>
    /// Formats the text with <see cref="ReihitsuFormatter.FormatSyntaxTree"/>
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The output tree</returns>
    private SyntaxTree FormatTree(string text)
    {
        return ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken),
                                                  cancellationToken: TestContext.CancellationToken)
                                .Output;
    }

    /// <summary>
    /// Formats the text with <see cref="ReihitsuFormatter.FormatDocumentAsync"/>
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The formatted text</returns>
    private async Task<string> FormatDocument(string text)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(text));
            var result = (await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken)).Output;

            return (await result.GetTextAsync(TestContext.CancellationToken)).ToString();
        }
    }

    #endregion // Methods
}