using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for <see cref="RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer"/> and
/// <see cref="RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzerTests : BatchCodeFixTestsBase<RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer, RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies a diagnostic and code fix for a comment using documentation slashes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-001")]
    [Requirement("RH8401-003")]
    [Requirement("RH8401-004")]
    public async Task VerifyDiagnosticAndCodeFixForDocumentationStyleComment()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  {|#0:///|} just a comment
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       // just a comment
                                       internal void TestMethod()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a documentation-style comment is reported in a syntax tree whose documentation mode is parse, as in
    /// the default mode diagnose
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-001")]
    public async Task VerifyDiagnosticWhenDocumentationModeIsParse()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  {|#0:///|} just a comment
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        await Verify(source,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject),
                     Diagnostics(RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a documentation-style comment in a syntax tree whose documentation mode is none is reported and
    /// fixed as in mode parse
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    public async Task VerifyDiagnosticAndCodeFixWhenDocumentationModeIsNone()
    {
        const string source = """
                              namespace TestNamespace;
                              
                              internal class TestClass
                              {
                                  {|#0:///|} just a comment
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       // just a comment
                                       internal void TestMethod()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject),
                     Diagnostics(RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment reporting several diagnostics converges: applying the fix clears every diagnostic
    /// in the comment and the re-analyzed result reports nothing further
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-001")]
    [Requirement("RH8401-003")]
    [Requirement("RH8401-004")]
    public async Task VerifyDiagnosticsAndCodeFixForMultiLineDocumentationStyleComment()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  {|#0:///|} just a comment
                                  {|#1:///|} second line
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       // just a comment
                                       // second line
                                       internal void TestMethod()
                                       {
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     Diagnostics(RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a single application converts every line of a line-feed separated comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-004")]
    public async Task VerifyCodeFixConvertsEveryLineOfLineFeedSeparatedComment()
    {
        var source = BuildTwoLineCommentSource("\n");
        var expected = BuildTwoLineCommentSource("\n").Replace("///", "//");

        var actual = await ApplyCodeFixAsync(source);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a single application converts every line of a carriage-return line-feed separated comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-004")]
    public async Task VerifyCodeFixConvertsEveryLineOfCarriageReturnLineFeedSeparatedComment()
    {
        var source = BuildTwoLineCommentSource("\r\n");
        var expected = BuildTwoLineCommentSource("\r\n").Replace("///", "//");

        var actual = await ApplyCodeFixAsync(source);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a single application converts every line of a comment whose lines are separated by the
    /// Unicode line separator. C# recognizes U+2028 as a line terminator, so both lines are documentation lines
    /// and one application has to convert both — leaving the second line as <c>///</c> would emit a comment that
    /// is half <c>//</c> and half <c>///</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-004")]
    public async Task VerifyCodeFixConvertsEveryLineOfLineSeparatorSeparatedComment()
    {
        var source = BuildTwoLineCommentSource("\u2028");
        var expected = BuildTwoLineCommentSource("\u2028").Replace("///", "//");

        var actual = await ApplyCodeFixAsync(source);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a single application converts every line of a comment whose lines are separated by the
    /// next-line character. C# recognizes U+0085 as a line terminator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-004")]
    public async Task VerifyCodeFixConvertsEveryLineOfNextLineSeparatedComment()
    {
        var source = BuildTwoLineCommentSource("\u0085");
        var expected = BuildTwoLineCommentSource("\u0085").Replace("///", "//");

        var actual = await ApplyCodeFixAsync(source);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a single application converts every line of a carriage-return separated comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-004")]
    public async Task VerifyCodeFixConvertsEveryLineOfCarriageReturnSeparatedComment()
    {
        var source = BuildTwoLineCommentSource("\r");
        var expected = BuildTwoLineCommentSource("\r").Replace("///", "//");

        var actual = await ApplyCodeFixAsync(source);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that the exterior is converted while the content after it is preserved verbatim, including a
    /// second <c>///</c> that is content rather than an exterior
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-004")]
    public async Task VerifyCodeFixPreservesContentAfterTheExterior()
    {
        var source = string.Concat("namespace TestNamespace;\n",
                                   "\n",
                                   "internal class TestClass\n",
                                   "{\n",
                                   "    ///  spaced /// content\n",
                                   "    internal void TestMethod()\n",
                                   "    {\n",
                                   "    }\n",
                                   "}\n");
        var expected = source.Replace("    ///  spaced", "    //  spaced");

        var actual = await ApplyCodeFixAsync(source);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that <c>///</c> comments without XML are reported on each line's slashes wherever they stand: in
    /// front of a declaration, in a method body, behind code, with a character reference, and without any text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-001")]
    [Requirement("RH8401-003")]
    public async Task VerifyCommentsWithoutXmlAreReportedWhereverTheyStand()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:///|} Temporary workaround
                                    {|#1:///|} for the old service
                                    int A;

                                    void M()
                                    {
                                        {|#2:///|} Call it again
                                        M();
                                        int b = 0; {|#3:///|} Behind code
                                    }

                                    {|#4:///|} Tom &amp; Jerry
                                    int D;

                                    {|#5:///|}
                                    int E;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies the specification example: <c>///</c> comments that document a declaration, also behind the code of the
    /// member in front of it, and hold an element, an inline element, or an XML comment are not reported, and neither are
    /// delimited comments and four-slash comments, whether or not they document a declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-002")]
    public async Task VerifyCommentsWithXmlAndOtherCommentFormsDoNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Runs</summary>
                                    void M()
                                    {
                                    }

                                    /// Stops <c>now</c>
                                    void N()
                                    {
                                    }

                                    /// <!-- Note -->
                                    int A;

                                    /** Plain text */
                                    int B;

                                    //// Four slashes
                                    int D; /// <summary>Documents E</summary>
                                    int E;

                                    void O()
                                    {
                                        /** <c>x</c> */
                                        O();
                                        //// <c>x</c>
                                        O();
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix replaces the slashes of every line and keeps a <c>///</c> further along a line as text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-003")]
    [Requirement("RH8401-004")]
    public async Task VerifyFixTurnsTheWholeCommentIntoAnOrdinaryComment()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        {|#0:///|} Temporary workaround
                                        {|#1:///|} see http://example.com///path
                                        M();
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         // Temporary workaround
                                         // see http://example.com///path
                                         M();
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the fix applied to the diagnostic of the comment's second line converts the first line as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-004")]
    public async Task VerifyFixAppliedToTheSecondLineConvertsEveryLine()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        /// Temporary workaround
                                        /// for the old service
                                        M();
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         // Temporary workaround
                                         // for the old service
                                         M();
                                     }
                                 }
                                 """;
        var secondLineSlashes = testData.IndexOf("/// for", StringComparison.Ordinal);

        var actions = await GetCodeFixActionsAsync(testData,
                                                   RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.DiagnosticId,
                                                   root => Location.Create(root.SyntaxTree, new TextSpan(secondLineSlashes, 3)));

        Assert.HasCount(1, actions);

        var operations = await actions[0].GetOperationsAsync(CancellationToken.None);
        var changedSolution = operations.OfType<ApplyChangesOperation>().Single().ChangedSolution;
        var changedText = await changedSolution.Projects.Single().Documents.Single().GetTextAsync(CancellationToken.None);

        Assert.AreEqual(fixedData, changedText.ToString());
    }

    /// <summary>
    /// Verifies the specification example: with a byte order mark in front of the second line's slashes, both lines are
    /// reported and no code fix is offered for either
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-005")]
    public async Task VerifyNoCodeFixForByteOrderMarkInFrontOfSecondLine()
    {
        var source = string.Concat("class C\n",
                                   "{\n",
                                   "    void M()\n",
                                   "    {\n",
                                   "        {|RH8401:///|} first\n",
                                   "        ﻿{|RH8401:///|} second\n",
                                   "    }\n",
                                   "}\n");

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that with a substitute character in front of the second line's slashes, both lines are reported and no
    /// code fix is offered for either
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-005")]
    public async Task VerifyNoCodeFixForSubstituteCharacterInFrontOfSecondLine()
    {
        var source = string.Concat("class C\n",
                                   "{\n",
                                   "    void M()\n",
                                   "    {\n",
                                   "        {|RH8401:///|} first\n",
                                   "        \u001A{|RH8401:///|} second\n",
                                   "    }\n",
                                   "}\n");

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that with a byte order mark in front of the third of four lines, every line is reported and no code fix
    /// is offered for any of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-005")]
    public async Task VerifyNoCodeFixForByteOrderMarkInFrontOfThirdOfFourLines()
    {
        var source = string.Concat("class C\n",
                                   "{\n",
                                   "    void M()\n",
                                   "    {\n",
                                   "        {|RH8401:///|} first\n",
                                   "        {|RH8401:///|} second\n",
                                   "        ﻿{|RH8401:///|} third\n",
                                   "        {|RH8401:///|} fourth\n",
                                   "    }\n",
                                   "}\n");

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that with a byte order mark in front of the second line's slashes in a document whose line breaks are
    /// CRLF, both lines are reported and no code fix is offered for either
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-005")]
    public async Task VerifyNoCodeFixForByteOrderMarkInFrontOfSecondLineWithCarriageReturnLineFeed()
    {
        var source = string.Concat("class C\r\n",
                                   "{\r\n",
                                   "    void M()\r\n",
                                   "    {\r\n",
                                   "        {|RH8401:///|} first\r\n",
                                   "        ﻿{|RH8401:///|} second\r\n",
                                   "    }\r\n",
                                   "}\r\n");

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the specification example with the documentation mode none: the two lines of a comment without XML and a
    /// comment with XML behind code are reported and converted, and one with XML that documents a method is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    public async Task VerifySpecificationExampleWhenDocumentationModeIsNone()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        {|RH8401:///|} workaround
                                        {|RH8401:///|} for the old service
                                        M(); {|RH8401:///|} <c>x</c> behind code
                                    }

                                    /// Stops <c>now</c>
                                    void N()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         // workaround
                                         // for the old service
                                         M(); // <c>x</c> behind code
                                     }

                                     /// Stops <c>now</c>
                                     void N()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that with the documentation mode none, comments without XML are reported wherever they stand, as in mode
    /// parse: in front of a declaration, in a method body, behind code, with a character reference, and without text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    public async Task VerifyCommentsWithoutXmlAreReportedWhereverTheyStandWhenDocumentationModeIsNone()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:///|} Temporary workaround
                                    {|#1:///|} for the old service
                                    int A;

                                    void M()
                                    {
                                        {|#2:///|} Call it again
                                        M();
                                        int b = 0; {|#3:///|} Behind code
                                    }

                                    {|#4:///|} Tom &amp; Jerry
                                    int D;

                                    {|#5:///|}
                                    int E;
                                }
                                """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject),
                     Diagnostics(RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.DiagnosticId, MessageFormat, 6));
    }

    /// <summary>
    /// Verifies that with the documentation mode none, comments that document a declaration and hold XML on any of their
    /// lines, delimited comments, and four-slash comments are not reported, as in mode parse
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    public async Task VerifyCommentsWithXmlAreNotReportedWhenDocumentationModeIsNone()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>
                                    /// Runs the service
                                    /// </summary>
                                    void M()
                                    {
                                    }

                                    /// Stops <c>now</c>
                                    void N()
                                    {
                                    }

                                    /// <!-- Note -->
                                    int A;

                                    /** Plain text */
                                    int B;

                                    //// Four slashes
                                    int D; /// <summary>Documents E</summary>
                                    int E;

                                    void O()
                                    {
                                        /** <c>x</c> */
                                        O();
                                        //// <c>x</c>
                                        O();
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that with the documentation mode none, a comment whose first line stands behind code and whose second
    /// line holds an element is one comment with XML, as in mode parse, and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    public async Task VerifyCommentContinuedBelowCodeWithElementIsNotReportedWhenDocumentationModeIsNone()
    {
        const string testData = """
                                class C
                                {
                                    int A; /// x
                                    /// <c>y</c>
                                    int B;
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that with the documentation mode none, a blank line ends a comment as in mode parse: the plain line above
    /// it is reported, and the line with an element below it is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    public async Task VerifyBlankLineEndsTheCommentWhenDocumentationModeIsNone()
    {
        const string testData = """
                                class C
                                {
                                    {|RH8401:///|} first

                                    /// <c>second</c>
                                    int A;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     // first

                                     /// <c>second</c>
                                     int A;
                                 }
                                 """;

        await Verify(testData, fixedData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that with the documentation mode none, the fix converts every line of a comment in a CRLF document and
    /// keeps its line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    public async Task VerifyCodeFixWithCarriageReturnLineFeedWhenDocumentationModeIsNone()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        {|RH8401:///|} workaround
                                        {|RH8401:///|} for the old service
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         // workaround
                                         // for the old service
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that with the documentation mode none, a comment with a byte order mark in front of its second line's
    /// slashes is reported on both lines and gets no code fix, as in mode parse
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    public async Task VerifyNoCodeFixForByteOrderMarkInFrontOfSecondLineWhenDocumentationModeIsNone()
    {
        var source = string.Concat("class C\n",
                                   "{\n",
                                   "    void M()\n",
                                   "    {\n",
                                   "        {|RH8401:///|} first\n",
                                   "        ﻿{|RH8401:///|} second\n",
                                   "    }\n",
                                   "}\n");

        await VerifyNoCodeFixIsOffered(source, DocumentationMode.None);
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered for a <c>///</c> comment behind code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentBehindCodeIsNotWithheldForItself(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH8401:///|} slashes
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           a++; // slashes
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the fix converts a comment behind code that continues on the next line, one
    /// that holds XML on several lines, and one behind another comment on its line, each with one application
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-004")]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    public async Task VerifyFixCoversCommentsBehindCodeWithXmlAndBehindAnotherComment()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH8401:///|} one
                                           {|RH8401:///|} two
                                      a--;

                                      {|RH8401:///|} <summary>
                                      {|RH8401:///|} Counts <c>a</c>
                                      {|RH8401:///|} </summary>
                                      a++;

                                      /* c */ {|RH8401:///|} three
                                      a--;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           a++; // one
                                                // two
                                           a--;

                                           // <summary>
                                           // Counts <c>a</c>
                                           // </summary>
                                           a++;

                                           /* c */ // three
                                           a--;
                                       }
                                   }
                                   """;

        await VerifyCodeFixOfLongCommentsInEveryDocumentationMode(source, fixedSource, 3);
    }

    /// <summary>
    /// Verifies that the fix converts a comment behind a <c>/* */</c> or a <c>/** */</c> comment on its line, in a
    /// method body and behind the last member, and one that documents a declaration behind a <c>/* */</c> comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-004")]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    public async Task VerifyCommentsBehindAnotherCommentOnTheirLineAreConverted()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      /* c */ {|RH8401:///|} <c>one</c>
                                      M();
                                      /** c */ {|RH8401:///|} two
                                      M();
                                  }

                                  int Y; /* c */ {|RH8401:///|} three
                                  int Z; /** c */
                                  int A; /** c */ {|RH8401:///|} <c>four</c>
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           /* c */ // <c>one</c>
                                           M();
                                           /** c */ // two
                                           M();
                                       }

                                       int Y; /* c */ // three
                                       int Z; /** c */
                                       int A; /** c */ // <c>four</c>
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example: a comment with XML is reported and converted in a method body on its own
    /// line, behind code, and in front of a local function
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    public async Task VerifyCommentsWithXmlInAMethodBodyAreReportedAndFixed()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      {|RH8401:///|} Call it <c>twice</c>
                                      M();
                                      int b = 0; {|RH8401:///|} <c>x</c> behind code

                                      {|RH8401:///|} <summary>Local</summary>
                                      void L()
                                      {
                                      }

                                      L();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           // Call it <c>twice</c>
                                           M();
                                           int b = 0; // <c>x</c> behind code

                                           // <summary>Local</summary>
                                           void L()
                                           {
                                           }

                                           L();
                                       }
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a comment with XML in front of a declaration still documents it when its XML is malformed, so it is not
    /// reported, also next to a well-formed comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-025")]
    [Requirement("RH8401-002")]
    [Requirement("RH8401-006")]
    public async Task VerifyMalformedCommentsWithXmlInFrontOfADeclarationAreNotReported()
    {
        const string source = """
                              /// <summary>a & b</summary>
                              class C
                              {
                                  /// <summary>a & b</summary>
                                  void M()
                                  {
                                  }

                                  /// <summary>
                                  /// Without an end tag
                                  void N()
                                  {
                                  }

                                  /// <summary>Well-formed</summary>

                                  /// <remarks>a & b</remarks>
                                  int A;
                              }
                              """;

        await VerifyNoDiagnosticInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that a comment without XML nodes in front of a declaration is reported and converted when its text is
    /// malformed XML, like a well-formed one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-025")]
    [Requirement("RH8401-001")]
    [Requirement("RH8401-006")]
    public async Task VerifyMalformedCommentWithoutXmlInFrontOfADeclarationIsReportedAndFixed()
    {
        const string source = """
                              class C
                              {
                                  {|RH8401:///|} a & b
                                  void M()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       // a & b
                                       void M()
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a comment with malformed XML in a method body documents nothing, so it is reported and converted on
    /// its own line, behind code, and in front of a local function
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-025")]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    public async Task VerifyMalformedCommentsWithXmlInAMethodBodyAreReportedAndFixed()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>a & b</summary>
                                  void M()
                                  {
                                      {|RH8401:///|} <summary>a & b</summary>
                                      M();
                                      int b = 0; {|RH8401:///|} <c>Without an end tag

                                      {|RH8401:///|} <summary>a & b</summary>
                                      void L()
                                      {
                                      }

                                      L();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>a & b</summary>
                                       void M()
                                       {
                                           // <summary>a & b</summary>
                                           M();
                                           int b = 0; // <c>Without an end tag

                                           // <summary>a & b</summary>
                                           void L()
                                           {
                                           }

                                           L();
                                       }
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example: a comment with XML is reported and converted behind an attribute list,
    /// detached from the documentation by a remark, in front of an accessor and of a parameter, and behind the last
    /// member, and the comments that document <c>N</c> and <c>_b</c> stay
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-002")]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    public async Task VerifyMisplacedDocumentationIsReportedAndFixed()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  [Obsolete]
                                  {|RH8401:///|} <summary>Behind the attribute list</summary>
                                  void M()
                                  {
                                  }

                                  {|RH8401:///|} <summary>Old</summary>
                                  // Reworded
                                  /// <summary>New</summary>
                                  void N()
                                  {
                                  }

                                  int P
                                  {
                                      {|RH8401:///|} <summary>Value</summary>
                                      get;
                                  }

                                  void Q({|RH8401:///|} <c>a</c>
                                         int a)
                                  {
                                  }

                                  int _a; /// <summary>Documents _b</summary>
                                  int _b;

                                  {|RH8401:///|} <remarks>Behind the last member</remarks>
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       [Obsolete]
                                       // <summary>Behind the attribute list</summary>
                                       void M()
                                       {
                                       }

                                       // <summary>Old</summary>
                                       // Reworded
                                       /// <summary>New</summary>
                                       void N()
                                       {
                                       }

                                       int P
                                       {
                                           // <summary>Value</summary>
                                           get;
                                       }

                                       void Q(// <c>a</c>
                                              int a)
                                       {
                                       }

                                       int _a; /// <summary>Documents _b</summary>
                                       int _b;

                                       // <remarks>Behind the last member</remarks>
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a comment with XML that a preprocessor directive detaches from the later documentation comment of
    /// the same declaration is reported and converted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    public async Task VerifyCommentDetachedByADirectiveIsReportedAndFixed()
    {
        const string source = """
                              class C
                              {
                                  {|RH8401:///|} <summary>Old</summary>
                              #pragma warning disable CS0169
                                  /// <summary>New</summary>
                                  int A;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       // <summary>Old</summary>
                                   #pragma warning disable CS0169
                                       /// <summary>New</summary>
                                       int A;
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a comment with XML between two attribute lists, between the attribute lists and the modifiers, and
    /// between two modifiers is reported and converted, and one in front of the first attribute list, which documents
    /// the declaration, is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-002")]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    public async Task VerifyCommentsInsideTheHeadOfADeclarationAreReportedAndFixed()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  /// <summary>In front</summary>
                                  [Obsolete]
                                  {|RH8401:///|} <c>Between the lists</c>
                                  [CLSCompliant(false)]
                                  {|RH8401:///|} <c>Behind the lists</c>
                                  public
                                  {|RH8401:///|} <c>Between the modifiers</c>
                                  static void M()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       /// <summary>In front</summary>
                                       [Obsolete]
                                       // <c>Between the lists</c>
                                       [CLSCompliant(false)]
                                       // <c>Behind the lists</c>
                                       public
                                       // <c>Between the modifiers</c>
                                       static void M()
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment with XML is not reported in any position in and in front of the
    /// head of a declaration, whether or not it documents the declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-002")]
    [Requirement("RH8401-006")]
    public async Task VerifyDelimitedCommentsInsideTheHeadOfADeclarationAreNotReported()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  /** <summary>In front</summary> */
                                  [Obsolete]
                                  /** <c>Between the lists</c> */
                                  [CLSCompliant(false)]
                                  /** <c>Behind the lists</c> */
                                  public
                                  /** <c>Between the modifiers</c> */
                                  static void M()
                                  {
                                  }
                              }
                              """;

        await VerifyNoDiagnosticInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that a comment with XML is reported and converted at the start of the file in front of a using
    /// directive, in front of an assembly attribute, and in front of a namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    public async Task VerifyCommentsWithXmlAtTheStartOfTheFileAreReportedAndFixed()
    {
        const string source = """
                              {|RH8401:///|} <c>File</c>
                              using System;

                              {|RH8401:///|} <c>Assembly</c>
                              [assembly: CLSCompliant(false)]

                              {|RH8401:///|} <c>Namespace</c>
                              namespace N
                              {
                                  /// <summary>Class</summary>
                                  class C
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   // <c>File</c>
                                   using System;

                                   // <c>Assembly</c>
                                   [assembly: CLSCompliant(false)]

                                   // <c>Namespace</c>
                                   namespace N
                                   {
                                       /// <summary>Class</summary>
                                       class C
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a comment with XML is reported and converted in front of a type parameter, a constraint clause, a
    /// <c>case</c> label, and the statement of a switch section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    public async Task VerifyCommentsWithXmlInTypeParametersAndSwitchSectionsAreReportedAndFixed()
    {
        const string source = """
                              class C<
                                  {|RH8401:///|} <c>Type parameter</c>
                                  T>
                                  {|RH8401:///|} <c>Constraint</c>
                                  where T : class
                              {
                                  void M(int a)
                                  {
                                      switch (a)
                                      {
                                          {|RH8401:///|} <c>Label</c>
                                          case 1:
                                              {|RH8401:///|} <c>Statement</c>
                                              break;
                                      }
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C<
                                       // <c>Type parameter</c>
                                       T>
                                       // <c>Constraint</c>
                                       where T : class
                                   {
                                       void M(int a)
                                       {
                                           switch (a)
                                           {
                                               // <c>Label</c>
                                               case 1:
                                                   // <c>Statement</c>
                                                   break;
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a comment with XML is reported and converted at the end of a method, an enum, a type, a namespace,
    /// and a file that ends without a line break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    public async Task VerifyCommentsWithXmlInFrontOfAClosingBraceAreReportedAndFixed()
    {
        const string source = """
                              namespace N
                              {
                                  class C
                                  {
                                      void M()
                                      {
                                          {|RH8401:///|} <c>Method</c>
                                      }

                                      {|RH8401:///|} <c>Type</c>
                                  }

                                  enum E
                                  {
                                      A
                                      {|RH8401:///|} <c>Enum</c>
                                  }

                                  {|RH8401:///|} <c>Namespace</c>
                              }
                              {|RH8401:///|} <c>File</c>
                              """;

        const string fixedSource = """
                                   namespace N
                                   {
                                       class C
                                       {
                                           void M()
                                           {
                                               // <c>Method</c>
                                           }

                                           // <c>Type</c>
                                       }

                                       enum E
                                       {
                                           A
                                           // <c>Enum</c>
                                       }

                                       // <c>Namespace</c>
                                   }
                                   // <c>File</c>
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a comment with XML that documents a delegate, a constructor, a finalizer, a property, an indexer,
    /// an event, an operator, a conversion operator, or an enum member, also behind the enum member in front of it, is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-002")]
    [Requirement("RH8401-006")]
    public async Task VerifyCommentsWithXmlThatDocumentEveryKindOfMemberAreNotReported()
    {
        const string source = """
                              /// <summary>Delegate</summary>
                              delegate void D();

                              /// <summary>Class</summary>
                              class C
                              {
                                  /// <summary>Constructor</summary>
                                  C()
                                  {
                                  }

                                  /// <summary>Finalizer</summary>
                                  ~C()
                                  {
                                  }

                                  /// <summary>Property</summary>
                                  int P { get; }

                                  /// <summary>Indexer</summary>
                                  int this[int a] => a;

                                  /// <summary>Event field</summary>
                                  event D E;

                                  /// <summary>Event</summary>
                                  event D F
                                  {
                                      add
                                      {
                                      }
                                      remove
                                      {
                                      }
                                  }

                                  /// <summary>Operator</summary>
                                  public static C operator +(C a, C b) => a;

                                  /// <summary>Conversion</summary>
                                  public static implicit operator int(C a) => 0;
                              }

                              /// <summary>Enum</summary>
                              enum Color
                              {
                                  /// <summary>Red</summary>
                                  Red,
                                  Green, /// <summary>Blue</summary>
                                  Blue
                              }
                              """;

        await VerifyNoDiagnosticInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that a comment with XML that documents an extension block or a member of one is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-002")]
    [Requirement("RH8401-006")]
    public async Task VerifyCommentsWithXmlThatDocumentAnExtensionBlockAreNotReported()
    {
        const string source = """
                              static class C
                              {
                                  /// <summary>Block</summary>
                                  extension(string value)
                                  {
                                      /// <summary>Method</summary>
                                      public void M()
                                      {
                                      }
                                  }
                              }
                              """;

        await VerifyNoDiagnosticInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that every line of a comment whose <c>cref</c>, attribute value, CDATA section, XML comment, processing
    /// instruction, or unclosed element spans its lines is reported, and that one application converts the whole
    /// comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-003")]
    [Requirement("RH8401-004")]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    public async Task VerifyEveryLineOfACommentWithXmlOverSeveralLinesIsReportedAndFixed()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      {|RH8401:///|} <see cref="A
                                      {|RH8401:///|} B"/>
                                      M();

                                      {|RH8401:///|} <a b="c
                                      {|RH8401:///|} d"/>
                                      M();

                                      {|RH8401:///|} <![CDATA[ one
                                      {|RH8401:///|} two ]]>
                                      M();

                                      {|RH8401:///|} <!-- one
                                      {|RH8401:///|} two -->
                                      M();

                                      {|RH8401:///|} <?one
                                      {|RH8401:///|} two?>
                                      M();

                                      {|RH8401:///|} <summary>
                                      {|RH8401:///|} Unclosed
                                      M();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           // <see cref="A
                                           // B"/>
                                           M();

                                           // <a b="c
                                           // d"/>
                                           M();

                                           // <![CDATA[ one
                                           // two ]]>
                                           M();

                                           // <!-- one
                                           // two -->
                                           M();

                                           // <?one
                                           // two?>
                                           M();

                                           // <summary>
                                           // Unclosed
                                           M();
                                       }
                                   }
                                   """;

        await VerifyCodeFixOfLongCommentsInEveryDocumentationMode(source, fixedSource, 6);
    }

    /// <summary>
    /// Verifies that three slashes behind a preprocessor directive, which are part of the directive and no comment of
    /// their own, are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifySlashesBehindADirectiveAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  #region /// <c>x</c>

                                  int A;

                                  #endregion /// <c>x</c>

                              #if true /// <c>x</c>
                                  int B;
                              #endif /// <c>x</c>
                              }
                              """;

        await VerifyNoDiagnosticInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that a comment with XML is reported and converted in front of a top-level statement and a top-level
    /// local function, and one that documents a type behind them is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-002")]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    public async Task VerifyCommentsWithXmlInFrontOfTopLevelStatementsAreReportedAndFixed()
    {
        const string source = """
                              {|RH8401:///|} <c>Statement</c>
                              L();

                              {|RH8401:///|} <c>Local function</c>
                              void L()
                              {
                              }

                              /// <summary>Class</summary>
                              class C
                              {
                              }
                              """;

        const string fixedSource = """
                                   // <c>Statement</c>
                                   L();

                                   // <c>Local function</c>
                                   void L()
                                   {
                                   }

                                   /// <summary>Class</summary>
                                   class C
                                   {
                                   }
                                   """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            foreach (var documentationMode in new[] { DocumentationMode.Parse, DocumentationMode.None })
            {
                await Verify(ConvertEndOfLine(source, endOfLine),
                             ConvertEndOfLine(fixedSource, endOfLine),
                             test =>
                             {
                                 test.TestState.OutputKind = OutputKind.ConsoleApplication;
                                 test.NumberOfFixAllIterations = 1;
                                 test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                          projectId,
                                                                                                                          documentationMode));
                             });
            }
        }
    }

    /// <summary>
    /// Verifies the specification example: a remark behind the documentation of its declaration is reported and gets no
    /// code fix, whether or not further documentation follows it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-008")]
    public async Task VerifyNoCodeFixForARemarkBehindTheDocumentationOfItsDeclaration()
    {
        const string source = """
                              class C
                              {
                                  /// <summary>First</summary>

                                  {|RH8401:///|} Remark

                                  /// <remarks>Second</remarks>
                                  int A;

                                  /** First */

                                  {|RH8401:///|} Remark

                                  /** Second */
                                  int B;

                                  /// <summary>First</summary>

                                  {|RH8401:///|} Remark
                                  int D;

                                  /// <summary>First</summary>

                                  {|RH8401:///|} One

                                  {|RH8401:///|} Two
                                  int E;
                              }
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies the specification example: a remark that documents its declaration behind a detached delimited comment
    /// is reported and gets no code fix, whether an ordinary comment or a directive detaches the comment, also with
    /// several remarks and with the detached comment behind code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-008")]
    public async Task VerifyNoCodeFixWhereADetachedCommentWouldDocumentTheDeclarationAgain()
    {
        const string source = """
                              class C
                              {
                                  /** <summary>Old</summary> */
                                  // Reworded
                                  {|RH8401:///|} New
                                  int A;

                                  /** <summary>Old</summary> */
                              #pragma warning disable CS0169
                                  {|RH8401:///|} New
                                  int B;

                                  /** <summary>Old</summary> */
                                  // Reworded
                                  {|RH8401:///|} New one

                                  {|RH8401:///|} New two
                                  int D; /** <summary>Old</summary> */
                                  // Reworded
                                  {|RH8401:///|} New
                                  int E;
                              }
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that a remark that documents its declaration gets no code fix when the documentation in front of it
    /// stands behind the code of the member in front, as a <c>///</c> comment or as a delimited comment on the line of
    /// the remark
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-008")]
    public async Task VerifyNoCodeFixForARemarkBehindDocumentationOnTheLineOfTheCodeInFront()
    {
        const string source = """
                              class C
                              {
                                  int Y; /// <summary>First</summary>

                                  {|RH8401:///|} Remark

                                  /** Second */
                                  int A; /** Old */ {|RH8401:///|} Remark
                                  int B;
                              }
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that no line of a remark over several lines gets a code fix behind documentation that holds no element
    /// but an XML comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-008")]
    public async Task VerifyNoCodeFixForAnyLineOfARemarkOverSeveralLines()
    {
        const string source = """
                              class C
                              {
                                  /// <!-- Note -->

                                  {|RH8401:///|} Remark
                                  {|RH8401:///|} on two lines
                                  int A;
                              }
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that a remark behind both a detached delimited comment and the documentation of its declaration gets no
    /// code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-008")]
    public async Task VerifyNoCodeFixForARemarkBehindDetachedAndCurrentDocumentation()
    {
        const string source = """
                              class C
                              {
                                  /** <summary>Old</summary> */
                                  // Reworded
                                  /// <summary>New</summary>

                                  {|RH8401:///|} Remark
                                  int A;
                              }
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that a remark that documents the first declaration of a file gets no code fix behind a delimited
    /// documentation comment at the start of the file, where no code stands in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-008")]
    public async Task VerifyNoCodeFixForARemarkBehindADelimitedCommentAtTheStartOfTheFile()
    {
        const string source = """
                              /** Header */

                              {|RH8401:///|} Remark
                              class C
                              {
                              }
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered for remarks in front of the documentation, for one behind
    /// an ordinary comment, and for one that documents nothing behind a detached delimited comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-008")]
    public async Task VerifyFixIsOfferedWhereItLeavesTheDocumentationAsItIs()
    {
        const string source = """
                              class C
                              {
                                  {|RH8401:///|} Remark

                                  {|RH8401:///|} Another remark

                                  /// <summary>Second</summary>
                                  int A;

                                  // Note
                                  {|RH8401:///|} Remark
                                  int B;

                                  /** <summary>Old</summary> */
                                  {|RH8401:///|} Remark
                                  // Reworded
                                  /// <summary>New</summary>
                                  int D;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       // Remark

                                       // Another remark

                                       /// <summary>Second</summary>
                                       int A;

                                       // Note
                                       // Remark
                                       int B;

                                       /** <summary>Old</summary> */
                                       // Remark
                                       // Reworded
                                       /// <summary>New</summary>
                                       int D;
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the fix is offered for a remark that documents its declaration behind a <c>/* */</c> comment, a
    /// comment that starts with <c>/***</c> or with four slashes, and a detached <c>///</c> comment without XML
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-008")]
    public async Task VerifyFixIsOfferedBehindCommentsThatHoldNoDocumentation()
    {
        const string source = """
                              class C
                              {
                                  /* <summary>Note</summary> */
                                  {|RH8401:///|} Remark
                                  int A;

                                  /*** <summary>Banner</summary> ***/
                                  {|RH8401:///|} Remark
                                  int B;

                                  //// <summary>Commented out</summary>
                                  {|RH8401:///|} Remark
                                  int D;

                                  {|RH8401:///|} Old
                                  // Reworded
                                  {|RH8401:///|} New
                                  int E;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       /* <summary>Note</summary> */
                                       // Remark
                                       int A;

                                       /*** <summary>Banner</summary> ***/
                                       // Remark
                                       int B;

                                       //// <summary>Commented out</summary>
                                       // Remark
                                       int D;

                                       // Old
                                       // Reworded
                                       // New
                                       int E;
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that documentation in front of the last code ahead of the declaration, that of the member in front of
    /// it and that of the enclosing type, does not withhold the fix, also for a remark on the line of that code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-008")]
    public async Task VerifyFixIsOfferedWhereDocumentationStandsInFrontOfEarlierCode()
    {
        const string source = """
                              /// <summary>Class</summary>
                              class C
                              {
                                  {|RH8401:///|} Remark
                                  int A;

                                  /** <summary>B</summary> */
                                  int B; {|RH8401:///|} Remark
                                  int D;
                              }
                              """;

        const string fixedSource = """
                                   /// <summary>Class</summary>
                                   class C
                                   {
                                       // Remark
                                       int A;

                                       /** <summary>B</summary> */
                                       int B; // Remark
                                       int D;
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the fix is offered for a detached comment with XML and for a detached remark behind it, both in
    /// front of the documentation of the declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-008")]
    [Requirement("RH8401-007")]
    public async Task VerifyFixIsOfferedForARemarkThatDocumentsNothingBetweenDocumentationComments()
    {
        const string source = """
                              class C
                              {
                                  {|RH8401:///|} <summary>Old</summary>
                                  // Reworded
                                  {|RH8401:///|} Remark
                                  // Reworded again
                                  /// <summary>New</summary>
                                  int A;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       // <summary>Old</summary>
                                       // Reworded
                                       // Remark
                                       // Reworded again
                                       /// <summary>New</summary>
                                       int A;
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example: a detached comment with XML and the remark behind it are both reported, only
    /// the fix of the detached comment is offered at first, and the fix of the remark is offered on its result
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-007")]
    [Requirement("RH8401-008")]
    public async Task VerifyFixOfADetachedCommentWithXmlIsOfferedBeforeTheOneBehindIt()
    {
        const string source = """
                              class C
                              {
                                  {|RH8401:///|} <summary>Old</summary>
                                  // Reworded
                                  {|RH8401:///|} New
                                  int A;
                              }
                              """;

        const string firstResult = """
                                   class C
                                   {
                                       // <summary>Old</summary>
                                       // Reworded
                                       {|RH8401:///|} New
                                       int A;
                                   }
                                   """;

        const string secondResult = """
                                    class C
                                    {
                                        // <summary>Old</summary>
                                        // Reworded
                                        // New
                                        int A;
                                    }
                                    """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyEachFixAllApplicationWithEndOfLine([source, firstResult, secondResult], endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a Fix All converts the remark whose fix is offered and leaves a withheld one in the same document
    /// as it is and reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-008")]
    public async Task VerifyFixAllLeavesAWithheldRemarkAsItIs()
    {
        const string source = """
                              class C
                              {
                                  {|RH8401:///|} Offered
                                  int A;

                                  /** <summary>First</summary> */

                                  {|RH8401:///|} Withheld

                                  /// <remarks>Second</remarks>
                                  int B;
                              }
                              """;

        const string firstResult = """
                                   class C
                                   {
                                       // Offered
                                       int A;

                                       /** <summary>First</summary> */

                                       {|RH8401:///|} Withheld

                                       /// <remarks>Second</remarks>
                                       int B;
                                   }
                                   """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyEachFixAllApplicationWithEndOfLine([source, firstResult], endOfLine);
        }
    }

    /// <summary>
    /// Verifies the specification example: comments with XML in a document with conditional directives, in front of a
    /// branch with more documentation, with the declaration, or behind the last member, behind a branch with an
    /// attribute list, and behind code, get no code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    [Requirement("RH8401-009")]
    public async Task VerifyNoCodeFixForCommentsWithXmlThatCouldDocumentADeclarationInAnotherBuild()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  {|RH8401:///|} <summary>Documents A when X is defined</summary>
                              #if !X
                                  /// <remarks>Documents A when X is not defined</remarks>
                              #endif
                                  int A;

                                  {|RH8401:///|} <summary>Documents B when X is defined</summary>
                              #if X
                                  int B;
                              #endif

                                  /// <summary>Documents D</summary>
                                  int D;

                              #if !X
                                  [Obsolete]
                              #endif
                                  {|RH8401:///|} <summary>Documents M when X is defined</summary>
                                  void M()
                                  {
                                      M();
                                      M(); {|RH8401:///|} Calls <c>M</c>
                                      M();
                                  }

                                  {|RH8401:///|} <summary>Documents F when X is defined</summary>
                              #if X
                                  int F;
                              #endif
                              }
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies the specification example: a comment with XML in front of a local gets no code fix where the branches
    /// hold the braces around the statements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    [Requirement("RH8401-009")]
    public async Task VerifyNoCodeFixForACommentWithXmlBetweenBracesThatBranchesHold()
    {
        const string source = """
                              class C
                              {
                              #if !X
                                  void M()
                                  {
                              #endif
                                      int a;

                                      {|RH8401:///|} <summary>Documents b when X is defined</summary>
                                      int b;
                              #if !X
                                  }
                              #endif
                              }
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that a comment with XML gets no code fix in a build that defines the symbol, where the active branch
    /// holds the later documentation comment and the comment documents the declaration without the symbol
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    [Requirement("RH8401-009")]
    public async Task VerifyNoCodeFixForACommentWithXmlInFrontOfAnActiveBranchWithMoreDocumentation()
    {
        const string source = """
                              public class Shared
                              {
                                  {|RH8401:///|} <summary>Shared</summary>
                              #if X
                                  /// <remarks>Only in X</remarks>
                              #endif
                                  public int A;
                              }
                              """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            foreach (var documentationMode in new[] { DocumentationMode.Parse, DocumentationMode.Diagnose, DocumentationMode.None })
            {
                await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), documentationMode, "X");
            }
        }
    }

    /// <summary>
    /// Verifies that a comment with XML gets no code fix where the only conditional directives stand behind the last
    /// code of the document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    [Requirement("RH8401-009")]
    public async Task VerifyNoCodeFixForACommentWithXmlInFrontOfTheOnlyConditionalDirective()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      {|RH8401:///|} Call it <c>twice</c>
                                      M();
                                  }
                              }
                              #if X
                              #endif
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that a comment with XML gets no code fix where the only conditional directives stand in front of the
    /// first code of the document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    [Requirement("RH8401-009")]
    public async Task VerifyNoCodeFixForACommentWithXmlBehindTheOnlyConditionalDirective()
    {
        const string source = """
                              #if X
                              #endif
                              class C
                              {
                                  void M()
                                  {
                                      M(); {|RH8401:///|} Call it <c>twice</c>
                                      M();
                                  }
                              }
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies the specification example: remarks next to a conditional directive get no code fix, where another build
    /// could read an earlier documentation comment differently and in a method body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-009")]
    public async Task VerifyNoCodeFixForRemarksNextToAConditionalDirective()
    {
        const string source = """
                              using System;

                              class C
                              {
                              #if X
                                  /** <summary>Old</summary> */
                              #endif
                                  {|RH8401:///|} Remark
                                  int A;

                                  /// <summary>Old</summary>
                              #if !X
                                  [Obsolete]
                              #endif
                                  {|RH8401:///|} Remark
                                  int B;

                                  /** <summary>Old</summary> */
                                  // Reworded
                                  {|RH8401:///|} Remark
                              #if !X
                                  /// <summary>New</summary>
                              #endif
                                  int D;

                                  void M()
                                  {
                              #if X
                                      M();
                              #endif
                                      {|RH8401:///|} Call it again
                                      M(); {|RH8401:///|} Behind code
                              #if X
                                      M();
                              #endif
                                  }
                              }
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that a remark gets no code fix next to an <c>#if</c>, an <c>#endif</c>, an <c>#elif</c>, and an
    /// <c>#else</c>, inside and outside the branch, on every line of the remark, and behind the last code of the
    /// document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-009")]
    public async Task VerifyNoCodeFixForRemarksNextToEveryKindOfConditionalDirective()
    {
        const string source = """
                              class C
                              {
                                  {|RH8401:///|} Next to the if
                              #if !X
                                  int A;
                              #endif
                                  {|RH8401:///|} Next to the endif
                                  {|RH8401:///|} on two lines
                                  int B;

                              #if !X
                                  int D;
                                  {|RH8401:///|} In front of the elif
                              #elif Y
                                  int E;
                              #endif
                                  int F;

                              #if !X
                                  int G; {|RH8401:///|} In front of the else
                              #else
                                  int H;
                              #endif
                                  int I;

                              #if X
                                  int J;
                              #else
                                  {|RH8401:///|} Behind the else
                                  int L;
                              #endif
                              }

                              {|RH8401:///|} Behind the last code
                              #if X
                              #endif
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies the specification example: remarks that document nothing get no code fix behind a <c>/** */</c>
    /// comment, where the conditional directives of the document stand elsewhere
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-009")]
    public async Task VerifyNoCodeFixForRemarksThatDocumentNothingBehindADelimitedComment()
    {
        const string source = """
                              class C
                              {
                              #if X
                                  int _x;
                              #endif
                                  int _y;

                                  /** <summary>Old</summary> */
                                  {|RH8401:///|} Remark
                                  // Reworded
                                  /// <summary>New</summary>
                                  int A;

                                  void M()
                                  {
                                      /** Note */
                                      {|RH8401:///|} Call it again
                                      M();
                                  }
                              }
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that remarks that document nothing get no code fix behind a <c>///</c> comment with XML, detached or in
    /// a method body, where the conditional directives of the document stand elsewhere
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    [Requirement("RH8401-009")]
    public async Task VerifyNoCodeFixForRemarksThatDocumentNothingBehindACommentWithXml()
    {
        const string source = """
                              class C
                              {
                              #if X
                                  int _x;
                              #endif
                                  int _y;

                                  {|RH8401:///|} <summary>Old</summary>
                                  // Reworded
                                  {|RH8401:///|} Remark
                                  // Reworded again
                                  /// <summary>New</summary>
                                  int A;

                                  void M()
                                  {
                                      {|RH8401:///|} Call it <c>twice</c>

                                      {|RH8401:///|} Call it again
                                      M();
                                  }
                              }
                              """;

        await VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered for remarks that code separates from every conditional
    /// directive and that stand behind no documentation comment with XML and no <c>/** */</c> comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-009")]
    public async Task VerifyFixIsOfferedForRemarksThatCodeSeparatesFromConditionalDirectives()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                              #if X
                                      M();
                              #endif
                                      M();

                                      {|RH8401:///|} Call it again
                                      M(); {|RH8401:///|} Behind code
                                  }

                                  {|RH8401:///|} Remark
                                  int A;

                                  // Note
                                  {|RH8401:///|} One

                                  {|RH8401:///|} Two
                                  // Reworded
                                  /// <summary>Documents B</summary>
                                  int B;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                   #if X
                                           M();
                                   #endif
                                           M();

                                           // Call it again
                                           M(); // Behind code
                                       }

                                       // Remark
                                       int A;

                                       // Note
                                       // One

                                       // Two
                                       // Reworded
                                       /// <summary>Documents B</summary>
                                       int B;
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the fix is offered for a remark behind the code that follows a conditional directive and for one
    /// between two statements inside a branch, where one statement stands between the remark and each directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-009")]
    public async Task VerifyFixIsOfferedWhereASingleStatementSeparatesTheRemarkFromTheDirective()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                              #if X
                                      M();
                              #endif
                                      M(); {|RH8401:///|} Behind code
                                      M();
                              #if !X
                                      M();
                                      {|RH8401:///|} Inside the branch
                                      M();
                              #endif
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                   #if X
                                           M();
                                   #endif
                                           M(); // Behind code
                                           M();
                                   #if !X
                                           M();
                                           // Inside the branch
                                           M();
                                   #endif
                                       }
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that comments that hold no documentation, and documentation in front of earlier code, do not withhold
    /// the fix in a document whose conditional directives stand elsewhere
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-009")]
    public async Task VerifyFixIsOfferedBehindCommentsWithoutDocumentationInADocumentWithAConditionalDirective()
    {
        const string source = """
                              class C
                              {
                              #if X
                                  int _x;
                              #endif
                                  int _y;

                                  /* <summary>Note</summary> */
                                  {|RH8401:///|} Remark
                                  int A;

                                  /*** <summary>Banner</summary> ***/
                                  {|RH8401:///|} Remark
                                  int B;

                                  //// <summary>Commented out</summary>
                                  {|RH8401:///|} Remark
                                  int D;

                                  /** <summary>E</summary> */
                                  int E; {|RH8401:///|} Remark
                                  int F;

                                  {|RH8401:///|} Remark

                                  /** <summary>G</summary> */
                                  int G;
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                   #if X
                                       int _x;
                                   #endif
                                       int _y;

                                       /* <summary>Note</summary> */
                                       // Remark
                                       int A;

                                       /*** <summary>Banner</summary> ***/
                                       // Remark
                                       int B;

                                       //// <summary>Commented out</summary>
                                       // Remark
                                       int D;

                                       /** <summary>E</summary> */
                                       int E; // Remark
                                       int F;

                                       // Remark

                                       /** <summary>G</summary> */
                                       int G;
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered for a comment with XML in a document that holds only
    /// <c>#region</c> and <c>#pragma</c> directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    [Requirement("RH8401-009")]
    public async Task VerifyFixIsOfferedForACommentWithXmlInADocumentWithOtherDirectives()
    {
        const string source = """
                              class C
                              {
                                  #region Fields

                                  {|RH8401:///|} <summary>Old</summary>
                              #pragma warning disable CS0169
                                  /// <summary>New</summary>
                                  int A;

                                  #endregion
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       #region Fields

                                       // <summary>Old</summary>
                                   #pragma warning disable CS0169
                                       /// <summary>New</summary>
                                       int A;

                                       #endregion
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the text of a conditional directive inside a comment and inside a string, which is no directive,
    /// does not withhold the fix of a comment with XML or of a remark next to it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    [Requirement("RH8401-009")]
    public async Task VerifyFixIsOfferedWhereTextOnlyLooksLikeAConditionalDirective()
    {
        const string source = """
                              class C
                              {
                                  /*
                              #if X
                              #endif
                                  */
                                  {|RH8401:///|} Remark
                                  int A;

                                  string B = @"
                              #if X
                              #endif
                              ";

                                  void M()
                                  {
                                      {|RH8401:///|} Call it <c>twice</c>
                                      M();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       /*
                                   #if X
                                   #endif
                                       */
                                       // Remark
                                       int A;

                                       string B = @"
                                   #if X
                                   #endif
                                   ";

                                       void M()
                                       {
                                           // Call it <c>twice</c>
                                           M();
                                       }
                                   }
                                   """;

        await VerifyCodeFixInEveryDocumentationMode(source, fixedSource);
    }

    /// <summary>
    /// Verifies that single fixes and one Fix All application convert the remarks whose fix is offered and leave the
    /// comments withheld in the same document with conditional directives as they are and reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8401-006")]
    [Requirement("RH8401-007")]
    [Requirement("RH8401-009")]
    public async Task VerifyFixAllLeavesCommentsWithheldForAConditionalDirectiveAsTheyAre()
    {
        const string source = """
                              class C
                              {
                                  {|RH8401:///|} <summary>Withheld for its XML</summary>
                              #if X
                                  int _x;
                              #endif
                                  /// <remarks>Documents the next field</remarks>
                                  int _y;

                                  {|RH8401:///|} Offered
                                  int A;

                                  /** <summary>Old</summary> */
                                  {|RH8401:///|} Withheld for the comment in front of it
                                  // Reworded
                                  /// <summary>New</summary>
                                  int B;

                                  {|RH8401:///|} Withheld for the directive
                              #if X
                                  int _z;
                              #endif
                                  int D;

                                  void M()
                                  {
                                      {|RH8401:///|} Offered too
                                      M();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       {|RH8401:///|} <summary>Withheld for its XML</summary>
                                   #if X
                                       int _x;
                                   #endif
                                       /// <remarks>Documents the next field</remarks>
                                       int _y;

                                       // Offered
                                       int A;

                                       /** <summary>Old</summary> */
                                       {|RH8401:///|} Withheld for the comment in front of it
                                       // Reworded
                                       /// <summary>New</summary>
                                       int B;

                                       {|RH8401:///|} Withheld for the directive
                                   #if X
                                       int _z;
                                   #endif
                                       int D;

                                       void M()
                                       {
                                           // Offered too
                                           M();
                                       }
                                   }
                                   """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            foreach (var documentationMode in new[] { DocumentationMode.Parse, DocumentationMode.None })
            {
                await Verify(ConvertEndOfLine(source, endOfLine),
                             ConvertEndOfLine(fixedSource, endOfLine),
                             test =>
                             {
                                 test.FixedState.MarkupHandling = MarkupMode.Allow;
                                 test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                 test.NumberOfIncrementalIterations = 2;
                                 test.NumberOfFixAllIterations = 1;
                                 test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                          projectId,
                                                                                                                          documentationMode));
                             });
            }
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Builds a source document whose documentation comment spans two lines separated by the given terminator
    /// </summary>
    /// <param name="lineTerminator">Terminator separating the two documentation lines</param>
    /// <returns>The source document</returns>
    private static string BuildTwoLineCommentSource(string lineTerminator)
    {
        return string.Concat("namespace TestNamespace;\n",
                             "\n",
                             "internal class TestClass\n",
                             "{\n",
                             "    ///just a comment",
                             lineTerminator,
                             "    ///second line\n",
                             "    internal void TestMethod()\n",
                             "    {\n",
                             "    }\n",
                             "}\n");
    }

    /// <summary>
    /// Verifies that the analyzer reports nothing in any documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="source">The source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoDiagnosticInEveryDocumentationMode(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            foreach (var documentationMode in new[] { DocumentationMode.Parse, DocumentationMode.Diagnose, DocumentationMode.None })
            {
                await Verify(ConvertEndOfLine(source, endOfLine),
                             test => test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                              projectId,
                                                                                                                              documentationMode)));
            }
        }
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source, and that no code fix is offered for any of them, in every
    /// documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyDiagnosticsWithoutCodeFixInEveryDocumentationMode(string source)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), DocumentationMode.None);
        }
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and that the single fixes, each of which converts every line of its
    /// comment, and one Fix All application give the expected text in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <param name="commentCount">Number of reported comments, which is the number of single fixes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyCodeFixOfLongCommentsInEveryDocumentationMode(string source, string fixedSource, int commentCount)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine, commentCount);

            await Verify(ConvertEndOfLine(source, endOfLine),
                         ConvertEndOfLine(fixedSource, endOfLine),
                         test =>
                         {
                             test.NumberOfIncrementalIterations = commentCount;
                             test.NumberOfFixAllIterations = 1;
                             test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject);
                         });
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              namespace TestNamespace;

                              internal class TestClass
                              {
                                  {|#0:///|} just a comment
                                  {|#1:///|} second line
                                  internal void TestMethod()
                                  {
                                  }
                              }
                              """;

        const string fixedSource = """
                                   namespace TestNamespace;

                                   internal class TestClass
                                   {
                                       // just a comment
                                       // second line
                                       internal void TestMethod()
                                       {
                                       }
                                   }
                                   """;

        // Both diagnostics belong to the same documentation comment and both fixes replace the identical
        // ParentTrivia.FullSpan, so the batch merge must apply that replacement once rather than twice
        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}