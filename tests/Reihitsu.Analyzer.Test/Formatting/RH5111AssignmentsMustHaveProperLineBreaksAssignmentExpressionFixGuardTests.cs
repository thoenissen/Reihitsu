using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider"/> on where a comment or a directive withholds the fix of a compound assignment and of an assignment that is the value of a declaration's <c>=</c>
/// </summary>
[TestClass]
public class RH5111AssignmentsMustHaveProperLineBreaksAssignmentExpressionFixGuardTests : BatchCodeFixTestsBase<RH5111AssignmentsMustHaveProperLineBreaksAnalyzer, RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the spec example: a comment or a directive in a gap of a compound assignment, or of an assignment that is the value of a declaration's <c>=</c>, keeps the report and withholds the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("SHARED-DIAG-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCommentOrDirectiveInAGapKeepsTheReportAndWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        int y;

                                        {|RH5111:x // c
                                            += 1|};
                                        {|RH5111:x += // c
                                            1|};
                                        {|RH5111:x
                                #pragma warning disable CS0168
                                            -= 1|};
                                        var b = {|RH5111:y // c
                                            = 1|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: a comment between the type and the name of a declaration does not withhold the fix of the assignment that is its value, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCommentInTheDeclarationAroundTheAssignmentDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        int y;
                                        int
                                            /* t */
                                            c = {|RH5111:y
                                            = 1|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N()
                                     {
                                         int y;
                                         int
                                             /* t */
                                             c = y = 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies for every kind of comment in the wrapped gap in front of the operator or behind it that a compound assignment and an
    /// assignment that is the value of a declaration's <c>=</c> are reported without a fix, under LF and CRLF
    /// </summary>
    /// <param name="trivia">The trivia of the gap, its line breaks included</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("SHARED-FIX-010")]
    [DataRow(" /* c */\n            ", DisplayName = "Delimited comment")]
    [DataRow(" /** c */\n            ", DisplayName = "Delimited documentation comment")]
    [DataRow(" /* c\n               c */ ", DisplayName = "Delimited comment on two lines")]
    [DataRow(" // c\n            ", DisplayName = "End-of-line comment")]
    [DataRow("\n            // c\n            ", DisplayName = "Comment on its own line")]
    [DataRow("\n            /* c */\n            ", DisplayName = "Delimited comment on its own line")]
    [DataRow("\n            /// c\n            ", DisplayName = "Documentation comment on its own line")]
    public async Task CommentInAWrappedGapKeepsTheReportAndWithholdsTheFix(string trivia)
    {
        await VerifyTriviaInAWrappedGapWithholdsTheFix(trivia);
    }

    /// <summary>
    /// Verifies for every kind of directive in the wrapped gap in front of the operator or behind it that a compound assignment and
    /// an assignment that is the value of a declaration's <c>=</c> are reported without a fix, under LF and CRLF
    /// </summary>
    /// <param name="trivia">The trivia of the gap, its line breaks included</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("SHARED-DIAG-010")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n#if NEVER\n#endif\n            ", DisplayName = "Empty conditional directive")]
    [DataRow("\n#if NEVER\n            + 5\n#endif\n            ", DisplayName = "Conditional directive with disabled text")]
    [DataRow("\n#pragma warning disable CS0168\n            ", DisplayName = "Pragma directive")]
    [DataRow("\n#region c\n#endregion\n            ", DisplayName = "Region directives")]
    public async Task DirectiveInAWrappedGapKeepsTheReportAndWithholdsTheFix(string trivia)
    {
        await VerifyTriviaInAWrappedGapWithholdsTheFix(trivia);
    }

    /// <summary>
    /// Verifies the other side: a comment in a gap of a compound assignment, or of an assignment that is the value of a declaration's <c>=</c>, is not reported
    /// while target, operator, and value share a line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task CommentInAGapOfAnAssignmentOnOneLineIsNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        x /* c */ += 1;
                                        x += /* c */ 1;
                                        x /** c */ += 1;
                                        x += /** c */ 1;
                                        var a = x /* c */ = 1;
                                        var b = x = /** c */ 1;
                                        var c = x /** c */ += 1;
                                        var d = x += /* c */ 1;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment on a line of its own or a directive outside the two gaps around the operator, in the value, in
    /// front of the assignment, or behind it, does not withhold the fix and stays where it stands, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task TriviaOutsideTheGapsAroundTheOperatorDoesNotWithholdTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        {|RH5111:x
                                            += N(
                                                // c
                                                1, 2)|};
                                        N(
                                            /* a */
                                            {|RH5111:x
                                            += 1|}
                                            /* b */
                                            , 2);
                                        var b = {|RH5111:x
                                            = 1|};
                                        {|RH5111:x
                                            += 1|};
                                        // tail
                                        var c = {|RH5111:x
                                            = 1
                                                // c
                                                + x|};
                                        {|RH5111:x
                                            += 1|}
                                #if NEVER
                                            + 2
                                #endif
                                            ;
                                    }

                                    int N(int a, int b) => a + b;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         x += N(
                                                // c
                                                1,
                                                2);
                                         N(
                                             /* a */
                                             x += 1
                                             /* b */
                                             , 2);
                                         var b = x = 1;
                                         x += 1;
                                         // tail
                                         var c = x = 1

                                                     // c
                                                     + x;
                                         x += 1
                                 #if NEVER
                                             + 2
                                 #endif
                                             ;
                                     }

                                     int N(int a, int b) => a + b;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a declarator is offered while the assignment that is its value, with a comment on a line of its
    /// own in front of its operator, stays reported, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-003")]
    [Requirement("RH5111-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task OuterFixIsOfferedWhileTheAssignmentWithACommentInFrontOfItsOperatorStaysReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int y)
                                    {
                                        var {|RH5111:c
                                            = {|RH5111:y
                                            // c
                                            = 4|}|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int y)
                                     {
                                         var c = {|RH5111:y

                                             // c
                                             = 4|};
                                     }
                                 }
                                 """;

        await VerifyOneFixLeavesOneDiagnostic(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an assignment is offered while a declarator with a comment in front of its <c>=</c> around it stays reported as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-003")]
    [Requirement("RH5111-005")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task InnerFixIsOfferedWhileTheDeclaratorWithACommentInFrontOfItsOperatorStaysReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int y)
                                    {
                                        var {|RH5111:c // c
                                            = {|RH5111:y
                                            = 4|}|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int y)
                                     {
                                         var {|RH5111:c // c
                                             = y = 4|};
                                     }
                                 }
                                 """;

        await VerifyOneFixLeavesOneDiagnostic(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an assignment is offered while a declarator with a comment behind its <c>=</c> around it stays reported as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-003")]
    [Requirement("RH5111-005")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task InnerFixIsOfferedWhileTheDeclaratorWithACommentBehindItsOperatorStaysReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int y)
                                    {
                                        var {|RH5111:c = // c
                                            {|RH5111:y
                                            = 4|}|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int y)
                                     {
                                         var {|RH5111:c = // c
                                             y = 4|};
                                     }
                                 }
                                 """;

        await VerifyOneFixLeavesOneDiagnostic(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an assignment is offered while a property with a directive in front of its <c>=</c> around it stays reported as written, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-003")]
    [Requirement("RH5111-005")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task InnerFixIsOfferedWhileThePropertyWithADirectiveInFrontOfItsOperatorStaysReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    static int s;

                                    {|RH5111:int A { get; }
                                #if DEBUG
                                #endif
                                        = {|RH5111:s
                                        = 1|};|}
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     static int s;

                                     {|RH5111:int A { get; }
                                 #if DEBUG
                                 #endif
                                         = s = 1;|}
                                 }
                                 """;

        await VerifyOneFixLeavesOneDiagnostic(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment behind the operator of an assignment withholds its fix and that of the declarator whose value it is, because each formats a node that holds the comment, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-005")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task CommentBehindTheInnerOperatorWithholdsTheOuterFixAsWell(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int y)
                                    {
                                        var {|RH5111:c
                                            = {|RH5111:y
                                            = // c
                                            4|}|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that one fix and one Fix All give the expected document, in which the diagnostic whose fix is withheld is left
    /// </summary>
    /// <param name="source">The document with the markup of its diagnostics</param>
    /// <param name="fixedSource">The document after the fix with the markup of the diagnostic that is left</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyOneFixLeavesOneDiagnostic(string source, string fixedSource, string endOfLine)
    {
        var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);

        await Verify(ConvertEndOfLine(source, endOfLine),
                     fixedSourceWithEndOfLine,
                     static test =>
                            {
                                // The diagnostic whose fix is withheld stays and is marked in the expected source
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                test.NumberOfIncrementalIterations = 1;
                                test.NumberOfFixAllIterations = 1;
                            });

        await VerifyNoCodeFixIsOffered(fixedSourceWithEndOfLine);
    }

    /// <summary>
    /// Verifies that the trivia in the wrapped gap in front of the operator or behind it keeps the report and withholds the fix,
    /// under LF and CRLF
    /// </summary>
    /// <param name="trivia">The trivia of the gap, its line breaks included</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTriviaInAWrappedGapWithholdsTheFix(string trivia)
    {
        var testData = $$"""
                         class C
                         {
                             void M(int x)
                             {
                                 {|RH5111:x{{trivia}}+= 1|};
                                 {|RH5111:x +={{trivia}}1|};
                                 var a = {|RH5111:x{{trivia}}= 1|};
                                 var b = {|RH5111:x ={{trivia}}1|};
                                 var c = {|RH5111:x{{trivia}}+= 1|};
                                 var d = {|RH5111:x +={{trivia}}1|};
                             }
                         }
                         """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, "\r\n"));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        {|#0:x
                                            += N(1,
                                                 // c
                                                 2)|};
                                        var b = {|#1:x =
                                            N(1,
                                              // c
                                              2)|};
                                    }

                                    int N(int a, int b) => a + b;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         x += N(1,

                                                // c
                                                2);
                                         var b = x = N(1,

                                                       // c
                                                       2);
                                     }

                                     int N(int a, int b) => a + b;
                                 }
                                 """;

        // Verifies that Fix All over assignments whose values hold a comment converges in one application
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}