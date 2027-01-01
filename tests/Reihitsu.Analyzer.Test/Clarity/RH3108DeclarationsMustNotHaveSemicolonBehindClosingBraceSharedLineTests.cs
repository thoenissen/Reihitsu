using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCodeFixProvider"/> for the
/// whitespace, the line breaks, and the code around the semicolon
/// </summary>
[TestClass]
public class RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceSharedLineTests : BatchCodeFixTestsBase<RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer, RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the example of RH3108-005: the semicolon goes, one that stands alone on its line with its line and the blank
    /// lines in front of it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecificationExampleOfRemovedSemicolons(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int _x;
                                }{|RH3108:;|}

                                enum E
                                {
                                    A
                                }

                                {|RH3108:;|}

                                class O
                                {
                                    struct S
                                    {
                                        int _x;
                                    }
                                    {|RH3108:;|}
                                    int _y;
                                }{|RH3108:;|}
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int _x;
                                 }

                                 enum E
                                 {
                                     A
                                 }

                                 class O
                                 {
                                     struct S
                                     {
                                         int _x;
                                     }
                                     int _y;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the whitespace, the line breaks, and the blank lines around a semicolon with nothing but whitespace behind it
    /// on its line: those in front of it go, those behind its line stay, and whitespace behind it goes only with a semicolon
    /// alone on its line
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-005")]
    [DataRow("class A\n{\n    int _x;\n} {|RH3108:;|}\nclass B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\nclass B\n{\n    int _x;\n}",
             DisplayName = "whitespace in front, on the line of the brace")]
    [DataRow("class A\n{\n    int _x;\n}{|RH3108:;|}  \nclass B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}  \nclass B\n{\n    int _x;\n}",
             DisplayName = "whitespace behind, on the line of the brace")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|}  \nclass B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\nclass B\n{\n    int _x;\n}",
             DisplayName = "whitespace behind, alone on its line")]
    [DataRow("class A\n{\n    int _x;\n}  \n  {|RH3108:;|}\nclass B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\nclass B\n{\n    int _x;\n}",
             DisplayName = "whitespace at the end of the line of the brace")]
    [DataRow("class A\n{\n    int _x;\n}\n\n\n{|RH3108:;|}\n\nclass B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\n\nclass B\n{\n    int _x;\n}",
             DisplayName = "blank lines on both sides")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|}",
             "class A\n{\n    int _x;\n}",
             DisplayName = "end of the file without a line break")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|}\n",
             "class A\n{\n    int _x;\n}\n",
             DisplayName = "end of the file with a line break")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|}  ",
             "class A\n{\n    int _x;\n}",
             DisplayName = "end of the file behind whitespace")]
    public async Task WhitespaceAroundTheRemovedSemicolon(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that the closing brace ends its line with the line break that ended the line of a semicolon alone on its
    /// line, where the line breaks of the two lines differ
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-005")]
    public async Task ClosingBraceEndsItsLineAsTheLineOfTheSemicolonEnded()
    {
        await VerifyExactCodeFix("class A\r\n{\r\n    int _x;\r\n}\r\n{|RH3108:;|}\nclass B;\r\n",
                                 "class A\r\n{\r\n    int _x;\r\n}\nclass B;\r\n");
    }

    /// <summary>
    /// Verifies the example of RH3108-006 for a semicolon on the line of the closing brace: another declaration and the
    /// closing brace of the declaration around it stay behind the brace
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecificationExampleOfCodeBehindASemicolonOnTheLineOfTheBrace(string endOfLine)
    {
        const string testCode = """
                                class A
                                {
                                    int _x;
                                }{|RH3108:;|} class B
                                {
                                    int _x;
                                }

                                class O { class I { int _x; }{|RH3108:;|} }
                                """;
        const string fixedCode = """
                                 class A
                                 {
                                     int _x;
                                 } class B
                                 {
                                     int _x;
                                 }

                                 class O { class I { int _x; } }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH3108-006 for a semicolon that starts its line: what stands behind it starts the line in its
    /// column
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecificationExampleOfCodeBehindASemicolonThatStartsItsLine(string endOfLine)
    {
        const string testCode = """
                                class A
                                {
                                    int _x;
                                }
                                {|RH3108:;|} class B
                                {
                                    int _x;
                                }
                                {|RH3108:;|} /// <summary>C</summary>
                                class C
                                {
                                    struct S
                                    {
                                        int _x;
                                    }
                                    {|RH3108:;|} int _y;
                                }

                                {|RH3108:;|} class D
                                {
                                    struct S
                                    {
                                        int _x;
                                    }
                                {|RH3108:;|} }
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
                                 /// <summary>C</summary>
                                 class C
                                 {
                                     struct S
                                     {
                                         int _x;
                                     }
                                     int _y;
                                 }

                                 class D
                                 {
                                     struct S
                                     {
                                         int _x;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the whitespace around a semicolon with code behind it: on the line of the closing brace, the whitespace in
    /// front of it goes and the whitespace behind it stays; at the start of its line, the whitespace behind it goes and
    /// everything in front of it stays
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-006")]
    [DataRow("class A\n{\n    int _x;\n}{|RH3108:;|}class B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}class B\n{\n    int _x;\n}",
             DisplayName = "no whitespace, on the line of the brace")]
    [DataRow("class A\n{\n    int _x;\n}  {|RH3108:;|}   class B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}   class B\n{\n    int _x;\n}",
             DisplayName = "whitespace on both sides, on the line of the brace")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|}class B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\nclass B\n{\n    int _x;\n}",
             DisplayName = "no whitespace, at the start of its line")]
    [DataRow("class A\n{\n    int _x;\n}\n  {|RH3108:;|}   class B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\n  class B\n{\n    int _x;\n}",
             DisplayName = "whitespace on both sides, at the start of its line")]
    [DataRow("class A\n{\n    int _x;\n}  \n{|RH3108:;|} class B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}  \nclass B\n{\n    int _x;\n}",
             DisplayName = "whitespace at the end of the line of the brace")]
    [DataRow("class A\n{\n    int _x;\n}\n\n\n{|RH3108:;|} class B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\n\n\nclass B\n{\n    int _x;\n}",
             DisplayName = "blank lines in front of its line")]
    [DataRow("class O { class I { int _x; }{|RH3108:;|}}",
             "class O { class I { int _x; }}",
             DisplayName = "enclosing closing brace, no whitespace")]
    public async Task WhitespaceAroundASemicolonWithCodeBehindIt(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a documentation comment of the next declaration behind the semicolon stays on its line, in every
    /// documentation mode
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-006")]
    [DataRow("class A\n{\n    int _x;\n}{|RH3108:;|} /// <summary>B</summary>\nclass B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n} /// <summary>B</summary>\nclass B\n{\n    int _x;\n}",
             DisplayName = "single-line comment, on the line of the brace")]
    [DataRow("class A\n{\n    int _x;\n}{|RH3108:;|} /** <summary>B</summary> */\nclass B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n} /** <summary>B</summary> */\nclass B\n{\n    int _x;\n}",
             DisplayName = "delimited comment, on the line of the brace")]
    [DataRow("class A\n{\n    int _x;\n}{|RH3108:;|} /** <summary>B</summary> */ class B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n} /** <summary>B</summary> */ class B\n{\n    int _x;\n}",
             DisplayName = "delimited comment and its class, on the line of the brace")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|} /// <summary>B</summary>\nclass B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\n/// <summary>B</summary>\nclass B\n{\n    int _x;\n}",
             DisplayName = "single-line comment, at the start of its line")]
    [DataRow("class A\n{\n    int _x;\n}\n{|RH3108:;|} /** <summary>B</summary> */ class B\n{\n    int _x;\n}",
             "class A\n{\n    int _x;\n}\n/** <summary>B</summary> */ class B\n{\n    int _x;\n}",
             DisplayName = "delimited comment and its class, at the start of its line")]
    public async Task DocumentationCommentBehindTheSemicolonStaysOnItsLine(string source, string fixedSource)
    {
        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that one Fix All application corrects several semicolons on one line and semicolons whose removals touch each
    /// other
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3108-006")]
    [DataRow("class A { int _x; }{|RH3108:;|} class B { int _x; }{|RH3108:;|} class C { int _x; }{|RH3108:;|}",
             "class A { int _x; } class B { int _x; } class C { int _x; }",
             DisplayName = "three classes")]
    [DataRow("class O { class I { int _x; }{|RH3108:;|} }{|RH3108:;|}",
             "class O { class I { int _x; } }",
             DisplayName = "class in a class")]
    [DataRow("class O { class I { int _x; }\n{|RH3108:;|} }{|RH3108:;|}",
             "class O { class I { int _x; }\n}",
             DisplayName = "line of the inner semicolon holds the outer one")]
    [DataRow("class O\n{\n    class I\n    {\n        int _x;\n    }\n    {|RH3108:;|}\n}\n{|RH3108:;|}",
             "class O\n{\n    class I\n    {\n        int _x;\n    }\n}",
             DisplayName = "both semicolons on lines of their own")]
    public async Task FixAllCorrectsSemicolonsThatShareALine(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
        }
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class A
                                {
                                    int _x;
                                }{|#0:;|} class B
                                {
                                    int _x;
                                }

                                class O { class I { int _x; }{|#1:;|} }
                                """;
        const string fixedCode = """
                                 class A
                                 {
                                     int _x;
                                 } class B
                                 {
                                     int _x;
                                 }

                                 class O { class I { int _x; } }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}