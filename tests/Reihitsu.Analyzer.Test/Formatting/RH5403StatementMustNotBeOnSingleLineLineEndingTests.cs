using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5403StatementMustNotBeOnSingleLineAnalyzer"/> and <see cref="RH5403StatementMustNotBeOnSingleLineCodeFixProvider"/>
/// in documents with mixed line endings
/// </summary>
[TestClass]
public class RH5403StatementMustNotBeOnSingleLineLineEndingTests : BatchCodeFixTestsBase<RH5403StatementMustNotBeOnSingleLineAnalyzer, RH5403StatementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the fix keeps the line breaks inside disabled text of the statement it lays out, that of the last
    /// disabled line included, and writes the line break behind the <c>#endif</c> and the one behind the statement below it
    /// as the line ending of the document
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="otherEndOfLine">Line break of the marked lines</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\r\n", "\n", DisplayName = "LF in a CRLF document")]
    [DataRow("\n", "\r\n", DisplayName = "CRLF in an LF document")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixKeepsTheLineBreaksInsideDisabledTextOfTheStatementItLaysOut(string endOfLine, string otherEndOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a) {|RH5403:{|} M(b, a); }
                                        else
                                        {
                                #if NEVER
                                            M(a, a);¶
                                            M(b, b);¶
                                #endif¶
                                            M(a, b);¶
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, bool b)
                                     {
                                         if (a)
                                         {
                                             M(b, a);
                                         }
                                         else
                                         {
                                 #if NEVER
                                             M(a, a);¶
                                             M(b, b);¶
                                 #endif
                                             M(a, b);
                                         }
                                     }
                                 }
                                 """;

        await VerifyExactCodeFix(WriteMarkedEndOfLines(testCode, endOfLine, otherEndOfLine),
                                 WriteMarkedEndOfLines(fixedCode, endOfLine, otherEndOfLine));
    }

    /// <summary>
    /// Verifies that directives inside an excluded branch of the statement the fix lays out get the line ending of the
    /// document, while the disabled lines between them, a comment line and an empty line included, keep their line breaks
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="otherEndOfLine">Line break of the marked lines</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\r\n", "\n", DisplayName = "LF in a CRLF document")]
    [DataRow("\n", "\r\n", DisplayName = "CRLF in an LF document")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixWritesTheLineBreaksOfDirectivesBetweenDisabledTextAsTheLineEndingOfTheDocument(string endOfLine, string otherEndOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a) {|RH5403:{|} M(b, a); }
                                        else
                                        {
                                #if NEVER
                                #region R¶
                                            // c¶
                                ¶
                                            M(a, a);¶
                                #pragma warning disable CS0618¶
                                #if X¶
                                            M(b, b);¶
                                #else¶
                                            M(a, a);¶
                                #endif¶
                                #endregion¶
                                #endif
                                            M(a, b);
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, bool b)
                                     {
                                         if (a)
                                         {
                                             M(b, a);
                                         }
                                         else
                                         {
                                 #if NEVER
                                 #region R
                                             // c¶
                                 ¶
                                             M(a, a);¶
                                 #pragma warning disable CS0618
                                 #if X
                                             M(b, b);¶
                                 #else
                                             M(a, a);¶
                                 #endif
                                 #endregion
                                 #endif
                                             M(a, b);
                                         }
                                     }
                                 }
                                 """;

        await VerifyExactCodeFix(WriteMarkedEndOfLines(testCode, endOfLine, otherEndOfLine),
                                 WriteMarkedEndOfLines(fixedCode, endOfLine, otherEndOfLine));
    }

    /// <summary>
    /// Verifies that the fix writes the line ending of the code of the document, although the line breaks inside disabled
    /// text of the document outnumber those of the code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="otherEndOfLine">Line break of the marked lines</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\r\n", "\n", DisplayName = "LF in a CRLF document")]
    [DataRow("\n", "\r\n", DisplayName = "CRLF in an LF document")]
    [Requirement("SHARED-FIX-008")]
    public async Task LineBreaksInsideDisabledTextDoNotCountForTheLineEndingOfTheDocument(string endOfLine, string otherEndOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        if (a) {|RH5403:{|} M(a); }
                                #if NEVER
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                        M(a);¶
                                #endif
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a)
                                     {
                                         if (a)
                                         {
                                             M(a);
                                         }
                                 #if NEVER
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                         M(a);¶
                                 #endif
                                     }
                                 }
                                 """;

        await VerifyExactCodeFix(WriteMarkedEndOfLines(testCode, endOfLine, otherEndOfLine),
                                 WriteMarkedEndOfLines(fixedCode, endOfLine, otherEndOfLine));
    }

    /// <summary>
    /// Verifies that the line breaks that end directive lines count for the line ending of the document, also outside the
    /// code the fix changes: where they outnumber the other line breaks, the fix writes theirs into the code it changes and
    /// keeps the line breaks outside it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="otherEndOfLine">Line break of the marked lines</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\r\n", "\n", DisplayName = "LF in a CRLF document")]
    [DataRow("\n", "\r\n", DisplayName = "CRLF in an LF document")]
    [Requirement("SHARED-FIX-008")]
    public async Task LineBreaksOfDirectivesOutsideTheChangedCodeCountForTheLineEndingOfTheDocument(string endOfLine, string otherEndOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        if (a) {|RH5403:{|} M(a); }
                                    }
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                #pragma warning disable CS0169¶
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a)
                                     {
                                         if (a)¶
                                         {¶
                                             M(a);¶
                                         }¶
                                     }
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 #pragma warning disable CS0169¶
                                 }
                                 """;

        await VerifyExactCodeFix(WriteMarkedEndOfLines(testCode, endOfLine, otherEndOfLine),
                                 WriteMarkedEndOfLines(fixedCode, endOfLine, otherEndOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        if (a) {|#0:{|} M(b, a); }
                                        else
                                        {
                                #if NEVER
                                            M(a, a);¶
                                #endif¶
                                            M(a, b);
                                        }
                                        if (a) {|#1:{|} M(b, a); }
                                        else
                                        {
                                #if NEVER
                                            M(a, a);¶
                                #endif¶
                                            M(a, b);
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, bool b)
                                     {
                                         if (a)
                                         {
                                             M(b, a);
                                         }
                                         else
                                         {
                                 #if NEVER
                                             M(a, a);¶
                                 #endif
                                             M(a, b);
                                         }
                                         if (a)
                                         {
                                             M(b, a);
                                         }
                                         else
                                         {
                                 #if NEVER
                                             M(a, a);¶
                                 #endif
                                             M(a, b);
                                         }
                                     }
                                 }
                                 """;

        // Each fix keeps the LF line break inside the disabled text of its statement and writes the one behind the #endif as CRLF
        return new FixAllScenario(WriteMarkedEndOfLines(testCode, "\r\n", "\n"),
                                  WriteMarkedEndOfLines(fixedCode, "\r\n", "\n"),
                                  Diagnostics(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}