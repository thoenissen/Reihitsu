using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a list whose only line break split a member access inside one of its elements: once the line-break
/// phase joins the member access, the list is laid out on the lines its elements have (FMT-BREAK-061), and a bracketed argument
/// list that holds an index is joined in the same pass (FMT-BREAK-014)
/// </summary>
[TestClass]
public class MemberAccessInsideListElementTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Wraps the given statements in a method body. Every line that does not start with a directive is indented to the
    /// statement column of the method body
    /// </summary>
    /// <param name="statements">The statements, starting at column zero</param>
    /// <returns>The source text</returns>
    private static string InMethod(string statements)
    {
        var lines = statements.Replace("\r\n", "\n")
                              .Split('\n')
                              .Select(line => line.Length == 0 || line.StartsWith('#') ? line : "        " + line);

        return $$"""
                 using System;
                 using System.Collections.Generic;
                 using System.Linq;

                 class E
                 {
                     public int B;
                     public E F;
                     public int[] L;

                     public E G()
                     {
                         return this;
                     }

                     public int H()
                     {
                         return 0;
                     }

                     public int this[int a, int b]
                     {
                         get => a;

                         set
                         {
                         }
                     }
                 }

                 class C
                 {
                     int x;

                     void M(int a, int b)
                     {
                     }

                     void M(int[] a, int b)
                     {
                     }

                     void M(string a, int b)
                     {
                     }

                     void M(Func<E, int> a, int b)
                     {
                     }

                     void M(IEnumerable<int> a, int b)
                     {
                     }

                     int Id(int a)
                     {
                         return a;
                     }

                     int Two(int a, int b)
                     {
                         return a;
                     }

                     void N(E e, int y, bool c, int[] arr, List<E> s)
                     {
                 {{string.Join("\n", lines)}}
                     }
                 }
                 """;
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: a member access split inside one argument, also inside a nested call, a lambda, or a
    /// conditional expression, leaves its list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void SpecExampleMemberAccessJoinedInsideOneArgumentLeavesListOnOneLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class E
                             {
                                 public int B;
                             }

                             class C
                             {
                                 int x;

                                 public C(int a, int b)
                                 {
                                 }

                                 void M(int a, int b)
                                 {
                                 }

                                 void M(Func<E, int> a, int b)
                                 {
                                 }

                                 int Id(int a)
                                 {
                                     return a;
                                 }

                                 void N(E e, int y, bool c)
                                 {
                                     M(e.
                                         B, y);
                                     M(e
                                         .B, y);
                                     M(e
                                         ?.B ?? 0, y);
                                     M(e?
                                         .B ?? 0, y);
                                     M(x = e.
                                         B, y);
                                     M(Id(e.
                                         B), y);
                                     M(z => z.
                                         B, y);
                                     M(c ? e.
                                         B : 0, y);
                                     var n = new C(e
                                         .B, y);
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class E
                                {
                                    public int B;
                                }

                                class C
                                {
                                    int x;

                                    public C(int a, int b)
                                    {
                                    }

                                    void M(int a, int b)
                                    {
                                    }

                                    void M(Func<E, int> a, int b)
                                    {
                                    }

                                    int Id(int a)
                                    {
                                        return a;
                                    }

                                    void N(E e, int y, bool c)
                                    {
                                        M(e.B, y);
                                        M(e.B, y);
                                        M(e?.B ?? 0, y);
                                        M(e?.B ?? 0, y);
                                        M(x = e.B, y);
                                        M(Id(e.B), y);
                                        M(z => z.B, y);
                                        M(c ? e.B : 0, y);

                                        var n = new C(e.B, y);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a parameter list and an attribute argument list whose only line break split a member
    /// access are judged alike and stay on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void SpecExampleParameterListAndAttributeArgumentListAreJudgedAlike()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A(int a, int b)
                                 {
                                 }
                             }

                             class K
                             {
                                 public const int V = 1;
                             }

                             class C
                             {
                                 [A(K.
                                     V, 1)]
                                 void P(int a = K
                                     .V, int b = 0)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A(int a, int b)
                                    {
                                    }
                                }

                                class K
                                {
                                    public const int V = 1;
                                }

                                class C
                                {
                                    [A(K.V, 1)]
                                    void P(int a = K.V, int b = 0)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a line break between two arguments, a chain that stays wrapped at a later link the
    /// author wrapped, a chain whose later call the chain layout puts on its own line, a comment in front of the first link, and
    /// a collection expression wrapped inside an element keep the list one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void SpecExampleRemainingLineBreakKeepsListOneArgumentPerLine()
    {
        // Arrange
        const string input = """
                             class E
                             {
                                 public int B;

                                 public E F;

                                 public E G()
                                 {
                                     return this;
                                 }

                                 public int H()
                                 {
                                     return 0;
                                 }
                             }

                             class C
                             {
                                 void M(int a, int b)
                                 {
                                 }

                                 void M(int[] a, int b)
                                 {
                                 }

                                 void N(E e, int y)
                                 {
                                     M(e.
                                         B,
                                         y);
                                     M(e.F
                                         .B, y);
                                     M(e
                                         .G().H(), y);
                                     M(e // c
                                         .B, y);
                                     M([e.
                                         B, y], y);
                                 }
                             }
                             """;
        const string expected = """
                                class E
                                {
                                    public int B;
                                    public E F;

                                    public E G()
                                    {
                                        return this;
                                    }

                                    public int H()
                                    {
                                        return 0;
                                    }
                                }

                                class C
                                {
                                    void M(int a, int b)
                                    {
                                    }

                                    void M(int[] a, int b)
                                    {
                                    }

                                    void N(E e, int y)
                                    {
                                        M(e.B,
                                          y);
                                        M(e.F
                                           .B,
                                          y);
                                        M(e.G()
                                           .H(),
                                          y);
                                        M(e // c
                                          .B,
                                          y);
                                        M([
                                              e.B,
                                              y
                                          ],
                                          y);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change example of the index lists: for an element access, a conditional element access, and an implicit
    /// element access in an initializer, a list whose elements are only split by a member access and a line break between them
    /// is joined onto one line in the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-BREAK-061")]
    public void ChangeExampleIndexListsAreJoinedInOnePass()
    {
        // Arrange
        const string input = """
                             class E
                             {
                                 public int B;

                                 public int this[int a, int b]
                                 {
                                     get
                                     {
                                         return a;
                                     }

                                     set
                                     {
                                     }
                                 }
                             }

                             class C
                             {
                                 void N(E e, int y)
                                 {
                                     var j = e[e.
                                         B,
                                         y];
                                     var k = e?[e.
                                         B,
                                         y];
                                     var l = e[e
                                         .B,
                                         y];
                                     var m = e?[e?
                                         .B ?? 0,
                                         y];
                                     var n = new E { [e.
                                         B,
                                         y] = 1 };
                                 }
                             }
                             """;
        const string expected = """
                                class E
                                {
                                    public int B;

                                    public int this[int a, int b]
                                    {
                                        get => a;

                                        set
                                        {
                                        }
                                    }
                                }

                                class C
                                {
                                    void N(E e, int y)
                                    {
                                        var j = e[e.B, y];
                                        var k = e?[e.B, y];
                                        var l = e[e.B, y];
                                        var m = e?[e?.B ?? 0, y];
                                        var n = new E
                                                {
                                                    [e.B, y] = 1
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the index list of an element access whose first element is split inside the operator of a chain's first
    /// link, next to a line break between the elements, is joined onto one line in the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-BREAK-061")]
    public void ElementAccessSplitInsideLinkOperatorIsJoinedInOnePass()
    {
        var input = InMethod("""
                             var j = e[e?
                                 .B ?? 0,
                                 y];
                             """);
        var expected = InMethod("var j = e[e?.B ?? 0, y];");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the index list of a conditional element access whose first element is split in front of a chain's first
    /// link, next to a line break between the elements, is joined onto one line in the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-BREAK-061")]
    public void ConditionalElementAccessSplitInFrontOfFirstLinkIsJoinedInOnePass()
    {
        var input = InMethod("""
                             var k = e?[e
                                 .B,
                                 y];
                             """);
        var expected = InMethod("var k = e?[e.B, y];");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the index list of an implicit element access in an initializer whose first element is split in front of a
    /// chain's first link, next to a line break between the elements, is joined onto one line in the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-BREAK-061")]
    public void ImplicitElementAccessSplitInFrontOfFirstLinkIsJoinedInOnePass()
    {
        var input = InMethod("""
                             var l = new E { [e
                                 .B,
                                 y] = 1 };
                             """);
        var expected = InMethod("""
                                var l = new E
                                        {
                                            [e.B, y] = 1
                                        };
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the index list of an implicit element access in an initializer whose first element is split inside the
    /// operator of a chain's first link, next to a line break between the elements, is joined onto one line in the first pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-BREAK-061")]
    public void ImplicitElementAccessSplitInsideLinkOperatorIsJoinedInOnePass()
    {
        var input = InMethod("""
                             var m = new E { [e?
                                 .B ?? 0,
                                 y] = 1 };
                             """);
        var expected = InMethod("""
                                var m = new E
                                        {
                                            [e?.B ?? 0, y] = 1
                                        };
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an index list whose only line break split a member access inside an element is joined onto one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void IndexListSplitOnlyInsideMemberAccessIsJoined()
    {
        var input = InMethod("""
                             var n = e[e.
                                 B, y];
                             """);
        var expected = InMethod("var n = e[e.B, y];");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment ending the line between two elements of an index list keeps the list apart, while the
    /// member access inside the first element is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void BlockCommentEndingTheLineBetweenIndexElementsKeepsTheListApart()
    {
        var input = InMethod("""
                             var o = e[e.
                                 B, /* c */
                                 y];
                             """);
        var expected = InMethod("""
                                var o = e[e.B, /* c */
                                          y];
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an end-of-line comment between two elements of an index list keeps the list apart, while the member access
    /// inside the first element is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void EndOfLineCommentBetweenIndexElementsKeepsTheListApart()
    {
        var input = InMethod("""
                             var p = e[e.
                                 B, // c
                                 y];
                             """);
        var expected = InMethod("""
                                var p = e[e.B, // c
                                          y];
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a pragma directive between two elements of an index list keeps the list apart, while the member access
    /// inside the first element is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void PragmaDirectiveBetweenIndexElementsKeepsTheListApart()
    {
        var input = InMethod("""
                             var q = e[e.
                                 B,
                             #pragma warning disable CS0168
                                 y];
                             """);
        var expected = InMethod("""
                                var q = e[e.B,
                                #pragma warning disable CS0168
                                          y];
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment on the line of the comma between two index elements does not keep the list apart once the
    /// member access inside the first element is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void BlockCommentOnTheCommaLineOfAnIndexListLeavesItOnOneLine()
    {
        var input = InMethod("""
                             var r = e[e.
                                 B, /* c */ y];
                             """);
        var expected = InMethod("var r = e[e.B, /* c */ y];");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the remaining input of the reported case: an assignment wrapped behind its operator whose value is wrapped in
    /// front of a chain's first link leaves its list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void AssignmentWithValueWrappedInFrontOfFirstLinkLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(x =
                                 e
                                 .B, y);
                             """);
        var expected = InMethod("M(x = e.B, y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member binding split behind its dot inside one argument leaves its list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void MemberBindingSplitBehindDotLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(e?.
                                 B ?? 0, y);
                             """);
        var expected = InMethod("M(e?.B ?? 0, y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a null-forgiving link wrapped in front of its operator and inside its operator leaves its list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void NullForgivingLinkWrappedAtItsOperatorLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(e
                                 !.B, y);
                             M(e!
                                 .B, y);
                             """);
        var expected = InMethod("""
                                M(e!.B, y);
                                M(e!.B, y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line in the gap behind the dot or in front of the first link counts for nothing, so the list stays on
    /// one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void BlankLineInTheJoinedGapLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(e.

                                 B, y);
                             M(e

                                 .B, y);
                             """);
        var expected = InMethod("""
                                M(e.B, y);
                                M(e.B, y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a chain of member accesses wrapped only in front of its first link leaves its list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void ChainOfMemberAccessesWrappedInFrontOfFirstLinkLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(e
                                 .F.B, y);
                             """);
        var expected = InMethod("M(e.F.B, y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a chain with one call wrapped only in front of its first link stays on one line, so its list does too
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void ChainWithOneCallWrappedInFrontOfFirstLinkLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(e
                                 .F.H(), y);
                             """);
        var expected = InMethod("M(e.F.H(), y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a chain with two calls split only behind its first dot is not wrapped, so its list stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void ChainSplitBehindFirstDotLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(e.
                                 F.G().H(), y);
                             """);
        var expected = InMethod("M(e.F.G().H(), y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the chain-layout boundary: a chain with two calls wrapped in front of its first link stays
    /// wrapped, the chain layout puts the later call on its own line, and the list is one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void ChainWhoseLaterCallTheLayoutWrapsKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(e
                                 .F.G().H(), y);
                             """);
        var expected = InMethod("""
                                M(e.F.G()
                                     .H(),
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a later link the author wrapped keeps its line while the first link is joined, so the list is
    /// one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void LaterLinkTheAuthorWrappedKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(e
                                 .F
                                 .B, y);
                             """);
        var expected = InMethod("""
                                M(e.F
                                   .B,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a later link split inside its operator keeps its line, so the list is one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void LaterLinkSplitInsideItsOperatorKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(e.F?
                                 .B ?? 0, y);
                             """);
        var expected = InMethod("""
                                M(e.F
                                   ?.B ?? 0,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member access split in both arguments of one list leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void MemberAccessSplitInBothArgumentsLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(e.
                                 B, e
                                 .B);
                             """);
        var expected = InMethod("M(e.B, e.B);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member access split in a named argument leaves its list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void MemberAccessSplitInNamedArgumentLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(a: e.
                                 B, b: y);
                             """);
        var expected = InMethod("M(a: e.B, b: y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member access split inside an interpolation hole of an argument leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void MemberAccessSplitInInterpolationHoleLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M($"{e.
                                 B}", y);
                             """);
        var expected = InMethod("""M($"{e.B}", y);""");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member access split inside the index of an element access in an argument leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void MemberAccessSplitInsideElementAccessIndexLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(arr[e.
                                 B], y);
                             """);
        var expected = InMethod("M(arr[e.B], y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member access split inside parentheses in an argument leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void MemberAccessSplitInsideParenthesesLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M((e.
                                 B), y);
                             """);
        var expected = InMethod("M((e.B), y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member access split inside an array initializer written on one line leaves the list on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void MemberAccessSplitInsideOneLineArrayInitializerLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(new[] { e.
                                 B }, y);
                             """);
        var expected = InMethod("M(new[] { e.B }, y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: an array initializer with a line break between its elements spans several lines, so the list is
    /// one argument per line, while the member access inside it is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void ArrayInitializerSpanningLinesKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(new[] { e.
                                 B,
                                 y }, y);
                             """);
        var expected = InMethod("""
                                M(new[]
                                  {
                                      e.B,
                                      y
                                  },
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member access split in the select clause, the from clause, or the where clause of a query expression in an
    /// argument is joined on the line of its clause, while the clauses keep the list on several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    [Requirement("FMT-BREAK-104")]
    public void MemberAccessSplitInQueryClauseIsJoinedOnTheLineOfItsClause()
    {
        var input = InMethod("""
                             M(from a in s select a.
                                 B, y);
                             M(from a in e.
                                 L select a, y);
                             M(from a in s where a.
                                 B > 0 select a.B, y);
                             """);
        var expected = InMethod("""
                                M(from a in s
                                  select a.B,
                                  y);
                                M(from a in e.L
                                  select a,
                                  y);
                                M(from a in s
                                  where a.B > 0
                                  select a.B,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member access split inside a nested call whose closing parenthesis starts a line leaves both lists on one
    /// line once both joins are made
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    [Requirement("FMT-BREAK-059")]
    public void MemberAccessAndClosingParenthesisJoinedInNestedCallLeaveListOnOneLine()
    {
        var input = InMethod("""
                             M(Id(e.
                                 B
                                 ), y);
                             """);
        var expected = InMethod("M(Id(e.B), y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member access split inside a nested list of two arguments leaves both the nested and the outer list on
    /// one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void MemberAccessSplitInsideNestedListOfTwoArgumentsLeavesBothListsOnOneLine()
    {
        var input = InMethod("""
                             M(Two(e.
                                 B, y), y);
                             """);
        var expected = InMethod("M(Two(e.B, y), y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a switch expression between the argument and the member access lays out its own lines, so the
    /// list is one argument per line although the member access is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void SwitchExpressionAroundMemberAccessKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(c switch { true => e.
                                 B, _ => 0 }, y);
                             """);
        var expected = InMethod("""
                                M(c switch
                                  {
                                      true => e.B,
                                      _ => 0
                                  },
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a comma that starts a line separates the two elements, so the list is one argument per line while
    /// the member access is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void CommaStartingALineKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(e.
                                 B
                                 , y);
                             """);
        var expected = InMethod("""
                                M(e.B,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment in front of the second argument on the comma's line does not keep the list apart once the
    /// member access is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void BlockCommentInFrontOfSecondArgumentLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(e.
                                 B, /* c */ y);
                             """);
        var expected = InMethod("M(e.B, /* c */ y);");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind the statement does not keep the list apart once the member access is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void EndOfLineCommentBehindStatementLeavesListOnOneLine()
    {
        var input = InMethod("""
                             M(e.
                                 B, y); // c
                             """);
        var expected = InMethod("M(e.B, y); // c");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: an end-of-line comment behind the comma ends the line between the two arguments, so the list is
    /// one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void EndOfLineCommentBehindCommaKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(e.
                                 B, // c
                                 y);
                             """);
        var expected = InMethod("""
                                M(e.B, // c
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a block comment on the line of the first link keeps that link on its line, so the list is one
    /// argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void BlockCommentOnTheFirstLinkLineKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(e
                                 /* c */ .B, y);
                             """);
        var expected = InMethod("""
                                M(e
                                  /* c */ .B,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a block comment ending the root's line keeps the first link on its own line, so the list is one
    /// argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void BlockCommentEndingTheRootLineKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(e /* c */
                                 .B, y);
                             """);
        var expected = InMethod("""
                                M(e /* c */
                                  .B,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a multi-line documentation comment ending the root's line keeps the first link on its own line,
    /// so the list is one argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void DocumentationBlockCommentEndingTheRootLineKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(e /** c */
                                 .B, y);
                             """);
        var expected = InMethod("""
                                M(e /** c */
                                  .B,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a pragma directive in front of the first link keeps that link on its own line, so the list is one
    /// argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void PragmaDirectiveInFrontOfFirstLinkKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(e
                             #pragma warning disable CS0168
                                 .B, y);
                             """);
        var expected = InMethod("""
                                M(e
                                #pragma warning disable CS0168
                                  .B,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: disabled text in front of the first link keeps that link on its own line, so the list is one
    /// argument per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void DisabledTextInFrontOfFirstLinkKeepsListOneArgumentPerLine()
    {
        var input = InMethod("""
                             M(e
                             #if FALSE
                                 disabled
                             #endif
                                 .B, y);
                             """);
        var expected = InMethod("""
                                M(e
                                #if FALSE
                                    disabled
                                #endif
                                  .B,
                                  y);
                                """);

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the argument list of a <c>base</c> constructor initializer whose only line break split a member access stays
    /// on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void BaseConstructorInitializerWithSplitMemberAccessIsOneLine()
    {
        // Arrange
        const string input = """
                             class E
                             {
                                 public int B;
                             }

                             class Base
                             {
                                 public Base(int a, int b)
                                 {
                                 }
                             }

                             class D : Base
                             {
                                 public D(E e, int y)
                                     : base(e.
                                         B, y)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class E
                                {
                                    public int B;
                                }

                                class Base
                                {
                                    public Base(int a, int b)
                                    {
                                    }
                                }

                                class D : Base
                                {
                                    public D(E e, int y)
                                        : base(e.B, y)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the argument list of a <c>this</c> constructor initializer whose only line break stood in front of a chain's
    /// first link stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void ThisConstructorInitializerWithWrappedFirstLinkIsOneLine()
    {
        // Arrange
        const string input = """
                             class E
                             {
                                 public int B;
                             }

                             class D
                             {
                                 public D(int a, int b)
                                 {
                                 }

                                 public D(E e)
                                     : this(e
                                         .B, 1)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class E
                                {
                                    public int B;
                                }

                                class D
                                {
                                    public D(int a, int b)
                                    {
                                    }

                                    public D(E e)
                                        : this(e.B, 1)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the argument list of a primary constructor's base type whose only line break split a member access stays on
    /// one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void PrimaryConstructorBaseTypeWithSplitMemberAccessIsOneLine()
    {
        // Arrange
        const string input = """
                             class E
                             {
                                 public int B;
                             }

                             class Base
                             {
                                 public Base(int a, int b)
                                 {
                                 }
                             }

                             class D(E e) : Base(e.
                                 B, 1);
                             """;
        const string expected = """
                                class E
                                {
                                    public int B;
                                }

                                class Base
                                {
                                    public Base(int a, int b)
                                    {
                                    }
                                }

                                class D(E e) : Base(e.B, 1);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the argument list of an implicit object creation whose only line break split a member access stays on one
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void ImplicitObjectCreationWithSplitMemberAccessIsOneLine()
    {
        // Arrange
        const string input = """
                             class E
                             {
                                 public int B;
                             }

                             class D
                             {
                                 public D(int a, int b)
                                 {
                                 }

                                 void N(E e, int y)
                                 {
                                     D d = new(e.
                                         B, y);
                                 }
                             }
                             """;
        const string expected = """
                                class E
                                {
                                    public int B;
                                }

                                class D
                                {
                                    public D(int a, int b)
                                    {
                                    }

                                    void N(E e, int y)
                                    {
                                        D d = new(e.B, y);
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the parameter lists of a constructor, a local function, and a parenthesized lambda whose only line break
    /// stood in front of a chain's first link in a default value stay on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void ConstructorLocalFunctionAndLambdaParameterListsWithWrappedDefaultValueAreOneLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class K
                             {
                                 public const int V = 1;
                             }

                             class D
                             {
                                 public D(int a = K
                                     .V, string b = "")
                                 {
                                 }

                                 void Q()
                                 {
                                     void L(int a = K
                                         .V, int b = 0)
                                     {
                                     }

                                     Func<int, int, int> f = (int a = K
                                         .V, int b = 0) => a;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class K
                                {
                                    public const int V = 1;
                                }

                                class D
                                {
                                    public D(int a = K.V, string b = "")
                                    {
                                    }

                                    void Q()
                                    {
                                        void L(int a = K.V, int b = 0)
                                        {
                                        }

                                        Func<int, int, int> f = (int a = K.V, int b = 0) => a;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the primary constructor parameter lists of a record, a struct, and a class, and the parameter list of a
    /// delegate, whose only line break stood in front of a chain's first link in a default value stay on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void PrimaryConstructorAndDelegateParameterListsWithWrappedDefaultValueAreOneLine()
    {
        // Arrange
        const string input = """
                             class K
                             {
                                 public const int V = 1;
                             }

                             record R(int a = K
                                 .V, int b = 0);

                             struct S(int a = K
                                 .V, int b = 0);

                             class P(int a = K
                                 .V, int b = 0);

                             delegate void Dl(int a = K
                                 .V, int b = 0);
                             """;
        const string expected = """
                                class K
                                {
                                    public const int V = 1;
                                }

                                record R(int a = K.V, int b = 0);

                                struct S(int a = K.V, int b = 0);

                                class P(int a = K.V, int b = 0);

                                delegate void Dl(int a = K.V, int b = 0);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that attribute argument lists whose only line break split a member access in a positional argument stay on one
    /// line, next to a named argument and next to a property assignment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void AttributeArgumentListWithSplitMemberAccessNextToNamedArgumentIsOneLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A(int a, int b = 0)
                                 {
                                 }

                                 public int P { get; set; }
                             }

                             class K
                             {
                                 public const int V = 1;
                             }

                             class D
                             {
                                 [A(K.
                                     V, b: 1)]
                                 void P1()
                                 {
                                 }

                                 [A(K.
                                     V, P = 1)]
                                 void P2()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A(int a, int b = 0)
                                    {
                                    }

                                    public int P { get; set; }
                                }

                                class K
                                {
                                    public const int V = 1;
                                }

                                class D
                                {
                                    [A(K.V, b: 1)]
                                    void P1()
                                    {
                                    }

                                    [A(K.V, P = 1)]
                                    void P2()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side for a parameter list and an attribute argument list: a line break between two elements keeps the
    /// list one element per line while the member access is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void LineBreakBetweenParametersOrAttributeArgumentsKeepsOneElementPerLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A(int a, int b)
                                 {
                                 }
                             }

                             class K
                             {
                                 public const int V = 1;
                             }

                             class D
                             {
                                 [A(K.
                                     V,
                                     1)]
                                 void P(int a = K
                                     .V,
                                     int b = 0)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A(int a, int b)
                                    {
                                    }
                                }

                                class K
                                {
                                    public const int V = 1;
                                }

                                class D
                                {
                                    [A(K.V,
                                       1)]
                                    void P(int a = K.V,
                                           int b = 0)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the indexer example of FMT-BREAK-061: a comment keeps FMT-BREAK-058 from joining an indexer's parameter list,
    /// and once the member access in a default value is joined, the parameters stay on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void SpecExampleIndexerParameterListThatACommentKeepsFromBeingJoinedIsOneLine()
    {
        // Arrange
        const string input = """
                             class K
                             {
                                 public const int V = 1;
                             }

                             class C
                             {
                                 int this[int a = K
                                     .V, /* c */ int b = 0] => a;
                             }
                             """;
        const string expected = """
                                class K
                                {
                                    public const int V = 1;
                                }

                                class C
                                {
                                    int this[int a = K.V, /* c */ int b = 0] => a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the indexer example of FMT-BREAK-061: when a line break stays between the parameters of an
    /// indexer's parameter list that a comment keeps from being joined, the member access in a default value is joined and the
    /// parameters keep one parameter per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-061")]
    public void LineBreakBetweenIndexerParametersThatACommentKeepsFromBeingJoinedKeepsOneParameterPerLine()
    {
        // Arrange
        const string input = """
                             class K
                             {
                                 public const int V = 1;
                             }

                             class C
                             {
                                 int this[int a = K
                                     .V, /* c */
                                     int b = 0] => a;
                             }
                             """;
        const string expected = """
                                class K
                                {
                                    public const int V = 1;
                                }

                                class C
                                {
                                    int this[int a = K.V, /* c */
                                             int b = 0] => a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}