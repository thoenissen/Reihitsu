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
    /// without a space, and each list keeps one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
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
                                                      ..xs
                                                  ];
                                        var h = o is [
                                                         1,
                                                         ..var rest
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
                                                         ..(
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
    /// of a range without a left operand, whose touching dots keep one space, a spread that is the only element, and a slice in a
    /// <c>case</c> label's list pattern each join the <c>..</c>, and the list keeps one element per line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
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
                                                      ..xs
                                                  ];
                                        int[][] n = [
                                                        [1],
                                                        ..[
                                                              [2],
                                                              [3]
                                                          ]
                                                    ];
                                        var b = o is [
                                                         1,
                                                         ..[2, 3]
                                                     ];
                                        var c = o is [
                                                         1,
                                                         ..(1, 2)
                                                     ];
                                        var f = o is [
                                                         1,
                                                         ..[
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
                                                     ..var rest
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
    /// Verifies the other side: a spread and a slice written on one line keep the author's space behind the <c>..</c>, a slice
    /// without a pattern has no gap, and the lists stay on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-072")]
    public void SpreadAndSliceOnOneLineAreKept()
    {
        const string input = """
                             class C
                             {
                                 void M(int[] xs, int[] o)
                                 {
                                     int[] g = [1, .. xs, ..xs];
                                     var h = o is [1, .. var rest];
                                     var k = o is [1, ..];
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    #endregion // Methods
}