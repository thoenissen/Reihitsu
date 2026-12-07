using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a bracketed argument list that holds an index and whose element is judged as the line-break phase
/// leaves it (FMT-BREAK-014): a line break the phase joins inside an element does not count, a line break it keeps or writes
/// counts, except the one written behind a lambda's attribute list, and the list gets its final layout in the first pass
/// </summary>
[TestClass]
public class IndexListElementJudgedAsThePhaseLeavesItTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that an index list whose last element spans lines only by a chain link wrapped in front of its dot, on a
    /// predefined type, is joined onto one line in the first pass and stays unchanged on a second pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    [Requirement("FMT-PIPE-004")]
    public void IndexListWhoseLastElementSpansLinesOnlyByAChainLinkIsJoinedInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int[,] m)
                                 {
                                     var x = m[1,
                                         int
                                         .MaxValue];
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int[,] m)
                                    {
                                        var x = m[1, int.MaxValue];

                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-BREAK-014 that judges an element as the phase leaves it: a member access and a cast the phase
    /// joins leave their lists on one line, a kept binary operator wrap, a chain link the chain layout writes onto its own line,
    /// and a nested conditional laid out one branch per line keep their lists wrapped, and the line break written behind a
    /// lambda's attribute list does not count
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void SpecExampleElementIsJudgedAsThePhaseLeavesIt()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 int this[Func<int, int> f, int i] => i;

                                 int M(int[,] m, int a, int b, string s, bool c, bool d)
                                 {
                                     var x = m[1,
                                               int
                                               .MaxValue];
                                     var z = m[(int)
                                               a,
                                               2];
                                     var w = m[a +
                                               b,
                                               2];
                                     var u = m[s
                                               .Trim().Length,
                                               2];
                                     var t = m[c ? 1 : d ? 2 : 3,
                                               2];
                                     var v = this[[A] (int x) => x,
                                                  1];
                                     return x + z + w + u + t + v;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    int this[Func<int, int> f, int i] => i;

                                    int M(int[,] m, int a, int b, string s, bool c, bool d)
                                    {
                                        var x = m[1, int.MaxValue];
                                        var z = m[(int)a, 2];
                                        var w = m[a
                                                  + b,
                                                  2];
                                        var u = m[s.Trim()
                                                   .Length,
                                                  2];
                                        var t = m[c
                                                      ? 1
                                                      : d
                                                          ? 2
                                                          : 3,
                                                  2];
                                        var v = this[[A]
                                                     (int x) => x, 1];

                                        return x + z + w + u + t + v;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional element access, an element access behind a null-forgiving operator, an implicit element access
    /// in an object initializer, and an element access whose every element spans lines only by a chain link are all joined in the
    /// first pass when the chain link is wrapped in a later element
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void EveryIndexListParentIsJoinedInOnePassWhenALaterElementSpansLinesOnlyByAChainLink()
    {
        // Arrange
        const string input = """
                             class E
                             {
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
                                 int M(E e, E c, E d)
                                 {
                                     var a = c?[1,
                                         int
                                         .MaxValue] ?? 0;
                                     var b = d![1,
                                         int
                                         .MaxValue];
                                     var g = e[int
                                         .MinValue,
                                         int
                                         .MaxValue];
                                     var f = new E { [1,
                                         int
                                         .MaxValue] = 1 };
                                     return a + b + g + f[0, 0];
                                 }
                             }
                             """;
        const string expected = """
                                class E
                                {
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
                                    int M(E e, E c, E d)
                                    {
                                        var a = c?[1, int.MaxValue] ?? 0;
                                        var b = d![1, int.MaxValue];
                                        var g = e[int.MinValue, int.MaxValue];
                                        var f = new E
                                                {
                                                    [1, int.MaxValue] = 1
                                                };

                                        return a + b + g + f[0, 0];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an index list nested in a later element of another index list, and an index list inside an argument list,
    /// are joined in the first pass when their last element spans lines only by a chain link, and so is the list around them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void NestedIndexListWhoseLastElementSpansLinesOnlyByAChainLinkIsJoinedInOnePass()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int F(int a)
                                 {
                                     return a;
                                 }

                                 int M(int[,] m, int[,] n)
                                 {
                                     var f = m[1,
                                         n[1,
                                             int
                                             .MaxValue]];
                                     var g = F(m[1,
                                         int
                                         .MaxValue]);
                                     return f + g;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int F(int a)
                                    {
                                        return a;
                                    }

                                    int M(int[,] m, int[,] n)
                                    {
                                        var f = m[1, n[1, int.MaxValue]];
                                        var g = F(m[1, int.MaxValue]);

                                        return f + g;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line in the gap in front of a chain link that the phase joins does not keep the index list wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void BlankLineInFrontOfAJoinedChainLinkLeavesTheIndexListOnOneLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int[,] m)
                                 {
                                     var x = m[1,
                                         int

                                         .MaxValue];
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int[,] m)
                                    {
                                        var x = m[1, int.MaxValue];

                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment ending the line in front of a chain link keeps that line break, and the comment between the
    /// brackets keeps the index list as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void BlockCommentInFrontOfAChainLinkKeepsTheIndexListWrapped()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int[,] m)
                                 {
                                     var x = m[1,
                                         int /* c */
                                         .MaxValue];
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int[,] m)
                                    {
                                        var x = m[1,
                                                  int /* c */
                                                  .MaxValue];

                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an end-of-line comment in front of a chain link keeps that line break, and the comment between the brackets
    /// keeps the index list as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void EndOfLineCommentInFrontOfAChainLinkKeepsTheIndexListWrapped()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int[,] m)
                                 {
                                     var x = m[1,
                                         int // c
                                         .MaxValue];
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int[,] m)
                                    {
                                        var x = m[1,
                                                  int // c
                                                  .MaxValue];

                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a pragma directive in front of a chain link keeps that line break, and the directive between the brackets
    /// keeps the index list as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void PragmaDirectiveInFrontOfAChainLinkKeepsTheIndexListWrapped()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int[,] m)
                                 {
                                     var x = m[1,
                                         int
                             #pragma warning disable CS0168
                                         .MaxValue];
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int[,] m)
                                    {
                                        var x = m[1,
                                                  int
                                #pragma warning disable CS0168
                                                  .MaxValue];

                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment on the line of a chain link, inside an element written on one line, keeps the index list as
    /// written although no element spans lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void BlockCommentInsideAOneLineElementKeepsTheIndexListWrapped()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int[,] m)
                                 {
                                     var x = m[1,
                                         int /* c */ .MaxValue];
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int[,] m)
                                    {
                                        var x = m[1,
                                                  int /* c */.MaxValue];

                                        return x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the line breaks the phase writes into an object initializer and a collection initializer of an element
    /// written on one line count, so their index lists stay wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void InitializerWrittenOntoSeveralLinesKeepsTheIndexListWrapped()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class P
                             {
                                 public int X;
                             }

                             class C
                             {
                                 int M(int[,] m)
                                 {
                                     var h = m[new P { X = 1 }.X,
                                         2];
                                     var i = m[new List<int> { 1 }.Count,
                                         2];
                                     return h + i;
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class P
                                {
                                    public int X;
                                }

                                class C
                                {
                                    int M(int[,] m)
                                    {
                                        var h = m[new P
                                                  {
                                                      X = 1
                                                  }.X,
                                                  2];
                                        var i = m[new List<int>
                                                  {
                                                      1
                                                  }.Count,
                                                  2];

                                        return h + i;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break the author wrote behind a lambda's attribute list and the phase keeps counts, so the index list
    /// stays wrapped
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void WrittenLineBreakBehindALambdaAttributeListKeepsTheIndexListWrapped()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 int this[Func<int, int> f, int i] => i;

                                 int M()
                                 {
                                     var j = this[[A]
                                         (int x) => x,
                                         1];
                                     return j;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    int this[Func<int, int> f, int i] => i;

                                    int M()
                                    {
                                        var j = this[[A]
                                                     (int x) => x,
                                                     1];

                                        return j;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the line break the phase writes behind a lambda's attribute list does not count in an element written over
    /// several lines whose other line break the phase joins, so the index list is joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-014")]
    public void LineBreakWrittenBehindALambdaAttributeListOfAJoinedElementLeavesTheIndexListJoined()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 int this[Func<int, int> f, int i] => i;

                                 int M()
                                 {
                                     var k = this[[A] (int x) =>
                                         x,
                                         1];
                                     return k;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    int this[Func<int, int> f, int i] => i;

                                    int M()
                                    {
                                        var k = this[[A]
                                                     (int x) => x, 1];

                                        return k;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}