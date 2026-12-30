using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzer"/> and <see cref="RH5302LogicalExpressionsShouldBeFormattedCorrectlyCodeFixProvider"/> on a <c>&amp;&amp;</c> or <c>||</c> that stands on a line without its right operand
/// </summary>
[TestClass]
public class RH5302LogicalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests : BatchCodeFixTestsBase<RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzer, RH5302LogicalExpressionsShouldBeFormattedCorrectlyCodeFixProvider>
{
    #region Fields

    /// <summary>
    /// The line endings
    /// </summary>
    private static readonly string[] _lineEndings = ["\n", "\r\n"];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Wraps the given statements in a method body
    /// </summary>
    /// <param name="statements">The statements, indented for the method body</param>
    /// <returns>The source text</returns>
    private static string InMethod(string statements)
    {
        return $"class C\n{{\n    void M(bool a, bool b, bool c, int n)\n    {{\n{statements}\n    }}\n\n    bool Get(bool x, int y)\n    {{\n        return x;\n    }}\n}}";
    }

    /// <summary>
    /// Wraps the given member in a class
    /// </summary>
    /// <param name="member">The member, its first line without indentation</param>
    /// <returns>The source text</returns>
    private static string InClass(string member)
    {
        return $"class C\n{{\n    {member}\n}}";
    }

