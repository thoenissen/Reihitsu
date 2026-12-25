using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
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
    /// Verifies that documentation comments holding an element, an inline element, or an XML comment, a delimited
    /// comment, and a four-slash comment are not reported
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
                                    int D;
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
    /// Verifies the specification example with the documentation mode none: the two lines of a comment without XML are
    /// reported and converted, and a comment with an inline element is not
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
    /// Verifies that with the documentation mode none, comments that hold XML on any of their lines, a delimited comment,
    /// and a four-slash comment are not reported, as in mode parse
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
                                    int D;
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