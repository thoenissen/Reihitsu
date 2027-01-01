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
    /// Verifies that exactly the marked braces of unfinished code are reported, and that no code fix is offered for any of them, under LF and CRLF
    /// </summary>
    /// <param name="source">The source with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyUnfinishedCode(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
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
    public async Task OpeningBraceIsReportedForEveryLineBreakInsideTheBraces()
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
    /// Verifies that each written brace of an array with a missing brace, and of its rows, is judged as in complete code, and that the missing brace is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-007")]
    [Requirement("SHARED-FIX-011")]
    public async Task WrittenBracesOfAnInitializerWithAMissingBraceAreReported()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var a = new[] {|RH5310:{|} 1,
                                                      2;
                                      var b = new[] {|RH5310:{|}
                                          1,
                                          2;
                                      int[,] c = {|RH5310:{|} {|RH5310:{|}
                                          1, 2
                                      {|RH5310:}|}, { 3, 4 };
                                      var d = new[]
                                                  1,
                                                  2 {|RH5310:}|};
                                      var e = new[]
                                              {
                                                  1,
                                                  2;
                                      var f = new[] { 1, 2;
                                  }
                              }
                              """;

        await VerifyUnfinishedCode(source);
    }

    /// <summary>
    /// Verifies that the opening brace is reported where the line ends before the closing brace is written, and not where the statement ends on that line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-007")]
    [Requirement("SHARED-FIX-011")]
    public async Task OpeningBraceIsReportedWhenTheLineEndsBeforeTheClosingBraceIsWritten()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var a = new[] {|RH5310:{|} 1, 2
                                      var b = 3;
                                      var c = new[] { 1, 2;
                                      var d = new[] { 1, 2 };
                                  }

                                  void N()
                                  {
                                      int[,] e = {|RH5310:{|} { 1, 2 }, {|RH5310:{|} 3, 4
                                      return;
                                  }
                              }
                              """;

        await VerifyUnfinishedCode(source);
    }

    /// <summary>
    /// Verifies that the opening brace is reported when the array is the last statement of a method, whose closing brace the compiler reads as the one of the array
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-007")]
    [Requirement("SHARED-FIX-011")]
    public async Task OpeningBraceOfAnUnclosedInitializerAtTheEndOfAMethodIsReported()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var a = new[] {|RH5310:{|} 1, 2
                                  }
                              }
                              """;

        await VerifyUnfinishedCode(source);
    }

    /// <summary>
    /// Verifies every place of the line break that makes an initializer with a missing brace span several lines
    /// </summary>
    /// <param name="statement">The unfinished statement, in which <c>«</c> and <c>»</c> stand for a reported opening and closing brace, with the code behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-007")]
    [DataRow("var a = new[] « 1, 2,\n        return;", DisplayName = "A comma behind the last element")]
    [DataRow("var a = new[] « 1, 2 // c\n        return;", DisplayName = "A comment behind the last element")]
    [DataRow("var a = new[] « 1, 2 /* x\n        y */;", DisplayName = "A line break inside a comment behind the last element")]
    [DataRow("var a = new[] « 1, 2\n#pragma warning disable CS0618\n        return;", DisplayName = "A directive behind the last element")]
    [DataRow("var a = new[] « @\"x\ny\";", DisplayName = "A line break inside the last token of an unclosed initializer")]
    [DataRow("var a = new[] @\"x\ny\" »;", DisplayName = "A line break inside the first token of an initializer without its opening brace")]
    [DataRow("var a = new int[] «\n        return;", DisplayName = "No elements")]
    [DataRow("int[] a = « 1, 2\n        return;", DisplayName = "The initializer of a declaration")]
    [DataRow("var a = new[]\n        « 1, 2\n        return;", DisplayName = "An opening brace that starts its line")]
    public async Task BraceIsReportedWhenAnInitializerWithAMissingBraceSpansSeveralLines(string statement)
    {
        await VerifyUnfinishedCode(CreateSource(statement));
    }

    /// <summary>
    /// Verifies that an initializer with a missing brace is not reported when its written code stands on one line and nothing ends that line before the closing brace, and that neither a brace in its place nor a missing one is reported
    /// </summary>
    /// <param name="statement">The unfinished statement, with the code behind it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-007")]
    [DataRow("var a = new[] { 1, 2 /* c */;", DisplayName = "A comment on the line of the unclosed initializer")]
    [DataRow("int[,] a = { { 1, 2 }, { 3, 4 };", DisplayName = "Rows on one line")]
    [DataRow("var a = new[]\n        { 1, 2;", DisplayName = "A line break in front of the opening brace")]
    [DataRow("int[] a = {\n        return;", DisplayName = "The brace of a declaration that ends its line")]
    [DataRow("var a = new[] 1, 2 };", DisplayName = "One line without the opening brace")]
    [DataRow("var a = new[]\n        1, 2 };", DisplayName = "A line break in front of the first element without the opening brace")]
    [DataRow("var a = new[] 1, 2 }\n        ;", DisplayName = "A line break behind the closing brace without the opening brace")]
    [DataRow("var a = new[]\n            1,\n            2\n        };", DisplayName = "A closing brace that starts its line without the opening brace")]
    [DataRow("var a = new[] 1,\n            2;", DisplayName = "Neither brace")]
    public async Task InitializerWithAMissingBraceIsNotReported(string statement)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(CreateSource(statement), endOfLine), static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        }
    }

    /// <summary>
    /// Verifies that an initializer the file ends in is not reported while the file ends on its line
    /// </summary>
    /// <param name="statement">The unfinished statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-007")]
    [DataRow("var a = new[] { 1,")]
    [DataRow("int[,] a = { { 1, 2 }, {")]
    [DataRow("var a = new int[] {")]
    public async Task InitializerWithoutAClosingBraceIsNotReportedWhenTheFileEndsOnItsLine(string statement)
    {
        await Verify($"class C {{ void M() {{ {statement}", static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the opening brace is reported when the file ends on a line below the unclosed initializer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-007")]
    public async Task InitializerWithoutAClosingBraceIsReportedWhenTheFileEndsOnALaterLine()
    {
        await VerifyUnfinishedCode("class C { void M() { var a = new[] {|RH5310:{|} 1, 2\n");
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