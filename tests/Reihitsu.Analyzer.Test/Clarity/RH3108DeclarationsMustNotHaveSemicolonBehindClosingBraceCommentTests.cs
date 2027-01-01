using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCodeFixProvider"/> for the comments
/// and directives around the semicolon
/// </summary>
[TestClass]
public class RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCommentTests : BatchCodeFixTestsBase<RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer, RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the example of RH3108-007: a comment or a directive between the closing brace and the semicolon leaves the
    /// diagnostic without a fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-007")]
    public async Task SpecificationExampleOfTextInFrontOfTheSemicolonOffersNoFix()
    {
        const string testCode = """
                                class A
                                {
                                    int _x;
                                }
                                // c
                                {|RH3108:;|}

                                class B
                                {
                                    int _x;
                                } // c
                                {|RH3108:;|}

                                class C
                                {
                                    int _x;
                                }
                                #if !X
                                {|RH3108:;|}
                                #endif

                                class D
                                {
                                    int _x;
                                }
                                #pragma warning disable CS0169
                                {|RH3108:;|}
                                """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
        }
    }

    /// <summary>
    /// Verifies every kind of comment other than a documentation comment, in every place between the closing brace of a class, an enum,
    /// and a namespace and the semicolon: the semicolon is reported, and no fix is offered, in any documentation mode
    /// </summary>
    /// <param name="gap">The text between the closing brace and the semicolon</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-007")]
    [DataRow(" /* c */", DisplayName = "delimited comment on the line of both")]
    [DataRow(" /* c */\n", DisplayName = "delimited comment on the line of the brace")]
    [DataRow("\n/* c */\n", DisplayName = "delimited comment on a line of its own")]
    [DataRow("\n/* c */ ", DisplayName = "delimited comment on the line of the semicolon")]
    [DataRow("\n/* c\n   d */ ", DisplayName = "delimited comment over two lines")]
    [DataRow(" // c\n", DisplayName = "line comment on the line of the brace")]
    [DataRow("\n\n// c\n\n", DisplayName = "line comment between blank lines")]
    public async Task CommentInFrontOfTheSemicolonOffersNoFix(string gap)
    {
        await VerifyTextInFrontOfTheSemicolonOffersNoFix(gap, string.Empty);
    }

    /// <summary>
    /// Verifies every kind of directive between the closing brace of a class, an enum, and a namespace and the semicolon: the
    /// semicolon is reported, and no fix is offered, in any documentation mode
    /// </summary>
    /// <param name="gap">The text between the closing brace and the semicolon</param>
    /// <param name="behind">The text behind the semicolon that closes what the gap opens</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-007")]
    [DataRow("\n#pragma warning disable CS0169\n", "", DisplayName = "pragma")]
    [DataRow("\n#region R\n", "\n#endregion // R", DisplayName = "region")]
    [DataRow("\n#if !X\n", "\n#endif", DisplayName = "group of one branch")]
    [DataRow("\n#if X\n#endif\n", "", DisplayName = "closed group without disabled text")]
    public async Task DirectiveInFrontOfTheSemicolonOffersNoFix(string gap, string behind)
    {
        await VerifyTextInFrontOfTheSemicolonOffersNoFix(gap, behind);
    }

    /// <summary>
    /// Verifies every kind of documentation comment, in every place between the closing brace of a class, an enum,
    /// and a namespace and the semicolon: the semicolon is reported, and no fix is offered, in any documentation mode
    /// </summary>
    /// <param name="gap">The text between the closing brace and the semicolon</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-007")]
    [DataRow(" /** c */", DisplayName = "delimited documentation comment on the line of both")]
    [DataRow("\n/** c */\n", DisplayName = "delimited documentation comment on a line of its own")]
    [DataRow("\n/** c */ ", DisplayName = "delimited documentation comment on the line of the semicolon")]
    [DataRow(" /// c\n", DisplayName = "documentation comment on the line of the brace")]
    [DataRow("\n/// c\n", DisplayName = "documentation comment on a line of its own")]
    public async Task DocumentationCommentInFrontOfTheSemicolonOffersNoFix(string gap)
    {
        await VerifyTextInFrontOfTheSemicolonOffersNoFix(gap, string.Empty);
    }

    /// <summary>
    /// Verifies the other side of RH3108-007: a comment on the line below the semicolon does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecificationExampleOfACommentBelowTheSemicolonIsFixed(string endOfLine)
    {
        const string testCode = """
                                class F
                                {
                                    int _x;
                                }{|RH3108:;|}
                                // next
                                class G
                                {
                                    int _x;
                                }
                                """;
        const string fixedCode = """
                                 class F
                                 {
                                     int _x;
                                 }
                                 // next
                                 class G
                                 {
                                     int _x;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment or a directive on the line below a semicolon that stands alone on its line does not withhold
    /// the fix and stays on its line
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-005")]
    [Requirement("RH3108-007")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|}\n// c\nclass B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\n// c\nclass B\n{\n    int _x;\n}",
             DisplayName = "line comment")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|}\n/* c */\nclass B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\n/* c */\nclass B\n{\n    int _x;\n}",
             DisplayName = "delimited comment")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|}\n/// <summary>B</summary>\nclass B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\n/// <summary>B</summary>\nclass B\n{\n    int _x;\n}",
             DisplayName = "documentation comment")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|}\n#region R\n\nclass B\n{\n    int _x;\n}\n\n#endregion // R",
             "class A\n{\n    int _x;\n}\n#region R\n\nclass B\n{\n    int _x;\n}\n\n#endregion // R",
             DisplayName = "region")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|}\n#if X\nclass D;\n#endif",
             "class A\n{\n    int _x;\n}\n#if X\nclass D;\n#endif",
             DisplayName = "conditional group with disabled text")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|}\n#pragma warning disable CS0169\nclass B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\n#pragma warning disable CS0169\nclass B\n{\n    int _x;\n}",
             DisplayName = "pragma")]
    [DataRow("#if !X\nclass A\n{\n    int _x;\n}\n{|RH3108:;|}\n#endif",
             "#if !X\nclass A\n{\n    int _x;\n}\n#endif",
             DisplayName = "end of the group around the class")]
    public async Task TextBelowTheSemicolonStays(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comment on a line the fix would change, other than a documentation comment of the next declaration,
    /// leaves the diagnostic without a fix
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    [DataRow("class A\n{\n    int _x;\n}{|RH3108:;|} // c", DisplayName = "line comment")]
    [DataRow("class A\n{\n    int _x;\n}{|RH3108:;|} /* c */", DisplayName = "delimited comment")]
    [DataRow("class A\n{\n    int _x;\n}{|RH3108:;|} /* c */ class B\n{\n    int _x;\n}", DisplayName = "delimited comment in front of a class")]
    [DataRow("class A\n{\n    int _x;\n}{|RH3108:;|} /* c\n   d */", DisplayName = "delimited comment over two lines")]
    [DataRow("class A\n{\n    int _x;\n}{|RH3108:;|} /* c\n   d */ class B\n{\n    int _x;\n}", DisplayName = "delimited comment over two lines in front of a class")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|} // c", DisplayName = "line comment, semicolon at the start of its line")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|} /* c */ class B\n{\n    int _x;\n}", DisplayName = "delimited comment in front of a class, semicolon at the start of its line")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|} class B; // c", DisplayName = "line comment behind a class, semicolon at the start of its line")]
    [DataRow("class A\n{\n    int _x;\n/* c */ }{|RH3108:;|}", DisplayName = "delimited comment in front of the brace")]
    public async Task CommentOnALineTheFixWouldChangeOffersNoFix(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
        }
    }

    /// <summary>
    /// Verifies that a comment in front of the closing brace does not withhold the fix of a semicolon on a later line, which
    /// leaves the line of the comment as it is
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-007")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task CommentInFrontOfTheBraceKeepsItsLineWhereTheSemicolonIsOnALaterLine(string endOfLine)
    {
        const string testCode = """
                                class A
                                {
                                    int _x;
                                /* c */ }
                                {|RH3108:;|}
                                class B;
                                """;
        const string fixedCode = """
                                 class A
                                 {
                                     int _x;
                                 /* c */ }
                                 class B;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that Fix All corrects a semicolon with a fix and leaves one without a fix in the same document
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixAllLeavesASemicolonBehindACommentUncorrected(string endOfLine)
    {
        const string testCode = """
                                class A
                                {
                                    int _x;
                                }{|RH3108:;|}

                                class B
                                {
                                    int _x;
                                }
                                // c
                                {|RH3108:;|}

                                class C
                                {
                                    int _x;
                                }
                                """;
        const string fixedCode = """
                                 class A
                                 {
                                     int _x;
                                 }

                                 class B
                                 {
                                     int _x;
                                 }
                                 // c
                                 {|RH3108:;|}

                                 class C
                                 {
                                     int _x;
                                 }
                                 """;

        await VerifyEachFixAllApplicationWithEndOfLine([testCode, fixedCode], endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies for a class, an enum, and a namespace that text between the closing brace and the semicolon leaves the reported
    /// diagnostic without a fix, in any documentation mode
    /// </summary>
    /// <param name="gap">The text between the closing brace and the semicolon</param>
    /// <param name="behind">The text behind the semicolon that closes what the gap opens</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTextInFrontOfTheSemicolonOffersNoFix(string gap, string behind)
    {
        foreach (var declaration in new[] { "class A\n{\n    int _x;\n}", "enum E\n{\n    A\n}", "namespace N\n{\n    class C;\n}" })
        {
            await VerifyNoCodeFixIsOfferedInEveryDocumentationMode($"{declaration}{gap}{{|RH3108:;|}}{behind}");
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class A
                                {
                                    int _x;
                                }{|#0:;|}
                                // c
                                class B
                                {
                                    int _x;
                                }{|#1:;|}
                                // d
                                """;
        const string fixedCode = """
                                 class A
                                 {
                                     int _x;
                                 }
                                 // c
                                 class B
                                 {
                                     int _x;
                                 }
                                 // d
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}