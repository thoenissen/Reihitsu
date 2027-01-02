using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the gaps the line-break phase joins behind a keyword, <c>is</c>, <c>not</c>, a modifier, a cast, a
/// switch arm, a base list, a catch filter, a loop header, a lambda, or <c>with</c>: the line breaks and the blank lines of each
/// gap are removed, so the token behind the gap stands on the line of the token in front of it, while the gaps next to the same
/// tokens but outside the list keep their line breaks
/// </summary>
[TestClass]
public class ContinuationJoinTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The input of the specification example in which every gap of the list holds a line break
    /// </summary>
    private const string SpecExampleInput = """
                                            using System;
                                            using System.Collections.Generic;
                                            using System.Threading.Tasks;

                                            class B;

                                            public
                                            class D
                                            : B
                                            {
                                                private static
                                                readonly int _f = 1;

                                                public
                                                event Action E;

                                                public
                                                D()
                                                {
                                                }

                                                async Task<int> M(int x, object o, Task<int> t, int[] a, IAsyncEnumerable<int> s)
                                                {
                                                    var p = o is
                                                    not
                                                    null;
                                                    var r = o switch
                                                            {
                                                                int i
                                                    when i > 0
                                                    => 2,
                                                                _ => 0,
                                                            };

                                                    try
                                                    {
                                                    }
                                                    catch (Exception e)
                                                    when (e != null)
                                                    {
                                                    }

                                                    for (var i = 0;
                                                    i < 3;
                                                    i++)
                                                    {
                                                    }

                                                    foreach (var y in
                                                    a)
                                                    {
                                                    }

                                                    await
                                                    foreach (var z in s)
                                                    {
                                                    }

                                                    Func<int> u = () =>
                                                    a.Length;
                                                    var n = new
                                                    List<int>();
                                                    int[] m = new
                                                    [] { 1 };
                                                    var c = (long)
                                                    x;
                                                    var q = await
                                                    t;

                                                    if (x > 0)
                                                    {
                                                        throw
                                                        new Exception();
                                                    }

                                                    return
                                                    x;
                                                }

                                                IEnumerable<int> Y(int x)
                                                {
                                                    yield return
                                                    x;
                                                }
                                            }

                                            record R
                                            {
                                                void M(R r)
                                                {
                                                    var w = r
                                                    with
                                                    {
                                                    };
                                                }
                                            }
                                            """;

    /// <summary>
    /// The output of the specification example, in which every gap of the list is joined
    /// </summary>
    private const string SpecExampleExpected = """
                                               using System;
                                               using System.Collections.Generic;
                                               using System.Threading.Tasks;

                                               class B;

                                               public class D : B
                                               {
                                                   private static readonly int _f = 1;

                                                   public event Action E;

                                                   public D()
                                                   {
                                                   }

                                                   async Task<int> M(int x, object o, Task<int> t, int[] a, IAsyncEnumerable<int> s)
                                                   {
                                                       var p = o is not null;
                                                       var r = o switch
                                                               {
                                                                   int i when i > 0 => 2,
                                                                   _ => 0,
                                                               };

                                                       try
                                                       {
                                                       }
                                                       catch (Exception e) when (e != null)
                                                       {
                                                       }

                                                       for (var i = 0; i < 3; i++)
                                                       {
                                                       }

                                                       foreach (var y in a)
                                                       {
                                                       }

                                                       await foreach (var z in s)
                                                       {
                                                       }

                                                       Func<int> u = () => a.Length;
                                                       var n = new List<int>();
                                                       int[] m = new[] { 1 };
                                                       var c = (long)x;
                                                       var q = await t;

                                                       if (x > 0)
                                                       {
                                                           throw new Exception();
                                                       }

                                                       return x;
                                                   }

                                                   IEnumerable<int> Y(int x)
                                                   {
                                                       yield return x;
                                                   }
                                               }

                                               record R
                                               {
                                                   void M(R r)
                                                   {
                                                       var w = r with
                                                                 {
                                                                 };
                                                   }
                                               }
                                               """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: every gap of the list is joined in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void SpecExampleEveryGapIsJoined()
    {
        // Act & Assert
        AssertRuleResult(SpecExampleInput, SpecExampleExpected);
    }

    /// <summary>
    /// Verifies the specification example: a blank line between <c>return</c> and its value goes with the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void SpecExampleBlankLineInTheGapGoesWithTheJoin()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     return

                                         x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the <c>in</c> of a <c>foreach</c> statement joins the line of the loop variable, also
    /// behind a deconstruction and across a blank line, <c>stackalloc</c> joins what it allocates, and the line break between the
    /// loop variable's type and its name is joined as well, by the join of a declaration's type and its name
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [Requirement("FMT-BREAK-056")]
    public void SpecExampleInOfAForEachStatementAndStackallocJoin()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void M(int[] xs, (int, int)[] ps)
                                 {
                                     foreach (var x
                                         in xs)
                                     {
                                     }

                                     foreach (var (a, b)

                                         in ps)
                                     {
                                     }

                                     foreach (var
                                         y in xs)
                                     {
                                     }

                                     Span<int> s = stackalloc
                                         int[3];
                                     Span<int> t = stackalloc
                                         [] { 1 };
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(int[] xs, (int, int)[] ps)
                                    {
                                        foreach (var x in xs)
                                        {
                                        }

                                        foreach (var (a, b) in ps)
                                        {
                                        }

                                        foreach (var y in xs)
                                        {
                                        }

                                        Span<int> s = stackalloc int[3];
                                        Span<int> t = stackalloc [] { 1 };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the reported scenario: a <c>return</c> value written on the next line joins the <c>return</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void ReturnValueOnTheNextLineJoinsTheReturn()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M()
                                 {
                                     return
                                         2;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M()
                                    {
                                        return 2;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the opening parenthesis of a parenthesized pattern that spans several lines keeps its
    /// own line below the <c>is</c>, and its content is indented four columns right of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [Requirement("FMT-INDENT-026")]
    public void SpecExampleMultiLineParenthesizedPatternKeepsItsOpeningParenthesisBelowIs()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool M(object o)
                                 {
                                     return o is (
                                         int or long
                                     );
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    bool M(object o)
                                    {
                                        return o is
                                                 (
                                                     int or long
                                                 );
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the pattern exception: the opening brace of a multi-line property pattern without a type keeps
    /// its own line below the <c>is</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void MultiLinePropertyPatternKeepsItsOpeningBraceBelowIs()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool M(string s)
                                 {
                                     return s is
                                              {
                                                  Length: 2
                                              };
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example: the <c>=</c> of an anonymous-object member and of a <c>let</c> clause joins the name
    /// in front of it and the value behind it, and the query's clauses align under <c>from</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    public void SpecExampleEqualsOfAnAnonymousObjectMemberAndOfALetClauseJoinsBothSides()
    {
        // Arrange
        const string input = """
                             using System.Linq;

                             class C
                             {
                                 object M(int[] arr)
                                 {
                                     var w = new
                                             {
                                                 A
                                                     = 1,
                                                 B =
                                                     2
                                             };
                                     var q = from x in arr
                                             let y
                                                 = x
                                             let z =
                                                 y
                                             select z;

                                     return q;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Linq;

                                class C
                                {
                                    object M(int[] arr)
                                    {
                                        var w = new
                                                {
                                                    A = 1,
                                                    B = 2
                                                };
                                        var q = from x in arr
                                                let y = x
                                                let z = y
                                                select z;

                                        return q;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the gaps behind <c>return</c>, <c>throw</c>, <c>await</c>, and <c>const</c> one at a time: each statement written with a line break
    /// in its gap is joined
    /// </summary>
    /// <param name="statement">The statement with the line break in the gap</param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("        return\n            x;", "        return x;", DisplayName = "Return with an expression")]
    [DataRow("        var v = o ?? throw\n            new Exception();", "        var v = o ?? throw new Exception();", DisplayName = "Throw expression")]
    [DataRow("        var q = await\n            t;", "        var q = await t;", DisplayName = "Await expression")]
    [DataRow("        await\n            using var e = d;", "        await using var e = d;", DisplayName = "Await using declaration")]
    [DataRow("        const\n            int k = 1;", "        const int k = 1;", DisplayName = "Modifier of a local declaration")]
    [DataRow("        Use(await\n            t, 1);", "        Use(await t, 1);", DisplayName = "Await inside a list element")]
    public void GapBehindAReturnThrowAwaitOrConstIsJoined(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the gap behind the <c>new</c> of an object, an array, and an implicitly typed array creation and behind the <c>stackalloc</c> of
    /// an array and an implicitly typed array creation: each statement written with a line break in its gap is joined, the one with a blank
    /// line in the gap of a <c>stackalloc</c> as well
    /// </summary>
    /// <param name="statement">The statement with the line break in the gap</param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("        var n = new\n            List<int>();", "        var n = new List<int>();", DisplayName = "Object creation")]
    [DataRow("        var m = new\n            int[1];", "        var m = new int[1];", DisplayName = "Array creation")]
    [DataRow("        var k = new\n            [] { 1 };", "        var k = new[] { 1 };", DisplayName = "Implicitly typed array creation")]
    [DataRow("        Span<int> s = stackalloc\n            int[3];", "        Span<int> s = stackalloc int[3];", DisplayName = "Stackalloc array creation")]
    [DataRow("        Span<int> s = stackalloc\n            [] { 1 };", "        Span<int> s = stackalloc [] { 1 };", DisplayName = "Implicitly typed stackalloc array creation")]
    [DataRow("        Span<int> s = stackalloc\n\n            int[3];", "        Span<int> s = stackalloc int[3];", DisplayName = "Stackalloc array creation behind a blank line")]
    [DataRow("        Use(stackalloc\n            int[3], 1);", "        Use(stackalloc int[3], 1);", DisplayName = "Stackalloc inside a list element")]
    public void GapOfACreationIsJoined(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the gaps behind <c>is</c>, <c>not</c>, and a cast and the gap in front of <c>with</c> one at a time: each statement written
    /// with a line break in its gap is joined, and then takes the layout the same statement written on one line gets, such as the initializer
    /// behind <c>with</c> on its own line
    /// </summary>
    /// <param name="statement">The statement with the line break in the gap</param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("        var p = o is\n            1;", "        var p = o is 1;", DisplayName = "Is pattern with a constant pattern")]
    [DataRow("        var p = o is\n            string;", "        var p = o is string;", DisplayName = "Type test")]
    [DataRow("        var p = o is\n            string v;", "        var p = o is string v;", DisplayName = "Is pattern with a declaration pattern")]
    [DataRow("        var p = o is not\n            null;", "        var p = o is not null;", DisplayName = "Negated pattern")]
    [DataRow("        var c = (long)\n            x;", "        var c = (long)x;", DisplayName = "Cast")]
    [DataRow("        var w = r\n            with { };", "        var w = r with\n                  {\n                  };", DisplayName = "With expression")]
    [DataRow("        Use(o is\n            not null);", "        Use(o is not null);", DisplayName = "Is pattern inside a list element")]
    public void GapOfAPatternACastOrAWithIsJoined(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the gaps behind the arrow and the modifier of a lambda and behind the modifier of an anonymous method one at a time: each
    /// statement written with a line break in its gap is joined, and then takes the layout the same statement written on one line gets, such as
    /// the block of an anonymous method on lines of its own
    /// </summary>
    /// <param name="statement">The statement with the line break in the gap</param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("        Func<int> u = () =>\n            1;", "        Func<int> u = () => 1;", DisplayName = "Parenthesized lambda with an expression body")]
    [DataRow("        Func<int, int> f = y =>\n            y + 1;", "        Func<int, int> f = y => y + 1;", DisplayName = "Simple lambda with an expression body")]
    [DataRow("        Func<int, int> f = static\n            y => y;", "        Func<int, int> f = static y => y;", DisplayName = "Modifier of a lambda")]
    [DataRow("        Func<int, int> f = static\n            (int x) => x;", "        Func<int, int> f = static (int x) => x;", DisplayName = "Modifier of a parenthesized lambda")]
    [DataRow("        Func<int, int> f = static\n        (int x) => x;", "        Func<int, int> f = static (int x) => x;", DisplayName = "Modifier of a parenthesized lambda whose parenthesis starts in the statement's column")]
    [DataRow("        Func<int, Task<int>> f = async\n            (int x) => x;", "        Func<int, Task<int>> f = async (int x) => x;", DisplayName = "Async modifier of a parenthesized lambda")]
    [DataRow("        Func<int, int> f = o is null ? null : static\n        (int x) => x;", "        Func<int, int> f = o is null ? null : static (int x) => x;", DisplayName = "Modifier of a parenthesized lambda in a conditional branch")]
    [DataRow("        Func<int> g = static\n            delegate { return 1; };", "        Func<int> g = static delegate\n                             {\n                                 return 1;\n                             };", DisplayName = "Modifier of an anonymous method")]
    public void GapOfALambdaOrAnAnonymousMethodIsJoined(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the gaps of the list that need a statement of several lines: each is joined, and the statement keeps its block
    /// </summary>
    /// <param name="statement">The statement with the line break in the gap</param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("        await\n            using (d)\n        {\n        }", "        await using (d)\n        {\n        }", DisplayName = "Await using statement")]
    [DataRow("        foreach (var y in\n            a)\n        {\n        }", "        foreach (var y in a)\n        {\n        }", DisplayName = "Foreach expression")]
    [DataRow("        foreach (var y\n            in a)\n        {\n        }", "        foreach (var y in a)\n        {\n        }", DisplayName = "In of a foreach statement")]
    [DataRow("        foreach (var y\n\n            in a)\n        {\n        }", "        foreach (var y in a)\n        {\n        }", DisplayName = "In of a foreach statement behind a blank line")]
    [DataRow("        foreach (var (p, q)\n            in Pairs())\n        {\n        }", "        foreach (var (p, q) in Pairs())\n        {\n        }", DisplayName = "In of a foreach statement behind a deconstruction")]
    [DataRow("        foreach (int y\n            in\n            a)\n        {\n        }", "        foreach (int y in a)\n        {\n        }", DisplayName = "Both gaps of the in of a foreach statement")]
    [DataRow("        await foreach (var z\n            in Stream())\n        {\n        }", "        await foreach (var z in Stream())\n        {\n        }", DisplayName = "In of an await foreach statement")]
    [DataRow("        for (var i = 0;\n            i < 3;\n            i++)\n        {\n        }", "        for (var i = 0; i < 3; i++)\n        {\n        }", DisplayName = "For header")]
    [DataRow("        static\n            int L()\n        {\n            return 1;\n        }", "        static int L()\n        {\n            return 1;\n        }", DisplayName = "Modifier of a local function")]
    public void EachGapOfABlockStatementIsJoined(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the arm gaps one at a time: the <c>=&gt;</c> of an arm without a <c>when</c> clause, and the <c>when</c> of an arm,
    /// each joined onto the arm's line
    /// </summary>
    /// <param name="arm">The arm with the line break in the gap</param>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("                    1\n                        => 2,", DisplayName = "Arrow behind the pattern")]
    [DataRow("                    int i\n                        when i > 0 => 2,", DisplayName = "When behind the pattern")]
    [DataRow("                    int i when i > 0\n                        => 2,", DisplayName = "Arrow behind the when clause")]
    public void EachArmGapIsJoined(string arm)
    {
        var joined = arm.StartsWith("                    1") ? "                    1 => 2," : "                    int i when i > 0 => 2,";

        AssertRuleResult(WrapInMethod($"        var w = x switch\n                {{\n{arm}\n                    _ => 0,\n                }};"),
                         WrapInMethod($"        var w = x switch\n                {{\n{joined}\n                    _ => 0,\n                }};"));
    }

    /// <summary>
    /// Verifies the modifier gaps of declarations the specification example does not show: a method, a property's accessor, a
    /// conversion operator, a delegate, a nested type, and a parameter, each joined; the empty nested type then becomes a semicolon
    /// declaration, as it does when written on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void ModifierGapsOfOtherDeclarationsAreJoined()
    {
        // Arrange
        const string input = """
                             public
                             delegate void D();

                             static class C
                             {
                                 public static
                                 implicit operator int(N n)
                                 {
                                     return 1;
                                 }

                                 public
                                 static void M()
                                 {
                                 }

                                 static void E(this
                                               int x)
                                 {
                                 }

                                 public
                                 class N
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                public delegate void D();

                                static class C
                                {
                                    public static implicit operator int(N n)
                                    {
                                        return 1;
                                    }

                                    public static void M()
                                    {
                                    }

                                    static void E(this int x)
                                    {
                                    }

                                    public class N;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the join removes only the line breaks of the gap, and the requirements that lay the
    /// construct out on one line then decide its shape: the initializer behind <c>with</c> starts its own line, the block of the
    /// anonymous method spans several lines, and the empty type becomes a semicolon declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void SpecExampleJoinedConstructsAreLaidOutAsWhenWrittenOnOneLine()
    {
        // Arrange
        const string input = """
                             using System;

                             record R;

                             static class C
                             {
                                 public
                                 class N
                                 {
                                 }

                                 static void M(R r)
                                 {
                                     Func<int> g = static
                                         delegate { return 1; };
                                     var w = r
                                         with { };
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                record R;

                                static class C
                                {
                                    public class N;

                                    static void M(R r)
                                    {
                                        Func<int> g = static delegate
                                                             {
                                                                 return 1;
                                                             };
                                        var w = r with
                                                  {
                                                  };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the modifier gap of an accessor: the line break between <c>private</c> and <c>set</c> is removed, whatever layout
    /// the accessor list takes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void ModifierGapOfAnAccessorIsJoined()
    {
        const string input = """
                             class C
                             {
                                 public int P
                                 {
                                     get;
                                     private
                                     set;
                                 }
                             }
                             """;

        foreach (var endOfLine in _lineEndings)
        {
            var output = FormatWithPipeline(input, endOfLine);

            Assert.Contains("private set;",
                            output,
                            $"The accessor's modifier must be joined under {DescribeLineEnding(endOfLine)} line endings:{endOfLine}{output}");
        }

        AssertSecondPassIsStable(input);
    }

    /// <summary>
    /// Verifies the other side: a gap next to the same tokens but outside the list keeps its line break, under LF and CRLF —
    /// behind a switch arm's <c>=&gt;</c>, behind the <c>=&gt;</c> of a lambda with a block body, behind <c>with</c>, and behind the
    /// <c>new</c> of an anonymous object
    /// </summary>
    /// <param name="statement">The statement with the line break</param>
    /// <param name="front">The text in front of the line break that must stay at the end of its line</param>
    /// <param name="behind">The text behind the line break that must start the next line</param>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("        var w = x switch\n                {\n                    1 =>\n                        2,\n                    _ => 0,\n                };", "1 =>", "2,", DisplayName = "Behind the arrow of a switch arm")]
    [DataRow("        Action b = () =>\n        {\n        };", "() =>", "{", DisplayName = "Behind the arrow of a lambda with a block body")]
    [DataRow("        var v = r with\n                {\n                };", "r with", "{", DisplayName = "Behind with")]
    [DataRow("        var n = new\n                {\n                    A = 1\n                };", "new", "{", DisplayName = "Behind the new of an anonymous object")]
    public void GapsOutsideTheListKeepTheirLineBreak(string statement, string front, string behind)
    {
        AssertLineBreakIsKept(WrapInMethod(statement), front, behind);
    }

    /// <summary>
    /// Verifies that the join also applies in a node-level root: <see cref="ReihitsuFormatter.FormatNode"/> of a return statement
    /// joins its value onto the <c>return</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void JoinAppliesInANodeLevelRoot()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(WrapInMethod("        return\n            x;"), endOfLine),
                                                  cancellationToken: TestContext.CancellationToken);
            var statement = tree.GetRoot(TestContext.CancellationToken).DescendantNodes().OfType<ReturnStatementSyntax>().Single();

            var result = ReihitsuFormatter.FormatNode(statement, cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(result.Unsupported);
            Assert.AreEqual("return x;",
                            result.Output.ToString().Trim(),
                            $"The node-level root must be joined under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies the specification example: behind the <c>not</c> of a pattern a <c>case</c> label introduces, directly or behind
    /// a combinator, the brace of a multi-line property pattern without a type joins the <c>not</c>, because FMT-BREAK-022 leaves
    /// it on the line it is written on there, while behind <c>is not</c> the brace keeps its own line below the <c>not</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void SpecExampleBraceOfAPropertyPatternBehindNotInACaseLabelJoinsTheNot()
    {
        // Arrange
        const string input = """
                             class P
                             {
                                 public int A { get; set; }
                             }

                             class C
                             {
                                 bool M(object o)
                                 {
                                     switch (o)
                                     {
                                         case not
                                         {
                                         A: 1
                                         }:
                                             break;

                                         case 1 or not
                                         {
                                         A: 2
                                         }:
                                             break;
                                     }

                                     return o is not
                                     {
                                     A: 3
                                     };
                                 }
                             }
                             """;
        const string expected = """
                                class P
                                {
                                    public int A { get; set; }
                                }

                                class C
                                {
                                    bool M(object o)
                                    {
                                        switch (o)
                                        {
                                            case not {
                                                     A: 1
                                                 }:
                                                break;

                                            case 1
                                                 or not {
                                                     A: 2
                                                 }:
                                                break;
                                        }

                                        return o is not
                                                 {
                                                     A: 3
                                                 };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example's statement that the same input with each brace written behind its <c>not</c> gives
    /// the same output: one tree has one layout, wherever the author broke the line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void SpecExampleBraceWrittenBehindNotGivesTheSameOutput()
    {
        // Arrange
        const string input = """
                             class P
                             {
                                 public int A { get; set; }
                             }

                             class C
                             {
                                 bool M(object o)
                                 {
                                     switch (o)
                                     {
                                         case not {
                                         A: 1
                                         }:
                                             break;

                                         case 1 or not {
                                         A: 2
                                         }:
                                             break;
                                     }

                                     return o is not {
                                     A: 3
                                     };
                                 }
                             }
                             """;
        const string expected = """
                                class P
                                {
                                    public int A { get; set; }
                                }

                                class C
                                {
                                    bool M(object o)
                                    {
                                        switch (o)
                                        {
                                            case not {
                                                     A: 1
                                                 }:
                                                break;

                                            case 1
                                                 or not {
                                                     A: 2
                                                 }:
                                                break;
                                        }

                                        return o is not
                                                 {
                                                     A: 3
                                                 };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the case-label condition with the line break behind the <c>not</c>: the pattern behind the
    /// <c>is</c> of a <c>when</c> clause and a subpattern are not introduced by the <c>case</c> label, so the brace of their
    /// multi-line property pattern keeps its own line below the <c>not</c>, as when it is written behind the <c>not</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [Requirement("FMT-BREAK-022")]
    public void BraceBehindNotOfAPatternTheCaseLabelDoesNotIntroduceKeepsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class P
                             {
                                 public int A { get; set; }

                                 public P B { get; set; }
                             }

                             class C
                             {
                                 void M(object o)
                                 {
                                     switch (o)
                                     {
                                         case P p when p.B is not
                                         {
                                         A: 3
                                         }:
                                             break;

                                         case P { B: not
                                         {
                                         A: 4
                                         } }:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class P
                                {
                                    public int A { get; set; }

                                    public P B { get; set; }
                                }

                                class C
                                {
                                    void M(object o)
                                    {
                                        switch (o)
                                        {
                                            case P p when p.B is not
                                                              {
                                                                  A: 3
                                                              }:
                                                break;

                                            case P {
                                                     B: not
                                                     {
                                                         A: 4
                                                     }
                                                 }:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Wraps statements in an async method of a class, with the parameters the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System;\nusing System.Collections.Generic;\nusing System.Threading.Tasks;\n\nclass C\n{{\n    async Task<int> M(int x, object o, Task<int> t, int[] a, IAsyncDisposable d, R r)\n    {{\n{statements}\n    }}\n}}\n\nrecord R;";
    }

    #endregion // Methods
}