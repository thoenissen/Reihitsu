using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a query inside an interpolated string (FMT-BREAK-106): the gaps between its clauses, that in front of the
/// <c>into</c> of a query continuation among them, stay as written, unless a tuple or the header of a <c>for</c> statement joins them
/// </summary>
[TestClass]
public class QueryInInterpolatedStringTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: a query in a string stays on one line, and one with some or all of its clauses on lines of their
    /// own, and its <c>into</c> on another, keeps them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-106")]
    [Requirement("FMT-BREAK-105")]
    public void SpecExampleTheGapsBetweenTheClausesStayAsWritten()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var a = $"{(from x in xs where x > 0 select x).Count()} items";
                                     var b = $@"{(from x in xs where x > 0 select x).Count()} items";
                                     var c = $"{(from x in xs
                                                 where x > 0 select x).Count()} items";
                                     var d = $"{(from x in xs
                                                 group x by x % 2
                                                 into y
                                                 select y).Count()} items";
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example: a query around a string gets one clause per line, and a tuple joins the query of a string in it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-106")]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-100")]
    public void SpecExampleAQueryAroundAStringIsLaidOutAndAStringInATupleIsJoined()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var a = from x in xs where $"{(from y in xs select y).Count()}".Length > x select x;
                                     var b = ($"{(from x in xs
                                                  where x > 0 select x).Count()} items", 1);
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var a = from x in xs
                                                where $"{(from y in xs select y).Count()}".Length > x
                                                select x;
                                        var b = ($"{(from x in xs where x > 0 select x).Count()} items", 1);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a tuple and a <c>for</c> header inside a string join the query in them, while a string between the
    /// braces of a lambda's block in a tuple keeps its line breaks
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-106")]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-100")]
    public void SpecExampleATupleAndAForHeaderInAStringJoinTheirQuery()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var a = $"{(from x in xs
                                                 where x > 0
                                                 select x, 1)} items";
                                     var b = $"{F(() =>
                                                  {
                                                      for (var i = (from x in xs
                                                                    select x).Count(); i < 3; i++)
                                                      {
                                                      }

                                                      return 1;
                                                  })} items";
                                     var c = (F(() =>
                                                {
                                                    return $"{(from x in xs
                                                               where x > 0 select x).Count()} items".Length;
                                                }), 1);
                                 }

                                 int F(Func<int> f)
                                 {
                                     return f();
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var a = $"{(from x in xs where x > 0 select x, 1)} items";
                                        var b = $"{F(() =>
                                                     {
                                                         for (var i = (from x in xs select x).Count(); i < 3; i++)
                                                         {
                                                         }

                                                         return 1;
                                                     })} items";
                                        var c = (F(() =>
                                                   {
                                                       return $"{(from x in xs
                                                                  where x > 0 select x).Count()} items".Length;
                                                   }),
                                                 1);
                                    }

                                    int F(Func<int> f)
                                    {
                                        return f();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies a query in the hole of each kind of string, and in a string inside a string, in the latest language version
    /// </summary>
    /// <param name="statement">The statement, laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-106")]
    [DataRow("var a = $\"{(from x in xs where x > 0 select x).Count()}\";", DisplayName = "Interpolated string")]
    [DataRow("var a = $@\"{(from x in xs where x > 0 select x).Count()}\";", DisplayName = "Verbatim string")]
    [DataRow("var a = $\"\"\"{(from x in xs where x > 0 select x).Count()}\"\"\";", DisplayName = "Raw string")]
    [DataRow("var a = $\"\"\"\n                 {(from x in xs where x > 0 select x).Count()}\n                 \"\"\";", DisplayName = "Raw string over several lines")]
    [DataRow("var a = $\"{$\"{(from x in xs where x > 0 select x).Count()}\"}\";", DisplayName = "String in a string")]
    public void QueryInAStringOfEachKindIsLeftUnchanged(string statement)
    {
        AssertRuleResult(InMethod(statement));
    }

    /// <summary>
    /// Verifies queries of several shapes in a hole, with line breaks, a blank line, or a comment between their clauses as well, in the latest
    /// language version
    /// </summary>
    /// <param name="statement">The statement, laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-106")]
    [DataRow("var a = $\"{F(() => from x in xs where x > 0 select x)}\";", DisplayName = "Expression lambda")]
    [DataRow("var a = $\"{(from x in xs where x > 0 select x into y select y).Count()}\";", DisplayName = "Query continuation on one line")]
    [DataRow("var a = $\"{(from x in xs where (from y in ys select y).Any() select x).Count()}\";", DisplayName = "Nested query")]
    [DataRow("var a = $\"{(from x in xs /* c */ where x > 0 select x).Count()}\";", DisplayName = "Comment between two clauses")]
    [DataRow("var a = $\"{N(from x in xs select x, 1)}\";", DisplayName = "Argument in front of another")]
    [DataRow("var a = $\"{(from x in xs\n                    where x > 0 select x into y\n                    select y).Count()}\";", DisplayName = "Some clauses on lines of their own")]
    [DataRow("var a = $\"{(from x in xs\n\n                    where x > 0 select x).Count()}\";", DisplayName = "Blank line between two clauses")]
    public void QueryOfAnyShapeInAStringIsLeftUnchanged(string statement)
    {
        AssertRuleResult(InMethod(statement));
    }

    /// <summary>
    /// Verifies that the gaps stay as written before C# 11 as well, where only a verbatim string can hold a line break
    /// </summary>
    /// <param name="statement">The statement, laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-106")]
    [Requirement("FMT-BREAK-044")]
    [DataRow("var a = $\"{(from x in xs where x > 0 select x).Count()}\";", DisplayName = "Interpolated string")]
    [DataRow("var a = $@\"{(from x in xs where x > 0 select x).Count()}\";", DisplayName = "Verbatim string")]
    [DataRow("var a = $@\"{(from x in xs\n                     where x > 0 select x).Count()}\";", DisplayName = "Verbatim string over several lines")]
    public void QueryInAStringIsLeftUnchangedInCSharp10(string statement)
    {
        AssertRuleResult(InMethod(statement), parseOptions: CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that everything but the gaps between the clauses is laid out inside a string as elsewhere: a block, the columns of the
    /// clauses, and the gaps next to a keyword
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-106")]
    [Requirement("FMT-INDENT-035")]
    [Requirement("FMT-BREAK-048")]
    [DataRow("var a = $\"{F(() => { return from x in xs where x > 0 select x; })}\";", "var a = $\"{F(() =>\n                     {\n                         return from x in xs where x > 0 select x;\n                     })}\";", DisplayName = "Block of a lambda in a hole")]
    [DataRow("var a = $\"{(from x in xs\n            where x > 0\n        select x).Count()}\";", "var a = $\"{(from x in xs\n                    where x > 0\n                    select x).Count()}\";", DisplayName = "Clauses in other columns")]
    [DataRow("var a = $\"{(from x in xs where\n            x > 0 select x).Count()}\";", "var a = $\"{(from x in xs where x > 0 select x).Count()}\";", DisplayName = "Line break behind a keyword")]
    [DataRow("var a = $\"{(from x in xs\n                    group x by x % 2\n                    into\n                    y\n                    select y).Count()}\";", "var a = $\"{(from x in xs\n                    group x by x % 2\n                    into y\n                    select y).Count()}\";", DisplayName = "Line breaks in front of and behind the into")]
    public void OtherRequirementsApplyInsideAString(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies the gaps a tuple or a <c>for</c> header joins: their line breaks are removed inside a string in a tuple or a header and in
    /// a tuple in a string, and a gap with a comment stays as written
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-106")]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-100")]
    [DataRow("var a = ($\"{(from x in xs\n                     group x by x % 2\n                     into y\n                     select y).Count()} items\", 1);", "var a = ($\"{(from x in xs group x by x % 2 into y select y).Count()} items\", 1);", DisplayName = "String in a tuple")]
    [DataRow("for (var i = $\"{(from x in xs\n                         where x > 0 select x).Count()}\".Length; i < 3; i++)\n        {\n        }", "for (var i = $\"{(from x in xs where x > 0 select x).Count()}\".Length; i < 3; i++)\n        {\n        }", DisplayName = "String in the header of a for statement")]
    [DataRow("var a = $\"{(from x in xs\n                    group x by x % 2\n                    into y\n                    select y, 1)}\";", "var a = $\"{(from x in xs group x by x % 2 into y select y, 1)}\";", DisplayName = "Tuple in a string")]
    [DataRow("var a = $\"{(from x in xs // c\n                    where x > 0\n                    select x, 1)}\";", "var a = $\"{(from x in xs // c\n                    where x > 0 select x,\n                    1)}\";", DisplayName = "Comment between two clauses in a tuple in a string")]
    [DataRow("var a = $\"{(from x in xs where x > 0 select x, 1)}\";", "var a = $\"{(from x in xs where x > 0 select x, 1)}\";", DisplayName = "Tuple on one line in a string")]
    public void ATupleAndAForHeaderJoinTheirGapsInsideAndAroundAString(string input, string expected)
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