    /// <summary>
    /// Verifies the reports of the given statement and that the fix gives the expected one, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixOfALoneOperator(string statement, string expected)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyCodeFixWithEndOfLine(InMethod(statement), InMethod(expected), endOfLine);
        }
    }

    /// <summary>
    /// Verifies that the code between an operator and its right operand does not silence the report, and that no fix is offered,
    /// under LF and CRLF
    /// </summary>
    /// <param name="gap">The code between the operator and its operand</param>
    /// <param name="end">The code behind the operand</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTriviaBehindALoneOperatorWithholdsTheFix(string gap, string end)
    {
        var source = InMethod($"        var x = a\n                {{|RH5302:&&|}}{gap}b{end};");

        foreach (var endOfLine in _lineEndings)
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
        }
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: an operator is reported when its right operand starts on a later line, also in its column and behind a comment, and is not reported when the operand starts on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5302-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleOperatorWithoutItsRightOperandOnItsLineIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(bool a, bool b, bool c)
                                    {
                                        var x = a
                                                {|RH5302:&&|}
                                                b;
                                        var y = a
                                                || b
                                                   {|RH5302:&&|}

                                                   c;
                                        var z = a
                                                /* note */ {|RH5302:&&|}
                                                b;
                                        var v = a
                                                /* note */ && b;
                                        var w = a
                                                && (b
                                                    || c);

                                        return x;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: with a comment behind it, an operator is reported without a fix when its right operand starts on a later line, and is not reported when the operand stands behind the comment on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5302-005")]
    [Requirement("RH5302-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCommentBehindALoneOperatorWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(bool a, bool b)
                                    {
                                        var x = a
                                                {|RH5302:&&|} // note
                                                b;
                                        var y = a
                                                && /* note */ b;

                                        return x;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that an operator without its right operand on its line is reported, whichever operator of an expression it is, and
    /// that the fix joins the two, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5302-004")]
    [Requirement("RH5302-006")]
    [DataRow("        var x = a\n                {|RH5302:&&|}\n                b;", "        var x = a\n                && b;", DisplayName = "Logical and")]
    [DataRow("        var x = a\n                {|RH5302:|||}\n                b;", "        var x = a\n                || b;", DisplayName = "Logical or")]
    [DataRow("        var x = a\n                {|RH5302:&&|}\n\n                b;", "        var x = a\n                && b;", DisplayName = "Blank line behind the operator")]
    [DataRow("        var x = a\n                && b\n                {|RH5302:&&|}\n                c\n                && a;", "        var x = a\n                && b\n                && c\n                && a;", DisplayName = "Middle operator of a chain")]
    [DataRow("        var x = a\n                || b\n                   {|RH5302:&&|}\n                   c;", "        var x = a\n                || b\n                   && c;", DisplayName = "Operator that binds tighter")]
    [DataRow("        var x = a\n                {|RH5302:&&|}\n                (b\n                 || c);", "        var x = a\n                && (b\n                    || c);", DisplayName = "Right operand that spans lines")]
    public async Task FixJoinsALoneOperatorWithItsRightOperand(string statement, string expected)
    {
        await VerifyFixOfALoneOperator(statement, expected);
    }

    /// <summary>
    /// Verifies that an operator without its right operand on its line is reported behind a comment or a directive, and that the fix
    /// joins the two, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5302-004")]
    [Requirement("RH5302-006")]
    [DataRow("        var x = a // note\n                {|RH5302:&&|}\n                b;", "        var x = a // note\n                && b;", DisplayName = "Comment behind the left operand")]
    [DataRow("        var x = a\n                // note\n                {|RH5302:&&|}\n                b;", "        var x = a\n\n                // note\n                && b;", DisplayName = "Comment line above the operator")]
    [DataRow("        var x = a\n#pragma warning disable CS0168\n                {|RH5302:&&|}\n                b;", "        var x = a\n#pragma warning disable CS0168\n                && b;", DisplayName = "Directive above the operator")]
    public async Task FixJoinsALoneOperatorBehindACommentOrADirective(string statement, string expected)
    {
        await VerifyFixOfALoneOperator(statement, expected);
    }

    /// <summary>
    /// Verifies that an operator without its right operand on its line is reported inside another construct, and that the fix joins
    /// the two, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5302-004")]
    [Requirement("RH5302-006")]
    [DataRow("        Get(a\n            {|RH5302:&&|}\n            b, 1);", "        Get(a\n            && b, 1);", DisplayName = "In an argument")]
    [DataRow("        System.Func<bool> f = () => a\n                                    {|RH5302:&&|}\n                                    b;", "        System.Func<bool> f = () => a\n                                    && b;", DisplayName = "In a lambda body")]
    [DataRow("        var s = $\"{a\n                   {|RH5302:&&|}\n                   b}\";", "        var s = $\"{a\n                   && b}\";", DisplayName = "In an interpolation hole")]
    [DataRow("        if (a\n            {|RH5302:|||}\n            b)\n        {\n        }", "        if (a\n            || b)\n        {\n        }", DisplayName = "In a condition")]
    [DataRow("        var x = (a\n                 {|RH5302:|||}\n                 b) && c;", "        var x = (a\n                 || b) && c;", DisplayName = "In a parenthesized operand")]
    [DataRow("        (System.Func<bool>, int) x = (() =>\n                                      {\n                                          return a\n                                                 {|RH5302:&&|}\n                                                 b;\n                                      },\n                                      1);", "        (System.Func<bool>, int) x = (() =>\n                                      {\n                                          return a\n                                                 && b;\n                                      },\n                                      1);", DisplayName = "In the block of a lambda in a tuple")]
    [DataRow("        var x = (new System.Diagnostics.ProcessStartInfo\n                 {\n                     CreateNoWindow = a\n                                      {|RH5302:&&|}\n                                      b\n                 },\n                 1);", "        var x = (new System.Diagnostics.ProcessStartInfo\n                 {\n                     CreateNoWindow = a\n                                      && b\n                 },\n                 1);", DisplayName = "In an object initializer in a tuple")]
    [DataRow("        var x = (n switch\n                 {\n                     _ => a\n                          {|RH5302:&&|}\n                          b\n                 },\n                 1);", "        var x = (n switch\n                 {\n                     _ => a\n                          && b\n                 },\n                 1);", DisplayName = "In an arm of a switch expression in a tuple")]
    public async Task FixJoinsALoneOperatorInsideAnotherConstruct(string statement, string expected)
    {
        await VerifyFixOfALoneOperator(statement, expected);
    }

    /// <summary>
    /// Verifies that an operator without its right operand on its line is joined with it and stays behind the comment in front
    /// of it, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5302-004")]
    [Requirement("RH5302-006")]
    public async Task FixJoinsALoneOperatorBehindACommentWithItsRightOperand(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  string M(bool a, bool b) => $"""
                                      {a
                                       /* note */ {|RH5302:&&|}
                                                  b}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       string M(bool a, bool b) => $"""
                                           {a
                                            /* note */ && b}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that an operator without its right operand on its line is reported and fixed in the places of a member that hold an expression, under LF and CRLF
    /// </summary>
    /// <param name="member">The member, with markup for every expected diagnostic</param>
    /// <param name="expected">The member after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5302-004")]
    [Requirement("RH5302-006")]
    [DataRow("bool N(bool a, bool b) => a\n                              {|RH5302:&&|}\n                              b;", "bool N(bool a, bool b) => a\n                              && b;", DisplayName = "In an expression body")]
    [DataRow("[System.Obsolete(\"\", true\n                         {|RH5302:&&|}\n                         false)]\n    void N()\n    {\n    }", "[System.Obsolete(\"\", true\n                         && false)]\n    void N()\n    {\n    }", DisplayName = "In an attribute argument")]
    [DataRow("bool N(bool a, bool b)\n    {\n        return a\n               {|RH5302:|||}\n               b;\n    }", "bool N(bool a, bool b)\n    {\n        return a\n               || b;\n    }", DisplayName = "In a return statement")]
    [DataRow("System.Collections.Generic.IEnumerable<bool> N(bool a, bool b)\n    {\n        yield return a\n                     {|RH5302:|||}\n                     b;\n    }", "System.Collections.Generic.IEnumerable<bool> N(bool a, bool b)\n    {\n        yield return a\n                     || b;\n    }", DisplayName = "In a yield return statement")]
    [DataRow("bool _x = true\n              {|RH5302:&&|}\n              false;", "bool _x = true\n              && false;", DisplayName = "In a field initializer")]
    public async Task FixJoinsALoneOperatorInAMember(string member, string expected)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyCodeFixWithEndOfLine(InClass(member), InClass(expected), endOfLine);
        }
    }

    /// <summary>
    /// Verifies that an operator that stands outside its column and without its right operand on its line gets one diagnostic, and that one fix corrects both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5302-003")]
    [Requirement("RH5302-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task LoneOperatorOutsideItsColumnIsReportedOnce(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(bool a, bool b, bool c)
                                    {
                                        var x = a
                                            {|RH5302:&&|}
                                            b;

                                        return x;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     bool M(bool a, bool b, bool c)
                                     {
                                         var x = a
                                                 && b;

                                         return x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: one application of the fix joins every operator of the chain with its right operand
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5302-004")]
    [Requirement("RH5302-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixJoinsEveryLoneOperatorOfTheChain(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(bool a, bool b, bool c)
                                    {
                                        var x = a
                                                {|RH5302:&&|}
                                                b
                                                {|RH5302:&&|}

                                                c;

                                        return x;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     bool M(bool a, bool b, bool c)
                                     {
                                         var x = a
                                                 && b
                                                 && c;

                                         return x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: in a <c>for</c> header and in a tuple, the fix writes the chain on one line, one fix at a time and with one Fix All application
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5302-004")]
    [Requirement("RH5302-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixWritesTheChainOnOneLineInAForHeaderAndInATuple(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        for (var i = 0; a
                                                        {|RH5302:&&|}
                                                        b; i++)
                                        {
                                        }

                                        var x = (a
                                                 {|RH5302:|||}
                                                 b, 1);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, bool b)
                                     {
                                         for (var i = 0; a && b; i++)
                                         {
                                         }

                                         var x = (a || b, 1);
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment between an operator and a right operand on a later line does not silence the report, and that no fix
    /// is offered, under LF and CRLF
    /// </summary>
    /// <param name="gap">The code between the operator and its operand</param>
    /// <param name="end">The code behind the operand</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5302-005")]
    [Requirement("RH5302-006")]
    [DataRow(" // note\n                ", "", DisplayName = "Line comment")]
    [DataRow(" /* note */\n                ", "", DisplayName = "Block comment at the end of the operator's line")]
    [DataRow(" /* note\n                note */ ", "", DisplayName = "Block comment that spans lines")]
    [DataRow("\n                // note\n                ", "", DisplayName = "Line comment on its own line")]
    [DataRow("\n                /* note */\n                ", "", DisplayName = "Block comment on its own line")]
    [DataRow("\n                /* note */ ", "", DisplayName = "Block comment in front of it on its line")]
    [DataRow("\n                /** note */\n                ", "", DisplayName = "Delimited documentation comment on its own line")]
    [DataRow("\n                /// note\n                ", "", DisplayName = "Documentation comment on its own line")]
    public async Task CommentBehindALoneOperatorWithholdsTheFix(string gap, string end)
    {
        await VerifyTriviaBehindALoneOperatorWithholdsTheFix(gap, end);
    }

    /// <summary>
    /// Verifies that a directive or disabled text between an operator and a right operand on a later line does not silence the
    /// report, and that no fix is offered, under LF and CRLF
    /// </summary>
    /// <param name="gap">The code between the operator and its operand</param>
    /// <param name="end">The code behind the operand</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5302-005")]
    [Requirement("RH5302-006")]
    [DataRow("\n#pragma warning disable CS0168\n                ", "", DisplayName = "Pragma directive")]
    [DataRow("\n#region Note\n                ", "\n#endregion\n                ", DisplayName = "Region directive")]
    [DataRow("\n#if !X\n                ", "\n#else\n                c\n#endif\n                ", DisplayName = "Conditional directive")]
    [DataRow("\n#if X\n                c\n#else\n                ", "\n#endif\n                ", DisplayName = "Disabled text")]
    public async Task DirectiveBehindALoneOperatorWithholdsTheFix(string gap, string end)
    {
        await VerifyTriviaBehindALoneOperatorWithholdsTheFix(gap, end);
    }

    /// <summary>
    /// Verifies that a comment in front of or behind an operator that has its right operand on its line is not a reason to report it, under LF and CRLF
    /// </summary>
    /// <param name="line">The line of the operator</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5302-006")]
    [DataRow("&& /* note */ b", DisplayName = "Block comment behind the operator")]
    [DataRow("&& /** note */ b", DisplayName = "Documentation comment behind the operator")]
    [DataRow("/* note */ && b", DisplayName = "Block comment in front of the operator")]
    [DataRow("/* note */ && /* note */ b", DisplayName = "Block comment on both sides")]
    public async Task OperatorWithACommentBesideItAndItsRightOperandOnItsLineIsNotReported(string line)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await Verify(ConvertEndOfLine(InMethod($"        var x = a\n                {line};"), endOfLine));
        }
    }

    /// <summary>
    /// Verifies that the fix of an operator chain inside an interpolated string leaves the clauses of a query in it as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-BREAK-106")]
    [Requirement("FMT-PIPE-024")]
    public async Task VerifyFixInsideAnInterpolatedStringKeepsTheClausesOfAQuery(string endOfLine)
    {
        const string source = """
                              using System.Linq;

                              class C
                              {
                                  void M(int[] xs, bool b)
                                  {
                                      var a = $"{(from x in xs where x > 0 select x).Any() && b {|RH5302:&&|}
                                          xs.Any()} items";
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Linq;

                                   class C
                                   {
                                       void M(int[] xs, bool b)
                                       {
                                           var a = $"{(from x in xs where x > 0 select x).Any() && b
                                                      && xs.Any()} items";
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the other side: outside an interpolated string, the fix of an operator chain writes one line per clause of a query in it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-PIPE-024")]
    public async Task VerifyFixOutsideAnInterpolatedStringWritesOneClausePerLine(string endOfLine)
    {
        const string source = """
                              using System.Linq;

                              class C
                              {
                                  void M(int[] xs, bool b)
                                  {
                                      var c = (from x in xs where x > 0 select x).Any() && b {|RH5302:&&|}
                                          xs.Any();
                                  }
                              }
                              """;

        const string fixedSource = """
                                   using System.Linq;

                                   class C
                                   {
                                       void M(int[] xs, bool b)
                                       {
                                           var c = (from x in xs
                                                    where x > 0
                                                    select x).Any() && b
                                                   && xs.Any();
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(bool a, bool b, bool c)
                                    {
                                        var x = a
                                                {|#0:&&|}
                                                b;
                                        var y = a
                                                {|#1:&&|}
                                                (b
                                                 {|#2:|||}
                                                 c);
                                        var z = c
                                                {|#3:|||}
                                                a
                                                {|#4:|||}

                                                b;

                                        return x;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(bool a, bool b, bool c)
                                     {
                                         var x = a
                                                 && b;
                                         var y = a
                                                 && (b
                                                     || c);
                                         var z = c
                                                 || a
                                                 || b;

                                         return x;
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    #endregion // BatchCodeFixTestsBase
}