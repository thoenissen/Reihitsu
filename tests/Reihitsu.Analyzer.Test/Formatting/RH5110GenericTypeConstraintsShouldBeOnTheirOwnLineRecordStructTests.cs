using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for the constraint clauses of record structs with <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer"/> and <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineRecordStructTests : BatchCodeFixTestsBase<RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer, RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the record-struct example of RH5110-001: a clause on the header line and a clause in the column of <c>record</c>
    /// are reported and fixed, and a clause four spaces right of <c>record</c> is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task ClausesOnTheHeaderLineAndInTheColumnOfTheDeclarationAreReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                record struct R<T> {|RH5110:where|} T : class;

                                record struct S<T>(T Value)
                                {|RH5110:where|} T : struct
                                {
                                    public bool Has => true;
                                }

                                record struct Q<T>
                                    where T : class;
                                """;
        const string fixedCode = """
                                 record struct R<T>
                                     where T : class;

                                 record struct S<T>(T Value)
                                     where T : struct
                                 {
                                     public bool Has => true;
                                 }

                                 record struct Q<T>
                                     where T : class;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the record-struct example of RH5110-003: a record struct with two clauses on its header line is reported once, on
    /// the first clause, and the fix puts each clause on its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-002")]
    [Requirement("RH5110-003")]
    public async Task SeveralClausesOnTheHeaderLineAreReportedOnceAndEachIsMoved(string endOfLine)
    {
        const string testCode = """
                                record struct R<T> {|RH5110:where|} T : class;

                                readonly record struct S<T, U>(T First, U Second) {|RH5110:where|} T : class where U : struct
                                {
                                    public bool Has => First != null;
                                }
                                """;
        const string fixedCode = """
                                 record struct R<T>
                                     where T : class;

                                 readonly record struct S<T, U>(T First, U Second)
                                     where T : class
                                     where U : struct
                                 {
                                     public bool Has => First != null;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the column of a clause is measured from the first token of a nested record struct, its first modifier: a
    /// clause in that column and one eight spaces right of it are reported and fixed, one four spaces right of it is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task ColumnOfAClauseIsMeasuredFromTheFirstModifierOfANestedRecordStruct(string endOfLine)
    {
        const string testCode = """
                                internal class Container
                                {
                                    public record struct A<T>(T Value)
                                    {|RH5110:where|} T : class;

                                    public record struct B<T>(T Value)
                                            {|RH5110:where|} T : class
                                    {
                                        public bool Has => true;
                                    }

                                    public record struct D<T>(T Value)
                                        where T : class;
                                }
                                """;
        const string fixedCode = """
                                 internal class Container
                                 {
                                     public record struct A<T>(T Value)
                                         where T : class;

                                     public record struct B<T>(T Value)
                                         where T : class
                                     {
                                         public bool Has => true;
                                     }

                                     public record struct D<T>(T Value)
                                         where T : class;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a second clause on the line of a correctly placed first clause is reported and moved onto its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-002")]
    [Requirement("RH5110-003")]
    public async Task SecondClauseBehindACorrectlyPlacedFirstClauseIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                record struct R<T, U>(T First, U Second)
                                    where T : class {|RH5110:where|} U : struct;
                                """;
        const string fixedCode = """
                                 record struct R<T, U>(T First, U Second)
                                     where T : class
                                     where U : struct;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a clause whose line also holds the opening brace, of a body on several lines or on one, is reported and gets
    /// no code fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task ClauseWithTheOpeningBraceOnItsLineIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                record struct E<T> {|RH5110:where|} T : class {
                                    public bool Has => true;
                                }

                                record struct F<T> {|RH5110:where|} T : class { }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a clause on its own line below an end-of-line comment or a directive is not reported in the right column, and
    /// is reported and fixed in another one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    public async Task ColumnOfAClauseIsJudgedBelowAnEndOfLineCommentAndADirective(string endOfLine)
    {
        const string testCode = """
                                record struct A<T> // a
                                    where T : class;

                                record struct B<T> // b
                                  {|RH5110:where|} T : class;

                                record struct C<T>
                                #pragma warning disable CS0168
                                    where T : class;

                                record struct D<T>
                                #pragma warning disable CS0168
                                  {|RH5110:where|} T : class;
                                """;
        const string fixedCode = """
                                 record struct A<T> // a
                                     where T : class;

                                 record struct B<T> // b
                                     where T : class;

                                 record struct C<T>
                                 #pragma warning disable CS0168
                                     where T : class;

                                 record struct D<T>
                                 #pragma warning disable CS0168
                                     where T : class;
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a line that starts with a comment in front of <c>where</c> is judged by the comment's column: four spaces
    /// right of the declaration it is not reported, in the declaration's column it is reported and the whole line moves
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-001")]
    [Requirement("RH5110-003")]
    [Requirement("SHARED-COMMENT-011")]
    public async Task ClauseBehindACommentThatStartsItsLineIsJudgedByTheColumnOfTheComment(string endOfLine)
    {
        const string testCode = """
                                record struct A<T>
                                    /* a */ where T : class;

                                record struct B<T>
                                /* b */ {|RH5110:where|} T : class;
                                """;
        const string fixedCode = """
                                 record struct A<T>
                                     /* a */ where T : class;

                                 record struct B<T>
                                     /* b */ where T : class;
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment between the type parameter list and the clause on the header line does not stop the report, and
    /// withholds the fix, which would change the comment's line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-006")]
    [Requirement("SHARED-FIX-017")]
    public async Task ClauseBehindACommentOnTheHeaderLineIsReportedWithoutCodeFix(string endOfLine)
    {
        const string testCode = """
                                record struct A<T> /* c */ {|RH5110:where|} T : class;
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a record struct whose first token stands directly behind comment text on its line is not reported, whichever
    /// token owns the comment
    /// </summary>
    /// <param name="textInFront">Text in front of the record struct on its line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("/* c */", DisplayName = "Block comment")]
    [DataRow("/** d */", DisplayName = "Documentation comment")]
    [DataRow("int _a; /* e */", DisplayName = "Block comment behind a field")]
    [DataRow("/* f\n       g */", DisplayName = "Last line of a multi-line comment")]
    [DataRow("int _a; /* h\n       i */", DisplayName = "Last line of a multi-line comment behind a field")]
    [Requirement("RH5110-006")]
    public async Task RecordStructDirectlyBehindCommentTextIsNotReported(string textInFront)
    {
        const string testCode = """
                                internal class Container
                                {
                                    TEXT record struct D<T> where T : class;
                                }
                                """;

        var source = testCode.Replace("TEXT", textInFront);

        await Verify(ConvertEndOfLine(source, "\n"));
        await Verify(ConvertEndOfLine(source, "\r\n"));
    }

    /// <summary>
    /// Verifies that a record struct behind a field on its line is reported, and that the fix gives it a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5110-003")]
    [Requirement("RH5110-006")]
    [Requirement("SHARED-FIX-007")]
    public async Task RecordStructBehindAFieldOnItsLineIsReportedAndGetsALineOfItsOwn(string endOfLine)
    {
        const string testCode = """
                                internal class Container
                                {
                                    int _a; record struct P<T>(T Value) {|RH5110:where|} T : class
                                    {
                                        public bool Has => true;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 internal class Container
                                 {
                                     int _a;
                                     record struct P<T>(T Value)
                                         where T : class
                                     {
                                         public bool Has => true;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal record struct First<T>(T Value) {|#0:where|} T : class;

                                internal record Second<T>(T Value) {|#1:where|} T : class;

                                internal struct Third<T> {|#2:where|} T : class
                                {
                                    public T Value;
                                }
                                """;
        const string fixedCode = """
                                 internal record struct First<T>(T Value)
                                     where T : class;

                                 internal record Second<T>(T Value)
                                     where T : class;

                                 internal struct Third<T>
                                     where T : class
                                 {
                                     public T Value;
                                 }
                                 """;

        // One Fix All application corrects the record struct together with the record class and the struct
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 3),
                                  test => test.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}