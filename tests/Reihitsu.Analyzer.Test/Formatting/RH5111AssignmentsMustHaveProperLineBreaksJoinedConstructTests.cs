using System;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider"/> on constructs in the header of a <c>for</c> statement, in a tuple, and in an argument, whose line breaks the formatter joins, and on the same constructs elsewhere
/// </summary>
[TestClass]
public class RH5111AssignmentsMustHaveProperLineBreaksJoinedConstructTests : BatchCodeFixTestsBase<RH5111AssignmentsMustHaveProperLineBreaksAnalyzer, RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// The place of the construct in a statement
    /// </summary>
    private const string Placeholder = "{0}";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The three parts of a header, a tuple, and a tuple in a header, for an assignment
    /// </summary>
    private static readonly string[] _assignmentPositions = [
                                                                "for ({0}; count < limit; count++)\n        {\n        }",
                                                                "for (var index = 0; ({0}) > index; index++)\n        {\n        }",
                                                                "for (var index = 0; index < limit; {0})\n        {\n        }",
                                                                "var pair = ({0}, 1);",
                                                                "for (var pair = ({0}, 1); count < limit; count++)\n        {\n        }"
                                                            ];

    /// <summary>
    /// The three parts of a header and a tuple, for a lambda
    /// </summary>
    private static readonly string[] _lambdaPositions = [
                                                            "for (var sum = {0}; count < limit; count++)\n        {\n        }",
                                                            "for (var index = 0; index < Use({0}); index++)\n        {\n        }",
                                                            "for (var index = 0; index < limit; Use({0}))\n        {\n        }",
                                                            "var pair = (Use({0}), 1);"
                                                        ];

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies that the fix of an assignment joins the line breaks inside it in each part of a header and in a tuple, as formatting the document does
    /// </summary>
    /// <param name="construct">The assignment with the markup of its diagnostic</param>
    /// <param name="expected">The assignment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [DataRow("module?{|RH5111:.Value\n = Sum(limit,\n count)|}", "module?.Value = Sum(limit, count)", DisplayName = "Behind a conditional access, arguments")]
    [DataRow("module?{|RH5111:.Value\n = limit\n + count|}", "module?.Value = limit + count", DisplayName = "Behind a conditional access, operator chain")]
    [DataRow("module?{|RH5111:.Value\n = module.Get(1)\n .Get(2)\n .Get(3)\n .Value|}", "module?.Value = module.Get(1).Get(2).Get(3).Value", DisplayName = "Behind a conditional access, method chain")]
    [DataRow("module?.Owner?{|RH5111:.Value\n = Sum(limit,\n count)|}", "module?.Owner?.Value = Sum(limit, count)", DisplayName = "Behind a nested conditional access")]
    [DataRow("{|RH5111:module.Value\n = Sum(limit,\n count)|}", "module.Value = Sum(limit, count)", DisplayName = "Without a conditional access")]
    public async Task FixJoinsAnAssignment(string construct, string expected)
    {
        foreach (var position in _assignmentPositions)
        {
            await VerifyFixAndFormatter(position, construct, expected);
        }
    }

    /// <summary>
    /// Verifies that the fix joins a wrapped link of the left side of an assignment behind a conditional access in each part of a header and in a tuple
    /// </summary>
    /// <param name="construct">The assignment with the markup of its diagnostic</param>
    /// <param name="expected">The assignment after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [Requirement("RH5111-006")]
    [DataRow("module?{|RH5111:.Owner\n .Value\n = limit|}", "module?.Owner.Value = limit", DisplayName = "Member binding")]
    [DataRow("module?{|RH5111:[0]\n .Owner\n .Value =\n limit|}", "module?[0].Owner.Value = limit", DisplayName = "Element binding")]
    [DataRow("module?{|RH5111:.Get(1)\n .Value\n = Sum(limit,\n count)|}", "module?.Get(1).Value = Sum(limit, count)", DisplayName = "Invoked binding")]
    [DataRow("module?.Owner?{|RH5111:.Owner\n .Value\n = limit|}", "module?.Owner?.Owner.Value = limit", DisplayName = "Nested conditional access")]
    public async Task FixJoinsAWrappedLink(string construct, string expected)
    {
        foreach (var position in _assignmentPositions)
        {
            await VerifyFixAndFormatter(position, construct, expected);
        }
    }

    /// <summary>
    /// Verifies that the fix of the default value of a lambda's parameter joins the line breaks inside it in each part of a header and in a tuple, as formatting the document does
    /// </summary>
    /// <param name="construct">The lambda with the markup of its diagnostic</param>
    /// <param name="expected">The lambda after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [DataRow("({|RH5111:int first\n = 1\n + 2|}) => first", "(int first = 1 + 2) => first", DisplayName = "One parameter")]
    [DataRow("(int first, {|RH5111:int second\n = 1\n + 2|}, int third = 3) => first + second + third", "(int first, int second = 1 + 2, int third = 3) => first + second + third", DisplayName = "Middle parameter")]
    [DataRow("(int first, {|RH5111:int second =\n (\n 1\n + 2)|}) => first + second", "(int first, int second = (1 + 2)) => first + second", DisplayName = "Value in parentheses")]
    public async Task FixJoinsTheDefaultValueOfALambdaParameter(string construct, string expected)
    {
        foreach (var position in _lambdaPositions)
        {
            await VerifyFixAndFormatter(position, construct, expected);
        }
    }

    /// <summary>
    /// Verifies that the fix of a variable declarator in the initializer of a header joins the line breaks inside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    public async Task FixJoinsADeclaratorOfAHeader()
    {
        await VerifyFixAndFormatter("for (var {0}; index < limit; index++)\n        {\n        }",
                                    "{|RH5111:index\n = Sum(limit,\n count)|}",
                                    "index = Sum(limit, count)");
    }

    /// <summary>
    /// Verifies that the fix joins the line breaks the formatter joins inside an argument, and keeps the others there
    /// </summary>
    /// <param name="construct">The assignment with the markup of its diagnostic</param>
    /// <param name="expected">The assignment after the fix; <c>§</c> stands for the indentation up to the column of <c>^</c>, which is removed</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [DataRow("module?{|RH5111:.Value\n = (\n limit)|}", "module?.Value = (limit)", DisplayName = "Behind a conditional access, joined")]
    [DataRow("{|RH5111:module.Value\n = (\n limit)|}", "module.Value = (limit)", DisplayName = "Without a conditional access, joined")]
    [DataRow("module?{|RH5111:.Value\n = Sum(limit,\n count)|}", "module?.Value = Sum(^limit,\n§count)", DisplayName = "Behind a conditional access, kept arguments")]
    [DataRow("module?{|RH5111:.Value\n = limit\n + count|}", "module?.Value = ^limit\n§+ count", DisplayName = "Behind a conditional access, kept operator")]
    [DataRow("module?{|RH5111:.Owner\n .Value\n = limit|}", "module^?.Owner\n§.Value = limit", DisplayName = "Behind a conditional access, kept link")]
    public async Task FixJoinsInAnArgumentWhatTheFormatterJoins(string construct, string expected)
    {
        await VerifyFixAndFormatter("First({0});", construct, expected);
    }

    /// <summary>
    /// Verifies the other side: outside a header, a tuple, and a list, and behind braces inside one, the fix keeps the line breaks inside the value
    /// </summary>
    /// <param name="position">The statement with the place of the assignment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [DataRow("{0};", DisplayName = "Statement")]
    [DataRow("while (({0}) > 0)\n        {\n        }", DisplayName = "Header of a while statement")]
    [DataRow("for (var index = 0; index < limit; index++)\n        {\n            {0};\n        }", DisplayName = "Body of a for statement")]
    [DataRow("for (var index = Run(() =>\n                             {\n                                 {0};\n\n                                 return 1;\n                             });\n             index < limit;\n             index++)\n        {\n        }", DisplayName = "Block of a lambda in a header")]
    [DataRow("var pair = (new Module\n                    {\n                        Optional = {0}\n                    },\n                    1);", DisplayName = "Object initializer in a tuple")]
    [DataRow("var pair = (count switch\n                    {\n                        _ => {0}\n                    },\n                    1);", DisplayName = "Arm of a switch expression in a tuple")]
    public async Task FixKeepsTheLineBreaksInsideTheValueElsewhere(string position)
    {
        await VerifyFixAndFormatter(position, "module?{|RH5111:.Value\n = Sum(limit,\n count)|}", "module?.Value = Sum(^limit,\n§count)");
        await VerifyFixAndFormatter(position, "module?{|RH5111:.Value\n = limit\n + count|}", "module?.Value = ^limit\n§+ count");
        await VerifyFixAndFormatter(position, "module?{|RH5111:.Owner\n .Value\n = limit|}", "module^?.Owner\n§.Value = limit");
    }

    /// <summary>
    /// Verifies the other side for the default value of a lambda's parameter: its operator wrap stays outside a header and a tuple
    /// </summary>
    /// <param name="position">The statement with the place of the lambda</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [DataRow("var sum = {0};", DisplayName = "Declaration")]
    [DataRow("Use({0});", DisplayName = "Argument")]
    [DataRow("for (var index = Run(() =>\n                             {\n                                 var sum = {0};\n\n                                 return 1;\n                             });\n             index < limit;\n             index++)\n        {\n        }", DisplayName = "Block of a lambda in a header")]
    public async Task FixKeepsTheOperatorWrapInTheDefaultValueOfALambdaParameterElsewhere(string position)
    {
        await VerifyFixAndFormatter(position,
                                    "({|RH5111:int first\n = 1\n + 2|}) => first",
                                    "(int first = ^1\n§+ 2) => first");
    }

    /// <summary>
    /// Verifies the RH5111-004 example of constructs in a header, a tuple, and an argument: the single fixes and one Fix All give the layout of the formatter, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5111-004")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleConstructsInAHeaderATupleAndAnArgumentAreJoined(string endOfLine)
    {
        var scenario = GetFixAllScenario();

        AssertFormattingChangesNothing(scenario.FixedSource.Replace("\r\n", "\n", StringComparison.Ordinal));

        await Verify(ConvertEndOfLine(scenario.Source, endOfLine),
                     ConvertEndOfLine(scenario.FixedSource, endOfLine),
                     test => scenario.Configure(test),
                     scenario.Expected);
    }

    /// <summary>
    /// Verifies that the fix, which formats the whole assignment, gives a query on its right one clause per line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-BREAK-104")]
    public async Task VerifyFixWritesOneClausePerLineForAQueryOnTheRight(string endOfLine)
    {
        const string source = """
                              using System.Linq;

                              class C
                              {
                                  void M(int[] xs, bool b)
                                  {
                                      object a;

                                      {|RH5111:a =
                                          from x in xs where x > 0 select x|};
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Linq;

                                   class C
                                   {
                                       void M(int[] xs, bool b)
                                       {
                                           object a;

                                           a = from x in xs
                                               where x > 0
                                               select x;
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
                     public int? Optional;
                     public Module Owner;

                     public Module this[int index] => null;

                     public Module Get(int value)
                     {
                         return this;
                     }
                 }

                 class C
                 {
                     void M(Module module, int limit, int count)
                     {
                         {{statement}}
                     }

                     int First(int? value)
                     {
                         return 0;
                     }

                     int Sum(int first, int second)
                     {
                         return first + second;
                     }

                     int Run(Func<int> function)
                     {
                         return function();
                     }

                     int Use(Delegate function)
                     {
                         return 0;
                     }
                 }
                 """.Replace("\r\n", "\n", StringComparison.Ordinal);
    }

    /// <summary>
    /// Puts an expected construct into a statement and replaces <c>§</c> with the indentation up to the column of <c>^</c>
    /// </summary>
    /// <param name="position">The statement with the place of the construct</param>
    /// <param name="expected">The construct</param>
    /// <returns>The statement</returns>
    private static string PlaceExpected(string position, string expected)
    {
        var statement = position.Replace(Placeholder, expected, StringComparison.Ordinal);
        var anchor = statement.IndexOf('^', StringComparison.Ordinal);

        if (anchor < 0)
        {
            return statement;
        }

        var lineStart = statement.LastIndexOf('\n', anchor) + 1;

        // The first line of the statement stands behind the eight spaces of the method's body
        var column = anchor - lineStart + (lineStart == 0 ? 8 : 0);

        return statement.Remove(anchor, 1).Replace("§", new string(' ', column), StringComparison.Ordinal);
    }

    /// <summary>
    /// Verifies the diagnostic and the fix of a construct in a statement under LF and CRLF, and that formatting the document changes nothing in the result
    /// </summary>
    /// <param name="position">The statement with the place of the construct</param>
    /// <param name="construct">The construct with the markup of its diagnostic</param>
    /// <param name="expected">The construct after the fix, as <see cref="PlaceExpected"/> reads it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixAndFormatter(string position, string construct, string expected)
    {
        var testData = InMethod(position.Replace(Placeholder, construct, StringComparison.Ordinal));
        var fixedData = InMethod(PlaceExpected(position, expected));

        AssertFormattingChangesNothing(fixedData);

        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\n");
        await VerifyCodeFixWithEndOfLine(testData, fixedData, "\r\n");
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        // The RH5111-004 example of constructs in a header, a tuple, and an argument
        const string testData = """
                                class Module
                                {
                                    public int Value;
                                }

                                class C
                                {
                                    void M(Module module, int limit)
                                    {
                                        for (var index = 0; index < limit; module?{|#0:.Value
                                                                                   = Sum(index,
                                                                                         limit)|})
                                        {
                                        }

                                        for (var sum = (int first, {|#1:int second
                                                                    = 1
                                                                      + 2|}) => first + second; limit > 0; limit--)
                                        {
                                        }

                                        var pair = (module?{|#2:.Value
                                                    = Sum(1,
                                                          limit)|}, 1);

                                        First(module?{|#3:.Value
                                              = (
                                                  limit)|});
                                    }

                                    int First(int? value)
                                    {
                                        return 0;
                                    }

                                    int Sum(int first, int second)
                                    {
                                        return first + second;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class Module
                                 {
                                     public int Value;
                                 }

                                 class C
                                 {
                                     void M(Module module, int limit)
                                     {
                                         for (var index = 0; index < limit; module?.Value = Sum(index, limit))
                                         {
                                         }

                                         for (var sum = (int first, int second = 1 + 2) => first + second; limit > 0; limit--)
                                         {
                                         }

                                         var pair = (module?.Value = Sum(1, limit), 1);

                                         First(module?.Value = (limit));
                                     }

                                     int First(int? value)
                                     {
                                         return 0;
                                     }

                                     int Sum(int first, int second)
                                     {
                                         return first + second;
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.DiagnosticId, MessageFormat, 4),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}