using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer"/> and <see cref="RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzerTests : BatchCodeFixTestsBase<RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer, RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(
                                        int first,
                                        int second)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    [Requirement("RH5107-002")]
    [Requirement("RH5107-003")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                                {|#0:,|} int second)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix aligns the continuation parameter under the first parameter (right after the
    /// opening parenthesis) when the original leading comma was indented one column past that column, the
    /// minimal offset case
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-003")]
    public async Task VerifyOneColumnOffsetIsFixedCorrectly()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                               {|#0:,|}int second)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the code fix aligns the continuation parameter under the first parameter when the original
    /// leading comma sat only 4 spaces in, closer to the block's base indentation, a larger offset than the
    /// minimal one-column case
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-003")]
    public async Task VerifyBaseIndentationOffsetIsFixedCorrectly()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                {|#0:,|}int second)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a leading comma indented past the alignment column is pulled left to it, not merely relieved of
    /// its one-column shortfall.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-003")]
    public async Task VerifyCommaRightOfAlignedColumnIsPulledLeft()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                                        {|#0:,|}int second)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a first parameter on the line below the opening parenthesis joins the parenthesis, and that the
    /// parameter behind the reported comma aligns one column right of the parenthesis, also where the comma stood in the
    /// column of the first parameter
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-003")]
    public async Task VerifyFirstParameterBelowTheOpeningParenthesisJoinsIt()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(
                                        int first
                                        {|#0:,|}int second)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a first parameter on the line below the opening parenthesis joins the parenthesis, and that the
    /// parameter behind a reported comma that starts its line in column 0 aligns one column right of the parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-003")]
    public async Task VerifyFirstParameterBelowTheOpeningParenthesisJoinsItWhenTheCommaStartsColumnZero()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(
                                        int first
                                {|#0:,|}int second)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a multi-space run after the comma is fully collapsed rather than only the first character.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-003")]
    public async Task VerifyMultipleSpacesAfterCommaAreCollapsed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                                {|#0:,|}  int second)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that several spaces following the comma are collapsed, not just the single space
    /// the previous implementation special-cased, and that the fix preserves the document's carriage-return/
    /// line-feed end-of-line style rather than introducing a bare line feed. Uses the raw-text code fix helper
    /// instead of the markup verifier, because that verifier normalizes line endings during comparison and could
    /// not actually fail on a dropped carriage return.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-003")]
    public async Task VerifySpacesAfterCommaAreCollapsedWithCarriageReturnLineFeedPreserved()
    {
        const string testData = "internal class TestClass\r\n{\r\n    void Method(int first\r\n                ,    int second)\r\n    {\r\n    }\r\n}";
        const string expectedFixedData = "internal class TestClass\r\n{\r\n    void Method(int first,\r\n                int second)\r\n    {\r\n    }\r\n}";

        var fixedSource = await ApplyCodeFixAsync(testData);

        Assert.DoesNotContain("\n", fixedSource.Replace("\r\n", string.Empty));
        Assert.AreEqual(expectedFixedData, fixedSource);
    }

    /// <summary>
    /// Verifies that when the comma is alone on its line, the fix leaves no line behind it and aligns the parameter on the
    /// line below one column right of the opening parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-003")]
    public async Task VerifyParameterBehindACommaAloneOnItsLineIsAligned()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                {|#0:,|}
                                    int second)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the reported example: a block comment between the reported comma and the parameter behind it, on the comma's
    /// line, keeps the diagnostic and withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    public async Task VerifyNoCodeFixWhenBlockCommentStandsBetweenCommaAndParameter()
    {
        const string testData = """
                                class C
                                {
                                    void P(int a
                                           {|RH5107:,|} /* c */ int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies the specification example: a block comment behind the comma, a line comment behind the comma, and a block
    /// comment that ends the comma's line each keep the diagnostic and withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    public async Task VerifySpecificationExampleCommentsBehindTheCommaWithholdTheFix()
    {
        const string testData = """
                                class C
                                {
                                    void P(int a
                                           {|RH5107:,|} /* c */ int b)
                                    {
                                    }

                                    void Q(int a
                                           {|RH5107:,|} // c
                                           int b)
                                    {
                                    }

                                    void R(int a
                                           {|RH5107:,|} /* c */
                                           int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that each comment shape behind the comma on its line withholds the fix on its own: a line comment, a block
    /// comment that ends the line, several comments, and a multi-line comment that starts on the comma's line
    /// </summary>
    /// <param name="commaLine">The line that starts with the reported comma, without its indentation</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    [DataRow("{|RH5107:,|} // c\n           int b)", DisplayName = "Line comment")]
    [DataRow("{|RH5107:,|} /* c */\n           int b)", DisplayName = "Block comment that ends the line")]
    [DataRow("{|RH5107:,|} /* c */ /* d */ int b)", DisplayName = "Two block comments")]
    [DataRow("{|RH5107:,|} /* c */ // d\n           int b)", DisplayName = "Block comment and line comment")]
    [DataRow("{|RH5107:,|} /* a\n              b */ int b)", DisplayName = "Multi-line comment followed by the parameter")]
    [DataRow("{|RH5107:,|}/* c */int b)", DisplayName = "Block comment without whitespace")]
    public async Task VerifyNoCodeFixForEachCommentBehindTheComma(string commaLine)
    {
        await VerifyNoCodeFixIsOffered($"class C\n{{\n    void M(int a\n           {commaLine}\n    {{\n    }}\n}}");
    }

    /// <summary>
    /// Verifies that a comment behind the comma withholds the fix in every kind of parameter list the rule reports: a
    /// constructor, a primary constructor, a local function, an anonymous method, and a parenthesized lambda
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    public async Task VerifyNoCodeFixForCommentBehindTheCommaInEveryParameterList()
    {
        const string testData = """
                                using System;

                                class C(int x
                                        {|RH5107:,|} /* c */ int y)
                                {
                                    C(int a
                                      {|RH5107:,|} // c
                                      string b) : this(a, 0)
                                    {
                                    }

                                    void M()
                                    {
                                        void L(int a
                                               {|RH5107:,|} /* c */ int b)
                                        {
                                        }

                                        Func<int, int, int> d = delegate(int a
                                                                         {|RH5107:,|} /* c */ int b) { return a; };
                                        Func<int, int, int> f = (int a
                                                                 {|RH5107:,|} /* c */ int b) => a;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that the fix is withheld for a comment behind the comma in a document with carriage-return/line-feed line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    public async Task VerifyNoCodeFixForCommentBehindTheCommaWithCarriageReturnLineFeeds()
    {
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed("class C\n{\n    void Q(int a\n           {|RH5107:,|} // c\n           int b)\n    {\n    }\n}"));
    }

    /// <summary>
    /// Verifies the specification example for documentation comments: a <c>/** */</c> comment followed by the parameter and a
    /// <c>///</c> comment that ends the comma's line each keep the diagnostic and withhold the fix, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the source is parsed with</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public async Task VerifySpecificationExampleDocumentationCommentsBehindTheCommaWithholdTheFix(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    void S(int a
                                           {|RH5107:,|} /** c */ int b)
                                    {
                                    }

                                    void U(int a
                                           {|RH5107:,|} /// c
                                           int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that each documentation-comment shape behind the comma on its line withholds the fix on its own, in every
    /// documentation mode: a <c>/** */</c> comment followed by the parameter, a <c>/** */</c> comment that ends the line, and a
    /// <c>///</c> comment
    /// </summary>
    /// <param name="commaLine">The line that starts with the reported comma, without its indentation</param>
    /// <param name="documentationMode">The documentation mode the source is parsed with</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    [DataRow("{|RH5107:,|} /** c */ int b)", DocumentationMode.Parse, DisplayName = "Delimited, followed by the parameter, Parse")]
    [DataRow("{|RH5107:,|} /** c */ int b)", DocumentationMode.Diagnose, DisplayName = "Delimited, followed by the parameter, Diagnose")]
    [DataRow("{|RH5107:,|} /** c */ int b)", DocumentationMode.None, DisplayName = "Delimited, followed by the parameter, None")]
    [DataRow("{|RH5107:,|} /** c */\n           int b)", DocumentationMode.Parse, DisplayName = "Delimited, ending the line, Parse")]
    [DataRow("{|RH5107:,|} /** c */\n           int b)", DocumentationMode.Diagnose, DisplayName = "Delimited, ending the line, Diagnose")]
    [DataRow("{|RH5107:,|} /** c */\n           int b)", DocumentationMode.None, DisplayName = "Delimited, ending the line, None")]
    [DataRow("{|RH5107:,|} /// c\n           int b)", DocumentationMode.Parse, DisplayName = "Single-line, Parse")]
    [DataRow("{|RH5107:,|} /// c\n           int b)", DocumentationMode.Diagnose, DisplayName = "Single-line, Diagnose")]
    [DataRow("{|RH5107:,|} /// c\n           int b)", DocumentationMode.None, DisplayName = "Single-line, None")]
    public async Task VerifyNoCodeFixForEachDocumentationCommentBehindTheComma(string commaLine, DocumentationMode documentationMode)
    {
        await VerifyNoCodeFixIsOffered($"class C\n{{\n    void M(int a\n           {commaLine}\n    {{\n    }}\n}}", documentationMode);
    }

    /// <summary>
    /// Verifies that the fix is withheld for a documentation comment behind the comma in a document with carriage-return/line-feed
    /// line endings, in the documentation mode <c>Parse</c>
    /// </summary>
    /// <param name="commaLine">The line that starts with the reported comma, without its indentation</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    [DataRow("{|RH5107:,|} /** c */ int b)", DisplayName = "Delimited")]
    [DataRow("{|RH5107:,|} /// c\n           int b)", DisplayName = "Single-line")]
    public async Task VerifyNoCodeFixForDocumentationCommentBehindTheCommaWithCarriageReturnLineFeeds(string commaLine)
    {
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed($"class C\n{{\n    void M(int a\n           {commaLine}\n    {{\n    }}\n}}"),
                                       DocumentationMode.Parse);
    }

    /// <summary>
    /// Verifies the specification example of RH5107-004 for a comment that starts the line behind the comma's line, a
    /// <c>/* */</c> comment (<c>T</c>) and a <c>/** */</c> comment (<c>V</c>): it lies inside the parameter list, so the
    /// diagnostic is reported and no code fix is offered, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the source is parsed with</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public async Task VerifyCommentOnTheLineBehindTheCommaWithholdsTheFix(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    void T(int a
                                           {|RH5107:,|}
                                           /* c */ int b)
                                    {
                                    }

                                    void V(int a
                                           {|RH5107:,|}
                                           /** c */ int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment that starts the line behind the comma's line withholds the fix, in every
    /// documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the source is parsed with</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public async Task VerifySingleLineDocumentationCommentOnTheLineBehindTheCommaWithholdsTheFix(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    void V(int a
                                           {|RH5107:,|}
                                           /// c
                                           int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData, documentationMode);
    }

    /// <summary>
    /// Verifies that a comment that starts the line behind the comma's line withholds the fix in a document with
    /// carriage-return/line-feed line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    public async Task VerifyCommentOnTheLineBehindTheCommaWithholdsTheFixWithCarriageReturnLineFeeds()
    {
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed("class C\n{\n    void T(int a\n           {|RH5107:,|}\n           /* c */ int b)\n    {\n    }\n}"));
    }

    /// <summary>
    /// Verifies that a conditional directive behind a comma alone on its line, with disabled text in its excluded branch,
    /// withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    public async Task VerifyDirectiveOnTheLineBehindTheCommaWithholdsTheFix()
    {
        const string testData = """
                                class C
                                {
                                    void M(int a
                                           {|RH5107:,|}
                                #if X
                                           int b
                                #else
                                           int c
                                #endif
                                           )
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that Fix All lays out only the parameter list without a comment: both reported commas of the list that holds a
    /// comment stay reported and as written, and every comma of the other list is corrected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    public async Task VerifyFixAllLaysOutOnlyTheParameterListWithoutAComment()
    {
        const string testData = """
                                class C
                                {
                                    void M(int a
                                           {|#0:,|} int b
                                           {|#1:,|} /* c */ int c)
                                    {
                                    }

                                    void N(int a
                                           {|#2:,|} int b
                                           {|#3:,|} int c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a
                                            {|RH5107:,|} int b
                                            {|RH5107:,|} /* c */ int c)
                                     {
                                     }

                                     void N(int a,
                                            int b,
                                            int c)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     static test =>
                            {
                                // The diagnostics that keep no fix are marked in the expected source
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                            },
                     Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies that Fix All aligns every violating continuation line in one document in a single batch application.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-003")]
    public async Task VerifyFixAllAlignsEveryContinuationInOneDocument()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void First(int first
                                               {|#0:,|}int second)
                                    {
                                    }

                                    void Second(int first
                                                {|#1:,|}int second)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void First(int first,
                                                int second)
                                     {
                                     }

                                     void Second(int first,
                                                 int second)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     static config => config.NumberOfFixAllIterations = 1,
                     Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the alignment applies to a constructor's parameter list, not only ordinary methods.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    [Requirement("RH5107-003")]
    public async Task VerifyContinuationAlignsForConstructor()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    TestClass(int first
                                             {|#0:,|}int second)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     TestClass(int first,
                                               int second)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the alignment applies to a local function's parameter list.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    [Requirement("RH5107-003")]
    public async Task VerifyContinuationAlignsForLocalFunction()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        void Local(int first
                                                  {|#0:,|}int second)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         void Local(int first,
                                                    int second)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the alignment applies to a parenthesized lambda's parameter list.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    [Requirement("RH5107-003")]
    public async Task VerifyContinuationAlignsForLambdaParameterList()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Action<int, int> action = (int first
                                                                   {|#0:,|}int second) => { };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         Action<int, int> action = (int first,
                                                                    int second) => { };
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no diagnostic is reported and no fix is offered for the conditional-parameter shape where the
    /// comma sits between an <c>#if</c>/<c>#endif</c> pair guarding the next parameter: the formatter refuses to
    /// hoist the comma across the directive boundary, so the analyzer must not flag it.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticAndNoCodeFixWhenDirectivesSeparateConditionalParameter()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                #if FEATURE
                                                , int second
                                #endif
                                                )
                                    {
                                    }
                                }
                                """;
        const string codeFixData = """
                                   internal class TestClass
                                   {
                                       void Method(int first
                                   #if FEATURE
                                                   , int second
                                   #endif
                                                   )
                                       {
                                       }
                                   }
                                   """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add((solution, projectId) => ApplyPreprocessorSymbolToTestProject(solution,
                                                                                                                       projectId,
                                                                                                                       "FEATURE")));

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId,
                                                   root => GetFirstSeparatorLocation(root),
                                                   "FEATURE");

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported and no fix is offered when a comment sits on the comma's own line,
    /// immediately before it — the exact region the code fix now widens its rewrite into when it hoists the comma.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticAndNoCodeFixWhenCommentPrecedesCommaOnSameLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                                /* note */, int second)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId,
                                                   root => GetFirstSeparatorLocation(root));

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported and no fix is offered when the token gap contains a comment, because
    /// the formatter refuses to hoist the comma across that comment.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticAndNoCodeFixWhenCommentIsPresent()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                                // comment
                                                , int second)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId,
                                                   root => GetFirstSeparatorLocation(root));

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies that every misplaced comma of one parameter list is reported on its own, located on the comma
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    [Requirement("RH5107-002")]
    public async Task VerifyEveryMisplacedCommaIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                                {|#0:,|} int second
                                                {|#1:,|}int third)
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a misplaced comma of an anonymous method's parameter list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    public async Task VerifyMisplacedCommaOfAnonymousMethodIsReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Func<int, int, int> anonymous = delegate (int first
                                            {|#0:,|} int second) { return first; };
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a misplaced comma of a primary constructor's parameter list is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    public async Task VerifyMisplacedCommaOfPrimaryConstructorIsReported()
    {
        const string testData = """
                                internal class TestClass(int first
                                    {|#0:,|} int second)
                                {
                                    public int Sum => first + second;
                                }
                                """;

        await Verify(testData, Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a leading comma of an argument list is not reported, because the rule covers parameter lists only
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    public async Task VerifyLeadingCommaOfArgumentListIsNotReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        Call(1
                                             , 2);
                                    }

                                    void Call(params int[] values)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when a comment ends the line of the parameter in front of the comma
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenCommentFollowsThePreviousParameter()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first // note
                                                , int second)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that no diagnostic is reported when disabled text sits in the gap in front of the comma
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    [Requirement("SHARED-JOIN-001")]
    public async Task VerifyNoDiagnosticWhenDisabledTextIsInGap()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                #if false
                                                , int disabled
                                #endif
                                                , int second)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the union example of RH5107-001: a comma of a union's case-type list below the case type in front of it
    /// is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-001")]
    public async Task UnionCaseTypeListCommaBelowCaseTypeIsReported()
    {
        const string testCode = """
                                union U(int
                                        {|RH5107:,|} string);
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the first example of RH5107-003: a parameter behind a reported comma on the comma's line and one on the line
    /// below a comma alone on its line both align one column right of the opening parenthesis, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixLaysOutTheParameterListOfTheFirstSpecificationExample(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a
                                           {|RH5107:,|} int b)
                                    {
                                    }

                                    void N(int a
                                           {|RH5107:,|}
                                           int b)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b)
                                     {
                                     }

                                     void N(int a,
                                            int b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the whole-list example of RH5107-003: a parameter behind a removed comma line and a later parameter are aligned
    /// (<c>A</c>, <c>F</c>), a first parameter below the opening parenthesis joins it (<c>B</c>), two parameters that share a
    /// line are split (<c>D</c>), and a closing parenthesis on its own line joins the last parameter (<c>E</c>), under LF and
    /// CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixLaysOutTheWholeParameterList(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void A(int a
                                           {|RH5107:,|}
                                        int b)
                                    {
                                    }

                                    void B(
                                        int a
                                        {|RH5107:,|} int b)
                                    {
                                    }

                                    void D(int a, int b
                                           {|RH5107:,|} int c)
                                    {
                                    }

                                    void E(int a
                                           {|RH5107:,|} int b
                                        )
                                    {
                                    }

                                    void F(int a
                                           {|RH5107:,|} int b,
                                        int c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void A(int a,
                                            int b)
                                     {
                                     }

                                     void B(int a,
                                            int b)
                                     {
                                     }

                                     void D(int a,
                                            int b,
                                            int c)
                                     {
                                     }

                                     void E(int a,
                                            int b)
                                     {
                                     }

                                     void F(int a,
                                            int b,
                                            int c)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5107-003 for one application: the fix applied once, to the first or to the second reported
    /// comma of a list, corrects both commas, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task OneApplicationOfTheFixToEitherCommaCorrectsBothCommas(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a
                                           {|RH5107:,|} int b
                                           {|RH5107:,|} int c)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b,
                                            int c)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        var source = RemoveMarkup(ConvertEndOfLine(testData, endOfLine));

        for (var separatorIndex = 0; separatorIndex < 2; separatorIndex++)
        {
            var index = separatorIndex;
            var fixedSource = await TryApplyCodeFixAtAsync(source,
                                                           RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId,
                                                           root => GetSeparatorLocation(root, index));

            Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine),
                            fixedSource,
                            $"The fix applied to comma {index} must correct every comma of the list.");
        }
    }

    /// <summary>
    /// Verifies that the fix applied once to the first, the middle, or the last of three reported commas of a list of four
    /// parameters gives the same result, which corrects every comma, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task OneApplicationOfTheFixToTheFirstMiddleOrLastCommaCorrectsEveryComma(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a
                                           {|RH5107:,|} int b
                                           {|RH5107:,|} int c
                                           {|RH5107:,|} int d)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b,
                                            int c,
                                            int d)
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine));

        var source = RemoveMarkup(ConvertEndOfLine(testData, endOfLine));

        for (var separatorIndex = 0; separatorIndex < 3; separatorIndex++)
        {
            var index = separatorIndex;
            var fixedSource = await TryApplyCodeFixAtAsync(source,
                                                           RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId,
                                                           root => GetSeparatorLocation(root, index));

            Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine),
                            fixedSource,
                            $"The fix applied to comma {index} must correct every comma of the list.");
        }

        await Verify(ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the example of RH5107-003 for the code of each parameter: the two spaces in <c>int  a</c> and <c>int  b</c>
    /// stay (<c>M</c>), the line break between a parameter's type and its name is joined (<c>N</c>), and a parameter that spans
    /// lines moves two columns to the left as one piece (<c>O</c>), under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixKeepsTheCodeOfEachParameterAndMovesAParameterThatSpansLinesAsOnePiece(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int  a
                                           {|RH5107:,|} int  b)
                                    {
                                    }

                                    void N(int
                                               a
                                           {|RH5107:,|} int b)
                                    {
                                    }

                                    void O(int a
                                           {|RH5107:,|} int b = 1 +
                                                     2)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int  a,
                                            int  b)
                                     {
                                     }

                                     void N(int a,
                                            int b)
                                     {
                                     }

                                     void O(int a,
                                            int b = 1 +
                                                    2)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5107-003 for the joins inside a parameter: an attribute list on the line above its parameter
    /// (<c>M</c>), the gaps around the <c>=</c> of a default value (<c>N</c>), and a member access in a default value
    /// (<c>O</c>), under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixJoinsAnAttributeListADefaultValueAndAMemberAccessInsideAParameter(string endOfLine)
    {
        const string testData = """
                                using System;

                                class AAttribute : Attribute
                                {
                                }

                                class C
                                {
                                    const int K = 1;

                                    void M([A]
                                           int a
                                           {|RH5107:,|} int b)
                                    {
                                    }

                                    void N(int a
                                           {|RH5107:,|} int b
                                           =
                                           1)
                                    {
                                    }

                                    void O(int a
                                           {|RH5107:,|} int b = C
                                               .K)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class AAttribute : Attribute
                                 {
                                 }

                                 class C
                                 {
                                     const int K = 1;

                                     void M([A] int a,
                                            int b)
                                     {
                                     }

                                     void N(int a,
                                            int b = 1)
                                     {
                                     }

                                     void O(int a,
                                            int b = C.K)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a line break behind a parameter's modifier is joined, as formatting joins it inside a parameter, under LF
    /// and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixJoinsALineBreakBehindAModifierInsideAParameter(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(ref
                                           int a
                                           {|RH5107:,|} int b)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(ref int a,
                                            int b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the side of the boundary example of RH5107-003 where a parameter's later line keeps its code: <c>int b</c>
    /// moves six columns to the left, and the line of <c>2</c> moves with it and lands exactly in the column of <c>void</c>,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixKeepsTheCodeOfAParameterWhoseLaterLineLandsInTheColumnOfTheListsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void K(int a
                                               {|RH5107:,|} int b = 1 +
                                          2)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void K(int a,
                                            int b = 1 +
                                     2)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the side of the boundary example of RH5107-003 where a parameter cannot keep its lines: <c>int b</c> moves six
    /// columns to the left, and the line of <c>2</c> would land one column left of <c>void</c>, so the parameter is laid out as
    /// the formatter lays it out with the list, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixLaysOutAParameterWhoseLaterLineWouldStartLeftOfTheListsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void L(int a
                                               {|RH5107:,|} int b = 1 +
                                         2)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void L(int a,
                                            int b = 1
                                                    + 2)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a parameter that spans lines and moves to the right moves as one piece: <c>int b</c> moves four columns to
    /// the right, and the line of <c>2</c> moves with it, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixMovesAParameterThatSpansLinesToTheRightAsOnePiece(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a
                                     {|RH5107:,|} int b = 1 +
                                                 2)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b = 1 +
                                                      2)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5107-003 for blank lines: a blank line between a parameter and the comma behind it goes away
    /// (<c>M</c>), and a blank line between the comma and the parameter behind it stays (<c>N</c>), under LF and CRLF line
    /// endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixRemovesABlankLineInFrontOfTheCommaAndKeepsOneBehindIt(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a

                                           {|RH5107:,|} int b)
                                    {
                                    }

                                    void N(int a
                                           {|RH5107:,|}

                                           int b)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b)
                                     {
                                     }

                                     void N(int a,

                                            int b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5107-003 for an opening parenthesis that starts a line, of a method and of a lambda: the
    /// parenthesis stays on its line and in its column, and the parameters align one column right of it, under LF and CRLF line
    /// endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixKeepsAnOpeningParenthesisThatStartsALineOnItsLine(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M
                                        (int a
                                         {|RH5107:,|} int b)
                                    {
                                        Func<int, int, int> h =
                                            (int x
                                               {|RH5107:,|} int y) => x;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M
                                         (int a,
                                          int b)
                                     {
                                         Func<int, int, int> h =
                                             (int x,
                                              int y) => x;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the parameter list of a record, a delegate, a primary constructor, a constructor with an
    /// initializer, and an operator, and leaves the tokens behind the closing parenthesis where they are, under LF and CRLF
    /// line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixLaysOutTheParameterListOfEveryKindOfDeclaration(string endOfLine)
    {
        const string testData = """
                                record R(int A
                                           {|RH5107:,|} int B);

                                delegate void D(int a
                                                  {|RH5107:,|} int b);

                                class B
                                {
                                    public B(int a)
                                    {
                                    }
                                }

                                class P(int a
                                          {|RH5107:,|} int b)
                                {
                                    public int Sum => a + b;
                                }

                                class C : B
                                {
                                    public C(int a
                                               {|RH5107:,|} int b) : base(a)
                                    {
                                    }

                                    public static C operator +(C a
                                                                 {|RH5107:,|} C b) => a;
                                }
                                """;
        const string fixedData = """
                                 record R(int A,
                                          int B);

                                 delegate void D(int a,
                                                 int b);

                                 class B
                                 {
                                     public B(int a)
                                     {
                                     }
                                 }

                                 class P(int a,
                                         int b)
                                 {
                                     public int Sum => a + b;
                                 }

                                 class C : B
                                 {
                                     public C(int a,
                                              int b) : base(a)
                                     {
                                     }

                                     public static C operator +(C a,
                                                                C b) => a;
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the parameter list of a local function and of an anonymous method, and leaves the block
    /// of the anonymous method on its line as written, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixLaysOutTheParameterListOfALocalFunctionAndAnAnonymousMethod(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        void L(int a
                                                 {|RH5107:,|} int b)
                                        {
                                        }

                                        Func<int, int, int> d = delegate (int a
                                                                            {|RH5107:,|} int b) { return a; };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         void L(int a,
                                                int b)
                                         {
                                         }

                                         Func<int, int, int> d = delegate (int a,
                                                                           int b) { return a; };
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the union example of RH5107-001 with its fix: the case type behind the reported comma aligns one column right of
    /// the opening parenthesis, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixLaysOutTheCaseTypeListOfAUnion(string endOfLine)
    {
        const string testData = """
                                union U(int
                                          {|RH5107:,|} string);
                                """;
        const string fixedData = """
                                 union U(int,
                                         string);
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out only the parameter list and leaves the member body as written, also where formatting would
    /// change it, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-003")]
    public async Task FixLeavesTheMemberBodyAsWritten(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int a
                                          {|RH5107:,|} int b) { return  a+b; }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int a,
                                           int b) { return  a+b; }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a declaration the formatter refuses, in the member body outside the parameter list, does not withhold the
    /// fix, and stays as written, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-010")]
    public async Task FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a
                                           {|RH5107:,|} int b)
                                    {
                                        int /* c */ x = 1;
                                        System.Console.WriteLine(x);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b)
                                     {
                                         int /* c */ x = 1;
                                         System.Console.WriteLine(x);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5107-004 for a comment or a directive elsewhere in the list: behind another comma (<c>W</c>),
    /// inside a parameter in front of the closing parenthesis (<c>X</c>), a <c>#pragma</c> (<c>Y</c>) or a conditional
    /// directive (<c>Z</c>) between two parameters, and a comment on a line of its own in front of an opening parenthesis that
    /// starts a line (<c>O</c>): every comma is reported and no code fix is offered, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-004")]
    public async Task VerifyCommentOrDirectiveElsewhereInTheListWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void W(int a, // c
                                           int b
                                           {|RH5107:,|} int c)
                                    {
                                    }

                                    void X(int a
                                           {|RH5107:,|} int b = 1 /* c */)
                                    {
                                    }

                                    void Y(int a
                                           {|RH5107:,|} int b,
                                #pragma warning disable CS0168
                                           int c)
                                    {
                                    }

                                    void Z(int a
                                           {|RH5107:,|} int b,
                                #if DEBUG
                                #endif
                                           int c)
                                    {
                                    }

                                    void O
                                        // c
                                        (int a
                                         {|RH5107:,|} int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment or a directive in each further gap of the parameter list withholds the fix: behind the opening
    /// parenthesis on its line, on a line of its own in front of the closing parenthesis, inside a parameter between its type
    /// and its name, disabled text between two parameters, and a directive on a line of its own in front of an opening
    /// parenthesis that starts a line
    /// </summary>
    /// <param name="list">The parameter list behind <c>void M</c>, with the reported comma marked</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("( // c\n           int a\n           {|RH5107:,|} int b)", DisplayName = "Line comment behind the opening parenthesis")]
    [DataRow("(/* c */ int a\n           {|RH5107:,|} int b)", DisplayName = "Block comment behind the opening parenthesis")]
    [DataRow("(int a\n           {|RH5107:,|} int b\n           // c\n           )", DisplayName = "Line comment in front of the closing parenthesis")]
    [DataRow("(int a\n           {|RH5107:,|} int b\n#pragma warning disable CS0168\n           )", DisplayName = "Pragma in front of the closing parenthesis")]
    [DataRow("(int a\n           {|RH5107:,|} int /* c */ b)", DisplayName = "Block comment inside a parameter")]
    [DataRow("(int a\n           {|RH5107:,|} int b,\n#if false\n           int x,\n#endif\n           int c)", DisplayName = "Disabled text between two parameters")]
    [DataRow("\n#pragma warning disable CS0168\n        (int a\n         {|RH5107:,|} int b)", DisplayName = "Pragma in front of an opening parenthesis that starts a line")]
    [Requirement("RH5107-004")]
    public async Task VerifyCommentOrDirectiveInEachGapOfTheListWithholdsTheFix(string list)
    {
        await VerifyNoCodeFixIsOffered($"class C\n{{\n    void M{list}\n    {{\n    }}\n}}");
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment behind another comma of the list withholds the fix in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the source is parsed with</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public async Task VerifyDocumentationCommentBehindAnotherCommaWithholdsTheFix(DocumentationMode documentationMode)
    {
        const string testData = """
                                class C
                                {
                                    void W(int a, /** c */ int b
                                           {|RH5107:,|} int c)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData, documentationMode);
    }

    /// <summary>
    /// Verifies the example of RH5107-004 where the fix stays offered: a comment below the closing parenthesis (<c>M</c>) and a
    /// comment on the line of the token in front of the opening parenthesis (<c>N</c>), on lines the fix does not change, stay
    /// where they are, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-004")]
    [Requirement("RH5107-003")]
    public async Task FixIsOfferedForACommentBehindTheClosingParenthesisOrInFrontOfTheOpeningParenthesis(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a
                                           {|RH5107:,|} int b)
                                        // note
                                    {
                                    }

                                    void N /* note */
                                        (int a
                                                       {|RH5107:,|} int b)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b)
                                         // note
                                     {
                                     }

                                     void N /* note */
                                         (int a,
                                          int b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind a closing parenthesis that stands on its own line and would join the last parameter
    /// withholds the fix, under LF and CRLF line endings: a comment that RH5104 reports stands on a line that the fix would
    /// change, so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentBehindAClosingParenthesisThatJoinsTheLastParameterWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a
                                         {|RH5107:,|} int b
                                      ) // note
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment behind the token in front of an opening parenthesis that starts a line leaves the fix offered,
    /// next to the withheld example <c>O</c> of RH5107-004, whose comment stands on a line of its own, under LF and CRLF line
    /// endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5107-004")]
    [Requirement("RH5107-003")]
    public async Task FixIsOfferedForACommentOnTheLineInFrontOfAnOpeningParenthesisThatStartsALine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void O // note
                                        (int a
                                           {|RH5107:,|} int b)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void O // note
                                         (int a,
                                          int b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is withheld when a parameter that spans lines has a tab in front of a line that moves — a later line,
    /// or its first line where the parameter starts that line — and that the diagnostic is still reported, under LF and CRLF line
    /// endings
    /// </summary>
    /// <param name="list">The parameter list behind <c>void M</c>, with the reported comma marked and tabs written as arrows</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("(int a\n           {|RH5107:,|} int b = 1 +\n→→→→→ 2)", "\n", DisplayName = "Later line, LF")]
    [DataRow("(int a\n           {|RH5107:,|} int b = 1 +\n→→→→→ 2)", "\r\n", DisplayName = "Later line, CRLF")]
    [DataRow("(int a\n           {|RH5107:,|}\n→→→int b = 1 +\n                     2)", "\n", DisplayName = "First line, LF")]
    [DataRow("(int a\n           {|RH5107:,|}\n→→→int b = 1 +\n                     2)", "\r\n", DisplayName = "First line, CRLF")]
    [Requirement("SHARED-FIX-015")]
    public async Task FixIsWithheldForATabInFrontOfAMovingLineOfAParameterThatSpansLines(string list, string endOfLine)
    {
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers($"class C\n{{\n    void M{list}\n    {{\n    }}\n}}"), endOfLine));
    }

    /// <summary>
    /// Verifies that the fix, which lays out the parameter list through the formatter, is not offered in a file with a syntax
    /// error, while the diagnostic is still reported, and that it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              class C
                              {
                                  void M(int a
                                         , int b)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that one Fix All application corrects a list with three reported commas, in the document, the project, and the
    /// solution, and that it gives the result of one single fix, under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5107-003")]
    public async Task FixAllCorrectsAListWithThreeReportedCommasInOneIteration(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int a
                                           {|RH5107:,|} int b
                                             {|RH5107:,|} int c
                                         {|RH5107:,|} int d)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a,
                                            int b,
                                            int c,
                                            int d)
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine), static test => test.NumberOfFixAllIterations = 1);

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), await ApplyCodeFixAsync(RemoveMarkup(ConvertEndOfLine(testData, endOfLine))));
    }

    /// <summary>
    /// Verifies that one Fix All application lays out a method's parameter list with two reported commas and the parameter list
    /// of a lambda on the line that the method's fix moves, as the single fixes applied one after another in document order do,
    /// under LF and CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("RH5107-003")]
    public async Task FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int F(Func<int, int, int> f) => 0;

                                    int M(int a
                                            {|#0:,|} int b
                                            {|#1:,|} int c) => F((int x
                                                                    {|#2:,|} int y) => x);
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     int F(Func<int, int, int> f) => 0;

                                     int M(int a,
                                           int b,
                                           int c) => F((int x,
                                                        int y) => x);
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     static test => test.NumberOfFixAllIterations = 1,
                     Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat, 3));

        var source = RemoveMarkup(ConvertEndOfLine(testData, endOfLine));

        source = await ApplyCodeFixAsync(source);
        source = await ApplyCodeFixAsync(source);

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), source);
    }

    /// <summary>
    /// Verifies that a parameter is laid out as formatting lays it out where the target's line starts in column 0 and the
    /// lines of the raw string literal would start left of it, so the literal keeps its value, with the literal indented with
    /// spaces and with tabs, under LF and CRLF
    /// </summary>
    /// <param name="indentation">The whitespace in front of the content and the closing quotes of the raw string literal</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("  ", "\n")]
    [DataRow("  ", "\r\n")]
    [DataRow("\t\t", "\n")]
    [DataRow("\t\t", "\r\n")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("SHARED-FIX-015")]
    public async Task ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue(string indentation, string endOfLine)
    {
        const string source = """"
                              class C {
                              void F(int a
                                            {|RH5107:,|} string b = """
                              →→a
                              →→  b
                              →→""") { } }
                              """";
        const string fixedSource = """"
                                   class C {
                                   void F(int a,
                                          string b = """
                                                     a
                                                       b
                                                     """) { } }
                                   """";

        await VerifyCodeFixWithEndOfLine(source.Replace("→→", indentation), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH5107-004: a <c>/** */</c> comment in front of the opening parenthesis withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    public async Task DelimitedDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N /** note */ (int a
                                                        {|RH5107:,|} int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment behind the name, in front of an opening parenthesis on the next line, withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    public async Task SingleLineDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFix()
    {
        const string testCode = """
                                class C
                                {
                                    void N /// note
                                        (int a
                                         {|RH5107:,|} int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment between the token in front of the opening parenthesis and the parenthesis withholds the fix in every
    /// documentation mode, as a <c>/* */</c> comment does, because the fix would change the line that the comment shares with code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task DelimitedDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFixInEveryDocumentationMode()
    {
        const string testCode = """
                                class C
                                {
                                    void N /** note */ (int a
                                                        {|RH5107:,|} int b)
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies the example of RH5107-004: inside an interpolated string that spans lines, where RH5104 does not report the comment, a
    /// <c>/** */</c> comment in front of the opening parenthesis withholds the fix where documentation comments are parsed, and keeps it where they are
    /// not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-004")]
    public async Task SpecExampleDocumentationCommentInFrontOfTheOpeningParenthesisInsideAnInterpolatedStringFollowsTheDocumentationMode()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string N() => $"""
                                        {F(() =>
                                        {
                                            int L /** note */ (int a
                                                               {|RH5107:,|} int b) => a;

                                            return L(1, 2);
                                        })}
                                        """;
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string N() => $"""
                                         {F(() =>
                                         {
                                             int L /** note */ (int a,
                                                                int b) => a;

                                             return L(1, 2);
                                         })}
                                         """;
                                 }
                                 """";

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(testCode);
        await VerifyCodeFixWhereDocumentationIsNotParsed(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: the parameter list of a lambda in a tuple and in the header of a <c>for</c>
    /// statement stands on one line behind the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5107-003")]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-100")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPutsTheListOfALambdaInATupleAndAForHeaderOnOneLine(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        (Func<int, int, int> f, int b) = ((int a
                                                                           {|RH5107:,|} int c) => a, 3);

                                        for (Func<int, int, int> g = (int a
                                                                      {|RH5107:,|} int c) => a; ; )
                                        {
                                        }
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      void M()
                                      {
                                          (Func<int, int, int> f, int b) = ((int a, int c) => a, 3);

                                          for (Func<int, int, int> g = (int a, int c) => a; ; )
                                          {
                                          }
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the location of a separator of the first parameter list of the document
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="index">Index of the separator</param>
    /// <returns>The location of the separator</returns>
    private static Location GetSeparatorLocation(SyntaxNode root, int index)
    {
        return root.DescendantNodes()
                   .OfType<ParameterListSyntax>()
                   .First()
                   .Parameters
                   .GetSeparator(index)
                   .GetLocation();
    }

    /// <summary>
    /// Gets the location of the first separator of the first parameter list of the first method declaration
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <returns>The location of the first parameter separator</returns>
    private static Location GetFirstSeparatorLocation(SyntaxNode root)
    {
        var parameterList = root.DescendantNodes()
                                .OfType<MethodDeclarationSyntax>()
                                .First()
                                .ParameterList;

        return parameterList.Parameters.GetSeparator(0).GetLocation();
    }

    /// <summary>
    /// Defines the given preprocessor symbol on the test project's parse options
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <param name="symbol">Preprocessor symbol</param>
    /// <returns>The updated solution</returns>
    private static Solution ApplyPreprocessorSymbolToTestProject(Solution solution, ProjectId projectId, string symbol)
    {
        var project = solution.GetProject(projectId);

        if (project?.ParseOptions is CSharpParseOptions parseOptions)
        {
            solution = solution.WithProjectParseOptions(projectId, parseOptions.WithPreprocessorSymbols(symbol));
        }

        return solution;
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(int first
                                               {|#0:,|}int second
                                               {|#1:,|}int third)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(int first,
                                                 int second,
                                                 int third)
                                     {
                                     }
                                 }
                                 """;

        // Verifies that several leading commas in the same parameter list all converge to the same alignment column.
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}