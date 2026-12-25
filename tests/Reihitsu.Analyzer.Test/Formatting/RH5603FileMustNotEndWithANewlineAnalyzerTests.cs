using System;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5603FileMustNotEndWithANewlineAnalyzer"/> and <see cref="RH5603FileMustNotEndWithANewlineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5603FileMustNotEndWithANewlineAnalyzerTests : BatchCodeFixTestsBase<RH5603FileMustNotEndWithANewlineAnalyzer, RH5603FileMustNotEndWithANewlineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that files without a trailing newline do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-002")]
    public async Task VerifyNoDiagnosticsWhenFileDoesNotEndWithNewline()
    {
        const string testData = """
                                internal class TestClass
                                {
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a trailing newline is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-003")]
    [Requirement("RH5603-004")]
    public async Task VerifyTrailingNewlineIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                }
                                
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostic(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId).WithSpan(3, 2, 4, 1).WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies that several line breaks at the end of the file are one diagnostic and are all deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-003")]
    [Requirement("RH5603-004")]
    public async Task VerifySeveralTrailingLineBreaksAreOneDiagnosticAndAreDeleted()
    {
        const string testData = "internal class TestClass\n{\n}{|#0:\n\n|}";
        const string fixedData = "internal class TestClass\n{\n}";

        await Verify(testData, fixedData, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that trailing CRLF line breaks are detected and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-003")]
    [Requirement("RH5603-004")]
    public async Task VerifyTrailingCarriageReturnLineFeedsAreDetectedAndFixed()
    {
        const string testData = "internal class TestClass\r\n{\r\n}{|#0:\r\n\r\n|}";
        const string fixedData = "internal class TestClass\r\n{\r\n}";

        await Verify(testData, fixedData, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a mix of CRLF and LF line breaks at the end of the file is detected and deleted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-004")]
    public async Task VerifyMixedTrailingLineBreaksAreDetectedAndFixed()
    {
        const string testData = "internal class TestClass\r\n{\r\n}{|#0:\r\n\n|}";
        const string fixedData = "internal class TestClass\r\n{\r\n}";

        await Verify(testData, fixedData, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a line break after a comment on the last line is detected and deleted like one after code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-004")]
    public async Task VerifyTrailingLineBreakAfterFinalCommentIsDetectedAndFixed()
    {
        const string testData = "internal class TestClass\n{\n}\n\n// end{|#0:\n|}";
        const string fixedData = "internal class TestClass\n{\n}\n\n// end";

        await Verify(testData, fixedData, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a file ending with a comment is not reported, and neither are the blank lines before its last line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-002")]
    public async Task VerifyNoDiagnosticsWhenFileEndsWithCommentAfterBlankLines()
    {
        const string testData = "internal class TestClass\n{\n}\n\n// end";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a line of whitespace only between the trailing line breaks belongs to them: the diagnostic covers
    /// every line break after the last code character, and one application of the fix deletes all of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-003")]
    [Requirement("RH5603-004")]
    public async Task VerifyWhitespaceOnlyLineInTheTrailingLineBreaksIsPartOfTheDiagnosticAndIsDeleted()
    {
        const string testData = "class C\n{\n}{|#0:\n   \n|}";
        const string fixedData = "class C\n{\n}";

        await Verify(testData, fixedData, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a line of whitespace only between trailing CRLF line breaks belongs to them and is deleted with them
    /// in one application
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-003")]
    [Requirement("RH5603-004")]
    public async Task VerifyWhitespaceOnlyLineInTheTrailingCarriageReturnLineFeedsIsPartOfTheDiagnosticAndIsDeleted()
    {
        const string testData = "class C\r\n{\r\n}{|#0:\r\n   \r\n|}";
        const string fixedData = "class C\r\n{\r\n}";

        await Verify(testData, fixedData, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix deletes a trailing whitespace-only line in one application and returns exactly the expected
    /// text, line endings included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-004")]
    public async Task VerifyOneApplicationOfTheFixDeletesTheWholeTail()
    {
        Assert.AreEqual("class C\n{\n}", await ApplyCodeFixAsync("class C\n{\n}\n   \n"));
        Assert.AreEqual("class C\r\n{\r\n}", await ApplyCodeFixAsync("class C\r\n{\r\n}\r\n   \r\n"));
    }

    /// <summary>
    /// Verifies that a line of whitespace only between trailing lone carriage returns belongs to them and is deleted with
    /// them in one application
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyWhitespaceOnlyLineInTheTrailingCarriageReturnsIsPartOfTheDiagnosticAndIsDeleted()
    {
        const string testData = "class C\r{\r}{|#0:\r   \r|}";
        const string fixedData = "class C\r{\r}";

        await Verify(testData, fixedData, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that several whitespace-only lines of spaces between the trailing line breaks all belong to them
    /// and are deleted in one application
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-003")]
    [Requirement("RH5603-004")]
    public async Task VerifySeveralWhitespaceOnlyLinesInTheTrailingLineBreaksArePartOfTheDiagnosticAndAreDeleted()
    {
        const string testData = "class C\n{\n}{|#0:\n  \n    \n\n|}";
        const string fixedData = "class C\n{\n}";

        await Verify(testData, fixedData, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that whitespace behind the last code character on its line is not part of the diagnostic and stays after
    /// the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-003")]
    [Requirement("RH5603-004")]
    public async Task VerifyWhitespaceBehindTheLastCharacterIsNotPartOfTheDiagnosticAndStays()
    {
        const string testData = "class C\n{\n}  {|#0:\n|}";
        const string fixedData = "class C\n{\n}  ";

        await Verify(testData, fixedData, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that with whitespace behind the last code character and a whitespace-only line in the tail, the diagnostic
    /// starts at the first line break behind that character and the fix keeps the whitespace on the last code line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-003")]
    [Requirement("RH5603-004")]
    public async Task VerifyWhitespaceBehindTheLastCharacterStaysAndTheWhitespaceOnlyLineIsDeleted()
    {
        const string testData = "class C\n{\n}  {|#0:\n   \n|}";
        const string fixedData = "class C\n{\n}  ";

        await Verify(testData, fixedData, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a whitespace-only line in the tail behind a final comment belongs to the trailing line breaks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-004")]
    public async Task VerifyWhitespaceOnlyLineBehindAFinalCommentIsPartOfTheDiagnosticAndIsDeleted()
    {
        const string testData = "class C\n{\n}\n\n// end{|#0:\n   \n|}";
        const string fixedData = "class C\n{\n}\n\n// end";

        await Verify(testData, fixedData, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a file whose last line holds whitespace only and ends without a line break is not reported; that
    /// whitespace is RH5602's
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsWhenTheLastLineHoldsWhitespaceOnlyWithoutALineBreak()
    {
        const string testData = "class C\n{\n}\n   ";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the line breaks behind a directive or a documentation comment at the end of the file are one diagnostic and
    /// are all deleted, in a file with code and in one without, and that the line break in front of the last line stays
    /// </summary>
    /// <param name="content">The text up to the last non-whitespace character</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-003")]
    [Requirement("RH5603-004")]
    [DataRow("class C\n{\n}\n#if NEVER\nint ignored;\n#endif", DisplayName = "End of disabled text")]
    [DataRow("class C\n{\n}\n\n#pragma warning restore CS1591", DisplayName = "Directive")]
    [DataRow("class C\n{\n}\n\n#pragma warning restore CS1591 // end", DisplayName = "Directive with a comment")]
    [DataRow("class C\n{\n}\n\n/// x", DisplayName = "Documentation comment")]
    [DataRow("class C\n{\n}\n\n/** x */", DisplayName = "Delimited documentation comment")]
    [DataRow("#pragma warning disable CS1591", DisplayName = "Directive without code")]
    [DataRow("#if NEVER\nint ignored;\n#endif", DisplayName = "Disabled text without code")]
    [DataRow("/// x", DisplayName = "Documentation comment without code")]
    public async Task VerifyTrailingLineBreaksBehindADirectiveOrADocumentationCommentAreDetectedAndDeleted(string content)
    {
        foreach (var tail in new[] { "\n", "\n\n", "\n   \n" })
        {
            var testData = $"{content}{{|#0:{tail}|}}";

            await Verify(testData, content, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
            await Verify(testData.Replace("\n", "\r\n", StringComparison.Ordinal),
                         content.Replace("\n", "\r\n", StringComparison.Ordinal),
                         Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
        }
    }

    /// <summary>
    /// Verifies that a file that ends with the last character of a directive or a documentation comment is not reported
    /// </summary>
    /// <param name="source">The source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-002")]
    [DataRow("class C\n{\n}\n#if NEVER\nint ignored;\n#endif", DisplayName = "End of disabled text")]
    [DataRow("class C\n{\n}\n\n#pragma warning restore CS1591 // end", DisplayName = "Directive with a comment")]
    [DataRow("class C\n{\n}\n\n/// x", DisplayName = "Documentation comment")]
    [DataRow("#pragma warning disable CS1591", DisplayName = "Directive without code")]
    public async Task VerifyNoDiagnosticsWhenFileEndsWithADirectiveOrADocumentationComment(string source)
    {
        await Verify(source);
    }

    /// <summary>
    /// Verifies that a file of nothing but line breaks and whitespace is reported from its first line break on, and that the fix
    /// keeps only the whitespace in front of that line break
    /// </summary>
    /// <param name="testData">The source with the marked diagnostic</param>
    /// <param name="fixedData">The fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [Requirement("RH5603-003")]
    [Requirement("RH5603-004")]
    [DataRow("{|#0:\n\n|}", "", DisplayName = "Two line breaks")]
    [DataRow("{|#0:\r\n\r\n|}", "", DisplayName = "Two CRLF line breaks")]
    [DataRow("   {|#0:\n|}", "   ", DisplayName = "Whitespace in front of the line break")]
    [DataRow("{|#0:\n   \n|}", "", DisplayName = "Whitespace-only line between two line breaks")]
    public async Task VerifyFileOfLineBreaksAndWhitespaceIsDetectedAndFixed(string testData, string fixedData)
    {
        await Verify(testData, fixedData, Diagnostics(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an empty file and a file that ends in whitespace without a line break behind it are not reported
    /// </summary>
    /// <param name="source">The source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5603-001")]
    [DataRow("", DisplayName = "Empty file")]
    [DataRow("   ", DisplayName = "Whitespace")]
    [DataRow("\n   ", DisplayName = "Whitespace behind a line break")]
    public async Task VerifyNoDiagnosticsWhenAFileWithoutContentDoesNotEndWithALineBreak(string source)
    {
        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example: the fix removes the line break behind a line whose comment shares it with a closing
    /// brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentInFrontOfTheTrailingLineBreakDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              } // end{|RH5603:
                              |}
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   } // end
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class TestClass
                                {
                                }

                                """;
        const string secondSource = """
                                    internal class OtherClass
                                    {
                                    }

                                    """;
        const string fixedCode = """
                                 internal class TestClass
                                 {
                                 }
                                 """;
        const string secondFixedSource = """
                                         internal class OtherClass
                                         {
                                         }
                                         """;

        // This rule reports at most one diagnostic per syntax tree, so the Fix All scenario needs two documents to
        // report two diagnostics at all. Each document's own trailing newline is removed independently, proving
        // per-document independence rather than within-document interference
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  [
                                      Diagnostic(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId).WithSpan("/0/Test0.cs", 3, 2, 4, 1)
                                                                                                       .WithMessage(MessageFormat),
                                      Diagnostic(RH5603FileMustNotEndWithANewlineAnalyzer.DiagnosticId).WithSpan("/0/Test1.cs", 3, 2, 4, 1)
                                                                                                       .WithMessage(MessageFormat)
                                  ],
                                  config =>
                                  {
                                      config.TestState.Sources.Add(("/0/Test1.cs", secondSource));
                                      config.FixedState.Sources.Add(("/0/Test1.cs", secondFixedSource));
                                  });
    }

    #endregion // BatchCodeFixTestsBase
}