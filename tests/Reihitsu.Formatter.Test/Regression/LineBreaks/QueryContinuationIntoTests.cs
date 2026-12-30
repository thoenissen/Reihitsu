using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the <c>into</c> that starts a query continuation (FMT-BREAK-105): it joins the line on which the clause in
/// front of it ends, unless a comment, a directive, or disabled text stands in the gap
/// </summary>
[TestClass]
public class QueryContinuationIntoTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the <c>into</c> of a query continuation joins across a line break and a blank line, also behind a
    /// closing brace, and the clause behind the continuation's name starts a line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-105")]
    [Requirement("FMT-BREAK-104")]
    public void SpecExampleIntoJoinsTheClauseInFrontOfIt()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs, int[] ys)
                                 {
                                     var a = from x in xs group x by x % 2 into parity where parity.Any() select parity.Key;
                                     var b = from x in xs
                                             group x by x % 2

                                             into parity
                                             select parity.Key;
                                     var c = from x in xs
                                             select new { Value = x, Next = x + 1 } into entry
                                             select entry.Next;
                                     var d = from x in xs
                                             join y in ys on x equals y into matches
                                             select matches.Count();
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs, int[] ys)
                                    {
                                        var a = from x in xs
                                                group x by x % 2 into parity
                                                where parity.Any()
                                                select parity.Key;
                                        var b = from x in xs
                                                group x by x % 2 into parity
                                                select parity.Key;
                                        var c = from x in xs
                                                select new
                                                       {
                                                           Value = x,
                                                           Next = x + 1
                                                       } into entry
                                                select entry.Next;
                                        var d = from x in xs
                                                join y in ys on x equals y into matches
                                                select matches.Count();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a comment on the line stays there, and a comment at the end of the line and a directive keep the
    /// <c>into</c> on its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-105")]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-INDENT-035")]
    public void SpecExampleACommentOrADirectiveKeepsTheIntoOnItsLine()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var a = from x in xs
                                             select x /* c */ into y
                                             select y;
                                     var b = from x in xs
                                             select x // c
                                             into y
                                             select y;
                                     var c = from x in xs
                                             select x
                             #pragma warning disable CS0618
                                             into y
                                             select y;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example: a line that is too long is wrapped inside the clause, and the <c>into</c> stays behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-105")]
    [Requirement("FMT-BREAK-077")]
    public void SpecExampleAClauseIsWrappedInsideAndNotInFrontOfTheInto()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class Customer
                             {
                                 public string LastName { get; set; }
                             }

                             class C
                             {
                                 void M(List<Customer> customers)
                                 {
                                     var a = from customer in customers
                                             group customer by customer.LastName.Trim().ToUpperInvariant() into initial
                                             select initial.Key;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class Customer
                                {
                                    public string LastName { get; set; }
                                }

                                class C
                                {
                                    void M(List<Customer> customers)
                                    {
                                        var a = from customer in customers
                                                group customer by customer.LastName.Trim()
                                                                                   .ToUpperInvariant() into initial
                                                select initial.Key;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the join behind a <c>select</c> and a <c>group</c> clause, also behind a closing parenthesis or brace, with several
    /// continuations, and in a nested query
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-105")]
    [DataRow("var a = from x in xs\n                select x\n                into y\n                select y;", "var a = from x in xs\n                select x into y\n                select y;", DisplayName = "Behind a select clause")]
    [DataRow("var a = from x in xs\n                group x by F(x)\n                into y\n                select y;", "var a = from x in xs\n                group x by F(x) into y\n                select y;", DisplayName = "Behind the closing parenthesis of a group clause")]
    [DataRow("var a = from x in xs\n                select x\n                into\n                y\n                select y;", "var a = from x in xs\n                select x into y\n                select y;", DisplayName = "Line breaks on both sides of the into")]
    [DataRow("var a = from x in xs select x\n                into y select y;", "var a = from x in xs\n                select x into y\n                select y;", DisplayName = "Only the into on its own line")]
    [DataRow("var a = from x in xs\n                select x\n                into y\n                select y\n                into z\n                select z;", "var a = from x in xs\n                select x into y\n                select y into z\n                select z;", DisplayName = "Two continuations")]
    [DataRow("var a = from x in xs\n                where (from y in ys\n                       select y\n                       into z\n                       select z).Any()\n                select x;", "var a = from x in xs\n                where (from y in ys\n                       select y into z\n                       select z).Any()\n                select x;", DisplayName = "Nested query")]
    [DataRow("var a = from x in xs\n                select new\n                       {\n                           A = x\n                       }\n                into y\n                select y;", "var a = from x in xs\n                select new\n                       {\n                           A = x\n                       } into y\n                select y;", DisplayName = "Closing brace on the line in front")]
    public void IntoOnItsOwnLineJoinsTheClauseInFront(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies each comment, directive, and disabled text in front of the <c>into</c>: it keeps its place, and so does the <c>into</c>
    /// </summary>
    /// <param name="continuation">The <c>select</c> clause and the continuation's head, laid out</param>
    [TestMethod]
    [Requirement("FMT-BREAK-105")]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-INDENT-035")]
    [DataRow("select x /* c */ /* d */ into y", DisplayName = "Two comments on the line")]
    [DataRow("select x /** c */ into y", DisplayName = "Delimited documentation comment on the line")]
    [DataRow("select x /* c */\n                into y", DisplayName = "Block comment that ends the line")]
    [DataRow("select x\n                /* c */ into y", DisplayName = "Block comment that starts the line")]
    [DataRow("select x\n\n                // c\n                into y", DisplayName = "Comment on a line of its own below a blank line")]
    [DataRow("select x /// c\n                into y", DisplayName = "Single-line documentation comment at the end of the line")]
    [DataRow("select x\n#if DEBUG\n#endif\n                into y", DisplayName = "Conditional group without text")]
    [DataRow("select x\n#if DEBUG\n                + 1\n#endif\n                into y", DisplayName = "Disabled text")]
    [DataRow("select x\n#pragma warning disable CS0618\n                into y", DisplayName = "Pragma directive")]
    public void TriviaInFrontOfTheIntoKeepsItsPlace(string continuation)
    {
        AssertRuleResult(InMethod($"var a = from x in xs\n                {continuation}\n                select y;"));
    }

    /// <summary>
    /// Verifies the other side: a line break in front of the <c>into</c> of a <c>join</c> clause is joined inside its clause, and the clause
    /// behind its name starts a line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-105")]
    [Requirement("FMT-BREAK-048")]
    public void IntoOfAJoinClauseIsNotTheIntoOfAContinuation()
    {
        AssertRuleResult(InMethod("var a = from x in xs join y in ys on x equals y\n                into z select z;"),
                         InMethod("var a = from x in xs\n                join y in ys on x equals y into z\n                select z;"));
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