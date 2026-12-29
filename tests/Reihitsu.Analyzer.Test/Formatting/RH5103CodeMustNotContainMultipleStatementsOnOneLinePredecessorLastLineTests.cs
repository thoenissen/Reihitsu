using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer"/> and <see cref="RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider"/> for a statement that starts on the
/// line on which the statement in front of it ends, where that statement spans several lines
/// </summary>
[TestClass]
public class RH5103CodeMustNotContainMultipleStatementsOnOneLinePredecessorLastLineTests : BatchCodeFixTestsBase<RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer, RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the first RH5103-001 example: a statement is reported behind the statement of its own list in front of it, also
    /// across an empty statement, and neither behind a leading empty statement nor behind the last statement of another section
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    public async Task SpecExampleEveryStatementIsComparedWithThePredecessorInItsOwnList(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      M(); {|RH5103:M();|}
                                      M(); ; {|RH5103:M();|}
                                      ; M();
                                      switch (x)
                                      {
                                          case 1: M(); {|RH5103:break;|}
                                          case 2: break; case 3: M();
                                              break;
                                      }
                                  }

                                  void M()
                                  {
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the RH5103-001 example for a predecessor that spans several lines: the statement on its last line is reported,
    /// the statement on the line below it is not, and neither is one behind a comment that ends on a later line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    public async Task SpecExampleStatementOnThePredecessorsLastLineIsReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      M(1,
                                        2); {|RH5103:M(3, 4);|}
                                      M(5,
                                        6);
                                      M(7, 8);
                                      if (x > 0)
                                      {
                                      } {|RH5103:M(9, 10);|}
                                      if (x > 1)
                                          M(11, 12); {|RH5103:M(13, 14);|}
                                      var s = @"a
                                b"; {|RH5103:M(s.Length, 15);|}
                                      M(16, 17); /* a
                                      b */ M(18, 19);
                                      switch (x)
                                      {
                                          case 1: M(20,
                                                    21); {|RH5103:break;|}
                                      }
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the RH5103-003 example for a predecessor that spans several lines: each statement moves onto its own line in the
    /// column of its list, and no other line changes, for the single fixes and for one Fix All application
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-STMT-007")]
    public async Task SpecExampleFixMovesTheStatementBehindAPredecessorThatSpansLines(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      M(1,
                                        2); {|RH5103:M(3, 4);|}
                                      if (x > 0)
                                      {
                                      } {|RH5103:M(5, 6);|}
                                      var s = @"a
                                b"; {|RH5103:M(s.Length, 7);|}
                                      switch (x)
                                      {
                                          case 1: M(8,
                                                    9); {|RH5103:break;|}
                                      }
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void N(int x)
                                       {
                                           M(1,
                                             2);
                                           M(3, 4);
                                           if (x > 0)
                                           {
                                           }
                                           M(5, 6);
                                           var s = @"a
                                     b";
                                           M(s.Length, 7);
                                           switch (x)
                                           {
                                               case 1: M(8,
                                                         9);
                                                   break;
                                           }
                                       }

                                       void M(int a, int b)
                                       {
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5103-001 example: a <c>;</c> that is the statement of a label or the body of an <c>if</c> or a loop ends the
    /// statement in front, so the next statement is reported and the fix moves it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-003")]
    public async Task SpecExampleSemicolonThatEndsThePredecessorIsNoEmptyStatementOfTheList(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      L: ; {|RH5103:M();|}
                                      if (x > 1) ; {|RH5103:M();|}
                                      while (x > 2) ; {|RH5103:M();|}
                                      if (x > 3) goto L;
                                  }

                                  void M()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void N(int x)
                                       {
                                           L: ;
                                           M();
                                           if (x > 1) ;
                                           M();
                                           while (x > 2) ;
                                           M();
                                           if (x > 3) goto L;
                                       }

                                       void M()
                                       {
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a statement on the last line of its predecessor is reported and moved onto its own line in the column of
    /// the list, whatever kind of statement the predecessor is, under LF and CRLF
    /// </summary>
    /// <param name="predecessor">The statement in front, which spans several lines</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("Run(() =>\n        {\n        });", DisplayName = "Lambda argument")]
    [DataRow("do\n        {\n        } while (x > 0);", DisplayName = "Do loop")]
    [DataRow("try\n        {\n        }\n        finally\n        {\n        }", DisplayName = "Try statement")]
    [DataRow("void L()\n        {\n        }", DisplayName = "Local function")]
    [DataRow("{\n        }", DisplayName = "Block")]
    [DataRow("if (x > 0)\n            M();\n        else\n            M();", DisplayName = "If statement with an else clause")]
    [DataRow("var s = \"\"\"\n                a\n                \"\"\";", DisplayName = "Raw string literal")]
    [DataRow("L:\n        ;", DisplayName = "Labeled statement that ends with a semicolon")]
    [DataRow("while (x > 0)\n        ;", DisplayName = "Loop whose body is a semicolon")]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-003")]
    public async Task StatementBehindEveryKindOfPredecessorThatSpansLinesIsReportedAndFixed(string predecessor)
    {
        var source = $$"""
                       class C
                       {
                           void N(int x)
                           {
                               {{predecessor}} {|RH5103:M();|}
                           }

                           void M()
                           {
                           }

                           void Run(System.Action action)
                           {
                           }
                       }
                       """;
        var fixedSource = $$"""
                            class C
                            {
                                void N(int x)
                                {
                                    {{predecessor}}
                                    M();
                                }

                                void M()
                                {
                                }

                                void Run(System.Action action)
                                {
                                }
                            }
                            """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\n");
        await VerifyCodeFixWithEndOfLine(source, fixedSource, "\r\n");
    }

    /// <summary>
    /// Verifies the RH5103-004 example: an empty statement behind a predecessor that spans several lines, and one in a switch
    /// section, do not hide the later statement, and no fix is offered for it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-004")]
    public async Task SpecExampleEmptyStatementBehindAPredecessorThatSpansLinesWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      M(1,
                                        2); ; {|RH5103:M(3, 4);|}
                                      switch (x)
                                      {
                                          case 1:
                                              M(5, 6); ; {|RH5103:break;|}
                                      }
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a statement behind several empty statements is reported without a fix, behind a predecessor on one line, behind one
    /// that spans several lines, and in a switch section
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-004")]
    public async Task SeveralEmptyStatementsBetweenTwoStatementsDoNotHideTheLaterOne(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      M(1, 2); ;; {|RH5103:M(3, 4);|}
                                      M(5,
                                        6); ;; {|RH5103:M(7, 8);|}
                                      switch (x)
                                      {
                                          case 1:
                                              M(9,
                                                10); ;; {|RH5103:break;|}
                                      }
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a statement is not reported behind an empty statement when no other statement of its list ends on the line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    public async Task EmptyStatementOnALineOfItsOwnOrInFrontOfTheListIsNoPredecessor(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      M(1,
                                        2);
                                      ; M(3, 4);
                                      M(5,
                                        6); ;
                                      M(7, 8);
                                      switch (x)
                                      {
                                          case 1: ; break;
                                      }
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the first statement of a switch section is not reported on the line on which the last statement of the previous
    /// section ends, also when that statement spans several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    public async Task FirstStatementOfASectionIsNotReportedBehindThePreviousSectionsLastStatement(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      switch (x)
                                      {
                                          case 1:
                                              break; case 2: M(1, 2);
                                              break;
                                          case 3:
                                              goto
                                                  case 1; case 4: M(3, 4);
                                              break;
                                      }
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> and a <c>/** */</c> comment between the last line of the predecessor and the statement leave the
    /// statement reported without a fix, in a block and in a switch section, in every documentation mode, under LF and CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-004")]
    public async Task CommentInTheGapBehindAPredecessorThatSpansLinesWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      M(1,
                                        2); /* c */ {|RH5103:M(3, 4);|}
                                      M(5,
                                        6); /** c */ {|RH5103:M(7, 8);|}
                                      switch (x)
                                      {
                                          case 1:
                                              M(9,
                                                10); /* c */ {|RH5103:break;|}
                                      }
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(source);
    }

    /// <summary>
    /// Verifies that a comment on the first line of a predecessor that spans several lines does not withhold the fix, because the fix
    /// does not change that line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOnAnEarlierLineOfThePredecessorDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      M(1, // c
                                        2); {|RH5103:M(3, 4);|}
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void N(int x)
                                       {
                                           M(1, // c
                                             2);
                                           M(3, 4);
                                       }

                                       void M(int a, int b)
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on the line the statement shares with the end of its predecessor withholds the fix, whether it stands
    /// behind the statement or inside the predecessor, also when it starts on an earlier line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOnTheSharedLineWithholdsTheFixBehindAPredecessorThatSpansLines(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      M(1,
                                        2); {|RH5103:M(3, 4);|} // c
                                      M(5,
                                        /* c */ 6); {|RH5103:M(7, 8);|}
                                      M(9, 10 /* c
                                        d */); {|RH5103:M(11, 12);|}
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that a directive with disabled text inside the predecessor's argument list leaves the statement on its last line
    /// reported and fixed, with the directive and the disabled text unchanged
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-003")]
    public async Task DirectiveInsideThePredecessorDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      M(1,
                              #if NEVER
                                        2,
                              #endif
                                        3); {|RH5103:M(4, 5);|}
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void N(int x)
                                       {
                                           M(1,
                                   #if NEVER
                                             2,
                                   #endif
                                             3);
                                           M(4, 5);
                                       }

                                       void M(int a, int b)
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5103-005 example: in a block whose opening brace stands on the line on which the preceding statement starts, the
    /// statement is reported without a fix, also when the preceding statement ends on a later line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-001")]
    [Requirement("RH5103-005")]
    public async Task SpecExampleNoFixInABlockWhoseBraceIsOnTheLineOnWhichThePredecessorStarts(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void N()
                                  {
                                      Action a = () => { M(); {|RH5103:M();|} };
                                      Action b = () => { M(1,
                                                           2); {|RH5103:M();|} };
                                  }

                                  void O() { M(); {|RH5103:M();|} }

                                  void M()
                                  {
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix is withheld for the same reason in a method body and in the block of an <c>if</c> statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-005")]
    public async Task NoFixInAMethodBodyOrAnIfBlockWhoseBraceIsOnTheLineOnWhichThePredecessorStarts(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      if (x > 0) { M(1,
                                                     2); {|RH5103:M(3, 4);|} }
                                  }

                                  void O() { M(5,
                                               6); {|RH5103:M(7, 8);|} }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the other side of the condition: the fix is offered when another statement of the block stands on the line of the opening
    /// brace and the preceding statement starts on a later line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-003")]
    [Requirement("RH5103-005")]
    public async Task FixIsOfferedWhereThePredecessorStartsBelowTheLineOfTheOpeningBrace(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N() { M(1, 2);
                                      M(3,
                                        4); {|RH5103:M(5, 6);|}
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void N() { M(1, 2);
                                           M(3,
                                             4);
                                           M(5, 6);
                                       }

                                       void M(int a, int b)
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All application moves a reported statement that spans several lines, the reported statement on the last line
    /// of its block, and the reported statement behind it, as the single fixes do one after another
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-003")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllMovesAStatementInsideAndBehindAReportedStatementThatSpansLines(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void N(int x)
                                  {
                                      x++; {|RH5103:if (x > 0) {
                                          M(1,
                                            2); {|RH5103:x -= 2;|} }|} {|RH5103:x--;|}
                                  }

                                  void M(int a, int b)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void N(int x)
                                       {
                                           x++;
                                           if (x > 0) {
                                               M(1,
                                                 2);
                                               x -= 2; }
                                           x--;
                                       }

                                       void M(int a, int b)
                                       {
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a statement on the last line of a predecessor that holds a multi-line verbatim string, inside an interpolation of
    /// a non-verbatim interpolated string, is not reported when the code is compiled with C# 10
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-006")]
    public async Task StatementBehindAMultiLineStringInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  static int F(System.Func<int> f) => f();

                                  static int G(string s) => s.Length;

                                  string M() => $"a {F(() => { G(@"b
                                      c"); return 1; })} d";
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     static test =>
                            {
                                // The compiler rejects the line break in the interpolation with CS8967, and the analyzer still judges the code
                                test.CompilerDiagnostics = CompilerDiagnostics.None;
                                test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10));
                            });
    }

    /// <summary>
    /// Verifies that a statement on the last line of a predecessor that holds a multi-line verbatim string, inside an interpolation of
    /// a non-verbatim interpolated string, is reported when the code is compiled with C# 11
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5103-006")]
    public async Task StatementBehindAMultiLineStringInsideANonVerbatimInterpolationIsReportedFromCSharp11(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  static int F(System.Func<int> f) => f();

                                  static int G(string s) => s.Length;

                                  string M() => $"a {F(() => { G(@"b
                                      c"); {|RH5103:return 1;|} })} d";
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine),
                     test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    void N(int x)
                                    {
                                        M(1, 2); {|#0:M(3,
                                          4);|} {|#1:M(5, 6);|}
                                    }

                                    void M(int a, int b)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void N(int x)
                                     {
                                         M(1, 2);
                                         M(3,
                                           4);
                                         M(5, 6);
                                     }

                                     void M(int a, int b)
                                     {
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