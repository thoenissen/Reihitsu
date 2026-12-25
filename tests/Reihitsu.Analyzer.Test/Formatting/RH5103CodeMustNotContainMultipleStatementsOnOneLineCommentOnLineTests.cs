using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider"/> in documents that hold a comment on
/// a line of code. The class covers the condition every code fix shares: a comment RH5104 reports withholds the fix when the fix
/// would change a line on which it stands, also where RH5104 is turned off, and any other comment does not
/// </summary>
[TestClass]
public class RH5103CodeMustNotContainMultipleStatementsOnOneLineCommentOnLineTests : BatchCodeFixTestsBase<RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer, RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a comment on the line the fix would split withholds the fix, and a comment on a line
    /// of its own or on a line the fix does not change does not, so Fix All corrects the last method only
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleFixAllCorrectsOnlyTheMethodWhoseCommentsStandOnOtherLines(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; /* note */ {|RH5103:if (a > 0) { }|}
                                  }

                                  void N(int a)
                                  {
                                      a++; {|RH5103:a += 2;|} // sum
                                  }

                                  void O(int a)
                                  {
                                      // difference
                                      a++; {|RH5103:a--;|}
                                      a += 3; // rest
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a)
                                       {
                                           a++; /* note */ {|RH5103:if (a > 0) { }|}
                                       }

                                       void N(int a)
                                       {
                                           a++; {|RH5103:a += 2;|} // sum
                                       }

                                       void O(int a)
                                       {
                                           // difference
                                           a++;
                                           a--;
                                           a += 3; // rest
                                       }
                                   }
                                   """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that the fix is offered once the comment behind the statements stands on a line of its own above them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleTheFixIsOfferedOnceTheCommentStandsAboveItsLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      // sum
                                      a++; {|RH5103:a += 2;|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           // sum
                                           a++;
                                           a += 2;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: comments for which RH5104 offers no fix of its own withhold the fix as well
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleCommentsRH5104ReportsWithoutAFixWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      /* c */ /* d
                                         e */ a++; {|RH5103:a--;|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a <c>#pragma warning disable RH5104</c> covers the comment, so RH5104 reports
    /// nothing, and no fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleACommentAPragmaCoversWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              #pragma warning disable RH5104
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; {|RH5103:a--;|} // both
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment in a type whose <c>[SuppressMessage]</c> attribute suppresses RH5104 withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentASuppressMessageAttributeCoversWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              using System.Diagnostics.CodeAnalysis;

                              [SuppressMessage("Layout", "RH5104")]
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|} // both
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment withholds the fix in front of the first statement of the line, inside a statement, between the
    /// statements, and behind the last one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentWithholdsTheFixWhereverItStandsOnTheLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      /* c */ a++; {|RH5103:b++;|}

                                      M(a, /* c */ b); {|RH5103:b++;|}

                                      a++; /* c */ {|RH5103:b++;|}

                                      a++; {|RH5103:b++;|} /* c */

                                      a++; {|RH5103:b++;|} // c
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment that spans lines stands on the line of code on which it starts and on the one on which it ends,
    /// and withholds the fix on both
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentThatSpansLinesWithholdsTheFixOnItsFirstAndOnItsLastLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|} /* c
                                      d */

                                      /* c
                                         d */ a--; {|RH5103:b--;|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>///</c> and a <c>/** */</c> comment that document nothing withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ADocumentationStyleCommentThatDocumentsNothingWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|} /// c

                                      /** d */ a--; {|RH5103:b--;|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that comments on lines of code above and below the line the fix splits, on the lines of the braces, and behind
    /// the member do not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentsOnOtherLinesDoNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  { // open
                                      int c = 0; // c

                                      a++; {|RH5103:b++;|}
                                      c++; /* d */
                                  } // close
                              } // end
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       { // open
                                           int c = 0; // c

                                           a++;
                                           b++;
                                           c++; /* d */
                                       } // close
                                   } // end
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on the line of a preprocessor directive, directly above the line the fix splits, does not
    /// withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentOnTheLineOfADirectiveDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                              #pragma warning disable CS0168 // c
                                      a++; {|RH5103:b++;|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                   #pragma warning disable CS0168 // c
                                           a++;
                                           b++;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on the line the fix splits does not withhold the fix inside an interpolated string that spans
    /// lines, where RH5104 does not report it, and does so inside one on a single line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentInsideAnInterpolatedStringThatSpansLinesDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """"
                              using System;

                              class C
                              {
                                  static int F(Action f) => 1;

                                  string M(int x) => $"""
                                      {F(() =>
                                      {
                                          x++; /* f */
                                          x++; {|RH5103:x--;|} /* g */
                                      })}
                                      """;

                                  string N(int x) => $"{F(() => { x++; {|RH5103:x--;|} /* h */ })}";
                              }
                              """";
        const string fixedSource = """"
                                   using System;

                                   class C
                                   {
                                       static int F(Action f) => 1;

                                       string M(int x) => $"""
                                           {F(() =>
                                           {
                                               x++; /* f */
                                               x++;
                                               x--; /* g */
                                           })}
                                           """;

                                       string N(int x) => $"{F(() => { x++; {|RH5103:x--;|} /* h */ })}";
                                   }
                                   """";

        await Verify(ConvertEndOfLine(source, endOfLine),
                     ConvertEndOfLine(fixedSource, endOfLine),
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that a comment withholds the fix in a project whose configuration turns RH5104 off, so that the statement is
    /// still reported after every fix that is offered has run
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentWithholdsTheFixWhereTheConfigurationTurnsRH5104Off()
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|} // both
                                  }
                              }
                              """;
        const string configuration = """
                                     root = true

                                     [*.cs]
                                     dotnet_diagnostic.RH5104.severity = none
                                     """;

        await Verify(source,
                     source,
                     test =>
                     {
                         test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", configuration));
                         test.FixedState.AnalyzerConfigFiles.Add(("/.editorconfig", configuration));
                     });
    }

    /// <summary>
    /// Verifies that a Fix All, at every scope, corrects the diagnostic of the document without a comment on its line and
    /// leaves the one of the document that holds such a comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task FixAllLeavesTheDiagnosticWithACommentInAnotherDocument()
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           a++;
                                           b++;
                                       }
                                   }
                                   """;
        const string otherSource = """
                                   class D
                                   {
                                       void M(int a, int b)
                                       {
                                           a++; {|RH5103:b++;|} // both
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherSource));
                         test.FixedState.Sources.Add(("/0/Test1.cs", otherSource));

                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        a += 3; // rest
                                        a++; {|#0:b++;|} {|#1:a--;|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(int a, int b)
                                     {
                                         a += 3; // rest
                                         a++;
                                         b++;
                                         a--;
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}