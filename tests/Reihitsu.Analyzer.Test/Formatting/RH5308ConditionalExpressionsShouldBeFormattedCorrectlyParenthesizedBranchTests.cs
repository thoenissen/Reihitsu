using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer"/> and <see cref="RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider"/> on a conditional expression in parentheses that is a branch of another one
/// </summary>
[TestClass]
public class RH5308ConditionalExpressionsShouldBeFormattedCorrectlyParenthesizedBranchTests : BatchCodeFixTestsBase<RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer, RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Fields

    /// <summary>
    /// The line endings
    /// </summary>
    private static readonly string[] _lineEndings = ["\n", "\r\n"];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Puts members into a class that also holds the method <c>N</c>, which the members may call
    /// </summary>
    /// <param name="members">The members, without the indentation of the class body</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string InClass(string members)
    {
        return $"class C\n{{\n{Indent(members)}\n\n    int N(int i, int j = 0)\n    {{\n        return i;\n    }}\n}}";
    }

    /// <summary>
    /// Puts statements into a method of a class
    /// </summary>
    /// <param name="statements">The statements, without the indentation of the method body</param>
    /// <returns>The source text, with LF line endings</returns>
    private static string InMethod(string statements)
    {
        return InClass($"void M(bool a, bool b, int i)\n{{\n{Indent(statements)}\n}}");
    }

    /// <summary>
    /// Indents each line by one level, apart from blank lines and directives
    /// </summary>
    /// <param name="text">The text</param>
    /// <returns>The indented text, with LF line endings</returns>
    private static string Indent(string text)
    {
        var lines = ConvertEndOfLine(text, "\n").Split('\n');

        for (var index = 0; index < lines.Length; index++)
        {
            if (lines[index].Length > 0 && lines[index][0] != '#')
            {
                lines[index] = $"    {lines[index]}";
            }
        }

        return string.Join('\n', lines);
    }

    /// <summary>
    /// Verifies that a one-line conditional in parentheses in a branch of the given member is reported and fixed, under LF and CRLF
    /// </summary>
    /// <param name="member">The member, with markup for the expected diagnostic</param>
    /// <param name="expected">The member after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyConditionalInParenthesesIsFixedInAMember(string member, string expected)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyCodeFixWithEndOfLine(InClass(member), InClass(expected), endOfLine);
        }
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: a branch that is a one-line conditional in one or several pairs of parentheses, at any depth, is reported, and the fix spreads it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleOneLineConditionalInParenthesesInABranchIsReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, bool c)
                                {
                                    var x = a
                                                ? (b {|RH5308:?|} 1 : 2)
                                                : 3;
                                    var y = a
                                                ? 1
                                                : (b {|RH5308:?|} 2 : 3);
                                    var z = a
                                                ? ((b {|RH5308:?|} 1 : 2))
                                                : 3;
                                    var w = a
                                                ? (b
                                                       ? (c {|RH5308:?|} 1 : 2)
                                                       : 3)
                                                : 4;
                                }
                                """;
        const string fixedCode = """
                                 void M(bool a, bool b, bool c)
                                 {
                                     var x = a
                                                 ? (b
                                                        ? 1
                                                        : 2)
                                                 : 3;
                                     var y = a
                                                 ? 1
                                                 : (b
                                                        ? 2
                                                        : 3);
                                     var z = a
                                                 ? ((b
                                                         ? 1
                                                         : 2))
                                                 : 3;
                                     var w = a
                                                 ? (b
                                                        ? (c
                                                               ? 1
                                                               : 2)
                                                        : 3)
                                                 : 4;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(InClass(testCode), InClass(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a one-line conditional that is only a piece of a branch, or that lies in the condition, is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleConditionalThatIsAPieceOfABranchOrLiesInTheConditionIsNotReported(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, bool c)
                                {
                                    var x = a
                                                ? (b ? 1 : 2) + 1
                                                : 3;
                                    var y = a
                                                ? N(b ? 1 : 2)
                                                : 3;
                                    var z = a
                                                ? (int)(b ? 1 : 2)
                                                : 3;
                                    var w = (a ? b : c)
                                                ? 1
                                                : 2;
                                    System.Func<int> f = a
                                                             ? () => b ? 1 : 2
                                                             : null;
                                }
                                """;

        await Verify(ConvertEndOfLine(InClass(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies that a one-line conditional is not reported when anything other than parentheses stands between it and the branch
    /// </summary>
    /// <param name="branch">The branch</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [DataRow("checked(b ? 1 : 2)", DisplayName = "In a checked expression")]
    [DataRow("(b ? \"1\" : null)!", DisplayName = "In front of a null-forgiving operator")]
    [DataRow("((b ? 1 : 2) + 1)", DisplayName = "Operand inside the parentheses")]
    [DataRow("(b ? \"1\" : \"2\").Length", DisplayName = "In front of a member access")]
    [DataRow("-(b ? 1 : 2)", DisplayName = "Operand of a unary operator")]
    [DataRow("(b ? \"1\" : null) ?? \"2\"", DisplayName = "Operand of a null-coalescing operator")]
    [DataRow("$\"{(b ? 1 : 2)}\"", DisplayName = "In an interpolation hole")]
    public async Task ConditionalInParenthesesThatIsAPieceOfABranchIsNotReported(string branch)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await Verify(ConvertEndOfLine(InMethod($"var x = a\n            ? {branch}\n            : default;"), endOfLine));
        }
    }

    /// <summary>
    /// Verifies the specification example: the operators of a conditional in parentheses stand four columns to the right of its own condition, and those of a conditional nested in it without parentheses one level further
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-002")]
    [Requirement("RH5308-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleConditionalInParenthesesTakesItsColumnsFromItsOwnCondition(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, bool c)
                                {
                                    var x = a
                                                ? 1
                                                : (b
                                                    {|RH5308:?|} 2
                                                    : 3);
                                    var y = a
                                                ? 1
                                                : (b
                                                       ? 2
                                                       : 3);
                                    var z = a
                                                ? 1
                                                : (b
                                                       ? 2
                                                       : c
                                                           ? 3
                                                           : 4);
                                }
                                """;
        const string fixedCode = """
                                 void M(bool a, bool b, bool c)
                                 {
                                     var x = a
                                                 ? 1
                                                 : (b
                                                        ? 2
                                                        : 3);
                                     var y = a
                                                 ? 1
                                                 : (b
                                                        ? 2
                                                        : 3);
                                     var z = a
                                                 ? 1
                                                 : (b
                                                        ? 2
                                                        : c
                                                            ? 3
                                                            : 4);
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(InClass(testCode), InClass(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional in parentheses inside a branch without them, and the reverse, share one diagnostic and one fix, each in the columns of its own form
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-002")]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task ConditionalsNestedWithAndWithoutParenthesesInEachOtherAreLaidOutAsOneConstruct(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, bool c)
                                {
                                    var x = a
                                                ? b {|RH5308:?|} (c ? 1 : 2) : 3
                                                : (b ? c ? 1 : 2 : 3);
                                }
                                """;
        const string fixedCode = """
                                 void M(bool a, bool b, bool c)
                                 {
                                     var x = a
                                                 ? b
                                                     ? (c
                                                            ? 1
                                                            : 2)
                                                     : 3
                                                 : (b
                                                        ? c
                                                            ? 1
                                                            : 2
                                                        : 3);
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(InClass(testCode), InClass(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a nested conditional in parentheses has no diagnostic of its own, and a conditional in an operand of a branch has one; one application of Fix All corrects them all
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleConditionalInParenthesesSharesTheDiagnosticOfTheConditionalAroundIt(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, bool c)
                                {
                                    var x = a {|RH5308:?|}
                                            1 :
                                            (b ? 2 : 3);
                                    var y = a {|RH5308:?|}
                                            1 :
                                            (b ?
                                             2 :
                                             3);
                                    var z = a {|RH5308:?|}
                                            1 :
                                            (b {|RH5308:?|}
                                             2 :
                                             3) + 1;
                                }
                                """;
        const string fixedCode = """
                                 void M(bool a, bool b, bool c)
                                 {
                                     var x = a
                                                 ? 1
                                                 : (b
                                                        ? 2
                                                        : 3);
                                     var y = a
                                                 ? 1
                                                 : (b
                                                        ? 2
                                                        : 3);
                                     var z = a
                                                 ? 1
                                                 : (b
                                                        ? 2
                                                        : 3) + 1;
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(InClass(testCode), InClass(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the order of the search: the outer <c>:</c> is reported although the <c>?</c> in the parentheses in front of it is misplaced too, and the <c>true</c> branch comes before the <c>false</c> branch; one fix corrects each conditional
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task OuterOperatorsAreSearchedBeforeThoseInParentheses(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, bool c)
                                {
                                    var x = a
                                                ? (b ? 1 : 2) {|RH5308::|} 3;
                                    var y = a
                                                ? (b
                                                       ? 1 {|RH5308::|} 2)
                                                : (c ? 3 : 4);
                                    var z = a
                                                ? (b
                                                       ? 1
                                                       : 2)
                                                : (c {|RH5308:?|} 3 : 4);
                                }
                                """;
        const string fixedCode = """
                                 void M(bool a, bool b, bool c)
                                 {
                                     var x = a
                                                 ? (b
                                                        ? 1
                                                        : 2)
                                                 : 3;
                                     var y = a
                                                 ? (b
                                                        ? 1
                                                        : 2)
                                                 : (c
                                                        ? 3
                                                        : 4);
                                     var z = a
                                                 ? (b
                                                        ? 1
                                                        : 2)
                                                 : (c
                                                        ? 3
                                                        : 4);
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(InClass(testCode), InClass(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies that of two one-line conditionals in several pairs of parentheses, one in the condition and one in the branch, only the one in the branch is reported and spread
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [Requirement("RH5308-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task ConditionalInParenthesesInTheConditionStaysOnItsLine(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, bool c)
                                {
                                    var x = ((a ? b : c))
                                                ? ((b {|RH5308:?|} 1 : 2))
                                                : 3;
                                }
                                """;
        const string fixedCode = """
                                 void M(bool a, bool b, bool c)
                                 {
                                     var x = ((a ? b : c))
                                                 ? ((b
                                                         ? 1
                                                         : 2))
                                                 : 3;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(InClass(testCode), InClass(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies that a wrapped conditional in an argument inside a branch in parentheses keeps a diagnostic of its own, and that one application of Fix All corrects both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task ConditionalInAnArgumentInsideTheParenthesesHasItsOwnDiagnostic(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, bool c)
                                {
                                    var x = a {|RH5308:?|}
                                            1 :
                                            (b ? N(c {|RH5308:?|}
                                                2 : 3) : 4);
                                }
                                """;
        const string fixedCode = """
                                 void M(bool a, bool b, bool c)
                                 {
                                     var x = a
                                                 ? 1
                                                 : (b
                                                        ? N(c
                                                                ? 2
                                                                : 3)
                                                        : 4);
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(InClass(testCode), InClass(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: the fix of an operator inside the parentheses joins the line break in the other branch and writes the blank line above a comment on its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [Requirement("FMT-BLANK-011")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixOfAnOperatorInParenthesesLaysOutTheConditionalAroundIt(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, string s)
                                {
                                    var x = a
                                                ? s
                                                .Length
                                                : (b {|RH5308:?|} 1
                                                     : 2);
                                    var y = a
                                                // n
                                                ? 3
                                                : (b {|RH5308:?|} 1
                                                     : 2);
                                }
                                """;
        const string fixedCode = """
                                 void M(bool a, bool b, string s)
                                 {
                                     var x = a
                                                 ? s.Length
                                                 : (b
                                                        ? 1
                                                        : 2);
                                     var y = a

                                                 // n
                                                 ? 3
                                                 : (b
                                                        ? 1
                                                        : 2);
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(InClass(testCode), InClass(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional whose only line break the fix joins is spread because of the conditional in parentheses in its other branch
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task LineBreakJoinedInABranchDoesNotKeepAConditionalWithANestedOneOnOneLine(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, string s)
                                {
                                    var r = a {|RH5308:?|} s
                                        .Length : (b ? 1 : 2);
                                }
                                """;
        const string fixedCode = """
                                 void M(bool a, bool b, string s)
                                 {
                                     var r = a
                                                 ? s.Length
                                                 : (b
                                                        ? 1
                                                        : 2);
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(InClass(testCode), InClass(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a conditional in parentheses that is an operand in a branch is part of that branch, so the fix keeps it on one line with its spacing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-013")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleConditionalThatIsAPieceOfABranchKeepsItsCode(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, bool c)
                                {
                                    var x = a {|RH5308:?|}
                                            1 :
                                            (b ? 2 : 3)+1;
                                }
                                """;
        const string fixedCode = """
                                 void M(bool a, bool b, bool c)
                                 {
                                     var x = a
                                                 ? 1
                                                 : (b ? 2 : 3)+1;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(InClass(testCode), InClass(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies that a comment or a directive in a gap of the parentheses does not withhold the fix, and that the fix keeps it at its place, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for the expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-003")]
    [DataRow("var x = a\n            ? ( // n\n               b {|RH5308:?|} 1 : 2)\n            : 3;", "var x = a\n            ? ( // n\n                b\n                    ? 1\n                    : 2)\n            : 3;", DisplayName = "Line comment behind the opening parenthesis")]
    [DataRow("var x = a\n            ? (\n               // n\n               b {|RH5308:?|} 1 : 2)\n            : 3;", "var x = a\n            ? (\n                // n\n                b\n                    ? 1\n                    : 2)\n            : 3;", DisplayName = "Comment line above the condition")]
    [DataRow("var x = a\n            ? (b // n\n                   ? 1 {|RH5308::|} 2)\n            : 3;", "var x = a\n            ? (b // n\n                   ? 1\n                   : 2)\n            : 3;", DisplayName = "Line comment behind the condition")]
    [DataRow("var x = a\n            ? (b {|RH5308:?|} 1\n                   // n\n                   : 2)\n            : 3;", "var x = a\n            ? (b\n                   ? 1\n\n                   // n\n                   : 2)\n            : 3;", DisplayName = "Comment line above the colon")]
    [DataRow("var x = a\n            ? (\n#pragma warning disable CS0168\n               b {|RH5308:?|} 1 : 2)\n            : 3;", "var x = a\n            ? (\n#pragma warning disable CS0168\n                b\n                    ? 1\n                    : 2)\n            : 3;", DisplayName = "Directive behind the opening parenthesis")]
    [DataRow("var x = a\n            ? (b\n#pragma warning disable CS0168\n                   ? 1 {|RH5308::|} 2)\n            : 3;", "var x = a\n            ? (b\n#pragma warning disable CS0168\n                   ? 1\n                   : 2)\n            : 3;", DisplayName = "Directive above the question mark")]
    [DataRow("var x = a\n            ? (b {|RH5308:?|} 1 : 2\n#pragma warning disable CS0168\n              )\n            : 3;", "var x = a\n            ? (b\n                   ? 1\n                   : 2\n#pragma warning disable CS0168\n                )\n            : 3;", DisplayName = "Directive in front of the closing parenthesis")]
    [DataRow("var x = a\n            ? 1\n#pragma warning disable CS0168\n            : (b {|RH5308:?|} 2 : 3);", "var x = a\n            ? 1\n#pragma warning disable CS0168\n            : (b\n                   ? 2\n                   : 3);", DisplayName = "Directive above the outer colon")]
    public async Task FixKeepsTheTriviaInTheGapsOfTheParentheses(string statement, string expected)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyCodeFixWithEndOfLine(InMethod(statement), InMethod(expected), endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comment on the line of a gap of the parentheses — behind the opening one, behind the condition, in front
    /// of, between, and behind the closing ones — does not withhold the fix, and that the fix keeps it at its place, in an
    /// interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixKeepsTheBlockCommentsInTheGapsOfTheParentheses(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  string M(bool a, bool b) => $"""
                                      {(a
                                            ? (/* n */ b {|RH5308:?|} 1 : 2)
                                            : 3)}
                                      {(a
                                            ? (b /* n */ {|RH5308:?|} 1 : 2)
                                            : 3)}
                                      {(a
                                            ? (b {|RH5308:?|} 1 : 2 /* n */)
                                            : 3)}
                                      {(a
                                            ? ((b {|RH5308:?|} 1 : 2) /* n */)
                                            : 3)}
                                      {(a
                                            ? (b {|RH5308:?|} 1 : 2) // n
                                            : 3)}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       string M(bool a, bool b) => $"""
                                           {(a
                                                 ? (/* n */ b
                                                                ? 1
                                                                : 2)
                                                 : 3)}
                                           {(a
                                                 ? (b /* n */
                                                        ? 1
                                                        : 2)
                                                 : 3)}
                                           {(a
                                                 ? (b
                                                        ? 1
                                                        : 2 /* n */)
                                                 : 3)}
                                           {(a
                                                 ? ((b
                                                         ? 1
                                                         : 2) /* n */)
                                                 : 3)}
                                           {(a
                                                 ? (b
                                                        ? 1
                                                        : 2) // n
                                                 : 3)}
                                           """;
                                   }
                                   """";

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a one-line conditional in parentheses in a branch is reported and fixed in an expression body, a returned
    /// value, a field initializer, and an attribute argument, under LF and CRLF
    /// </summary>
    /// <param name="member">The member, with markup for the expected diagnostic</param>
    /// <param name="expected">The member after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [Requirement("RH5308-004")]
    [DataRow("int N(bool a, bool b) => a\n                             ? (b {|RH5308:?|} 1 : 2)\n                             : 3;", "int N(bool a, bool b) => a\n                             ? (b\n                                    ? 1\n                                    : 2)\n                             : 3;", DisplayName = "Expression body")]
    [DataRow("int N(bool a, bool b)\n{\n    return a\n               ? (b {|RH5308:?|} 1 : 2)\n               : 3;\n}", "int N(bool a, bool b)\n{\n    return a\n               ? (b\n                      ? 1\n                      : 2)\n               : 3;\n}", DisplayName = "Return statement")]
    [DataRow("System.Collections.Generic.IEnumerable<int> N(bool a, bool b)\n{\n    yield return a\n                     ? (b {|RH5308:?|} 1 : 2)\n                     : 3;\n}", "System.Collections.Generic.IEnumerable<int> N(bool a, bool b)\n{\n    yield return a\n                     ? (b\n                            ? 1\n                            : 2)\n                     : 3;\n}", DisplayName = "Yield return statement")]
    [DataRow("int _x = true\n             ? (false {|RH5308:?|} 1 : 2)\n             : 3;", "int _x = true\n             ? (false\n                    ? 1\n                    : 2)\n             : 3;", DisplayName = "Field initializer")]
    [DataRow("[System.Obsolete(\"\", true\n                         ? (false {|RH5308:?|} true : false)\n                         : false)]\nvoid N()\n{\n}", "[System.Obsolete(\"\", true\n                         ? (false\n                                ? true\n                                : false)\n                         : false)]\nvoid N()\n{\n}", DisplayName = "Attribute argument")]
    public async Task ConditionalInParenthesesIsReportedAndFixedAsTheValueOfAMember(string member, string expected)
    {
        await VerifyConditionalInParenthesesIsFixedInAMember(member, expected);
    }

    /// <summary>
    /// Verifies that a one-line conditional in parentheses in a branch is reported and fixed inside another expression of a member,
    /// under LF and CRLF
    /// </summary>
    /// <param name="member">The member, with markup for the expected diagnostic</param>
    /// <param name="expected">The member after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-001")]
    [Requirement("RH5308-004")]
    [DataRow("int N(int[] v, bool a, bool b)\n{\n    return v[a\n                 ? (b {|RH5308:?|} 1 : 2)\n                 : 3];\n}", "int N(int[] v, bool a, bool b)\n{\n    return v[a\n                 ? (b\n                        ? 1\n                        : 2)\n                 : 3];\n}", DisplayName = "Index")]
    [DataRow("int N(bool a, bool b)\n{\n    return System.Math.Abs(a\n                               ? (b {|RH5308:?|} 1 : 2)\n                               : 3);\n}", "int N(bool a, bool b)\n{\n    return System.Math.Abs(a\n                               ? (b\n                                      ? 1\n                                      : 2)\n                               : 3);\n}", DisplayName = "Argument")]
    [DataRow("System.Func<int> N(bool a, bool b)\n{\n    return () => a\n                     ? (b {|RH5308:?|} 1 : 2)\n                     : 3;\n}", "System.Func<int> N(bool a, bool b)\n{\n    return () => a\n                     ? (b\n                            ? 1\n                            : 2)\n                     : 3;\n}", DisplayName = "Lambda body")]
    [DataRow("string N(bool a, bool b)\n{\n    return $\"{(a\n                   ? (b {|RH5308:?|} 1 : 2)\n                   : 3)}\";\n}", "string N(bool a, bool b)\n{\n    return $\"{(a\n                   ? (b\n                          ? 1\n                          : 2)\n                   : 3)}\";\n}", DisplayName = "Interpolation hole")]
    [DataRow("int[] N(bool a, bool b)\n{\n    return new[]\n           {\n               a\n                   ? (b {|RH5308:?|} 1 : 2)\n                   : 3\n           };\n}", "int[] N(bool a, bool b)\n{\n    return new[]\n           {\n               a\n                   ? (b\n                          ? 1\n                          : 2)\n                   : 3\n           };\n}", DisplayName = "Array initializer")]
    [DataRow("int N(int n, bool a, bool b)\n{\n    return n switch\n           {\n               _ => a\n                        ? (b {|RH5308:?|} 1 : 2)\n                        : 3\n           };\n}", "int N(int n, bool a, bool b)\n{\n    return n switch\n           {\n               _ => a\n                        ? (b\n                               ? 1\n                               : 2)\n                        : 3\n           };\n}", DisplayName = "Arm of a switch expression")]
    public async Task ConditionalInParenthesesIsReportedAndFixedInsideAnotherExpressionOfAMember(string member, string expected)
    {
        await VerifyConditionalInParenthesesIsFixedInAMember(member, expected);
    }

    /// <summary>
    /// Verifies the specification example: a comment behind an operator of the outer conditional withholds the fix of an operator of the nested one, in parentheses or not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-005")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCommentBehindAnOuterOperatorWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, bool c)
                                {
                                    var x = a
                                                ? /* note */ 1
                                                : (b {|RH5308:?|} 2 : 3);
                                    var y = a
                                                ? /* note */ 1
                                                : b {|RH5308:?|} 2 : 3;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(InClass(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies that a comment behind a binary operator, which the formatter refuses, withholds the fix wherever it stands in the outermost conditional, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for the expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [DataRow("var x = (i + // n\n         1) > 0\n            ? 1\n            : (b {|RH5308:?|} 2\n                 : 3);", DisplayName = "Binary operator in the outer condition")]
    [DataRow("var x = a\n            ? i + /* n */ i\n            : (b {|RH5308:?|} 2\n                 : 3);", DisplayName = "Binary operator in the other branch")]
    [DataRow("var x = a\n            ? i + /* n */ i\n            : (b {|RH5308:?|} 2 : 3);", DisplayName = "Binary operator, conditional in parentheses on one line")]
    [DataRow("var x = a\n            ? 1\n            : (b {|RH5308:?|} i + /* n */ i : 3);", DisplayName = "Binary operator inside the parentheses")]
    public async Task ShapeTheFormatterRefusesInTheOutermostConditionalWithholdsTheFix(string statement)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(InMethod(statement), endOfLine));
        }
    }

    /// <summary>
    /// Verifies that a comment or a directive between an operator and its branch withholds the fix, on both sides of the opening parenthesis, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for the expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-005")]
    [DataRow("var x = a\n            ? 1\n            : /* n */ (b {|RH5308:?|} 2 : 3);", DisplayName = "Comment behind the outer colon")]
    [DataRow("var x = a\n            ? 1\n            : (b {|RH5308:?|} /* n */ 2 : 3);", DisplayName = "Comment behind the question mark in the parentheses")]
    [DataRow("var x = a\n            ? 1\n            : (b {|RH5308:?|} 2 : /* n */ 3);", DisplayName = "Comment behind the colon in the parentheses")]
    [DataRow("var x = a\n            ? 1\n            : (b\n                   {|RH5308:?|}\n#if !X\n                   2\n#endif\n                   : 3);", DisplayName = "Directive behind the question mark in the parentheses")]
    public async Task TriviaBehindAnOperatorWithholdsTheFix(string statement)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(InMethod(statement), endOfLine));
        }
    }

    /// <summary>
    /// Verifies the other side: a comment that the formatter accepts in the other branch, and one that it refuses outside the outermost conditional, do not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-010")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task CommentTheFormatterAcceptsOrRefusesOutsideTheConditionalDoesNotWithholdTheFix(string endOfLine)
    {
        const string testCode = """
                                void M(bool a, bool b, int i)
                                {
                                    var x = a
                                                ? N(i, /* n */ i)
                                                : (b {|RH5308:?|} 2
                                                     : 3);
                                    var y = (i + /* n */ i) + (a
                                                                   ? 1
                                                                   : (b {|RH5308:?|} 2
                                                                        : 3));
                                }
                                """;
        const string fixedCode = """
                                 void M(bool a, bool b, int i)
                                 {
                                     var x = a
                                                 ? N(i, /* n */ i)
                                                 : (b
                                                        ? 2
                                                        : 3);
                                     var y = (i + /* n */ i) + (a
                                                                    ? 1
                                                                    : (b
                                                                           ? 2
                                                                           : 3));
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(InClass(testCode), InClass(fixedCode), endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        // The first two conditionals share a line and hold the same tokens
        const string testCode = """
                                void M(bool a, bool b, bool c)
                                {
                                    var x = (a {|#0:?|} (b ? 1 : 2)
                                                 : 3) + (a {|#1:?|} (b ? 1 : 2)
                                                 : 3);
                                    var y = a
                                                ? 1
                                                : (b {|#2:?|} 1 : 2);
                                }
                                """;
        const string fixedCode = """
                                 void M(bool a, bool b, bool c)
                                 {
                                     var x = (a
                                                  ? (b
                                                         ? 1
                                                         : 2)
                                                  : 3) + (a
                                                              ? (b
                                                                     ? 1
                                                                     : 2)
                                                              : 3);
                                     var y = a
                                                 ? 1
                                                 : (b
                                                        ? 1
                                                        : 2);
                                 }
                                 """;

        return new FixAllScenario(InClass(testCode),
                                  InClass(fixedCode),
                                  Diagnostics(RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 3),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}