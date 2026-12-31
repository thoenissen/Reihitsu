using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the join of the gaps next to a query clause's keywords (FMT-BREAK-048): each gap next to a keyword of
/// the innermost clause that holds both of its tokens is joined, while a wrap inside a clause's expression, a gap between two
/// clauses, and a gap next to no keyword are not joined by it
/// </summary>
[TestClass]
public class QueryClauseKeywordJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: every gap next to a keyword inside one clause is joined, and the clauses align under
    /// the query's first token; the line break in front of the query continuation's <c>into</c> lies between two clauses and
    /// joins under FMT-BREAK-105
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-048")]
    public void SpecExampleEveryKeywordGapIsJoined()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] arr, int[] brr)
                                 {
                                     var q = from x in
                                         arr
                                         join b in brr on x
                                             equals b
                                             into g
                                         let
                                             n = g.Count()
                                         select n;
                                     var r = from
                                             int y
                                         in arr
                                         where
                                             y > 0
                                         orderby y
                                             descending
                                             , -y
                                         group y
                                             by y
                                         into
                                             z
                                         select z;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] arr, int[] brr)
                                    {
                                        var q = from x in arr
                                                join b in brr on x equals b into g
                                                let n = g.Count()
                                                select n;
                                        var r = from int y in arr
                                                where y > 0
                                                orderby y descending, -y
                                                group y by y into z
                                                select z;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of the other side: a wrap inside a clause's expression and the line breaks
    /// between two clauses are not next to a keyword inside one clause, so the input is kept as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-048")]
    public void SpecExampleWrapInsideAnExpressionAndBetweenClausesStays()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 void M(int[] arr)
                                 {
                                     var q = from x in arr
                                             where x > 0
                                                   && x < 9
                                             select x into z
                                             select z;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies each gap next to a keyword of a <c>from</c>, <c>let</c>, or <c>where</c> clause on its own: the token behind the gap joins the
    /// line of the token in front of it, across a blank line as well
    /// </summary>
    /// <param name="clauses">The clauses behind the query's <c>from</c> clause, with the line break in the gap</param>
    /// <param name="joined">The joined clauses</param>
    [TestMethod]
    [Requirement("FMT-BREAK-048")]
    [DataRow("from\n                    int v in a\n                select v;", "from int v in a\n                select v;", DisplayName = "Behind from")]
    [DataRow("from v\n                    in a\n                select v;", "from v in a\n                select v;", DisplayName = "In front of the in of a from clause")]
    [DataRow("from v in\n                    a\n                select v;", "from v in a\n                select v;", DisplayName = "Behind the in of a from clause")]
    [DataRow("from v in a\n                let\n                    u = v\n                select u;", "from v in a\n                let u = v\n                select u;", DisplayName = "Behind let")]
    [DataRow("from v in a\n                where\n                    v > 0\n                select v;", "from v in a\n                where v > 0\n                select v;", DisplayName = "Behind where")]
    [DataRow("from v in a\n                where\n\n                    v > 0\n                select v;", "from v in a\n                where v > 0\n                select v;", DisplayName = "Behind where across a blank line")]
    public void GapNextToAKeywordOfAFromLetOrWhereClauseIsJoined(string clauses, string joined)
    {
        AssertRuleResult(WrapInMethod($"        var q = {clauses}"), WrapInMethod($"        var q = {joined}"));
    }

    /// <summary>
    /// Verifies each gap next to a keyword of a <c>join</c> clause on its own: the token behind the gap joins the line of the token in front of
    /// it
    /// </summary>
    /// <param name="clauses">The clauses behind the query's <c>from</c> clause, with the line break in the gap</param>
    /// <param name="joined">The joined clauses</param>
    [TestMethod]
    [Requirement("FMT-BREAK-048")]
    [DataRow("from v in a\n                join\n                    w in b on v equals w\n                select w;", "from v in a\n                join w in b on v equals w\n                select w;", DisplayName = "Behind join")]
    [DataRow("from v in a\n                join w\n                    in b on v equals w\n                select w;", "from v in a\n                join w in b on v equals w\n                select w;", DisplayName = "In front of the in of a join clause")]
    [DataRow("from v in a\n                join w in\n                    b on v equals w\n                select w;", "from v in a\n                join w in b on v equals w\n                select w;", DisplayName = "Behind the in of a join clause")]
    [DataRow("from v in a\n                join w in b\n                    on v equals w\n                select w;", "from v in a\n                join w in b on v equals w\n                select w;", DisplayName = "In front of on")]
    [DataRow("from v in a\n                join w in b on\n                    v equals w\n                select w;", "from v in a\n                join w in b on v equals w\n                select w;", DisplayName = "Behind on")]
    [DataRow("from v in a\n                join w in b on v\n                    equals w\n                select w;", "from v in a\n                join w in b on v equals w\n                select w;", DisplayName = "In front of equals")]
    [DataRow("from v in a\n                join w in b on v equals\n                    w\n                select w;", "from v in a\n                join w in b on v equals w\n                select w;", DisplayName = "Behind equals")]
    [DataRow("from v in a\n                join w in b on v equals w\n                    into g\n                select g;", "from v in a\n                join w in b on v equals w into g\n                select g;", DisplayName = "In front of the into of a join clause")]
    [DataRow("from v in a\n                join w in b on v equals w into\n                    g\n                select g;", "from v in a\n                join w in b on v equals w into g\n                select g;", DisplayName = "Behind the into of a join clause")]
    public void GapNextToAKeywordOfAJoinClauseIsJoined(string clauses, string joined)
    {
        AssertRuleResult(WrapInMethod($"        var q = {clauses}"), WrapInMethod($"        var q = {joined}"));
    }

    /// <summary>
    /// Verifies each gap next to a keyword of an <c>orderby</c>, <c>select</c>, or <c>group</c> clause and of a query continuation on its own:
    /// the token behind the gap joins the line of the token in front of it
    /// </summary>
    /// <param name="clauses">The clauses behind the query's <c>from</c> clause, with the line break in the gap</param>
    /// <param name="joined">The joined clauses</param>
    [TestMethod]
    [Requirement("FMT-BREAK-048")]
    [DataRow("from v in a\n                orderby\n                    v\n                select v;", "from v in a\n                orderby v\n                select v;", DisplayName = "Behind orderby")]
    [DataRow("from v in a\n                orderby v\n                    ascending\n                select v;", "from v in a\n                orderby v ascending\n                select v;", DisplayName = "In front of ascending")]
    [DataRow("from v in a\n                orderby v\n                    descending\n                select v;", "from v in a\n                orderby v descending\n                select v;", DisplayName = "In front of descending")]
    [DataRow("from v in a\n                orderby v descending\n                    , -v\n                select v;", "from v in a\n                orderby v descending, -v\n                select v;", DisplayName = "Behind descending")]
    [DataRow("from v in a\n                select\n                    v;", "from v in a\n                select v;", DisplayName = "Behind select")]
    [DataRow("from v in a\n                group\n                    v by v;", "from v in a\n                group v by v;", DisplayName = "Behind group")]
    [DataRow("from v in a\n                group v\n                    by v;", "from v in a\n                group v by v;", DisplayName = "In front of by")]
    [DataRow("from v in a\n                group v by\n                    v;", "from v in a\n                group v by v;", DisplayName = "Behind by")]
    [DataRow("from v in a\n                select v into\n                    z\n                select z;", "from v in a\n                select v into z\n                select z;", DisplayName = "Behind the into of a query continuation")]
    public void GapNextToAKeywordOfAnOrderBySelectOrGroupClauseIsJoined(string clauses, string joined)
    {
        AssertRuleResult(WrapInMethod($"        var q = {clauses}"), WrapInMethod($"        var q = {joined}"));
    }

    /// <summary>
    /// Verifies the other side: the gap behind the name of a query continuation, which the continuation holds but which lies next to
    /// none of its keywords, keeps its line break
    /// </summary>
    /// <param name="clauses">The clauses behind the query's <c>from</c> clause, with the line break</param>
    /// <param name="front">The text at the end of the line in front of the line break</param>
    /// <param name="behind">The text at the start of the line behind the line break</param>
    [TestMethod]
    [Requirement("FMT-BREAK-048")]
    [DataRow("from v in a\n                group v by v into g\n                select g;", "group v by v into g", "select g", DisplayName = "In front of the select behind a query continuation's name")]
    [DataRow("from v in a\n                group v by v into g\n                where g.Any()\n                select g;", "group v by v into g", "where g.Any()", DisplayName = "In front of the first clause behind a query continuation's name")]
    public void GapsNextToNoKeywordOfTheirClauseKeepTheirLineBreak(string clauses, string front, string behind)
    {
        AssertLineBreakIsKept(WrapInMethod($"        var q = {clauses}"), front, behind);
    }

    /// <summary>
    /// Verifies that the keyword counts by the clause it belongs to: inside a query nested in a <c>where</c> clause's expression,
    /// the gap between two clauses of the nested query keeps its line break, because the innermost clause that holds both tokens
    /// is the outer <c>where</c> clause
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-048")]
    public void GapBetweenTwoClausesOfANestedQueryKeepsItsLineBreak()
    {
        AssertLineBreakIsKept(WrapInMethod("        var q = from v in a\n                where (from w in b\n                       select w).Any()\n                select v;"),
                              "where (from w in b",
                              "select w).Any()");
    }

    /// <summary>
    /// Verifies the other half of the nested-query condition: the gap behind the <c>from</c> of a query nested in a <c>where</c>
    /// clause's expression joins as behind any <c>from</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-048")]
    public void GapBehindFromOfANestedQueryIsJoined()
    {
        // Arrange
        var input = WrapInMethod("        var q = from v in a\n                where (from\n                    w in b select w).Any()\n                select v;");
        var expected = WrapInMethod("        var q = from v in a\n                where (from w in b\n                       select w).Any()\n                select v;");

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the join applies wherever the query stands, also inside a list element
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-048")]
    public void KeywordGapOfAQueryInsideAListElementIsJoined()
    {
        // Arrange
        var input = WrapInMethod("        Use(from\n            v in a select v);");
        var expected = WrapInMethod("        Use(from v in a\n            select v);");

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Wraps statements in a method of a class that uses <c>System.Linq</c>, with the parameters and helpers the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System.Linq;\n\nclass C\n{{\n    void M(int[] a, int[] b)\n    {{\n{statements}\n    }}\n\n    void Use(object value)\n    {{\n    }}\n}}";
    }

    #endregion // Methods
}