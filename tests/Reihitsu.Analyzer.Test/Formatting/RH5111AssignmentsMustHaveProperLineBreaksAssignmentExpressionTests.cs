using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5111AssignmentsMustHaveProperLineBreaksAnalyzer"/> on assignment expressions with every operator and in every place, nested in a declaration or in each other included
/// </summary>
[TestClass]
public class RH5111AssignmentsMustHaveProperLineBreaksAssignmentExpressionTests : BatchCodeFixTestsBase<RH5111AssignmentsMustHaveProperLineBreaksAnalyzer, RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// The place of the assignment in a document
    /// </summary>
    private const string Placeholder = "{0}";

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies the spec example: an operator below its target is reported for an assignment that is the value of a declaration's <c>=</c>, of another assignment, or of an argument, and for compound assignments, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleOperatorBelowItsTargetIsReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    static int s;
                                    static int F = {|RH5111:s
                                        = 1|};

                                    int P { get; } = {|RH5111:s
                                        = 2|};

                                    void M(int x, int? n)
                                    {
                                        int y;
                                        int z;

                                        var b = {|RH5111:y
                                            = 4|};
                                        y = {|RH5111:z
                                            = 5|};
                                        N({|RH5111:y
                                            = 6|});
                                        for (var i = {|RH5111:y
                                                 = 0|}; i < 1; {|RH5111:i
                                                 += 1|})
                                        {
                                        }

                                        {|RH5111:x
                                            += 1|};
                                        {|RH5111:n
                                            ??= 1|};
                                        var c = {|RH5111:x
                                            <<= 1|};
                                        N({|RH5111:x
                                            -= 1|});
                                    }

                                    int N(int v) => {|RH5111:s
                                        |= v|};
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: a nested and a compound assignment on one line and a wrapped binary operator are not reported, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleAssignmentsOnOneLineAndAWrappedBinaryOperatorAreNotReported(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        int y;
                                        var d = y = 6;
                                        x += 1;
                                        x = x
                                            + 1;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: a value below its operator is reported for an assignment that is the value of a declaration's <c>=</c> and for compound assignments, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleValueBelowItsOperatorIsReported(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    static int s;
                                    static int F = {|RH5111:s =
                                        1|};

                                    int P { get; } = {|RH5111:s =
                                        2|};

                                    void M(int x, string t)
                                    {
                                        int y;

                                        var b = {|RH5111:y =
                                            4|};
                                        {|RH5111:x +=
                                            1|};
                                        {|RH5111:t ??=
                                            """
                                            a
                                            """|};
                                        var c = {|RH5111:x +=
                                            1|};
                                    }
                                }
                                """";

        await Verify(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: a wrapped declarator and the wrapped assignment that is its value are each reported, and the fix of the declarator corrects both, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleDeclaratorAndTheAssignmentThatIsItsValueAreReportedAndFixedTogether(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        int x;
                                        var {|RH5111:c
                                            = {|RH5111:x
                                            = 4|}|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         int x;
                                         var c = x = 4;
                                     }
                                 }
                                 """;

        await VerifyOneFixCorrectsEveryDiagnostic(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: the fix of an assignment that is the value of a declaration's <c>=</c> leaves the declaration as written, the two spaces behind its type included, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixLeavesTheDeclarationAroundTheAssignmentAsWritten(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    static int s;
                                    static int F = {|RH5111:s
                                        = 1|};

                                    int P { get; } = {|RH5111:s =
                                        2|};

                                    void M()
                                    {
                                        int x;
                                        int  b = {|RH5111:x =
                                            4|};
                                        for (int i = {|RH5111:x
                                                 = 0|}; i < 1; i++)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     static int s;
                                     static int F = s = 1;

                                     int P { get; } = s = 2;

                                     void M()
                                     {
                                         int x;
                                         int  b = x = 4;
                                         for (int i = x = 0; i < 1; i++)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: the fix joins compound assignments, and the other lines of a multi-line value follow its first line, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixLaysOutCompoundAssignments(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    event EventHandler E;

                                    void M(int x, int? n)
                                    {
                                        {|RH5111:x
                                            += 1|};
                                        {|RH5111:n ??=
                                            1|};
                                        {|RH5111:E +=
                                            (o, e) =>
                                            {
                                                x = 1;
                                            }|};
                                        {|RH5111:x +=
                                            N(1,
                                              2)|};
                                    }

                                    int N(int a, int b) => a + b;
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     event EventHandler E;

                                     void M(int x, int? n)
                                     {
                                         x += 1;
                                         n ??= 1;
                                         E += (o, e) =>
                                              {
                                                  x = 1;
                                              };
                                         x += N(1,
                                                2);
                                     }

                                     int N(int a, int b) => a + b;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies for the simple and every arithmetic assignment operator that an assignment is reported and joined whichever side of
    /// the operator holds the line break, as a statement and as the value of a declaration's <c>=</c>, and that the one-line forms
    /// next to it are not reported, under LF and CRLF
    /// </summary>
    /// <param name="assignmentOperator">The assignment operator</param>
    /// <param name="type">The type of the target</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("=", "int")]
    [DataRow("+=", "int")]
    [DataRow("-=", "int")]
    [DataRow("*=", "int")]
    [DataRow("/=", "int")]
    [DataRow("%=", "int")]
    public async Task SimpleAndEveryArithmeticAssignmentIsReportedAndJoined(string assignmentOperator, string type)
    {
        await VerifyOperatorIsReportedAndJoined(assignmentOperator, type);
    }

    /// <summary>
    /// Verifies for every bitwise and shift assignment operator that an assignment is reported and joined whichever side of the
    /// operator holds the line break, as a statement and as the value of a declaration's <c>=</c>, and that the one-line forms next
    /// to it are not reported, under LF and CRLF
    /// </summary>
    /// <param name="assignmentOperator">The assignment operator</param>
    /// <param name="type">The type of the target</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("&=", "int")]
    [DataRow("|=", "int")]
    [DataRow("^=", "int")]
    [DataRow("<<=", "int")]
    [DataRow(">>=", "int")]
    [DataRow(">>>=", "int")]
    public async Task EveryBitwiseAndShiftAssignmentIsReportedAndJoined(string assignmentOperator, string type)
    {
        await VerifyOperatorIsReportedAndJoined(assignmentOperator, type);
    }

    /// <summary>
    /// Verifies for the null-coalescing assignment operator that an assignment is reported and joined whichever side of the operator
    /// holds the line break, as a statement and as the value of a declaration's <c>=</c>, and that the one-line forms next to it are
    /// not reported, under LF and CRLF
    /// </summary>
    /// <param name="assignmentOperator">The assignment operator</param>
    /// <param name="type">The type of the target</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("??=", "int?")]
    public async Task NullCoalescingAssignmentIsReportedAndJoined(string assignmentOperator, string type)
    {
        await VerifyOperatorIsReportedAndJoined(assignmentOperator, type);
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined as a statement, as the value of an assignment or a
    /// declaration, and as the operand of <c>throw</c>, and that the code around them stays as written, under LF and CRLF
    /// </summary>
    /// <param name="position">The statement with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("{0};", "x", "+=", "1", DisplayName = "Statement")]
    [DataRow("y = {0};", "x", "+=", "1", DisplayName = "Value of a simple assignment")]
    [DataRow("y += {0};", "x", "+=", "1", DisplayName = "Value of a compound assignment")]
    [DataRow("var b = {0};", "x", "+=", "1", DisplayName = "Value of a local declaration")]
    [DataRow("int a = 2, b = {0};", "x", "+=", "1", DisplayName = "Value of a second declarator")]
    [DataRow("using var b = {0};", "d", "??=", "stream", DisplayName = "Value of a using declaration")]
    [DataRow("using (var b = {0}) { }", "d", "??=", "stream", DisplayName = "Value of a using statement's declaration")]
    [DataRow("throw {0};", "e", "??=", "error", DisplayName = "Operand of a throw statement")]
    public async Task AssignmentAsAStatementOrTheValueOfOneIsReportedAndJoined(string position, string target, string compoundOperator, string value)
    {
        await VerifyPositionInAStatement(position, target, compoundOperator, value);
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined in every place of the header of a loop, and that the
    /// code around them stays as written, under LF and CRLF
    /// </summary>
    /// <param name="position">The statement with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("for (var i = {0}; i < 1; i++) { }", "x", "+=", "1", DisplayName = "Value of a for declaration")]
    [DataRow("for ({0}; y < 1; y++) { }", "x", "+=", "1", DisplayName = "Initializer of a for header")]
    [DataRow("for (; {0};) { }", "f", "|=", "true", DisplayName = "Condition of a for header")]
    [DataRow("for (; y < 1; {0}) { }", "x", "+=", "1", DisplayName = "Incrementor of a for header")]
    [DataRow("while ({0}) { }", "f", "|=", "true", DisplayName = "Condition of a while statement")]
    [DataRow("do { } while ({0});", "f", "|=", "true", DisplayName = "Condition of a do statement")]
    [DataRow("foreach (var i in {0}) { }", "v", "??=", "values", DisplayName = "Expression of a foreach statement")]
    public async Task AssignmentInTheHeaderOfALoopIsReportedAndJoined(string position, string target, string compoundOperator, string value)
    {
        await VerifyPositionInAStatement(position, target, compoundOperator, value);
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined in the header of a statement that is no loop, a case
    /// label and a catch clause included, and that the code around them stays as written, under LF and CRLF
    /// </summary>
    /// <param name="position">The statement with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("if ({0}) { }", "f", "|=", "true", DisplayName = "Condition of an if statement")]
    [DataRow("switch ({0}) { default: break; }", "x", "+=", "1", DisplayName = "Expression of a switch statement")]
    [DataRow("switch (y) { case 1 when {0}: break; }", "f", "|=", "true", DisplayName = "Guard of a case label")]
    [DataRow("lock ({0}) { }", "o", "??=", "other", DisplayName = "Expression of a lock statement")]
    [DataRow("using ({0}) { }", "d", "??=", "stream", DisplayName = "Expression of a using statement")]
    [DataRow("try { } catch (Exception) when ({0}) { }", "f", "|=", "true", DisplayName = "Filter of a catch clause")]
    public async Task AssignmentInTheHeaderOfAnotherStatementIsReportedAndJoined(string position,
                                                                                 string target,
                                                                                 string compoundOperator,
                                                                                 string value)
    {
        await VerifyPositionInAStatement(position, target, compoundOperator, value);
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined in the body of a local function, a lambda, and an
    /// anonymous method, and that the code around them stays as written, under LF and CRLF
    /// </summary>
    /// <param name="position">The statement with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("int L() => {0};", "x", "+=", "1", DisplayName = "Arrow body of a local function")]
    [DataRow("Func<int> g = () => {0};", "x", "+=", "1", DisplayName = "Arrow body of a lambda")]
    [DataRow("Action g = () => { {0}; };", "x", "+=", "1", DisplayName = "Block of a lambda")]
    [DataRow("Action g = delegate { {0}; };", "x", "+=", "1", DisplayName = "Block of an anonymous method")]
    public async Task AssignmentInTheBodyOfAFunctionInAStatementIsReportedAndJoined(string position,
                                                                                    string target,
                                                                                    string compoundOperator,
                                                                                    string value)
    {
        await VerifyPositionInAStatement(position, target, compoundOperator, value);
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined as an argument and in parentheses, and that the code
    /// around them stays as written, under LF and CRLF
    /// </summary>
    /// <param name="position">The statement with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("N({0}, 2);", "x", "+=", "1", DisplayName = "Argument")]
    [DataRow("N(v: {0}, w: 2);", "x", "+=", "1", DisplayName = "Named argument")]
    [DataRow("y = values[{0}];", "x", "+=", "1", DisplayName = "Argument of an element access")]
    [DataRow("var c = new C({0});", "x", "+=", "1", DisplayName = "Argument of an object creation")]
    [DataRow("y = ({0}) + 2;", "x", "+=", "1", DisplayName = "Parentheses")]
    [DataRow("var s = ({0}).ToString();", "x", "+=", "1", DisplayName = "Parentheses in front of a member access")]
    public async Task AssignmentAsAnArgumentOrInParenthesesIsReportedAndJoined(string position, string target, string compoundOperator, string value)
    {
        await VerifyPositionInAStatement(position, target, compoundOperator, value);
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined in an arm of a switch expression, a branch of a
    /// conditional expression, an interpolation, and <c>checked</c>, and that the code around them stays as written, under LF and
    /// CRLF
    /// </summary>
    /// <param name="position">The statement with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("var s = y switch { _ => {0} };", "x", "+=", "1", DisplayName = "Arm of a switch expression")]
    [DataRow("var s = flag ? {0} : 2;", "x", "+=", "1", DisplayName = "First branch of a conditional expression")]
    [DataRow("var s = flag ? 2 : {0};", "x", "+=", "1", DisplayName = "Second branch of a conditional expression")]
    [DataRow("var s = $\"{{0}}\";", "x", "+=", "1", DisplayName = "Interpolation")]
    [DataRow("var s = $\"\"\"\n                a {{0}} b\n                \"\"\";", "x", "+=", "1", DisplayName = "Interpolation of a raw string")]
    [DataRow("var s = checked({0});", "x", "+=", "1", DisplayName = "Operand of checked")]
    public async Task AssignmentInsideAnotherExpressionIsReportedAndJoined(string position, string target, string compoundOperator, string value)
    {
        await VerifyPositionInAStatement(position, target, compoundOperator, value);
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined in an element of a tuple or a collection, in the
    /// size of an array, and in an object initializer, and that the code around them stays as written, under LF and CRLF
    /// </summary>
    /// <param name="position">The statement with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("var s = ({0}, 1);", "x", "+=", "1", DisplayName = "Tuple element")]
    [DataRow("int[] s = [{0}, 2];", "x", "+=", "1", DisplayName = "Element of a collection expression")]
    [DataRow("int[] s = [.. {0}];", "v", "??=", "values", DisplayName = "Spread element")]
    [DataRow("var s = new[] { {0}, 2 };", "x", "+=", "1", DisplayName = "Element of an array initializer")]
    [DataRow("var s = new int[{0}];", "x", "+=", "1", DisplayName = "Size of an array")]
    [DataRow("Span<int> s = stackalloc int[{0}];", "x", "+=", "1", DisplayName = "Size of a stackalloc")]
    [DataRow("var s = new { A = {0} };", "x", "+=", "1", DisplayName = "Member of an anonymous object")]
    [DataRow("var s = new C(1) { P = {0} };", "x", "+=", "1", DisplayName = "Value of a member in an object initializer")]
    [DataRow("var s = new C(1) { [{0}] = 2 };", "x", "+=", "1", DisplayName = "Index in an object initializer")]
    [DataRow("var s = record with { P = {0} };", "x", "+=", "1", DisplayName = "Value of a member in a with expression")]
    public async Task AssignmentInAnElementASizeOrAnInitializerIsReportedAndJoined(string position,
                                                                                   string target,
                                                                                   string compoundOperator,
                                                                                   string value)
    {
        await VerifyPositionInAStatement(position, target, compoundOperator, value);
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined in a <c>where</c>, an <c>orderby</c>, a <c>let</c>, and a <c>select</c>
    /// clause of a query, and that the code around them stays as written, under LF and CRLF
    /// </summary>
    /// <param name="position">The statement with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("var s = from i in values where {0} select i;", "f", "|=", "true", DisplayName = "Where clause")]
    [DataRow("var s = from i in values orderby {0} select i;", "x", "+=", "1", DisplayName = "Orderby clause")]
    [DataRow("var s = from i in values let w = {0} select w;", "x", "+=", "1", DisplayName = "Let clause")]
    [DataRow("var s = from i in values select {0};", "x", "+=", "1", DisplayName = "Select clause")]
    public async Task AssignmentInAQueryClauseIsReportedAndJoined(string position, string target, string compoundOperator, string value)
    {
        await VerifyPositionInAStatement(position, target, compoundOperator, value);
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined as the initial value of a field, an event, and a
    /// property, and that the code around them stays as written, under LF and CRLF
    /// </summary>
    /// <param name="position">The member with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("static int F = {0};", "x", "+=", "1", DisplayName = "Value of a field")]
    [DataRow("static int F = 2, G = {0};", "x", "+=", "1", DisplayName = "Value of a second field declarator")]
    [DataRow("static event Action E = {0};", "h", "+=", "handler", DisplayName = "Value of an event field")]
    [DataRow("int Q { get; } = {0};", "x", "+=", "1", DisplayName = "Value of a property")]
    public async Task AssignmentAsTheInitialValueOfAMemberIsReportedAndJoined(string position, string target, string compoundOperator, string value)
    {
        await VerifyPositionInAMember(position, target, compoundOperator, value);
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined in the arrow body of a method, a property, an accessor, an
    /// operator, and a constructor, and that the code around them stays as written, under LF and CRLF
    /// </summary>
    /// <param name="position">The member with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("int Q() => {0};", "x", "+=", "1", DisplayName = "Arrow body of a method")]
    [DataRow("int Q => {0};", "x", "+=", "1", DisplayName = "Arrow body of a property")]
    [DataRow("int Q { get => {0}; }", "x", "+=", "1", DisplayName = "Arrow body of an accessor")]
    [DataRow("public static int operator +(C c) => {0};", "x", "+=", "1", DisplayName = "Arrow body of an operator")]
    [DataRow("C() => {0};", "x", "+=", "1", DisplayName = "Arrow body of a constructor")]
    public async Task AssignmentInTheArrowBodyOfAMemberIsReportedAndJoined(string position, string target, string compoundOperator, string value)
    {
        await VerifyPositionInAMember(position, target, compoundOperator, value);
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined in a constructor initializer and as the operand of
    /// <c>return</c> and <c>yield return</c>, and that the code around them stays as written, under LF and CRLF
    /// </summary>
    /// <param name="position">The member with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("C() : this({0}) { }", "x", "+=", "1", DisplayName = "Argument of a constructor initializer")]
    [DataRow("int Q() { return {0}; }", "x", "+=", "1", DisplayName = "Return statement")]
    [DataRow("IEnumerable<int> Q() { yield return {0}; }", "x", "+=", "1", DisplayName = "Yield return statement")]
    public async Task AssignmentInAConstructorInitializerOrAReturnIsReportedAndJoined(string position,
                                                                                      string target,
                                                                                      string compoundOperator,
                                                                                      string value)
    {
        await VerifyPositionInAMember(position, target, compoundOperator, value);
    }

    /// <summary>
    /// Verifies that a member of a <c>with</c> expression, a <c>ref</c> assignment, and a deconstruction are reported and joined, under LF and CRLF
    /// </summary>
    /// <param name="construct">The statement with the markup of its diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-001")]
    [Requirement("RH5111-002")]
    [Requirement("RH5111-004")]
    [DataRow("var s = record with { {|RH5111:P\n            = 1|} };", "var s = record with { P = 1 };", DisplayName = "Member of a with expression")]
    [DataRow("ref var r = ref x; {|RH5111:r =\n            ref values[0]|};", "ref var r = ref x; r = ref values[0];", DisplayName = "Ref assignment")]
    [DataRow("{|RH5111:(x, y)\n            = (1, 2)|};", "(x, y) = (1, 2);", DisplayName = "Deconstruction")]
    public async Task AssignmentWithoutACompoundFormIsReportedAndJoined(string construct, string expected)
    {
        await VerifyCodeFixWithEndOfLine(InMethod(construct), InMethod(expected), "\n");
        await VerifyCodeFixWithEndOfLine(InMethod(construct), InMethod(expected), "\r\n");
    }

    /// <summary>
    /// Verifies that a line break behind the <c>ref</c> of a value, which starts on the line of the operator, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-002")]
    public async Task LineBreakBehindTheRefOfTheValueIsNotReported()
    {
        await Verify(InMethod("ref var r = ref x; r = ref\n            values[0];"));
    }

    /// <summary>
    /// Verifies that the wrapped <c>=</c> of a construct that is no assignment is not reported
    /// </summary>
    /// <param name="source">The document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { object M() => new { A\n    = 1 }; }", DisplayName = "Member of an anonymous object")]
    [DataRow("using System.Linq;\nclass C { object M(int[] v) => from i in v let z\n    = i select z; }", DisplayName = "Let clause")]
    [DataRow("using T\n    = System.Int32;\nclass C { T F; }", DisplayName = "Using alias")]
    [DataRow("using System;\n[AttributeUsage(AttributeTargets.All, AllowMultiple\n    = true)]\nclass C : Attribute { }", DisplayName = "Named argument of an attribute")]
    public async Task WrappedEqualsSignOfAConstructThatIsNoAssignmentIsNotReported(string source)
    {
        await Verify(source);
    }

    /// <summary>
    /// Verifies that wrapped assignments nested in each other or in a wrapped declarator get one diagnostic each, and that the outer fix and one Fix All correct all of them, under LF and CRLF
    /// </summary>
    /// <param name="construct">The statement with the markup of its diagnostics</param>
    /// <param name="expected">The statement after the outer fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-003")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("var {|RH5111:c\n            = {|RH5111:x\n            = 4|}|};", "var c = x = 4;", DisplayName = "Declarator, simple")]
    [DataRow("var {|RH5111:c =\n            {|RH5111:x\n            += 4|}|};", "var c = x += 4;", DisplayName = "Declarator, compound")]
    [DataRow("{|RH5111:x +=\n            {|RH5111:y -=\n            3|}|};", "x += y -= 3;", DisplayName = "Compound in compound")]
    [DataRow("var d = {|RH5111:x +=\n            {|RH5111:y =\n            3|}|};", "var d = x += y = 3;", DisplayName = "Simple in compound in a declaration")]
    [DataRow("{|RH5111:x =\n            {|RH5111:y =\n            {|RH5111:z =\n            4|}|}|};", "x = y = z = 4;", DisplayName = "Three simple assignments")]
    public async Task OuterFixCorrectsEveryNestedAssignment(string construct, string expected)
    {
        await VerifyOneFixCorrectsEveryDiagnostic(InMethod(construct), InMethod(expected), "\n");
        await VerifyOneFixCorrectsEveryDiagnostic(InMethod(construct), InMethod(expected), "\r\n");
    }

    /// <summary>
    /// Verifies that the fix of an assignment that is the value of a wrapped construct leaves that construct as written, so it stays reported, under LF and CRLF
    /// </summary>
    /// <param name="construct">The statement</param>
    /// <param name="expected">The statement after the inner fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("var c\n            = x\n            = 4;", "var c\n            = x = 4;", DisplayName = "Declarator")]
    [DataRow("y -=\n            x\n            += 4;", "y -=\n            x += 4;", DisplayName = "Compound assignment")]
    public async Task InnerFixLeavesTheWrappedConstructAroundItAsWritten(string construct, string expected)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var actual = await TryApplyCodeFixAtAsync(ConvertEndOfLine(InMethod(construct), endOfLine),
                                                      RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId,
                                                      static root => root.DescendantNodes()
                                                                         .OfType<AssignmentExpressionSyntax>()
                                                                         .Single(assignment => assignment.Left is IdentifierNameSyntax { Identifier.ValueText: "x" })
                                                                         .GetLocation());

            Assert.AreEqual(ConvertEndOfLine(InMethod(expected), endOfLine), actual);
        }
    }

    /// <summary>
    /// Verifies that the fix of an assignment leaves the statements and the members on its line where they stand, a property behind the reported one included, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixLeavesTheCodeOnTheLineOfTheAssignmentAsWritten(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    static int s;

                                    int A { get; } = {|RH5111:s
                                        = 1|}; int B { get; } = s = 2;

                                    void M(int x, int y)
                                    {
                                        y = 1; {|RH5111:x
                                            += 1|}; y = 2;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     static int s;

                                     int A { get; } = s = 1; int B { get; } = s = 2;

                                     void M(int x, int y)
                                     {
                                         y = 1; x += 1; y = 2;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an assignment with a value that spans several lines gives the layout that formatting the document gives, for a compound assignment
    /// and for a simple and a compound assignment that is the value of a declaration's <c>=</c>, under LF and CRLF
    /// </summary>
    /// <param name="type">The type of the target</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [DataRow("int", "+=", "Sum(1,\n2)", DisplayName = "Call")]
    [DataRow("C", "??=", "new C\n{\nP = 1\n}", DisplayName = "Object creation")]
    [DataRow("int", "+=", "flag\n? 1\n: 2", DisplayName = "Conditional expression")]
    [DataRow("int", "-=", "number switch\n{\n1 => 2,\n_ => 3\n}", DisplayName = "Switch expression")]
    [DataRow("C", "??=", "Get(1).Get(2)\n.Get(3)\n.Get(4)", DisplayName = "Fluent chain")]
    [DataRow("string", "+=", "\"\"\"\n            a\n            \"\"\"", DisplayName = "Raw string")]
    [DataRow("Func<int>", "+=", "() =>\n{\nreturn 1;\n}", DisplayName = "Lambda")]
    [DataRow("Func<int>", "+=", "delegate\n{\nreturn 1;\n}", DisplayName = "Anonymous method")]
    [DataRow("int[]", "??=", "[\n1,\n2\n]", DisplayName = "Collection expression")]
    [DataRow("int", "*=", "number\n+ 1", DisplayName = "Operator chain")]
    public async Task FixOfAMultiLineValueMatchesFormattingTheDocument(string type, string compoundOperator, string value)
    {
        string[] statements = [
                                  $$"""{|RH5111:target {{compoundOperator}}{{"\n"}}            {{value}}|};""",
                                  $$"""var b = {|RH5111:target{{"\n"}}            {{compoundOperator}} {{value}}|};""",
                                  $$"""var b = {|RH5111:target ={{"\n"}}            {{value}}|};"""
                              ];

        foreach (var statement in statements)
        {
            var testData = $$"""
                             using System;

                             class C
                             {
                                 int P { get; set; }

                                 C Get(int index)
                                 {
                                     return this;
                                 }

                                 int Sum(int first, int second)
                                 {
                                     return first + second;
                                 }

                                 void M({{type}} target, int number, bool flag)
                                 {
                                     {{statement}}
                                 }
                             }
                             """;

            await VerifyCodeFixMatchesFormatter(ConvertEndOfLine(testData, "\n"));
            await VerifyCodeFixMatchesFormatter(ConvertEndOfLine(testData, "\r\n"));
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Puts a member into a class that declares the targets and values of the assignments
    /// </summary>
    /// <param name="member">The member, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string InClass(string member)
    {
        return $$"""
                 using System;
                 using System.Collections.Generic;
                 using System.IO;
                 using System.Linq;

                 record R(int P);

                 class C
                 {
                     static int x;
                     static bool f;
                     static object o, other = new();
                     static Stream d, stream = Stream.Null;
                     static int[] v, values = [1];
                     static Exception e, error = new();
                     static Action h, handler;

                     C(int v)
                     {
                     }

                     int P { get; set; }

                     int this[int index] { get => 0; set { } }

                     static int N(int v, int w) => v;

                     {{member}}
                 }
                 """;
    }

    /// <summary>
    /// Puts a statement into a method of the class of <see cref="InClass"/>
    /// </summary>
    /// <param name="statement">The statement, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string InMethod(string statement)
    {
        return InClass($$"""
                         static void M(int y, int z, bool flag, R record)
                             {
                                 {{statement}}
                             }
                         """);
    }

    /// <summary>
    /// Verifies under LF and CRLF that an assignment is reported and joined in a place, with the line break in front of its operator and behind it
    /// </summary>
    /// <param name="document">The document with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="assignmentOperator">The assignment operator</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyPosition(string document, string target, string assignmentOperator, string value)
    {
        var fixedData = document.Replace(Placeholder, $"{target} {assignmentOperator} {value}", StringComparison.Ordinal);
        var operatorWrapped = document.Replace(Placeholder,
                                               $$"""{|RH5111:{{target}}{{"\n"}}                {{assignmentOperator}} {{value}}|}""",
                                               StringComparison.Ordinal);
        var valueWrapped = document.Replace(Placeholder,
                                            $$"""{|RH5111:{{target}} {{assignmentOperator}}{{"\n"}}                {{value}}|}""",
                                            StringComparison.Ordinal);

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyCodeFixWithEndOfLine(operatorWrapped, fixedData, endOfLine);
            await VerifyCodeFixWithEndOfLine(valueWrapped, fixedData, endOfLine);
        }
    }

    /// <summary>
    /// Verifies that the first fix and one Fix All each correct every diagnostic of a document
    /// </summary>
    /// <param name="source">The document with the markup of its diagnostics</param>
    /// <param name="fixedSource">The document after the first fix</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyOneFixCorrectsEveryDiagnostic(string source, string fixedSource, string endOfLine)
    {
        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);
        var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);

        await Verify(sourceWithEndOfLine,
                     fixedSourceWithEndOfLine,
                     static test =>
                            {
                                test.NumberOfIncrementalIterations = 1;
                                test.NumberOfFixAllIterations = 1;
                            });

        Assert.AreEqual(fixedSourceWithEndOfLine, await ApplyCodeFixAsync(RemoveMarkup(sourceWithEndOfLine)));
    }

    /// <summary>
    /// Verifies for an assignment operator that an assignment is reported and joined whichever side of the operator holds the line
    /// break, as a statement and as the value of a declaration's <c>=</c>, and that the one-line forms next to it are not reported,
    /// under LF and CRLF
    /// </summary>
    /// <param name="assignmentOperator">The assignment operator</param>
    /// <param name="type">The type of the target</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyOperatorIsReportedAndJoined(string assignmentOperator, string type)
    {
        var testData = $$"""
                         class C
                         {
                             void M({{type}} x)
                             {
                                 {|RH5111:x
                                     {{assignmentOperator}} 1|};
                                 {|RH5111:x {{assignmentOperator}}
                                     1|};
                                 {|RH5111:x
                                     {{assignmentOperator}}
                                     1|};
                                 x {{assignmentOperator}} 1;
                                 var a = {|RH5111:x
                                     {{assignmentOperator}} 1|};
                                 var b = {|RH5111:x {{assignmentOperator}}
                                     1|};
                                 var c = {|RH5111:x
                                     {{assignmentOperator}}
                                     1|};
                                 var d = x {{assignmentOperator}} 1;
                             }
                         }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              void M({{type}} x)
                              {
                                  x {{assignmentOperator}} 1;
                                  x {{assignmentOperator}} 1;
                                  x {{assignmentOperator}} 1;
                                  x {{assignmentOperator}} 1;
                                  var a = x {{assignmentOperator}} 1;
                                  var b = x {{assignmentOperator}} 1;
                                  var c = x {{assignmentOperator}} 1;
                                  var d = x {{assignmentOperator}} 1;
                              }
                          }
                          """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, "\n");
        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, "\r\n");
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined in the given statement, under LF and CRLF
    /// </summary>
    /// <param name="position">The statement with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyPositionInAStatement(string position, string target, string compoundOperator, string value)
    {
        await VerifyPosition(InMethod(position), target, "=", value);
        await VerifyPosition(InMethod(position), target, compoundOperator, value);
    }

    /// <summary>
    /// Verifies that a simple and a compound assignment are reported and joined in the given member, under LF and CRLF
    /// </summary>
    /// <param name="position">The member with the place of the assignment</param>
    /// <param name="target">The target of the assignment</param>
    /// <param name="compoundOperator">A compound operator the target takes</param>
    /// <param name="value">The value of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyPositionInAMember(string position, string target, string compoundOperator, string value)
    {
        await VerifyPosition(InClass(position), target, "=", value);
        await VerifyPosition(InClass(position), target, compoundOperator, value);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    static int s;
                                    static int F = {|#0:s
                                        = 1|};

                                    void M(int x)
                                    {
                                        int y;
                                        int {|#1:a
                                            = {|#2:y
                                            = 1|}|}, b = {|#3:y
                                            += 2|};
                                        {|#4:x +=
                                            {|#5:y -=
                                            3|}|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     static int s;
                                     static int F = s = 1;

                                     void M(int x)
                                     {
                                         int y;
                                         int a = y = 1, b = y += 2;
                                         x += y -= 3;
                                     }
                                 }
                                 """;

        // Verifies that one Fix All corrects nested assignments, a declarator and the assignment that is its value, and compound assignments together
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat, 6),
                                  static config =>
                                         {
                                             config.NumberOfIncrementalIterations = 4;
                                             config.NumberOfFixAllIterations = 1;
                                         });
    }

    #endregion // BatchCodeFixTestsBase
}