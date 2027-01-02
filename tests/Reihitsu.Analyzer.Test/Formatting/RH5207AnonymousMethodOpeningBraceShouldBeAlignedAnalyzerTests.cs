using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer"/> and <see cref="RH5207AnonymousMethodOpeningBraceShouldBeAlignedCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzerTests : BatchCodeFixTestsBase<RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer, RH5207AnonymousMethodOpeningBraceShouldBeAlignedCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Verifies, under LF and CRLF, that a brace on the line of <c>delegate</c> and a brace that starts a line in another column are reported, and that the fix gives both the same layout
    /// </summary>
    /// <param name="start">Code in front of the anonymous method, whose last line is the line of the anonymous method</param>
    /// <param name="head">Modifiers, <c>delegate</c>, and parameter list</param>
    /// <param name="end">Code behind the closing brace</param>
    /// <param name="anchorOffset">Column of the anchor, counted from the start of the anonymous method</param>
    /// <param name="statement">Statement of the block</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixOfBothCauses(string start,
                                                    string head,
                                                    string end,
                                                    int anchorOffset,
                                                    string statement = "M();")
    {
        var indentation = new string(' ', start.Length - start.LastIndexOf('\n') - 1 + anchorOffset);
        var fixedSource = $"{start}{head}\n{indentation}{{\n{indentation}    {statement}\n{indentation}}}{end}";

        foreach (var gap in new[] { " ", "\n  " })
        {
            var source = $"{start}{head}{gap}{{|RH5207:{{|}}\n            {statement}\n        }}{end}";

            await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
            await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
        }
    }

    /// <summary>
    /// Verifies that the brace of an anonymous method in the given member is reported and its block is laid out under
    /// <c>delegate</c>
    /// </summary>
    /// <param name="prefix">Code in front of the anonymous method, from the start of its member</param>
    /// <param name="suffix">Code behind the anonymous method, up to the end of its member</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyBlockIsPutUnderDelegate(string prefix, string suffix)
    {
        const string start = "using System;\nusing System.Collections.Generic;\nusing System.Linq;\n\nclass C\n{\n    event Func<int> E;\n\n    C(Func<int> f) { }\n\n    static int F(Func<int> f) => f();\n\n    C Then(Func<int> f) => this;\n\n    ";

        await VerifyFixOfBothCauses(start + prefix, "delegate", suffix + "\n}", 0, "return 1;");
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the spec example: a brace in another column than the anchor and a brace on the line of the token in front of it are reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("RH5207-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleBraceInAnotherColumnOrOnTheLineInFrontIsReported(string endOfLine)
    {
        const string source = """
                              using System;
                              using System.Threading.Tasks;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate
                                      {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int> b = static delegate
                                                    {|RH5207:{|}
                                                        return 1;
                                                    };
                                      Func<Task<int>> c = static async delegate
                                                                       {|RH5207:{|}
                                                                           return await Task.FromResult(1);
                                                                       };
                                      Func<int> d = delegate {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int, int, int> e = delegate(int x,
                                                                       int y) {|RH5207:{|}
                                          return x + y;
                                      };
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: a brace that starts its line in the column of the anchor is not reported, whatever the modifiers and wherever the statements and the closing brace stand
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleBraceInTheAnchorColumnIsNotReported(string endOfLine)
    {
        const string source = """
                              using System;
                              using System.Threading.Tasks;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate
                                                    {
                                                        return 1;
                                                    };
                                      Func<int> b = static delegate
                                                           {
                                                               return 1;
                                                           };
                                      Func<Task<int>> c = static async delegate
                                                                 {
                                                                     return await Task.FromResult(1);
                                                                 };
                                      Func<Task<int>> d = async static delegate
                                                          {
                                                              return await Task.FromResult(1);
                                                          };
                                      Func<int> e = delegate
                                                    {
                                          return 1;
                                      };
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: a comment on the line of the brace is judged in place of the brace, and a brace behind the last line of a comment that spans lines is reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("SHARED-COMMENT-011")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleCommentsNextToTheBraceAreJudgedByTheLineTheyStart(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate
                                                    /* c */ {
                                                        return 1;
                                                    };
                                      Func<int> b = delegate
                                      /* c */ {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int> c = delegate // c
                                                    {
                                                        return 1;
                                                    };
                                      Func<int> d = delegate /* c */ {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int> e = delegate /* c
                                               d */ {|RH5207:{|}
                                                        return 1;
                                                    };
                                      Func<int> f = delegate
                                                    /* c
                                               d */ {|RH5207:{|}
                                                        return 1;
                                                    };
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that <c>/** */</c> comments next to the brace are judged like ordinary comments in every documentation mode, also behind a comment that starts in another column than the anchor
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("SHARED-COMMENT-011")]
    [Requirement("SHARED-COMMENT-012")]
    public async Task DocumentationCommentsNextToTheBraceAreJudgedLikeOrdinaryComments()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate
                                                    /** c */ {
                                                        return 1;
                                                    };
                                      Func<int> b = delegate
                                      /** c */ {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int> c = delegate /** c */ {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int> d = delegate /** c
                                               d */ {|RH5207:{|}
                                                        return 1;
                                                    };
                                      Func<int> e = delegate
                                                    /** c
                                               d */ {|RH5207:{|}
                                                        return 1;
                                                    };
                                      Func<int> f = delegate
                                      /** c
                                       d */         {|RH5207:{|}
                                                        return 1;
                                                    };
                                  }
                              }
                              """;

        await VerifyInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that a brace behind the last line of a comment that starts in another column than the anchor is reported although the brace stands in the column of the anchor
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("SHARED-COMMENT-012")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task BraceBehindCommentThatSpansLinesFromAnotherColumnIsReported(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> before = delegate
                                      /* c
                                       d */              {|RH5207:{|}
                                                             return 1;
                                                         };
                                      Func<int> tail = delegate /* c
                                       d */            {|RH5207:{|}
                                                           return 1;
                                                       };
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the column of the anchor is the one it has as written, also where a line break, a parameter list that spans lines, or a comment stands next to it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task BraceBelowDelegateOnALineOfItsOwnIsNotReported(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = static
                                          delegate
                                          {
                                              return 1;
                                          };
                                      Func<int, int, int> b = delegate(int x,
                                                                       int y)
                                                              {
                                                                  return x + y;
                                                              };
                                      Func<int> c = /* c */ delegate
                                                            {
                                                                return 1;
                                                            };
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a directive or excluded code between <c>delegate</c> and a brace in the column of the anchor does not make the analyzer report the brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task BraceInTheAnchorColumnBehindDirectiveIsNotReported(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate
                              #pragma warning disable CS0168
                                                    {
                                                        return 1;
                                                    };
                                      Func<int> b = delegate
                              #if X
                                      {
                              #else
                                                    {
                              #endif
                                                        return 1;
                                                    };
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: a block on one line is not reported, on the line of <c>delegate</c> or below it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleBlockOnOneLineIsNotReported(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate { return 1; };
                                      Action b = delegate { };
                                      Func<int> c = delegate
                                      { return 1; };
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that an empty block on one line below <c>delegate</c> is not reported in another column than the anchor, nor behind a parameter list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task EmptyBlockOnOneLineBelowDelegateIsNotReported(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Action a = delegate
                                      { };
                                      Action<int> b = delegate(int x)
                                                                  { };
                                      Action<int> c = delegate(int x) { };
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: a block whose closing brace is on a later line is reported although a statement or a string stands next to its braces
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleBlockWithCodeNextToItsBracesIsReported(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate {|RH5207:{|} return 1;
                                      };
                                      Func<int> b = delegate {|RH5207:{|}
                                          return 1; };
                                      Func<string> c = delegate {|RH5207:{|} return @"a
                              b"; };
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a block is reported when the only line break between its braces lies inside a comment, and an empty block when its closing brace is on the next line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task BlockWhoseOnlyLineBreakIsInACommentIsReported(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Action a = delegate {|RH5207:{|} /* a
                                          b */ };
                                      Action b = delegate {|RH5207:{|}
                                      };
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the block of a lambda is not reported, on the line of the arrow or in another column than the lambda
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task LambdaBlockIsNotReported()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = () => {
                                          return 1;
                                      };
                                      Func<int> b = static () =>
                                      {
                                          return 1;
                                      };
                                      Func<int, int> c = x =>
                                      {
                                          return x;
                                      };
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies that an anonymous method whose block is missing is not reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task MissingBlockIsNotReported(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate;
                                      Func<int> b = delegate
                                      ;
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies the spec example: the fix puts the braces into the column of the anchor and moves the block with them, one by one and with one Fix All application
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixLaysOutTheAnonymousMethod(string endOfLine)
    {
        const string source = """
                              using System;
                              using System.Threading.Tasks;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate
                                      {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int> b = static delegate {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<Task<int>> c = async delegate
                                                                {|RH5207:{|}
                                                                    return await Task.FromResult(1);
                                                                };
                                      Func<int, int, int> d = delegate(int x,
                                                                       int y) {|RH5207:{|}
                                          return x + y;
                                      };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;
                                   using System.Threading.Tasks;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int> a = delegate
                                                         {
                                                             return 1;
                                                         };
                                           Func<int> b = static delegate
                                                                {
                                                                    return 1;
                                                                };
                                           Func<Task<int>> c = async delegate
                                                               {
                                                                   return await Task.FromResult(1);
                                                               };
                                           Func<int, int, int> d = delegate(int x,
                                                                            int y)
                                                                   {
                                                                       return x + y;
                                                                   };
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: the statements in the block are formatted, and the code around the anonymous method stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixKeepsTheCodeAroundTheAnonymousMethod(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  int F(Func<int> f) => f();

                                  int M()
                                  {
                                      var  a = 1;
                                      return  F(delegate {|RH5207:{|}
                                          var  b = 2;
                                          return b;
                                      });
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       int F(Func<int> f) => f();

                                       int M()
                                       {
                                           var  a = 1;
                                           return  F(delegate
                                                     {
                                                         var b = 2;

                                                         return b;
                                                     });
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: directives between <c>delegate</c> and the brace and inside the block keep their lines, as does the excluded code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [Requirement("SHARED-DIAG-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixKeepsDirectivesAndExcludedCode(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate
                              #pragma warning disable CS0168
                                      {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int> b = delegate {|RH5207:{|}
                              #if X
                                          Console.WriteLine();
                              #endif
                                          return 1;
                                      };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int> a = delegate
                                   #pragma warning disable CS0168
                                                         {
                                                             return 1;
                                                         };
                                           Func<int> b = delegate
                                                         {
                                   #if X
                                               Console.WriteLine();
                                   #endif
                                                             return 1;
                                                         };
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a block that holds a <c>#region</c> is reported, and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleNoFixIsOfferedForARegionInsideTheBlock(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate
                                      {|RH5207:{|}
                                          #region R
                                          return 1;
                                          #endregion
                                      };
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: one Fix All application lays out an anonymous method that starts on the line of the closing brace of another one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleFixAllLaysOutNeighbouringArguments(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M(Action a, Action b)
                                  {
                                      M(delegate
                                      {|RH5207:{|}
                                          a();
                                      }, delegate
                                      {|RH5207:{|}
                                          b();
                                      });
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M(Action a, Action b)
                                       {
                                           M(delegate
                                             {
                                                 a();
                                             }, delegate
                                                {
                                                    b();
                                                });
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the spec example: a comment behind the brace or between <c>delegate</c> and the brace on that line keeps the fix from being offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [Requirement("SHARED-FIX-010")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task SpecExampleNoFixIsOfferedForACommentOnTheLineTheFixSplits(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate {|RH5207:{|} // c
                                          return 1;
                                      };
                                      Func<int> b = delegate /* c */ {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int> c = delegate /* c
                                                    d */ {|RH5207:{|}
                                          return 1;
                                      };
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that no code fix is offered for a brace behind the last line of a comment that spans lines, nor where the fix would split the line of a comment in front of <c>delegate</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [Requirement("SHARED-FIX-010")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedForBracesBehindCommentsThatSpanLinesOrForACommentInFrontOfDelegate(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate
                                      /* c
                                       d */         {|RH5207:{|}
                                                        return 1;
                                                    };
                                      Func<int> b = delegate /* c
                                       d */         {|RH5207:{|}
                                                        return 1;
                                                    };
                                      Func<int> c = /* c */ delegate {|RH5207:{|}
                                          return 1;
                                      };
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a brace behind a <c>#region</c> is reported and that no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task NoFixIsOfferedForARegionInFrontOfTheBrace(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate
                                      #region R
                                      {|RH5207:{|}
                                          return 1;
                                      };
                                      #endregion
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that one Fix All application lays out three anonymous methods in the links of a chain, each of which starts on the line of the closing brace in front of it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixAllLaysOutThreeAnonymousMethodsInAChain(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  C Then(Action f) => this;

                                  void M(Action a)
                                  {
                                      Then(delegate
                                      {|RH5207:{|}
                                          a();
                                      }).Then(delegate
                                      {|RH5207:{|}
                                          a();
                                      }).Then(delegate {|RH5207:{|}
                                          a();
                                      });
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       C Then(Action f) => this;

                                       void M(Action a)
                                       {
                                           Then(delegate
                                                {
                                                    a();
                                                }).Then(delegate
                                                        {
                                                            a();
                                                        }).Then(delegate
                                                                {
                                                                    a();
                                                                });
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that only the block that spans lines is reported and laid out when a block on one line stands in front of it on the same line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-002")]
    [Requirement("RH5207-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixLeavesABlockOnOneLineInFrontOfTheReportedOne(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M(Action a, Action b)
                                  {
                                      M(delegate { a(); }, delegate {|RH5207:{|}
                                          b();
                                      });
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M(Action a, Action b)
                                       {
                                           M(delegate { a(); }, delegate
                                                                {
                                                                    b();
                                                                });
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix puts both braces on lines of their own when a statement stands next to one of them, and keeps the text of a string that spans lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixPutsCodeNextToTheBracesOnLinesOfItsOwn(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate {|RH5207:{|} return 1;
                                      };
                                      Func<int> b = delegate {|RH5207:{|}
                                          return 1; };
                                      Func<string> c = delegate {|RH5207:{|} return @"a
                              b"; };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int> a = delegate
                                                         {
                                                             return 1;
                                                         };
                                           Func<int> b = delegate
                                                         {
                                                             return 1;
                                                         };
                                           Func<string> c = delegate
                                                            {
                                                                return @"a
                                   b";
                                                            };
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered and keeps the comments where it only moves their lines: behind <c>delegate</c>, on a line of their own, in front of the brace, behind a statement, and behind the closing brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [Requirement("SHARED-COMMENT-011")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixKeepsCommentsOnLinesItOnlyMoves(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate // c
                                      {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int> b = delegate
                                      // c
                                      {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int> c = delegate
                                      /* c */ {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int> d = delegate
                                      {|RH5207:{|}
                                          return 1; // c
                                      } /* d */;
                                      Func<int> e = /* c */ delegate
                                      {|RH5207:{|}
                                          return 1;
                                      };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int> a = delegate // c
                                                         {
                                                             return 1;
                                                         };
                                           Func<int> b = delegate

                                                         // c
                                                         {
                                                             return 1;
                                                         };
                                           Func<int> c = delegate
                                                         /* c */ {
                                                             return 1;
                                                         };
                                           Func<int> d = delegate
                                                         {
                                                             return 1; // c
                                                         } /* d */;
                                           Func<int> e = /* c */ delegate
                                                                 {
                                                                     return 1;
                                                                 };
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix moves only the active brace and the active statements where conditional directives hold a brace of another build, stand in front of the brace, or stand inside the block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [Requirement("SHARED-DIAG-008")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixKeepsConditionalDirectivesAroundTheBraceAndInsideTheBlock(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate
                              #if X
                                      {
                              #else
                                      {|RH5207:{|}
                              #endif
                                          return 1;
                                      };
                                      Func<int> b = delegate
                              #if X
                                      // c
                              #endif
                                      {|RH5207:{|}
                                          return 1;
                                      };
                                      Func<int> c = delegate
                                      {|RH5207:{|}
                              #if X
                                          return 2;
                              #else
                                          return 1;
                              #endif
                                      };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int> a = delegate
                                   #if X
                                           {
                                   #else
                                                         {
                                   #endif
                                                             return 1;
                                                         };
                                           Func<int> b = delegate
                                   #if X
                                           // c
                                   #endif
                                                         {
                                                             return 1;
                                                         };
                                           Func<int> c = delegate
                                                         {
                                   #if X
                                               return 2;
                                   #else
                                                             return 1;
                                   #endif
                                                         };
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix lays out the modifiers of the anonymous method as well: <c>delegate</c> is joined onto the line of its modifier, and the brace follows the column the anchor has there
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-004")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixJoinsAModifierAndDelegateOnSeparateLines(string endOfLine)
    {
        const string source = """
                              using System;
                              using System.Threading.Tasks;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = static
                                          delegate {|RH5207:{|}
                                              return 1;
                                          };
                                      Func<Task> b = async
                                          delegate {|RH5207:{|}
                                              await Task.Yield();
                                          };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;
                                   using System.Threading.Tasks;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int> a = static delegate
                                                                {
                                                                    return 1;
                                                                };
                                           Func<Task> b = async delegate
                                                          {
                                                              await Task.Yield();
                                                          };
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix puts the block under <c>async</c>, otherwise under <c>delegate</c>, for every combination of modifiers and for a parameter list
    /// </summary>
    /// <param name="head">Modifiers, <c>delegate</c>, and parameter list</param>
    /// <param name="anchorOffset">Column of the anchor, counted from the start of the anonymous method</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("RH5207-004")]
    [DataRow("delegate", 0)]
    [DataRow("delegate()", 0)]
    [DataRow("static delegate", 7)]
    [DataRow("async delegate", 0)]
    [DataRow("static async delegate", 7)]
    [DataRow("async static delegate", 0)]
    [DataRow("async static delegate()", 0)]
    public async Task FixPutsTheBlockUnderTheAnchorOfEveryCombinationOfModifiers(string head, int anchorOffset)
    {
        const string start = "using System;\nusing System.Threading.Tasks;\n\nclass C\n{\n    static void M()\n    {\n        Action a = ";
        const string end = ";\n    }\n}";

        await VerifyFixOfBothCauses(start, head, end, anchorOffset);
    }

    /// <summary>
    /// Verifies that the brace is reported and the block is laid out under <c>delegate</c> when the initializer, the expression
    /// body, or the constructor initializer of a declaration holds the anonymous method
    /// </summary>
    /// <param name="prefix">Code in front of the anonymous method, from the start of its member</param>
    /// <param name="suffix">Code behind the anonymous method, up to the end of its member</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("RH5207-004")]
    [DataRow("Func<int> _f = ", ";", DisplayName = "field")]
    [DataRow("Func<int> P { get; } = ", ";", DisplayName = "property initializer")]
    [DataRow("Func<int> P => ", ";", DisplayName = "expression body")]
    [DataRow("C(int x) : this(", ") { }", DisplayName = "constructor initializer")]
    [DataRow("class D() : C(", ");", DisplayName = "primary constructor base argument")]
    public async Task FixPutsTheBlockUnderDelegateInADeclaration(string prefix, string suffix)
    {
        await VerifyBlockIsPutUnderDelegate(prefix, suffix);
    }

    /// <summary>
    /// Verifies that the brace is reported and the block is laid out under <c>delegate</c> when a call, a cast, or a pair of
    /// parentheses holds the anonymous method
    /// </summary>
    /// <param name="prefix">Code in front of the anonymous method, from the start of its member</param>
    /// <param name="suffix">Code behind the anonymous method, up to the end of its member</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("RH5207-004")]
    [DataRow("Lazy<int> M() => new Lazy<int>(", ");", DisplayName = "constructor argument")]
    [DataRow("int M() => F(", ");", DisplayName = "argument")]
    [DataRow("C M() => Then(null).Then(", ").Then(null);", DisplayName = "chain link")]
    [DataRow("int M() => ((Func<int>)", ")();", DisplayName = "cast operand")]
    [DataRow("int M() => ((Func<int>)(", "))();", DisplayName = "parenthesized")]
    public async Task FixPutsTheBlockUnderDelegateInACallOrInParentheses(string prefix, string suffix)
    {
        await VerifyBlockIsPutUnderDelegate(prefix, suffix);
    }

    /// <summary>
    /// Verifies that the brace is reported and the block is laid out under <c>delegate</c> when an operator or another expression
    /// holds the anonymous method
    /// </summary>
    /// <param name="prefix">Code in front of the anonymous method, from the start of its member</param>
    /// <param name="suffix">Code behind the anonymous method, up to the end of its member</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("RH5207-004")]
    [DataRow("void M() { E += ", "; }", DisplayName = "compound assignment")]
    [DataRow("Func<int> M(bool x) => x ? ", " : null;", DisplayName = "conditional branch")]
    [DataRow("Func<int> M(int x) => x switch { 1 => ", ", _ => null };", DisplayName = "switch expression arm")]
    [DataRow("object M(int[] v) => from i in v where F(", ") > i select i;", DisplayName = "query clause")]
    [DataRow("Func<Func<int>> M() => () => ", ";", DisplayName = "lambda body")]
    [DataRow("Func<int> M(Func<int> g) => g ?? ", ";", DisplayName = "null-coalescing operand")]
    [DataRow("void M(Func<int> g) { g ??= ", "; }", DisplayName = "null-coalescing assignment")]
    public async Task FixPutsTheBlockUnderDelegateAsAnOperandOrAPartOfAnotherExpression(string prefix, string suffix)
    {
        await VerifyBlockIsPutUnderDelegate(prefix, suffix);
    }

    /// <summary>
    /// Verifies that the brace is reported and the block is laid out under <c>delegate</c> when a collection expression, an array
    /// initializer, or a tuple holds the anonymous method
    /// </summary>
    /// <param name="prefix">Code in front of the anonymous method, from the start of its member</param>
    /// <param name="suffix">Code behind the anonymous method, up to the end of its member</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("RH5207-004")]
    [DataRow("List<Func<int>> M() => [", "];", DisplayName = "collection element")]
    [DataRow("Func<int>[] M() => new Func<int>[] { ", " };", DisplayName = "array initializer element")]
    [DataRow("(int, Func<int>) M() => (1, ", ");", DisplayName = "tuple element")]
    public async Task FixPutsTheBlockUnderDelegateAsAnElement(string prefix, string suffix)
    {
        await VerifyBlockIsPutUnderDelegate(prefix, suffix);
    }

    /// <summary>
    /// Verifies that the brace is reported and the block is laid out under <c>delegate</c> when the header or the operand of a
    /// statement holds the anonymous method
    /// </summary>
    /// <param name="prefix">Code in front of the anonymous method, from the start of its member</param>
    /// <param name="suffix">Code behind the anonymous method, up to the end of its member</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("RH5207-004")]
    [DataRow("void M() { foreach (var c in $\"{F(", ")}\") { } }", DisplayName = "foreach header")]
    [DataRow("void M() { while (F(", ") > 1) { } }", DisplayName = "while header")]
    [DataRow("Func<int> M() { return ", "; }", DisplayName = "return")]
    [DataRow("IEnumerable<Func<int>> M() { yield return ", "; }", DisplayName = "yield return")]
    [DataRow("Func<int> M(int x) { switch (x) { default: return ", "; } }", DisplayName = "switch section")]
    public async Task FixPutsTheBlockUnderDelegateInAStatement(string prefix, string suffix)
    {
        await VerifyBlockIsPutUnderDelegate(prefix, suffix);
    }

    /// <summary>
    /// Verifies that the brace is reported and the block is laid out under <c>delegate</c> when the hole of an interpolated string
    /// holds the anonymous method
    /// </summary>
    /// <param name="prefix">Code in front of the anonymous method, from the start of its member</param>
    /// <param name="suffix">Code behind the anonymous method, up to the end of its member</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("RH5207-004")]
    [DataRow("string M() => $\"{F(", ")}\";", DisplayName = "regular string hole")]
    [DataRow("string M() => $@\"{F(", ")}\";", DisplayName = "verbatim string hole")]
    [DataRow("string M() => $\"\"\"{F(", ")}\"\"\";", DisplayName = "single-line raw string hole")]
    [DataRow("string M() => $\"\"\"\n                  {F(", ")}\n                  \"\"\";", DisplayName = "multi-line raw string hole")]
    public async Task FixPutsTheBlockUnderDelegateInAnInterpolationHole(string prefix, string suffix)
    {
        await VerifyBlockIsPutUnderDelegate(prefix, suffix);
    }

    /// <summary>
    /// Verifies that the fix, which lays out its result through the formatter, is not offered in a file with a syntax error, while the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate {
                                          return 1;
                                      };
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Action outer = delegate
                                      {|#0:{|}
                                          Func<int> inner = delegate {|#1:{|}
                                              return 1;
                                          };
                                      };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Action outer = delegate
                                                          {
                                                              Func<int> inner = delegate
                                                                                {
                                                                                    return 1;
                                                                                };
                                                          };
                                       }
                                   }
                                   """;

        // The fix of the outer anonymous method lays out the nested one with it
        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}