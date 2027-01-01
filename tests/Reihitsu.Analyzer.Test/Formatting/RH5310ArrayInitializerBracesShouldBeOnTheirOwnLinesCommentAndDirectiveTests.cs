using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for comments and directives in an array <see cref="RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixProvider"/> lays out, and for the fix they withhold
/// </summary>
[TestClass]
public class RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCommentAndDirectiveTests : BatchCodeFixTestsBase<RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer, RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Verifies that exactly the marked braces are reported, and that the given number of single fixes and one Fix All application
    /// each give the expected code, which is no longer reported, under LF and CRLF
    /// </summary>
    /// <param name="source">The source with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected code</param>
    /// <param name="applications">The number of single fixes, one for each array whose braces are reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFix(string source, string fixedSource, int applications)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine, applications);
        }
    }

    /// <summary>
    /// Verifies that exactly the marked braces are reported and that no code fix is offered for any of them, under LF and CRLF
    /// </summary>
    /// <param name="source">The source with markup for every expected diagnostic</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyWithheldFix(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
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
    /// Verifies that a comment and directives on lines of their own, and a comment behind an element on a line that only moves, do not withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    public async Task CommentsAndDirectivesOnLinesOfTheirOwnKeepTheirPlace()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var a = new[] {|RH5310:{|}
                                          // one
                                          1,
                                          2
                                      };
                                      var b = new[] {|RH5310:{|}
                              #pragma warning disable CS0618
                                          1, // first
                              #pragma warning restore CS0618
                                          2
                                      };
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
                                                       // one
                                                       1,
                                                       2
                                                   };
                                           var b = new[]
                                                   {
                                   #pragma warning disable CS0618
                                                       1, // first
                                   #pragma warning restore CS0618
                                                       2
                                                   };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies that a comment behind the brace of a creation, between the last element and the closing brace, and in front of a row's brace withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    public async Task CommentOnALineTheFixSplitsWithholdsIt()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var a = new[] {|RH5310:{|} // numbers
                                          1
                                      };
                                      var b = new[]
                                              {
                                                  1,
                                                  2 /* two */ {|RH5310:}|};
                                      int[,] c = {
                                                     /* row */ {|RH5310:{|} 3,
                                                                 4 {|RH5310:}|}
                                                 };
                                  }
                              }
                              """;

        await VerifyWithheldFix(source);
    }

    /// <summary>
    /// Verifies the blank line above a comment between two elements, in front of a row, and in front of a closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    public async Task CommentBehindAnElementOrARowGetsABlankLineAboveIt()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var a = new[] {|RH5310:{|}
                                          1,
                                          // two
                                          2
                                          // end
                                      };
                                      int[,] b = {|RH5310:{|} { 1, 2 },
                                                   // row
                                                   { 3, 4 } {|RH5310:}|};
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
                                                       1,

                                                       // two
                                                       2

                                                       // end
                                                   };
                                           int[,] b = {
                                                          { 1, 2 },

                                                          // row
                                                          { 3, 4 }
                                                      };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies a comment behind the brace of a declaration's initializer and one behind a last element without a comma
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    public async Task CommentOnALineTheFixDoesNotChangeDoesNotWithholdIt()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[] a = { // numbers
                                                    1 {|RH5310:}|};
                                      var b = new[] {|RH5310:{|}
                                          1,
                                          2 // two
                                      };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           int[] a = { // numbers
                                                         1
                                                     };
                                           var b = new[]
                                                   {
                                                       1,
                                                       2 // two
                                                   };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies that a comment behind a comma the fix would remove withholds it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    public async Task CommentBehindTheLastCommaWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var a = new[] {|RH5310:{|}
                                          1,
                                          2, // two
                                      };
                                  }
                              }
                              """;

        await VerifyWithheldFix(source);
    }

    /// <summary>
    /// Verifies that a region, a comment behind a cast, and a comment in front of a comma that starts a line withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    public async Task ShapeTheFormatterRefusesWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(int y)
                                  {
                                      int[] a = {|RH5310:{|} 1,
                              #region Two
                                                  2
                              #endregion // Two
                                                };
                                      int[] b = {|RH5310:{|} 1,
                                                  (int)
                                                  // c
                                                  y {|RH5310:}|};
                                      int[] c = {|RH5310:{|} 1
                                                  // c
                                                  , 2 {|RH5310:}|};
                                  }
                              }
                              """;

        await VerifyWithheldFix(source);
    }

    /// <summary>
    /// Verifies that a comment behind and one in front of the <c>=</c> of the declaration withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    public async Task MisplacedCommentInFrontOfTheArrayWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[] a =
                                          // c
                                          new[] {|RH5310:{|} 1,
                                                  2 {|RH5310:}|};
                                      int[] b
                                          // c
                                          = {|RH5310:{|} 1,
                                              2 {|RH5310:}|};
                                  }
                              }
                              """;

        await VerifyWithheldFix(source);
    }

    /// <summary>
    /// Verifies that a comment above an array creation that is an element does not withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    public async Task CommentInFrontOfAnElementThatIsAnArrayDoesNotWithholdTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int[][] a = {
                                                      // c
                                                      new[] {|RH5310:{|} 1,
                                                              2 {|RH5310:}|}
                                                  };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M()
                                       {
                                           int[][] a = {
                                                           // c
                                                           new[]
                                                           {
                                                               1,
                                                               2
                                                           }
                                                       };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 1);
    }

    /// <summary>
    /// Verifies every kind of comment on a line of its own directly behind the opening brace
    /// </summary>
    /// <param name="comment">The comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    [DataRow("/* c */")]
    [DataRow("/** c */")]
    [DataRow("// c")]
    [DataRow("/// c")]
    public async Task EveryCommentOnALineOfItsOwnBehindTheOpeningBraceStays(string comment)
    {
        await VerifyFix(CreateSource($"var a = new[] «\n            {comment}\n            1,\n            2\n        }};"),
                        CreateSource($"var a = new[]\n                {{\n                    {comment}\n                    1,\n                    2\n                }};"),
                        1);
    }

    /// <summary>
    /// Verifies that a comment in every gap next to a brace that leaves its line withholds the fix
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    [DataRow("var a = new[] /* c */ «\n            1, 2\n        };")]
    [DataRow("var a = new[] /** c */ «\n            1, 2\n        };")]
    [DataRow("var a = new[] « /* c */\n            1, 2\n        };")]
    [DataRow("var a = new[] « /* c */ 1,\n            2\n        };")]
    [DataRow("int[,] a = {\n            {\n                1\n            » /* c */, { 2 }\n        };")]
    [DataRow("int[,] a = {\n            {\n                1\n            », /* c */ { 2 }\n        };")]
    [DataRow("int[,] a = {\n            {\n                1\n            }, // c\n            { 2 } /* c */ »;")]
    [DataRow("var a = new[] « 1, /* x\n            y */ 2 »;")]
    [DataRow("int[] a = /* c */ « 1,\n            2 »;")]
    public async Task CommentOnALineTheFixChangesWithholdsIt(string statement)
    {
        await VerifyWithheldFix(CreateSource(statement));
    }

    /// <summary>
    /// Verifies that a comment on a line of its own between the creation and its opening brace, and one in front of a row, stay between the same two tokens, with the blank line above it that a comment behind a token that opens nothing gets
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    public async Task CommentBetweenTheCreationAndItsBraceStaysOnItsLine()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      var a = new[]
                                              // c
                                              {|RH5310:{|} 1,
                                                2 {|RH5310:}|};
                                      int[,] b = {
                                                     // row
                                                     {|RH5310:{|} 1,
                                                       2 {|RH5310:}|}
                                                 };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int y, string s)
                                       {
                                           var a = new[]

                                                   // c
                                                   {
                                                       1,
                                                       2
                                                   };
                                           int[,] b = {
                                                          // row
                                                          {
                                                              1,
                                                              2
                                                          }
                                                      };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies that the fix keeps conditional directives, leaves the text they disable as written, and keeps a comma behind the last active element in front of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    public async Task ConditionalDirectivesKeepTheirPlace()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      var a = new[] {|RH5310:{|}
                              #if true
                                          1,
                              #endif
                                          2
                                      };
                                      var b = new[] {|RH5310:{|}
                                          1,
                              #if false
                                          2
                              #endif
                                      };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int y, string s)
                                       {
                                           var a = new[]
                                                   {
                                   #if true
                                                       1,
                                   #endif
                                                       2
                                                   };
                                           var b = new[]
                                                   {
                                                       1,
                                   #if false
                                               2
                                   #endif
                                                   };
                                       }
                                   }
                                   """;

        await VerifyFix(source, fixedSource, 2);
    }

    /// <summary>
    /// Verifies that a region inside the array withholds the fix, because the formatter refuses it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    public async Task RegionDirectlyBehindTheOpeningBraceWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      var a = new[] {|RH5310:{|}
                              #region One
                                          1
                              #endregion // One
                                      };
                                  }
                              }
                              """;

        await VerifyWithheldFix(source);
    }

    /// <summary>
    /// Verifies that an array whose fix a comment withholds keeps its diagnostic and does not keep the other arrays from being fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5310-006")]
    public async Task FixAllSkipsOnlyTheArrayWhoseOwnFixIsWithheld()
    {
        const string source = """
                              class C
                              {
                                  void M(int y, string s)
                                  {
                                      var a = new[] {|RH5310:{|} // c
                                                  1
                                              };
                                      var b = new[] {|RH5310:{|} 1,
                                                      2 {|RH5310:}|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int y, string s)
                                       {
                                           var a = new[] {|RH5310:{|} // c
                                                       1
                                                   };
                                           var b = new[]
                                                   {
                                                       1,
                                                       2
                                                   };
                                       }
                                   }
                                   """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(source, endOfLine),
                         ConvertEndOfLine(fixedSource, endOfLine),
                         static test =>
                                {
                                    // The diagnostic whose fix is withheld stays and is marked in the expected source
                                    test.FixedState.MarkupHandling = MarkupMode.Allow;
                                    test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                    test.NumberOfFixAllIterations = 1;
                                });
        }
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
                                      var a = new[] {|#0:{|}
                                          // one
                                          1 {|#1:}|};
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
                                                       // one
                                                       1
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