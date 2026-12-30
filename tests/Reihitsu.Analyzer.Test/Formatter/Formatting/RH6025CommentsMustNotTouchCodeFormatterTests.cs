using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH6025CommentsMustNotTouchCodeAnalyzer"/>
/// </summary>
[TestClass]
public class RH6025CommentsMustNotTouchCodeFormatterTests : FormatterTestsBase<RH6025CommentsMustNotTouchCodeAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter puts the space the rule asks for around a comment that touches a bracket or a separator, and
    /// none where the comment may touch it, so that its output raises no diagnostic
    /// </summary>
    /// <param name="code">The statement, in which <c>§</c> marks each reported comment</param>
    /// <param name="formatted">The formatted statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-DIAG-010")]
    [DataRow("Use(§a§);", "Use(/* c */ a /* c */);", DisplayName = "Parenthesis")]
    [DataRow("Use(v[§0§]);", "Use(v[/* c */ 0 /* c */]);", DisplayName = "Element access")]
    [DataRow("Use(a§,§b);", "Use(a /* c */, /* c */ b);", DisplayName = "Commas")]
    [DataRow("Use(new List<§int§>());", "Use(new List</* c */ int /* c */>());", DisplayName = "Type arguments")]
    [DataRow("Named(x§:§1);", "Named(x /* c */: /* c */ 1);", DisplayName = "Name colon")]
    [DataRow("for (a = 0§; a < 3; a++)\n        {\n        }", "for (a = 0 /* c */; a < 3; a++)\n        {\n        }", DisplayName = "Semicolon of a for header")]
    [DataRow("goto L;\n        L§:§Use(a);", "goto L;\n        L /* c */: /* c */ Use(a);", DisplayName = "Labeled statement")]
    [DataRow("s = $\"{§a§}{a§:N2}{a§,§5§:N2}\";", "s = $\"{/* c */ a /* c */}{a /* c */:N2}{a /* c */, /* c */ 5 /* c */:N2}\";", DisplayName = "Interpolation")]
    [DataRow("Use(typeof(int[,§]));", "Use(typeof(int[, /* c */]));", DisplayName = "Rank specifier")]
    public async Task VerifyFormatterFixesViolationNextToABracketOrSeparator(string code, string formatted)
    {
        await VerifyFormattedStatement(code, formatted);
    }

    /// <summary>
    /// Verifies that the formatter puts the space the rule asks for around a comment that touches an operator, the dots of a
    /// slice, a range, or a spread included, and none where the comment may touch it, so that its output raises no diagnostic
    /// </summary>
    /// <param name="code">The statement, in which <c>§</c> marks each reported comment</param>
    /// <param name="formatted">The formatted statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-DIAG-010")]
    [DataRow("Use(s§.Length);", "Use(s /* c */.Length);", DisplayName = "Member access")]
    [DataRow("Use(s§?.Length);", "Use(s /* c */?.Length);", DisplayName = "Conditional access")]
    [DataRow("a = b§+ a;", "a = b /* c */ + a;", DisplayName = "Binary operator")]
    [DataRow("a = a > 1§? a§: b;", "a = a > 1 /* c */ ? a /* c */ : b;", DisplayName = "Conditional expression")]
    [DataRow("Use(v is [1,§..§]);", "Use(v is [1, /* c */ .. /* c */]);", DisplayName = "Slice pattern")]
    [DataRow("Use(v[§..2]);", "Use(v[/* c */ ..2]);", DisplayName = "Range without a left operand")]
    [DataRow("v = [§..v§];", "v = [/* c */ .. v /* c */];", DisplayName = "Spread element")]
    public async Task VerifyFormatterFixesViolationNextToAnOperator(string code, string formatted)
    {
        await VerifyFormattedStatement(code, formatted);
    }

    /// <summary>
    /// Verifies that the formatter puts the space the rule asks for around a comment that touches the keyword or name in front
    /// of an opening parenthesis, and none behind the comment where it may touch the parenthesis, so that its output raises no
    /// diagnostic
    /// </summary>
    /// <param name="code">The statement, in which <c>§</c> marks each reported comment</param>
    /// <param name="formatted">The formatted statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-DIAG-010")]
    [DataRow("Use(typeof§(int));", "Use(typeof /* c */(int));", DisplayName = "typeof")]
    [DataRow("Use(default§(int));", "Use(default /* c */(int));", DisplayName = "default")]
    [DataRow("[Obsolete§(\"x\")]\n        void L()\n        {\n        }", "[Obsolete /* c */(\"x\")]\n        void L()\n        {\n        }", DisplayName = "Attribute arguments")]
    [DataRow("if§(a > 1)\n        {\n        }", "if /* c */ (a > 1)\n        {\n        }", DisplayName = "Statement keyword")]
    [DataRow("Use(o is R§(1, 2));", "Use(o is R /* c */(1, 2));", DisplayName = "Positional pattern behind its type")]
    public async Task VerifyFormatterFixesViolationInFrontOfAnOpeningParenthesis(string code, string formatted)
    {
        await VerifyFormattedStatement(code, formatted);
    }

    /// <summary>
    /// Verifies that the formatter puts the space the rule asks for around a comment that touches the first operand behind an
    /// opening parenthesis, and none between the parenthesis and the comment, so that its output raises no diagnostic
    /// </summary>
    /// <param name="code">The statement, in which <c>§</c> marks each reported comment</param>
    /// <param name="formatted">The formatted statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-DIAG-010")]
    [DataRow("Use(§(a));", "Use(/* c */ (a));", DisplayName = "Parenthesized operand")]
    [DataRow("Values(§[1, 2], 1);", "Values(/* c */ [1, 2], 1);", DisplayName = "Bracket of an argument")]
    [DataRow("Use(o is (§1, 2));", "Use(o is (/* c */ 1, 2));", DisplayName = "Pattern without a type")]
    public async Task VerifyFormatterFixesViolationBehindAnOpeningParenthesis(string code, string formatted)
    {
        await VerifyFormattedStatement(code, formatted);
    }

    /// <summary>
    /// Verifies that the formatter puts the space the rule asks for around a comment that touches the code at the start or the
    /// end of a line, or a brace the formatter moves to the next line, so that its output raises no diagnostic
    /// </summary>
    /// <param name="code">The statement, in which <c>§</c> marks each reported comment</param>
    /// <param name="formatted">The formatted statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-DIAG-010")]
    [DataRow("if (a > 1)§{\n        }", "if (a > 1) /* c */\n        {\n        }", DisplayName = "Behind a closing parenthesis")]
    [DataRow("Use(a);§\n        Use(b);§", "Use(a); /* c */\n        Use(b); /* c */", DisplayName = "End of a line")]
    [DataRow("§Use(a);", "/* c */ Use(a);", DisplayName = "Start of a line")]
    [DataRow("if (a > 1)\n        {\n        }§\n        else§\n        {\n        }", "if (a > 1)\n        {\n        } /* c */\n        else /* c */\n        {\n        }", DisplayName = "Around else")]
    public async Task VerifyFormatterFixesViolationAtALineBoundary(string code, string formatted)
    {
        await VerifyFormattedStatement(code, formatted);
    }

    /// <summary>
    /// Verifies that the formatter leaves a comment that documents a declaration as written, which the rule does not report,
    /// and spaces one that documents nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterKeepsTheCommentThatDocumentsADeclaration()
    {
        const string source = """
                              /** documents */class C
                              {
                                  /** documents */int _a;

                                  {|RH6025:/*** remark ***/|}int _b;

                                  /** documents */int M()
                                  {
                                      {|RH6025:/** remark */|}return 1;
                                  }
                              }
                              """;
        const string formatted = """
                                 /** documents */class C
                                 {
                                     /** documents */int _a;

                                     /*** remark ***/ int _b;

                                     /** documents */int M()
                                     {
                                         /** remark */ return 1;
                                     }
                                 }
                                 """;

        await VerifyFormatter(source, formatted);
    }

    /// <summary>
    /// Verifies that the formatter puts the space the rule asks for next to a <c>///</c> or <c>/** */</c> comment that documents
    /// nothing, behind a statement, in an argument list, next to a brace, and behind a using directive, so that its output raises
    /// no diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-SPACE-046")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterFixesCommentOfDocumentationStyleThatDocumentsNothing()
    {
        const string source = """
                              using System;{|RH6025:/// a|}
                              using System.IO;{|RH6025:/** b */|}

                              namespace N;

                              class C
                              {
                                  int M(int a, int b)
                                  {{|RH6025:/// c|}
                                      a++;{|RH6025:/// d|}
                                      a--;{|RH6025:/** e */|}
                                      M(1{|RH6025:/** f */|}, 2);
                                      M(1,{|RH6025:/** g */|} 2);
                                      M({|RH6025:/** h */|}a, b);

                                      if (a > 0)
                                      {{|RH6025:/** i */|}a++;
                                      }

                                      return a;
                                  }{|RH6025:/** j */|}
                              }
                              """;
        const string formatted = """
                                 using System; /// a
                                 using System.IO; /** b */

                                 namespace N;

                                 class C
                                 {
                                     int M(int a, int b)
                                     { /// c
                                         a++; /// d
                                         a--; /** e */
                                         M(1 /** f */, 2);
                                         M(1, /** g */ 2);
                                         M(/** h */ a, b);

                                         if (a > 0)
                                         { /** i */
                                             a++;
                                         }

                                         return a;
                                     } /** j */
                                 }
                                 """;

        await VerifyFormatter(source, formatted);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the formatter spaces the reported comments of the statement and that its output raises no diagnostic
    /// </summary>
    /// <param name="code">The statement, in which <c>§</c> marks each reported comment</param>
    /// <param name="formatted">The formatted statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFormattedStatement(string code, string formatted)
    {
        await VerifyFormatter(InMethod(code.Replace("§", "{|RH6025:/* c */|}")).ReplaceLineEndings(), InMethod(formatted).ReplaceLineEndings());
    }

    /// <summary>
    /// Wraps the statements in a method that declares every variable the rows use
    /// </summary>
    /// <param name="statements">The statements, indented from their second line on</param>
    /// <returns>The source text</returns>
    private static string InMethod(string statements)
    {
        return $$"""
                 using System;
                 using System.Collections.Generic;

                 record R(int X, int Y);

                 class C
                 {
                     static int Use(params object[] values)
                     {
                         return 0;
                     }

                     static void Values(int[] values, int count)
                     {
                     }

                     static void Named(int x)
                     {
                     }

                     void M(int a, int b, int[] v, string s, object o)
                     {
                         {{statements}}
                     }
                 }
                 """;
    }

    #endregion // Methods
}