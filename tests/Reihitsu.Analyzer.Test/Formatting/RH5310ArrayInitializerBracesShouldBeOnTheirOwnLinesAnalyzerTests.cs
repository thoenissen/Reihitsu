using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for the braces <see cref="RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer"/> reports
/// </summary>
[TestClass]
public class RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzerTests : BatchCodeFixTestsBase<RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer, RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Verifies that exactly the marked braces are reported, under LF and CRLF
    /// </summary>
    /// <param name="source">The source with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyDiagnostics(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(source, endOfLine));
        }
    }

    /// <summary>
    /// Creates the source of a class whose method holds the given statement
    /// </summary>
    /// <param name="statement">The statement, in which <c>«</c> and <c>»</c> stand for a reported opening and closing brace and whose lines behind the first one carry their own indentation</param>
    /// <returns>The source</returns>
    private static string CreateSource(string statement)
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      §
                                  }

                                  static int N(params object[] values)
                                  {
                                      return 0;
                                  }
                              }
                              """;

        return source.Replace("§", statement)
                     .Replace("«", "{|RH5310:{|}")
                     .Replace("»", "{|RH5310:}|}");
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that the opening brace of a multi-line array is reported behind a creation, behind another brace, and in front of an element, and not behind the <c>=</c> of a declaration where it ends its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-001")]
    [Requirement("RH5310-004")]
    public async Task OpeningBraceThatSharesItsLineIsReported()
    {
        const string source = """
                              class C
                              {
                                  int[] F = {|RH5310:{|} 1,
                                              2
                                            };

                                  void M()
                                  {
                                      var a = new[] {|RH5310:{|}
                                                  1, 2
                                              };
                                      System.Span<int> b = stackalloc int[] {|RH5310:{|}
                                                               1, 2
                                                           };
                                      int[,] c = {|RH5310:{|} {|RH5310:{|}
                                                         1, 2
                                                     },
                                                     { 3, 4 }
                                                 };
                                      int[] d = {
                                                    1, 2
                                                };
                                      var e = new[]
                                              {
                                                  1, 2
                                              };
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies that a brace and a first element behind a comment that starts their line count as starting the line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-001")]
    public async Task BraceAndElementBehindACommentThatStartsTheLineAreNotReported()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[,] a = {
                                                     /* row */ {
                                                                   /* one */ 1, 2
                                                               }
                                                 };
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies the braces of multi-line initializers without elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-001")]
    [Requirement("RH5310-002")]
    public async Task InitializerWithoutElementsIsJudgedByTheLineOfItsBraceAlone()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var a = new int[] {|RH5310:{|}
                                      };
                                      int[] b = {
                                      };
                                      int[,] c = {|RH5310:{|} {|RH5310:{|}
                                      {|RH5310:}|}, { } {|RH5310:}|};
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies that a closing brace is reported behind an element, behind another brace, and in front of a row, and not in front of an array creation or a member access
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-002")]
    [Requirement("RH5310-004")]
    public async Task ClosingBraceThatSharesItsLineIsReported()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var a = new[]
                                              {
                                                  1,
                                                  2 {|RH5310:}|};
                                      int[,] b = {
                                                     {
                                                         1, 2
                                                     {|RH5310:}|}, { 3, 4 }
                                                 };
                                      int[,] c = {
                                                     {
                                                         1, 2
                                                     } {|RH5310:}|};
                                      int[][] d = {
                                                      new[]
                                                      {
                                                          1
                                                      }, new[] { 2 }
                                                  };
                                      var e = new[]
                                              {
                                                  1, 2
                                              }.Length;
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies that a one-line initializer is not reported wherever it stands, and that a line break inside an element or a string makes an initializer multi-line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-003")]
    public async Task OnlyAnInitializerThatSpansSeveralLinesIsReported()
    {
        const string source = """
                              class X
                              {
                                  public int A { get; set; }
                              }

                              class C
                              {
                                  void M(int y)
                                  {
                                      int[,] a = { { 1, 2 }, { 3, 4 } };
                                      int[,] b = {
                                                     { 1, 2 }, { 3, 4 },
                                                     { 5, 6 }
                                                 };
                                      var c = new[] { 1, 2 };
                                      var d = new[]
                                              { 1 };
                                      var e = new[] {|RH5310:{|} new X
                                                      {
                                                          A = 1
                                                      } {|RH5310:}|};
                                      var f = new[] {|RH5310:{|} @"a
                              b" {|RH5310:}|};
                                      var g = new[] {|RH5310:{|} (int)
                                                        y {|RH5310:}|};
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies that an opening brace behind a creation and in front of an element, and a closing brace behind an element and in front of a row, are reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-004")]
    public async Task BraceForWhichBothConditionsHoldIsReportedOnce()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      var a = new[] {|RH5310:{|} 1,
                                                      2
                                                    };
                                      int[,] b = {
                                                     {
                                                         1,
                                                         2 {|RH5310:}|}, { 3, 4 }
                                                 };
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies that of two closing braces on one line the first one is reported as well when an element stands in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-002")]
    public async Task BothClosingBracesBehindAnElementAreReported()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      int[,] a = {
                                                     {
                                                         1,
                                                         2 {|RH5310:}|} {|RH5310:}|};
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies that an array creation whose only line break stands behind its opening or in front of its closing brace is reported on the brace that shares its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-001")]
    [Requirement("RH5310-002")]
    [Requirement("RH5310-003")]
    public async Task OpeningOrClosingBraceIsReportedForASingleLineBreakInsideTheBraces()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      var a = new[]
                                              {
                                                  1, 2 {|RH5310:}|};
                                      var b = new[]
                                              {|RH5310:{|} 1, 2
                                              };
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies that a row behind a comma that starts the line does not start that line, so the brace in front of it is reported, while an array creation there is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-002")]
    public async Task RowBehindACommaThatStartsTheLineIsReported()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      int[,] a = {
                                                     {
                                                         1
                                                     {|RH5310:}|}
                                                     , { 2 }
                                                 };
                                      int[][] b = {
                                                      new[]
                                                      {
                                                          1
                                                      }
                                                      , new[] { 2 }
                                                  };
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies the closing braces of four rows of which the third one starts on the line of the second one's closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-002")]
    public async Task OnlyTheRowInFrontOfARowOnTheSameLineIsReported()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      int[,] a = {
                                                     {
                                                         1
                                                     },
                                                     {
                                                         2
                                                     {|RH5310:}|}, {|RH5310:{|}
                                                            3
                                                        },
                                                     { 4 }
                                                 };
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies a row behind a comment: one that starts the line holds the row in place, one behind the comma of the row in front of it does not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-002")]
    public async Task ElementBehindACommentInFrontOfItIsJudgedByTheStartOfItsLine()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      int[,] a = {
                                                     {
                                                         1
                                                     },
                                                     /* c */ { 2 }
                                                 };
                                      int[,] b = {
                                                     {
                                                         1
                                                     {|RH5310:}|}, /* c */ { 2 }
                                                 };
                                      var c = new[]
                                              {
                                                  1
                                                  /* end */ };
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies that a first element and a closing brace behind the end of a comment that starts on an earlier line do not start their line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-001")]
    [Requirement("RH5310-002")]
    public async Task ElementBehindTheEndOfACommentThatStartsOnAnEarlierLineIsReported()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      var a = new[]
                                              {|RH5310:{|}
                                                  /* x
                                                     y */ 1, 2
                                              };
                                      var b = new[]
                                              {
                                                  1, 2
                                                  /* x
                                                     y */ {|RH5310:}|};
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies three levels of rows, each judged on its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-001")]
    [Requirement("RH5310-002")]
    public async Task RowsOfAThreeDimensionalArrayAreEachJudged()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      int[,,] a = {|RH5310:{|} {|RH5310:{|} {|RH5310:{|} 1,
                                                            2 {|RH5310:}|}, { 3, 4 } {|RH5310:}|} {|RH5310:}|};
                                      int[,,] b = {
                                                      {
                                                          { 1, 2 }, { 3, 4 }
                                                      }
                                                  };
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies that object, collection, and complex element initializers, a <c>with</c> initializer, an anonymous object, and a collection expression are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-001")]
    public async Task OtherInitializersAreNotReported()
    {
        const string source = """
                              using System.Collections.Generic;

                              record X
                              {
                                  public int A { get; set; }

                                  public int B { get; set; }
                              }

                              class C
                              {
                                  void M(X x)
                                  {
                                      var a = new X { A = 1,
                                                      B = 2 };
                                      var b = new List<int> { 1,
                                                              2 };
                                      var c = new Dictionary<int, int> { { 1,
                                                                           2 } };
                                      var d = x with { A = 1,
                                                       B = 2 };
                                      var e = new { A = 1,
                                                    B = 2 };
                                      int[] f = [1,
                                                 2];
                                  }
                              }
                              """;

        await VerifyDiagnostics(source);
    }

    /// <summary>
    /// Verifies every syntax an array initializer belongs to
    /// </summary>
    /// <param name="declaration">The declaration in front of the initializer</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-001")]
    [Requirement("RH5310-002")]
    [DataRow("int[] a = new int[]")]
    [DataRow("int[] a = new int[2]")]
    [DataRow("int[] a = new[]")]
    [DataRow("System.Span<int> a = stackalloc int[]")]
    [DataRow("System.Span<int> a = stackalloc int[2]")]
    [DataRow("System.Span<int> a = stackalloc[]")]
    [DataRow("int[] a =")]
    public async Task EveryArrayCreationIsReported(string declaration)
    {
        await VerifyDiagnostics(CreateSource($"{declaration} « 1,\n            2 »;"));
    }

    /// <summary>
    /// Verifies that a line terminator other than a line feed inside a string ends a line, and that an escape sequence does not
    /// </summary>
    /// <param name="text">The text of the element</param>
    /// <param name="isReported">Whether both braces are reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-003")]
    [DataRow("@\"a\u0085b\"", true, DisplayName = "U+0085 in a verbatim string")]
    [DataRow("@\"a\u2028b\"", true, DisplayName = "U+2028 in a verbatim string")]
    [DataRow("@\"a\u2029b\"", true, DisplayName = "U+2029 in a verbatim string")]
    [DataRow("@\"a\rb\"", true, DisplayName = "A lone carriage return in a verbatim string")]
    [DataRow("$@\"a\u2028b{y}\"", true, DisplayName = "U+2028 in an interpolated verbatim string")]
    [DataRow("\"a\\u0085\\u2028\\u2029\\r\\nb\"", false, DisplayName = "Escape sequences")]
    public async Task EveryLineTerminatorInAStringEndsALine(string text, bool isReported)
    {
        await Verify(CreateSource(isReported
                                      ? $"var a = new[] « {text} »;"
                                      : $"var a = new[] {{ {text} }};"));
    }

    /// <summary>
    /// Verifies that no brace is reported in a file with a syntax error, also when the error is outside the array
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-001")]
    [Requirement("RH5310-002")]
    [Requirement("SHARED-JOIN-002")]
    public async Task UnrelatedSyntaxErrorSuppressesTheWholeFile()
    {
        const string source = """
                              class C
                              {
                                  int _x = ;

                                  void M()
                                  {
                                      var a = new[] { 1,
                                                      2 };
                                  }
                              }
                              """;

        await Verify(source, static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the same array is reported in a file whose only error is not a syntax error
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-001")]
    [Requirement("RH5310-002")]
    [Requirement("SHARED-JOIN-002")]
    public async Task SameArrayIsReportedInAFileWithAnUnknownType()
    {
        const string source = """
                              class C
                              {
                                  {|CS0246:Missing|} _x;

                                  void M()
                                  {
                                      var a = new[] {|RH5310:{|} 1,
                                                      2 {|RH5310:}|};
                                  }
                              }
                              """;

        await Verify(source);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var a = new[] {|#0:{|} 1, 2
                                              };
                                      var b = new[]
                                              {
                                                  1,
                                                  2 {|#1:}|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           var a = new[]
                                                   {
                                                       1, 2
                                                   };
                                           var b = new[]
                                                   {
                                                       1,
                                                       2
                                                   };
                                       }
                                   }
                                   """;

        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}