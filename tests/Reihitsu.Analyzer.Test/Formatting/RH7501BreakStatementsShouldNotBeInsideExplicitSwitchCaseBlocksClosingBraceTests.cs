using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider"/> on the text in front of the
/// closing brace of the block on the brace's line, where a comment withholds the fix
/// </summary>
[TestClass]
public class RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksClosingBraceTests : BatchCodeFixTestsBase<RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksAnalyzer, RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// Placeholder for the text from the end of the <c>break</c> keyword through the line of the block's closing brace
    /// </summary>
    private const string BreakToBracePlaceholder = "BREAK_TO_BRACE";

    /// <summary>
    /// Placeholder for the text from the end of the last statement of the block through the moved <c>break</c>
    /// </summary>
    private const string StatementToBreakPlaceholder = "STATEMENT_TO_BREAK";

    /// <summary>
    /// Source whose block ends in the text a test puts in for <see cref="BreakToBracePlaceholder"/>
    /// </summary>
    private const string SourceTemplate = """
                                          class C
                                          {
                                              void M(int x)
                                              {
                                                  switch (x)
                                                  {
                                                      case 1:
                                                          {
                                                              A();
                                                              {|RH7501:break|}BREAK_TO_BRACE
                                                  }
                                              }

                                              void A()
                                              {
                                              }
                                          }
                                          """;

    /// <summary>
    /// Fixed source whose section ends in the text a test puts in for <see cref="StatementToBreakPlaceholder"/>
    /// </summary>
    private const string FixedSourceTemplate = """
                                               class C
                                               {
                                                   void M(int x)
                                                   {
                                                       switch (x)
                                                       {
                                                           case 1:
                                                               {
                                                                   A();STATEMENT_TO_BREAK
                                                       }
                                                   }

                                                   void A()
                                                   {
                                                   }
                                               }
                                               """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies that a comment that begins on an earlier line and ends in front of the closing brace withholds the fix, whose
    /// result would hold only the end of the comment in front of the moved <c>break</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenACommentFromAnEarlierLineEndsInFrontOfTheClosingBrace(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var a = 0;

                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    a++;
                                                    {|RH7501:break|};
                                                /* a
                                 */ }
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment in front of the closing brace on the brace's line withholds the fix, whose result would hold the
    /// comment twice
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenACommentStandsInFrontOfTheClosingBraceOnItsLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var a = 0;

                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    a++;
                                                    {|RH7501:break|};
                                                /* a */ }
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: comments of every form in front of the closing brace on the brace's line leave the
    /// diagnostics as they are and withhold the fix in every documentation mode
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixForTheSpecificationExampleOfCommentsInFrontOfTheClosingBrace()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                /* end */ }

                                            case 2:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                /* end of
                                                   the block */ }

                                            case 3:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                /* end */ /* of the block */ }

                                            case 4:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                /* end
                                                   of */ /* the block */ }

                                            case 5:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                /** end */ }

                                            case 6:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                /** end of
                                                    the block */ }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedInEveryDocumentationMode(testCode);
    }

    /// <summary>
    /// Verifies that a comment in front of the closing brace on the brace's line withholds the fix, whatever its form, its column,
    /// and the text around it, in every documentation mode
    /// </summary>
    /// <param name="breakToBrace">Text from the end of the <c>break</c> keyword through the closing brace's line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(";\n                /*** a */ }")]
    [DataRow(";\n                /**/ }")]
    [DataRow(";\n                /** a */ }")]
    [DataRow(";\n                /* a */}")]
    [DataRow(";\n\n                /* a */ }")]
    [DataRow(";\n                // x\n                /* a */ }")]
    [DataRow(";\n                /* a */ } // b")]
    [DataRow(";\n/* a */ }")]
    [DataRow(";\n                /* a\n\n */ }")]
    [DataRow(";\n                /* a\n*/}")]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhateverCommentStandsInFrontOfTheClosingBrace(string breakToBrace)
    {
        await VerifyNoCodeFixIsOfferedBetweenBreakAndBrace(breakToBrace);
    }

    /// <summary>
    /// Verifies that a comment in front of the closing brace on the brace's line withholds the fix for a block that holds only the
    /// <c>break</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenACommentStandsInFrontOfTheClosingBraceOfABlockThatHoldsOnlyTheBreak(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    {|RH7501:break|};
                                                /* a */ }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix stays withheld where the <c>break</c> statement's semicolon, or a comment that starts on the
    /// <c>break</c> line, stands in front of the closing brace on its line
    /// </summary>
    /// <param name="breakToBrace">Text from the end of the <c>break</c> keyword through the closing brace's line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("; /* a\n */ }")]
    [DataRow("\n                ; }")]
    [DataRow("\n                ; /* a */ }")]
    [Requirement("RH7501-004")]
    public async Task NoCodeFixWhenTheBreakStatementOrACommentBehindItReachesTheLineOfTheClosingBrace(string breakToBrace)
    {
        await VerifyNoCodeFixIsOfferedBetweenBreakAndBrace(breakToBrace);
    }

    /// <summary>
    /// Verifies the specification example: a comment below the <c>break</c> that ends above the closing brace's line stays in the
    /// block and does not withhold the fix, in every documentation mode
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7501-004")]
    public async Task VerifySpecificationExampleOfCommentsThatEndAboveTheLineOfTheClosingBrace()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                /* end */
                                                }

                                            case 2:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                    /* end of
                                                       the block */
                                                }

                                            case 3:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                    /** end */
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 /* end */
                                                 }
                                                 break;

                                             case 2:
                                                 {
                                                     A();
                                                     /* end of
                                                        the block */
                                                 }
                                                 break;

                                             case 3:
                                                 {
                                                     A();
                                                     /** end */
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix stays offered where only whitespace, or nothing, stands in front of the closing brace on its line, and
    /// that the moved <c>break</c> starts with the same whitespace, in every documentation mode
    /// </summary>
    /// <param name="breakToBrace">Text from the end of the <c>break</c> keyword through the closing brace's line</param>
    /// <param name="statementToBreak">Expected text from the end of the statement in front of the <c>break</c> through the moved <c>break</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(";\n}", "\n}\nbreak;")]
    [DataRow(";\n                \f}", "\n                \f}\n                \fbreak;")]
    [DataRow(";\n                /// a\n                }", "\n                /// a\n                }\n                break;")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixIsOfferedWhenTheClosingBraceStartsItsLine(string breakToBrace, string statementToBreak)
    {
        await VerifyCodeFixInEveryDocumentationMode(SourceTemplate.Replace(BreakToBracePlaceholder, breakToBrace),
                                                    FixedSourceTemplate.Replace(StatementToBreakPlaceholder, statementToBreak));
    }

    /// <summary>
    /// Verifies that Fix All corrects only the section whose closing brace starts its line, and leaves the sections with a comment
    /// in front of the brace as written and reported
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyFixAllLeavesSectionsWithACommentInFrontOfTheClosingBraceUnchanged(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                /* a
                                 */ }

                                            case 2:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                }

                                            case 3:
                                                {
                                                    A();
                                                    {|RH7501:break|};
                                                /* a */ }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                     {|RH7501:break|};
                                                 /* a
                                  */ }

                                             case 2:
                                                 {
                                                     A();
                                                 }
                                                 break;

                                             case 3:
                                                 {
                                                     A();
                                                     {|RH7501:break|};
                                                 /* a */ }
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test =>
                     {
                         // The diagnostics whose fix is withheld stay and are marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that the <c>break</c> of a nested section is moved, while a comment in front of the closing brace of the enclosing
    /// section's block withholds the fix of the enclosing section
    /// </summary>
    /// <param name="endOfLine">Line break of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7501-004")]
    public async Task VerifyCodeFixMovesOnlyTheNestedBreakWhenACommentStandsInFrontOfTheOuterClosingBrace(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    switch (x)
                                                    {
                                                        case 2:
                                                            {
                                                                A();
                                                                {|RH7501:break|};
                                                            }
                                                    }

                                                    {|RH7501:break|};
                                                /* a */ }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     switch (x)
                                                     {
                                                         case 2:
                                                             {
                                                                 A();
                                                             }
                                                             break;
                                                     }

                                                     {|RH7501:break|};
                                                 /* a */ }
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        await VerifyEachFixAllApplicationWithEndOfLine([testCode, fixedCode], endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the <c>break</c> is reported and no code fix is offered for it, under LF and CRLF, both where documentation
    /// comments are parsed and where they are not
    /// </summary>
    /// <param name="breakToBrace">Text from the end of the <c>break</c> keyword through the closing brace's line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoCodeFixIsOfferedBetweenBreakAndBrace(string breakToBrace)
    {
        var source = SourceTemplate.Replace(BreakToBracePlaceholder, breakToBrace);

        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\n"), DocumentationMode.None);
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, "\r\n"), DocumentationMode.None);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    A();
                                                    {|#0:break|};
                                                /* first */
                                                }

                                            case 2:
                                                {
                                                    A();
                                                    {|#1:break|};
                                                    // second
                                                }
                                        }
                                    }

                                    void A()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         switch (x)
                                         {
                                             case 1:
                                                 {
                                                     A();
                                                 /* first */
                                                 }
                                                 break;

                                             case 2:
                                                 {
                                                     A();
                                                     // second
                                                 }
                                                 break;
                                         }
                                     }

                                     void A()
                                     {
                                     }
                                 }
                                 """;

        // Each section's fix replaces only its own section, so the batch fixer moves both breaks in one pass
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}