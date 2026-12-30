using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer"/> and <see cref="RH5205StatementLambdaOpeningBraceShouldBeAlignedCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests : BatchCodeFixTestsBase<RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer, RH5205StatementLambdaOpeningBraceShouldBeAlignedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that an aligned simple statement lambda does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5205-001")]
    public async Task VerifyNoDiagnosticsWhenSimpleStatementLambdaBraceIsAligned()
    {
        const string testData = """
                                using System;

                                internal class Example
                                {
                                    internal void Method()
                                    {
                                        Func<object, object> projector = obj =>
                                                                         {
                                                                             return obj;
                                                                         };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an aligned parenthesized statement lambda does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5205-001")]
    public async Task VerifyNoDiagnosticsWhenParenthesizedStatementLambdaBraceIsAligned()
    {
        const string testData = """
                                using System;

                                internal class Example
                                {
                                    internal void Method()
                                    {
                                        Func<object, int, object> projector = (obj, index) =>
                                                                              {
                                                                                  return obj;
                                                                              };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that expression-bodied lambdas are ignored
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5205-001")]
    public async Task VerifyNoDiagnosticsWhenLambdaIsExpressionBodied()
    {
        const string testData = """
                                using System;

                                internal class Example
                                {
                                    internal void Method()
                                    {
                                        Func<object, object> projector = obj => obj;
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a misaligned simple statement lambda brace is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5205-001")]
    [Requirement("RH5205-002")]
    [Requirement("RH5205-003")]
    public async Task VerifySimpleStatementLambdaBraceMisalignmentIsDetectedAndFixed()
    {
        const string testData = """
                                using System;

                                internal class Example
                                {
                                    internal void Method()
                                    {
                                        Func<object, object> projector = obj =>
                                                                                 {|#0:{|}
                                                                                     return obj;
                                                                                 };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 internal class Example
                                 {
                                     internal void Method()
                                     {
                                         Func<object, object> projector = obj =>
                                                                          {
                                                                              return obj;
                                                                          };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a misaligned parenthesized statement lambda brace is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5205-001")]
    [Requirement("RH5205-002")]
    [Requirement("RH5205-003")]
    public async Task VerifyParenthesizedStatementLambdaBraceMisalignmentIsDetectedAndFixed()
    {
        const string testData = """
                                using System;

                                internal class Example
                                {
                                    internal void Method()
                                    {
                                        Func<object, int, object> projector = (obj, index) =>
                                                                                              {|#0:{|}
                                                                                                  return obj;
                                                                                              };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 internal class Example
                                 {
                                     internal void Method()
                                     {
                                         Func<object, int, object> projector = (obj, index) =>
                                                                               {
                                                                                   return obj;
                                                                               };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a misaligned async simple statement lambda brace is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5205-001")]
    [Requirement("RH5205-002")]
    [Requirement("RH5205-003")]
    public async Task VerifyAsyncSimpleStatementLambdaBraceMisalignmentIsDetectedAndFixed()
    {
        const string testData = """
                                using System;
                                using System.Threading.Tasks;

                                internal class Example
                                {
                                    internal void Method()
                                    {
                                        Func<object, Task<object>> projector = async obj =>
                                                                                           {|#0:{|}
                                                                                               return await Task.FromResult(obj);
                                                                                           };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;
                                 using System.Threading.Tasks;

                                 internal class Example
                                 {
                                     internal void Method()
                                     {
                                         Func<object, Task<object>> projector = async obj =>
                                                                                {
                                                                                    return await Task.FromResult(obj);
                                                                                };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a misaligned async parenthesized statement lambda brace is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5205-001")]
    [Requirement("RH5205-002")]
    [Requirement("RH5205-003")]
    public async Task VerifyAsyncParenthesizedStatementLambdaBraceMisalignmentIsDetectedAndFixed()
    {
        const string testData = """
                                using System;
                                using System.Threading.Tasks;

                                internal class Example
                                {
                                    internal void Method()
                                    {
                                        Func<object, int, Task<object>> projector = async (obj, index) =>
                                                                                                         {|#0:{|}
                                                                                                             return await Task.FromResult(obj);
                                                                                                         };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;
                                 using System.Threading.Tasks;

                                 internal class Example
                                 {
                                     internal void Method()
                                     {
                                         Func<object, int, Task<object>> projector = async (obj, index) =>
                                                                                     {
                                                                                         return await Task.FromResult(obj);
                                                                                     };
                                     }
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an opening brace on the line of the arrow is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5205-001")]
    public async Task VerifyNoDiagnosticsWhenBraceIsOnArrowLine()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    internal void Method()
                                    {
                                        Func<int, int> value = x => {
                                            return x;
                                        };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the fix aligns the lambda body under CRLF line endings and keeps them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5205-001")]
    [Requirement("RH5205-002")]
    [Requirement("RH5205-003")]
    public async Task VerifyParenthesizedLambdaBraceIsFixedWithCrLf()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    internal void Method()
                                    {
                                        Func<int, int> value = (x) =>
                                        {|#0:{|}
                                            return x;
                                        };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 internal class TestClass
                                 {
                                     internal void Method()
                                     {
                                         Func<int, int> value = (x) =>
                                                                {
                                                                    return x;
                                                                };
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a lambda that carries an attribute list of its own is reported, and no code fix
    /// is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5205-004")]
    public async Task NoFixIsOfferedForALambdaWithAnAttributeList()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> c = [Obsolete] (x) =>
                                        {|RH5205:{|}
                                            return x;
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the fix, which lays out its result through the formatter, is not offered in a file with a syntax error,
    /// while the diagnostic is still reported, and that it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              using System;

                              internal class Example
                              {
                                  internal void Method()
                                  {
                                      Action outer = () =>
                                      {
                                          Func<object, object> inner = obj =>
                                          {
                                              return obj;
                                          };
                                      };
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies that a lambda block brace behind a comment that starts its line outside the column of the lambda is reported, although the brace behind the comment reaches that column, and that the code fix is withheld or lays the line out in one pass
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5205-001")]
    [Requirement("SHARED-COMMENT-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyBraceBehindMisplacedLeadingCommentIsReported(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> f = x =>
                                                   /* b */ {|RH5205:{|}
                                                               return x;
                                                           };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> f = x =>
                                                            /* b */ {
                                                                return x;
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixIsWithheldOrProducesOneOf(ConvertEndOfLine(testData, endOfLine), true, ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix, which formats the misaligned lambda, aligns the block of an anonymous method inside the lambda's body under <c>delegate</c>, measured after the lambda's block moved
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-INDENT-031")]
    public async Task VerifyFixAlignsTheBlockOfAnAnonymousMethodInTheLambdaBodyUnderDelegate(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    object M(System.Func<object> f)
                                    {
                                        return M(() =>
                                            {|RH5205:{|}
                                                return M(delegate { return 1; });
                                            });
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     object M(System.Func<object> f)
                                     {
                                         return M(() =>
                                                  {
                                                      return M(delegate
                                                               {
                                                                   return 1;
                                                               });
                                                  });
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which formats the misaligned lambda, puts a comment in front of the closing brace of an interpolation of a regular interpolated string in the lambda's body in the column of that brace
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-INDENT-006")]
    public async Task VerifyFixPutsACommentInFrontOfTheClosingBraceOfARegularInterpolationInTheBraceColumn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    string N(System.Func<string> f, int a)
                                    {
                                        return N(() =>
                                            {|RH5205:{|}
                                                return $"{
                                                    a
                                                    // f
                                                    }";
                                            }, a);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     string N(System.Func<string> f, int a)
                                     {
                                         return N(() =>
                                                  {
                                                      return $"{
                                                          a

                                                          // f
                                                          }";
                                                  }, a);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which formats the lambda, joins an arrow written below the parameter onto the parameter's line,
    /// as whole-document formatting does, and aligns the block under the parameter
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5205-003")]
    [Requirement("FMT-BREAK-041")]
    public async Task VerifyFixJoinsAnArrowWrittenBelowTheParameter(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> h = x
                                            =>
                                            {|RH5205:{|}
                                                return x;
                                            };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> h = x =>
                                                            {
                                                                return x;
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is withheld for a lambda with a comment in front of its arrow, which the formatter refuses as
    /// unsupported, while the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-017")]
    public async Task NoFixIsOfferedForALambdaWithACommentInFrontOfItsArrow()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> h = x // c
                                            =>
                                            {|RH5205:{|}
                                                return x;
                                            };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the fix, which formats the misaligned lambda, keeps the opening parenthesis of a wrapped parenthesized pattern
    /// that a <c>case</c> label in the lambda's body introduces on the label's line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-BREAK-022")]
    public async Task VerifyFixKeepsTheParenthesisOfAPatternACaseLabelInTheLambdaBodyIntroduces(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> projector = obj =>
                                                                                          {|RH5205:{|}
                                                                                              switch (obj)
                                                                                              {
                                                                                                  case (1 or
                                                                                                        2):
                                                                                                      return 1;
                                                                                              }

                                                                                              return 0;
                                                                                          };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> projector = obj =>
                                                                    {
                                                                        switch (obj)
                                                                        {
                                                                            case (
                                                                                     1
                                                                                     or 2
                                                                                 ):
                                                                                {
                                                                                    return 1;
                                                                                }
                                                                        }

                                                                        return 0;
                                                                    };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which formats the misaligned lambda, writes one space behind the <c>case</c> keyword of a label in
    /// the lambda's body, as formatting the document does
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-SPACE-033")]
    public async Task VerifyFixWritesTheSpaceBehindCaseInTheLambdaBody(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> a = s =>
                                            {|RH5205:{|}
                                                switch (s)
                                                {
                                                    case"x":
                                                        break;
                                                }
                                            };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<string> a = s =>
                                                            {
                                                                switch (s)
                                                                {
                                                                    case "x":
                                                                        break;
                                                                }
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change example: the fix lays out the lambda as the formatter does, so a switch section behind a section
    /// that ends with a closing brace gets the blank line in front of it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5205-003")]
    [Requirement("FMT-BLANK-025")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixSeparatesSwitchSectionBehindClosingBraceInLambda(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> a = x =>
                                            {|#0:{|}
                                                switch (x)
                                                {
                                                    case 1:
                                                        {
                                                            x++;

                                                            break;
                                                        }
                                                    default:
                                                        {
                                                            x--;

                                                            break;
                                                        }
                                                }
                                            };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<int> a = x =>
                                                         {
                                                             switch (x)
                                                             {
                                                                 case 1:
                                                                     {
                                                                         x++;

                                                                         break;
                                                                     }

                                                                 default:
                                                                     {
                                                                         x--;

                                                                         break;
                                                                     }
                                                             }
                                                         };
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     Diagnostics(RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix, which formats the misaligned lambda, braces the unbraced body of a loop in the lambda's block as
    /// whole-document formatting does
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-STRUCT-001")]
    public async Task VerifyFixBracesTheBodyOfALoopInTheLambdaBlock(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool a)
                                    {
                                        Action f = () =>
                                            {|RH5205:{|}
                                                while (a) a = false;
                                            };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool a)
                                     {
                                         Action f = () =>
                                                    {
                                                        while (a)
                                                        {
                                                            a = false;
                                                        }
                                                    };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which formats the misaligned lambda, leaves a switch section with a conditional directive inside
    /// a statement unbraced and braces the other section, as whole-document formatting does
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-SWITCH-010")]
    public async Task VerifyFixLeavesASwitchSectionWithAConditionalDirectiveInTheLambdaBlockUnbraced(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool a, int x)
                                    {
                                        Action f = () =>
                                            {|RH5205:{|}
                                                switch (x)
                                                {
                                                    case 1:
                                                        if (a)
                                                        {
                                #if DEBUG
                                                            M(a, 1);
                                #endif
                                                            M(a, 2);
                                                        }
                                                        break;
                                                    case 2:
                                                        M(a, 3);
                                                        break;
                                                }
                                            };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool a, int x)
                                     {
                                         Action f = () =>
                                                    {
                                                        switch (x)
                                                        {
                                                            case 1:
                                                                if (a)
                                                                {
                                 #if DEBUG
                                                             M(a, 1);
                                 #endif
                                                                    M(a, 2);
                                                                }
                                                                break;

                                                            case 2:
                                                                {
                                                                    M(a, 3);
                                                                }
                                                                break;
                                                        }
                                                    };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that in the body of a lambda the fix lays out, a directive in front of a switch section behind a section that ends with a
    /// closing brace gets the blank line on the side away from the code it is about
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-025")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixWritesTheBlankLinesNextToDirectivesBetweenSwitchSectionsInTheLambdaBody(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> a = x =>
                                            {|RH5205:{|}
                                                switch (x)
                                                {
                                                    case 1:
                                                        {
                                                            break;
                                                        }
                                #pragma warning disable CS0162
                                                    case 2:
                                                        {
                                                            break;
                                                        }
                                #pragma warning restore CS0162
                                                    default:
                                                        {
                                                            break;
                                                        }
                                                }
                                            };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<int> a = x =>
                                                         {
                                                             switch (x)
                                                             {
                                                                 case 1:
                                                                     {
                                                                         break;
                                                                     }

                                 #pragma warning disable CS0162
                                                                 case 2:
                                                                     {
                                                                         break;
                                                                     }
                                 #pragma warning restore CS0162

                                                                 default:
                                                                     {
                                                                         break;
                                                                     }
                                                             }
                                                         };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the directive lines in the body of a lambda the fix formats lose the whitespace at their end, a comment on such
    /// a line included, while the disabled text between them stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-CLEAN-011")]
    public async Task FixRemovesTheWhitespaceAtTheEndOfTheDirectiveLinesInTheLambdaBody(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a = () =>
                                            {|RH5205:{|}
                                #if NEVER···
                                                M();···
                                #endif···
                                #pragma warning disable CS0168 // c···
                                                M();
                                            };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action a = () =>
                                                    {
                                 #if NEVER
                                                 M();···
                                 #endif
                                 #pragma warning disable CS0168 // c
                                                        M();
                                                    };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testCode), ExpandWhitespaceMarkers(fixedCode), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix places a <c>///</c> comment below a blank line behind <c>{ /// one</c> with the code of the lambda
    /// </summary>
    /// <param name="endOfLine">Line ending of the source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPlacesADocumentationCommentBelowTheOneBehindTheBraceWithTheCode(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = x =>
                                        {|RH5205:{|} /// one

                                            /// lead
                                            var y = x;

                                            return y;
                                        };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> a = x =>
                                                            { /// one
                                                                /// lead
                                                                var y = x;

                                                                return y;
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix writes a comment in front of a local function inside the lambda as the formatter does: the comment
    /// documents nothing, so its text stays as written, an end tag behind the last content line included
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("FMT-DOC-003")]
    public async Task FixKeepsTheTextOfCommentsInFrontOfLocalFunctionsInsideTheLambda(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Action a = () =>
                                      {|RH5205:{|}
                                          /// <remarks>
                                          /// First line.
                                          /// Second line.</remarks>
                                          void L()
                                          {
                                          }

                                          /// <remarks>
                                          /// Text <b>bold
                                          /// still bold</b>
                                          /// </remarks>
                                          void N()
                                          {
                                          }

                                          L();
                                          N();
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
                                           Action a = () =>
                                                      {
                                                          /// <remarks>
                                                          /// First line.
                                                          /// Second line.</remarks>
                                                          void L()
                                                          {
                                                          }

                                                          /// <remarks>
                                                          /// Text <b>bold
                                                          /// still bold</b>
                                                          /// </remarks>
                                                          void N()
                                                          {
                                                          }

                                                          L();
                                                          N();
                                                      };
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the example of the change: the fix removes the whitespace at the end of the comments inside the lambda it aligns
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-CLEAN-012")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixRemovesTheWhitespaceAtTheEndOfTheCommentsInsideTheLambda(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a = () =>
                                            {|RH5205:{|}
                                                // one···
                                                M(); // two···
                                            };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action a = () =>
                                                    {
                                                        // one
                                                        M(); // two
                                                    };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData), endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All application lays out a lambda that starts on the line of the closing brace of another one, as the single fixes applied one after another do
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixAllLaysOutNeighbouringLambdasInOneApplication(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M(Action a, Action b)
                                  {
                                      M(() =>
                                      {|RH5205:{|}
                                          a();
                                      }, () =>
                                      {|RH5205:{|}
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
                                           M(() =>
                                             {
                                                 a();
                                             }, () =>
                                                {
                                                    b();
                                                });
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All application lays out the lambdas in the links of a chain, each of which starts on the line of the closing brace in front of it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-002")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task FixAllLaysOutLambdasInAChainInOneApplication(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  C Then(Action f) => this;

                                  void M(Action a, Action b)
                                  {
                                      Then(() =>
                                      {|RH5205:{|}
                                          a();
                                      }).Then(async () =>
                                      {|RH5205:{|}
                                          b();
                                      }).Then(() =>
                                      {|RH5205:{|}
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

                                       void M(Action a, Action b)
                                       {
                                           Then(() =>
                                                {
                                                    a();
                                                }).Then(async () =>
                                                        {
                                                            b();
                                                        }).Then(() =>
                                                                {
                                                                    a();
                                                                });
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                internal class Example
                                {
                                    internal void Method()
                                    {
                                        Action outer = () =>
                                        {|#0:{|}
                                            Func<object, object> inner = obj =>
                                            {|#1:{|}
                                                return obj;
                                            };
                                        };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 internal class Example
                                 {
                                     internal void Method()
                                     {
                                         Action outer = () =>
                                                        {
                                                            Func<object, object> inner = obj =>
                                                                                         {
                                                                                             return obj;
                                                                                         };
                                                        };
                                     }
                                 }
                                 """;

        // The outer lambda's misaligned brace is fixed by reformatting the whole outer lambda expression, whose
        // span fully contains the inner lambda flagged by the second diagnostic, so the batch fixer discards the
        // overlapping inner change while the outer rewrite already re-aligns the nested lambda's brace too
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}