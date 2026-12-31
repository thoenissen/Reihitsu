using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for the space next to a query clause's keyword: one space between the keyword and each token next to it
/// inside its clause, and between the keyword that starts a clause or a query continuation and the clause in front, whatever the
/// neighbour is and whether the author wrote the gap on one line or the line-break phase joined it; the gap in front of a query's
/// first <c>from</c> keeps what the construct around the query gives it
/// </summary>
[TestClass]
public class QueryKeywordSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the specification example of gaps written on one line: a keyword next to an opening parenthesis, a prefix operator,
    /// or a closing parenthesis gets one space, a longer run collapses to one space, and the comma behind <c>descending</c> keeps no
    /// space in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    public void SpecExampleKeywordsInsideAClauseGetOneSpace()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs, int[] ys, bool[] bs)
                                 {
                                     var a = from b in bs where!b select b;
                                     var c = from x in xs orderby F(x)descending , -x select(x, x);
                                     var d = from x in xs join y in ys on F(x)equals F(y) select-x;
                                     var e = from x in xs group x  by(x, x);
                                     var g = from(int, int) t in new[] { (1, 2) } select t;
                                 }

                                 static int F(int x)
                                 {
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs, int[] ys, bool[] bs)
                                    {
                                        var a = from b in bs
                                                where !b
                                                select b;
                                        var c = from x in xs
                                                orderby F(x) descending, -x
                                                select (x, x);
                                        var d = from x in xs
                                                join y in ys on F(x) equals F(y)
                                                select -x;
                                        var e = from x in xs
                                                group x by (x, x);
                                        var g = from (int, int) t in new[] { (1, 2) }
                                                select t;
                                    }

                                    static int F(int x)
                                    {
                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the join: the punctuation a join brings next to a keyword gets the space as a word
    /// does, and the clauses stay aligned under the query's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [Requirement("FMT-BREAK-048")]
    public void SpecExampleJoinedKeywordGapsGetTheSpace()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs, int[] ys, bool[] bs)
                                 {
                                     var a = from b in bs
                                             where
                                                 !b
                                             select b;
                                     var c = from x in xs
                                             orderby F(x)
                                                 descending
                                             select
                                                 (x, x);
                                     var d = from x in xs
                                             join y in ys on F(x)
                                                 equals F(y)
                                             select
                                                 -x;
                                 }

                                 static int F(int x)
                                 {
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs, int[] ys, bool[] bs)
                                    {
                                        var a = from b in bs
                                                where !b
                                                select b;
                                        var c = from x in xs
                                                orderby F(x) descending
                                                select (x, x);
                                        var d = from x in xs
                                                join y in ys on F(x) equals F(y)
                                                select -x;
                                    }

                                    static int F(int x)
                                    {
                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the clause boundaries: the keyword that starts a clause or a query continuation gets
    /// one space behind a closing parenthesis, bracket, or brace, while the token in front of a query's first <c>from</c> keeps its
    /// gap inside parentheses and an interpolation hole, and gets the initializer rule's space behind an initializer's brace. In an
    /// interpolated string the clauses share a line; elsewhere, only a continuation's <c>into</c> does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    public void SpecExampleGapsBetweenClausesGetTheSpaceAndTheFirstFromKeepsItsGap()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs, int[] ys, bool[] bs)
                                 {
                                     var i = from x in xs where (x > 0)select x;
                                     var j = from x in xs select F(x)into z select z;
                                     var l = from x in xs let n = F(x)where n > 0 select n;
                                     var v = from x in xs where bs[0]select x;
                                     var w = from x in xs.ToArray()join y in ys on x equals y select x;
                                     var m = from x in xs from y in new[] { x }from z in ys select z;
                                     var k = (from x in xs select x).ToArray();
                                     var u = $"{(new[] {from x in xs select x }).Length}";
                                     var s = $"{from x in xs where (x > 0)select x}";
                                 }

                                 static int F(int x)
                                 {
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs, int[] ys, bool[] bs)
                                    {
                                        var i = from x in xs
                                                where (x > 0)
                                                select x;
                                        var j = from x in xs
                                                select F(x) into z
                                                select z;
                                        var l = from x in xs
                                                let n = F(x)
                                                where n > 0
                                                select n;
                                        var v = from x in xs
                                                where bs[0]
                                                select x;
                                        var w = from x in xs.ToArray()
                                                join y in ys on x equals y
                                                select x;
                                        var m = from x in xs
                                                from y in new[] { x }
                                                from z in ys
                                                select z;
                                        var k = (from x in xs
                                                 select x).ToArray();
                                        var u = $"{(new[] { from x in xs select x }).Length}";
                                        var s = $"{from x in xs where (x > 0) select x}";
                                    }

                                    static int F(int x)
                                    {
                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the rule: queries whose keywords already have one space on each side, next to words and next to
    /// punctuation, inside a clause and in front of a continuation's <c>into</c>, stay as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    public void QueriesWithOneSpaceNextToEveryKeywordStayUnchanged()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] xs, int[] ys, bool[] bs)
                                 {
                                     var a = from b in bs
                                             where !b
                                             select b;
                                     var c = from x in xs
                                             orderby F(x) descending, -x
                                             select (x, x);
                                     var d = from x in xs
                                             join y in ys on F(x) equals F(y) into g
                                             select g;
                                     var e = from x in xs
                                             group x by (x, x) into g
                                             select g;
                                     var f = from (int, int) t in new[] { (1, 2) }
                                             let n = t.Item1
                                             where (n > 0)
                                             select n;
                                     var h = from x in xs
                                             orderby x ascending
                                             select x;
                                 }

                                 static int F(int x)
                                 {
                                     return x;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the <c>select</c> of a query written on one line in front of a plain, verbatim, interpolated, and raw string literal, a character
    /// literal, and a bitwise complement: it gets one space in front of that token
    /// </summary>
    /// <param name="query">The query, written without the space</param>
    /// <param name="spaced">The query with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [DataRow("from x in xs select~x", "from x in xs\n                select ~x", DisplayName = "select in front of a bitwise complement")]
    [DataRow("from x in xs select\"a\"", "from x in xs\n                select \"a\"", DisplayName = "select in front of a string literal")]
    [DataRow("from x in xs select'a'", "from x in xs\n                select 'a'", DisplayName = "select in front of a character literal")]
    [DataRow("from x in xs select@\"a\"", "from x in xs\n                select @\"a\"", DisplayName = "select in front of a verbatim string")]
    [DataRow("from x in xs select$\"a{x}\"", "from x in xs\n                select $\"a{x}\"", DisplayName = "select in front of an interpolated string")]
    [DataRow("from x in xs select\"\"\"a\"\"\"", "from x in xs\n                select \"\"\"a\"\"\"", DisplayName = "select in front of a raw string")]
    public void SelectInFrontOfPunctuationGetsOneSpace(string query, string spaced)
    {
        AssertRuleResult(WrapInMethod($"        var q = {query};"), WrapInMethod($"        var q = {spaced};"));
    }

    /// <summary>
    /// Verifies <c>where</c>, <c>orderby</c>, <c>group</c>, <c>join</c>, <c>on</c>, and <c>equals</c> inside a clause that a punctuation token stands behind,
    /// written on one line: each gets one space in front of that token
    /// </summary>
    /// <param name="query">The query, written without the space</param>
    /// <param name="spaced">The query with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [DataRow("from x in xs where(x > 0) select x", "from x in xs\n                where (x > 0)\n                select x", DisplayName = "where in front of an opening parenthesis")]
    [DataRow("from x in xs orderby(x) select x", "from x in xs\n                orderby (x)\n                select x", DisplayName = "orderby in front of an opening parenthesis")]
    [DataRow("from x in xs orderby-x select x", "from x in xs\n                orderby -x\n                select x", DisplayName = "orderby in front of a unary minus")]
    [DataRow("from x in xs group(x, x) by x", "from x in xs\n                group (x, x) by x", DisplayName = "group in front of an opening parenthesis")]
    [DataRow("from x in xs join(int, int) t in new[] { (1, 2) } on x equals t.Item1 select t", "from x in xs\n                join (int, int) t in new[] { (1, 2) } on x equals t.Item1\n                select t", DisplayName = "join in front of a tuple type")]
    [DataRow("from x in xs join y in ys on(x) equals y select y", "from x in xs\n                join y in ys on (x) equals y\n                select y", DisplayName = "on in front of an opening parenthesis")]
    [DataRow("from x in xs join y in ys on x equals(y) select y", "from x in xs\n                join y in ys on x equals (y)\n                select y", DisplayName = "equals in front of an opening parenthesis")]
    [DataRow("from x in xs join y in ys on x equals-y select y", "from x in xs\n                join y in ys on x equals -y\n                select y", DisplayName = "equals in front of a unary minus")]
    public void KeywordInFrontOfPunctuationGetsOneSpace(string query, string spaced)
    {
        AssertRuleResult(WrapInMethod($"        var q = {query};"), WrapInMethod($"        var q = {spaced};"));
    }

    /// <summary>
    /// Verifies the keywords inside a clause that stand behind a punctuation token, written on one line: each gets one space behind
    /// that token
    /// </summary>
    /// <param name="query">The query, written without the space</param>
    /// <param name="spaced">The query with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [DataRow("from x in xs orderby F(x)ascending select x", "from x in xs\n                orderby F(x) ascending\n                select x", DisplayName = "ascending behind a closing parenthesis")]
    [DataRow("from x in xs orderby arr[0]descending select x", "from x in xs\n                orderby arr[0] descending\n                select x", DisplayName = "descending behind a closing bracket")]
    [DataRow("from s in ss orderby \"a\"descending select s", "from s in ss\n                orderby \"a\" descending\n                select s", DisplayName = "descending behind a string literal")]
    [DataRow("from x in xs group F(x)by x", "from x in xs\n                group F(x) by x", DisplayName = "by behind a closing parenthesis")]
    [DataRow("from x in xs join y in ys.ToArray()on x equals y select y", "from x in xs\n                join y in ys.ToArray() on x equals y\n                select y", DisplayName = "on behind a closing parenthesis")]
    [DataRow("from x in xs join y in ys on (x)equals (y) select y", "from x in xs\n                join y in ys on (x) equals (y)\n                select y", DisplayName = "equals behind a closing parenthesis")]
    [DataRow("from x in xs join y in ys on x equals F(y)into g select g", "from x in xs\n                join y in ys on x equals F(y) into g\n                select g", DisplayName = "Join into behind a closing parenthesis")]
    public void KeywordBehindPunctuationGetsOneSpace(string query, string spaced)
    {
        AssertRuleResult(WrapInMethod($"        var q = {query};"), WrapInMethod($"        var q = {spaced};"));
    }

    /// <summary>
    /// Verifies the joined gaps behind a keyword and in front of punctuation that the specification examples do not show: each gap the join
    /// closes gets one space
    /// </summary>
    /// <param name="query">The query, with the line break in the gap</param>
    /// <param name="joined">The joined query with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [Requirement("FMT-BREAK-048")]
    [DataRow("from x in xs where\n            (x > 0) select x", "from x in xs\n                where (x > 0)\n                select x", DisplayName = "Behind where, in front of an opening parenthesis")]
    [DataRow("from x in xs select\n            \"a\"", "from x in xs\n                select \"a\"", DisplayName = "Behind select, in front of a string literal")]
    [DataRow("from x in xs group x by\n            (x, x)", "from x in xs\n                group x by (x, x)", DisplayName = "Behind by, in front of an opening parenthesis")]
    [DataRow("from x in xs join y in ys on\n            (x) equals y select y", "from x in xs\n                join y in ys on (x) equals y\n                select y", DisplayName = "Behind on, in front of an opening parenthesis")]
    [DataRow("from x in xs join y in ys on x equals\n            (y) select y", "from x in xs\n                join y in ys on x equals (y)\n                select y", DisplayName = "Behind equals, in front of an opening parenthesis")]
    [DataRow("from\n            (int, int) t in new[] { (1, 2) } select t", "from (int, int) t in new[] { (1, 2) }\n                select t", DisplayName = "Behind from, in front of a tuple type")]
    [DataRow("from x in xs join\n            (int, int) t in new[] { (1, 2) } on x equals t.Item1 select t", "from x in xs\n                join (int, int) t in new[] { (1, 2) } on x equals t.Item1\n                select t", DisplayName = "Behind join, in front of a tuple type")]
    public void JoinedGapBehindAKeywordInFrontOfPunctuationGetsOneSpace(string query, string joined)
    {
        AssertRuleResult(WrapInMethod($"        var q = {query};"), WrapInMethod($"        var q = {joined};"));
    }

    /// <summary>
    /// Verifies the joined gaps in front of a keyword and behind punctuation that the specification examples do not show: each gap the join
    /// closes gets one space
    /// </summary>
    /// <param name="query">The query, with the line break in the gap</param>
    /// <param name="joined">The joined query with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [Requirement("FMT-BREAK-048")]
    [DataRow("from x in xs group F(x)\n            by x", "from x in xs\n                group F(x) by x", DisplayName = "In front of by, behind a closing parenthesis")]
    [DataRow("from x in xs orderby F(x)\n            ascending select x", "from x in xs\n                orderby F(x) ascending\n                select x", DisplayName = "In front of ascending, behind a closing parenthesis")]
    [DataRow("from x in xs join y in ys on (x)\n            equals (y) select y", "from x in xs\n                join y in ys on (x) equals (y)\n                select y", DisplayName = "In front of equals, behind a closing parenthesis")]
    [DataRow("from x in xs join y in ys on x equals F(y)\n            into g select g", "from x in xs\n                join y in ys on x equals F(y) into g\n                select g", DisplayName = "In front of a join's into, behind a closing parenthesis")]
    public void JoinedGapInFrontOfAKeywordBehindPunctuationGetsOneSpace(string query, string joined)
    {
        AssertRuleResult(WrapInMethod($"        var q = {query};"), WrapInMethod($"        var q = {joined};"));
    }

    /// <summary>
    /// Verifies the gaps between two clauses written on one line in an interpolated string, where the clauses share a line: the keyword that
    /// starts each kind of clause, and a query continuation's <c>into</c>, gets one space behind a clause that ends in a closing parenthesis or
    /// bracket
    /// </summary>
    /// <param name="query">The query, written without the space</param>
    /// <param name="spaced">The query with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [DataRow("from x in xs where (x > 0)orderby x select x", "from x in xs where (x > 0) orderby x select x", DisplayName = "orderby behind a closing parenthesis")]
    [DataRow("from x in xs where (x > 0)group x by x", "from x in xs where (x > 0) group x by x", DisplayName = "group behind a closing parenthesis")]
    [DataRow("from x in xs where bs[0]let n = x select n", "from x in xs where bs[0] let n = x select n", DisplayName = "let behind a closing bracket")]
    [DataRow("from x in xs.ToArray()join y in ys on x equals y select x", "from x in xs.ToArray() join y in ys on x equals y select x", DisplayName = "join behind a closing parenthesis")]
    [DataRow("from x in xs where (x > 0)from y in ys select y", "from x in xs where (x > 0) from y in ys select y", DisplayName = "A second from behind a closing parenthesis")]
    [DataRow("from x in xs group x by F(x)into g select g", "from x in xs group x by F(x) into g select g", DisplayName = "Continuation into behind a group clause's closing parenthesis")]
    [DataRow("from x in from y in ys select F(y)select x", "from x in from y in ys select F(y) select x", DisplayName = "select behind a nested query that ends in a closing parenthesis")]
    public void KeywordStartingAClauseBehindAClosingBracketGetsOneSpace(string query, string spaced)
    {
        AssertRuleResult(WrapInMethod($"        var q = $\"{{{query}}}\";"), WrapInMethod($"        var q = $\"{{{spaced}}}\";"));
    }

    /// <summary>
    /// Verifies the gaps between two clauses written on one line in an interpolated string, where the clauses share a line: the keyword that
    /// starts a clause, and a query continuation's <c>into</c>, gets one space behind a clause that ends in a string or an operator, and
    /// instead of a tab
    /// </summary>
    /// <param name="query">The query, written without the space</param>
    /// <param name="spaced">The query with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [DataRow("from s in ss where s == \"a\"select s", "from s in ss where s == \"a\" select s", DisplayName = "select behind a string literal")]
    [DataRow("from s in ss where s == $\"{s}\"select s", "from s in ss where s == $\"{s}\" select s", DisplayName = "select behind an interpolated string")]
    [DataRow("from x in xs let n = arr[0]++where n > 0 select n", "from x in xs let n = arr[0]++ where n > 0 select n", DisplayName = "where behind a postfix increment")]
    [DataRow("from x in xs let n = arr[0]--where n > 0 select n", "from x in xs let n = arr[0]-- where n > 0 select n", DisplayName = "where behind a postfix decrement")]
    [DataRow("from s in ss select s!into t select t", "from s in ss select s! into t select t", DisplayName = "Continuation into behind a null-forgiving operator")]
    [DataRow("from x in xs where (x > 0)\tselect x", "from x in xs where (x > 0) select x", DisplayName = "Tab between two clauses")]
    public void KeywordStartingAClauseBehindOtherPunctuationGetsOneSpace(string query, string spaced)
    {
        AssertRuleResult(WrapInMethod($"        var q = $\"{{{query}}}\";"), WrapInMethod($"        var q = $\"{{{spaced}}}\";"));
    }

    /// <summary>
    /// Verifies that a run of spaces or tabs next to a keyword inside a clause collapses to one space
    /// </summary>
    /// <param name="query">The query, with the run</param>
    /// <param name="spaced">The query with one space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [DataRow("from b in bs where\t!b select b", "from b in bs\n                where !b\n                select b", DisplayName = "Tab behind where")]
    [DataRow("from x in xs select   (x, x)", "from x in xs\n                select (x, x)", DisplayName = "Spaces behind select")]
    [DataRow("from x in xs orderby F(x) \t descending select x", "from x in xs\n                orderby F(x) descending\n                select x", DisplayName = "Spaces and a tab in front of descending")]
    public void RunNextToAKeywordBecomesOneSpace(string query, string spaced)
    {
        AssertRuleResult(WrapInMethod($"        var q = {query};"), WrapInMethod($"        var q = {spaced};"));
    }

    /// <summary>
    /// Verifies that a keyword counts by its clause: inside a query nested in a clause's expression, the nested query's own gaps get
    /// the space, the gap in front of its first <c>from</c> stays tight behind the parenthesis, and the outer clause behind it gets
    /// the space as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    public void NestedQueryGapsGetTheSpaceWhileItsFirstFromStaysTight()
    {
        // Arrange
        var input = WrapInMethod("""
                                         var q = from x in xs where (from y in ys select y).Any()select x;
                                         var r = from x in xs where (from y in ys where(y > 0)select y).Any() select x;
                                         var t = from x in xs select(from y in ys select y);
                                 """);
        var expected = WrapInMethod("""
                                            var q = from x in xs
                                                    where (from y in ys
                                                           select y).Any()
                                                    select x;
                                            var r = from x in xs
                                                    where (from y in ys
                                                           where (y > 0)
                                                           select y).Any()
                                                    select x;
                                            var t = from x in xs
                                                    select (from y in ys
                                                            select y);
                                    """);

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the rule applies wherever the query stands: in an argument, a lambda body, an interpolation hole, a return
    /// statement, and behind a parenthesis that opens an expression
    /// </summary>
    /// <param name="statement">The statement that holds the query, written without the spaces</param>
    /// <param name="spaced">The statement with the spaces</param>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [DataRow("        Use(from x in xs where(x > 0)select x);", "        Use(from x in xs\n            where (x > 0)\n            select x);", DisplayName = "Argument")]
    [DataRow("        Func<int[], IEnumerable<int>> f = a => from x in a where(x > 0)select x;", "        Func<int[], IEnumerable<int>> f = a => from x in a\n                                               where (x > 0)\n                                               select x;", DisplayName = "Lambda body")]
    [DataRow("        var s = $\"{from x in xs where(x > 0)select x}\";", "        var s = $\"{from x in xs where (x > 0) select x}\";", DisplayName = "Interpolation hole")]
    [DataRow("        var n = (from x in xs where(x > 0)select x).Count();", "        var n = (from x in xs\n                 where (x > 0)\n                 select x).Count();", DisplayName = "Parenthesized expression")]
    [DataRow("        return from x in xs where(x > 0)select x;", "        return from x in xs\n               where (x > 0)\n               select x;", DisplayName = "Return statement")]
    public void QueryWhereverItStandsGetsTheSpaces(string statement, string spaced)
    {
        AssertRuleResult(WrapInMethod(statement, "IEnumerable<int>"), WrapInMethod(spaced, "IEnumerable<int>"));
    }

    /// <summary>
    /// Verifies that the rule applies to a query in a member's initializer and in an expression body, outside a method's statements
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    public void QueryInAFieldInitializerAndAnExpressionBodyGetsTheSpaces()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 private static readonly IEnumerable<int> Field = from x in new[] { 1 } where(x > 0)select x;

                                 IEnumerable<int> Property => from x in new[] { 1 } where(x > 0)select x;
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    private static readonly IEnumerable<int> Field = from x in new[] { 1 }
                                                                                     where (x > 0)
                                                                                     select x;

                                    IEnumerable<int> Property => from x in new[] { 1 }
                                                                 where (x > 0)
                                                                 select x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the clause condition: a contextual keyword used as a name outside a query is no keyword of a query
    /// clause, so an invocation and an element access behind it stay tight
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    public void ContextualKeywordUsedAsANameOutsideAQueryStaysTight()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var where = new[] { 1 };
                                     var v = select(where[0]) + where[0];
                                 }

                                 static int select(int value)
                                 {
                                     return value;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the comment case of a gap between two clauses that share a line in an interpolated string: the comment stays where it
    /// was, the whitespace in front of it is only collapsed, or inserted where the comment touches the clause, and the space is written
    /// between the comment and the keyword
    /// </summary>
    /// <param name="query">The query that holds the comment</param>
    /// <param name="spaced">The query with the space</param>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [Requirement("FMT-SPACE-046")]
    [DataRow("from x in xs where (x > 0)/*c*/select x", "from x in xs where (x > 0) /*c*/ select x", DisplayName = "Comment directly between the clauses")]
    [DataRow("from x in xs where (x > 0) /*c*/select x", "from x in xs where (x > 0) /*c*/ select x", DisplayName = "Comment behind a space")]
    [DataRow("from x in xs where (x > 0)  /*c*/select x", "from x in xs where (x > 0) /*c*/ select x", DisplayName = "Comment behind a run of spaces")]
    [DataRow("from x in xs select F(x)/*c*/into z select z", "from x in xs select F(x) /*c*/ into z select z", DisplayName = "Comment in front of a continuation's into")]
    public void CommentBetweenTwoClausesKeepsItsPlaceAndTheKeywordGetsTheSpace(string query, string spaced)
    {
        AssertRuleResult(WrapInMethod($"        var q = $\"{{{query}}}\";"), WrapInMethod($"        var q = $\"{{{spaced}}}\";"));
    }

    /// <summary>
    /// Verifies the other side of the one-line condition: a clause that starts its own line behind punctuation keeps its line, with
    /// no line break or space changed, also with a directive in the gap between the clauses
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    public void ClauseOnItsOwnLineBehindPunctuationStaysUnchanged()
    {
        // Arrange
        var input = WrapInMethod("""
                                         var q = from x in xs
                                                 where (x > 0)
                                                 select x;
                                         var r = from x in xs
                                                 where (x > 0)
                                 #if DEBUG
                                 #endif
                                                 select x;
                                 """);

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind a clause keeps the line break in front of the next clause
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    public void EndOfLineCommentBetweenTwoClausesKeepsTheLineBreak()
    {
        AssertLineBreakIsKept(WrapInMethod("        var q = from x in xs\n                where (x > 0) // c\n                select x;"),
                              "where (x > 0) // c",
                              "select x;");
    }

    /// <summary>
    /// Verifies the comment rows next to punctuation: a comment in a gap inside a clause refuses the input, so the space is never
    /// written next to a comment there
    /// </summary>
    /// <param name="query">The query that holds the comment</param>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("from x in xs select/* c */(x, x)", DisplayName = "Behind select, in front of an opening parenthesis")]
    [DataRow("from b in bs where/* c */!b select b", DisplayName = "Behind where, in front of a negation")]
    [DataRow("from x in xs orderby F(x)/* c */descending select x", DisplayName = "In front of descending, behind a closing parenthesis")]
    public void CommentInAGapInsideAClauseNextToPunctuationIsUnsupported(string query)
    {
        AssertUnsupportedFor(QueryKeywordCommentReason, WrapInMethod($"        var q = {query};"), "/* c */");
    }

    /// <summary>
    /// Verifies that a conditional group with disabled text between a keyword and a punctuation token inside its clause refuses the
    /// input
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [Requirement("FMT-UNSUP-017")]
    public void DirectiveInAGapInsideAClauseNextToPunctuationIsUnsupported()
    {
        AssertUnsupportedFor(QueryKeywordCommentReason,
                             WrapInMethod("        var q = from x in xs select\n#if false\n            junk\n#endif\n            (x, x);"),
                             "#if false");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> on a query expression as a detached target writes the spaces inside
    /// a clause and starts a line at every clause, as whole-document formatting does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-030")]
    [Requirement("FMT-BREAK-104")]
    public void FormatNodeOnAQueryExpressionWritesTheSpaces()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var source = NormalizeLineEndings(WrapInMethod("        var q = from x in xs where(x > 0)\n                select(x, x);"), endOfLine);
            var tree = CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.CancellationToken);
            var query = tree.GetRoot(TestContext.CancellationToken).DescendantNodes().OfType<QueryExpressionSyntax>().Single();

            var result = ReihitsuFormatter.FormatNode(query, cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(NormalizeLineEndings("from x in xs\n        where (x > 0)\n        select (x, x)", endOfLine),
                            result.ToString(),
                            $"Under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Wraps statements in a method of a class that uses <c>System.Linq</c>, with the parameters and helpers the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <param name="returnType">The method's return type</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements, string returnType = "void")
    {
        return $"using System;\nusing System.Collections.Generic;\nusing System.Linq;\n\nclass C\n{{\n    {returnType} M(int[] xs, int[] ys, bool[] bs, string[] ss, int[] arr)\n    {{\n{statements}\n    }}\n\n    void Use(object value)\n    {{\n    }}\n\n    static int F(int x)\n    {{\n        return x;\n    }}\n}}";
    }

    #endregion // Tests
}