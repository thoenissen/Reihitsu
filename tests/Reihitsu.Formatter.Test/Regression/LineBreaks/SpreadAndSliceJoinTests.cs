using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the gap behind the <c>..</c> of a spread element and of a slice pattern (FMT-BREAK-072): the element or
/// the pattern joins its <c>..</c>, also a slice's property pattern or parenthesized pattern spanning several lines with its
/// opening delimiter, while the list keeps one element per line because the line break it held counts (FMT-BREAK-022), each under
/// LF and CRLF line endings and on a second pass
/// </summary>
[TestClass]
public class SpreadAndSliceJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: a spread element's expression and a slice pattern's designation join the <c>..</c>
    /// with one space, and each list keeps one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-SPACE-044")]
    public void SpecExampleSpreadAndSliceJoinWhatFollows()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] xs, int[] o)
                                 {
                                     int[] g = [1, ..
                                         xs];
                                     var h = o is [1, ..
                                         var rest];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] xs, int[] o)
                                    {
                                        int[] g = [
                                                      1,
                                                      .. xs
                                                  ];
                                        var h = o is [
                                                         1,
                                                         .. var rest
                                                     ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a slice's property pattern and parenthesized pattern that span several lines join the
    /// <c>..</c> with their opening delimiter, and their content and closing delimiter are laid out below it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-SPACE-044")]
    [Requirement("FMT-BREAK-022")]
    public void SpecExampleSlicesWrappedPropertyAndParenthesizedPatternJoinTheRangeOperator()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] o)
                                 {
                                     var d = o is [1, ..
                                         {
                                             Length: 2
                                         }];
                                     var e = o is [1, ..
                                         (
                                             not null)];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] o)
                                    {
                                        var d = o is [
                                                         1,
                                                         .. {
                                                                Length: 2
                                                            }
                                                     ];
                                        var e = o is [
                                                         1,
                                                         .. (
                                                                not null
                                                            )
                                                     ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the condition on whatever follows the <c>..</c>: a spread of a collection expression that spans several lines, a
    /// slice whose pattern is a list pattern on one line, a positional pattern, or a list pattern spanning several lines, a spread
    /// of a range without a left operand, a spread that is the only element, and a slice in a
    /// <c>case</c> label's list pattern each join the <c>..</c>, and the list keeps one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-SPACE-044")]
    [Requirement("FMT-BREAK-022")]
    public void SpreadAndSliceJoinWhateverFollows()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] xs, object o, int[][] ys)
                                 {
                                     int[] a = [..
                                         xs];
                                     int[][] n = [[1], ..
                                         [
                                             [2],
                                             [3]
                                         ]];
                                     var b = o is [1, ..
                                         [2, 3]];
                                     var c = o is [1, ..

                                         (1, 2)];
                                     var f = o is [1, ..
                                         [
                                             var p,
                                             var q
                                         ]];
                                     int[] z = [..
                                         ..5];

                                     switch (o)
                                     {
                                         case [1, ..
                                             var rest]:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] xs, object o, int[][] ys)
                                    {
                                        int[] a = [
                                                      .. xs
                                                  ];
                                        int[][] n = [
                                                        [1],
                                                        .. [
                                                               [2],
                                                               [3]
                                                           ]
                                                    ];
                                        var b = o is [
                                                         1,
                                                         .. [2, 3]
                                                     ];
                                        var c = o is [
                                                         1,
                                                         .. (1, 2)
                                                     ];
                                        var f = o is [
                                                         1,
                                                         .. [
                                                                var p,
                                                                var q
                                                            ]
                                                     ];
                                        int[] z = [
                                                      .. ..5
                                                  ];

                                        switch (o)
                                        {
                                            case [
                                                     1,
                                                     .. var rest
                                                 ]:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the brace of a property pattern that is the left operand of the slice's <c>or</c>
    /// pattern is the first token of the slice's pattern, so it joins the <c>..</c>, and no phase run alone changes the output;
    /// the brace behind <c>not</c> is not the first token, so it keeps its own line below the <c>not</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-027")]
    public void SpecExampleBraceOfTheLeftOperandOfASlicesOrPatternJoinsAndTheBraceBehindNotKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] o)
                                 {
                                     var a = o is [1, ..
                                         {
                                             Length: 2
                                         } or null];
                                     var b = o is [1, .. not
                                         {
                                             Length: 2
                                         }];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] o)
                                    {
                                        var a = o is [
                                                         1,
                                                         .. {
                                                                Length: 2
                                                            }
                                                            or null
                                                     ];
                                        var b = o is [
                                                         1,
                                                         .. not
                                                            {
                                                                Length: 2
                                                            }
                                                     ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the brace of a property pattern that is the left operand of the slice's <c>and</c> pattern joins the
    /// <c>..</c>, and no phase run alone changes the output
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-027")]
    public void BraceOfTheLeftOperandOfASlicesAndPatternJoinsTheRangeOperator()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] o)
                                 {
                                     var a = o is [1, ..
                                         {
                                             Length: 2
                                         } and not null];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] o)
                                    {
                                        var a = o is [
                                                         1,
                                                         .. {
                                                                Length: 2
                                                            }
                                                            and not null
                                                     ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the brace of a property pattern that is the left operand of the left operand of the slice's pattern, reached
    /// through two <c>or</c> patterns, joins the <c>..</c>, and no phase run alone changes the output
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-027")]
    public void BraceOfTheLeftOperandOfANestedLeftOperandJoinsTheRangeOperator()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] o)
                                 {
                                     var n = o is [1, ..
                                         {
                                             Length: 2
                                         } or null or []];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] o)
                                    {
                                        var n = o is [
                                                         1,
                                                         .. {
                                                                Length: 2
                                                            }
                                                            or null
                                                            or []
                                                     ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies both operands of a slice's <c>or</c> pattern of two property patterns: the left operand's brace joins the
    /// <c>..</c>, and the right operand's brace, which is not the first token of the slice's pattern, starts its own line below
    /// the <c>or</c>; no phase run alone changes the output
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-027")]
    public void BraceOfTheRightOperandOfASlicesOrPatternStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] o)
                                 {
                                     var c = o is [1, ..
                                         {
                                             Length: 2
                                         } or
                                         {
                                             Length: 3
                                         }];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] o)
                                    {
                                        var c = o is [
                                                         1,
                                                         .. {
                                                                Length: 2
                                                            }
                                                            or
                                                            {
                                                                Length: 3
                                                            }
                                                     ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the right operand alone: behind a slice's <c>null or</c>, the brace of the right operand is not the first token of
    /// the slice's pattern and starts its own line, while the slice's first token joins the <c>..</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-BREAK-022")]
    public void BraceOfTheRightOperandBehindNullOrStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] o)
                                 {
                                     var q = o is [1, .. null or
                                         {
                                             Length: 2
                                         }];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] o)
                                    {
                                        var q = o is [
                                                         1,
                                                         .. null
                                                            or
                                                            {
                                                                Length: 2
                                                            }
                                                     ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the brace of the left operand of a slice's <c>or</c> pattern joins the <c>..</c> also in a <c>case</c> label's
    /// list pattern, and no phase run alone changes the output
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-027")]
    public void BraceOfTheLeftOperandOfASlicesOrPatternJoinsInACaseLabel()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] o)
                                 {
                                     switch (o)
                                     {
                                         case [1, ..
                                             {
                                                 Length: 2
                                             } or null]:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] o)
                                    {
                                        switch (o)
                                        {
                                            case [
                                                     1,
                                                     .. {
                                                            Length: 2
                                                        }
                                                        or null
                                                 ]:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the brace of the left operand of a slice's <c>or</c> pattern joins the <c>..</c> also in a switch expression
    /// arm's list pattern, and no phase run alone changes the output
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-PIPE-027")]
    public void BraceOfTheLeftOperandOfASlicesOrPatternJoinsInASwitchExpressionArm()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M(int[] o)
                                 {
                                     return o switch
                                     {
                                         [1, ..
                                             {
                                                 Length: 2
                                             } or null] => 1,
                                         _ => 0
                                     };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int[] o)
                                    {
                                        return o switch
                                               {
                                                   [
                                                       1,
                                                       .. {
                                                              Length: 2
                                                          }
                                                          or null
                                                   ] => 1,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the parenthesis of a parenthesized pattern that is the left operand of the slice's <c>and</c> pattern joins
    /// the <c>..</c>, and no phase run alone changes the output
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-SPACE-044")]
    [Requirement("FMT-BREAK-022")]
    public void ParenthesisOfTheLeftOperandOfASlicesAndPatternJoinsTheRangeOperator()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] o)
                                 {
                                     var b = o is [1, ..
                                         (
                                             not null) and not []];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] o)
                                    {
                                        var b = o is [
                                                         1,
                                                         .. (
                                                                not null
                                                            )
                                                            and not []
                                                     ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the walk to the slice's first token stops at a parenthesized pattern: the brace of the left operand of an
    /// <c>or</c> pattern inside the slice's parentheses is not the first token of the slice's pattern and starts its own line
    /// below the <c>(</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    [Requirement("FMT-SPACE-044")]
    [Requirement("FMT-BREAK-022")]
    public void BraceInsideASlicesParenthesizedPatternStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int[] o)
                                 {
                                     var p = o is [1, ..
                                         (
                                             {
                                                 Length: 2
                                             } or null)];
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int[] o)
                                    {
                                        var p = o is [
                                                         1,
                                                         .. (
                                                                {
                                                                    Length: 2
                                                                }
                                                                or null
                                                            )
                                                     ];
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a spread and a slice written on one line have one space behind the <c>..</c>, a slice
    /// without a pattern has no gap, and the lists stay on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    public void SpreadAndSliceOnOneLineKeepTheListOnOneLine()
    {
        const string input = """
                             class C
                             {
                                 void M(int[] xs, int[] o)
                                 {
                                     int[] g = [1, .. xs, .. xs];
                                     var h = o is [1, .. var rest];
                                     var k = o is [1, ..];
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    #endregion // Methods
}