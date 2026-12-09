using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5025OpeningBraceMustNotBePrecededByBlankLineAnalyzer"/> and <see cref="RH5025OpeningBraceMustNotBePrecededByBlankLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5025OpeningBraceMustNotBePrecededByBlankLineAnalyzerTests : BatchCodeFixTestsBase<RH5025OpeningBraceMustNotBePrecededByBlankLineAnalyzer, RH5025OpeningBraceMustNotBePrecededByBlankLineCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// The RH5025-008 example of later list elements, each preceded by a reported blank line
    /// </summary>
    private const string ListElementsTestCode = """
                                                class C
                                                {
                                                    void M(string s, string[] t, (string, string) p)
                                                    {
                                                        var d = new System.Collections.Generic.Dictionary<string, int>
                                                        {
                                                            { "a", 1 },
                                                {|RH5025:
                                                |}            { "b", 2 },
                                                        };
                                                        int[,] k =
                                                        {
                                                            { 1 },
                                                {|RH5025:
                                                |}            { 2 },
                                                        };
                                                        var e = s switch
                                                        {
                                                            { Length: 0 } => 0,
                                                {|RH5025:
                                                |}            { Length: 1 } => 1,
                                                            _ => 2,
                                                        };
                                                        var b = t is [
                                                            { Length: 0 },
                                                {|RH5025:
                                                |}            { Length: 1 }];
                                                        var c = p is (
                                                            { Length: 0 },
                                                {|RH5025:
                                                |}            { Length: 1 });
                                                    }
                                                }
                                                """;

    /// <summary>
    /// <see cref="ListElementsTestCode"/> with every reported blank line deleted
    /// </summary>
    private const string ListElementsFixedCode = """
                                                 class C
                                                 {
                                                     void M(string s, string[] t, (string, string) p)
                                                     {
                                                         var d = new System.Collections.Generic.Dictionary<string, int>
                                                         {
                                                             { "a", 1 },
                                                             { "b", 2 },
                                                         };
                                                         int[,] k =
                                                         {
                                                             { 1 },
                                                             { 2 },
                                                         };
                                                         var e = s switch
                                                         {
                                                             { Length: 0 } => 0,
                                                             { Length: 1 } => 1,
                                                             _ => 2,
                                                         };
                                                         var b = t is [
                                                             { Length: 0 },
                                                             { Length: 1 }];
                                                         var c = p is (
                                                             { Length: 0 },
                                                             { Length: 1 });
                                                     }
                                                 }
                                                 """;

    /// <summary>
    /// The RH5025-008 example of first list elements, each preceded by a reported blank line
    /// </summary>
    private const string FirstListElementsTestCode = """
                                                     class C
                                                     {
                                                         void M(string s, string[] t)
                                                         {
                                                             var d = new System.Collections.Generic.Dictionary<string, int>
                                                             {
                                                     {|RH5025:
                                                     |}            { "a", 1 },
                                                             };
                                                             var e = s switch
                                                             {
                                                     {|RH5025:
                                                     |}            { Length: 0 } => 0,
                                                                 _ => 1,
                                                             };
                                                             var b = t is [
                                                     {|RH5025:
                                                     |}            { Length: 0 }];
                                                         }
                                                     }
                                                     """;

    /// <summary>
    /// <see cref="FirstListElementsTestCode"/> with every reported blank line deleted
    /// </summary>
    private const string FirstListElementsFixedCode = """
                                                      class C
                                                      {
                                                          void M(string s, string[] t)
                                                          {
                                                              var d = new System.Collections.Generic.Dictionary<string, int>
                                                              {
                                                                  { "a", 1 },
                                                              };
                                                              var e = s switch
                                                              {
                                                                  { Length: 0 } => 0,
                                                                  _ => 1,
                                                              };
                                                              var b = t is [
                                                                  { Length: 0 }];
                                                          }
                                                      }
                                                      """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies that clean code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsWhenCodeIsClean()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        if (true)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the issue is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-001")]
    [Requirement("RH5025-003")]
    [Requirement("RH5025-004")]
    [Requirement("SHARED-WS-001")]
    public async Task VerifyIssueIsDetectedAndFixed()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                {|#0:
                                |}    {
                                        int value = 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         int value = 0;
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH5025OpeningBraceMustNotBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that raw-string content does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyRawStringOpeningBraceDoesNotProduceDiagnostics()
    {
        const string testData = """"
                                internal class TestClass
                                {
                                    private const string Value = """
                                                                 
                                                                 {
                                                                 """;
                                }
                                """";

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an opening brace preceded by a blank line inside a multi-line comment does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyMultiLineCommentOpeningBraceDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    /*
                                    void Disabled()

                                    {
                                    }
                                    */
                                    void Method()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an opening brace preceded by a blank line inside disabled code does not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyDisabledCodeOpeningBraceDoesNotProduceDiagnostics()
    {
        const string testData = """
                                internal class TestClass
                                {
                                #if false
                                    void Disabled()

                                    {
                                    }
                                #endif
                                    void Method()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the blank line above an opening brace that continues the code above it is reported for namespaces, types,
    /// accessor lists, members, initializers, statements, lambdas, switch expressions, property patterns, and anonymous objects
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-001")]
    [Requirement("RH5025-003")]
    public async Task VerifyBlankLineAboveOpeningBraceThatContinuesCodeIsReported()
    {
        const string testCode = """
                                namespace N
                                {|RH5025:
                                |}{
                                    class C
                                {|RH5025:
                                |}    {
                                        int P
                                {|RH5025:
                                |}        {
                                            get;
                                        }

                                        void M(int a, string s)
                                {|RH5025:
                                |}        {
                                            int[] i = new[]
                                {|RH5025:
                                |}            {
                                                1,
                                            };
                                            if (a > 0)
                                {|RH5025:
                                |}            {
                                            }

                                            System.Action f = () =>
                                {|RH5025:
                                |}            {
                                            };
                                            var b = a switch
                                {|RH5025:
                                |}            {
                                                _ => 0,
                                            };
                                            var c = s is
                                {|RH5025:
                                |}                { Length: 0 };
                                            var d = new
                                {|RH5025:
                                |}            {
                                                X = 1,
                                            };
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a blank line above a comment line that precedes the brace, and a brace in a multi-line comment or in
    /// disabled code, are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-002")]
    public async Task VerifyBlankLineSeparatedByCommentOrBraceOutsideCodeIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()

                                    // note
                                    {
                                    }

                                    /*

                                    { */
                                #if NEVER
                                    void N()

                                    {
                                    }
                                #endif
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the fix deletes each reported blank line and nothing else
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-004")]
    [Requirement("SHARED-WS-001")]
    public async Task VerifyFixDeletesBlankLinesAboveOpeningBraces()
    {
        const string testCode = """
                                class C
                                {|RH5025:
                                |}{
                                    void M()
                                {|RH5025:
                                |}    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a whitespace-only line above an opening brace is reported and deleted together with its CRLF line break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-001")]
    [Requirement("RH5025-004")]
    [Requirement("SHARED-WS-001")]
    public async Task VerifyFixDeletesWhitespaceOnlyLineAboveOpeningBraceWithCarriageReturnLineFeed()
    {
        const string testCode = "class C\n{\n    void M()\n    \n    {\n    }\n}\n";
        const string fixedCode = "class C\n{\n    void M()\n    {\n    }\n}\n";

        var actual = await ApplyCodeFixAsync(NormalizeToCarriageReturnLineFeed(testCode));

        Assert.AreEqual(NormalizeToCarriageReturnLineFeed(fixedCode), actual);
    }

    /// <summary>
    /// Verifies the blank line between an extension block header and its opening brace is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyBlankLineAboveExtensionBlockBraceIsReported()
    {
        const string testCode = """
                                static class E
                                {
                                    extension(int i)
                                {|RH5025:
                                |}    {
                                        public int Twice => i * 2;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank lines above block statements that follow a statement ending with a closing brace and a statement
    /// that does not are not reported, while the blank line above a block statement that is the first statement of a
    /// switch section is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-005")]
    public async Task VerifyBlankLineAboveBlockStatementThatFollowsStatementIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (a > 0)
                                        {
                                        }

                                        {
                                        }
                                        a++;

                                        {
                                        }
                                        switch (a)
                                        {
                                            case 1:
                                {|RH5025:
                                |}                {
                                                }
                                                break;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank line above a block statement that directly follows a statement ending with a closing brace is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-005")]
    public async Task VerifyBlankLineAboveBlockStatementAfterClosingBraceIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        if (a)
                                        {
                                        }

                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank line above a block statement that directly follows a statement not ending with a closing brace is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-005")]
    public async Task VerifyBlankLineAboveBlockStatementAfterOtherStatementIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;

                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank line between a directive and a block statement that follows a statement is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-005")]
    public async Task VerifyBlankLineBetweenDirectiveAndBlockStatementThatFollowsStatementIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #pragma warning disable CS0168

                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank line above a block statement that follows another statement of a switch section is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-005")]
    public async Task VerifyBlankLineAboveBlockStatementThatFollowsStatementInSwitchSectionIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                a++;

                                                {
                                                }

                                                break;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank line above a block statement that is the first statement of a block is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-005")]
    public async Task VerifyBlankLineAboveFirstBlockStatementOfBlockIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                {|RH5025:
                                |}        {
                                            a++;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank line above the block of a labeled statement is reported, because that block is not in the
    /// statement list of a block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-005")]
    public async Task VerifyBlankLineAboveBlockOfLabeledStatementIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                    L:
                                {|RH5025:
                                |}        {
                                            a++;
                                        }

                                        goto L;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the empty line above the opening brace of an interpolation hole in a raw interpolated string is not reported,
    /// because it is part of the literal's text
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-006")]
    public async Task VerifyEmptyLineAboveHoleBraceInRawInterpolatedStringIsNotReported()
    {
        const string testCode = """"
                                class C
                                {
                                    void M(int x)
                                    {
                                        var s = $"""
                                            a

                                            {x}
                                            """;
                                    }
                                }
                                """";

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the empty line above the opening brace of an interpolation hole in a raw interpolated string is not reported
    /// in a document with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-006")]
    public async Task VerifyEmptyLineAboveHoleBraceInRawInterpolatedStringIsNotReportedWithCarriageReturnLineFeed()
    {
        const string testCode = """"
                                class C
                                {
                                    void M(int x)
                                    {
                                        var s = $"""
                                            a

                                            {x}
                                            """;
                                    }
                                }
                                """";

        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies the empty line above the opening braces of an interpolation hole in a raw interpolated string with several
    /// dollar signs is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-006")]
    public async Task VerifyEmptyLineAboveHoleBraceInMultipleDollarRawInterpolatedStringIsNotReported()
    {
        const string testCode = """"
                                class C
                                {
                                    void M(int x)
                                    {
                                        var u = $$"""
                                            a

                                            {{x}}
                                            """;
                                    }
                                }
                                """";

        // The markup parser reads "$$" as a position marker, so the source is taken as written
        await Verify(testCode, test => test.TestState.MarkupHandling = MarkupMode.None);
    }

    /// <summary>
    /// Verifies the empty line above the opening brace of an interpolation hole in a verbatim interpolated string is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-006")]
    public async Task VerifyEmptyLineAboveHoleBraceInVerbatimInterpolatedStringIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var t = $@"a

                                {x}";
                                        var u = @$"a

                                {x}";
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a blank line above the opening brace of a lambda body inside an interpolation hole is still reported and
    /// fixed, because the hole's expression is code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-006")]
    public async Task VerifyBlankLineAboveLambdaBraceInsideInterpolationHoleIsReportedAndFixed()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M(int x)
                                    {
                                        var s = $"""
                                            a{((Func<int>)(() =>
                                {|#0:
                                |}            { return x; }))()}
                                            """;
                                    }
                                }
                                """";
        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M(int x)
                                     {
                                         var s = $"""
                                             a{((Func<int>)(() =>
                                             { return x; }))()}
                                             """;
                                     }
                                 }
                                 """";

        await Verify(testCode, fixedCode, Diagnostics(RH5025OpeningBraceMustNotBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the spec example: one application of the fix deletes the reported blank line together with the rest of its
    /// run of blank lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-004")]
    [Requirement("SHARED-FIX-001")]
    public async Task VerifyFixDeletesRunOfBlankLinesAboveOpeningBraceInOneApplication()
    {
        const string testCode = """
                                class C
                                {
                                    void M()

                                {|RH5025:
                                |}    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one application of the fix deletes the reported blank line together with the rest of its run of blank
    /// lines under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-004")]
    [Requirement("SHARED-FIX-001")]
    public async Task VerifyFixDeletesRunOfBlankLinesAboveOpeningBraceInOneApplicationWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    void M()

                                {|RH5025:
                                |}    {
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode),
                     NormalizeToCarriageReturnLineFeed(fixedCode),
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the spec example: a blank line directly below a region or endregion directive and above the opening brace
    /// of an initializer element is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-007")]
    public async Task VerifyBlankLineBelowRegionDirectivesAboveInitializerElementIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    System.Collections.Generic.Dictionary<string, int> _d = new()
                                    {
                                        { "a", 1 },
                                        #region A

                                        { "b", 2 },
                                        #endregion // A

                                        { "c", 3 },
                                    };
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a blank line directly below a region directive between a method header and its opening brace is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-007")]
    public async Task VerifyBlankLineBelowRegionDirectiveAboveMethodBodyIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    #region R

                                    {
                                    }
                                    #endregion // R
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a run of two blank lines directly below a region directive and above an opening brace is not reported by
    /// this rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-007")]
    public async Task VerifyRunOfBlankLinesBelowRegionDirectiveAboveOpeningBraceIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    #region R


                                    {
                                    }
                                    #endregion // R
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a blank line directly below a region directive and above the opening brace of an initializer element is
    /// not reported under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-007")]
    public async Task VerifyBlankLineBelowRegionDirectiveAboveOpeningBraceIsNotReportedWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    System.Collections.Generic.Dictionary<string, int> _d = new()
                                    {
                                        { "a", 1 },
                                        #region A

                                        { "b", 2 },
                                        #endregion // A
                                    };
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifies a blank line whose nearest line above that is not blank holds a comment, and which stands above the
    /// opening brace of an initializer element, stays reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-007")]
    public async Task VerifyBlankLineBelowCommentAboveInitializerElementIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    System.Collections.Generic.Dictionary<string, int> _d = new()
                                    {
                                        { "a", 1 },
                                        // A
                                {|RH5025:
                                |}        { "b", 2 },
                                    };
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     System.Collections.Generic.Dictionary<string, int> _d = new()
                                     {
                                         { "a", 1 },
                                         // A
                                         { "b", 2 },
                                     };
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the spec example: the blank lines above the opening braces of later elements of an initializer, a
    /// multi-dimensional array initializer, a switch expression, a list pattern, and a positional pattern are reported, and
    /// Fix All deletes every one of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-004")]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLinesAboveLaterListElementsAreReportedAndFixed()
    {
        await Verify(ListElementsTestCode, ListElementsFixedCode);
    }

    /// <summary>
    /// Verifies the spec example under CRLF line endings: the blank lines above the opening braces of later list elements
    /// are reported, and the fix deletes each of them together with its CRLF line break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-004")]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLinesAboveLaterListElementsAreReportedAndFixedWithCarriageReturnLineFeed()
    {
        await Verify(NormalizeToCarriageReturnLineFeed(ListElementsTestCode), NormalizeToCarriageReturnLineFeed(ListElementsFixedCode));
    }

    /// <summary>
    /// Verifies the spec example: the blank lines above the opening braces of the first elements of a dictionary
    /// initializer, a switch expression, and a list pattern are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-004")]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLinesAboveFirstListElementsAreReportedAndFixed()
    {
        await Verify(FirstListElementsTestCode, FirstListElementsFixedCode);
    }

    /// <summary>
    /// Verifies the spec example under CRLF line endings: the blank lines above the opening braces of the first list
    /// elements are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-004")]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLinesAboveFirstListElementsAreReportedAndFixedWithCarriageReturnLineFeed()
    {
        await Verify(NormalizeToCarriageReturnLineFeed(FirstListElementsTestCode), NormalizeToCarriageReturnLineFeed(FirstListElementsFixedCode));
    }

    /// <summary>
    /// Verifies the blank line above a later element of a dictionary initializer is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLineAboveLaterDictionaryInitializerElementIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    System.Collections.Generic.Dictionary<string, int> _d = new()
                                    {
                                        { "a", 1 },
                                {|RH5025:
                                |}        { "b", 2 },
                                        { "c", 3 },
                                    };
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank line above a later element of a multi-dimensional array initializer is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLineAboveLaterMultiDimensionalArrayElementIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    int[,] _k =
                                    {
                                        { 1 },
                                {|RH5025:
                                |}        { 2 },
                                        { 3 },
                                    };
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank line above a later element of a multi-dimensional array initializer that is itself nested inside
    /// another initializer is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLineAboveLaterElementOfNestedMultiDimensionalArrayIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    int[][,] _f =
                                    {
                                        new int[,]
                                        {
                                            { 1 },
                                {|RH5025:
                                |}            { 2 },
                                        },
                                    };
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank line above a later switch-expression arm whose pattern begins with a property pattern is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLineAboveLaterSwitchExpressionArmIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(string s)
                                    {
                                        return s switch
                                        {
                                            { Length: 0 } => 0,
                                {|RH5025:
                                |}            { Length: 1 } => 1,
                                            _ => 2,
                                        };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank line above a later subpattern of a list pattern that begins with a property pattern is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLineAboveLaterListPatternSubpatternIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(string[] t)
                                    {
                                        return t is [
                                            { Length: 0 },
                                {|RH5025:
                                |}            { Length: 1 },
                                            { Length: 2 }];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank line above a later subpattern of a positional pattern that begins with a property pattern is
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLineAboveLaterPositionalPatternSubpatternIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    bool M((string, string, string) p)
                                    {
                                        return p is (
                                            { Length: 0 },
                                {|RH5025:
                                |}            { Length: 1 },
                                            { Length: 2 });
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the blank line above a brace that continues the code of an element, the initializer after <c>new[]</c>, is
    /// reported, because a line that begins with an opening brace inside an element is reported as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-001")]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLineAboveInitializerThatContinuesListElementIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    int[][] _j =
                                    {
                                        new[] { 0 },
                                        new[]
                                {|RH5025:
                                |}        { 1 },
                                    };
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a run of two blank lines below an element that spans several lines and above the opening brace of the next
    /// element is reported once and deleted in one application of the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-004")]
    [Requirement("RH5025-008")]
    public async Task VerifyRunOfBlankLinesBelowMultiLineElementAboveNextElementIsDeletedInOneApplication()
    {
        const string testCode = """
                                class C
                                {
                                    System.Collections.Generic.Dictionary<string, int> _d = new()
                                    {
                                        {
                                            "a",
                                            1
                                        },

                                {|RH5025:
                                |}        { "b", 2 },
                                    };
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     System.Collections.Generic.Dictionary<string, int> _d = new()
                                     {
                                         {
                                             "a",
                                             1
                                         },
                                         { "b", 2 },
                                     };
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the blank line above the opening brace of a later initializer element is reported and deleted when the
    /// element above ends with an end-of-line comment, which the fix keeps
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-004")]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLineBelowElementWithEndOfLineCommentIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    System.Collections.Generic.Dictionary<string, int> _d = new()
                                    {
                                        { "a", 1 }, // trailing
                                {|RH5025:
                                |}        { "b", 2 },
                                    };
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     System.Collections.Generic.Dictionary<string, int> _d = new()
                                     {
                                         { "a", 1 }, // trailing
                                         { "b", 2 },
                                     };
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the blank line above the opening brace of a later initializer element is reported and deleted when the
    /// element above ends with a delimited comment, which the fix keeps
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-004")]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLineBelowElementWithDelimitedCommentIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    System.Collections.Generic.Dictionary<string, int> _d = new()
                                    {
                                        { "a", 1 }, /* block */
                                {|RH5025:
                                |}        { "b", 2 },
                                    };
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     System.Collections.Generic.Dictionary<string, int> _d = new()
                                     {
                                         { "a", 1 }, /* block */
                                         { "b", 2 },
                                     };
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the blank line between an active conditional directive and the opening brace of a later initializer
    /// element is reported and deleted, and the directives are kept
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-004")]
    [Requirement("RH5025-007")]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLineBelowConditionalDirectiveAboveElementIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    System.Collections.Generic.Dictionary<string, int> _d = new()
                                    {
                                        { "a", 1 },
                                #if !NEVER
                                {|RH5025:
                                |}        { "b", 2 },
                                #endif
                                    };
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     System.Collections.Generic.Dictionary<string, int> _d = new()
                                     {
                                         { "a", 1 },
                                 #if !NEVER
                                         { "b", 2 },
                                 #endif
                                     };
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the blank line between a pragma directive and the opening brace of a later initializer element is reported
    /// and deleted, and the directive is kept
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5025-004")]
    [Requirement("RH5025-007")]
    [Requirement("RH5025-008")]
    public async Task VerifyBlankLineBelowPragmaDirectiveAboveElementIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    System.Collections.Generic.Dictionary<string, int> _d = new()
                                    {
                                        { "a", 1 },
                                #pragma warning disable CS0168
                                {|RH5025:
                                |}        { "b", 2 },
                                    };
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     System.Collections.Generic.Dictionary<string, int> _d = new()
                                     {
                                         { "a", 1 },
                                 #pragma warning disable CS0168
                                         { "b", 2 },
                                     };
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void First()
                                {|#0:
                                |}    {
                                        int value = 0;
                                    }

                                    void Second()
                                {|#1:
                                |}    {
                                        int value = 0;
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void First()
                                     {
                                         int value = 0;
                                     }

                                     void Second()
                                     {
                                         int value = 0;
                                     }
                                 }
                                 """;

        // Two adjacent method declarations, each with a blank line directly before its opening brace, so the
        // second fix's removal span sits close behind the first fix's own removal
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5025OpeningBraceMustNotBePrecededByBlankLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}