using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests for the facts whether the root of a node-level entry point lies inside the header of a <c>for</c> statement or a tuple, whose
/// line breaks are joined, whether it lies inside a list element, and whether it lies inside an interpolated string (FMT-PIPE-024)
/// </summary>
[TestClass]
public class ReihitsuFormatterNodeJoinedConstructTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a target that holds or lies inside a <c>for</c> header without a tuple is laid out as whole-document
    /// formatting lays it out there
    /// </summary>
    /// <param name="input">The statement, with the target between <c>«</c> and <c>»</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [Requirement("FMT-BREAK-099")]
    [DataRow("for (var i = 0; «i < 3\n                        && j»; i++)\n        {\n        }", "for (var i = 0; i < 3 && j; i++)\n        {\n        }", DisplayName = "Condition of a for header")]
    [DataRow("for (var i = Get«(a,\n                         b)»; i < 3; i++)\n        {\n        }", "for (var i = Get(a, b); i < 3; i++)\n        {\n        }", DisplayName = "Argument list in the initializer of a for header")]
    [DataRow("for (var «i = a.B(c)\n                      .D()\n                      .E()»; i; i++)\n        {\n        }", "for (var i = a.B(c).D().E(); i; i++)\n        {\n        }", DisplayName = "Declarator of a for header")]
    [DataRow("«for (var i = 0;\n             i < 3;\n             i++)\n        {\n        }»", "for (var i = 0; i < 3; i++)\n        {\n        }", DisplayName = "Statement with a for header")]
    [DataRow("«for (var i = Get(() => { return 1; }); i; i++)\n        {\n        }»", "for (var i = Get(() =>\n                         {\n                             return 1;\n                         });\n             i;\n             i++)\n        {\n        }", DisplayName = "Statement with a for header that holds a block")]
    [DataRow("for (var i = 0;\n             «a && b && Get(() => { return 1; })»;\n             i++)\n        {\n        }", "for (var i = 0;\n             a\n             && b\n             && Get(() =>\n                    {\n                        return 1;\n                    });\n             i++)\n        {\n        }", DisplayName = "Operator chain around a block in a for header")]
    [DataRow("for (var i = 0;\n             «a.B(1).C(() => { return 1; }).D()»;\n             i++)\n        {\n        }", "for (var i = 0;\n             a.B(1)\n              .C(() =>\n                 {\n                     return 1;\n                 })\n              .D();\n             i++)\n        {\n        }", DisplayName = "Method chain around a block in a for header")]
    [DataRow("for (var i = «new[] { a, b, new A { B = 1 } }»;\n             j;\n             i++)\n        {\n        }", "for (var i = new[]\n                     {\n                         a,\n                         b,\n                         new A\n                         {\n                             B = 1\n                         }\n                     };\n             j;\n             i++)\n        {\n        }", DisplayName = "Array initializer around an object initializer in a for header")]
    [DataRow("for (var i = 0;\n             v[Get(«a + b + Get(() => { return 1; })»)];\n             i++)\n        {\n        }", "for (var i = 0;\n             v[Get(a\n                   + b\n                   + Get(() =>\n                         {\n                             return 1;\n                         }))];\n             i++)\n        {\n        }", DisplayName = "Operator chain around a block in an argument in an index in a for header")]
    public async Task TargetOfAForHeaderIsLaidOutAsInTheWholeDocument(string input, string expected)
    {
        await AssertFormatsTarget(input, expected);
    }

    /// <summary>
    /// Verifies that a target that is, holds, or lies inside a tuple, also one in a <c>for</c> header, is laid out as
    /// whole-document formatting lays it out there
    /// </summary>
    /// <param name="input">The statement, with the target between <c>«</c> and <c>»</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-100")]
    [DataRow("var x = (Get«(a,\n                     b)», c);", "var x = (Get(a, b), c);", DisplayName = "Argument list in a tuple")]
    [DataRow("var x = (a, «b\n                        ? c\n                        : d»);", "var x = (a, b ? c : d);", DisplayName = "Conditional expression in a tuple")]
    [DataRow("var x = «(a,\n                 b)»;", "var x = (a, b);", DisplayName = "Tuple")]
    [DataRow("var «(a,\n             b)» = c;", "var (a, b) = c;", DisplayName = "Names behind var")]
    [DataRow("var x = (Get(a, «b\n                        + c»), d);", "var x = (Get(a, b + c), d);", DisplayName = "Argument in an argument list inside a tuple")]
    [DataRow("for (var i = («a && b && Get(() => { return 1; })»,\n                      d);\n             j;\n             i++)\n        {\n        }", "for (var i = (a\n                      && b\n                      && Get(() =>\n                             {\n                                 return 1;\n                             }),\n                      d);\n             j;\n             i++)\n        {\n        }", DisplayName = "Operator chain around a block in a tuple in a for header")]
    [DataRow("«var x = (a, // c\n                 b, d);»", "var x = (a, // c\n                 b,\n                 d);", DisplayName = "Statement with a tuple that holds a comment")]
    [DataRow("«(int A,\n         int B)» x = c;", "(int A, int B) x = c;", DisplayName = "Tuple type")]
    [DataRow("(«Func<int,\n              int>» A, int B) x = c;", "(Func<int, int> A, int B) x = c;", DisplayName = "Type argument list in a tuple type")]
    [DataRow("«var x = new List<(int A, // c\n                          int B, int D)>();»", "var x = new List<(int A, // c\n                          int B,\n                          int D)>();", DisplayName = "Statement with a tuple type that holds a comment")]
    public async Task TargetOfATupleIsLaidOutAsInTheWholeDocument(string input, string expected)
    {
        await AssertFormatsTarget(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a target behind a block, an initializer, or a switch expression inside the header or the tuple, and one in
    /// a construct that is neither, keeps its wrap, and an operator chain around a block is not stacked in a tuple outside a header or
    /// directly in an index or an array size
    /// </summary>
    /// <param name="input">The statement, with the target between <c>«</c> and <c>»</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [DataRow("for (var i = Get(() =>\n                         {\n                             return «a\n                                    + b»;\n                         });\n             i < 3;\n             i++)\n        {\n        }", "for (var i = Get(() =>\n                         {\n                             return a\n                                    + b;\n                         });\n             i < 3;\n             i++)\n        {\n        }", DisplayName = "Statement in the block of a lambda in a for header")]
    [DataRow("var x = (new A\n                 {\n                     B = «c\n                         + d»\n                 },\n                 e);", "var x = (new A\n                 {\n                     B = c\n                         + d\n                 },\n                 e);", DisplayName = "Member of an object initializer in a tuple")]
    [DataRow("var x = (a switch\n                 {\n                     _ => «c\n                          + d»\n                 },\n                 e);", "var x = (a switch\n                 {\n                     _ => c\n                          + d\n                 },\n                 e);", DisplayName = "Arm of a switch expression in a tuple")]
    [DataRow("foreach (var i in Get«(a,\n                              b)»)\n        {\n        }", "foreach (var i in Get(a,\n                              b))\n        {\n        }", DisplayName = "Header of a foreach statement")]
    [DataRow("var (a, b) = Get«(c,\n                         d)»;", "var (a, b) = Get(c,\n                         d);", DisplayName = "Behind the equals sign of a deconstruction")]
    [DataRow("var x = («a && b && Get(() => { return 1; })», c);", "var x = (a && b && Get(() =>\n                               {\n                                   return 1;\n                               }), c);", DisplayName = "Operator chain around a block in a tuple outside a for header")]
    [DataRow("for (var i = 0;\n             v[«a + b + Get(() => { return 1; })»];\n             i++)\n        {\n        }", "for (var i = 0;\n             v[a + b + Get(() =>\n                           {\n                               return 1;\n                           })];\n             i++)\n        {\n        }", DisplayName = "Operator chain around a block in an index in a for header")]
    [DataRow("for (var i = 0;\n             new int[«a + b + Get(() => { return 1; })»];\n             i++)\n        {\n        }", "for (var i = 0;\n             new int[a + b + Get(() =>\n                                 {\n                                     return 1;\n                                 })];\n             i++)\n        {\n        }", DisplayName = "Operator chain around a block in an array size in a for header")]
    public async Task TargetBehindBracesOrInAnotherConstructKeepsItsWrap(string input, string expected)
    {
        await AssertFormatsTarget(input, expected);
    }

    /// <summary>
    /// Verifies that a target formatted within a context gets the layout the construct around the context demands: in a <c>for</c> header and
    /// a tuple every line break in the target is joined, in a list element those the formatter joins there, and a construct that cannot stand on one line is stacked in a header
    /// alone
    /// </summary>
    /// <param name="input">The statement, with the context between <c>‹</c> and <c>›</c> and the target in it between <c>«</c> and <c>»</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [DataRow("for (‹a?«.B\n                    = Get(b,\n                          c)»›; i; i++)\n        {\n        }", "for (a?.B = Get(b, c); i; i++)\n        {\n        }", DisplayName = "Assignment in the initializer of a for header")]
    [DataRow("for (var i = 0; (‹a?«.B\n                             = b\n                               + c»›) > i; i++)\n        {\n        }", "for (var i = 0; (a?.B = b + c) > i; i++)\n        {\n        }", DisplayName = "Assignment in the condition of a for header")]
    [DataRow("for (var i = 0; i < c; ‹a?«.B\n                                   = Get(i,\n                                         c)»›)\n        {\n        }", "for (var i = 0; i < c; a?.B = Get(i, c))\n        {\n        }", DisplayName = "Assignment in the incrementor of a for header")]
    [DataRow("var x = (‹a?«.B\n                     = Get(b,\n                           c)»›, d);", "var x = (a?.B = Get(b, c), d);", DisplayName = "Assignment in a tuple")]
    [DataRow("for (var x = ‹(int a, «int b\n                               = 1\n                                 + 2»)› => a + b; i; i++)\n        {\n        }", "for (var x = (int a, int b = 1 + 2) => a + b; i; i++)\n        {\n        }", DisplayName = "Parameter in a for header")]
    [DataRow("var x = (Get(‹(int a, «int b\n                               = 1\n                                 + 2»)› => a + b), d);", "var x = (Get((int a, int b = 1 + 2) => a + b), d);", DisplayName = "Parameter in a tuple")]
    [DataRow("Get(‹a?«.B\n                 = (\n                     c)»›);", "Get(a?.B = (c));", DisplayName = "Assignment in an argument")]
    [DataRow("for (var i = 0; i < c; ‹a?«.B = d && e && Get(() => { return 1; })»›)\n        {\n        }", "for (var i = 0; i < c; a?.B = d\n                                      && e\n                                      && Get(() =>\n                                             {\n                                                 return 1;\n                                             }))\n        {\n        }", DisplayName = "Operator chain around a block in a for header")]
    [DataRow("var x = (‹a?«.B = d\n                          && e && Get(() => { return 1; })»›, f);", "var x = (a?.B = d && e && Get(() =>\n                                      {\n                                          return 1;\n                                      }), f);", DisplayName = "Operator chain around a block in a tuple outside a for header")]
    [DataRow("for (var i = 0; i < c; v[‹a?«.B = d\n                                          + e + Get(() => { return 1; })»›]++)\n        {\n        }", "for (var i = 0; i < c; v[a?.B = d + e + Get(() =>\n                                                    {\n                                                        return 1;\n                                                    })]++)\n        {\n        }", DisplayName = "Operator chain around a block in an index in a for header")]
    public async Task TargetInAContextIsLaidOutAsTheConstructAroundTheContextDemands(string input, string expected)
    {
        await AssertFormatsTarget(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a target in a context that stands in none of these constructs, or behind braces inside one, keeps its wrap
    /// </summary>
    /// <param name="input">The statement, with the context between <c>‹</c> and <c>›</c> and the target in it between <c>«</c> and <c>»</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [DataRow("‹a?«.B\n            = Get(1,\n                  c)»›;", "a?.B = Get(1,\n                   c);", DisplayName = "Statement")]
    [DataRow("var x = ‹(int a, «int b\n                          = 1\n                            + 2»)› => a + b;", "var x = (int a, int b = 1\n                                + 2) => a + b;", DisplayName = "Parameter of a lambda in a declaration")]
    [DataRow("foreach (var i in ‹a?«.B\n                              = Get(1,\n                                    c)»›)\n        {\n        }", "foreach (var i in a?.B = Get(1,\n                                     c))\n        {\n        }", DisplayName = "Header of a foreach statement")]
    [DataRow("for (var i = Get(() =>\n                         {\n                             ‹a?«.B\n                                 = Get(1,\n                                       c)»›;\n                         });\n             i;\n             i++)\n        {\n        }", "for (var i = Get(() =>\n                         {\n                             a?.B = Get(1,\n                                        c);\n                         });\n             i;\n             i++)\n        {\n        }", DisplayName = "Block of a lambda in a for header")]
    [DataRow("var x = (d switch\n                 {\n                     _ => ‹a?«.B\n                              = Get(1,\n                                    c)»›\n                 },\n                 e);", "var x = (d switch\n                 {\n                     _ => a?.B = Get(1,\n                                     c)\n                 },\n                 e);", DisplayName = "Arm of a switch expression in a tuple")]
    [DataRow("Get(‹a?«.B\n                 = Get(1,\n                       c)»›);", "Get(a?.B = Get(1,\n                       c));", DisplayName = "Argument list in an argument")]
    public async Task TargetInAContextOutsideTheseConstructsKeepsItsWrap(string input, string expected)
    {
        await AssertFormatsTarget(input, expected);
    }

    /// <summary>
    /// Verifies that a target inside a list element is joined as whole-document formatting joins it there, unless it stands
    /// between the delimiters of a construct inside the element: a construct whose delimiters stand behind the target, and the
    /// target itself, do not keep the line breaks in front of them
    /// </summary>
    /// <param name="input">The statement, with the target between <c>«</c> and <c>»</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-046")]
    [DataRow("Use(«o\n            switch {\n                _ => 1 }»);", "Use(o switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(«checked\n            ((int)o) switch {\n                _ => 1 }»);", "Use(checked((int)o) switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use((«a == 1 && checked\n                (b) == 2») switch\n            {\n                _ => 1\n            });", "Use((a == 1 && checked(b) == 2) switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use((«f ? checked\n                (a) : 2») switch\n            {\n                _ => 1\n            });", "Use((f ? checked(a) : 2) switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(«a\n            switch {\n                _ => 1 }» switch\n            {\n                _ => 1\n            });", "Use(a switch\n            {\n                _ => 1\n            } switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(«a switch\n            {\n                _ => 1\n            }\n            switch {\n                _ => 1 }»);", "Use(a switch\n            {\n                _ => 1\n            } switch\n            {\n                _ => 1\n            });")]
    [DataRow("Use(«new[]\n            { 1 }»);", "Use(new[] { 1 });")]
    [DataRow("Use(«new object[]\n            { Get(\n                a) }»);", "Use(new object[] { Get(a) });")]
    [DataRow("Use(«o is string\n                { Length: 1 }»);", "Use(o is string { Length: 1 });")]
    [DataRow("Use(from i in «new[]\n            { 1 }»\n            select i);", "Use(from i in new[] { 1 }\n            select i);")]
    public async Task TargetInFrontOfTheDelimitersInsideAListElementIsJoined(string input, string expected)
    {
        await AssertFormatsTarget(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a target between the delimiters of a construct inside a list element, in a query clause, or
    /// outside a list element keeps the line break in front of its own opening delimiter
    /// </summary>
    /// <param name="input">The statement, with the target between <c>«</c> and <c>»</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [DataRow("Use(1, new { A = «o\n            switch {\n                _ => 1 }» });", "Use(1, new { A = o\n            switch\n                         {\n                             _ => 1\n                         } });")]
    [DataRow("Use(a switch\n            {\n                _ => «b\n                    switch {\n                _ => 1 }»\n            });", "Use(a switch\n            {\n                _ => b\n                    switch\n                     {\n                         _ => 1\n                     }\n            });")]
    [DataRow("Use(from i in items\n            select «i\n                switch {\n                _ => 1 }»);", "Use(from i in items\n            select i\n                switch\n                   {\n                       _ => 1\n                   });")]
    [DataRow("var x = «a\n            switch {\n                _ => 1 }»;", "var x = a\n            switch\n                {\n                    _ => 1\n                };")]
    [DataRow("Use(new\n            {\n                A = «new[]\n                    { 1 }»\n            });", "Use(new\n            {\n                A = new[]\n                    { 1 }\n            });")]
    public async Task TargetBetweenTheDelimitersInsideAListElementKeepsItsWrap(string input, string expected)
    {
        await AssertFormatsTarget(input, expected);
    }

    /// <summary>
    /// Verifies that the clauses of a query stay as written when the target, or the context around it, lies inside an interpolated string
    /// at any depth, also behind the braces of a lambda's block, and when the target is the string
    /// </summary>
    /// <param name="input">The statement, with the target between <c>«</c> and <c>»</c> and, when there is one, the context between <c>‹</c> and <c>›</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [Requirement("FMT-BREAK-106")]
    [DataRow("var a = $\"{«(from x in xs where x > 0 select x).Any() && b &&\n            c»} items\";", "var a = $\"{(from x in xs where x > 0 select x).Any() && b\n                   && c} items\";", DisplayName = "Operator chain around the query")]
    [DataRow("var a = $\"{Get(«from x in xs where x > 0 select x»)}\";", "var a = $\"{Get(from x in xs where x > 0 select x)}\";", DisplayName = "Query")]
    [DataRow("var a = $\"{F(() => { return «(from x in xs where x > 0 select x).Any()  && b»; })}\";", "var a = $\"{F(() => { return (from x in xs where x > 0 select x).Any() && b; })}\";", DisplayName = "Query in the block of a lambda in the string")]
    [DataRow("var a = $\"{$\"{«(from x in xs where x > 0 select x).Any()  && b»}\"}\";", "var a = $\"{$\"{(from x in xs where x > 0 select x).Any() && b}\"}\";", DisplayName = "String in a string")]
    [DataRow("var a = $\"{(‹d?«.B  = from x in xs where x > 0 select x»›)}\";", "var a = $\"{(d?.B = from x in xs where x > 0 select x)}\";", DisplayName = "Assignment in a context")]
    [DataRow("var a = «$\"{(from x in xs where x > 0 select x).Any()  && b}\"»;", "var a = $\"{(from x in xs where x > 0 select x).Any() && b}\";", DisplayName = "The string itself")]
    public async Task TargetInsideAnInterpolatedStringKeepsTheClausesOfItsQuery(string input, string expected)
    {
        await AssertFormatsTarget(input, expected);
    }

    /// <summary>
    /// Verifies the other side: every clause of a query starts its own line when neither the target nor its context lies inside an
    /// interpolated string
    /// </summary>
    /// <param name="input">The statement, with the target between <c>«</c> and <c>»</c> and, when there is one, the context between <c>‹</c> and <c>›</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [Requirement("FMT-BREAK-104")]
    [DataRow("var a = «(from x in xs where x > 0 select x).Any() && b &&\n            c»;", "var a = (from x in xs\n                 where x > 0\n                 select x).Any() && b\n                && c;", DisplayName = "Operator chain around the query")]
    [DataRow("Get(«from x in xs where x > 0 select x», $\"{b}\");", "Get(from x in xs\n            where x > 0\n            select x, $\"{b}\");", DisplayName = "Query next to a string")]
    [DataRow("‹d?«.B = from x in xs where x > 0 select x»›;", "d?.B = from x in xs\n               where x > 0\n               select x;", DisplayName = "Assignment in a context")]
    public async Task TargetOutsideAnInterpolatedStringGetsOneClausePerLine(string input, string expected)
    {
        await AssertFormatsTarget(input, expected);
    }

    /// <summary>
    /// Verifies a target inside a tuple or the header of a <c>for</c> statement: its clauses start their own lines, while
    /// those of a query in a tuple in an interpolated string, or in a string in a tuple, join one line
    /// </summary>
    /// <param name="input">The statement, with the target between <c>«</c> and <c>»</c> and, when there is one, the context between <c>‹</c> and <c>›</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [Requirement("FMT-BREAK-104")]
    [DataRow("var a = («from x in xs where x > 0 select x», 1);", "var a = (from x in xs\n                 where x > 0\n                 select x, 1);", DisplayName = "Query in a tuple")]
    [DataRow("var a = $\"{(«from x in xs\n                     where x > 0 select x», 1)}\";", "var a = $\"{(from x in xs where x > 0 select x, 1)}\";", DisplayName = "Query in a tuple in a string")]
    [DataRow("var a = ($\"{«from x in xs\n                       where x > 0 select x»}\", 1);", "var a = ($\"{from x in xs where x > 0 select x}\", 1);", DisplayName = "Query in a string in a tuple")]
    [DataRow("for (var i = Get(«from x in xs where x > 0 select x»); i < 3; i++)\n        {\n        }", "for (var i = Get(from x in xs\n                         where x > 0\n                         select x); i < 3; i++)\n        {\n        }", DisplayName = "Query in a for header")]
    public async Task ClausesOfATargetInAJoinedConstructStartTheirLinesOutsideAStringOnly(string input, string expected)
    {
        await AssertFormatsTarget(input, expected);
    }

    /// <summary>
    /// Puts a statement into a method
    /// </summary>
    /// <param name="statement">The statement, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string InMethod(string statement)
    {
        return $"class C\n{{\n    void M()\n    {{\n        {statement}\n    }}\n}}";
    }

    /// <summary>
    /// Formats the marked target of a statement under LF and CRLF, within the marked context when there is one, and asserts the text of the document
    /// </summary>
    /// <param name="input">The statement, with the target between <c>«</c> and <c>»</c> and, when there is one, the context between <c>‹</c> and <c>›</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous operation</returns>
    private async Task AssertFormatsTarget(string input, string expected)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(InMethod(input), endOfLine);
            var contextStart = text.IndexOf('‹', StringComparison.Ordinal);
            var hasContext = contextStart >= 0;

            text = text.Replace("‹", string.Empty, StringComparison.Ordinal);

            var start = text.IndexOf('«', StringComparison.Ordinal);

            text = text.Replace("«", string.Empty, StringComparison.Ordinal);

            var span = TextSpan.FromBounds(start, text.IndexOf('»', StringComparison.Ordinal));

            text = text.Replace("»", string.Empty, StringComparison.Ordinal);

            var contextEnd = text.IndexOf('›', StringComparison.Ordinal);

            text = text.Replace("›", string.Empty, StringComparison.Ordinal);

            using (var workspace = new AdhocWorkspace())
            {
                var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(text));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var target = root.FindNode(span, getInnermostNodeForTie: hasContext);

                Assert.AreEqual(span, target.Span, "The marks must enclose one node.");

                var context = target;

                if (hasContext)
                {
                    var contextSpan = TextSpan.FromBounds(contextStart, contextEnd);

                    context = root.FindNode(contextSpan, getInnermostNodeForTie: true);

                    Assert.AreEqual(contextSpan, context.Span, "The marks must enclose one node.");
                    Assert.AreNotSame(target, context, "The context must hold the target.");
                }

                var result = hasContext
                                 ? await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                target,
                                                                                                context,
                                                                                                int.MaxValue,
                                                                                                cancellationToken: TestContext.CancellationToken)
                                 : await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     target,
                                                                                     int.MaxValue,
                                                                                     cancellationToken: TestContext.CancellationToken);
                var output = await result.Output.GetTextAsync(TestContext.CancellationToken);

                Assert.IsNull(result.Unsupported);
                Assert.AreEqual(NormalizeLineEndings(InMethod(expected), endOfLine),
                                output.ToString(),
                                $"Unexpected output under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    #endregion // Methods
}