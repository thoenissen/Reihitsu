using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5309PatternCombinatorsShouldBeFormattedCorrectlyCodeFixProvider"/> on the code the fix writes
/// </summary>
[TestClass]
public class RH5309PatternCombinatorsShouldBeFormattedCorrectlyCodeFixTests : BatchCodeFixTestsBase<RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer, RH5309PatternCombinatorsShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Wraps the given statements in a method body
    /// </summary>
    /// <param name="statements">The statements, indented for the method body</param>
    /// <returns>The source text</returns>
    private static string InMethod(string statements)
    {
        return $"class P\n{{\n    public int A {{ get; set; }}\n\n    public int B {{ get; set; }}\n\n    public P Q {{ get; set; }}\n}}\n\nclass C\n{{\n    void M(object o, P p, int x, int y, string s)\n    {{\n{statements}\n    }}\n\n    bool N(bool a, int b)\n    {{\n        return a;\n    }}\n}}";
    }

    /// <summary>
    /// Verifies the reports of the given statement, and that one application of the fix gives the expected statement, also as Fix All,
    /// under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic, all in one chain</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixOfAStatement(string statement, string expected)
    {
        await VerifyFixAllInOneIterationWithEndOfLine(InMethod(statement), InMethod(expected), "\n", 1);
        await VerifyFixAllInOneIterationWithEndOfLine(InMethod(statement), InMethod(expected), "\r\n", 1);
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: one application of the fix starts every line of the chain with its combinator, in its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixLaysOutTheWholeChain(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        var a = x is 1 {|RH5309:or|}
                                            2 {|RH5309:or|}
                                            3;
                                        var b = x is 1 {|RH5309:or|} 2
                                                  or 3;
                                        var c = x is 1
                                            {|RH5309:or|} 2;

                                        switch (x)
                                        {
                                            case > 1 {|RH5309:and|}
                                                < 5:
                                                break;
                                        }

                                        return x switch
                                               {
                                                   1 {|RH5309:or|}
                                                   2 => 3,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(int x)
                                     {
                                         var a = x is 1
                                                   or 2
                                                   or 3;
                                         var b = x is 1
                                                   or 2
                                                   or 3;
                                         var c = x is 1
                                                   or 2;

                                         switch (x)
                                         {
                                             case > 1
                                                  and < 5:
                                                 break;
                                         }

                                         return x switch
                                                {
                                                    1
                                                    or 2 => 3,
                                                    _ => 0
                                                };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine, 5);
    }

    /// <summary>
    /// Verifies that the fix joins a combinator alone on its line with its right pattern, apart from a brace that keeps its own line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixJoinsALoneCombinatorAndMovesOneAboveABrace(string endOfLine)
    {
        const string testCode = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    void M(object o, int x)
                                    {
                                        var a = x is 1
                                                  {|RH5309:or|}
                                                  2;
                                        var c = o is P {|RH5309:and|}
                                                  {
                                                      A: 1,
                                                      B: 2
                                                  };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class P
                                 {
                                     public int A { get; set; }

                                     public int B { get; set; }
                                 }

                                 class C
                                 {
                                     void M(object o, int x)
                                     {
                                         var a = x is 1
                                                   or 2;
                                         var c = o is P
                                                   and
                                                   {
                                                       A: 1,
                                                       B: 2
                                                   };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies the specification example: the fix formats the code inside the patterns and leaves the code around the chain as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixFormatsTheCodeInsideThePatterns(string endOfLine)
    {
        const string testCode = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    void M(object o, int x)
                                    {
                                        var a = x is >  1 {|RH5309:or|}
                                            2;
                                        var b = o is P {|RH5309:and|} { A: 1,
                                                             B: 2 };
                                        var c = N(1,2) is 1 {|RH5309:or|}
                                            2;
                                        var d = o is P
                                                  {
                                                      A: 1,
                                                      B: 2
                                                  } {|RH5309:or|} null;
                                        var e = x is 1 {|RH5309:or|} (2
                                                           or 3);

                                        switch (o)
                                        {
                                            case P {|RH5309:and|} {
                                                     A: 1,
                                                     B: 2
                                                 } {|RH5309:or|}
                                                 null:
                                                break;
                                        }
                                    }

                                    int N(int a, int b)
                                    {
                                        return a + b;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class P
                                 {
                                     public int A { get; set; }

                                     public int B { get; set; }
                                 }

                                 class C
                                 {
                                     void M(object o, int x)
                                     {
                                         var a = x is > 1
                                                   or 2;
                                         var b = o is P
                                                   and
                                                   {
                                                       A: 1,
                                                       B: 2
                                                   };
                                         var c = N(1,2) is 1
                                                        or 2;
                                         var d = o is P
                                                   {
                                                       A: 1,
                                                       B: 2
                                                   }
                                                   or null;
                                         var e = x is 1
                                                   or
                                                   (
                                                       2
                                                       or 3
                                                   );

                                         switch (o)
                                         {
                                             case P
                                                  and {
                                                      A: 1,
                                                      B: 2
                                                  }
                                                  or null:
                                                 break;
                                         }
                                     }

                                     int N(int a, int b)
                                     {
                                         return a + b;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine, 6);
    }

    /// <summary>
    /// Verifies the specification example: in a <c>for</c> header and in a tuple, the fix writes the chain on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixWritesTheChainOnOneLineInAForHeaderAndInATuple(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        for (var i = 0; x is 1 {|RH5309:or|}
                                                             2; i++)
                                        {
                                        }

                                        var a = (x is 1 {|RH5309:or|}
                                                     2, 1);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x, int y)
                                     {
                                         for (var i = 0; x is 1 or 2; i++)
                                         {
                                         }

                                         var a = (x is 1 or 2, 1);
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies the specification example: the fix lays out the chain inside a parenthesized pattern and leaves the parentheses where they are
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixLeavesTheParenthesesAroundTheChain(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var a = x is not (1 {|RH5309:or|}
                                            2);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x, int y)
                                     {
                                         var a = x is not (1
                                                           or 2);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment in front of the combinator or outside the <c>is</c> expression does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixIsOfferedForACommentOutsideTheRefusedPlaces(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var a = x is 1 // one
                                            {|RH5309:or|} 2;

                                        N(x is 1 {|RH5309:or|}
                                          2,
                                          x + // one
                                          y);
                                    }

                                    void N(bool a, int b)
                                    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x, int y)
                                     {
                                         var a = x is 1 // one
                                                   or 2;

                                         N(x is 1
                                             or 2,
                                           x + // one
                                           y);
                                     }

                                     void N(bool a, int b)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered when the tested expression stays on its line, as written and as the formatter lays it out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixIsOfferedBehindATestedExpressionThatStaysOnItsLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var a = System.Math.Max(1, x) is 1 {|RH5309:or|}
                                            2;
                                        var b = N(() => x + 1) is 1 {|RH5309:or|}
                                            2;
                                        var c = (x > 0 ? 1 : 2) is 1 {|RH5309:or|}
                                            2;
                                    }

                                    int N(System.Func<int> f)
                                    {
                                        return f();
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         var a = System.Math.Max(1, x) is 1
                                                                       or 2;
                                         var b = N(() => x + 1) is 1
                                                                or 2;
                                         var c = (x > 0 ? 1 : 2) is 1
                                                                 or 2;
                                     }

                                     int N(System.Func<int> f)
                                     {
                                         return f();
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine, 3);
    }

    /// <summary>
    /// Verifies the specification example: the fix is offered for a chain in parentheses, which takes its column from its own left pattern, behind an <c>is</c> that would not keep its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixIsOfferedForAChainInParenthesesBehindAnIsThatWouldNotKeepItsColumn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var a = System.Math
                                                      .Max(1, x) is not (1 {|RH5309:or|}
                                            2);
                                        var b = x switch { 1 => 2, _ => 3 } is not (1 {|RH5309:or|}
                                            2);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         var a = System.Math
                                                       .Max(1, x) is not (1
                                                                          or 2);
                                         var b = x switch { 1 => 2, _ => 3 } is not (1
                                                                                     or 2);
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies the specification example: an opening brace or parenthesis with which the chain starts stays on the line of the <c>is</c>, and the lines behind it are laid out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixKeepsAnOpeningDelimiterOnTheLineOfTheIs(string endOfLine)
    {
        const string testCode = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    void M(P p, int x)
                                    {
                                        var a = p is {
                                            A: 1,
                                            B: 2
                                        } {|RH5309:or|} null;
                                        var b = x is (1
                                                      or 2) {|RH5309:or|}
                                            4;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class P
                                 {
                                     public int A { get; set; }

                                     public int B { get; set; }
                                 }

                                 class C
                                 {
                                     void M(P p, int x)
                                     {
                                         var a = p is {
                                                       A: 1,
                                                       B: 2
                                                   }
                                                   or null;
                                         var b = x is (
                                                          1
                                                          or 2
                                                   )
                                                   or 4;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that one application of the fix lays out every combinator of the chain, whatever is wrong with each of them
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            2\n                  {|RH5309:or|}\n                  3\n              {|RH5309:or|} 4 {|RH5309:or|} 5\n                  or 6;", "        var a = x is 1\n                  or 2\n                  or 3\n                  or 4\n                  or 5\n                  or 6;", DisplayName = "Every kind of misplaced combinator")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n\n            2;", "        var a = x is 1\n                  or 2;", DisplayName = "Blank line behind the combinator")]
    [DataRow("        var a = x is > 1 {|RH5309:and|}\n            < 5 {|RH5309:or|}\n            7;", "        var a = x is > 1\n                  and < 5\n                  or 7;", DisplayName = "Conjunction in front of a disjunction")]
    [DataRow("        var a = x switch\n                {\n                    1 {|RH5309:or|}\n                    > 2 {|RH5309:and|}\n                    < 5 => 1,\n                    _ => 0\n                };", "        var a = x switch\n                {\n                    1\n                    or > 2\n                       and < 5 => 1,\n                    _ => 0\n                };", DisplayName = "Conjunction behind a disjunction in an arm")]
    [DataRow("        var a = o is P\n                    {|RH5309:and|}\n                    {\n                        A: 1\n                    };", "        var a = o is P\n                  and\n                  {\n                      A: 1\n                  };", DisplayName = "Combinator outside its column above a brace")]
    [DataRow("        var a = o is null {|RH5309:or|}\n            not P;", "        var a = o is null\n                  or not P;", DisplayName = "Not in front of the right pattern")]
    [DataRow("        var a = o is P\n                  {\n                      A: 1,\n                      B: 2\n                  } {|RH5309:or|} null {|RH5309:or|} string;", "        var a = o is P\n                  {\n                      A: 1,\n                      B: 2\n                  }\n                  or null\n                  or string;", DisplayName = "Further combinator behind a pattern that spans lines")]
    public async Task FixLaysOutTheWholeChain(string statement, string expected)
    {
        await VerifyFixOfAStatement(statement, expected);
    }

    /// <summary>
    /// Verifies that a combinator is reported and fixed in a chain inside another pattern
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("RH5309-006")]
    [DataRow("        var a = o is P { A: 1 {|RH5309:or|}\n            2 };", "        var a = o is P { A: 1\n                            or 2 };", DisplayName = "Property pattern")]
    [DataRow("        var a = o is (1 {|RH5309:or|}\n            2, 3);", "        var a = o is (1\n                      or 2, 3);", DisplayName = "Positional pattern")]
    [DataRow("        var a = s is ['a' {|RH5309:or|}\n            'b', 'c'];", "        var a = s is ['a'\n                      or 'b', 'c'];", DisplayName = "List pattern")]
    [DataRow("        var a = s is ['a', .. \"b\" {|RH5309:or|}\n            \"c\"];", "        var a = s is ['a', .. \"b\"\n                              or \"c\"];", DisplayName = "Slice pattern")]
    public async Task FixLaysOutAChainInsideAnotherPattern(string statement, string expected)
    {
        await VerifyFixOfAStatement(statement, expected);
    }

    /// <summary>
    /// Verifies that a combinator is reported and fixed in a chain in the condition of a statement, a <c>when</c> clause, or a filter
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("RH5309-006")]
    [DataRow("        switch (y)\n        {\n            case 1 when x is 1 {|RH5309:or|}\n                2:\n                break;\n        }", "        switch (y)\n        {\n            case 1 when x is 1\n                          or 2:\n                break;\n        }", DisplayName = "When clause of a case label")]
    [DataRow("        var a = y switch\n                {\n                    1 when x is 1 {|RH5309:or|}\n                        2 => 1,\n                    _ => 0\n                };", "        var a = y switch\n                {\n                    1 when x is 1\n                             or 2 => 1,\n                    _ => 0\n                };", DisplayName = "When clause of an arm")]
    [DataRow("        try\n        {\n        }\n        catch (System.Exception e) when (e is System.IO.IOException {|RH5309:or|}\n            System.FormatException)\n        {\n        }", "        try\n        {\n        }\n        catch (System.Exception e) when (e is System.IO.IOException\n                                           or System.FormatException)\n        {\n        }", DisplayName = "Filter of a catch clause")]
    [DataRow("        if (x is 1 {|RH5309:or|}\n            2)\n        {\n        }", "        if (x is 1\n              or 2)\n        {\n        }", DisplayName = "Condition")]
    public async Task FixLaysOutAChainInACondition(string statement, string expected)
    {
        await VerifyFixOfAStatement(statement, expected);
    }

    /// <summary>
    /// Verifies that a combinator is reported and fixed in a chain inside another expression
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("RH5309-006")]
    [DataRow("        N(x is 1 {|RH5309:or|}\n          2, 1);", "        N(x is 1\n            or 2, 1);", DisplayName = "Argument")]
    [DataRow("        System.Func<int, bool> a = z => z is 1 {|RH5309:or|}\n            2;", "        System.Func<int, bool> a = z => z is 1\n                                          or 2;", DisplayName = "Lambda body")]
    [DataRow("        var a = new System.Diagnostics.ProcessStartInfo\n                {\n                    CreateNoWindow = x is 1 {|RH5309:or|}\n                        2\n                };", "        var a = new System.Diagnostics.ProcessStartInfo\n                {\n                    CreateNoWindow = x is 1\n                                       or 2\n                };", DisplayName = "Object initializer")]
    [DataRow("        var a = $\"{x is 1 {|RH5309:or|}\n            2}\";", "        var a = $\"{x is 1\n                     or 2}\";", DisplayName = "Interpolation")]
    public async Task FixLaysOutAChainInsideAnotherExpression(string statement, string expected)
    {
        await VerifyFixOfAStatement(statement, expected);
    }

    /// <summary>
    /// Verifies that a combinator is reported and fixed in a chain in a block or an arm inside a tuple, which is not written on one line
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("RH5309-006")]
    [DataRow("        (System.Func<bool>, int) a = (() =>\n                                      {\n                                          return x is 1 {|RH5309:or|}\n                                              2;\n                                      },\n                                      1);", "        (System.Func<bool>, int) a = (() =>\n                                      {\n                                          return x is 1\n                                                   or 2;\n                                      },\n                                      1);", DisplayName = "Block of a lambda in a tuple")]
    [DataRow("        var a = (x switch\n                 {\n                     1 {|RH5309:or|}\n                     2 => 1,\n                     _ => 0\n                 },\n                 1);", "        var a = (x switch\n                 {\n                     1\n                     or 2 => 1,\n                     _ => 0\n                 },\n                 1);", DisplayName = "Arm of a switch expression in a tuple")]
    public async Task FixLaysOutAChainInABlockOrAnArmInsideATuple(string statement, string expected)
    {
        await VerifyFixOfAStatement(statement, expected);
    }

    /// <summary>
    /// Verifies that the fix writes the chain on one line in each part of a <c>for</c> header and in a tuple
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [DataRow("        for (var a = x is 1 {|RH5309:or|}\n                         2; a; a = false)\n        {\n        }", "        for (var a = x is 1 or 2; a; a = false)\n        {\n        }", DisplayName = "Initializer")]
    [DataRow("        for (var a = true; a; a = x is 1\n            {|RH5309:or|} 2)\n        {\n        }", "        for (var a = true; a; a = x is 1 or 2)\n        {\n        }", DisplayName = "Incrementor")]
    [DataRow("        var a = (x is 1 {|RH5309:or|} 2\n                   or 3, 1);", "        var a = (x is 1 or 2 or 3, 1);", DisplayName = "Combinator in the middle of a line")]
    [DataRow("        var a = (o is P\n                   {|RH5309:and|}\n                   { A: 1 }, 1);", "        var a = (o is P and { A: 1 }, 1);", DisplayName = "Lone combinator above a pattern on one line")]
    [DataRow("        var a = (o is P {|RH5309:and|}\n                     {\n                         A: 1,\n                         B: 2\n                     }, 1);", "        var a = (o is P and { A: 1, B: 2 }, 1);", DisplayName = "Property pattern that spans lines")]
    public async Task FixWritesAJoinedChainOnOneLine(string statement, string expected)
    {
        await VerifyFixOfAStatement(statement, expected);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text in front of a combinator stays where it is
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [Requirement("RH5309-007")]
    [DataRow("        var a = x is 1\n\n                  // one\n                {|RH5309:or|} 2;", "        var a = x is 1\n\n                  // one\n                  or 2;", DisplayName = "Comment on a line of its own")]
    [DataRow("        var a = x is 1 /* one\n            two */\n                {|RH5309:or|} 2;", "        var a = x is 1 /* one\n            two */\n                  or 2;", DisplayName = "Comment that spans lines above the combinator")]
    [DataRow("        var a = x is 1\n#pragma warning disable CS0168\n                {|RH5309:or|} 2;", "        var a = x is 1\n#pragma warning disable CS0168\n                  or 2;", DisplayName = "Pragma directive")]
    [DataRow("        var a = x is 1\n#if UNDEFINED\n                  or 3\n#endif\n                {|RH5309:or|} 2;", "        var a = x is 1\n#if UNDEFINED\n                  or 3\n#endif\n                  or 2;", DisplayName = "Disabled text")]
    public async Task FixKeepsTheTriviaInFrontOfTheCombinator(string statement, string expected)
    {
        await VerifyFixOfAStatement(statement, expected);
    }

    /// <summary>
    /// Verifies that the fix changes nothing around the chain, whose combinators stand under the <c>is</c> where it is written
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("        var a = x is\n            1 {|RH5309:or|}\n            2;", "        var a = x is\n            1\n                  or 2;", DisplayName = "Break behind is")]
    [DataRow("        var a =  x  is 1 {|RH5309:or|}\n            2   ?  3:4;", "        var a =  x  is 1\n                    or 2   ?  3:4;", DisplayName = "Spaces around the tested expression and behind the chain")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            2;\n          y  =  1;", "        var a = x is 1\n                  or 2;\n          y  =  1;", DisplayName = "Statement on the next line")]
    [DataRow("        var a = o is  P {A: 1 {|RH5309:or|}\n            2};", "        var a = o is  P {A: 1\n                            or 2};", DisplayName = "Outer pattern around a property pattern")]
    public async Task FixLeavesTheCodeAroundTheChain(string statement, string expected)
    {
        await VerifyFixOfAStatement(statement, expected);
    }

    /// <summary>
    /// Verifies that an opening brace or parenthesis with which the chain starts stays where it is written, on a line of its own, while the closing delimiter moves to the column of the <c>is</c>, the subpatterns follow the <c>is</c>, and the pattern inside the parentheses follows the opening parenthesis
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [DataRow("        var a = p is\n            {\n                A: 1\n            } {|RH5309:or|} null;", "        var a = p is\n            {\n                      A: 1\n                  }\n                  or null;", DisplayName = "Brace")]
    [DataRow("        var a = x is\n            (\n                1\n                or 2\n            ) {|RH5309:or|} 4;", "        var a = x is\n            (\n                1\n                or 2\n                  )\n                  or 4;", DisplayName = "Parenthesis")]
    public async Task FixKeepsAnOpeningDelimiterOnItsOwnLine(string statement, string expected)
    {
        await VerifyFixOfAStatement(statement, expected);
    }

    /// <summary>
    /// Verifies that the closing delimiter of a positional or a list pattern with which the chain starts on the line of the <c>is</c> is placed under its opening delimiter, not under the <c>is</c>
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [DataRow("        var a = o is (1,\n            2) {|RH5309:or|}\n            (3, 4);", "        var a = o is (\n                         1,\n                         2\n                     )\n                  or (3, 4);", DisplayName = "Positional pattern")]
    [DataRow("        var a = s is ['a',\n            'b'] {|RH5309:or|}\n            null;", "        var a = s is [\n                         'a',\n                         'b'\n                     ]\n                  or null;", DisplayName = "List pattern")]
    public async Task FixPlacesAClosingDelimiterUnderTheOpeningDelimiterOnTheLineOfTheIs(string statement, string expected)
    {
        await VerifyFixOfAStatement(statement, expected);
    }

    /// <summary>
    /// Verifies that the fix keeps the text of a string that spans several lines in the chain
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [DataRow("        var a = s is @\"a\n        QQ or\n        b\" {|RH5309:or|}\n            \"c\";", "        var a = s is @\"a\n        QQ or\n        b\"\n                  or \"c\";", DisplayName = "Verbatim string")]
    [DataRow("        var a = s is \"/* a\" {|RH5309:or|}\n            \"// b\";", "        var a = s is \"/* a\"\n                  or \"// b\";", DisplayName = "Comment text in a string")]
    public async Task FixKeepsStrings(string statement, string expected)
    {
        await VerifyFixOfAStatement(statement, expected);
    }

    /// <summary>
    /// Verifies that a combinator alone on its line is joined with its right pattern and stays behind the comment in front of it, in an interpolated string that spans several lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [Requirement("RH5309-007")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixJoinsALoneCombinatorBehindACommentWithItsRightPattern(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    string M(int x, int y)
                                    {
                                        return $"""
                                                {x is 1
                                                   /* note */ {|RH5309:or|}
                                                   2}
                                                """;
                                    }
                                }
                                """";
        const string fixedCode = """"
                                 class C
                                 {
                                     string M(int x, int y)
                                     {
                                         return $"""
                                                 {x is 1
                                                    /* note */ or 2}
                                                 """;
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All application gives the result of the single fixes one after another for a chain inside a pattern of another chain and for two chains on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-006")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixAllLaysOutNestedChainsAndTwoChainsOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class P
                                {
                                    public int A { get; set; }
                                }

                                class C
                                {
                                    void M(object o, int x, int y)
                                    {
                                        var a = o is P { A: 1 {|RH5309:or|}
                                            2 } {|RH5309:or|}
                                            null;
                                        var b = y is 1 {|RH5309:or|}
                                            2 && x is 3 {|RH5309:or|}
                                            4;
                                        var c = x is 1 {|RH5309:or|}
                                            (2 {|RH5309:or|}
                                            3);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class P
                                 {
                                     public int A { get; set; }
                                 }

                                 class C
                                 {
                                     void M(object o, int x, int y)
                                     {
                                         var a = o is P
                                                   {
                                                       A: 1
                                                          or 2
                                                   }
                                                   or null;
                                         var b = y is 1
                                                   or 2 && x is 3
                                                             or 4;
                                         var c = x is 1
                                                   or
                                                   (
                                                       2
                                                       or 3
                                                   );
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine, 5);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class P
                                {
                                    public int A { get; set; }

                                    public int B { get; set; }
                                }

                                class C
                                {
                                    void M(object o, int x)
                                    {
                                        var a = x is 1
                                                  {|#0:or|}
                                                  2;
                                        var c = o is P {|#1:and|}
                                                  {
                                                      A: 1,
                                                      B: 2
                                                  };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class P
                                 {
                                     public int A { get; set; }

                                     public int B { get; set; }
                                 }

                                 class C
                                 {
                                     void M(object o, int x)
                                     {
                                         var a = x is 1
                                                   or 2;
                                         var c = o is P
                                                   and
                                                   {
                                                       A: 1,
                                                       B: 2
                                                   };
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}