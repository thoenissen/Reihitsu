using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter tests for the braces <see cref="RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer"/> reports
/// </summary>
[TestClass]
public class RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesFormatterTests : FormatterTestsBase<RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that formatting clears the diagnostics of every kind of array initializer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    [Requirement("RH5310-001")]
    [Requirement("RH5310-002")]
    public async Task FormatterPutsTheBracesOfArraysAndRowsOnLinesOfTheirOwn()
    {
        const string input = """
                             class C
                             {
                                 void M(int y, string s)
                                 {
                                     int[,] a = {|#0:{|} {|#1:{|} 1,
                                                    2 {|#2:}|}, { 3, 4 } {|#3:}|};
                                     var b = new int[] {|#4:{|} 1,
                                                         2 {|#5:}|};
                                     System.Span<int> c = stackalloc int[] {|#6:{|} 1,
                                                                             2 {|#7:}|};
                                     int[][] d = {|#8:{|} new[] {|#9:{|}
                                         1
                                     }, new[] { 2 } {|#10:}|};
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int y, string s)
                                    {
                                        int[,] a = {
                                                       {
                                                           1,
                                                           2
                                                       },
                                                       { 3, 4 }
                                                   };
                                        var b = new int[]
                                                {
                                                    1,
                                                    2
                                                };
                                        System.Span<int> c = stackalloc int[]
                                                             {
                                                                 1,
                                                                 2
                                                             };
                                        int[][] d = {
                                                        new[]
                                                        {
                                                            1
                                                        }, new[] { 2 }
                                                    };
                                    }
                                }
                                """;

        await VerifyFormatter(input,
                              expected,
                              Diagnostics(RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer.DiagnosticId, MessageFormat, 11));
    }

    /// <summary>
    /// Verifies that formatting clears the diagnostics of arrays it writes on one line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    [Requirement("RH5310-001")]
    [Requirement("RH5310-002")]
    public async Task FormatterWritesAnArrayWithoutARemainingLineBreakOnOneLine()
    {
        const string input = """
                             class C
                             {
                                 void M(int y, string s)
                                 {
                                     var a = new[] {|#0:{|} (int)
                                                       y {|#1:}|};

                                     for (int[] c = {|#2:{|} 1,
                                                      2 {|#3:}|}; c.Length > 0; c = new int[0])
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int y, string s)
                                    {
                                        var a = new[] { (int)y };

                                        for (int[] c = { 1, 2 }; c.Length > 0; c = new int[0])
                                        {
                                        }
                                    }
                                }
                                """;

        await VerifyFormatter(input,
                              expected,
                              Diagnostics(RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies that arrays the analyzer does not report stay as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    [Requirement("RH5310-003")]
    public async Task FormatterKeepsArraysWhoseBracesAreInPlace()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      int[,] a = { { 1, 2 }, { 3, 4 } };
                                      int[] b = {
                                                    1, 2
                                                };
                                      int[] c = {
                                                };
                                      var d = new[]
                                              { 1 };
                                      int[][] e = {
                                                      new[]
                                                      {
                                                          1
                                                      }, new[] { 2 }
                                                  };
                                  }
                              }
                              """;

        await VerifyFormatter(source);
    }

    /// <summary>
    /// Verifies that formatting clears the diagnostics of an array that spans several lines only through a line terminator other than
    /// a line feed inside a string
    /// </summary>
    /// <param name="lineTerminator">The line terminator</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-046")]
    [Requirement("RH5310-003")]
    [DataRow("\u0085", DisplayName = "U+0085")]
    [DataRow("\u2028", DisplayName = "U+2028")]
    [DataRow("\u2029", DisplayName = "U+2029")]
    public async Task FormatterLaysOutAnArrayWithALineTerminatorInsideAString(string lineTerminator)
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var a = new[] {|#0:{|} @"a§b" {|#1:}|};
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var a = new[]
                                                {
                                                    @"a§b"
                                                };
                                    }
                                }
                                """;

        await VerifyFormatter(input.Replace("§", lineTerminator),
                              expected.Replace("§", lineTerminator),
                              Diagnostics(RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // Tests
}