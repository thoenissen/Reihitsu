using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the lines of a query's clauses (FMT-BREAK-104) wherever the query stands: one pass over a query on one
/// line gives each clause its line and the constructs around the query the layout they have around several lines
/// </summary>
[TestClass]
public class QueryClausePositionTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies a query on one line directly in a statement, in an assignment, and behind <c>await</c>
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [DataRow("return from x in xs where x > 0 select x;", "return from x in xs\n               where x > 0\n               select x;", DisplayName = "Return statement")]
    [DataRow("o = from x in xs where x > 0 select x;", "o = from x in xs\n            where x > 0\n            select x;", DisplayName = "Assignment")]
    [DataRow("o ??= from x in xs where x > 0 select x;", "o ??= from x in xs\n              where x > 0\n              select x;", DisplayName = "Null-coalescing assignment")]
    [DataRow("k += (from x in xs where x > 0 select x).Count();", "k += (from x in xs\n              where x > 0\n              select x).Count();", DisplayName = "Compound assignment")]
    [DataRow("_ = from x in xs where x > 0 select x;", "_ = from x in xs\n            where x > 0\n            select x;", DisplayName = "Discard")]
    [DataRow("yield return from x in xs where x > 0 select x;", "yield return from x in xs\n                     where x > 0\n                     select x;", DisplayName = "Yield return")]
    [DataRow("await Task.WhenAll(from x in xs where x > 0 select x);", "await Task.WhenAll(from x in xs\n                           where x > 0\n                           select x);", DisplayName = "Await")]
    public void QueryDirectlyInAStatementGetsOneClausePerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies a query on one line in the argument list of a call or an object creation, in an index, and in the size of an array
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [DataRow("throw new Exception(string.Join(\",\", from x in xs where x > 0 select x));", "throw new Exception(string.Join(\",\",\n                                        from x in xs\n                                        where x > 0\n                                        select x));", DisplayName = "Argument of a constructor call")]
    [DataRow("N(from x in xs where x > 0 select x, 1);", "N(from x in xs\n          where x > 0\n          select x,\n          1);", DisplayName = "First of two arguments")]
    [DataRow("N(a: from x in xs where x > 0 select x);", "N(a: from x in xs\n             where x > 0\n             select x);", DisplayName = "Named argument")]
    [DataRow("N(1, 2, from x in xs where x > 0 select x);", "N(1,\n          2,\n          from x in xs\n          where x > 0\n          select x);", DisplayName = "Last of three arguments")]
    [DataRow("var a = new B(from x in xs where x > 0 select x, 1);", "var a = new B(from x in xs\n                      where x > 0\n                      select x,\n                      1);", DisplayName = "Argument of an object creation")]
    [DataRow("var a = c[from x in xs where x > 0 select x];", "var a = c[from x in xs\n                  where x > 0\n                  select x];", DisplayName = "Only element of an index")]
    [DataRow("c.N(from x in xs where x > 0 select x, 1).N(2);", "c.N(from x in xs\n            where x > 0\n            select x,\n            1).N(2);", DisplayName = "Argument in front of a chain link")]
    [DataRow("var a = new int[(from x in xs where x > 0 select x).Count()];", "var a = new int[(from x in xs\n                         where x > 0\n                         select x).Count()];", DisplayName = "Array size")]
    public void QueryInAnArgumentOrAnIndexGetsOneClausePerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies a query on one line as the operand of a cast, a unary or binary operator, a checked expression, and a type test
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [DataRow("o = (IEnumerable<int>)(from x in xs where x > 0 select x);", "o = (IEnumerable<int>)(from x in xs\n                               where x > 0\n                               select x);", DisplayName = "Cast")]
    [DataRow("o = (from x in xs where x > 0 select x)!;", "o = (from x in xs\n             where x > 0\n             select x)!;", DisplayName = "Null-forgiving operator")]
    [DataRow("b = !(from x in xs where x > 0 select x).Any();", "b = !(from x in xs\n              where x > 0\n              select x).Any();", DisplayName = "Negation")]
    [DataRow("k = checked((from x in xs where x > 0 select x).Sum());", "k = checked((from x in xs\n                     where x > 0\n                     select x).Sum());", DisplayName = "Checked expression")]
    [DataRow("o = (from x in xs where x > 0 select x) ?? ys;", "o = (from x in xs\n             where x > 0\n             select x) ?? ys;", DisplayName = "Null-coalescing operator")]
    [DataRow("k = (from x in xs where x > 0 select x).Count() + (from x in xs where x > 0 select x).Count();", "k = (from x in xs\n             where x > 0\n             select x).Count() + (from x in xs\n                                  where x > 0\n                                  select x).Count();", DisplayName = "Both operands")]
    [DataRow("b = b && (from x in xs where x > 0 select x).Any() && k > 1;", "b = b && (from x in xs\n                  where x > 0\n                  select x).Any() && k > 1;", DisplayName = "Middle of an operator chain")]
    [DataRow("b = (from x in xs where x > 0 select x) is List<int> { Count: 1 };", "b = (from x in xs\n             where x > 0\n             select x) is List<int> { Count: 1 };", DisplayName = "Operand of is")]
    public void QueryNextToAnOperatorGetsOneClausePerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies a query on one line in front of the links of a chain and inside a chain
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [DataRow("k = (from x in xs where x > 0 select x).Count();", "k = (from x in xs\n             where x > 0\n             select x).Count();", DisplayName = "One link behind the query")]
    [DataRow("k = (from x in xs where x > 0 select x).Skip(1).Count();", "k = (from x in xs\n             where x > 0\n             select x).Skip(1).Count();", DisplayName = "Two links behind the query")]
    [DataRow("o = xs.Skip(1).Concat(from x in xs where x > 0 select x).ToList();", "o = xs.Skip(1).Concat(from x in xs\n                              where x > 0\n                              select x).ToList();", DisplayName = "Query inside a chain")]
    [DataRow("o = (from x in xs where x > 0 select x)?.ToList();", "o = (from x in xs\n             where x > 0\n             select x)?.ToList();", DisplayName = "Conditional access")]
    [DataRow("k = (from x in xs where x > 0 select x).ToArray()[0];", "k = (from x in xs\n             where x > 0\n             select x).ToArray()[0];", DisplayName = "Element access behind a call")]
    public void QueryInAChainGetsOneClausePerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies a query on one line in the condition and the branches of a conditional expression and in the governing expression and the arms
    /// of a switch expression
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [DataRow("k = (from x in xs where x > 0 select x).Any() ? 1 : 2;", "k = (from x in xs\n             where x > 0\n             select x).Any()\n                ? 1\n                : 2;", DisplayName = "Condition of a conditional expression")]
    [DataRow("o = b ? null : from x in xs where x > 0 select x;", "o = b\n                ? null\n                : from x in xs\n                  where x > 0\n                  select x;", DisplayName = "False branch")]
    [DataRow("o = b ? k > 1 ? from x in xs where x > 0 select x : null : null;", "o = b\n                ? k > 1\n                    ? from x in xs\n                      where x > 0\n                      select x\n                    : null\n                : null;", DisplayName = "Nested conditional expression")]
    [DataRow("k = k switch { 1 when (from x in xs where x > 0 select x).Any() => (from x in xs where x > 0 select x).Count(), _ => 2 };", "k = k switch\n            {\n                1 when (from x in xs\n                        where x > 0\n                        select x).Any() => (from x in xs\n                                            where x > 0\n                                            select x).Count(),\n                _ => 2\n            };", DisplayName = "Switch arm and its guard")]
    [DataRow("k = (from x in xs where x > 0 select x).Count() switch { _ => 1 };", "k = (from x in xs\n             where x > 0\n             select x).Count() switch\n            {\n                _ => 1\n            };", DisplayName = "Governing expression of a switch expression")]
    public void QueryInAConditionalOrSwitchExpressionGetsOneClausePerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies a query on one line in a collection, an index, and an element initializer, in an anonymous object, in a collection expression,
    /// in an implicitly typed and a two-dimensional array, and in front of an initializer
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [DataRow("o = new List<object> { (from x in xs where x > 0 select x), 1 };", "o = new List<object>\n            {\n                (from x in xs\n                 where x > 0\n                 select x),\n                1\n            };", DisplayName = "Collection initializer")]
    [DataRow("o = new { A = from x in xs where x > 0 select x, B = 1 };", "o = new\n            {\n                A = from x in xs\n                    where x > 0\n                    select x,\n                B = 1\n            };", DisplayName = "Anonymous object")]
    [DataRow("o = new Dictionary<string, object> { [\"a\"] = from x in xs where x > 0 select x };", "o = new Dictionary<string, object>\n            {\n                [\"a\"] = from x in xs\n                        where x > 0\n                        select x\n            };", DisplayName = "Index initializer")]
    [DataRow("o = new Dictionary<string, object> { { \"a\", from x in xs where x > 0 select x } };", "o = new Dictionary<string, object>\n            {\n                {\n                    \"a\",\n                    from x in xs\n                    where x > 0\n                    select x\n                }\n            };", DisplayName = "Element initializer")]
    [DataRow("int[] a = [1, .. from x in xs where x > 0 select x, 2];", "int[] a = [\n                      1,\n                      .. from x in xs\n                         where x > 0\n                         select x,\n                      2\n                  ];", DisplayName = "Spread element")]
    [DataRow("var a = new[] { (from x in xs where x > 0 select x).Count(), 1 };", "var a = new[]\n                {\n                    (from x in xs\n                     where x > 0\n                     select x).Count(), 1\n                };", DisplayName = "Implicit array")]
    [DataRow("int[,] a = { { (from x in xs where x > 0 select x).Count(), 2 }, { 3, 4 } };", "int[,] a = {\n                       {\n                           (from x in xs\n                            where x > 0\n                            select x).Count(), 2\n                       },\n                       { 3, 4 }\n                   };", DisplayName = "Two-dimensional array")]
    [DataRow("var a = new List<int>(from x in xs where x > 0 select x) { 1, 2 };", "var a = new List<int>(from x in xs\n                              where x > 0\n                              select x)\n                {\n                    1,\n                    2\n                };", DisplayName = "Creation with an initializer")]
    public void QueryInAnInitializerOrACollectionGetsOneClausePerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies a query on one line in the body of a lambda and of a local function
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [DataRow("F(() => from x in xs where x > 0 select x);", "F(() => from x in xs\n                where x > 0\n                select x);", DisplayName = "Expression lambda")]
    [DataRow("F(() => from x in xs where x > 0 select x, 1);", "F(() => from x in xs\n                where x > 0\n                select x,\n          1);", DisplayName = "Expression lambda in front of an argument")]
    [DataRow("F(() => { return from x in xs where x > 0 select x; }, 1);", "F(() =>\n          {\n              return from x in xs\n                     where x > 0\n                     select x;\n          },\n          1);", DisplayName = "Block lambda")]
    [DataRow("IEnumerable<int> L() => from x in xs where x > 0 select x;", "IEnumerable<int> L()\n        {\n            return from x in xs\n                   where x > 0\n                   select x;\n        }", DisplayName = "Local function")]
    public void QueryInAFunctionBodyGetsOneClausePerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies a query on one line in the header of an <c>if</c>, a <c>while</c>, a <c>do</c>, a <c>using</c>, a <c>lock</c>, and a <c>switch</c> statement
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [DataRow("if ((from x in xs where x > 0 select x).Any())\n        {\n        }\n        else if ((from x in xs where x > 0 select x).Count() > 1)\n        {\n        }", "if ((from x in xs\n             where x > 0\n             select x).Any())\n        {\n        }\n        else if ((from x in xs\n                  where x > 0\n                  select x).Count() > 1)\n        {\n        }", DisplayName = "Condition of an if statement")]
    [DataRow("while ((from x in xs where x > 0 select x).Any())\n        {\n        }", "while ((from x in xs\n                where x > 0\n                select x).Any())\n        {\n        }", DisplayName = "Condition of a while statement")]
    [DataRow("do\n        {\n        }\n        while ((from x in xs where x > 0 select x).Any());", "do\n        {\n        }\n        while ((from x in xs\n                where x > 0\n                select x).Any());", DisplayName = "Condition of a do statement")]
    [DataRow("using (R(from x in xs where x > 0 select x))\n        {\n        }", "using (R(from x in xs\n                 where x > 0\n                 select x))\n        {\n        }", DisplayName = "Using statement")]
    [DataRow("lock (from x in xs where x > 0 select x)\n        {\n        }", "lock (from x in xs\n              where x > 0\n              select x)\n        {\n        }", DisplayName = "Lock statement")]
    [DataRow("switch ((from x in xs where x > 0 select x).Count())\n        {\n            case 1 when (from x in xs where x > 0 select x).Any():\n                break;\n        }", "switch ((from x in xs\n                 where x > 0\n                 select x).Count())\n        {\n            case 1 when (from x in xs\n                         where x > 0\n                         select x).Any():\n                break;\n        }", DisplayName = "Switch statement")]
    public void QueryInAStatementHeaderGetsOneClausePerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies a query nested in each kind of clause of another query: the clauses of both start their own lines, each under the first token
    /// of its own query
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-INDENT-035")]
    [DataRow("var a = from x in from y in ys where y > 0 select y select x;", "var a = from x in from y in ys\n                          where y > 0\n                          select y\n                select x;", DisplayName = "From clause")]
    [DataRow("var a = from x in (from y in ys where y > 0 select y) select x;", "var a = from x in (from y in ys\n                           where y > 0\n                           select y)\n                select x;", DisplayName = "Parenthesized in a from clause")]
    [DataRow("var a = from x in xs join z in from y in ys where y > 0 select y on x equals z select x;", "var a = from x in xs\n                join z in from y in ys\n                          where y > 0\n                          select y on x equals z\n                select x;", DisplayName = "Join clause")]
    [DataRow("var a = from x in xs let z = from y in ys where y > 0 select y select z;", "var a = from x in xs\n                let z = from y in ys\n                        where y > 0\n                        select y\n                select z;", DisplayName = "Let clause")]
    [DataRow("var a = from x in xs where (from y in ys where y > 0 select y).Any() select x;", "var a = from x in xs\n                where (from y in ys\n                       where y > 0\n                       select y).Any()\n                select x;", DisplayName = "Where clause")]
    [DataRow("var a = from x in xs orderby (from y in ys where y > 0 select y).Count() select x;", "var a = from x in xs\n                orderby (from y in ys\n                         where y > 0\n                         select y).Count()\n                select x;", DisplayName = "Orderby clause")]
    [DataRow("var a = from x in xs select from y in ys where y > 0 select y;", "var a = from x in xs\n                select from y in ys\n                       where y > 0\n                       select y;", DisplayName = "Select clause")]
    [DataRow("var a = from x in xs group from y in ys where y > 0 select y by (from y in ys where y > 0 select y).Count();", "var a = from x in xs\n                group from y in ys\n                      where y > 0\n                      select y by (from y in ys\n                                   where y > 0\n                                   select y).Count();", DisplayName = "Group clause")]
    [DataRow("var a = from x in xs from z in from y in ys where y > 0 select y select z;", "var a = from x in xs\n                from z in from y in ys\n                          where y > 0\n                          select y\n                select z;", DisplayName = "Later from clause")]
    public void NestedQueryGetsOneClausePerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies a query nested in an object creation of a clause, in a clause behind a continuation, and two levels deep: the clauses of every
    /// query start their own lines, each under the first token of its own query
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [Requirement("FMT-INDENT-035")]
    [DataRow("var a = from x in xs select new { x, Z = from y in ys where y > 0 select y };", "var a = from x in xs\n                select new\n                       {\n                           x,\n                           Z = from y in ys\n                               where y > 0\n                               select y\n                       };", DisplayName = "Object creation in the select clause")]
    [DataRow("var a = from x in xs select x into g where (from y in ys where y > 0 select y).Any() select g;", "var a = from x in xs\n                select x into g\n                where (from y in ys\n                       where y > 0\n                       select y).Any()\n                select g;", DisplayName = "Behind a continuation")]
    [DataRow("var a = from x in xs where (from z in ys where (from y in ys where y > 0 select y).Any() select z).Any() select x;", "var a = from x in xs\n                where (from z in ys\n                       where (from y in ys\n                              where y > 0\n                              select y).Any()\n                       select z).Any()\n                select x;", DisplayName = "Two levels")]
    public void QueryNestedDeeperOrBehindAContinuationGetsOneClausePerLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected));
    }

    /// <summary>
    /// Verifies a query on one line in a member, outside a method's statements
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-104")]
    [DataRow("    C(int[] xs)\n        : base(from x in xs where x > 0 select x, 1)\n    {\n    }", "    C(int[] xs)\n        : base(from x in xs\n               where x > 0\n               select x,\n               1)\n    {\n    }", DisplayName = "Constructor initializer")]
    [DataRow("    IEnumerable<int> P => from x in xs where x > 0 select x;", "    IEnumerable<int> P => from x in xs\n                          where x > 0\n                          select x;", DisplayName = "Property with an arrow")]
    [DataRow("    IEnumerable<int> this[int i] => from x in xs where x > 0 select x;", "    IEnumerable<int> this[int i] => from x in xs\n                                    where x > 0\n                                    select x;", DisplayName = "Indexer")]
    [DataRow("    IEnumerable<int> P { get; } = from x in xs where x > 0 select x;", "    IEnumerable<int> P { get; } = from x in xs\n                                  where x > 0\n                                  select x;", DisplayName = "Property initializer")]
    [DataRow("    IEnumerable<int> P\n    {\n        get => from x in xs where x > 0 select x;\n        set => _o = value;\n    }", "    IEnumerable<int> P\n    {\n        get => from x in xs\n               where x > 0\n               select x;\n        set => _o = value;\n    }", DisplayName = "Accessor")]
    [DataRow("    static IEnumerable<int> P = from x in xs where x > 0 select x, P2 = null;", "    static IEnumerable<int> P = from x in xs\n                                where x > 0\n                                select x;\n    static IEnumerable<int> P2 = null;", DisplayName = "Field with two declarators")]
    [DataRow("    IEnumerable<int> P { get { return from x in xs where x > 0 select x; } }", "    IEnumerable<int> P => from x in xs\n                          where x > 0\n                          select x;", DisplayName = "Getter with a block")]
    [DataRow("    class E(int[] xs) : B(from x in xs where x > 0 select x, 1);", "    class E(int[] xs) : B(from x in xs\n                          where x > 0\n                          select x,\n                          1);", DisplayName = "Argument of a primary constructor's base type")]
    public void QueryInAMemberOutsideAStatementGetsOneClausePerLine(string input, string expected)
    {
        AssertRuleResult(InClass(input), InClass(expected));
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

    /// <summary>
    /// Puts a member into a class
    /// </summary>
    /// <param name="member">The member, indented as in the document</param>
    /// <returns>The document</returns>
    private static string InClass(string member)
    {
        return $"using System;\nusing System.Collections.Generic;\nusing System.Linq;\n\nclass C\n{{\n{member}\n}}";
    }

    #endregion // Methods
}