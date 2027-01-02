using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer"/> and <see cref="RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider"/> on a <c>?</c> or <c>:</c> that stands on a line without its branch
/// </summary>
[TestClass]
public class RH5308ConditionalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests : BatchCodeFixTestsBase<RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer, RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider>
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
    /// Verifies that the code between an operator and its branch does not silence the report, and that no fix is offered, for the
    /// <c>?</c> and the <c>:</c>, under LF and CRLF
    /// </summary>
    /// <param name="gap">The code between the operator and its operand</param>
    /// <param name="end">The code behind the operand</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTriviaBehindALoneOperatorWithholdsTheFix(string gap, string end)
    {
        var questionSource = InMethod($"        var x = a\n                    {{|RH5308:?|}}{gap}1{end}\n                    : 2;");
        var colonSource = InMethod($"        var x = a\n                    ? 1\n                    {{|RH5308::|}}{gap}2{end};");

        foreach (var endOfLine in _lineEndings)
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(questionSource, endOfLine));
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(colonSource, endOfLine));
        }
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: a conditional is reported on an operator whose branch starts on a later line, also in its column and behind a comment, and is not reported when each branch starts on its operator's line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleOperatorWithoutItsBranchOnItsLineIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = a
                                                    {|RH5308:?|}
                                                    1
                                                    : 2;
                                        var y = a
                                                    ? 1
                                                    {|RH5308::|}

                                                    2;
                                        var z = a
                                                    ? 1
                                                    : b
                                                        {|RH5308:?|}
                                                        2
                                                        : 3;
                                        var w = a
                                                    /* note */ {|RH5308:?|}
                                                    1
                                                    : 2;
                                        var u = a
                                                    /* note */ ? 1
                                                    : 2;
                                        var v = a
                                                    ? 1
                                                    : (b
                                                           ? 2
                                                           : 3);
                                        var t = a
                                                    ? 1
                                                    : (b
                                                           {|RH5308:?|}
                                                           2
                                                           : 3);

                                        return x;
                                    }
                                }
                                """;

        await Verify(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: with a comment behind it, an operator is reported without a fix when its branch starts on a later line, and is not reported when the branch stands behind the comment on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-005")]
    [Requirement("RH5308-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCommentBehindALoneOperatorWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a)
                                    {
                                        var x = a
                                                    {|RH5308:?|} // note
                                                    1
                                                    : 2;
                                        var y = a
                                                    ? /* note */ 1
                                                    : 2;

                                        return x;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a conditional is reported on its first operator without its branch on its line, and that the fix joins the two,
    /// under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [Requirement("RH5308-008")]
    [DataRow("        var x = a\n                    {|RH5308:?|}\n                    1\n                    : 2;", "        var x = a\n                    ? 1\n                    : 2;", DisplayName = "Question mark")]
    [DataRow("        var x = a\n                    ? 1\n                    {|RH5308::|}\n                    2;", "        var x = a\n                    ? 1\n                    : 2;", DisplayName = "Colon")]
    [DataRow("        var x = a\n                    {|RH5308:?|}\n\n                    1\n                    : 2;", "        var x = a\n                    ? 1\n                    : 2;", DisplayName = "Blank line behind the question mark")]
    [DataRow("        var x = a\n                    ? 1\n                    {|RH5308::|}\n\n                    2;", "        var x = a\n                    ? 1\n                    : 2;", DisplayName = "Blank line behind the colon")]
    public async Task FixJoinsALoneOperatorWithItsBranch(string statement, string expected)
    {
        await VerifyFixOfALoneOperator(statement, expected);
    }

    /// <summary>
    /// Verifies that a conditional with another conditional in a branch is reported on its first operator without its branch on its
    /// line, and that the fix joins the two, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [Requirement("RH5308-008")]
    [DataRow("        var x = a\n                    ? 1\n                    : b\n                        {|RH5308:?|}\n                        2\n                        : 3;", "        var x = a\n                    ? 1\n                    : b\n                        ? 2\n                        : 3;", DisplayName = "Question mark of a conditional in the false branch")]
    [DataRow("        var x = a\n                    ? 1\n                    : b\n                        ? 2\n                        {|RH5308::|}\n                        3;", "        var x = a\n                    ? 1\n                    : b\n                        ? 2\n                        : 3;", DisplayName = "Colon of a conditional in the false branch")]
    [DataRow("        var x = a\n                    ? b\n                        {|RH5308:?|}\n                        1\n                        : 2\n                    : 3;", "        var x = a\n                    ? b\n                        ? 1\n                        : 2\n                    : 3;", DisplayName = "Question mark of a conditional in the true branch")]
    [DataRow("        var x = a\n                    ? b\n                        ? 1\n                        {|RH5308::|}\n                        2\n                    : 3;", "        var x = a\n                    ? b\n                        ? 1\n                        : 2\n                    : 3;", DisplayName = "Colon of a conditional in the true branch")]
    [DataRow("        var x = a\n                    ? 1\n                    {|RH5308::|}\n                    b\n                        ? 2\n                        : 3;", "        var x = a\n                    ? 1\n                    : b\n                        ? 2\n                        : 3;", DisplayName = "Colon in front of a conditional")]
    [DataRow("        var x = a\n                    ? 1\n                    {|RH5308::|}\n                    b ? 2\n                    : 3;", "        var x = a\n                    ? 1\n                    : b\n                        ? 2\n                        : 3;", DisplayName = "Colon in front of a misplaced nested operator")]
    [DataRow("        var x = a\n                    ? 1\n                    {|RH5308::|}\n                    (b\n                         ? 2\n                         : 3);", "        var x = a\n                    ? 1\n                    : (b\n                           ? 2\n                           : 3);", DisplayName = "Branch in parentheses that spans lines")]
    [DataRow("        var x = a\n                    ? 1\n                    : (b\n                           {|RH5308:?|}\n                           2\n                           : 3);", "        var x = a\n                    ? 1\n                    : (b\n                           ? 2\n                           : 3);", DisplayName = "Inside a branch in parentheses")]
    public async Task FixJoinsALoneOperatorNextToANestedConditional(string statement, string expected)
    {
        await VerifyFixOfALoneOperator(statement, expected);
    }

    /// <summary>
    /// Verifies that a conditional with a comment or a directive in front of the operator is reported on its first operator without
    /// its branch on its line, and that the fix joins the two, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [Requirement("RH5308-008")]
    [DataRow("        var x = a // note\n                    {|RH5308:?|}\n                    1\n                    : 2;", "        var x = a // note\n                    ? 1\n                    : 2;", DisplayName = "Comment behind the condition")]
    [DataRow("        var x = a\n                    ? 1\n                    // note\n                    {|RH5308::|}\n                    2;", "        var x = a\n                    ? 1\n\n                    // note\n                    : 2;", DisplayName = "Comment line above the colon")]
    [DataRow("        var x = a\n#pragma warning disable CS0168\n                    {|RH5308:?|}\n                    1\n                    : 2;", "        var x = a\n#pragma warning disable CS0168\n                    ? 1\n                    : 2;", DisplayName = "Directive above the question mark")]
    public async Task FixJoinsALoneOperatorBehindACommentOrADirective(string statement, string expected)
    {
        await VerifyFixOfALoneOperator(statement, expected);
    }

    /// <summary>
    /// Verifies that a conditional inside another construct is reported on its first operator without its branch on its line, and
    /// that the fix joins the two, under LF and CRLF
    /// </summary>
    /// <param name="statement">The statement, with markup for every expected diagnostic</param>
    /// <param name="expected">The statement after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [Requirement("RH5308-008")]
    [DataRow("        Get(b, a\n                   {|RH5308:?|}\n                   1\n                   : 2);", "        Get(b, a\n                   ? 1\n                   : 2);", DisplayName = "In an argument")]
    [DataRow("        System.Func<int> f = () => a\n                                       {|RH5308:?|}\n                                       1\n                                       : 2;", "        System.Func<int> f = () => a\n                                       ? 1\n                                       : 2;", DisplayName = "In a lambda body")]
    [DataRow("        var s = $\"{(a\n                        {|RH5308:?|}\n                        1\n                        : 2)}\";", "        var s = $\"{(a\n                        ? 1\n                        : 2)}\";", DisplayName = "In an interpolation hole")]
    [DataRow("        var y = (a\n                     {|RH5308:?|}\n                     1\n                     : b ? 2 : 3, 1);", "        var y = (a\n                     ? 1\n                     : b\n                         ? 2\n                         : 3, 1);", DisplayName = "In a tuple, with a conditional in the false branch")]
    [DataRow("        for (var i = a\n                         {|RH5308:?|}\n                         n switch { 1 => 2, _ => 3 }\n                         : n; b; n++)\n        {\n        }", "        for (var i = a ? n switch { 1 => 2, _ => 3 } : n; b; n++)\n        {\n        }", DisplayName = "In a for header, with a switch expression on one line in the true branch")]
    [DataRow("        for (var i = a\n                         ? null\n                         {|RH5308::|}\n                         new System.Text.StringBuilder { Capacity = n }; b; n++)\n        {\n        }", "        for (var i = a ? null : new System.Text.StringBuilder { Capacity = n }; b; n++)\n        {\n        }", DisplayName = "In a for header, with an object initializer on one line in the false branch")]
    [DataRow("        var x = (a\n                     {|RH5308:?|}\n                     n switch { 1 => 2, _ => 3 }\n                     : n, 1);", "        var x = (a ? n switch { 1 => 2, _ => 3 } : n, 1);", DisplayName = "In a tuple, with a switch expression on one line in the true branch")]
    [DataRow("        var x = (a\n                     ? null\n                     {|RH5308::|}\n                     new System.Text.StringBuilder { Capacity = n }, 1);", "        var x = (a ? null : new System.Text.StringBuilder { Capacity = n }, 1);", DisplayName = "In a tuple, with an object initializer on one line in the false branch")]
    [DataRow("        (System.Func<int>, int) x = (() =>\n                                     {\n                                         return a\n                                                    {|RH5308:?|}\n                                                    1\n                                                    : 2;\n                                     },\n                                     1);", "        (System.Func<int>, int) x = (() =>\n                                     {\n                                         return a\n                                                    ? 1\n                                                    : 2;\n                                     },\n                                     1);", DisplayName = "In the block of a lambda in a tuple")]
    public async Task FixJoinsALoneOperatorInsideAnotherConstruct(string statement, string expected)
    {
        await VerifyFixOfALoneOperator(statement, expected);
    }

    /// <summary>
    /// Verifies that a question mark and a colon without their branch on their line are joined with it and stay behind the
    /// comment in front of them, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [Requirement("RH5308-008")]
    public async Task FixJoinsALoneOperatorBehindACommentWithItsBranch(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  string M(bool a) => $"""
                                      {(a
                                            /* note */ {|RH5308:?|}
                                                       1
                                            : 2)}
                                      {(a
                                            ? 1
                                            /* note */ {|RH5308::|}
                                                       2)}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       string M(bool a) => $"""
                                           {(a
                                                 /* note */ ? 1
                                                 : 2)}
                                           {(a
                                                 ? 1
                                                 /* note */ : 2)}
                                           """;
                                   }
                                   """";

        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that an operator without its branch on its line is reported and fixed in the places of a member that hold an expression, under LF and CRLF
    /// </summary>
    /// <param name="member">The member, with markup for every expected diagnostic</param>
    /// <param name="expected">The member after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [Requirement("RH5308-008")]
    [DataRow("int N(bool a) => a\n                         {|RH5308:?|}\n                         1\n                         : 2;", "int N(bool a) => a\n                         ? 1\n                         : 2;", DisplayName = "In an expression body")]
    [DataRow("[System.Obsolete(\"\", true\n                             ? true\n                             {|RH5308::|}\n                             false)]\n    void N()\n    {\n    }", "[System.Obsolete(\"\", true\n                             ? true\n                             : false)]\n    void N()\n    {\n    }", DisplayName = "In an attribute argument")]
    [DataRow("int N(bool a)\n    {\n        return a\n                   {|RH5308:?|}\n                   1\n                   : 2;\n    }", "int N(bool a)\n    {\n        return a\n                   ? 1\n                   : 2;\n    }", DisplayName = "In a return statement")]
    [DataRow("System.Collections.Generic.IEnumerable<int> N(bool a)\n    {\n        yield return a\n                         ? 1\n                         {|RH5308::|}\n                         2;\n    }", "System.Collections.Generic.IEnumerable<int> N(bool a)\n    {\n        yield return a\n                         ? 1\n                         : 2;\n    }", DisplayName = "In a yield return statement")]
    [DataRow("int _x = true\n                 {|RH5308:?|}\n                 1\n                 : 2;", "int _x = true\n                 ? 1\n                 : 2;", DisplayName = "In a field initializer")]
    public async Task FixJoinsALoneOperatorInAMember(string member, string expected)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyCodeFixWithEndOfLine(InClass(member), InClass(expected), endOfLine);
        }
    }

    /// <summary>
    /// Verifies that an operator that stands outside its column and without its branch on its line gets one diagnostic, and that one fix corrects both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task LoneOperatorOutsideItsColumnIsReportedOnce(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = a
                                                {|RH5308:?|}
                                                1
                                                : 2;

                                        return x;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(bool a, bool b)
                                     {
                                         var x = a
                                                     ? 1
                                                     : 2;

                                         return x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: only the <c>?</c> of a conditional with two lone operators is reported, and one application of the fix joins both with their branches, whose code stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-003")]
    [Requirement("RH5308-004")]
    [Requirement("RH5308-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixJoinsBothLoneOperators(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, int b)
                                    {
                                        var x = a
                                                    {|RH5308:?|}
                                                    b+1
                                                    :
                                                    2;

                                        return x;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(bool a, int b)
                                     {
                                         var x = a
                                                     ? b+1
                                                     : 2;

                                         return x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that in a <c>for</c> header and in a tuple, a conditional with a lone operator is reported and the fix writes it on one line, one fix at a time and with one Fix All application
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [Requirement("RH5308-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixWritesTheConditionalOnOneLineInAForHeaderAndInATuple(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, int b)
                                    {
                                        for (var i = a
                                                         {|RH5308:?|}
                                                         1
                                                         : 2; i < b; i++)
                                        {
                                        }

                                        var x = (a
                                                     ? 1
                                                     {|RH5308::|}
                                                     2, 1);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, int b)
                                     {
                                         for (var i = a ? 1 : 2; i < b; i++)
                                         {
                                         }

                                         var x = (a ? 1 : 2, 1);
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a lone operator of a conditional in parentheses that is a branch of another one is reported in a <c>for</c> header and in a tuple, and that the fix joins it with its branch and keeps the conditional spread
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-004")]
    [Requirement("RH5308-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixJoinsALoneOperatorOfABranchInParenthesesInAForHeaderAndInATuple(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a, bool b)
                                    {
                                        for (var i = a
                                                         ? 1
                                                         : (b
                                                                {|RH5308:?|}
                                                                2
                                                                : 3); b; i++)
                                        {
                                        }

                                        var x = (a
                                                     ? 1
                                                     : (b
                                                            ? 2
                                                            {|RH5308::|}
                                                            3), 1);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool a, bool b)
                                     {
                                         for (var i = a
                                                          ? 1
                                                          : (b
                                                                 ? 2
                                                                 : 3); b; i++)
                                         {
                                         }

                                         var x = (a
                                                      ? 1
                                                      : (b
                                                             ? 2
                                                             : 3), 1);
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment between an operator and a branch on a later line does not silence the report, and that no fix is
    /// offered, for the <c>?</c> and the <c>:</c>, under LF and CRLF
    /// </summary>
    /// <param name="gap">The code between the operator and its operand</param>
    /// <param name="end">The code behind the operand</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-005")]
    [Requirement("RH5308-008")]
    [DataRow(" // note\n                    ", "", DisplayName = "Line comment")]
    [DataRow(" /* note */\n                    ", "", DisplayName = "Block comment at the end of the operator's line")]
    [DataRow(" /* note\n                    note */ ", "", DisplayName = "Block comment that spans lines")]
    [DataRow("\n                    // note\n                    ", "", DisplayName = "Line comment on its own line")]
    [DataRow("\n                    /* note */\n                    ", "", DisplayName = "Block comment on its own line")]
    [DataRow("\n                    /* note */ ", "", DisplayName = "Block comment in front of it on its line")]
    [DataRow("\n                    /** note */\n                    ", "", DisplayName = "Delimited documentation comment on its own line")]
    [DataRow("\n                    /// note\n                    ", "", DisplayName = "Documentation comment on its own line")]
    public async Task CommentBehindALoneOperatorWithholdsTheFix(string gap, string end)
    {
        await VerifyTriviaBehindALoneOperatorWithholdsTheFix(gap, end);
    }

    /// <summary>
    /// Verifies that a directive or disabled text between an operator and a branch on a later line does not silence the report, and
    /// that no fix is offered, for the <c>?</c> and the <c>:</c>, under LF and CRLF
    /// </summary>
    /// <param name="gap">The code between the operator and its operand</param>
    /// <param name="end">The code behind the operand</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-005")]
    [Requirement("RH5308-008")]
    [DataRow("\n#pragma warning disable CS0168\n                    ", "", DisplayName = "Pragma directive")]
    [DataRow("\n#region Note\n                    ", "\n#endregion\n                    ", DisplayName = "Region directive")]
    [DataRow("\n#if !X\n                    ", "\n#else\n                    3\n#endif\n                    ", DisplayName = "Conditional directive")]
    [DataRow("\n#if X\n                    3\n#else\n                    ", "\n#endif\n                    ", DisplayName = "Disabled text")]
    public async Task DirectiveBehindALoneOperatorWithholdsTheFix(string gap, string end)
    {
        await VerifyTriviaBehindALoneOperatorWithholdsTheFix(gap, end);
    }

    /// <summary>
    /// Verifies that a comment in front of or behind an operator that has its branch on its line is not a reason to report it, under LF and CRLF
    /// </summary>
    /// <param name="questionLine">The line of the <c>?</c></param>
    /// <param name="colonLine">The line of the <c>:</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-008")]
    [DataRow("? /* note */ 1", ": /* note */ 2", DisplayName = "Block comment behind the operators")]
    [DataRow("? /** note */ 1", ": /** note */ 2", DisplayName = "Documentation comment behind the operators")]
    [DataRow("/* note */ ? 1", "/* note */ : 2", DisplayName = "Block comment in front of the operators")]
    [DataRow("/* note */ ? /* note */ 1", "/* note */ : /* note */ 2", DisplayName = "Block comment on both sides")]
    public async Task OperatorWithACommentBesideItAndItsBranchOnItsLineIsNotReported(string questionLine, string colonLine)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await Verify(ConvertEndOfLine(InMethod($"        var x = a\n                    {questionLine}\n                    {colonLine};"),
                                          endOfLine));
        }
    }

    /// <summary>
    /// Verifies that a lone operator in front of a branch that spans lines is reported without a fix when the branch is indented with tabs
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-008")]
    [Requirement("SHARED-FIX-015")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task TabInFrontOfABranchThatSpansLinesWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(bool a, bool b)
                                    {
                                        return Get(a, b);
                                    }

                                    bool Get(bool a, bool b)
                                    {
                                        var x = a
                                                    {|RH5308:?|}
                                →→→→→Get(b,
                                →→→→→    a)
                                                    : b;

                                        return x;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies that a lone operator in front of a branch on one line is reported without a fix when the branch is indented with tabs, and that the fix joins them with a space in place of each tab
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5308-008")]
    [Requirement("SHARED-FIX-015")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task TabInFrontOfABranchOnOneLineWithholdsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a)
                                    {
                                        var x = a
                                                    {|RH5308:?|}
                                →→→→→1
                                                    : 2;

                                        return x;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(bool a)
                                     {
                                         var x = a
                                                     ? 1
                                                     : 2;

                                         return x;
                                     }
                                 }
                                 """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
        await VerifyCodeFixWithEndOfLine(testCode.Replace('→', ' '), fixedCode, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    int M(bool a, bool b)
                                    {
                                        var x = a
                                                    {|#0:?|}
                                                    1
                                                    : 2;
                                        var y = a
                                                    {|#1:?|}
                                                    1
                                                    : (b
                                                           ?
                                                           2
                                                           : 3);
                                        var z = (a
                                                     ? 1
                                                     {|#2::|}

                                                     2) + (b
                                                               {|#3:?|}
                                                               3
                                                               : 4);

                                        return x;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(bool a, bool b)
                                     {
                                         var x = a
                                                     ? 1
                                                     : 2;
                                         var y = a
                                                     ? 1
                                                     : (b
                                                            ? 2
                                                            : 3);
                                         var z = (a
                                                      ? 1
                                                      : 2) + (b
                                                                  ? 3
                                                                  : 4);

                                         return x;
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    #endregion // BatchCodeFixTestsBase
}