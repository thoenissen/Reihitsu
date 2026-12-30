using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a query in the header of a <c>for</c> statement and in a tuple (FMT-BREAK-099, FMT-BREAK-100), which join
/// an author's line breaks: every clause starts its own line (FMT-BREAK-104), so the header and the tuple get one part per line
/// </summary>
[TestClass]
public class QueryInJoinedConstructTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: a query puts every part of a <c>for</c> header on its own line; a line break inside a clause and a
    /// blank line between two clauses are removed, and a method chain behind the query is stacked
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-104")]
    public void SpecExampleAForHeaderWithAQueryGetsOnePartPerLine()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     for (var i = (from x in xs where x > 0 select x).Count(); i < 3; i++)
                                     {
                                     }

                                     for (var i = (from x in xs

                                                   where x > 0
                                                         && x < 9 select x).Skip(1).Count(); i < 3; i++)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        for (var i = (from x in xs
                                                      where x > 0
                                                      select x).Count();
                                             i < 3;
                                             i++)
                                        {
                                        }

                                        for (var i = (from x in xs
                                                      where x > 0 && x < 9
                                                      select x).Skip(1)
                                                               .Count();
                                             i < 3;
                                             i++)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a query puts every element of a tuple on its own line; a line break inside a clause and a blank
    /// line between two clauses are removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-104")]
    public void SpecExampleATupleWithAQueryGetsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var a = (from x in xs where x > 0 select x, 1);
                                     var b = (from x in xs

                                              where x > 0
                                                    && x < 9
                                              select x, 1);
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var a = (from x in xs
                                                 where x > 0
                                                 select x,
                                                 1);
                                        var b = (from x in xs
                                                 where x > 0 && x < 9
                                                 select x,
                                                 1);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the gaps with a comment or a directive between the clauses of a query in a tuple: the line break is written behind a comment on
    /// the line, a gap with a comment or a directive keeps its blank line, and every other gap loses it
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-105")]
    [DataRow("var a = (from x in xs /* c */ where x > 0 select x, 1);", "var a = (from x in xs /* c */\n                 where x > 0\n                 select x,\n                 1);", DisplayName = "Block comment on the line")]
    [DataRow("var a = (from x in xs // c\n\n                 where x > 0 select x, 1);", "var a = (from x in xs // c\n\n                 where x > 0\n                 select x,\n                 1);", DisplayName = "Comment at the end of the line and a blank line")]
    [DataRow("var a = (from x in xs\n\n#pragma warning disable CS0618\n                 where x > 0 select x, 1);", "var a = (from x in xs\n\n#pragma warning disable CS0618\n                 where x > 0\n                 select x,\n                 1);", DisplayName = "Pragma directive below a blank line")]
    [DataRow("var a = (from x in xs\n#pragma warning disable CS0618\n                 where x > 0 select x, 1);", "var a = (from x in xs\n#pragma warning disable CS0618\n                 where x > 0\n                 select x,\n                 1);", DisplayName = "Pragma directive")]
    [DataRow("var a = (from x in xs\n#if DEBUG\n                 where x > 0\n#endif\n                 where x < 9\n\n                 select x, 1);", "var a = (from x in xs\n#if DEBUG\n                 where x > 0\n#endif\n                 where x < 9\n                 select x,\n                 1);", DisplayName = "Disabled clause")]
    [DataRow("var a = (from x in xs group x by x % 2 // c\n                 into y\n\n                 select y, 1);", "var a = (from x in xs\n                 group x by x % 2 // c\n                 into y\n                 select y,\n                 1);", DisplayName = "Comment in front of the into and a blank line behind its name")]
    public void GapWithACommentOrADirectiveInAQueryInATupleKeepsItsBlankLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies the gaps without a comment between the clauses of a query in a tuple, wherever the query stands in it: each clause starts its
    /// own line, and a gap loses its blank line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-105")]
    [DataRow("var a = (from x in xs group x by x % 2\n\n                 into y select y, 1);", "var a = (from x in xs\n                 group x by x % 2 into y\n                 select y,\n                 1);", DisplayName = "Blank line in front of the into")]
    [DataRow("var a = (from x in xs where (from y in ys\n\n                 select y).Any() select x, 1);", "var a = (from x in xs\n                 where (from y in ys\n                        select y).Any()\n                 select x,\n                 1);", DisplayName = "Nested query")]
    [DataRow("var a = ((from x in xs where x > 0 select x).Skip(1).Count(), 1);", "var a = ((from x in xs\n                  where x > 0\n                  select x).Skip(1).Count(),\n                 1);", DisplayName = "Chain behind the query, which is not stacked in a tuple")]
    [DataRow("var a = (1, from x in xs select x, 2);", "var a = (1,\n                 from x in xs\n                 select x,\n                 2);", DisplayName = "Middle element of three")]
    [DataRow("var a = (F(() => from x in xs select x), 1);", "var a = (F(() => from x in xs\n                         select x),\n                 1);", DisplayName = "Lambda in an element")]
    public void ClausesOfAQueryInATupleStartTheirOwnLines(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies the gaps between the clauses of a query in the header of a <c>for</c> statement, and a query in each part of it
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-105")]
    [DataRow("for (var i = (from x in xs /* c */ where x > 0 select x).Count(); i < 3; i++)\n        {\n        }", "for (var i = (from x in xs /* c */\n                      where x > 0\n                      select x).Count();\n             i < 3;\n             i++)\n        {\n        }", DisplayName = "Block comment on the line")]
    [DataRow("for (var i = (from x in xs // c\n\n                      where x > 0 select x).Count(); i < 3; i++)\n        {\n        }", "for (var i = (from x in xs // c\n\n                      where x > 0\n                      select x).Count();\n             i < 3;\n             i++)\n        {\n        }", DisplayName = "Comment at the end of the line and a blank line")]
    [DataRow("for (var i = (from x in xs\n#pragma warning disable CS0618\n                      where x > 0\n\n                      select x).Count(); i < 3; i++)\n        {\n        }", "for (var i = (from x in xs\n#pragma warning disable CS0618\n                      where x > 0\n                      select x).Count();\n             i < 3;\n             i++)\n        {\n        }", DisplayName = "Pragma directive")]
    [DataRow("for (var i = (from x in xs group x by x % 2\n\n                      into y select y).Count(); i < 3; i++)\n        {\n        }", "for (var i = (from x in xs\n                      group x by x % 2 into y\n                      select y).Count();\n             i < 3;\n             i++)\n        {\n        }", DisplayName = "Blank line in front of the into")]
    [DataRow("for (var i = (from x in xs group x by x % 2 // c\n                      into y select y).Count(); i < 3; i++)\n        {\n        }", "for (var i = (from x in xs\n                      group x by x % 2 // c\n                      into y\n                      select y).Count();\n             i < 3;\n             i++)\n        {\n        }", DisplayName = "Comment in front of the into")]
    [DataRow("for (var i = 0; i < (from x in xs select x).Count(); i++)\n        {\n        }", "for (var i = 0;\n             i\n             < (from x in xs\n                select x).Count();\n             i++)\n        {\n        }", DisplayName = "Condition")]
    [DataRow("for (var i = 0; i < 3; i += (from x in xs select x).Count())\n        {\n        }", "for (var i = 0;\n             i < 3;\n             i += (from x in xs\n                   select x).Count())\n        {\n        }", DisplayName = "Incrementor")]
    public void ClausesOfAQueryInAForHeaderStartTheirOwnLines(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Puts a statement into a method
    /// </summary>
    /// <param name="statement">The statement, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string InMethod(string statement)
    {
        return $"using System;\nusing System.Collections.Generic;\nusing System.Linq;\n\nclass C\n{{\n    void M(int[] xs)\n    {{\n        {statement}\n    }}\n}}";
    }

    #endregion // Methods
}