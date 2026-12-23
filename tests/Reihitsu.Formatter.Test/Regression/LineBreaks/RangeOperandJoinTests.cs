using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the gaps on both sides of a range's <c>..</c> (FMT-BREAK-071): the line breaks and the blank lines of
/// each gap are removed wherever the range stands, also behind a postfix operator, the spacing phase writes the range tight, a
/// neighbour that touches the <c>..</c> with a dot keeps one space, a line break inside an operand is not this join's, and a
/// collection expression that holds the range keeps one element per line, each under LF and CRLF line endings and on a second
/// pass
/// </summary>
[TestClass]
public class RangeOperandJoinTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// An input that holds a wrapped range in every place
    /// </summary>
    private const string EveryPlaceInput = """
                                           using System;

                                           class C
                                           {
                                               Range _f = 1
                                                   ..
                                                   2;

                                               Range P => 1
                                                   ..2;

                                               void M(int[] xs, int i, int j, int x)
                                               {
                                                   Range a;
                                                   a = 1..
                                                       2;

                                                   var t = (1
                                                       ..2, 3);
                                                   Func<Range> l = () => 1
                                                       ..
                                                       2;
                                                   var s = x switch
                                                           {
                                                               1 => 1
                                                                   ..2,
                                                               _ => ..,
                                                           };
                                                   var h = $"{1
                                                       ..2}";
                                                   Range n = xs[1
                                                       ..2]
                                                       ..
                                                       3;
                                                   Range o = F(
                                                       1)
                                                       ..

                                                       F(2);
                                                   var k = i++
                                                       ..j;
                                                   var q = 1 ..
                                                       ..2;
                                                   var f = 1
                                                       ..
                                                       .5;

                                                   N(1
                                                       ..
                                                       2);

                                                   var e = xs[1
                                                       ..
                                                       2];
                                                   var v = xs[..];
                                                   Range[] y = [1
                                                       ..
                                                       2];
                                               }

                                               Range R()
                                               {
                                                   return 1
                                                       ..
                                                       2;
                                               }

                                               int F(int v)
                                               {
                                                   return v;
                                               }

                                               void N(Range r)
                                               {
                                               }
                                           }
                                           """;

    /// <summary>
    /// The output of <see cref="EveryPlaceInput"/>
    /// </summary>
    private const string EveryPlaceExpected = """
                                              using System;

                                              class C
                                              {
                                                  Range _f = 1..2;

                                                  Range P => 1..2;

                                                  void M(int[] xs, int i, int j, int x)
                                                  {
                                                      Range a;
                                                      a = 1..2;

                                                      var t = (1..2, 3);
                                                      Func<Range> l = () => 1..2;
                                                      var s = x switch
                                                              {
                                                                  1 => 1..2,
                                                                  _ => ..,
                                                              };
                                                      var h = $"{1..2}";
                                                      Range n = xs[1..2]..3;
                                                      Range o = F(1)..F(2);
                                                      var k = i++..j;
                                                      var q = 1.. ..2;
                                                      var f = 1.. .5;

                                                      N(1..2);

                                                      var e = xs[1..2];
                                                      var v = xs[..];
                                                      Range[] y = [
                                                                      1..2
                                                                  ];
                                                  }

                                                  Range R()
                                                  {
                                                      return 1..2;
                                                  }

                                                  int F(int v)
                                                  {
                                                      return v;
                                                  }

                                                  void N(Range r)
                                                  {
                                                  }
                                              }
                                              """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: both gaps of a range's <c>..</c> are joined, a range with only one operand has only one
    /// gap, and a range in parentheses, in an element access behind a postfix <c>++</c>, and behind a null-forgiving <c>!</c> joins
    /// alike
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-071")]
    public void SpecExampleRangeOperatorJoinsItsOperands()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void M(int[] xs, int i, int j)
                                 {
                                     var r = 1
                                         ..
                                         2;
                                     var a = 1
                                         ..2;
                                     var b = 1..
                                         2;
                                     var c = ..
                                         2;
                                     var d = 1
                                         ..;
                                     var e = (1
                                         ..
                                         2);
                                     var f = xs[i++
                                         ..j];
                                     Range g = i!
                                         ..j;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M(int[] xs, int i, int j)
                                    {
                                        var r = 1..2;
                                        var a = 1..2;
                                        var b = 1..2;
                                        var c = ..2;
                                        var d = 1..;
                                        var e = (1..2);
                                        var f = xs[i++..j];
                                        Range g = i!..j;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the condition on where the range stands: behind the <c>=</c> of a field, in a property's expression body, behind an
    /// assignment, in a tuple element, in a lambda's body, in a switch-expression arm, in an interpolation hole, in an operand of
    /// another range that holds a wrapped range of its own, in a range whose operands span lines, behind a postfix <c>++</c>
    /// outside an element access, next to a neighbour that touches the <c>..</c> with a dot, in an argument and an element access,
    /// whose output was joined before and stays, in a collection expression, which keeps one element per line, and behind
    /// <c>return</c>; a range without operands has no gap and stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-071")]
    [Requirement("FMT-BREAK-022")]
    public void RangeJoinsWhereverItStands()
    {
        // Act & Assert
        AssertRuleResult(EveryPlaceInput, EveryPlaceExpected);
    }

    /// <summary>
    /// Verifies the condition on the two gaps next to the <c>..</c>: a line break inside the left operand, in front of its last
    /// token, is laid out as a binary operator wrap and is not joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-071")]
    public void LineBreakInsideAnOperandIsNotJoined()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 void M(int a, int b, int c)
                                 {
                                     Range r = (a
                                                + b)..c;
                                 }
                             }
                             """;

        AssertLineBreakIsKept(input, "(a", "+ b)..c;");
    }

    /// <summary>
    /// Verifies that a range written on one line is stable valid code: the formatter keeps it as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-071")]
    public void RangeOnOneLineIsKept()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 void M(int[] xs, int i, int j)
                                 {
                                     Range r = i..j;
                                     var s = xs[i++..^1];
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    #endregion // Methods
}