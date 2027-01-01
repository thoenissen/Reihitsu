using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5309PatternCombinatorsShouldBeFormattedCorrectlyCodeFixProvider"/> on when the fix is withheld
/// </summary>
[TestClass]
public class RH5309PatternCombinatorsShouldBeFormattedCorrectlyWithheldFixTests : BatchCodeFixTestsBase<RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer, RH5309PatternCombinatorsShouldBeFormattedCorrectlyCodeFixProvider>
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
    /// Wraps the given statement in a method body, next to declarations that tested expressions of many kinds can use
    /// </summary>
    /// <param name="statement">The statement, indented for the method body</param>
    /// <returns>The source text</returns>
    private static string InMethodBetweenHelpers(string statement)
    {
        return $$"""
                 using System;
                 using System.Collections.Generic;
                 using System.Linq;

                 record P
                 {
                     public int A { get; set; }
                 }

                 class C
                 {
                     void M(object o, P p, int x, int y, string s)
                     {
                 {{statement}}
                     }

                     int N(Func<int> f)
                     {
                         return f();
                     }

                     int O(Func<int, int> f)
                     {
                         return f(1);
                     }

                     int Q(P p)
                     {
                         return p.A;
                     }

                     int R(int[] v)
                     {
                         return v.Length;
                     }

                     int S(P[] v)
                     {
                         return v.Length;
                     }
                 }
                 """;
    }

    /// <summary>
    /// Verifies the reports of the given statement, and that no fix is offered for any of them, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoFixOfAStatement(string statement)
    {
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(InMethod(statement), "\n"));
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(InMethod(statement), "\r\n"));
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

    /// <summary>
    /// Verifies that no fix is offered for a chain behind the given tested expression, whether the combinator ends its line or starts one outside its column, under LF and CRLF
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoFixBehindATestedExpression(string testedExpression, string first, string second)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(InMethodBetweenHelpers($"        var a = {testedExpression} is {first} {{|RH5309:or|}}\n            {second};"),
                                                            endOfLine));
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(InMethodBetweenHelpers($"        var a = {testedExpression} is {first}\n            {{|RH5309:or|}} {second};"),
                                                            endOfLine));
        }
    }

    /// <summary>
    /// Verifies that one application of the fix writes the combinator behind the given tested expression in the column of the <c>is</c>, whether the combinator ended its line or started one outside its column, under LF and CRLF
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixBehindATestedExpression(string testedExpression, string first, string second)
    {
        var start = $"        var a = {testedExpression} ";
        var expected = InMethodBetweenHelpers($"{start}is {first}\n{new string(' ', start.Length)}or {second};");

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(InMethodBetweenHelpers($"{start}is {first} {{|RH5309:or|}}\n            {second};"),
                                                          expected,
                                                          endOfLine,
                                                          1);
            await VerifyFixAllInOneIterationWithEndOfLine(InMethodBetweenHelpers($"{start}is {first}\n            {{|RH5309:or|}} {second};"),
                                                          expected,
                                                          endOfLine,
                                                          1);
        }
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: a comment behind a combinator of the chain, or one the formatter refuses in the tested expression, withholds the fix, and the combinators are reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-007")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleTriviaBehindACombinatorWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var a = x is 1 {|RH5309:or|} // one
                                            2;
                                        var b = x is 1
                                                  {|RH5309:or|} // one
                                                  2;
                                        var c = x is 1 {|RH5309:or|}
                                            2 {|RH5309:or|} // two
                                            3;
                                        var d = x + /* one */ y is 1 {|RH5309:or|}
                                            2;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: an <c>is</c> below the line its tested expression starts on withholds the fix, and the combinators are reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleIsBelowTheStartOfItsTestedExpressionWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var a = System.Math
                                           .Max(1, x)
                                           is 1 {|RH5309:or|}
                                            2;
                                        var b = System.Math.Max(1,
                                          x) is 1 {|RH5309:or|}
                                              2;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a tested expression that the formatter writes on several lines withholds the fix, and the combinators are reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleTestedExpressionTheFormatterWritesOnSeveralLinesWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                class P
                                {
                                    public int A { get; set; }
                                }

                                class C
                                {
                                    void M(int x)
                                    {
                                        var a = x switch { 1 => 2, _ => 3 } is 1 {|RH5309:or|}
                                            2;
                                        var b = new P { A = x } is { A: 1 }
                                            {|RH5309:or|} null;
                                        var c = N(() => { return x; }) is 1 {|RH5309:or|}
                                            2;
                                        var d = (x > 0 ? 1 : x < 0 ? 2 : 3) is 1 {|RH5309:or|}
                                            2;
                                        var e = (x switch { 1 => 2, _ => 3 } is 1 {|RH5309:or|}
                                            2, 1);
                                    }

                                    int N(System.Func<int> f)
                                    {
                                        return f();
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a query in the tested expression withholds the fix in an interpolated string too, where formatting the document would leave the query on its line, and the combinator is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleQueryInAnInterpolatedStringWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M()
                                    {
                                        var a = $"{(from v in new[] { 1, 2 } select v).Count() is 1 {|RH5309:or|}
                                            2}";
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment that starts on the line of a combinator that ends its line does not silence the report and withholds the fix
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("RH5309-007")]
    [DataRow("        var a = x is 1 {|RH5309:or|} // note\n            3;", DisplayName = "Line comment")]
    [DataRow("        var a = x is 1 {|RH5309:or|} /* note */\n            3;", DisplayName = "Block comment at the end of the line")]
    [DataRow("        var a = x is 1 {|RH5309:or|} /* note\n            note */\n            3;", DisplayName = "Block comment that spans lines, right pattern on its own line")]
    [DataRow("        var a = x is 1 {|RH5309:or|} /* note\n            note */ // note\n            3;", DisplayName = "Block comment that spans lines, line comment behind it")]
    public async Task CommentOnTheLineOfACombinatorAtTheEndOfItsLineWithholdsTheFix(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a comment that starts below a combinator that ends its line does not silence the report and withholds the fix
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("RH5309-007")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            /* note\n            note */ 3;", DisplayName = "Block comment that spans lines, below the combinator")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            // note\n            3;", DisplayName = "Line comment on its own line")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            /* note */\n            3;", DisplayName = "Block comment on its own line")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            /* note */ 3;", DisplayName = "Block comment in front of the right pattern")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            /** note */\n            3;", DisplayName = "Delimited documentation comment")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            /// note\n            3;", DisplayName = "Documentation comment")]
    public async Task CommentBelowACombinatorAtTheEndOfItsLineWithholdsTheFix(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a directive or disabled text below a combinator that ends its line does not silence the report and withholds the fix
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("RH5309-007")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n#pragma warning disable CS0168\n            3;", DisplayName = "Pragma directive")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n#if !UNDEFINED\n            2 {|RH5309:or|}\n#endif\n            3;", DisplayName = "Conditional directive")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n#if UNDEFINED\n            2 or\n#endif\n            3;", DisplayName = "Disabled text")]
    public async Task DirectiveBelowACombinatorAtTheEndOfItsLineWithholdsTheFix(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a comment that starts on the line of a combinator alone on its line does not silence the report and withholds the fix
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [Requirement("RH5309-007")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|} // note\n            3;", DisplayName = "Line comment")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|} /* note */\n            3;", DisplayName = "Block comment at the end of the line")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|} /* note\n            note */\n            3;", DisplayName = "Block comment that spans lines, right pattern on its own line")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|} /* note\n            note */ // note\n            3;", DisplayName = "Block comment that spans lines, line comment behind it")]
    public async Task CommentOnTheLineOfALoneCombinatorWithholdsTheFix(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a comment that starts below a combinator alone on its line does not silence the report and withholds the fix
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [Requirement("RH5309-007")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n            /* note\n            note */ 3;", DisplayName = "Block comment that spans lines, below the combinator")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n            // note\n            3;", DisplayName = "Line comment on its own line")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n            /* note */\n            3;", DisplayName = "Block comment on its own line")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n            /* note */ 3;", DisplayName = "Block comment in front of the right pattern")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n            /** note */\n            3;", DisplayName = "Delimited documentation comment")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n            /// note\n            3;", DisplayName = "Documentation comment")]
    public async Task CommentBelowALoneCombinatorWithholdsTheFix(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a directive or disabled text below a combinator alone on its line does not silence the report and withholds the fix
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [Requirement("RH5309-007")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n#pragma warning disable CS0168\n            3;", DisplayName = "Pragma directive")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n#if !UNDEFINED\n            2 {|RH5309:or|}\n#endif\n            3;", DisplayName = "Conditional directive")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n#if UNDEFINED\n            2 or\n#endif\n            3;", DisplayName = "Disabled text")]
    public async Task DirectiveBelowALoneCombinatorWithholdsTheFix(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that the fix is withheld for every shape the formatter refuses in the <c>is</c> expression or the chain, not only behind the reported combinator
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-007")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("        var a = x is 1\n                  or /* one */ 2 {|RH5309:or|}\n            3;", DisplayName = "Behind a combinator that is not reported")]
    [DataRow("        var a = x is 1 {|RH5309:or|} /* one */ 2\n                  or 3;", DisplayName = "Behind the combinator in the middle of a line")]
    [DataRow("        var a = x is not /* one */ 1 {|RH5309:and|}\n            not 2;", DisplayName = "Behind a not")]
    [DataRow("        var a = x is > /* one */ 1 {|RH5309:and|}\n            < 5;", DisplayName = "Behind a relational operator")]
    [DataRow("        var a = x is /* one */ 1 {|RH5309:or|}\n            2;", DisplayName = "Behind the is")]
    [DataRow("        switch (x)\n        {\n            case 1 {|RH5309:or|} // one\n                2:\n                break;\n        }", DisplayName = "Behind a combinator of a case label")]
    [DataRow("        var a = x switch\n                {\n                    1 {|RH5309:or|} // one\n                    2 => 1,\n                    _ => 0\n                };", DisplayName = "Behind a combinator of an arm")]
    [DataRow("        var a = (x is 1 {|RH5309:or|} // one\n                     2, 1);", DisplayName = "Behind a combinator in a tuple")]
    [DataRow("        var a = o is P { A: 1 or /* one */ 2 } {|RH5309:or|}\n            null;", DisplayName = "Behind a combinator of a chain inside a pattern")]
    public async Task TriviaInsideTheFormattedNodeWithholdsTheFix(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a comment the formatter refuses in the tested expression withholds the fix in an interpolated string that spans several lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-007")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task CommentInsideTheIsExpressionWithholdsTheFixInAnInterpolatedString(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    string M(int x, int y)
                                    {
                                        return $"""
                                                {x + /* one */ y is 1 {|RH5309:or|}
                                                    2}
                                                """;
                                    }
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment that shares a line with code withholds the fix when the fix would change that line, also where the comment is in a place that by itself does not withhold it
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    [DataRow("        var a = x is 1 /* one */ {|RH5309:or|}\n            2;", DisplayName = "In front of a combinator that ends its line")]
    [DataRow("        var a = x is 1\n                  /* one */ {|RH5309:or|}\n                  2;", DisplayName = "In front of a combinator alone on its line")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            2; // one", DisplayName = "Behind the last pattern")]
    [DataRow("        N(x is 1 {|RH5309:or|}\n          2, x + /* one */ y);", DisplayName = "Behind the statement around the chain")]
    public async Task CommentOnALineTheFixWouldChangeWithholdsTheFix(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a shape the formatter refuses outside the node the fix formats does not withhold the fix
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-007")]
    [DataRow("        var a = x\n                + // one\n                y is not (1 {|RH5309:or|}\n            2);", "        var a = x\n                + // one\n                y is not (1\n                          or 2);", DisplayName = "Tested expression of an is around the parentheses")]
    [DataRow("        var a = o is P { A: 1 {|RH5309:or|}\n            2,\n                         B: > // one\n                            1 };", "        var a = o is P { A: 1\n                            or 2,\n                         B: > // one\n                            1 };", DisplayName = "Chain around a chain in a property pattern")]
    [DataRow("        y = x + /* one */ y;\n        var a = x is 1 {|RH5309:or|}\n            2;", "        y = x + /* one */ y;\n        var a = x is 1\n                  or 2;", DisplayName = "Statement in front")]
    public async Task TriviaOutsideTheFormattedNodeDoesNotWithholdTheFix(string statement, string expected)
    {
        await VerifyFixOfAStatement(statement, expected);
    }

    /// <summary>
    /// Verifies that the fix is withheld for every chain behind an <c>is</c> on a later line than its tested expression starts on
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("        var a = System.Math.Max(1,\n                                x) is 1\n            {|RH5309:or|} 2;", DisplayName = "Combinator outside its column")]
    [DataRow("        var a = x\n                is 1 {|RH5309:or|}\n                2;", DisplayName = "Is that starts its line")]
    [DataRow("        var a = (System.Math\n                       .Max(1, x) is 1 {|RH5309:or|}\n                     2, 1);", DisplayName = "Tuple")]
    public async Task IsBelowTheStartOfItsTestedExpressionWithholdsTheFix(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that the fix is withheld behind a tested expression on one line with an object initializer, which the formatter writes on several lines
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("new P { A = 1 }", "null", "not null", DisplayName = "Object initializer")]
    [DataRow("(new P { A = 1 })", "null", "not null", DisplayName = "Object initializer in parentheses")]
    [DataRow("Q(new P { A = 1 })", "1", "2", DisplayName = "Object initializer as an argument")]
    [DataRow("Q(new() { A = 1 })", "1", "2", DisplayName = "Target-typed object initializer")]
    [DataRow("new P { }", "null", "not null", DisplayName = "Empty object initializer")]
    [DataRow("new P { A = 1 }.A", "1", "2", DisplayName = "Member of an object initializer")]
    [DataRow("S([new P { A = 1 }])", "1", "2", DisplayName = "Object initializer in a collection expression")]
    public async Task ObjectInitializerInTheTestedExpressionWithholdsTheFix(string testedExpression, string first, string second)
    {
        await VerifyNoFixBehindATestedExpression(testedExpression, first, second);
    }

    /// <summary>
    /// Verifies that the fix is withheld behind a tested expression on one line with a collection initializer, which the formatter writes on several lines
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("new List<int> { 1, 2 }", "null", "not null", DisplayName = "Collection initializer")]
    [DataRow("new Dictionary<int, int> { { 1, 2 } }", "null", "not null", DisplayName = "Dictionary initializer")]
    [DataRow("new Dictionary<int, int> { [1] = 2 }", "null", "not null", DisplayName = "Dictionary initializer with indexers")]
    public async Task CollectionInitializerInTheTestedExpressionWithholdsTheFix(string testedExpression, string first, string second)
    {
        await VerifyNoFixBehindATestedExpression(testedExpression, first, second);
    }

    /// <summary>
    /// Verifies that the fix is withheld behind a tested expression on one line with an anonymous object or a <c>with</c> expression, which the formatter writes on several lines
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("new { A = 1 }", "null", "not null", DisplayName = "Anonymous object")]
    [DataRow("p with { A = 1 }", "null", "not null", DisplayName = "With expression")]
    [DataRow("(p with { A = 1 })", "null", "not null", DisplayName = "With expression in parentheses")]
    public async Task AnonymousObjectOrWithExpressionInTheTestedExpressionWithholdsTheFix(string testedExpression, string first, string second)
    {
        await VerifyNoFixBehindATestedExpression(testedExpression, first, second);
    }

    /// <summary>
    /// Verifies that the fix is withheld behind a tested expression on one line with a <c>switch</c> expression, which the formatter writes on several lines
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("x switch { 1 => 2, _ => 3 }", "1", "2", DisplayName = "Switch expression")]
    [DataRow("N(() => x switch { 1 => 2, _ => 3 })", "1", "2", DisplayName = "Switch expression in a lambda")]
    [DataRow("$\"{x switch { 1 => 2, _ => 3 }}\"", "\"1\"", "\"2\"", DisplayName = "Switch expression in an interpolation")]
    public async Task SwitchExpressionInTheTestedExpressionWithholdsTheFix(string testedExpression, string first, string second)
    {
        await VerifyNoFixBehindATestedExpression(testedExpression, first, second);
    }

    /// <summary>
    /// Verifies that the fix is withheld behind a tested expression on one line with an anonymous function that has a block body, which the formatter writes on several lines
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("N(() => { return x; })", "1", "2", DisplayName = "Lambda with a block body")]
    [DataRow("O(v => { return v; })", "1", "2", DisplayName = "Lambda with a parameter and a block body")]
    [DataRow("N(delegate { return x; })", "1", "2", DisplayName = "Anonymous method")]
    [DataRow("new[] { 1, 2 }.Select(v => { return v; }).Count()", "1", "2", DisplayName = "Lambda with a block body in a call chain")]
    public async Task AnonymousFunctionWithABlockBodyInTheTestedExpressionWithholdsTheFix(string testedExpression, string first, string second)
    {
        await VerifyNoFixBehindATestedExpression(testedExpression, first, second);
    }

    /// <summary>
    /// Verifies that the fix is withheld behind a tested expression on one line with a query, which the formatter writes on several lines
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("(from v in new[] { 1, 2 } select v)", "null", "not null", DisplayName = "Query")]
    [DataRow("(from v in new[] { 1, 2 } select v).Count()", "1", "2", DisplayName = "Query in a call chain")]
    public async Task QueryInTheTestedExpressionWithholdsTheFix(string testedExpression, string first, string second)
    {
        await VerifyNoFixBehindATestedExpression(testedExpression, first, second);
    }

    /// <summary>
    /// Verifies that the fix is withheld behind a tested expression on one line with a conditional inside a conditional, which the formatter writes on several lines
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("(x > 0 ? 1 : x < 0 ? 2 : 3)", "1", "2", DisplayName = "Conditional inside a conditional")]
    [DataRow("(x > 0 ? 1 : (x < 0 ? 2 : 3))", "1", "2", DisplayName = "Conditional in parentheses inside a conditional")]
    public async Task NestedConditionalInTheTestedExpressionWithholdsTheFix(string testedExpression, string first, string second)
    {
        await VerifyNoFixBehindATestedExpression(testedExpression, first, second);
    }

    /// <summary>
    /// Verifies that the fix is withheld behind a tested expression that the formatter writes on several lines also in a joined chain, which the fix would write on one line
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("        var a = (x switch { 1 => 2, _ => 3 } is 1\n            {|RH5309:or|} 2, 1);", DisplayName = "Tuple")]
    [DataRow("        for (var i = 0; x switch { 1 => 2, _ => 3 } is 1 {|RH5309:or|}\n            2; i++)\n        {\n        }", DisplayName = "For header")]
    public async Task TestedExpressionTheFormatterWritesOnSeveralLinesWithholdsTheFixOfAJoinedChain(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that the fix is offered behind a name, a call, or an access that the formatter leaves on its line
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("x", "1", "2", DisplayName = "Name")]
    [DataRow("s.Trim().Substring(1).Length", "1", "2", DisplayName = "Call chain")]
    [DataRow("s[0]", "'1'", "'2'", DisplayName = "Element access")]
    [DataRow("s?.Length", "1", "2", DisplayName = "Conditional access")]
    [DataRow("O(v => v + x)", "1", "2", DisplayName = "Lambda with an expression body")]
    public async Task TestedNameCallOrAccessDoesNotWithholdTheFix(string testedExpression, string first, string second)
    {
        await VerifyFixBehindATestedExpression(testedExpression, first, second);
    }

    /// <summary>
    /// Verifies that the fix is offered behind a tested expression with an operator that the formatter leaves on its line
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("(long)x", "1", "2", DisplayName = "Cast")]
    [DataRow("o as string", "\"1\"", "\"2\"", DisplayName = "As")]
    [DataRow("(o ?? s)", "1", "2", DisplayName = "Coalescing")]
    [DataRow("(o ?? throw new Exception())", "1", "2", DisplayName = "Throw expression")]
    [DataRow("x++", "1", "2", DisplayName = "Postfix operator")]
    [DataRow("(x > 0 ? 1 : 2)", "1", "2", DisplayName = "Conditional")]
    public async Task TestedOperatorDoesNotWithholdTheFix(string testedExpression, string first, string second)
    {
        await VerifyFixBehindATestedExpression(testedExpression, first, second);
    }

    /// <summary>
    /// Verifies that the fix is offered behind a tested expression that creates a value that the formatter leaves on its line
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("default(int)", "1", "2", DisplayName = "Default")]
    [DataRow("new P()", "null", "not null", DisplayName = "Object creation without an initializer")]
    [DataRow("new[] { 1, 2 }", "null", "not null", DisplayName = "Array initializer")]
    [DataRow("new int[,] { { 1, 2 }, { 3, 4 } }", "null", "not null", DisplayName = "Array initializer in two dimensions")]
    [DataRow("new int[][] { new[] { 1 }, new[] { 2 } }", "null", "not null", DisplayName = "Nested arrays")]
    [DataRow("R([1, 2])", "1", "2", DisplayName = "Collection expression")]
    [DataRow("$\"{x}\"", "\"1\"", "\"2\"", DisplayName = "Interpolated string")]
    [DataRow("(x, y)", "(1, 1)", "(2, 2)", DisplayName = "Tuple")]
    public async Task TestedExpressionThatCreatesAValueDoesNotWithholdTheFix(string testedExpression, string first, string second)
    {
        await VerifyFixBehindATestedExpression(testedExpression, first, second);
    }

    /// <summary>
    /// Verifies that the fix is offered behind an <c>is</c> expression in parentheses that the formatter leaves on its line
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("(x is 1)", "true", "false", DisplayName = "Is in parentheses")]
    [DataRow("(o is P { A: 1 })", "true", "false", DisplayName = "Property pattern in parentheses")]
    [DataRow("(x is 1 or 2)", "true", "false", DisplayName = "Chain on one line in parentheses")]
    public async Task TestedPatternInParenthesesDoesNotWithholdTheFix(string testedExpression, string first, string second)
    {
        await VerifyFixBehindATestedExpression(testedExpression, first, second);
    }

    /// <summary>
    /// Verifies that the fix is offered behind a tested expression whose spaces the formatter changes or whose line is longer than the maximum line length, and that the formatter leaves on its line
    /// </summary>
    /// <param name="testedExpression">The tested expression, on one line</param>
    /// <param name="first">The first pattern of the chain</param>
    /// <param name="second">The second pattern of the chain</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [DataRow("Math . Max( 1 ,x )", "1", "2", DisplayName = "Spaces that the formatter changes")]
    [DataRow("Math.Max(Math.Max(x, 1000000000), Math.Max(Math.Max(x + 1000000001, y + 1000000002), Math.Max(x + 1000000003, y + 1000000004)) + Math.Max(x + 1000000005, y + 1000000006))", "1", "2", DisplayName = "Line longer than the maximum line length")]
    public async Task TestedExpressionWithIrregularSpacesOrExcessiveLengthDoesNotWithholdTheFix(string testedExpression, string first, string second)
    {
        await VerifyFixBehindATestedExpression(testedExpression, first, second);
    }

    /// <summary>
    /// Verifies that one Fix All application corrects the chains in front of and behind a chain whose fix is withheld, and leaves that chain as written and reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-008")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixAllLeavesAChainWhoseFixIsWithheld(string endOfLine)
    {
        const string testCode = "        var a = x is 1 {|RH5309:or|}\n            2;\n        var b = x switch { 1 => 2, _ => 3 } is 1 {|RH5309:or|}\n            2;\n        var c = y is 1 {|RH5309:or|}\n            2;";
        const string fixedCode = "        var a = x is 1\n                  or 2;\n        var b = x switch { 1 => 2, _ => 3 } is 1 {|RH5309:or|}\n            2;\n        var c = y is 1\n                  or 2;";

        await Verify(ConvertEndOfLine(InMethod(testCode), endOfLine),
                     ConvertEndOfLine(InMethod(fixedCode), endOfLine),
                     test =>
                     {
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 2;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that the fix, which lays out its result through the formatter, is not offered in a file with a syntax error,
    /// while the diagnostic is still reported, and that it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              class C
                              {
                                  bool M(int x)
                                  {
                                      return x is 1 or
                                          2;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x, int y)
                                    {
                                        var a = x is 1 // one
                                            {|#0:or|} 2;

                                        N(x is 1 {|#1:or|}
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

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}