using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer"/>
/// </summary>
[TestClass]
public class RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzerTests : AnalyzerTestsBase<RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that a comment between a documentation comment and a method is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    public async Task VerifyCommentBetweenDocumentationAndMethodIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>Does work</summary>
                                    {|#0:// TODO: rename|}
                                    public void DoWork()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment between a documentation comment and the attributes of the declaration is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    public async Task VerifyCommentBetweenDocumentationAndAttributesIsReported()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    /// <summary>Does work</summary>
                                    {|#0:// TODO: rename|}
                                    [Obsolete]
                                    public void DoWork()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment between a documentation comment and a class is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    public async Task VerifyCommentBetweenDocumentationAndClassIsReported()
    {
        const string testData = """
                                /// <summary>Data</summary>
                                {|#0:/* note */|}
                                public class Data
                                {
                                }
                                """;

        await Verify(testData, Diagnostics(RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment between a documentation comment and an enum member is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    public async Task VerifyCommentBetweenDocumentationAndEnumMemberIsReported()
    {
        const string testData = """
                                public enum Kind
                                {
                                    /// <summary>First</summary>
                                    {|#0:// note|}
                                    First,
                                }
                                """;

        await Verify(testData, Diagnostics(RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment after a documentation comment is reported when documentation comments are not parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task VerifyCommentAfterDocumentationWithoutDocumentationParsingIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>Does work</summary>
                                    {|#0:// TODO: rename|}
                                    public void DoWork()
                                    {
                                    }
                                }
                                """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject),
                     Diagnostics(RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment before the documentation comment is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    public async Task VerifyNoDiagnosticForCommentBeforeDocumentation()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    // TODO: rename
                                    /// <summary>Does work</summary>
                                    public void DoWork()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment before an undocumented method is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    public async Task VerifyNoDiagnosticForCommentWithoutDocumentation()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    // TODO: rename
                                    public void DoWork()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment after a misplaced documentation comment before a statement is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-002")]
    public async Task VerifyNoDiagnosticForCommentAfterDocumentationBeforeStatement()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(bool a, bool b, int[] items, object o)
                                    {
                                        /// <summary>Value</summary>
                                        // note
                                        var value = 1;
                                        _ = value;
                                    }

                                    static int Run(params object[] values) => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment after a documentation comment and a region directive is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    public async Task VerifyCommentAfterDocumentationAndRegionDirectiveIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>Does work</summary>
                                #region Members
                                    {|#0:// note|}
                                    public void DoWork()
                                    {
                                    }
                                #endregion
                                }
                                """;

        await Verify(testData, Diagnostics(RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment after the first token of a documented declaration is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    public async Task VerifyNoDiagnosticForCommentAfterFirstTokenOfDeclaration()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>Does work</summary>
                                    public
                                    // note
                                    void DoWork()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment between a documentation comment and a delegate is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-002")]
    public async Task VerifyCommentBetweenDocumentationAndDelegateIsReported()
    {
        const string testData = """
                                /// <summary>Handler</summary>
                                {|#0:// note|}
                                public delegate void Handler();
                                """;

        await Verify(testData, Diagnostics(RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment after a documentation comment in front of a namespace is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-002")]
    public async Task VerifyNoDiagnosticForCommentAfterDocumentationBeforeNamespace()
    {
        const string testData = """
                                /// <summary>Namespace</summary>
                                // note
                                namespace Sample
                                {
                                    internal class TestClass
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment after a documentation comment in front of an accessor is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-002")]
    public async Task VerifyNoDiagnosticForCommentAfterDocumentationBeforeAccessor()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private int _value;

                                    /// <summary>Value</summary>
                                    public int Value
                                    {
                                        /// <summary>Gets</summary>
                                        // note
                                        get { return _value; }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment after a documentation comment in front of a parameter is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-002")]
    public async Task VerifyNoDiagnosticForCommentAfterDocumentationBeforeParameter()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>Does work</summary>
                                    /// <param name="item">Item</param>
                                    public void DoWork(
                                        /// <summary>Item</summary>
                                        // note
                                        int item)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment after a documentation comment in front of a local function is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-002")]
    public async Task VerifyNoDiagnosticForCommentAfterDocumentationBeforeLocalFunction()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        /// <summary>Local</summary>
                                        // note
                                        void Local()
                                        {
                                        }

                                        Local();
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a comment after a block documentation comment is reported when documentation comments are not parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task VerifyCommentAfterBlockDocumentationWithoutDocumentationParsingIsReported()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /** <summary>Does work</summary> */
                                    {|#0:// note|}
                                    public void DoWork()
                                    {
                                    }
                                }
                                """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject),
                     Diagnostics(RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment between a documentation comment and a method is reported with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    public async Task VerifyCommentAfterDocumentationIsReportedWithCrLfLineEndings()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>Does work</summary>
                                    {|#0:// note|}
                                    public void DoWork()
                                    {
                                    }
                                }
                                """;

        await Verify(testData.ReplaceLineEndings("\r\n"),
                     Diagnostics(RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a block documentation comment after a single-line documentation comment is not reported, because
    /// both comments document the method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task VerifyNoDiagnosticForBlockDocumentationCommentAfterDocumentationComment()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>Does work</summary>
                                    /** <remarks>Does work</remarks> */
                                    public void DoWork()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a block documentation comment after a single-line documentation comment is not reported when
    /// documentation comments are not parsed, because both comments document the method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task VerifyNoDiagnosticForBlockDocumentationCommentAfterDocumentationCommentWithoutDocumentationParsing()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>Does work</summary>
                                    /** <remarks>Does work</remarks> */
                                    public void DoWork()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies the spec example: a documentation comment that a later documentation comment detaches across an ordinary comment documents nothing, so neither it nor the ordinary comment in front of the later documentation comment is reported, whether or not documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-001")]
    [Requirement("RH5034-001")]
    public async Task VerifyNoDiagnosticForCommentBetweenDetachedAndLaterDocumentationComment()
    {
        const string testData = """
                                class C
                                {
                                    /// a
                                    // note
                                    /// b
                                    void N()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject));
        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that a documentation comment that a later documentation comment detaches across a delimited comment documents nothing, so the delimited comment in front of the later documentation comment is not reported, whether or not documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-001")]
    [Requirement("RH5034-001")]
    public async Task VerifyNoDiagnosticForDelimitedCommentBetweenDetachedAndLaterDocumentationComment()
    {
        const string testData = """
                                class C
                                {
                                    /// a
                                    /* note */
                                    /// b
                                    void N()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject));
        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that a documentation comment that a later documentation comment detaches across a preprocessor directive documents nothing, so an ordinary comment between the directive and the later documentation comment is not reported, whether or not documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-001")]
    [Requirement("RH5034-001")]
    public async Task VerifyNoDiagnosticForCommentBehindDirectiveBetweenDetachedAndLaterDocumentationComment()
    {
        const string testData = """
                                class C
                                {
                                    /// a
                                #pragma warning disable CS0168
                                    // note
                                    /// b
                                    void N()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject));
        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that a blank line alone between two documentation comments does not detach the earlier one, so a comment between the later documentation comment and the declaration is still reported, whether or not documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-001")]
    [Requirement("RH5034-001")]
    public async Task VerifyCommentBehindDocumentationCommentsSeparatedByBlankLineIsReported()
    {
        const string testData = """
                                class C
                                {
                                    /// a

                                    /// b
                                    {|#0:// note|}
                                    void N()
                                    {
                                    }
                                }
                                """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject),
                     Diagnostics(RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer.DiagnosticId, MessageFormat));
        await Verify(testData,
                     test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject),
                     Diagnostics(RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a comment that starts with <c>/***</c> is reported between a documentation comment and its declaration, together with an ordinary comment in front of it, and neither it nor the comment behind it is reported in front of a declaration without documentation, whether or not documentation comments are parsed
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5034-001")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task VerifyCommentThatStartsWithThreeStarsIsNoDocumentation(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>M</summary>
                                    {|RH5034:/*** note ***/|}
                                    void M()
                                    {
                                    }

                                    /// <summary>N</summary>
                                    {|RH5034:// note|}
                                    {|RH5034:/*** note ***/|}
                                    void N()
                                    {
                                    }

                                    /*** Section ***/
                                    // note
                                    void O()
                                    {
                                    }

                                    /** <summary>P</summary> */
                                    {|RH5034:// note|}
                                    void P()
                                    {
                                    }
                                }
                                """;

        var source = testData.Replace("\r\n", "\n").Replace("\n", endOfLine);

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject));
        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that a delimited comment is an ordinary comment behind a documentation comment when a star or a slash follows its <c>/**</c>, whether or not documentation comments are parsed
    /// </summary>
    /// <param name="comment">Comment between the documentation comment and the declaration</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/**/")]
    [DataRow("/***/")]
    [DataRow("/****/")]
    [DataRow("/*** first\n     second ***/")]
    [Requirement("RH5034-001")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task VerifyDelimitedCommentThatIsNoDocumentationCommentIsReported(string comment)
    {
        var testData = $"class C\n{{\n    /// a\n    {{|RH5034:{comment}|}}\n    void N()\n    {{\n    }}\n}}";

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject));
        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that a comment that starts with <c>/***</c> detaches the documentation comment in front of it from a later one, so it is not reported between the two and an ordinary comment next to it is not reported either, whether or not documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5034-001")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task VerifyNoDiagnosticForThreeStarCommentBetweenDetachedAndLaterDocumentationComment()
    {
        const string testData = """
                                class C
                                {
                                    /// a
                                    /*** note ***/
                                    /// b
                                    void N()
                                    {
                                    }

                                    /** a */
                                    // note
                                    /*** note ***/
                                    /** b */
                                    void O()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject));
        await Verify(testData, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    #endregion // Tests
}