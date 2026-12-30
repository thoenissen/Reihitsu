using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer"/> and <see cref="RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzerTests : BatchCodeFixTestsBase<RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer, RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: an arm behind a one-line arm, behind the closing brace of a multi-line arm, and behind a
    /// comment is reported on the whole arm, without the comma behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-001")]
    [Requirement("RH5117-003")]
    public async Task ArmOnTheLineOnWhichTheArmInFrontOfItEndsIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x, int y)
                                    {
                                        int a = x switch
                                                {
                                                    1 => 10, {|RH5117:2 => 20|},
                                                    _ => 0
                                                };
                                        int b = x switch
                                                {
                                                    1 => y switch
                                                         {
                                                             2 => 3,
                                                             _ => 4
                                                         }, {|RH5117:5 => 6|}, {|RH5117:_ => 0|}
                                                };
                                        int c = x switch
                                                {
                                                    1 => 10, /* two */ {|RH5117:2 => 20|},
                                                    _ => 0
                                                };

                                        return a + b + c;
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: in a switch expression written on one line, every arm but the first is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-001")]
    [Requirement("RH5117-003")]
    public async Task EveryArmButTheFirstOfASwitchExpressionOnOneLineIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch { 1 => 10, {|RH5117:2 => 20|}, {|RH5117:_ => 0|} };
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: an arm that shares its line only with the opening brace or with a comma that starts the
    /// line is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-001")]
    public async Task ArmBehindTheOpeningBraceOrBehindALeadingCommaIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        int a = x switch
                                                { 1 => 10,
                                                    _ => 0
                                                };
                                        int b = x switch
                                                {
                                                    1 => 10
                                                    , _ => 0
                                                };

                                        return a + b;
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that of two arms on a line that a comma starts, only the second one is reported: the arm in front of the first one
    /// ends on the line above
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-001")]
    public async Task OnlyTheArmBehindAnotherArmOfALineThatALeadingCommaStartsIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch
                                               {
                                                   1 => 2
                                                   , 3 => 4, {|RH5117:_ => 5|}
                                               };
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the only arm of a switch expression is not reported, on one line and over several, with and without a trailing
    /// comma
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-001")]
    public async Task SingleArmIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        int a = x switch { _ => 0 };
                                        int b = x switch { _ => 0, };
                                        int c = x switch
                                                {
                                                    _ => 0
                                                };

                                        return a + b + c;
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that an arm that starts behind another arm and ends on a later line is reported from its pattern to the last token
    /// of its result, and that the arm behind its last line is reported as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-001")]
    [Requirement("RH5117-003")]
    public async Task ReportedArmThatSpansLinesIsReportedToItsLastToken()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch
                                               {
                                                   1 => 10, {|RH5117:> 5
                                                            and < 9 when x > 6 => 20
                                                                                  + 1|}, {|RH5117:_ => 0|}
                                               };
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the other side of a comment between two arms: an arm behind a comment that ends on a later line, or below an end-of-
    /// line comment, starts on a later line than the arm in front of it ends and is not reported, while one behind a one-line
    /// comment of every kind is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-001")]
    public async Task ArmBehindACommentThatEndsOnALaterLineIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch
                                               {
                                                   1 => 10, /* two
                                                   */ 2 => 20, // three
                                                   3 => 30 /* four */, {|RH5117:4 => 40|}, /** five */ {|RH5117:5 => 50|},
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that an arm in front counts only in the same switch expression: the first arm of a nested switch expression is not
    /// reported on a line on which an arm of the outer one ends, and the arms of both are judged on their own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-001")]
    public async Task FirstArmOfANestedSwitchExpressionIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x, int y)
                                    {
                                        return x switch
                                               {
                                                   1 => 10, {|RH5117:2 => y switch { 3 => 4,
                                                                             5 => 6, {|RH5117:_ => 7|} }|},
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that arms on lines of their own are not reported, whatever stands between them: a comment line, a blank line, or a
    /// directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-001")]
    public async Task ArmsOnLinesOfTheirOwnAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch
                                               {
                                                   1 => 10,
                                                   // two
                                                   2 => 20,

                                                   3 => 30,
                                #pragma warning disable CS0162
                                                   4 => 40, // four
                                #pragma warning restore CS0162
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        await Verify(testCode);
        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the arms of a conditional branch are reported only in the build that compiles it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-001")]
    public async Task OnlyTheArmsOfTheActiveBranchAreReported()
    {
        const string withoutDebug = """
                                    class C
                                    {
                                        int M(int x)
                                        {
                                            return x switch
                                                   {
                                                       1 => 10, {|RH5117:2 => 20|},
                                    #if DEBUG
                                                       5 => 55, 6 => 66,
                                    #else
                                                       5 => 50, {|RH5117:6 => 60|},
                                    #endif
                                                       _ => 0
                                                   };
                                        }
                                    }
                                    """;
        const string withDebug = """
                                 class C
                                 {
                                     int M(int x)
                                     {
                                         return x switch
                                                {
                                                    1 => 10, {|RH5117:2 => 20|},
                                 #if DEBUG
                                                    5 => 55, {|RH5117:6 => 66|},
                                 #else
                                                    5 => 50, 6 => 60,
                                 #endif
                                                    _ => 0
                                                };
                                     }
                                 }
                                 """;

        await VerifyWithPreprocessorSymbols(withoutDebug);
        await VerifyWithPreprocessorSymbols(withDebug, "DEBUG");
    }

    /// <summary>
    /// Verifies the specification example: compiled with C# 10, an arm inside an interpolation of a non-verbatim interpolated string
    /// is not reported, while an arm around such a string is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-002")]
    public async Task ArmInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                class C
                                {
                                    string M(int x) => $"a {x switch { 1 => "one", _ => "other" }} b";

                                    string N(int x)
                                    {
                                        return x switch { 1 => $"{x}", {|RH5117:_ => "other"|} };
                                    }
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the specification example: compiled with C# 11, an arm inside an interpolation of a non-verbatim interpolated string
    /// is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-002")]
    public async Task ArmInsideANonVerbatimInterpolationIsReportedFromCSharp11()
    {
        const string testCode = """
                                class C
                                {
                                    string M(int x) => $"a {x switch { 1 => "one", {|RH5117:_ => "other"|} }} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies the specification example: an arm inside an interpolation of a verbatim interpolated string is reported with C# 10
    /// and with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-002")]
    public async Task ArmInsideAVerbatimInterpolationIsReportedInEveryLanguageVersion()
    {
        const string testCode = """
                                class C
                                {
                                    string M(int x) => $@"a {x switch { 1 => "one", {|RH5117:_ => "other"|} }} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies that before C# 11 a non-verbatim interpolation keeps the arms inside it from being reported at any depth, and only
    /// those: the arms of a verbatim interpolation around it are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-002")]
    public async Task NonVerbatimInterpolationAroundOrInsideAVerbatimOneDecidesBeforeCSharp11()
    {
        const string testCode = """
                                class C
                                {
                                    string M(int x) => $@"{x switch { 1 => $"{x switch { 2 => "a", _ => "b" }}", {|RH5117:_ => "c"|} }}";

                                    string N(int x) => $@"x {$"a {x switch { 1 => "one", _ => "other" }} b"} y";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the specification example: one application lays out every arm, an arm in another column included, and keeps the code
    /// of the arms, of the governing expression, and around the switch expression
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsTheCodeOfTheArmsAndOfTheGoverningExpression(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        int  a = (x+1) switch
                                                 {
                                                     1 => 1+2, {|RH5117:2 => 20|}, {|RH5117:3 => 30|},
                                                       _ => 0
                                                 };

                                        return a;
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int M(int x)
                                      {
                                          int  a = (x+1) switch
                                                   {
                                                       1 => 1+2,
                                                       2 => 20,
                                                       3 => 30,
                                                       _ => 0
                                                   };

                                          return a;
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 1);
    }

    /// <summary>
    /// Verifies the specification example: a switch expression on one line gets its braces and arms on lines of their own and keeps
    /// its trailing comma
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPutsTheBracesOfASwitchExpressionOnOneLineOnLinesOfTheirOwn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch { 1 => 10, {|RH5117:2 => 20|}, {|RH5117:_ => 0|}, };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int M(int x)
                                      {
                                          return x switch
                                                 {
                                                     1 => 10,
                                                     2 => 20,
                                                     _ => 0,
                                                 };
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 1);
    }

    /// <summary>
    /// Verifies the specification example: an arm that spans lines and has room moves as one piece, with the comment above it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixMovesAnArmThatSpansLinesAsOnePiece(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    Func<int> M(int x)
                                    {
                                        return x switch
                                        {
                                            // one
                                            1 => () =>
                                            {
                                                int  y = x;
                                                return y;
                                            }, {|RH5117:_ => null|}
                                        };
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      Func<int> M(int x)
                                      {
                                          return x switch
                                                 {
                                                     // one
                                                     1 => () =>
                                                     {
                                                         int  y = x;
                                                         return y;
                                                     },
                                                     _ => null
                                                 };
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: an arm whose later lines would land left of the statement when moved as one piece is
    /// formatted
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixFormatsAnArmThatWouldLandLeftOfItsStatement(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    Func<int> M(int x)
                                    {
                                        return x switch { 1 => () =>
                                        {
                                            int  y = x;
                                            return y;
                                        }, {|RH5117:_ => null|} };
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;

                                  class C
                                  {
                                      Func<int> M(int x)
                                      {
                                          return x switch
                                                 {
                                                     1 => () =>
                                                          {
                                                              int y = x;

                                                              return y;
                                                          },
                                                     _ => null
                                                 };
                                      }
                                  }
                                  """;

        await VerifyCodeFixWithEndOfLine(testCode, resultCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: one application of the fix to the outer switch expression leaves the one inside an arm as
    /// written, and its arm still reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixOfTheOuterSwitchExpressionLeavesTheInnerOneAsWritten(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x, int y)
                                    {
                                        return x switch
                                               {
                                                   1 => y switch { 2 => 3, {|RH5117:_ => 4|} }, {|RH5117:_ => 0|}
                                               };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int M(int x, int y)
                                      {
                                          return x switch
                                                 {
                                                     1 => y switch { 2 => 3, {|RH5117:_ => 4|} },
                                                     _ => 0
                                                 };
                                      }
                                  }
                                  """;

        await Verify(testCode);
        await Verify(resultCode);

        var result = await TryApplyCodeFixAtAsync(ConvertEndOfLine(RemoveMarkup(testCode), endOfLine),
                                                  RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId,
                                                  root => root.DescendantNodes()
                                                              .OfType<SwitchExpressionSyntax>()
                                                              .First()
                                                              .Arms
                                                              .Last()
                                                              .GetLocation()).ConfigureAwait(false);

        Assert.AreEqual(ConvertEndOfLine(RemoveMarkup(resultCode), endOfLine), result);
    }

    /// <summary>
    /// Verifies the specification example: a Fix All, and the single fixes one after another, lay out a switch expression and the
    /// one inside its arm
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllLaysOutNestedSwitchExpressions(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x, int y)
                                    {
                                        return x switch
                                               {
                                                   1 => y switch { 2 => 3, {|RH5117:_ => 4|} }, {|RH5117:_ => 0|}
                                               };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int M(int x, int y)
                                      {
                                          return x switch
                                                 {
                                                     1 => y switch
                                                          {
                                                              2 => 3,
                                                              _ => 4
                                                          },
                                                     _ => 0
                                                 };
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies the specification example: parsed without the symbol, directives between arms stay in front of the same arm, and the
    /// arms of the disabled branch stay as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixKeepsDirectivesBetweenArmsInFrontOfTheSameArm(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch
                                               {
                                                   1 => 10, {|RH5117:2 => 20|},
                                #pragma warning disable CS0162
                                                   3 => 30, {|RH5117:4 => 40|},
                                #if DEBUG
                                                   5 => 55, 6 => 66,
                                #else
                                                   5 => 50, {|RH5117:6 => 60|},
                                #endif
                                                   _ => 0
                                               };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int M(int x)
                                      {
                                          return x switch
                                                 {
                                                     1 => 10,
                                                     2 => 20,
                                  #pragma warning disable CS0162
                                                     3 => 30,
                                                     4 => 40,
                                  #if DEBUG
                                                     5 => 55, 6 => 66,
                                  #else
                                                     5 => 50,
                                                     6 => 60,
                                  #endif
                                                     _ => 0
                                                 };
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 1);
    }

    /// <summary>
    /// Verifies the specification example: a comment on the line that the fix splits withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    public async Task NoFixIsOfferedForACommentOnTheLineTheFixSplits()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch
                                               {
                                                   1 => 10, /* two */ {|RH5117:2 => 20|},
                                                   _ => 0
                                               };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the specification example: a comment behind the code of a line that the fix leaves as it is does not withhold the
    /// fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentOnALineTheFixLeavesKeepsTheFix(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch
                                               {
                                                   1 => 10, {|RH5117:2 => 20|},
                                                   _ => 0 // rest
                                               };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int M(int x)
                                      {
                                          return x switch
                                                 {
                                                     1 => 10,
                                                     2 => 20,
                                                     _ => 0 // rest
                                                 };
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that a comment on a line the fix changes withholds the fix in every gap of the switch expression: behind an arm,
    /// behind the last arm of the line, behind the governing expression, in front of the closing brace, and as a documentation-style
    /// comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task CommentOnAChangedLineWithholdsTheFixWhereverItStands()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        int a = x switch
                                                {
                                                    1 => 10 /* one */, {|RH5117:2 => 20|},
                                                    _ => 0
                                                };
                                        int b = x switch
                                                {
                                                    1 => 10,
                                                    2 => 20, {|RH5117:3 => 30|}, // three
                                                    _ => 0
                                                };
                                        int c = x /* value */ switch { 1 => 10, {|RH5117:_ => 0|} };
                                        int d = x switch { 1 => 10, {|RH5117:_ => 0|} /* rest */ };
                                        int e = x switch
                                                {
                                                    1 => 10, /** two */ {|RH5117:2 => 20|},
                                                    _ => 0
                                                };

                                        return a + b + c + d + e;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that the fix is withheld where the formatter refuses the switch expression: for a region directive between its arms
    /// and for a comment behind the arrow of an arm
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    public async Task NoFixIsOfferedForASwitchExpressionTheFormatterRefuses()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        int a = x switch
                                                {
                                                    #region Low
                                                    1 => 10, {|RH5117:2 => 20|},
                                                    #endregion
                                                    _ => 0
                                                };
                                        int b = x switch
                                                {
                                                    1 => 10, {|RH5117:2 => 20|},
                                                    3 =>
                                                        // three
                                                        30,
                                                    _ => 0
                                                };

                                        return a + b;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies that an arm is still reported in a file with a syntax error, and that no code fix is offered there
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch { 1 => 10, _ => 0 };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(testCode);
    }

    /// <summary>
    /// Verifies that a comment behind the switch keyword and behind an arm on lines the fix does not change, and directives in front
    /// of the opening and of the closing brace, keep the fix and stay on their lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentsAndDirectivesOnUnchangedLinesStay(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        int a = x switch // head
                                                {
                                                    1 => 10, {|RH5117:2 => 20|},
                                                    3 => 30, // three
                                                    _ => 0
                                                };

                                        return a switch
                                #pragma warning disable CS0162
                                               {
                                                   1 => 10, {|RH5117:2 => 20|},
                                                   _ => 0
                                #pragma warning restore CS0162
                                               };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int M(int x)
                                      {
                                          int a = x switch // head
                                                  {
                                                      1 => 10,
                                                      2 => 20,
                                                      3 => 30, // three
                                                      _ => 0
                                                  };

                                          return a switch
                                  #pragma warning disable CS0162
                                                 {
                                                     1 => 10,
                                                     2 => 20,
                                                     _ => 0
                                  #pragma warning restore CS0162
                                                 };
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own below a line the fix splits stays above its arm and gets the blank line the
    /// formatter writes above it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [Requirement("FMT-BLANK-011")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentLineAboveAnArmBehindASplitLineGetsABlankLineAboveIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch
                                               {
                                                   1 => 10, {|RH5117:2 => 20|},
                                                   // rest
                                                   _ => 0
                                               };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int M(int x)
                                      {
                                          return x switch
                                                 {
                                                     1 => 10,
                                                     2 => 20,

                                                     // rest
                                                     _ => 0
                                                 };
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that a comment between two arms inside an interpolation of a string that spans lines, which does not count as a
    /// comment on a changed line there, does not withhold the fix and stays behind the comma of the arm in front of it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [Requirement("SHARED-FIX-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentInAMultiLineInterpolationStaysBehindTheCommaOfItsLine(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    string M(int x) => $"""
                                        {x switch { 1 => "one", /* c */ {|RH5117:_ => "other"|} }}
                                        """;
                                }
                                """";
        const string resultCode = """"
                                  class C
                                  {
                                      string M(int x) => $"""
                                          {x switch
                                           {
                                               1 => "one", /* c */
                                               _ => "other"
                                           }}
                                          """;
                                  }
                                  """";

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that the fix of an arm behind another one also moves a comma that starts the line, because it lays out the whole
    /// switch expression
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixMovesACommaThatStartsALineBehindTheArmInFrontOfIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch
                                               {
                                                   1 => 2
                                                   , 3 => 4, {|RH5117:_ => 5|}
                                               };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int M(int x)
                                      {
                                          return x switch
                                                 {
                                                     1 => 2,
                                                     3 => 4,
                                                     _ => 5
                                                 };
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that the fix puts the braces under the governing expression in an expression body, a yield return, an assignment, an
    /// argument, an if condition, a lambda body, an array initializer, an interpolation, and a binary expression, and leaves the
    /// code around the switch expression as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [Requirement("SHARED-FIX-006")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixLaysOutTheSwitchExpressionInEveryPlaceAndKeepsTheCodeAroundIt(string endOfLine)
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    int _f;

                                    int P => _f switch { 1 => 10, {|RH5117:_ => 0|} };

                                    IEnumerable<int> Y(int x)
                                    {
                                        yield return x switch { 1 => 10, {|RH5117:_ => 0|} };
                                    }

                                    int N(int x)
                                    {
                                        _f = x switch { 1 => 10, {|RH5117:_ => 0|} };
                                        Use(x switch { 1 => 10, {|RH5117:_ => 0|} }, 2);
                                        if (x switch { 1 => true, {|RH5117:_ => false|} })
                                        {
                                            return  1;
                                        }
                                        Func<int, int> g = y => y switch { 1 => 10, {|RH5117:_ => 0|} };
                                        int[] values = { x switch { 1 => 10, {|RH5117:_ => 0|} } };
                                        string s = $@"{x switch { 1 => 10, {|RH5117:_ => 0|} }}";
                                        return 5 + x switch { 1 => 10, {|RH5117:_ => 0|} };
                                    }

                                    void Use(int  a, int b)
                                    {
                                    }
                                }
                                """;
        const string resultCode = """
                                  using System;
                                  using System.Collections.Generic;

                                  class C
                                  {
                                      int _f;

                                      int P => _f switch
                                               {
                                                   1 => 10,
                                                   _ => 0
                                               };

                                      IEnumerable<int> Y(int x)
                                      {
                                          yield return x switch
                                                       {
                                                           1 => 10,
                                                           _ => 0
                                                       };
                                      }

                                      int N(int x)
                                      {
                                          _f = x switch
                                               {
                                                   1 => 10,
                                                   _ => 0
                                               };
                                          Use(x switch
                                              {
                                                  1 => 10,
                                                  _ => 0
                                              }, 2);
                                          if (x switch
                                              {
                                                  1 => true,
                                                  _ => false
                                              })
                                          {
                                              return  1;
                                          }
                                          Func<int, int> g = y => y switch
                                                                  {
                                                                      1 => 10,
                                                                      _ => 0
                                                                  };
                                          int[] values = { x switch
                                                           {
                                                               1 => 10,
                                                               _ => 0
                                                           } };
                                          string s = $@"{x switch
                                                         {
                                                             1 => 10,
                                                             _ => 0
                                                         }}";
                                          return 5 + x switch
                                                     {
                                                         1 => 10,
                                                         _ => 0
                                                     };
                                      }

                                      void Use(int  a, int b)
                                      {
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 9);
    }

    /// <summary>
    /// Verifies that the braces stand in the column of the first token of a governing expression that spans lines, which keeps its
    /// lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixPutsTheBracesUnderAGoverningExpressionThatSpansLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return Add(x,
                                                   2) switch { 1 => 10, {|RH5117:_ => 0|} };
                                    }

                                    int Add(int a, int b) => a + b;
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int M(int x)
                                      {
                                          return Add(x,
                                                     2) switch
                                                 {
                                                     1 => 10,
                                                     _ => 0
                                                 };
                                      }

                                      int Add(int a, int b) => a + b;
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that two switch expressions on one line are both laid out, the second one in the column its governing expression has
    /// behind the first one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllLaysOutTwoSwitchExpressionsOnOneLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int x, int y)
                                    {
                                        return x switch { 1 => true, {|RH5117:_ => false|} } && y switch { 1 => true, {|RH5117:_ => false|} };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      bool M(int x, int y)
                                      {
                                          return x switch
                                                 {
                                                     1 => true,
                                                     _ => false
                                                 } && y switch
                                                      {
                                                          1 => true,
                                                          _ => false
                                                      };
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that a switch expression over the result of another one is laid out from the reported arm of each, with the braces
    /// of both in the column of the shared first token
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixAllLaysOutASwitchExpressionWhoseGoverningExpressionIsOne(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch { 1 => 2, {|RH5117:_ => 3|} } switch { 2 => 4, {|RH5117:_ => 5|} };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int M(int x)
                                      {
                                          return x switch
                                                 {
                                                     1 => 2,
                                                     _ => 3
                                                 } switch
                                                 {
                                                     2 => 4,
                                                     _ => 5
                                                 };
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that a Fix All over a switch expression and one inside a one-line interpolated string of its arm lays out the inner
    /// one first; the lines inside the string, which then spans lines, keep their column when the arm moves
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [Requirement("FMT-PIPE-035")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixOfAnArmWithASwitchExpressionInAnInterpolationKeepsTheLinesInsideTheString(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    string M(int x, int y)
                                    {
                                        return x switch { 1 => $"{y switch { 1 => 2, {|RH5117:_ => 3|} }}", {|RH5117:_ => "o"|} };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      string M(int x, int y)
                                      {
                                          return x switch
                                                 {
                                                     1 => $"{y switch
                                                                    {
                                                                        1 => 2,
                                                                        _ => 3
                                                                    }}",
                                                     _ => "o"
                                                 };
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 2);
    }

    /// <summary>
    /// Verifies that text that looks like a comment inside a string literal of an arm does not withhold the fix and stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CommentTextInsideALiteralIsNoComment(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    string M(int x)
                                    {
                                        return x switch { 1 => "a, /* b */", {|RH5117:2 => "// c"|}, {|RH5117:_ => @"/* d"|} };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      string M(int x)
                                      {
                                          return x switch
                                                 {
                                                     1 => "a, /* b */",
                                                     2 => "// c",
                                                     _ => @"/* d"
                                                 };
                                      }
                                  }
                                  """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, resultCode, endOfLine, 1);
    }

    /// <summary>
    /// Verifies that the fix gives the same result whichever reported arm it is applied to
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5117-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task FixIsTheSameForEveryReportedArm(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        return x switch { 1 => 10, {|RH5117:2 => 20|}, {|RH5117:_ => 0|}, };
                                    }
                                }
                                """;
        const string resultCode = """
                                  class C
                                  {
                                      int M(int x)
                                      {
                                          return x switch
                                                 {
                                                     1 => 10,
                                                     2 => 20,
                                                     _ => 0,
                                                 };
                                      }
                                  }
                                  """;

        for (var armIndex = 1; armIndex < 3; armIndex++)
        {
            var reportedIndex = armIndex;
            var result = await TryApplyCodeFixAtAsync(ConvertEndOfLine(RemoveMarkup(testCode), endOfLine),
                                                      RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId,
                                                      root => root.DescendantNodes()
                                                                  .OfType<SwitchExpressionSyntax>()
                                                                  .Single()
                                                                  .Arms[reportedIndex]
                                                                  .GetLocation()).ConfigureAwait(false);

            Assert.AreEqual(ConvertEndOfLine(resultCode, endOfLine), result, $"Arm {reportedIndex}.");
        }
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int x)
                                    {
                                        int a = x switch { 1 => 10, {|#0:2 => 20|}, {|#1:_ => 0|} };

                                        return a switch
                                               {
                                                   1 => 10, {|#2:2 => 20|},
                                                   _ => 0
                                               };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int M(int x)
                                     {
                                         int a = x switch
                                                 {
                                                     1 => 10,
                                                     2 => 20,
                                                     _ => 0
                                                 };

                                         return a switch
                                                {
                                                    1 => 10,
                                                    2 => 20,
                                                    _ => 0
                                                };
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer.DiagnosticId, MessageFormat, 3),
                                  test =>
                                  {
                                      // One fix corrects both reported arms of the first switch expression
                                      test.NumberOfIncrementalIterations = 2;
                                      test.NumberOfFixAllIterations = 1;
                                  });
    }

    #endregion // BatchCodeFixTestsBase
}