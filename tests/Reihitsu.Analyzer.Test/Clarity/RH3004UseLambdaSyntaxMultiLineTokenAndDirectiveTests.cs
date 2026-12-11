using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3004UseLambdaSyntaxCodeFixProvider"/> on blocks that hold directives, or strings and comments that span lines, where the fix is withheld or keeps the text as written
/// </summary>
[TestClass]
public class RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveTests : BatchCodeFixTestsBase<RH3004UseLambdaSyntaxAnalyzer, RH3004UseLambdaSyntaxCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example of a conditional chain wholly inside the block, with its directives in column
    /// 0 and <c>DEBUG</c> defined: the anonymous method holds directives, the diagnostic is reported, and no code fix
    /// is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForConditionalDirectivesInColumnZeroInsideTheBlockWithDebug()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                #if DEBUG
                                            Console.WriteLine(x);
                                #else
                                            Console.WriteLine(-x);
                                #endif
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, test => test.SolutionTransforms.Add(DefineDebug));
    }

    /// <summary>
    /// Verifies the specification example of a conditional chain wholly inside the block, with its directives in column
    /// 0 and no symbol defined: the anonymous method holds directives and disabled text, the diagnostic is reported,
    /// and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForConditionalDirectivesInColumnZeroInsideTheBlock()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                #if DEBUG
                                            Console.WriteLine(x);
                                #else
                                            Console.WriteLine(-x);
                                #endif
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the conditional chain inside the block in a document whose line breaks are CRLF, with <c>DEBUG</c>
    /// defined: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForConditionalDirectivesInColumnZeroInsideTheBlockWithCarriageReturnLineFeed()
    {
        var testCode = NormalizeToCarriageReturnLineFeed("""
                                                         using System;

                                                         class C
                                                         {
                                                             void M()
                                                             {
                                                                 Action<int> b = {|RH3004:delegate|} (int x)
                                                                 {
                                                         #if DEBUG
                                                                     Console.WriteLine(x);
                                                         #else
                                                                     Console.WriteLine(-x);
                                                         #endif
                                                                 };
                                                             }
                                                         }
                                                         """);

        await VerifyNoCodeFixIsOffered(testCode, DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifies a <c>#region</c> in column 0 and an indented conditional chain inside the block, with <c>DEBUG</c>
    /// defined: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForRegionDirectivesAndIndentedDirectivesInsideTheBlockWithDebug()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                #region Output
                                            #if DEBUG
                                            Console.WriteLine(x);
                                            #endif
                                #endregion
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, test => test.SolutionTransforms.Add(DefineDebug));
    }

    /// <summary>
    /// Verifies a <c>#region</c> in column 0 and an indented conditional chain inside the block whose only statement is
    /// disabled text: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForRegionDirectivesAndIndentedDirectivesInsideTheBlock()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                #region Output
                                            #if DEBUG
                                            Console.WriteLine(x);
                                            #endif
                                #endregion
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block whose first statement is disabled text in front of an active statement in another column: the
    /// diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForADisabledStatementInFrontOfTheFirstActiveStatement()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                #if DEBUG
                                            Console.WriteLine(x);
                                #endif
                                        Console.WriteLine(-x);
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a <c>#nullable</c> directive in column 0 inside the block: the diagnostic is reported and no code fix
    /// is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForANullableDirectiveInsideTheBlock()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string x)
                                        {
                                #nullable enable
                                            string? y = x;
                                #nullable restore
                                            Console.WriteLine(y);
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a block that holds a multi-line raw string literal: the fix is offered, and
    /// the content line and the closing quotes move sixteen columns with the line of the opening quotes, so the value stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-007")]
    public async Task FixMovesTheLinesOfAMultiLineRawStringLiteralWithTheBlock(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                            Console.WriteLine("""
                                                a
                                                """);
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<int> b = (int x) =>
                                                         {
                                                             Console.WriteLine("""
                                                                 a
                                                                 """);
                                                         };
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a block holding a multi-line raw string literal with a line of only whitespace that is wider than the
    /// indentation of the closing quotes is fixed, and the whitespace-only line moves with the literal, so its extra
    /// whitespace, which is part of the value, stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-007")]
    public async Task FixMovesAWhitespaceOnlyLineOfAMultiLineRawStringLiteralWithTheBlock(string endOfLine)
    {
        var testCode = ExpandWhitespaceMarkers(""""
                                               using System;

                                               class C
                                               {
                                                   void M()
                                                   {
                                                       Action<int> b = {|RH3004:delegate|} (int x)
                                                       {
                                                           var s = """
                                                               a
                                               ······················
                                                               b
                                                               """;
                                                           Console.WriteLine(s);
                                                       };
                                                   }
                                               }
                                               """");

        var fixedCode = ExpandWhitespaceMarkers(""""
                                                using System;

                                                class C
                                                {
                                                    void M()
                                                    {
                                                        Action<int> b = (int x) =>
                                                                        {
                                                                            var s = """
                                                                                a
                                                ······································
                                                                                b
                                                                                """;
                                                                            Console.WriteLine(s);
                                                                        };
                                                    }
                                                }
                                                """");

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that every line of a multi-line interpolated raw string literal in the block moves with the block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-007")]
    public async Task FixMovesTheLinesOfAMultiLineInterpolatedRawStringLiteralWithTheBlock(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                            Console.WriteLine($"""
                                                {x}
                                                """);
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<int> b = (int x) =>
                                                         {
                                                             Console.WriteLine($"""
                                                                 {x}
                                                                 """);
                                                         };
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that every line of a multi-line UTF-8 raw string literal in the block moves with the block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-007")]
    public async Task FixMovesTheLinesOfAMultiLineUtf8RawStringLiteralWithTheBlock(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                            ReadOnlySpan<byte> s = """
                                                a
                                                """u8;
                                            Console.WriteLine(s.Length + x);
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<int> b = (int x) =>
                                                         {
                                                             ReadOnlySpan<byte> s = """
                                                                 a
                                                                 """u8;
                                                             Console.WriteLine(s.Length + x);
                                                         };
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a raw string literal over several lines opened behind the block's opening
    /// brace, on its line: its opening quotes and its later lines would move by different shifts, so the diagnostic is
    /// reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task SpecExampleRawStringLiteralThatSpansLinesOpenedOnTheOpeningBraceLineWithholdsTheFix(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<string> f = {|RH3004:delegate|} () { var t = """
                                                                           a
                                                                           """;
                                            return t;
                                        };
                                    }
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies an interpolated raw string literal over several lines opened behind the block's opening brace, on its
    /// line: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAnInterpolatedRawStringLiteralThatSpansLinesOpenedOnTheOpeningBraceLine(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, string> f = {|RH3004:delegate|} (int x) { var t = $"""
                                                                           a{x}
                                                                           """;
                                            return t;
                                        };
                                    }
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies a UTF-8 raw string literal over several lines opened behind the block's opening brace, on its line: the
    /// diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAUtf8RawStringLiteralThatSpansLinesOpenedOnTheOpeningBraceLine(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int> f = {|RH3004:delegate|} () { ReadOnlySpan<byte> t = """
                                                                           a
                                                                           """u8;
                                            return t.Length;
                                        };
                                    }
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies a raw string literal over several lines, nested in a hole of an interpolated string and opened behind
    /// the block's opening brace, on its line: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForARawStringLiteralThatSpansLinesInAHoleOpenedOnTheOpeningBraceLine(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<string> f = {|RH3004:delegate|} () { var t = $"x{"""
                                                                           a
                                                                           """}";
                                            return t;
                                        };
                                    }
                                }
                                """";

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testCode, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of a raw string literal over several lines opened on a later line than the
    /// block's opening brace, behind which the first statement stands: the fix is offered, the lines after the brace's
    /// line move together, and the literal's lines move with its opening quotes
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task SpecExampleRawStringLiteralThatSpansLinesOpenedBelowTheOpeningBraceLineKeepsTheFix(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<string> f = {|RH3004:delegate|} () { Console.WriteLine();
                                            var t = """
                                                a
                                                """;
                                            return t;
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<string> f = () =>
                                                          {
                                                              Console.WriteLine();
                                                              var t = """
                                                                  a
                                                                  """;
                                                              return t;
                                                          };
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block over several lines whose opening brace's line holds a raw string literal that ends on that line:
    /// the literal spans no lines, so the fix is offered and the lines after the brace's line move into the statement
    /// column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixRewritesABlockWhoseOpeningBraceLineHoldsARawStringLiteralThatEndsOnThatLine(string endOfLine)
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x) { Console.WriteLine("""a""");
                                            Console.WriteLine(x);
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<int> b = (int x) =>
                                                         {
                                                             Console.WriteLine("""a""");
                                                             Console.WriteLine(x);
                                                         };
                                     }
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a block whose single return statement returns a multi-line raw string
    /// literal: the fix writes an expression body, the literal's lines move under its opening quotes, and its value
    /// stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-007")]
    public async Task FixRewritesASingleReturnOfAMultiLineRawStringLiteralAsAnExpressionBody()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<string> f = {|RH3004:delegate|} ()
                                        {
                                            return """
                                                a
                                                  b
                                                """;
                                        };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<string> f = () => """
                                                                a
                                                                  b
                                                                """;
                                     }
                                 }
                                 """";

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example of a block that holds a raw string literal on one line: the fix is offered
    /// and lays out the lambda
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-007")]
    public async Task FixRewritesABlockHoldingARawStringLiteralOnOneLine()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x) { Console.WriteLine("""a"""); };
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<int> b = (int x) =>
                                                         {
                                                             Console.WriteLine("""a""");
                                                         };
                                     }
                                 }
                                 """";

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a block holding a verbatim string over several lines is fixed: the line the string starts on moves with the
    /// block, and its later line keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLineOfAVerbatimStringInItsColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                            Console.WriteLine(@"a
                                b");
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
                                         Action<int> b = (int x) =>
                                                         {
                                                             Console.WriteLine(@"a
                                 b");
                                                         };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block holding an interpolated verbatim string whose continuation line starts with a hole is fixed, and
    /// the string's later lines keep their columns
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLinesOfAnInterpolatedVerbatimStringThatStartWithAHoleInTheirColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            var s = $@"Hello
                                {name}
                                done";
                                            Console.WriteLine(s);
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
                                         Action<string> b = (string name) =>
                                                            {
                                                                var s = $@"Hello
                                 {name}
                                 done";
                                                                Console.WriteLine(s);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block holding an interpolated verbatim string whose closing quote starts a line is fixed, and that line
    /// keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheClosingQuoteLineOfAnInterpolatedVerbatimStringInItsColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            var s = $@"Hello {name}
                                ";
                                            Console.WriteLine(s);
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
                                         Action<string> b = (string name) =>
                                                            {
                                                                var s = $@"Hello {name}
                                 ";
                                                                Console.WriteLine(s);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block whose first statement shares the line of the opening brace and holds an interpolated verbatim
    /// string over several lines is fixed: the first statement moves onto a line of its own, the string's later line keeps
    /// its column with the code behind it, and the closing brace starts a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLineOfAnInterpolatedVerbatimStringBehindASharedOpeningBraceLineInItsColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name) { var s = $@"Hello
                                {name}"; Console.WriteLine(s); };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<string> b = (string name) =>
                                                            {
                                                                var s = $@"Hello
                                 {name}"; Console.WriteLine(s);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block holding disabled text with an interpolated verbatim string over several lines: the diagnostic
    /// is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAnInterpolatedVerbatimStringInDisabledText()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                #if NEVER
                                            var s = $@"Hello
                                {name}
                                ";
                                #endif
                                            Console.WriteLine(name);
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block holding a verbatim string whose closing quote starts a line is fixed, and that line keeps its
    /// column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheClosingQuoteLineOfAVerbatimStringInItsColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            var s = @"Hello
                                ";
                                            Console.WriteLine(s + name);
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
                                         Action<string> b = (string name) =>
                                                            {
                                                                var s = @"Hello
                                 ";
                                                                Console.WriteLine(s + name);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block holding an interpolated verbatim string whose continuation lines start with text is fixed, and the
    /// later lines keep their columns
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLinesOfAnInterpolatedVerbatimStringThatStartWithTextInTheirColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            var s = $@"Hello
                                dear {name}
                                done";
                                            Console.WriteLine(s);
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
                                         Action<string> b = (string name) =>
                                                            {
                                                                var s = $@"Hello
                                 dear {name}
                                 done";
                                                                Console.WriteLine(s);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block that only returns an interpolated verbatim string whose continuation line starts with a hole
    /// in column 0 is rewritten as an expression body, and the continuation line keeps its columns, so the string's
    /// value stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    public async Task FixRewritesASingleReturnOfAnInterpolatedVerbatimStringAsAnExpressionBodyAndKeepsItsValue()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<string, string> b = {|RH3004:delegate|} (string name)
                                        {
                                            return $@"Hello
                                {name}";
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
                                         Func<string, string> b = (string name) => $@"Hello
                                 {name}";
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a block holding interpolated verbatim strings whose later lines start with a hole, at the closing quote, or
    /// inside a hole is fixed, and every later line keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLinesOfInterpolatedVerbatimStringsWithHolesAndClosingQuotesThatStartLines(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            var s = $@"Hello
                                {name}
                                ";
                                            var t = $@"Hello {
                                                name} done";
                                            Console.WriteLine(s + t);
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
                                         Action<string> b = (string name) =>
                                                            {
                                                                var s = $@"Hello
                                 {name}
                                 ";
                                                                var t = $@"Hello {
                                                 name} done";
                                                                Console.WriteLine(s + t);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block holding an interpolated verbatim string with a hole that spans lines is fixed, and the hole's later
    /// line keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLineOfAHoleThatSpansLinesInItsColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            var t = $@"Hello {
                                                name} done";
                                            Console.WriteLine(t);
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
                                         Action<string> b = (string name) =>
                                                            {
                                                                var t = $@"Hello {
                                                 name} done";
                                                                Console.WriteLine(t);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block holding a verbatim string that starts a line and continues on the next is fixed: the line the
    /// string starts on moves with the block, and its later line keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixMovesAVerbatimStringThatStartsALineAndKeepsItsLaterLineInItsColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action b = {|RH3004:delegate|} ()
                                        {
                                            Console.WriteLine(
                                                @"a
                                b");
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
                                         Action b = () =>
                                                    {
                                                        Console.WriteLine(
                                                            @"a
                                 b");
                                                    };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block whose first statement shares the line of the opening brace and opens an interpolated verbatim
    /// string over two lines is fixed: the string's later line keeps its column and does not count for the leftmost line,
    /// and the later statement, which starts left of the first statement, moves into the statement column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLineOfAStringBehindASharedOpeningBraceLineAndMovesTheLaterStatementIntoTheStatementColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> c = {|RH3004:delegate|} (string name) { var s = $@"Hello
                                {name}";
                                            Console.WriteLine(s);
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
                                         Action<string> c = (string name) =>
                                                            {
                                                                var s = $@"Hello
                                 {name}";
                                                                Console.WriteLine(s);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block holding disabled text whose string over several lines closes before the directive that ends the
    /// disabled text: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAStringOfDisabledTextThatClosesBeforeTheEndingDirective()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            Console.WriteLine(name);
                                #if DEBUG
                                            Console.WriteLine($@"Hello
                                {name}");
                                #endif
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block holding a conditional chain whose active branch, with <c>DEBUG</c> defined, holds an
    /// interpolated verbatim string over several lines, in a document whose line breaks are CRLF: the diagnostic is
    /// reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAMultiLineStringOfAnActiveBranchWithDebugAndCarriageReturnLineFeed()
    {
        var testCode = NormalizeToCarriageReturnLineFeed("""
                                                         using System;

                                                         class C
                                                         {
                                                             void M()
                                                             {
                                                                 Action<string> b = {|RH3004:delegate|} (string name)
                                                                 {
                                                                     Console.WriteLine(name);
                                                         #if DEBUG
                                                                     Console.WriteLine($@"Hello
                                                         {name}");
                                                         #endif
                                                                 };
                                                             }
                                                         }
                                                         """);

        await VerifyNoCodeFixIsOffered(testCode, DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifies the specification example of a verbatim string that starts in disabled text and is not closed before
    /// the directive that ends that disabled text: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAStringThatDisabledTextLeavesOpen()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            Console.WriteLine(name);
                                #if A
                                            Console.WriteLine(@"Hello
                                #elif B
                                            world");
                                #endif
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a verbatim string that the disabled text of the <c>#elif</c> branch would
    /// leave open, with <c>A</c> defined so the string is active code and spans the directive: the diagnostic is
    /// reported and no code fix is offered, as without the symbol
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAStringThatDisabledTextLeavesOpenWithTheFirstBranchActive()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            Console.WriteLine(name);
                                #if A
                                            Console.WriteLine(@"Hello
                                #elif B
                                            world");
                                #endif
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, DocumentationMode.Parse, "A");
    }

    /// <summary>
    /// Verifies the specification example of a conditional chain wholly outside the anonymous method whose
    /// <c>#else</c> line lies inside a verbatim string of the block with <c>A</c> defined: the block holds no directive,
    /// the string holds a line that starts with <c>#</c>, the diagnostic is reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAStringOfAnActiveBranchOpenedBeforeTheAnonymousMethodThatHoldsADirectiveLine()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                #if A
                                        Action a = {|RH3004:delegate|} ()
                                        {
                                            var s = @"x
                                #else
                                        Action a = () => { var s = @"
                                            ; // ";
                                            Console.WriteLine(s); };
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a verbatim string holding a line that starts with <c>#</c> in a document
    /// without any conditional directive: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAStringThatHoldsALineStartingWithHashWithoutAnyDirective()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action b = {|RH3004:delegate|} ()
                                        {
                                            Console.WriteLine(@"a
                                #b");
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a verbatim string holding a line that starts with <c>#</c> in a document whose line breaks are CRLF:
    /// the diagnostic is reported and no code fix is offered, as with LF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAStringThatHoldsALineStartingWithHashWithCarriageReturnLineFeed()
    {
        var testCode = NormalizeToCarriageReturnLineFeed("""
                                                         using System;

                                                         class C
                                                         {
                                                             void M()
                                                             {
                                                                 Action b = {|RH3004:delegate|} ()
                                                                 {
                                                                     Console.WriteLine(@"a
                                                         #b");
                                                                 };
                                                             }
                                                         }
                                                         """);

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a verbatim string holding a line whose first character other than whitespace is <c>#</c>, behind
    /// leading spaces: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAStringThatHoldsALineStartingWithHashBehindWhitespace()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action b = {|RH3004:delegate|} ()
                                        {
                                            Console.WriteLine(@"a
                                    #b");
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block holding a verbatim string over several lines whose later line holds <c>#</c> behind other text:
    /// that line is no <c>#</c> line, so the fix is offered on the block-body path, the line the string starts on moves
    /// with the block, and the later line keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLineOfAStringWhoseLineHoldsHashBehindOtherTextInItsColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action b = {|RH3004:delegate|} ()
                                        {
                                            Console.WriteLine(
                                                @"a
                                b #c");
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
                                         Action b = () =>
                                                    {
                                                        Console.WriteLine(
                                                            @"a
                                 b #c");
                                                    };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a block that only returns a verbatim string over several lines whose
    /// later line starts with <c>#</c>, with no directive in the document: the fix would write an expression body,
    /// but the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForASingleReturnOfAStringThatHoldsALineStartingWithHash()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<string> b = {|RH3004:delegate|} ()
                                        {
                                            return @"a
                                #b";
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block that only returns a verbatim string over several lines whose later line starts with
    /// <c>#</c>, in a document whose line breaks are CRLF: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForASingleReturnOfAStringThatHoldsALineStartingWithHashWithCarriageReturnLineFeed()
    {
        var testCode = NormalizeToCarriageReturnLineFeed("""
                                                         using System;

                                                         class C
                                                         {
                                                             void M()
                                                             {
                                                                 Func<string> b = {|RH3004:delegate|} ()
                                                                 {
                                                                     return @"a
                                                         #b";
                                                                 };
                                                             }
                                                         }
                                                         """);

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block that only returns a verbatim string over several lines whose later line starts with a
    /// form feed in front of <c>#</c>: the form feed is whitespace to the lexer, so the line is a <c>#</c> line, and
    /// the diagnostic is reported with no code fix offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForASingleReturnOfAStringWhoseHashLineStartsWithAFormFeed()
    {
        var template = """
                       using System;

                       class C
                       {
                           void M()
                           {
                               Func<string> b = {|RH3004:delegate|} ()
                               {
                                   return @"a
                       <form-feed>#b";
                               };
                           }
                       }
                       """;

        var testCode = template.Replace("<form-feed>", "\f", System.StringComparison.Ordinal);

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block that only returns a verbatim string over several lines whose later line starts with spaces
    /// and a tab in front of <c>#</c>: the line is a <c>#</c> line, and the diagnostic is reported with no code fix
    /// offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForASingleReturnOfAStringWhoseHashLineStartsWithSpacesAndATab()
    {
        var template = """
                       using System;

                       class C
                       {
                           void M()
                           {
                               Func<string> b = {|RH3004:delegate|} ()
                               {
                                   return @"a
                         <tab>#b";
                               };
                           }
                       }
                       """;

        var testCode = template.Replace("<tab>", "\t", System.StringComparison.Ordinal);

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a block that only returns a verbatim string over several lines without a
    /// <c>#</c> line: the fix writes an expression body, and the later line keeps its columns
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-008")]
    public async Task FixRewritesASingleReturnOfAMultiLineVerbatimStringWithoutAHashLineAsAnExpressionBody()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<string> b = {|RH3004:delegate|} ()
                                        {
                                            return @"a
                                b";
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
                                         Func<string> b = () => @"a
                                 b";
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a block that only returns a verbatim string over several lines without a <c>#</c> line, in a
    /// document whose line breaks are CRLF: the fix writes an expression body, and the later line keeps its columns
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-008")]
    public async Task FixRewritesASingleReturnOfAMultiLineVerbatimStringWithoutAHashLineAsAnExpressionBodyWithCarriageReturnLineFeed()
    {
        var testCode = NormalizeToCarriageReturnLineFeed("""
                                                         using System;

                                                         class C
                                                         {
                                                             void M()
                                                             {
                                                                 Func<string> b = {|RH3004:delegate|} ()
                                                                 {
                                                                     return @"a
                                                         b";
                                                                 };
                                                             }
                                                         }
                                                         """);

        var fixedCode = NormalizeToCarriageReturnLineFeed("""
                                                          using System;

                                                          class C
                                                          {
                                                              void M()
                                                              {
                                                                  Func<string> b = () => @"a
                                                          b";
                                                              }
                                                          }
                                                          """);

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a block that only returns a verbatim string over several lines whose later line holds <c>#</c> only
    /// behind other text: that line is no <c>#</c> line, so the fix writes an expression body, and the later line
    /// keeps its columns
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-008")]
    public async Task FixRewritesASingleReturnOfAStringWhoseLineHoldsHashBehindOtherTextAsAnExpressionBody()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<string> b = {|RH3004:delegate|} ()
                                        {
                                            return @"a
                                b #c";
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
                                         Func<string> b = () => @"a
                                 b #c";
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example of a block holding the <c>#else</c> and <c>#endif</c> of a chain whose
    /// <c>#if</c> stands before <c>delegate</c>, with <c>A</c> defined: the diagnostic is reported and no code fix is
    /// offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainOpenedBeforeTheAnonymousMethodThatEndsInsideItsBlock()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a =
                                #if A
                                            {|RH3004:delegate|} ()
                                            {
                                                Console.WriteLine(1);
                                #else
                                            () =>
                                            {
                                                Console.WriteLine(2);
                                #endif
                                                Console.WriteLine(3);
                                            };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, DocumentationMode.Parse, "A");
    }

    /// <summary>
    /// Verifies the specification example of a block holding only the <c>#endif</c> of a chain whose <c>#if</c> and
    /// <c>#else</c> stand before <c>delegate</c>, with no symbol defined: the diagnostic is reported and no code fix is
    /// offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForABlockThatHoldsOnlyTheEndifOfAChainOpenedBeforeTheAnonymousMethod()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a =
                                #if A
                                            () =>
                                            {
                                                Console.WriteLine(1);
                                #else
                                            {|RH3004:delegate|} ()
                                            {
                                                Console.WriteLine(2);
                                #endif
                                                Console.WriteLine(3);
                                            };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a block holding a verbatim string with a line that starts with
    /// <c>#</c> and the end of a chain opened before <c>delegate</c>, with <c>A</c> defined: the diagnostic is reported
    /// and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainOpenedBeforeTheAnonymousMethodWhoseElseLiesInAStringOfTheBlock()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a =
                                #if A
                                            {|RH3004:delegate|} ()
                                            {
                                                var s = @"a
                                #else
                                            () =>
                                            {
                                                var s = @"
                                            ; // ";
                                #endif
                                                Console.WriteLine(s);
                                            };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block holding the <c>#if</c> of a chain whose <c>#endif</c> stands after the block's closing brace,
    /// without any symbol defined: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainOpenedInsideTheBlockThatEndsAfterItsClosingBrace()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a = {|RH3004:delegate|} ()
                                        {
                                            Console.WriteLine(1);
                                #if A
                                        };
                                #else
                                        };
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block holding the <c>#if</c> of a chain whose <c>#else</c> and <c>#endif</c> stand after the block's
    /// closing brace, with <c>A</c> defined: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainOpenedInsideTheBlockThatEndsAfterItsClosingBraceWithTheFirstBranchActive()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a = {|RH3004:delegate|} ()
                                        {
                                            Console.WriteLine(1);
                                #if A
                                        };
                                #else
                                        };
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, DocumentationMode.Parse, "A");
    }

    /// <summary>
    /// Verifies the specification example of a conditional chain wholly outside the anonymous method, with <c>A</c>
    /// defined: the block holds no directive and no string, the fix is offered, and the lambda is laid out as the
    /// formatter lays it out
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixRewritesAnAnonymousMethodInsideAChainThatLiesWhollyOutsideIt()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                #if A
                                        Action a = {|RH3004:delegate|} () { Console.WriteLine(1); };
                                #else
                                        Action a = () => Console.WriteLine(2);
                                #endif
                                    }
                                }
                                """;

        const string fixedCode = """
                                 #define A
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                 #if A
                                         Action a = () =>
                                                    {
                                                        Console.WriteLine(1);
                                                    };
                                 #else
                                         Action a = () => Console.WriteLine(2);
                                 #endif
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a conditional chain in column 0 inside a block whose lines the fix would move left, with <c>DEBUG</c>
    /// defined: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAColumnZeroConditionalChainInABlockWhoseLinesWouldMoveLeft()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void Run(Action a)
                                    {
                                    }

                                    void Foo()
                                    {
                                    }

                                    void M()
                                    {
                                        Run(
                                            {|RH3004:delegate|} ()
                                                {
                                #if DEBUG
                                                    Foo();
                                #endif
                                                });
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, test => test.SolutionTransforms.Add(DefineDebug));
    }

    /// <summary>
    /// Verifies <c>#region</c> and <c>#endregion</c> lines inside a block whose shift would cross column 0: the
    /// diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForRegionDirectivesInABlockWhoseShiftWouldCrossColumnZero()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void Run(Action a)
                                    {
                                    }

                                    void Foo()
                                    {
                                    }

                                    void M()
                                    {
                                        Run(
                                            {|RH3004:delegate|} ()
                                                {
                                  #region Calls
                                                    Foo();
                                  #endregion
                                                });
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block whose first statement stands in a conditional branch, active with <c>DEBUG</c> defined, in
    /// front of a statement in another column: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAConditionalStatementInFrontOfAStatementInAnotherColumnWithDebug()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                #if DEBUG
                                            Console.WriteLine(x);
                                #endif
                                                Console.WriteLine(-x);
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, test => test.SolutionTransforms.Add(DefineDebug));
    }

    /// <summary>
    /// Verifies a block whose first statement is disabled text in front of a statement in another column: the
    /// diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForADisabledStatementInFrontOfAStatementInAnotherColumn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                #if DEBUG
                                            Console.WriteLine(x);
                                #endif
                                                Console.WriteLine(-x);
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block holding a delimited comment over several lines that starts in column 0 is fixed: the comment's
    /// first line is a comment line in column 0, and its later line a later line of the comment, so both keep their columns
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsBothLinesOfADelimitedCommentThatStartsInColumnZeroAndSpansLines(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                            Console.WriteLine(x);
                                /* Console.WriteLine(x + 1);
                                   Console.WriteLine(x + 2); */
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
                                         Action<int> b = (int x) =>
                                                         {
                                                             Console.WriteLine(x);
                                 /* Console.WriteLine(x + 1);
                                    Console.WriteLine(x + 2); */
                                                         };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block holding a delimited comment over several lines that starts in another column than 0 is fixed: the
    /// comment's first line moves with the block, and its later line keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixMovesTheFirstLineOfADelimitedCommentThatSpansLinesAndKeepsItsLaterLineInItsColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                            Console.WriteLine(x);
                                            /* Console.WriteLine(x + 3);
                                               Console.WriteLine(x + 4); */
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
                                         Action<int> b = (int x) =>
                                                         {
                                                             Console.WriteLine(x);
                                                             /* Console.WriteLine(x + 3);
                                                Console.WriteLine(x + 4); */
                                                         };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block holding two delimited comments over several lines, one starting in column 0 and one in another
    /// column, is fixed: the comment in column 0 keeps both lines, the other one moves its first line, and every later line
    /// keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLinesOfTwoDelimitedCommentsThatSpanLinesAsTheLineRuleClassifiesThem(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                            Console.WriteLine(x);
                                /* Console.WriteLine(x + 1);
                                   Console.WriteLine(x + 2); */
                                            /* Console.WriteLine(x + 3);
                                               Console.WriteLine(x + 4); */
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
                                         Action<int> b = (int x) =>
                                                         {
                                                             Console.WriteLine(x);
                                 /* Console.WriteLine(x + 1);
                                    Console.WriteLine(x + 2); */
                                                             /* Console.WriteLine(x + 3);
                                                Console.WriteLine(x + 4); */
                                                         };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment over several lines that, with <c>A</c> defined, holds
    /// the <c>#else</c> of a chain standing wholly outside the anonymous method: the diagnostic is reported and no code
    /// fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAMultiLineCommentThatHidesTheElseOfAChainAroundTheAnonymousMethod()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                #if A
                                        Action a = {|RH3004:delegate|} ()
                                        {
                                            /* x
                                #else
                                        Action a = () => { var s = @"
                                            */ ";//".ToString();
                                            Console.WriteLine(1); };
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a delimited documentation comment over several lines that, with <c>A</c> defined, holds the
    /// <c>#else</c> of a chain standing wholly outside the anonymous method: the diagnostic is reported and no code fix
    /// is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAMultiLineDocumentationCommentThatHidesTheElseOfAChainAroundTheAnonymousMethod()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                #if A
                                        Action a = {|RH3004:delegate|} ()
                                        {
                                            /** x
                                #else
                                        Action a = () => { var s = @"
                                            */ ";//".ToString();
                                            Console.WriteLine(1); };
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a delimited comment over several lines that, with <c>A</c> defined, holds the <c>#else</c> of a chain
    /// inside the block: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAMultiLineCommentThatHidesTheElseOfAChainInsideTheBlock()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a = {|RH3004:delegate|} ()
                                        {
                                #if A
                                            /* x
                                #else
                                            var s = @"
                                            */ ";//".ToString();
                                #endif
                                            Console.WriteLine(1);
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a verbatim string over several lines whose <c>#else</c> line starts with a
    /// form feed, which is a directive line without <c>A</c>: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAStringWhoseDirectiveLineStartsWithAFormFeed()
    {
        var template = """
                       #define A
                       using System;

                       class C
                       {
                           void M()
                           {
                       #if A
                               Action a = {|RH3004:delegate|} ()
                               {
                                   var s = @"x
                       <form-feed>#else
                               Action a = () => { var s = @"
                                   ; // ";
                                   Console.WriteLine(s); };
                       #endif
                           }
                       }
                       """;

        var testCode = template.Replace("<form-feed>", "\f", System.StringComparison.Ordinal);

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of blocks holding a verbatim string, a delimited comment, and an interpolated
    /// verbatim string over several lines without a line starting with #: both anonymous methods are fixed, the later lines
    /// of the strings and of the comment keep their columns, also the line whose # stands behind other text, and the other
    /// lines move with the block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task SpecExampleStringsAndCommentsThatSpanLinesWithoutAHashLineKeepTheFix(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action b = {|RH3004:delegate|} ()
                                        {
                                            Console.WriteLine(
                                                @"a
                                b #c");
                                            /* first
                                               second */
                                        };
                                        Action<string> c = {|RH3004:delegate|} (string name)
                                        {
                                            var s = $@"Hello
                                {name}";
                                            Console.WriteLine(s);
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
                                         Action b = () =>
                                                    {
                                                        Console.WriteLine(
                                                            @"a
                                 b #c");
                                                        /* first
                                                second */
                                                    };
                                         Action<string> c = (string name) =>
                                                            {
                                                                var s = $@"Hello
                                 {name}";
                                                                Console.WriteLine(s);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a block that returns a verbatim string whose <c>#else</c> line ends the
    /// chain's first branch, with <c>A</c> defined: the fix would write an expression body and delete text that is
    /// the inside of a string without <c>A</c>, so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAReturnedStringThatHidesTheElseOfAChainAroundTheAnonymousMethod()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                #if A
                                        Func<string> f = {|RH3004:delegate|} () { return @"
                                #else
                                        Func<string> f = () =>
                                "; }; //";
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment in the parameter list whose <c>#else</c> line ends
    /// the chain's first branch, on the block-body path, with <c>A</c> defined: the diagnostic is reported and no
    /// code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAParameterListCommentThatHidesTheElseOfAChainOnTheBlockBodyPath()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                #if A
                                        Action<int> a = {|RH3004:delegate|} (int x /*
                                #else
                                        var s = @"
                                        */)
                                        {
                                            Console.WriteLine(x);
                                        }; //";
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment in the parameter list whose <c>#else</c> line ends
    /// the chain's first branch, on the expression-body path, with <c>A</c> defined: the diagnostic is reported and
    /// no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAParameterListCommentThatHidesTheElseOfAChainOnTheExpressionBodyPath()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                #if A
                                        Func<int, int> a = {|RH3004:delegate|} (int x /*
                                #else
                                        var s = @"
                                        */) { return x; }; //";
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a block that only returns a raw string literal over several lines
    /// whose later line starts with <c>#</c> behind spaces, with no directive in the document: the fix would write an
    /// expression body, but the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-007")]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForASingleReturnOfAMultiLineRawStringLiteralThatHoldsALineStartingWithHash()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<string> c = {|RH3004:delegate|} ()
                                        {
                                            return """
                                                a
                                                #b
                                                """;
                                        };
                                    }
                                }
                                """";

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment over several lines without a <c>#</c> line in the
    /// parameter list, on the block-body path, with no directive in the document: the diagnostic is reported and no
    /// code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForADelimitedCommentInTheParameterListThatSpansLinesOnTheBlockBodyPath()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> e = {|RH3004:delegate|} (int x /* first
                                                                                     second */)
                                        {
                                            Console.WriteLine(x);
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a delimited comment over several lines without a <c>#</c> line in the parameter list, on the
    /// block-body path, in a document whose line breaks are CRLF: the diagnostic is reported and no code fix is
    /// offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForADelimitedCommentInTheParameterListThatSpansLinesOnTheBlockBodyPathWithCarriageReturnLineFeed()
    {
        var testCode = NormalizeToCarriageReturnLineFeed("""
                                                         using System;

                                                         class C
                                                         {
                                                             void M()
                                                             {
                                                                 Action<int> e = {|RH3004:delegate|} (int x /* first
                                                                                                              second */)
                                                                 {
                                                                     Console.WriteLine(x);
                                                                 };
                                                             }
                                                         }
                                                         """);

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a delimited comment over several lines in the parameter list whose later line starts with <c>#</c>,
    /// on the expression-body path, with no directive in the document: the diagnostic is reported and no code fix
    /// is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForAParameterListCommentWithAHashLineOnTheExpressionBodyPath()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = {|RH3004:delegate|} (int x /* first
                                #second */)
                                        {
                                            return x;
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a block holding a delimited comment over several lines behind the first statement, in a document whose
    /// line breaks are CRLF: only a comment behind whose <c>*/</c> the first statement starts withholds the fix, so the
    /// fix is offered, the comment's first line moves with the block, and its later line keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLineOfADelimitedCommentBehindTheFirstStatementInItsColumnWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action b = {|RH3004:delegate|} ()
                                        {
                                            Console.WriteLine(1);
                                            /* first
                                               second */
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
                                         Action b = () =>
                                                    {
                                                        Console.WriteLine(1);
                                                        /* first
                                                second */
                                                    };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies the specification example of a block whose strings and comments each stand on one line: the fix is
    /// offered and moves the lines as the layout requirement states
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixRewritesABlockWhoseStringsAndCommentsEachStandOnOneLine()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            // Greets the user.
                                            Console.WriteLine("Hello " + name); /* done */
                                            Console.WriteLine($"{name}!");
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
                                         Action<string> b = (string name) =>
                                                            {
                                                                // Greets the user.
                                                                Console.WriteLine("Hello " + name); /* done */
                                                                Console.WriteLine($"{name}!");
                                                            };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a block whose strings and comments each stand on one line in a document whose line breaks are CRLF: the
    /// fix is offered and keeps the line breaks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixRewritesABlockWhoseStringsAndCommentsEachStandOnOneLineWithCarriageReturnLineFeed()
    {
        var testCode = NormalizeToCarriageReturnLineFeed("""
                                                         using System;

                                                         class C
                                                         {
                                                             void M()
                                                             {
                                                                 Action<string> b = delegate (string name)
                                                                 {
                                                                     // Greets the user.
                                                                     Console.WriteLine("Hello " + name); /* done */
                                                                     Console.WriteLine($"{name}!");
                                                                 };
                                                             }
                                                         }
                                                         """);

        var expectedCode = NormalizeToCarriageReturnLineFeed("""
                                                             using System;

                                                             class C
                                                             {
                                                                 void M()
                                                                 {
                                                                     Action<string> b = (string name) =>
                                                                                        {
                                                                                            // Greets the user.
                                                                                            Console.WriteLine("Hello " + name); /* done */
                                                                                            Console.WriteLine($"{name}!");
                                                                                        };
                                                                 }
                                                             }
                                                             """);

        Assert.AreEqual(expectedCode, await ApplyCodeFixAsync(testCode));
    }

    /// <summary>
    /// Verifies the specification example of a chain that starts in the parameter list and ends in the block, with
    /// <c>A</c> defined: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainFromTheParameterListIntoTheBlock()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> a = {|RH3004:delegate|} (
                                #if A
                                            int x)
                                        {
                                            Console.WriteLine(x);
                                #else
                                            int x) { Console.WriteLine(-x);
                                #endif
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a chain that starts in the parameter list and ends in the block, with no symbol defined: the diagnostic
    /// is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainFromTheParameterListIntoTheBlockWithoutTheSymbol()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> a = {|RH3004:delegate|} (
                                #if A
                                            int x)
                                        {
                                            Console.WriteLine(x);
                                #else
                                            int x) { Console.WriteLine(-x);
                                #endif
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a chain that starts in the parameter list and ends after the anonymous method, with <c>A</c> defined:
    /// the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainFromTheParameterListPastTheAnonymousMethod()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> a = {|RH3004:delegate|} (
                                #if A
                                            int x)
                                        {
                                            Console.WriteLine(x);
                                        };
                                #else
                                            int x) { Console.WriteLine(-x); };
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a chain that starts in the parameter list and ends after an anonymous method whose block only returns a
    /// value, with <c>A</c> defined: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainFromTheParameterListPastTheAnonymousMethodOnTheExpressionBodyPath()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = {|RH3004:delegate|} (
                                #if A
                                            int x)
                                        {
                                            return x;
                                        };
                                #else
                                            int x) { return -x; };
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a chain wholly inside the parameter list of an anonymous method whose
    /// block only returns a value: the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainInsideTheParameterListOnTheExpressionBodyPath()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> f = {|RH3004:delegate|} (
                                #if A
                                            int x
                                #else
                                            int x
                                #endif
                                            ) { return x + 1; };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a <c>#region</c> before <c>delegate</c> whose <c>#endregion</c> stands in the block: the diagnostic is
    /// reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForARegionBeforeTheAnonymousMethodThatEndsInsideItsBlock()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a =
                                #region R
                                            {|RH3004:delegate|} ()
                                            {
                                                Console.WriteLine(1);
                                #endregion
                                                Console.WriteLine(2);
                                            };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a chain and a <c>#region</c> that start before <c>delegate</c> and end in
    /// the block, with <c>A</c> defined: each diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForAChainAndARegionThatCrossTheDelegateKeyword()
    {
        const string testCode = """
                                #define A
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a =
                                #if A
                                            {|RH3004:delegate|} ()
                                            {
                                                Console.WriteLine(1);
                                #else
                                            () =>
                                            {
                                                Console.WriteLine(2);
                                #endif
                                                Console.WriteLine(3);
                                            };
                                        Action b =
                                #region Init
                                            {|RH3004:delegate|} ()
                                            {
                                                Console.WriteLine(1);
                                #endregion
                                            };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a <c>#region</c> in the block whose <c>#endregion</c> stands after the anonymous method: the diagnostic
    /// is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForARegionInsideTheBlockThatEndsAfterTheAnonymousMethod()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a = {|RH3004:delegate|} ()
                                                   {
                                                       Console.WriteLine(1);
                                #region R
                                                       Console.WriteLine(2);
                                                   };
                                #endregion
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of <c>#region</c> and <c>#pragma</c> directives inside the block: the
    /// diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixWithheldForRegionAndPragmaDirectivesInsideTheBlock()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                #region Output
                                #pragma warning disable CS0168
                                            Console.WriteLine(x);
                                #pragma warning restore CS0168
                                #endregion
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method inside a region whose <c>#region</c> and <c>#endregion</c> stand wholly outside it:
    /// the fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-009")]
    public async Task FixRewritesAnAnonymousMethodInsideARegionThatLiesWhollyOutsideIt()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                #region Init
                                        Action a = {|RH3004:delegate|} () { Console.WriteLine(1); };
                                #endregion
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                 #region Init
                                         Action a = () =>
                                                    {
                                                        Console.WriteLine(1);
                                                    };
                                 #endregion
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a refused comment in the block of the anonymous method withholds the fix: the fix formats the
    /// lambda it builds, which keeps the block and so the comment, and the formatter refuses it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    public async Task NoFixIsOfferedWhenTheAnonymousMethodBodyHoldsACommentTheFormatterRefuses()
    {
        const string source = """
                              using System;

                              public class Test
                              {
                                  public Func<int, int> Run()
                                  {
                                      return {|RH3004:delegate|}(int x)
                                             {
                                                 int /* c */ y = x;

                                                 return y;
                                             };
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies a block holding an interpolated verbatim string written with @$" whose continuation line starts with a hole
    /// is fixed, and that line keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLineOfAnAtDollarInterpolatedStringThatStartsWithAHoleInItsColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<string> b = {|RH3004:delegate|} (string name)
                                        {
                                            var s = @$"Hello
                                {name}";
                                            Console.WriteLine(s);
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
                                         Action<string> b = (string name) =>
                                                            {
                                                                var s = @$"Hello
                                 {name}";
                                                                Console.WriteLine(s);
                                                            };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block holding a regular interpolated string whose hole spans lines is fixed, and the hole's later line
    /// keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3004-006")]
    [Requirement("RH3004-008")]
    public async Task FixKeepsTheLaterLineOfAHoleThatSpansLinesInARegularInterpolatedStringInItsColumn(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = {|RH3004:delegate|} (int x)
                                        {
                                            var s = $"{x
                                                + 1}";
                                            Console.WriteLine(s);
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
                                         Action<int> b = (int x) =>
                                                         {
                                                             var s = $"{x
                                                 + 1}";
                                                             Console.WriteLine(s);
                                                         };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment over two lines in the parameter list on the
    /// expression-body path, next to a comment on one line: both anonymous methods are fixed, the later line of the
    /// comment keeps its column although it no longer stands under the comment's first line, the comment on one line
    /// moves with the parameter list, and formatting the result changes nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentThatSpansLinesInItsColumn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = {|RH3004:delegate|} (int x /* first
                                                                              second */) { return x; };
                                        Func<int, int> c = {|RH3004:delegate|} (int x /* note */) { return x; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> a = (int x /* first
                                                                               second */) => x;
                                         Func<int, int> c = (int x /* note */) => x;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines in the parameter list whose later line stands left of the column the
    /// parameter list moves to: the fix is offered, the later line keeps its column, and the expression body follows on
    /// the comment's last line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentLeftOfTheNewParameterListColumn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> g = {|RH3004:delegate|} (int x /* first
                                            second */) { return x; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> g = (int x /* first
                                             second */) => x;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines in the parameter list whose later line stands left of the column the
    /// parameter list moves to, in a document whose line breaks are CRLF: the fix is offered, the later line keeps its
    /// column, and the line breaks stay CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentLeftOfTheNewParameterListColumnWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> g = {|RH3004:delegate|} (int x /* first
                                            second */) { return x; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> g = (int x /* first
                                             second */) => x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies a delimited comment over two lines in the parameter list of an <c>async</c> anonymous method on the
    /// expression-body path: the parameter list moves behind <c>async</c> and one space, the later line of the comment
    /// keeps its column, and the expression body follows on the comment's last line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentOfAnAsyncAnonymousMethod()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, Task<int>> g = async {|RH3004:delegate|} (int x /* first
                                                    second */) { return await Task.FromResult(x); };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Threading.Tasks;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, Task<int>> g = async (int x /* first
                                                     second */) => await Task.FromResult(x);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment over two lines in the parameter list with the closing
    /// parenthesis on a line after the comment's last line: the fix is offered, the later line of the comment keeps its
    /// column, the arrow and the expression body follow the closing parenthesis on its line, and formatting the result
    /// changes nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixPlacesTheExpressionBodyBehindAClosingParenthesisOnALineAfterTheParameterListComment()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> g = {|RH3004:delegate|} (int x /* first
                                            second */
                                            ) { return x; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> g = (int x /* first
                                             second */
                                                             ) => x;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines in the parameter list with the closing parenthesis on a line after
    /// the comment's last line, in a document whose line breaks are CRLF: the arrow and the expression body follow the
    /// closing parenthesis on its line, and the line breaks stay CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixPlacesTheExpressionBodyBehindAClosingParenthesisOnALineAfterTheParameterListCommentWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> g = {|RH3004:delegate|} (int x /* first
                                            second */
                                            ) { return x; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> g = (int x /* first
                                             second */
                                                             ) => x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment over two lines behind a comma next to one between a
    /// parameter and a comma on a later line: the first anonymous method is fixed with the later line of the comment in
    /// its column, and for the second the diagnostic stays and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    [Requirement("SHARED-FIX-010")]
    public async Task FixKeepsAParameterListCommentBehindACommaAndIsWithheldForOneInFrontOfACommaOnALaterLine()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int, int> a = {|RH3004:delegate|} (int x, /* first
                                            second */ int y) { return x + y; };
                                        Func<int, int, int> b = {|RH3004:delegate|} (int x /* first
                                            second */, int y) { return x + y; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int, int> a = (int x, /* first
                                             second */ int y) => x + y;
                                         Func<int, int, int> b = {|RH3004:delegate|} (int x /* first
                                             second */, int y) { return x + y; };
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies a delimited comment over two lines between a parameter and the comma behind it, with the comma on a
    /// later line than the parameter: the formatter refuses the lambda the fix builds, so the diagnostic is reported
    /// and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    [Requirement("SHARED-FIX-010")]
    public async Task FixWithheldForAParameterListCommentBetweenAParameterAndACommaOnALaterLine()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int, int> b = {|RH3004:delegate|} (int x /* first
                                                    second */, int y) { return x + y; };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines between the opening parenthesis and the first parameter: the fix is
    /// offered, the later line of the comment keeps its column, and the space between the comment and the parameter is
    /// removed as for a comment on one line there
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfACommentInFrontOfTheFirstParameter()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> g = {|RH3004:delegate|} ( /* first
                                                    second */ int x) { return x; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> g = ( /* first
                                                     second */int x) => x;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a comment written with two asterisks over two lines in the parameter list on the expression-body path:
    /// the fix is offered, and the later line of the comment keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfADelimitedDocumentationCommentInTheParameterList()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> g = {|RH3004:delegate|} (int x /** first
                                                    second */) { return x; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> g = (int x /** first
                                                     second */) => x;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines in a parameter list that starts on the line after <c>delegate</c>:
    /// the lambda starts where the anonymous method started, the parameter list and the comment's first line move into
    /// the column of <c>delegate</c>, and the later line of the comment keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixMovesTheParameterListOntoTheLineOfDelegateAndKeepsTheLaterCommentLine()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> g = {|RH3004:delegate|}
                                                    (int x /* first
                                                    second */) { return x; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> g = (int x /* first
                                                     second */) => x;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines in the parameter list whose later line starts in column 0: the fix
    /// is offered, and the later line stays in column 0
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentInColumnZero()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> g = {|RH3004:delegate|} (int x /* first
                                        second */) { return x; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> g = (int x /* first
                                         second */) => x;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a delimited comment over three lines in the parameter list whose later lines stand in different
    /// columns: the fix is offered, and every later line keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsEveryLaterLineOfAParameterListCommentOverThreeLines()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> g = {|RH3004:delegate|} (int x /* first
                                                        second
                                                    third */) { return x; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> g = (int x /* first
                                                         second
                                                     third */) => x;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines in the parameter list of an anonymous method whose single
    /// <c>return</c> statement stands in a block on lines of its own: the fix writes an expression body behind the
    /// comment's last line, and the later line of the comment keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentWhenTheBlockStandsOnLinesOfItsOwn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> g = {|RH3004:delegate|} (int x /* first
                                                    second */)
                                                {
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
                                         Func<int, int> g = (int x /* first
                                                     second */) => x;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment that opens behind the opening brace and ends in front
    /// of the block's first statement, once in front of a call and once in front of the block's only statement, a
    /// <c>return</c>: the comment keeps the block a block body, the diagnostics are reported, and no code fix is
    /// offered for either
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-008")]
    public async Task FixWithheldForADelimitedCommentThatOpensBehindTheOpeningBraceAndEndsInFrontOfTheFirstStatement()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void Foo()
                                    {
                                    }

                                    void M()
                                    {
                                        Action a = {|RH3004:delegate|} () { /* first
                                            second */ Foo();
                                        };
                                        Func<int, int> b = {|RH3004:delegate|} (int x) { /* first
                                            second */ return x;
                                        };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Defines the preprocessor symbol <c>DEBUG</c> for the test project
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <returns>Solution</returns>
    private static Solution DefineDebug(Solution solution, ProjectId projectId)
    {
        return solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                   ? solution.WithProjectParseOptions(projectId, parseOptions.WithPreprocessorSymbols("DEBUG"))
                   : solution;
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    public Func<int, Func<int, int>> GetCurried()
                                    {
                                        return {|#0:delegate|}(int x)
                                        {
                                            return {|#1:delegate|}(int y) { return x + y; };
                                        };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class Test
                                 {
                                     public Func<int, Func<int, int>> GetCurried()
                                     {
                                         return (int x) => (int y) => x + y;
                                     }
                                 }
                                 """;

        // Verifying anonymous methods nested in expressions are reported and fixed
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3004UseLambdaSyntaxAnalyzer.DiagnosticId, MessageFormat, 2),
                                  config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}