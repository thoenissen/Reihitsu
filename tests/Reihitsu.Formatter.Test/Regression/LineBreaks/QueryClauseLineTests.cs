using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the lines of a query's clauses (FMT-BREAK-104): every clause behind the first <c>from</c> starts its own
/// line, whatever the length of the query and the lines the author wrote
/// </summary>
[TestClass]
public class QueryClauseLineTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: a query on one line gets one clause per line, also a nested one and one in a lambda, in an
    /// argument list, and in the header of a <c>foreach</c> statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-013")]
    public void SpecExampleEveryClauseOfAQueryOnOneLineStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs, int[] ys, List<string> names)
                                 {
                                     var a = from x in xs select x;
                                     var b = from x in xs where x > 0 orderby x select x;
                                     var c = from x in xs where (from y in ys where y > x select y).Any() select x;
                                     var d = names.Select(name => from letter in name where letter > 'a' select letter).ToList();

                                     N(from x in xs where x > 0 select x, 1);

                                     foreach (var item in from x in xs where x > 0 select x)
                                     {
                                     }
                                 }

                                 void N(IEnumerable<int> a, int b)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs, int[] ys, List<string> names)
                                    {
                                        var a = from x in xs
                                                select x;
                                        var b = from x in xs
                                                where x > 0
                                                orderby x
                                                select x;
                                        var c = from x in xs
                                                where (from y in ys
                                                       where y > x
                                                       select y).Any()
                                                select x;
                                        var d = names.Select(name => from letter in name
                                                                     where letter > 'a'
                                                                     select letter).ToList();

                                        N(from x in xs
                                          where x > 0
                                          select x,
                                          1);

                                        foreach (var item in from x in xs
                                                             where x > 0
                                                             select x)
                                        {
                                        }
                                    }

                                    void N(IEnumerable<int> a, int b)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: clauses that share a line in a query over several lines start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    public void SpecExampleClausesThatShareALineStartTheirOwnLines()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class Customer
                             {
                                 public int Id { get; set; }
                             }

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var a = from x in xs
                                             where x > 0 select x;
                                     var b = from x in xs where x > 0
                                                                && x < 9 select x;
                                     var c = from x in xs select new Customer { Id = x };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class Customer
                                {
                                    public int Id { get; set; }
                                }

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var a = from x in xs
                                                where x > 0
                                                select x;
                                        var b = from x in xs
                                                where x > 0
                                                      && x < 9
                                                select x;
                                        var c = from x in xs
                                                select new Customer
                                                       {
                                                           Id = x
                                                       };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the clauses break first, and a construct inside a clause only when the line of that clause is
    /// still longer than the maximum
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-077")]
    public void SpecExampleTheClausesBreakBeforeAConstructInsideOne()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class Customer
                             {
                                 public string LastName { get; set; }

                                 public string FirstName { get; set; }

                                 public int Id { get; set; }

                                 public bool IsActive { get; set; }
                             }

                             class C
                             {
                                 void M(List<Customer> customers)
                                 {
                                     var a = from customer in customers orderby customer.LastName, customer.FirstName, customer.Id select customer;
                                     var b = from customer in customers where customer.IsActive && customer.LastName.Length > 0 && customer.Id > 0 select customer.Id;
                                     var c = from customer in customers join other in customers on customer.LastName equals other.FirstName select other;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class Customer
                                {
                                    public string LastName { get; set; }

                                    public string FirstName { get; set; }

                                    public int Id { get; set; }

                                    public bool IsActive { get; set; }
                                }

                                class C
                                {
                                    void M(List<Customer> customers)
                                    {
                                        var a = from customer in customers
                                                orderby customer.LastName, customer.FirstName, customer.Id
                                                select customer;
                                        var b = from customer in customers
                                                where customer.IsActive
                                                      && customer.LastName.Length > 0
                                                      && customer.Id > 0
                                                select customer.Id;
                                        var c = from customer in customers
                                                join other in customers on customer.LastName equals other.FirstName
                                                select other;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a comment stays on the line of the clause in front of it or on its own line, and blank lines
    /// and directives between two clauses stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-030")]
    public void SpecExampleCommentsBlankLinesAndDirectivesBetweenClausesStay()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var a = from x in xs /* c */ where x > 0 select x; // d
                                     var b = from x in xs // c
                                             /* d */ where x > 0 select x;
                                     var c = from x in xs

                                             where x > 0 select x;
                                     var d = from x in xs
                             #if DEBUG
                                             where x > 0
                             #endif
                                             where x < 9 select x;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var a = from x in xs /* c */
                                                where x > 0
                                                select x; // d
                                        var b = from x in xs // c
                                                /* d */ where x > 0
                                                select x;
                                        var c = from x in xs

                                                where x > 0
                                                select x;
                                        var d = from x in xs
                                #if DEBUG
                                                where x > 0
                                #endif
                                                where x < 9
                                                select x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: in a tuple, the blank line of a gap that holds a comment and of one between braces stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-100")]
    public void SpecExampleBlankLinesInAGapATupleDoesNotJoinStay()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs)
                                 {
                                     var a = (from x in xs

                                              // c
                                              where x > 0 select x, 1);
                                     var b = (new { A = from x in xs

                                                        where x > 0 select x }, 1);
                                     var c = (F(() =>
                                                {
                                                    return (from x in xs

                                                            where x > 0 select x).Count();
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
                                        var a = (from x in xs

                                                 // c
                                                 where x > 0
                                                 select x,
                                                 1);
                                        var b = (new
                                                 {
                                                     A = from x in xs

                                                         where x > 0
                                                         select x
                                                 },
                                                 1);
                                        var c = (F(() =>
                                                   {
                                                       return (from x in xs

                                                               where x > 0
                                                               select x).Count();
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
    /// Verifies the specification example: the second element of an index list and a later declarator stay behind the last clause, and a
    /// line break the author wrote between two elements of an index list stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-014")]
    public void SpecExampleCodeBehindTheQueryStaysOnTheLineOfItsLastClause()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class D
                             {
                                 public int this[IEnumerable<int> a, int b] => b;
                             }

                             class C
                             {
                                 void M(D c, int[] xs)
                                 {
                                     var a = c[from x in xs select x,
                                               1];
                                     var b = c[from x in xs select x, 1];
                                     IEnumerable<int> d = from x in xs select x, e = xs;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class D
                                {
                                    public int this[IEnumerable<int> a, int b] => b;
                                }

                                class C
                                {
                                    void M(D c, int[] xs)
                                    {
                                        var a = c[from x in xs
                                                  select x,
                                                  1];
                                        var b = c[from x in xs
                                                  select x, 1];
                                        IEnumerable<int> d = from x in xs
                                                             select x, e = xs;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the constructs around a query on one line get the layout they have around several lines, in one
    /// pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-018")]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-BREAK-046")]
    [Requirement("FMT-BREAK-048")]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-SWITCH-001")]
    public void SpecExampleConstructsAroundAQueryAreLaidOutAroundSeveralLines()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs, int[] ys, bool b, int k)
                                 {
                                     var c = b ? from x in xs select x : null;
                                     IEnumerable<int>[] d = [from x in xs select x, ys];
                                     IEnumerable<int>[] e = { from x in xs select x, ys };
                                     var f = from x in xs orderby (from y in ys select y).Count(), x select x;
                                     var g = from x in from y in ys select y join z in from y in ys select y on x equals z select x;

                                     switch (k)
                                     {
                                         case 1:
                                             k = (from x in xs select x).Count();
                                             break;
                                         default:
                                             k = 2;
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs, int[] ys, bool b, int k)
                                    {
                                        var c = b
                                                    ? from x in xs
                                                      select x
                                                    : null;
                                        IEnumerable<int>[] d = [
                                                                   from x in xs
                                                                   select x,
                                                                   ys
                                                               ];
                                        IEnumerable<int>[] e = {
                                                                   from x in xs
                                                                   select x, ys
                                                               };
                                        var f = from x in xs
                                                orderby (from y in ys
                                                         select y).Count(),
                                                        x
                                                select x;
                                        var g = from x in from y in ys
                                                          select y
                                                join z in from y in ys
                                                          select y on x equals z
                                                select x;

                                        switch (k)
                                        {
                                            case 1:
                                                {
                                                    k = (from x in xs
                                                         select x).Count();
                                                }
                                                break;

                                            default:
                                                {
                                                    k = 2;
                                                }
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the gap in front of each kind of clause: the line break stands in front of the clause, whatever clause it is
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [DataRow("var a = from x in xs from y in ys select x;", "var a = from x in xs\n                from y in ys\n                select x;", DisplayName = "From")]
    [DataRow("var a = from x in xs join y in ys on x equals y select x;", "var a = from x in xs\n                join y in ys on x equals y\n                select x;", DisplayName = "Join")]
    [DataRow("var a = from x in xs join y in ys on x equals y into g select x;", "var a = from x in xs\n                join y in ys on x equals y into g\n                select x;", DisplayName = "Join with into")]
    [DataRow("var a = from x in xs let y = x select x;", "var a = from x in xs\n                let y = x\n                select x;", DisplayName = "Let")]
    [DataRow("var a = from x in xs where x > 0 select x;", "var a = from x in xs\n                where x > 0\n                select x;", DisplayName = "Where")]
    [DataRow("var a = from x in xs orderby x, -x descending select x;", "var a = from x in xs\n                orderby x, -x descending\n                select x;", DisplayName = "Orderby")]
    [DataRow("var a = from x in xs group x by x % 2;", "var a = from x in xs\n                group x by x % 2;", DisplayName = "Group")]
    [DataRow("var a = from x in xs select x into g from y in ys let z = y select z;", "var a = from x in xs\n                select x into g\n                from y in ys\n                let z = y\n                select z;", DisplayName = "Clauses behind the name of a query continuation")]
    [DataRow("var a = from x in xs select x into g group g by g into h select h;", "var a = from x in xs\n                select x into g\n                group g by g into h\n                select h;", DisplayName = "Clause directly behind the names of two query continuations")]
    [DataRow("var a = from x in xs where x > 0 where x > 1 where x > 0 select x;", "var a = from x in xs\n                where x > 0\n                where x > 1\n                where x > 0\n                select x;", DisplayName = "The same clause twice")]
    public void ClauseOfEachKindStartsItsOwnLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies the gaps between two clauses that hold a comment, a directive, or a blank line: a comment on the line stays there and
    /// the clause behind it starts a line, and everything else keeps its place
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-001")]
    [DataRow("var a = from x in xs /* c */ /* d */ where x > 0 select x;", "var a = from x in xs /* c */ /* d */\n                where x > 0\n                select x;", DisplayName = "Two comments on the line")]
    [DataRow("var a = from x in xs /** c */ where x > 0 select x;", "var a = from x in xs /** c */\n                where x > 0\n                select x;", DisplayName = "Delimited documentation comment on the line")]
    [DataRow("var a = from x in xs where x > 0\n\n                // c\n                select x;", "var a = from x in xs\n                where x > 0\n\n                // c\n                select x;", DisplayName = "Comment on a line of its own below a blank line")]
    [DataRow("var a = from x in xs where x > 0\n                /** c */ select x;", "var a = from x in xs\n                where x > 0\n                /** c */ select x;", DisplayName = "Delimited documentation comment that starts the line of a clause")]
    [DataRow("var a = from x in xs where x > 0 /// c\n                select x;", "var a = from x in xs\n                where x > 0 /// c\n                select x;", DisplayName = "Single-line documentation comment at the end of the line")]
    [DataRow("var a = from x in xs where x > 0\n#if DEBUG\n                where x > 1\n#else\n                where x > 2\n#endif\n                where x < 9 select x;", "var a = from x in xs\n                where x > 0\n#if DEBUG\n                where x > 1\n#else\n                where x > 2\n#endif\n                where x < 9\n                select x;", DisplayName = "Conditional group with two branches around one clause")]
    [DataRow("var a = from x in xs\n#pragma warning disable CS0618\n                where x > 0 select x;", "var a = from x in xs\n#pragma warning disable CS0618\n                where x > 0\n                select x;", DisplayName = "Pragma directive")]
    [DataRow("var a = from x in xs select x into y /* c */ select y;", "var a = from x in xs\n                select x into y /* c */\n                select y;", DisplayName = "Comment behind the name of a query continuation")]
    [DataRow("var a = from x in xs select x into y // c\n                select y;", "var a = from x in xs\n                select x into y // c\n                select y;", DisplayName = "Comment at the end of the line behind the name of a query continuation")]
    [DataRow("var a = from x in xs where x > 0\n\n\n\n                select x;", "var a = from x in xs\n                where x > 0\n\n                select x;", DisplayName = "Several blank lines, of which one stays")]
    public void TriviaBetweenTwoClausesKeepsItsPlace(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies the other side: the gap in front of a query's first <c>from</c>, the gaps inside a clause, and the code behind the query stay
    /// on their lines
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-041")]
    [Requirement("FMT-BREAK-048")]
    [DataRow("var a = (from x in xs select x);", "var a = (from x in xs\n                 select x);", DisplayName = "Behind an opening parenthesis")]
    [DataRow("var a = (\n            from x in xs select x);", "var a = (\n            from x in xs\n            select x);", DisplayName = "Line break behind an opening parenthesis, which stays")]
    [DataRow("IEnumerable<int> a = from x in xs select x, b = from x in xs select x, d = xs;", "IEnumerable<int> a = from x in xs\n                             select x, b = from x in xs\n                                           select x, d = xs;", DisplayName = "Three declarators")]
    public void GapsThatAreNotBetweenTwoClausesAreNotBroken(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies both sides of the maximum line length: only the line of a clause that is too long by itself is wrapped inside
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-BREAK-077")]
    [DataRow("var a = from x in xs where x.Abcde && x.Efghi select x;", "var a = from x in xs\n                where x.Abcde && x.Efghi\n                select x;", DisplayName = "40 characters")]
    [DataRow("var a = from x in xs where x.Abcde && x.Efghij select x;", "var a = from x in xs\n                where x.Abcde\n                      && x.Efghij\n                select x;", DisplayName = "41 characters")]
    [DataRow("var a = from x in xs orderby x.A, x.B select x.C + 1;", "var a = from x in xs\n                orderby x.A, x.B\n                select x.C + 1;", DisplayName = "Two clauses with a break point each, both within the maximum")]
    public void ConstructInsideAClauseBreaksFromOneCharacterOverTheMaximum(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: 40);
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