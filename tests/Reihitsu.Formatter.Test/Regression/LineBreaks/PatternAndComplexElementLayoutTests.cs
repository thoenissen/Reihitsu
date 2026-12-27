using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests that a property pattern clause, a parenthesized pattern, and a complex element initializer that span several lines are
/// laid out like the other delimited lists: the first content on the line after the opening delimiter, one element per line, and
/// the closing delimiter on a line of its own (FMT-BREAK-022) — with one element, with none, nested, behind a combinator, in a
/// pattern a <c>case</c> label introduces, inside an assigned collection initializer, and behind a comment
/// </summary>
[TestClass]
public class PatternAndComplexElementLayoutTests : FormatterTestsBase
{
    #region Property pattern clauses

    /// <summary>
    /// Verifies that a wrapped property pattern clause with one subpattern puts its opening brace, the subpattern, and the
    /// closing brace on lines of their own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void WrappedPropertyPatternWithOneSubpatternGetsItsOwnLines()
    {
        const string body = """
                                    var a = o is P {
                                        X: 1 };
                            """;
        const string expectedBody = """
                                            var a = o is P
                                                      {
                                                          X: 1
                                                      };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that an empty property pattern clause written over two lines puts its opening brace on a line of its own and
    /// keeps its closing brace on the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void EmptyWrappedPropertyPatternPutsItsBraceOnItsOwnLine()
    {
        const string body = """
                                    var b = o is P {
                                    };
                            """;
        const string expectedBody = """
                                            var b = o is P
                                                      {
                                                      };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that an empty property pattern clause written over two lines behind an <c>or</c> puts its opening brace on a line
    /// of its own, and the combinator starts its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void EmptyWrappedPropertyPatternBehindACombinatorPutsItsBraceOnItsOwnLine()
    {
        const string body = """
                                    var c = o is { } or P {
                                    };
                            """;
        const string expectedBody = """
                                            var c = o is { }
                                                      or P
                                                      {
                                                      };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that an empty property pattern clause written over two lines in a pattern a <c>case</c> label introduces keeps
    /// its opening brace on the label's line, and its closing brace starts the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void EmptyWrappedPropertyPatternOfACaseLabelKeepsItsBraceOnTheLabelLine()
    {
        const string body = """
                                    switch (o)
                                    {
                                        case P {
                                        }:
                                            break;
                                    }
                            """;
        const string expectedBody = """
                                            switch (o)
                                            {
                                                case P {
                                                     }:
                                                    break;
                                            }
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    #endregion // Property pattern clauses

    #region Parenthesized patterns

    /// <summary>
    /// Verifies that a wrapped parenthesized pattern inside another one puts both opening parentheses, every pattern, and both
    /// closing parentheses on lines of their own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void NestedWrappedParenthesizedPatternsGetTheirOwnLines()
    {
        const string body = """
                                    var d = o is ((1 or
                                        2) or 3);
                            """;
        const string expectedBody = """
                                            var d = o is
                                                      (
                                                          (
                                                              1
                                                              or 2
                                                          )
                                                          or 3
                                                      );
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    #endregion // Parenthesized patterns

    #region Complex element initializers

    /// <summary>
    /// Verifies that a complex element initializer whose closing brace was written on the next line puts every element and the
    /// closing brace on lines of their own, with its opening brace starting its line inside the collection initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void ComplexElementWithItsClosingBraceOnTheNextLineGetsOneElementPerLine()
    {
        const string body = """
                                    var e = new Dictionary<int, int> { { 1, 2
                                    } };
                            """;
        const string expectedBody = """
                                            var e = new Dictionary<int, int>
                                                    {
                                                        {
                                                            1,
                                                            2
                                                        }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that a wrapped complex element initializer with one element puts the element and the closing brace on lines of
    /// their own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void WrappedComplexElementWithOneElementGetsItsOwnLines()
    {
        const string body = """
                                    var f = new List<int> { { 1
                                    } };
                            """;
        const string expectedBody = """
                                            var f = new List<int>
                                                    {
                                                        {
                                                            1
                                                        }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that a wrapped complex element initializer inside a collection initializer assigned to a member starts its line
    /// below the joined opening brace of the assigned initializer and gets one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    public void WrappedComplexElementInsideAnAssignedCollectionInitializerGetsOneElementPerLine()
    {
        const string body = """
                                    var g = new D { Pairs = { { 1,
                                        2 } } };
                            """;
        const string expectedBody = """
                                            var g = new D
                                                    {
                                                        Pairs = {
                                                                    {
                                                                        1,
                                                                        2
                                                                    }
                                                                }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    /// <summary>
    /// Verifies that a wrapped complex element initializer led by a <c>/** */</c> comment behind the outer opening brace
    /// starts its own line, gets one element per line, and leaves the comment behind the outer brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BREAK-022")]
    public void WrappedComplexElementBehindAnInlineCommentGetsOneElementPerLine()
    {
        const string body = """
                                    var h = new Dictionary<int, int> { /** d */ { 1,
                                        2 } };
                            """;
        const string expectedBody = """
                                            var h = new Dictionary<int, int>
                                                    { /** d */
                                                        {
                                                            1,
                                                            2
                                                        }
                                                    };
                                    """;

        AssertRuleResult(CreateFixture(body), CreateFixture(expectedBody));
    }

    #endregion // Complex element initializers

    #region Methods

    /// <summary>
    /// Places the statements into a method body that declares every name the statements use
    /// </summary>
    /// <param name="body">The statements, indented as statements of the method body</param>
    /// <returns>The fixture's text</returns>
    private static string CreateFixture(string body)
    {
        return $$"""
                 using System.Collections.Generic;

                 class P
                 {
                     public int X { get; set; }

                     public int Y { get; set; }
                 }

                 class D
                 {
                     public Dictionary<int, int> Pairs { get; } = new Dictionary<int, int>();
                 }

                 class C
                 {
                     void M(object o)
                     {
                 {{body}}
                     }
                 }
                 """;
    }

    #endregion // Methods
}