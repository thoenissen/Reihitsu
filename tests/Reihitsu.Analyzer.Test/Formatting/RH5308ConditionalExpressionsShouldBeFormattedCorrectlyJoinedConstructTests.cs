using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider"/> on conditional expressions in the header of a <c>for</c> statement and in a tuple, whose line breaks the formatter joins.
/// In the statements of the tests, <c>‹</c> and <c>›</c> enclose a reported operator, and <c>«</c> and <c>»</c> one whose fix a test applies instead of that of the first operator
/// </summary>
[TestClass]
public class RH5308ConditionalExpressionsShouldBeFormattedCorrectlyJoinedConstructTests : BatchCodeFixTestsBase<RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer, RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// The place of the construct in a statement of <see cref="_positions"/>
    /// </summary>
    private const string Placeholder = "{0}";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The three parts of a header, a tuple, and a tuple in a header
    /// </summary>
    private static readonly string[] _positions = [
                                                      "for (var index = {0}; index < limit; index++)\n        {\n        }",
                                                      "for (var index = 0; index < Get({0}); index++)\n        {\n        }",
                                                      "for (var index = 0; index < limit; index += {0})\n        {\n        }",
                                                      "var pair = ({0}, 1);",
                                                      "for (var pair = ({0}, 1); a; count++)\n        {\n        }"
                                                  ];

    /// <summary>
    /// The line endings
    /// </summary>
    private static readonly string[] _lineEndings = ["\n", "\r\n"];

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies that a conditional with a branch in parentheses is reported once in each part of a header and in a tuple, on the
    /// outer operator, and that its one fix spreads it with the branch
    /// </summary>
    /// <param name="construct">The construct, its later lines indented from its first column; the fix of its first marked operator is applied</param>
    /// <param name="expected">The construct after the fix, indented in the same way</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [DataRow("a ‹?› limit : (b\n ? count : limit)", "a\n    ? limit\n    : (b\n           ? count\n           : limit)", DisplayName = "False branch")]
    [DataRow("a ‹?› (b\n ? count : limit) : limit", "a\n    ? (b\n           ? count\n           : limit)\n    : limit", DisplayName = "True branch")]
    [DataRow("a ‹?› (b\n ? count : limit) : (c\n ? limit : count)", "a\n    ? (b\n           ? count\n           : limit)\n    : (c\n           ? limit\n           : count)", DisplayName = "Both branches")]
    [DataRow("a ‹?› limit : ((b\n ? count : limit))", "a\n    ? limit\n    : ((b\n            ? count\n            : limit))", DisplayName = "Several pairs of parentheses")]
    [DataRow("a ‹?› limit : (b ? count : (c\n ? limit : count))", "a\n    ? limit\n    : (b\n           ? count\n           : (c\n                  ? limit\n                  : count))", DisplayName = "Branch of a branch")]
    [DataRow("a ‹?› limit : (b\n ? count : c ? limit : count)", "a\n    ? limit\n    : (b\n           ? count\n           : c\n               ? limit\n               : count)", DisplayName = "Conditional without parentheses inside the branch")]
    public async Task FixSpreadsAConditionalWithABranchInParentheses(string construct, string expected)
    {
        await VerifyFixSpreadsAConditional(construct, expected);
    }

    /// <summary>
    /// Verifies that a conditional with a branch in parentheses, inside another expression, is reported once in each part of a
    /// header and in a tuple, on the outer operator, and that its one fix spreads it with the branch
    /// </summary>
    /// <param name="construct">The construct, its later lines indented from its first column; the fix of its first marked operator is applied</param>
    /// <param name="expected">The construct after the fix, indented in the same way</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [DataRow("Get(a ‹?› limit : (b\n ? count : limit))", "Get(a\n        ? limit\n        : (b\n               ? count\n               : limit))", DisplayName = "In an argument")]
    [DataRow("Run(() => a ‹?› limit : (b\n ? count : limit))", "Run(() => a\n              ? limit\n              : (b\n                     ? count\n                     : limit))", DisplayName = "In the expression body of a lambda")]
    [DataRow("values[a ‹?› limit : (b\n ? count : limit)]", "values[a\n           ? limit\n           : (b\n                  ? count\n                  : limit)]", DisplayName = "In an index")]
    [DataRow("new[] { a ‹?› limit : (b\n ? count : limit) }[0]", "new[] { a\n            ? limit\n            : (b\n                   ? count\n                   : limit) }[0]", DisplayName = "In an array initializer")]
    [DataRow("(a ‹?› limit : (b\n ? count : limit)) switch { _ => 1 }", "(a\n     ? limit\n     : (b\n            ? count\n            : limit)) switch { _ => 1 }", DisplayName = "In front of the braces of a switch expression")]
    public async Task FixSpreadsAConditionalWithABranchInParenthesesInsideAnotherExpression(string construct, string expected)
    {
        await VerifyFixSpreadsAConditional(construct, expected);
    }

    /// <summary>
    /// Verifies that a conditional with a branch in parentheses that has a report of its own is reported once in each part of a
    /// header and in a tuple, on the outer or on the inner operator, and that its one fix spreads it with the branch
    /// </summary>
    /// <param name="construct">The construct, its later lines indented from its first column; the fix of its first marked operator is applied</param>
    /// <param name="expected">The construct after the fix, indented in the same way</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [DataRow("a ‹?› limit : ((b\n ‹?› true : c) ? count : limit)", "a\n    ? limit\n    : ((b ? true : c)\n           ? count\n           : limit)", DisplayName = "Condition of the branch has its own diagnostic")]
    [DataRow("a\n    ? limit\n    : (b\n           ? count ‹:› limit)", "a\n    ? limit\n    : (b\n           ? count\n           : limit)", DisplayName = "Colon of the branch is reported")]
    [DataRow("a\n    ? limit\n    : ((b\n            ? count ‹:› limit))", "a\n    ? limit\n    : ((b\n            ? count\n            : limit))", DisplayName = "Colon in several pairs of parentheses is reported")]
    [DataRow("a\n    ? limit\n    : (b\n           ? count\n           : c ‹?› limit : count)", "a\n    ? limit\n    : (b\n           ? count\n           : c\n               ? limit\n               : count)", DisplayName = "Conditional without parentheses inside the branch is reported")]
    [DataRow("a\n    ? limit\n    : (b ‹?› count : limit)", "a\n    ? limit\n    : (b\n           ? count\n           : limit)", DisplayName = "Branch on one line is reported")]
    public async Task FixSpreadsAConditionalWhoseBranchInParenthesesHasItsOwnReport(string construct, string expected)
    {
        await VerifyFixSpreadsAConditional(construct, expected);
    }

    /// <summary>
    /// Verifies that a conditional whose branch in parentheses holds a comment, and so cannot stand on one line, is spread with
    /// the branch, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    public async Task FixSpreadsAConditionalWithABranchInParenthesesThatCannotStandOnOneLine(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  string M(bool a, bool b, int count, int limit) => $"""
                                      {(a {|RH5308:?|} limit : (b // c
                               ? count : limit))}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       string M(bool a, bool b, int count, int limit) => $"""
                                           {(a
                                                 ? limit
                                                 : (b // c
                                                        ? count
                                                        : limit))}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of a conditional without another one around it is offered in each part of a header and in a tuple, and joins it as formatting the document does
    /// </summary>
    /// <param name="construct">The construct; the fix of its first marked operator is applied</param>
    /// <param name="expected">The construct after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [DataRow("b\n ‹?› count : limit", "b ? count : limit", DisplayName = "No other conditional")]
    [DataRow("(b\n ‹?› count : limit)", "(b ? count : limit)", DisplayName = "In parentheses without another conditional")]
    [DataRow("Get(b\n ‹?› count : limit)", "Get(b ? count : limit)", DisplayName = "In an argument")]
    [DataRow("(b\n ‹?› count : limit) + 1", "(b ? count : limit) + 1", DisplayName = "In an operand")]
    public async Task FixJoinsAConditionalWithoutAnotherOneAroundIt(string construct, string expected)
    {
        foreach (var position in _positions)
        {
            var fixedStatement = position.Replace(Placeholder, expected, StringComparison.Ordinal);

            await VerifyFirstFix(position.Replace(Placeholder, construct, StringComparison.Ordinal), fixedStatement);
            AssertFormattingChangesNothing(InMethod(fixedStatement));
        }
    }

    /// <summary>
    /// Verifies that the fix of a conditional inside another one, but not as its branch in parentheses, is offered in each part of a header and in a tuple, and joins it as formatting the document does
    /// </summary>
    /// <param name="construct">The construct, in which <c>«</c> and <c>»</c> enclose the operator whose fix is applied</param>
    /// <param name="expected">The construct after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [DataRow("(b\n «?» true : c) ‹?› limit : count", "(b ? true : c) ? limit : count", DisplayName = "Condition")]
    [DataRow("a ‹?› limit : Get(b\n «?» count : limit)", "a ? limit : Get(b ? count : limit)", DisplayName = "Argument in the false branch")]
    [DataRow("a ‹?› Get(b\n «?» count : limit) : limit", "a ? Get(b ? count : limit) : limit", DisplayName = "Argument in the true branch")]
    [DataRow("a ‹?› limit : (b\n «?» count : limit) + 1", "a ? limit : (b ? count : limit) + 1", DisplayName = "Operand in a branch")]
    [DataRow("a ‹?› limit : ((b\n «?» count : limit) + 1)", "a ? limit : ((b ? count : limit) + 1)", DisplayName = "Operand in a branch in parentheses")]
    [DataRow("a ‹?› limit : (int)(b\n «?» count : limit)", "a ? limit : (int)(b ? count : limit)", DisplayName = "Operand of a cast in a branch")]
    public async Task FixJoinsAConditionalThatIsNoBranchInParentheses(string construct, string expected)
    {
        foreach (var position in _positions)
        {
            var fixedStatement = position.Replace(Placeholder, expected, StringComparison.Ordinal);
            var statement = position.Replace(Placeholder, construct, StringComparison.Ordinal);

            await VerifyFixAt(statement, statement.IndexOf('«', StringComparison.Ordinal), fixedStatement);
            AssertFormattingChangesNothing(InMethod(fixedStatement));
        }
    }

    /// <summary>
    /// Verifies that a branch without parentheses is laid out with the outermost conditional in a header and in a tuple
    /// </summary>
    /// <param name="statement">The statement; the fix of its first marked operator is applied</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [DataRow("for (var index = a ‹?› limit : b\n ? count : limit; index < count; index++)\n        {\n        }",
             "for (var index = a\n                             ? limit\n                             : b\n                                 ? count\n                                 : limit; index < count; index++)\n        {\n        }",
             DisplayName = "Branch without parentheses in a header")]
    [DataRow("var pair = (a ‹?› limit : b\n ? count : limit, 1);",
             "var pair = (a\n                        ? limit\n                        : b\n                            ? count\n                            : limit, 1);",
             DisplayName = "Branch without parentheses in a tuple")]
    public async Task FixOfTheOutermostConditionalLaysOutABranchWithoutParentheses(string statement, string expected)
    {
        await VerifyFirstFix(statement, expected);
    }

    /// <summary>
    /// Verifies the other side: outside a header and a tuple, and behind braces inside one, the fix of an operator in a branch in parentheses puts its <c>?</c> and <c>:</c> on lines of their own, as formatting the document does
    /// </summary>
    /// <param name="statement">The statement, with the place of the branch</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [DataRow("var value = a\n                        ? limit\n                        : ({0});", DisplayName = "Declaration")]
    [DataRow("var value = a\n                        ? limit\n                        : (({0}));", DisplayName = "Declaration, several pairs of parentheses")]
    [DataRow("var value = Get(a\n                            ? limit\n                            : ({0}));", DisplayName = "Argument")]
    [DataRow("var (first, second) = Pair(a\n                                       ? limit\n                                       : ({0}));", DisplayName = "Right side of a deconstruction")]
    [DataRow("while (Get(a\n                       ? limit\n                       : ({0})) > 0)\n        {\n        }", DisplayName = "Header of a while statement")]
    [DataRow("for (var index = 0; index < limit; index++)\n        {\n            count = a\n                        ? limit\n                        : ({0});\n        }", DisplayName = "Body of a for statement")]
    [DataRow("for (var index = Run(() =>\n                             {\n                                 return a\n                                            ? limit\n                                            : ({0});\n                             });\n             index < limit;\n             index++)\n        {\n        }", DisplayName = "Block of a lambda in a header")]
    [DataRow("var pair = (new Module\n                    {\n                        Value = a\n                                    ? limit\n                                    : ({0})\n                    },\n                    1);", DisplayName = "Object initializer in a tuple")]
    [DataRow("var pair = (new\n                    {\n                        Value = a\n                                    ? limit\n                                    : ({0})\n                    },\n                    1);", DisplayName = "Anonymous object in a tuple")]
    [DataRow("var pair = (count switch\n                    {\n                        _ => a\n                                 ? limit\n                                 : ({0})\n                    },\n                    1);", DisplayName = "Arm of a switch expression in a tuple")]
    public async Task FixSpreadsABranchInParenthesesElsewhere(string statement)
    {
        var expected = InMethod(statement.Replace(Placeholder, GetStair(statement), StringComparison.Ordinal));

        await VerifyFirstFix(statement.Replace(Placeholder, "b ‹?› count\n : limit", StringComparison.Ordinal),
                             statement.Replace(Placeholder, GetStair(statement), StringComparison.Ordinal));
        AssertFormattingChangesNothing(expected);
    }

    /// <summary>
    /// Verifies the specification example: a conditional with a nested one in parentheses is spread, and one that is only an argument or an operand is joined; the single fixes and one Fix All give the layout of the formatter, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixSpreadsANestedConditionalInParenthesesAndJoinsAnArgumentOrAnOperand(string endOfLine)
    {
        var scenario = GetFixAllScenario();

        await Verify(ConvertEndOfLine(scenario.Source, endOfLine),
                     ConvertEndOfLine(scenario.FixedSource, endOfLine),
                     test => scenario.Configure(test),
                     scenario.Expected);
    }

    /// <summary>
    /// Verifies that the fix writes no line break between the clauses of a query in a branch it keeps
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    public async Task VerifyFixWritesNoLineBreakBetweenTheClausesOfAQueryInABranch(string endOfLine)
    {
        const string source = """
                              using System.Linq;

                              class C
                              {
                                  void M(int[] xs, bool b)
                                  {
                                      object a = b {|RH5308:?|}
                                          from x in xs where x > 0 select x : xs;
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Linq;

                                   class C
                                   {
                                       void M(int[] xs, bool b)
                                       {
                                           object a = b
                                                          ? from x in xs where x > 0 select x
                                                          : xs;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Puts a statement into a method
    /// </summary>
    /// <param name="statement">The statement, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string InMethod(string statement)
    {
        return $$"""
                 using System;

                 class Module
                 {
                     public int Value;
                 }

                 class C
                 {
                     void M(bool a, bool b, bool c, int limit, int count, int[] values)
                     {
                         {{statement}}
                     }

                     int Get(int value)
                     {
                         return value;
                     }

                     int Run(Func<int> function)
                     {
                         return function();
                     }

                     (int First, int Second) Pair(int value)
                     {
                         return (value, value);
                     }
                 }
                 """.Replace("\r\n", "\n", StringComparison.Ordinal);
    }

    /// <summary>
    /// Puts a construct at the placeholder of a statement and indents its later lines by the column of the placeholder
    /// </summary>
    /// <param name="statement">The statement that holds the placeholder on its first line</param>
    /// <param name="construct">The construct, its later lines indented from its first column</param>
    /// <returns>The statement with the construct</returns>
    private static string PutInto(string statement, string construct)
    {
        // The first line of the statement stands behind the eight spaces of the method's body
        var column = 8 + statement.IndexOf(Placeholder, StringComparison.Ordinal);

        return statement.Replace(Placeholder,
                                 construct.Replace("\n", $"\n{new string(' ', column)}", StringComparison.Ordinal),
                                 StringComparison.Ordinal);
    }

    /// <summary>
    /// Gets the conditional <c>b ? count : limit</c> with its operators one level deeper than its condition
    /// </summary>
    /// <param name="statement">The statement that holds the placeholder of the conditional</param>
    /// <returns>The conditional</returns>
    private static string GetStair(string statement)
    {
        var position = statement.IndexOf(Placeholder, StringComparison.Ordinal);
        var lineStart = statement.LastIndexOf('\n', position) + 1;

        // The first line of the statement stands behind the eight spaces of the method's body
        var column = position - lineStart + (lineStart == 0 ? 8 : 0);
        var indentation = new string(' ', column + 4);

        return $"b\n{indentation}? count\n{indentation}: limit";
    }

    /// <summary>
    /// Writes the document of a statement with one line ending, removes its marks, and gets the marked operators
    /// </summary>
    /// <param name="statement">The marked statement</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="operators">The span of each marked operator</param>
    /// <returns>The document without marks</returns>
    private static string ReadMarks(string statement, string endOfLine, out List<TextSpan> operators)
    {
        var text = ConvertEndOfLine(InMethod(statement), endOfLine);

        operators = [];

        for (var start = text.AsSpan().IndexOfAny('«', '‹'); start >= 0; start = text.AsSpan().IndexOfAny('«', '‹'))
        {
            operators.Add(new TextSpan(start, 1));

            text = text.Remove(start + 2, 1).Remove(start, 1);
        }

        return text;
    }

    /// <summary>
    /// Verifies the marked diagnostics of a statement and the result of the fix of its first marked operator under LF and CRLF
    /// </summary>
    /// <param name="statement">The marked statement</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFirstFix(string statement, string expected)
    {
        await VerifyFixAt(statement, statement.IndexOf('‹', StringComparison.Ordinal), expected);
    }

    /// <summary>
    /// Verifies the marked diagnostics of a statement and the result of the fix of one marked operator under LF and CRLF
    /// </summary>
    /// <param name="statement">The marked statement</param>
    /// <param name="mark">The position of the mark in front of the operator</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixAt(string statement, int mark, string expected)
    {
        var operatorIndex = statement[..mark].Count(static character => character is '«' or '‹');

        foreach (var endOfLine in _lineEndings)
        {
            var source = ReadMarks(statement, endOfLine, out var operators);

            await VerifyDiagnostics(statement, endOfLine);

            var fixedSource = await TryApplyCodeFixAtAsync(source,
                                                           RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId,
                                                           root => Location.Create(root.SyntaxTree, operators[operatorIndex]));

            Assert.AreEqual(ConvertEndOfLine(InMethod(expected), endOfLine), fixedSource);
        }
    }

    /// <summary>
    /// Verifies that the analyzer reports exactly the marked operators of a statement
    /// </summary>
    /// <param name="statement">The marked statement</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyDiagnostics(string statement, string endOfLine)
    {
        var markup = InMethod(statement).Replace("«", "{|RH5308:", StringComparison.Ordinal)
                                        .Replace("‹", "{|RH5308:", StringComparison.Ordinal)
                                        .Replace("»", "|}", StringComparison.Ordinal)
                                        .Replace("›", "|}", StringComparison.Ordinal);

        await Verify(ConvertEndOfLine(markup, endOfLine));
    }

    /// <summary>
    /// Verifies that the conditional of the given construct is reported once in each part of a header and in a tuple, and that its
    /// one fix spreads it with its branch
    /// </summary>
    /// <param name="construct">The construct, its later lines indented from its first column; the fix of its first marked operator is applied</param>
    /// <param name="expected">The construct after the fix, indented in the same way</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixSpreadsAConditional(string construct, string expected)
    {
        foreach (var position in _positions)
        {
            await VerifyFirstFix(PutInto(position, construct), PutInto(position, expected));
        }
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        // The RH5308-004 example of a header and a tuple
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int limit, int count)
                                    {
                                        for (var index = a {|#0:?|} limit : (b
                                                                          ? count : limit); index < count; index++)
                                        {
                                        }

                                        for (var index = Get(b {|#1:?|} count
                                                                 : limit); index < count; index++)
                                        {
                                        }

                                        var pair = (a
                                                        ? ((b {|#2:?|} count : limit))
                                                        : limit, 1);
                                        var other = ((b {|#3:?|} count
                                                          : limit) + 1, 1);
                                    }

                                    int Get(int value)
                                    {
                                        return value;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int limit, int count)
                                     {
                                         for (var index = a
                                                              ? limit
                                                              : (b
                                                                     ? count
                                                                     : limit); index < count; index++)
                                         {
                                         }

                                         for (var index = Get(b ? count : limit); index < count; index++)
                                         {
                                         }

                                         var pair = (a
                                                         ? ((b
                                                                 ? count
                                                                 : limit))
                                                         : limit, 1);
                                         var other = ((b ? count : limit) + 1, 1);
                                     }

                                     int Get(int value)
                                     {
                                         return value;
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 4),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}