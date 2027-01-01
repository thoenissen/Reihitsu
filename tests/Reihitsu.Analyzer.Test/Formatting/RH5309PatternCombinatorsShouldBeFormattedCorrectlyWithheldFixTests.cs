using System.Threading.Tasks;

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
    /// Verifies that a comment, a directive, or disabled text behind a combinator that ends its line does not silence the report and withholds the fix
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-001")]
    [Requirement("RH5309-007")]
    [DataRow("        var a = x is 1 {|RH5309:or|} // note\n            3;", DisplayName = "Line comment")]
    [DataRow("        var a = x is 1 {|RH5309:or|} /* note */\n            3;", DisplayName = "Block comment at the end of the line")]
    [DataRow("        var a = x is 1 {|RH5309:or|} /* note\n            note */\n            3;", DisplayName = "Block comment that spans lines, right pattern on its own line")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            /* note\n            note */ 3;", DisplayName = "Block comment that spans lines, below the combinator")]
    [DataRow("        var a = x is 1 {|RH5309:or|} /* note\n            note */ // note\n            3;", DisplayName = "Block comment that spans lines, line comment behind it")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            // note\n            3;", DisplayName = "Line comment on its own line")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            /* note */\n            3;", DisplayName = "Block comment on its own line")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            /* note */ 3;", DisplayName = "Block comment in front of the right pattern")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            /** note */\n            3;", DisplayName = "Delimited documentation comment")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n            /// note\n            3;", DisplayName = "Documentation comment")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n#pragma warning disable CS0168\n            3;", DisplayName = "Pragma directive")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n#if !UNDEFINED\n            2 {|RH5309:or|}\n#endif\n            3;", DisplayName = "Conditional directive")]
    [DataRow("        var a = x is 1 {|RH5309:or|}\n#if UNDEFINED\n            2 or\n#endif\n            3;", DisplayName = "Disabled text")]
    public async Task TriviaBehindACombinatorAtTheEndOfItsLineWithholdsTheFix(string statement)
    {
        await VerifyNoFixOfAStatement(statement);
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text behind a combinator alone on its line does not silence the report and withholds the fix
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5309-003")]
    [Requirement("RH5309-007")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|} // note\n            3;", DisplayName = "Line comment")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|} /* note */\n            3;", DisplayName = "Block comment at the end of the line")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|} /* note\n            note */\n            3;", DisplayName = "Block comment that spans lines, right pattern on its own line")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n            /* note\n            note */ 3;", DisplayName = "Block comment that spans lines, below the combinator")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|} /* note\n            note */ // note\n            3;", DisplayName = "Block comment that spans lines, line comment behind it")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n            // note\n            3;", DisplayName = "Line comment on its own line")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n            /* note */\n            3;", DisplayName = "Block comment on its own line")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n            /* note */ 3;", DisplayName = "Block comment in front of the right pattern")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n            /** note */\n            3;", DisplayName = "Delimited documentation comment")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n            /// note\n            3;", DisplayName = "Documentation comment")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n#pragma warning disable CS0168\n            3;", DisplayName = "Pragma directive")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n#if !UNDEFINED\n            2 {|RH5309:or|}\n#endif\n            3;", DisplayName = "Conditional directive")]
    [DataRow("        var a = x is 1\n                  {|RH5309:or|}\n#if UNDEFINED\n            2 or\n#endif\n            3;", DisplayName = "Disabled text")]
    public async Task TriviaBehindALoneCombinatorWithholdsTheFix(string statement)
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