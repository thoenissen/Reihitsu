using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Test methods for <see cref="RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer"/> and <see cref="RH8304XmlDocumentationElementsMustBeOnSeparateLinesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzerTests : BatchCodeFixTestsBase<RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer, RH8304XmlDocumentationElementsMustBeOnSeparateLinesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that direct XML documentation elements on separate lines do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-001")]
    public async Task VerifyNoDiagnosticsWhenElementsAreAlreadySeparated()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Summary.
                                    /// </summary>
                                    /// <param name="value">Value.</param>
                                    void Method(string value)
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that direct XML documentation elements on the same line are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-001")]
    [Requirement("RH8304-003")]
    [Requirement("RH8304-004")]
    public async Task VerifyElementsOnSameLineAreDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// <summary>
                                    /// Summary.
                                    /// </summary>{|#0:<param name="value">Value.</param>|}
                                    void Method(string value)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// <summary>
                                     /// Summary.
                                     /// </summary>
                                     /// <param name="value">Value.</param>
                                     void Method(string value)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that moving an element to its own line uses only the documentation exterior as the prefix and does not duplicate the leading sentence text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-001")]
    [Requirement("RH8304-003")]
    [Requirement("RH8304-004")]
    public async Task VerifyElementMoveDoesNotDuplicateLeadingSentenceText()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /// Intro <summary>Summary.</summary> {|#0:<remarks>Remarks.</remarks>|}
                                    void Method()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     /// Intro <summary>Summary.</summary>
                                     /// <remarks>Remarks.</remarks>
                                     void Method()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that nested inline XML elements do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-002")]
    public async Task VerifyNestedInlineElementsDoNotProduceDiagnostics()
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
    /// Verifies no diagnostics are reported when documentation mode is none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-001")]
    [Requirement("SHARED-DOC-008")]
    public async Task VerifyNoDiagnosticsWhenDocumentationModeIsNone()
    {
        const string source = """
                              internal class TestClass
                              {
                                  /// <summary>
                                  /// Summary.
                                  /// </summary><param name="value">Value.</param>
                                  internal void Execute(string value)
                                  {
                                  }
                              }
                              """;

        await Verify(source, test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies that elements starting on the line where the previous top-level element ends are reported, after
    /// nothing, after spaces, after a character reference that stands for white space, as the second and the third element
    /// of one line, and behind and in front of an inline element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-001")]
    [Requirement("RH8304-003")]
    public async Task VerifyElementsOnTheLineOfThePreviousElementAreReported()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Runs</summary>{|#0:<remarks>Remarks</remarks>|}
                                    void M()
                                    {
                                    }

                                    /// <summary>Stops</summary> {|#1:<remarks>Remarks</remarks>|} {|#2:<example>Example</example>|}
                                    void N()
                                    {
                                    }

                                    /// <summary>
                                    /// Value
                                    /// </summary>{|#3:<inheritdoc/>|}
                                    int A;

                                    /// <summary>Count</summary>&#32;{|#4:<remarks>Remarks</remarks>|}
                                    int B;

                                    /// <summary>
                                    /// Value
                                    /// </summary>{|#5:<c>x</c>|}{|#6:<remarks>Remarks</remarks>|}
                                    int D;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 7));
    }

    /// <summary>
    /// Verifies that elements separated by text, inline elements, an XML comment, and the elements of a delimited
    /// documentation comment are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-002")]
    public async Task VerifySeparatedNestedAndDelimitedElementsDoNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Runs</summary> and <remarks>Remarks</remarks>
                                    void M()
                                    {
                                    }

                                    /// <summary>Stops <see cref="C"/> <c>now</c></summary>
                                    void N()
                                    {
                                    }

                                    /// <summary>Value</summary><!-- Note --><remarks>Remarks</remarks>
                                    int A;

                                    /** <summary>Count</summary><remarks>Remarks</remarks> */
                                    int B;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a character reference that does not stand for white space separates two elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-002")]
    public async Task VerifyElementsSeparatedByNonWhitespaceCharacterReferenceDoNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Runs</summary>&amp;<remarks>Remarks</remarks>
                                    void M()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix moves each reported element onto a new documentation line with the indentation of its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    public async Task VerifyFixMovesEachElementOntoANewDocumentationLine()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Stops</summary> {|#0:<remarks>Remarks</remarks>|} {|#1:<example>Example</example>|}
                                    void N()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>Stops</summary>
                                     /// <remarks>Remarks</remarks>
                                     /// <example>Example</example>
                                     void N()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the fix inserts the CRLF line break of the element's line in a CRLF document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    public async Task VerifyFixInsertsTheLineBreakOfTheLineWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>Stops</summary> <remarks>Remarks</remarks>
                                    void N()
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /// <summary>Stops</summary>
                                     /// <remarks>Remarks</remarks>
                                     void N()
                                     {
                                     }
                                 }
                                 """;

        var actual = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData), actual);
    }

    /// <summary>
    /// Verifies that a documentation comment that starts behind code on its line is judged as if it started its own line,
    /// and that the fix leaves the comment behind that code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DOC-004")]
    public async Task VerifyElementsOnSameLineInCommentBehindCodeAreDetectedAndFixed()
    {
        const string testData = """
                                class C
                                {
                                    int A; /// <summary>
                                    /// Value
                                    /// </summary> {|#0:<remarks>x</remarks>|}
                                    int B;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A; /// <summary>
                                     /// Value
                                     /// </summary>
                                     /// <remarks>x</remarks>
                                     int B;
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: elements of comments that the formatter leaves as written are not reported,
    /// also when the elements themselves are complete
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-002")]
    public async Task VerifySpecificationExampleElementsInCommentsLeftAsWrittenDoNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>S</summary><remarks>R
                                    int A;

                                    /// <summary>S</summary><remarks>R</returns>
                                    int B;

                                    int D; /// <summary>S</summary><remarks>R</remarks>
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an element without an end tag on the line of the previous element is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-002")]
    public async Task VerifyElementWithoutEndTagOnTheLineOfThePreviousElementDoesNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>S</summary><remarks>R
                                    int A;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an element closed by an end tag of another name on the line of the previous element is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-002")]
    public async Task VerifyElementClosedByEndTagOfAnotherNameOnTheLineOfThePreviousElementDoesNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>S</summary><remarks>R</returns>
                                    int B;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that complete elements are not reported when a later element of their comment has no end tag
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-002")]
    public async Task VerifyCompleteElementsBesideElementWithoutEndTagDoNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    /// <summary>S</summary><remarks>R</remarks>
                                    /// <example>E
                                    int A;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that elements of a comment kept behind the last field of a type are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-002")]
    public async Task VerifyElementsInCommentKeptBehindCodeDoNotProduceDiagnostics()
    {
        const string testData = """
                                class C
                                {
                                    int D; /// <summary>S</summary><remarks>R</remarks>
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: the fix puts only the indentation of the line in front of the new
    /// documentation line, without repeating the field or the opening brace in front of the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    public async Task VerifySpecificationExampleFixDoesNotRepeatCodeInFrontOfTheComment()
    {
        const string testData = """
                                class C
                                {
                                    int A; /// <summary>S</summary>{|#0:<remarks>R</remarks>|}
                                    int B;
                                }

                                class D
                                { /// <summary>S</summary>{|#1:<remarks>R</remarks>|}
                                    int B;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A; /// <summary>S</summary>
                                     /// <remarks>R</remarks>
                                     int B;
                                 }

                                 class D
                                 { /// <summary>S</summary>
                                 /// <remarks>R</remarks>
                                     int B;
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that the fix does not repeat the field in front of the comment, so the field is not declared twice
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    public async Task VerifyFixDoesNotRepeatFieldInFrontOfTheComment()
    {
        const string testData = """
                                class C
                                {
                                    int A; /// <summary>S</summary>{|#0:<remarks>R</remarks>|}
                                    int B;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A; /// <summary>S</summary>
                                     /// <remarks>R</remarks>
                                     int B;
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix does not repeat the opening brace in front of the comment, so the result still parses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    public async Task VerifyFixDoesNotRepeatOpeningBraceInFrontOfTheComment()
    {
        const string testData = """
                                class D
                                { /// <summary>S</summary>{|#0:<remarks>R</remarks>|}
                                    int B;
                                }
                                """;
        const string fixedData = """
                                 class D
                                 { /// <summary>S</summary>
                                 /// <remarks>R</remarks>
                                     int B;
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix does not repeat the enum member in front of the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    public async Task VerifyFixDoesNotRepeatEnumMemberInFrontOfTheComment()
    {
        const string testData = """
                                enum E
                                {
                                    X, /// <summary>S</summary>{|#0:<remarks>R</remarks>|}
                                    Y,
                                }
                                """;
        const string fixedData = """
                                 enum E
                                 {
                                     X, /// <summary>S</summary>
                                     /// <remarks>R</remarks>
                                     Y,
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix does not repeat a delimited comment in front of the documentation comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    public async Task VerifyFixDoesNotRepeatDelimitedCommentInFrontOfTheComment()
    {
        const string testData = """
                                class C
                                {
                                    /* c */ /// <summary>S</summary>{|#0:<remarks>R</remarks>|}
                                    int A;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     /* c */ /// <summary>S</summary>
                                     /// <remarks>R</remarks>
                                     int A;
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix does not repeat the byte order mark at the start of the text on the new documentation line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    public async Task VerifyFixDoesNotRepeatTheByteOrderMark()
    {
        const string testData = "\uFEFF/// <summary>S</summary><remarks>R</remarks>\nclass C\n{\n}";
        const string fixedData = "\uFEFF/// <summary>S</summary>\n/// <remarks>R</remarks>\nclass C\n{\n}";

        var actual = await ApplyCodeFixAsync(testData);

        Assert.AreEqual(fixedData, actual);
    }

    /// <summary>
    /// Verifies that the fix keeps the indentation in front of the field and does not repeat the field
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    public async Task VerifyFixKeepsTheIndentationInFrontOfCode()
    {
        const string testData = "class C\n{\n    int A; /// <summary>S</summary><remarks>R</remarks>\n    int B;\n}";
        const string fixedData = "class C\n{\n    int A; /// <summary>S</summary>\n    /// <remarks>R</remarks>\n    int B;\n}";

        var actual = await ApplyCodeFixAsync(testData);

        Assert.AreEqual(fixedData, actual);
    }

    /// <summary>
    /// Verifies that the fix inserts the CRLF line break and only the indentation when code stands in front of the
    /// comment in a CRLF document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    public async Task VerifyFixDoesNotRepeatCodeInFrontOfTheCommentWithCarriageReturnLineFeed()
    {
        const string testData = """
                                class C
                                {
                                    int A; /// <summary>S</summary><remarks>R</remarks>
                                    int B;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A; /// <summary>S</summary>
                                     /// <remarks>R</remarks>
                                     int B;
                                 }
                                 """;

        var actual = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testData));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedData), actual);
    }

    /// <summary>
    /// Verifies that fixing every diagnostic of a line behind code puts each element on a new line with only the
    /// indentation in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    public async Task VerifyFixAllDoesNotRepeatCodeInFrontOfTheComment()
    {
        const string testData = """
                                class C
                                {
                                    int A; /// <summary>S</summary>{|#0:<remarks>R</remarks>|}{|#1:<example>E</example>|}
                                    int B;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int A; /// <summary>S</summary>
                                     /// <remarks>R</remarks>
                                     /// <example>E</example>
                                     int B;
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies the spec example: in a document whose line breaks are all a lone carriage return, each line break the fix
    /// inserts is LF, and the line breaks around them stay a lone carriage return
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixInsertsLineFeedInADocumentWhoseLineBreaksAreLoneCarriageReturns()
    {
        const string testCode = """
                                class C
                                {
                                    /// <summary>Stops</summary> <remarks>Remarks</remarks> <example>Example</example>
                                    void N()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     /// <summary>Stops</summary>LF
                                     /// <remarks>Remarks</remarks>LF
                                     /// <example>Example</example>
                                     void N()
                                     {
                                     }
                                 }
                                 """;

        var expected = ConvertEndOfLine(fixedCode, "\r").Replace("LF\r", "\n", System.StringComparison.Ordinal);
        var afterFirstFix = await ApplyCodeFixAsync(ConvertEndOfLine(testCode, "\r"));

        Assert.AreEqual(expected, await ApplyCodeFixAsync(afterFirstFix));
    }

    /// <summary>
    /// Verifies that in a document whose line breaks are CRLF, except the line break of the documentation line, which is
    /// LF, the line break the fix inserts is CRLF, the detected line ending, and the LF stays behind the moved element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-004")]
    [Requirement("SHARED-FIX-008")]
    public async Task FixInsertsTheDetectedLineEndingWhenTheDocumentationLineEndsInAnotherOne()
    {
        const string testCode = """
                                class C
                                {
                                    /// <summary>Stops</summary> <remarks>Remarks</remarks>LF
                                    void N()
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     /// <summary>Stops</summary>
                                     /// <remarks>Remarks</remarks>LF
                                     void N()
                                     {
                                     }
                                 }
                                 """;

        var actual = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testCode).Replace("LF\r\n", "\n", System.StringComparison.Ordinal));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedCode).Replace("LF\r\n", "\n", System.StringComparison.Ordinal), actual);
    }

    /// <summary>
    /// Verifies that an element on the line of the previous element in the documentation comment of a positional record
    /// is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-001")]
    [Requirement("RH8304-003")]
    public async Task VerifyElementOnLineOfPreviousElementOfPositionalRecordIsReportedOnce()
    {
        const string testData = """
                                /// <summary>Customer.</summary>{|#0:<remarks>x</remarks>|}
                                public record R(int A);
                                """;

        await Verify(testData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an element on the line of the previous element in the documentation comment of a class with a
    /// primary constructor is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-001")]
    [Requirement("RH8304-003")]
    public async Task VerifyElementOnLineOfPreviousElementOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                /// <summary>Service.</summary>{|#0:<remarks>x</remarks>|}
                                public class Service(int value)
                                {
                                    public int Value => value;
                                }
                                """;

        await Verify(testData, Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a documentation comment behind a statement that documents nothing is not reported, also when another
    /// statement follows it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-002")]
    public async Task SpecExampleCommentBehindAStatementInFrontOfAnotherStatementIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; /// <summary>S</summary><remarks>R</remarks>
                                        a--;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a tab in front of a later line of the comment withholds the fix, because RH5601 reports it, and that the fix
    /// starts the new line with spaces once the tab is replaced with four spaces, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8304-004")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleATabInFrontOfALaterDocumentationLineWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /// <summary>
                              →/// Stops</summary>{|RH8304:<remarks>Remarks</remarks>|}
                                  void N()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /// <summary>
                                       /// Stops</summary>
                                       /// <remarks>Remarks</remarks>
                                       void N()
                                       {
                                       }
                                   }
                                   """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(source, endOfLine)));
        await VerifyCodeFixWithEndOfLine(source.Replace("→", "    "), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the new documentation line starts with one space for the tab in front of the end of a delimited comment that
    /// the documentation comment starts behind, because RH5601 would report a tab in the copy, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH8304-004")]
    [Requirement("SHARED-FIX-016")]
    public async Task SpecExampleTheNewLineBelowADelimitedCommentEndStartsWithASpaceForTheTab(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /* a
                              →*/ /// <summary>S</summary>{|RH8304:<remarks>R</remarks>|}
                                  void N()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /* a
                                   →*/ /// <summary>S</summary>
                                    /// <remarks>R</remarks>
                                       void N()
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies the example of RH8304-002: a comment that documents nothing is not reported behind a statement, in front of one, and behind an attribute list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8304-002")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task SpecExampleCommentsThatDocumentNothingAreNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; /// <summary>S</summary><remarks>R</remarks>
                                        a--;

                                        /// <summary>S</summary><remarks>R</remarks>
                                        a++;
                                    }

                                    [Obsolete]

                                    /// <summary>S</summary><remarks>R</remarks>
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
    [Requirement("RH8304-002")]
    [Requirement("SHARED-COMMENT-001")]
    public async Task CommentThatAnOrdinaryCommentDetachesFromTheDocumentationIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int _a;

                                    /// <summary>A</summary><remarks>B</remarks>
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
                                  /// <summary>
                                  /// Summary.
                                  /// </summary>{|#0:<param name="first">First.</param>|}{|#1:<param name="second">Second.</param>|}
                                  void Method(string first, string second)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   internal class TestClass
                                   {
                                       /// <summary>
                                       /// Summary.
                                       /// </summary>
                                       /// <param name="first">First.</param>
                                       /// <param name="second">Second.</param>
                                       void Method(string first, string second)
                                       {
                                       }
                                   }
                                   """;

        // Both elements are inserted onto their own line from the same original line, so the incremental and
        // batch prefixes agree even though the second insertion point shifts once the first fix is applied
        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}