using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Test methods for <see cref="RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer"/> and <see cref="RH8308NoContentShouldAppearAfterClosingXmlTagsCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzerTests : BatchCodeFixTestsBase<RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer, RH8308NoContentShouldAppearAfterClosingXmlTagsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that text on the next documentation line does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-002")]
    public async Task VerifyNoDiagnosticsWhenTextStartsOnNextLine()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>Summary.</summary>
                                    /// Additional text
                                    void Method()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that another XML element after a closing tag is not reported by this analyzer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsWhenAnotherElementFollowsClosingTag()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>Summary.</summary><remarks>More details.</remarks>
                                    void Method()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that inline nested XML content remains allowed inside a larger element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-002")]
    public async Task VerifyNoDiagnosticsForNestedInlineXmlContent()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>Uses <see cref="string"/> values.</summary>
                                    void Method()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that text after a closing tag is detected and removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-001")]
    [Requirement("RH8308-003")]
    [Requirement("RH8308-004")]
    public async Task VerifyTextAfterClosingTagIsDetectedAndRemoved()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>Summary.</summary> {|#0:Additional text|}
                                    void Method()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>Summary.</summary>
                                     void Method()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that text after a self-closing tag is detected and removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-001")]
    [Requirement("RH8308-003")]
    [Requirement("RH8308-004")]
    public async Task VerifyTextAfterSelfClosingTagIsDetectedAndRemoved()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <inheritdoc/> {|#0:Additional text|}
                                    void Method()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <inheritdoc/>
                                     void Method()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string source = """
                              internal class TestClass
                              {
                                  /// <summary>Summary.</summary> Additional text
                                  internal void Execute()
                                  {
                                  }
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that text after a top-level element on the line where the element ends is reported from its first
    /// character that is not white space, after an end tag and after an empty element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-001")]
    [Requirement("RH8308-003")]
    public async Task VerifyTextAfterTopLevelElementsIsReported()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>
                                    /// Runs
                                    /// </summary> {|#0:Additional text|}
                                    void M()
                                    {
                                    }

                                    /// <summary>Stops</summary>   {|#1:now|}
                                    void N()
                                    {
                                    }

                                    /// <inheritdoc/> {|#2:inherited|}
                                    int A;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that text on a later line, text inside an element, and text in a delimited documentation comment are
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-002")]
    public async Task VerifyTextOnLaterLineInsideElementOrInDelimitedCommentDoesNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Runs</summary>
                                    /// Text on the next line
                                    void M()
                                    {
                                    }

                                    /// <summary>
                                    /// Stops <c>now</c> quickly
                                    /// </summary>
                                    void N()
                                    {
                                    }

                                    /** <summary>Value</summary> text */
                                    int A;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix removes each reported text with the white space in front of it, also on both sides of a
    /// top-level element that follows the text on the same line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-001")]
    [Requirement("RH8308-003")]
    [Requirement("RH8308-004")]
    public async Task VerifyFixRemovesTheText()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>
                                    /// Runs
                                    /// </summary> {|#0:Additional text|}
                                    void M()
                                    {
                                    }

                                    /// <summary>Stops</summary> {|#1:a |}<c>x</c> {|#2:b|}
                                    void N()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>
                                     /// Runs
                                     /// </summary>
                                     void M()
                                     {
                                     }

                                     /// <summary>Stops</summary><c>x</c>
                                     void N()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that the fix also removes a tab in front of the reported text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-004")]
    public async Task VerifyFixRemovesTabInFrontOfTheText()
    {
        var testData = ExpandWhitespaceMarkers("""
                                               class C
                                               {
                                                   /// <summary>Stops</summary>→{|#0:now|}
                                                   void N()
                                                   {
                                                   }
                                               }
                                               """);
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>Stops</summary>
                                     void N()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a documentation comment that starts behind code on its line is judged as if it started its own line,
    /// and that the fix leaves the comment behind that code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-004")]
    public async Task VerifyTextAfterClosingTagInCommentBehindCodeIsDetectedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    int A; /// <summary>
                                    /// Value
                                    /// </summary> {|#0:trailing|}
                                    int B;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A; /// <summary>
                                     /// Value
                                     /// </summary>
                                     int B;
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: the diagnostic runs through every reference in the text, at its start, in
    /// its middle, and at its end
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-001")]
    [Requirement("RH8308-003")]
    public async Task VerifySpecificationExampleDiagnosticRunsThroughReferences()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Runs</summary> {|#0:a &amp; b|}
                                    void M()
                                    {
                                    }

                                    /// <summary>Stops</summary> {|#1:&lt; x &#x41;|}
                                    void N()
                                    {
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the specification example: text with a reference is removed in one application
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-004")]
    public async Task VerifySpecificationExampleRemovesTextWithReferenceInOneApplication()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Runs</summary> {|#0:a &amp; b|}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>Runs</summary>
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that text with references at different places is reported as one span through the end of the line and
    /// removed in one application
    /// </summary>
    /// <param name="text">Text after the end tag</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-001")]
    [Requirement("RH8308-003")]
    [Requirement("RH8308-004")]
    [DataRow("a &amp;")]
    [DataRow("&amp; b")]
    [DataRow("a &#32; b")]
    [DataRow("a &#x41; b")]
    [DataRow("a &lt; &gt; b")]
    [DataRow("&amp;")]
    public async Task VerifyTextWithReferencesIsReportedThroughTheEndOfTheLineAndRemovedInOneApplication(string text)
    {
        var testData = $$"""
                         class C
                         {
                             /// <summary>Runs</summary> {|#0:{{text}}|}
                             void M()
                             {
                             }
                         }
                         """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>Runs</summary>
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that text with a reference is removed in one application in a document whose line breaks are CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-004")]
    public async Task VerifyTextWithReferenceIsRemovedInOneApplicationWithCarriageReturnLineFeed()
    {
        var testData = NormalizeToCarriageReturnLineFeed("""
                                                         class C
                                                         {
                                                             /// <summary>Runs</summary> {|#0:a &amp; b|}
                                                             void M()
                                                             {
                                                             }
                                                         }
                                                         """);
        var fixedData = NormalizeToCarriageReturnLineFeed("""
                                                          class C
                                                          {
                                                              /// <summary>Runs</summary>
                                                              void M()
                                                              {
                                                              }
                                                          }
                                                          """);

        await Verify(testData, fixedData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that text with a reference in front of a following top-level element is reported up to that element and
    /// removed in one application, together with the text behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-003")]
    [Requirement("RH8308-004")]
    public async Task VerifyTextWithReferenceInFrontOfElementIsRemovedInOneApplication()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Stops</summary> {|#0:a &amp; b |}<c>x</c> {|#1:c &lt; d|}
                                    void N()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>Stops</summary><c>x</c>
                                     void N()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that text after a closing tag in the documentation comment of a positional record is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-001")]
    [Requirement("RH8308-003")]
    public async Task VerifyTextAfterClosingTagOfPositionalRecordIsReportedOnce()
    {
        const string testData = """
                                /// <summary>Customer.</summary> {|#0:trailing|}
                                public record R(int A);
                                """;

        await Verify(testData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that text after a closing tag in the documentation comment of a class with a primary constructor is
    /// reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-001")]
    [Requirement("RH8308-003")]
    public async Task VerifyTextAfterClosingTagOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                /// <summary>Service.</summary> {|#0:trailing|}
                                public class Service(int value)
                                {
                                    public int Value => value;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that text after a closing tag in the documentation comment of a positional record nested in a class is
    /// reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-001")]
    [Requirement("RH8308-003")]
    public async Task VerifyTextAfterClosingTagOfNestedPositionalRecordIsReportedOnce()
    {
        const string testData = """
                                public class Outer
                                {
                                    /// <summary>Inner.</summary> {|#0:trailing|}
                                    public sealed record Inner(int A);
                                }
                                """;

        await Verify(testData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that text after a closing tag in a comment inside the parameter list of a positional record is not reported, because the comment
    /// documents nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-002")]
    public async Task VerifyTextAfterClosingTagInsideParameterListOfPositionalRecordIsNotReported()
    {
        const string testCode = """
                                public record R(
                                    /// <summary>A.</summary> trailing
                                    int A);
                                """;

        await VerifyInParsingDocumentationModes(testCode);
    }

    /// <summary>
    /// Verifies that the fix removes text after a closing tag in the documentation comment of a class with a primary
    /// constructor in one application
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-001")]
    [Requirement("RH8308-003")]
    [Requirement("RH8308-004")]
    public async Task VerifyTextAfterClosingTagOfClassWithPrimaryConstructorIsRemoved()
    {
        const string testData = """
                                /// <summary>Service.</summary> {|#0:trailing|}
                                public class Service(int value)
                                {
                                    public int Value => value;
                                }
                                """;
        const string fixedData = """
                                 /// <summary>Service.</summary>
                                 public class Service(int value)
                                 {
                                     public int Value => value;
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that text after a closing tag in a documentation comment in front of the attribute list of a positional
    /// record is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-001")]
    [Requirement("RH8308-003")]
    public async Task VerifyTextAfterClosingTagInFrontOfAttributeListOfPositionalRecordIsReportedOnce()
    {
        const string testData = """
                                /// <summary>Customer.</summary> {|#0:trailing|}
                                [System.Obsolete]
                                public record R(int A);
                                """;

        await Verify(testData, Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the example of RH8308-002: text in a comment that documents nothing is not reported, while text in the comment behind a field
    /// that documents the next one is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-002")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task SpecExampleTextInCommentsThatDocumentNothingIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int _a; /// <remarks>x</remarks> {|RH8308:tail|}
                                    int _b;

                                    void M(int a)
                                    {
                                        a++; /// <remarks>x</remarks> tail
                                        a--;

                                        /// <remarks>x</remarks> tail
                                        a++;
                                    }

                                    [Obsolete]

                                    /// <remarks>x</remarks> tail
                                    void N()
                                    {
                                    }
                                }
                                """;

        await VerifyInParsingDocumentationModes(testCode);
    }

    /// <summary>
    /// Verifies that a <c>///</c> comment that an ordinary comment separates from the documentation of a field documents nothing and is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8308-002")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task CommentThatAnOrdinaryCommentDetachesFromTheDocumentationIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    /// <remarks>A</remarks> tail
                                    // note
                                    /// <summary>
                                    /// Documents the field
                                    /// </summary>
                                    int _b;
                                }
                                """;

        await VerifyInParsingDocumentationModes(testCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              internal class TestClass
                              {
                                  /// <summary>Summary.</summary> {|#0:Additional text|}
                                  /// <remarks>Remarks.</remarks> {|#1:More text|}
                                  void Method()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   internal class TestClass
                                   {
                                       /// <summary>Summary.</summary>
                                       /// <remarks>Remarks.</remarks>
                                       void Method()
                                       {
                                       }
                                   }
                                   """;

        // The two trailing-text runs sit on different documentation lines, so the two deletions are disjoint
        // and neither shifts the other's span
        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}