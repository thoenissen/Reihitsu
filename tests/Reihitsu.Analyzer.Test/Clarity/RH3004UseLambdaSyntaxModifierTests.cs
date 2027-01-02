using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3004UseLambdaSyntaxCodeFixProvider"/> on the modifiers <c>static</c> and <c>async</c> the lambda keeps, the gaps around them, and the layout behind them
/// </summary>
[TestClass]
public class RH3004UseLambdaSyntaxModifierTests : BatchCodeFixTestsBase<RH3004UseLambdaSyntaxAnalyzer, RH3004UseLambdaSyntaxCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a static anonymous method becomes a static lambda, static and async keep the
    /// order they were written in, and the block of a static lambda aligns under its parameter list, or under async where
    /// the lambda has it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-006")]
    public async Task SpecExampleStaticAndAsyncAreKeptInTheOrderWritten()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = static {|RH3004:delegate|} (int x) { return x + 1; };
                                        Action<int> b = static {|RH3004:delegate|} (int x) { Console.WriteLine(x); };
                                        Func<Task> c = static async {|RH3004:delegate|} () { await Task.Delay(1); };
                                        Func<Task> d = async static {|RH3004:delegate|} () { await Task.Delay(1); };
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
                                         Func<int, int> a = static (int x) => x + 1;
                                         Action<int> b = static (int x) =>
                                                                {
                                                                    Console.WriteLine(x);
                                                                };
                                         Func<Task> c = static async () =>
                                                               {
                                                                   await Task.Delay(1);
                                                               };
                                         Func<Task> d = async static () =>
                                                        {
                                                            await Task.Delay(1);
                                                        };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a static anonymous method passed as an argument becomes a static lambda with an expression body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    public async Task FixOfAStaticAnonymousMethodInAnArgumentKeepsStatic()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        N(static {|RH3004:delegate|} (int x) { return x + 1; });
                                    }

                                    void N(Func<int, int> f)
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         N(static (int x) => x + 1);
                                     }

                                     void N(Func<int, int> f)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the block of the static lambda the fix writes aligns under the opening parenthesis of the parameter list,
    /// behind static, in a document whose line breaks are LF, and that the formatter leaves the result unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-006")]
    public async Task FixOfAStaticBlockBodyAlignsTheBlockUnderTheParameterList()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = static {|RH3004:delegate|} (int x) { Console.WriteLine(x); };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<int> b = static (int x) =>
                                                                {
                                                                    Console.WriteLine(x);
                                                                };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies the block of the static lambda the fix writes aligns under the opening parenthesis of the parameter list,
    /// behind static, in a document whose line breaks are CRLF, and that the line breaks stay CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-006")]
    public async Task FixOfAStaticBlockBodyAlignsTheBlockUnderTheParameterListWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = static {|RH3004:delegate|} (int x) { Console.WriteLine(x); };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action<int> b = static (int x) =>
                                                                {
                                                                    Console.WriteLine(x);
                                                                };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies the block of the static async lambda the fix writes aligns under async, in a document whose line breaks are
    /// LF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-006")]
    public async Task FixOfAStaticAsyncBlockBodyAlignsTheBlockUnderAsync()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M()
                                    {
                                        Func<Task> c = static async {|RH3004:delegate|} () { await Task.Delay(1); };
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
                                         Func<Task> c = static async () =>
                                                               {
                                                                   await Task.Delay(1);
                                                               };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies the block of the static async lambda the fix writes aligns under async, in a document whose line breaks are
    /// CRLF, and that the line breaks stay CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-006")]
    public async Task FixOfAStaticAsyncBlockBodyAlignsTheBlockUnderAsyncWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M()
                                    {
                                        Func<Task> c = static async {|RH3004:delegate|} () { await Task.Delay(1); };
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
                                         Func<Task> c = static async () =>
                                                               {
                                                                   await Task.Delay(1);
                                                               };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies a block the formatter laid out under delegate of a static anonymous method keeps its column: the opening
    /// parenthesis of the lambda takes the column delegate stood in, in a document whose line breaks are LF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-006")]
    public async Task FixOfAStaticBlockTheFormatterLaidOutKeepsItsColumn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = static {|RH3004:delegate|} (int x)
                                                               {
                                                                   Console.WriteLine(x);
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
                                         Action<int> b = static (int x) =>
                                                                {
                                                                    Console.WriteLine(x);
                                                                };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies a block the formatter laid out under delegate of a static anonymous method keeps its column, in a document
    /// whose line breaks are CRLF, and that the line breaks stay CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-006")]
    public async Task FixOfAStaticBlockTheFormatterLaidOutKeepsItsColumnWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> b = static {|RH3004:delegate|} (int x)
                                                               {
                                                                   Console.WriteLine(x);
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
                                         Action<int> b = static (int x) =>
                                                                {
                                                                    Console.WriteLine(x);
                                                                };
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies a static anonymous method passed as an argument, with its block on lines of its own in the columns of the
    /// statement, becomes a static lambda whose block and statements move under the opening parenthesis of the parameter
    /// list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-006")]
    public async Task FixOfAStaticBlockOnLinesOfItsOwnInAnArgumentMovesTheBlockUnderTheParameterList()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        N(static {|RH3004:delegate|} (int x)
                                        {
                                            Console.WriteLine(x);
                                        });
                                    }

                                    void N(Action<int> f)
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         N(static (int x) =>
                                                  {
                                                      Console.WriteLine(x);
                                                  });
                                     }

                                     void N(Action<int> f)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies a static anonymous method returned by a return statement and by a yield return statement becomes a static
    /// lambda
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    public async Task FixKeepsStaticInAReturnAndAYieldReturnStatement()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    Func<int, int> M()
                                    {
                                        return static {|RH3004:delegate|} (int x) { return x + 1; };
                                    }

                                    IEnumerable<Func<int, int>> N()
                                    {
                                        yield return static {|RH3004:delegate|} (int x) { return x + 1; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     Func<int, int> M()
                                     {
                                         return static (int x) => x + 1;
                                     }

                                     IEnumerable<Func<int, int>> N()
                                     {
                                         yield return static (int x) => x + 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a static anonymous method in the arrow expression clause of a method and on the right of an assignment
    /// becomes a static lambda
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    public async Task FixKeepsStaticInAnArrowExpressionClauseAndAnAssignment()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    private Func<int, int> _f;

                                    Func<int, int> M() => static {|RH3004:delegate|} (int x) { return x + 1; };

                                    void N()
                                    {
                                        _f = static {|RH3004:delegate|} (int x) { return x + 1; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     private Func<int, int> _f;

                                     Func<int, int> M() => static (int x) => x + 1;

                                     void N()
                                     {
                                         _f = static (int x) => x + 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a static anonymous method in either branch of a conditional expression and in the arm of a switch
    /// expression becomes a static lambda
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    public async Task FixKeepsStaticInBothBranchesOfAConditionalAndInASwitchExpressionArm()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    Func<int, int> M(bool b, int i)
                                    {
                                        Func<int, int> f = b ? static {|RH3004:delegate|} (int x) { return x + 1; } : null;
                                        Func<int, int> g = b ? null : static {|RH3004:delegate|} (int x) { return x + 1; };

                                        return i switch
                                               {
                                                   0 => static {|RH3004:delegate|} (int x) { return x + 1; },
                                                   _ => f ?? g
                                               };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     Func<int, int> M(bool b, int i)
                                     {
                                         Func<int, int> f = b ? static (int x) => x + 1 : null;
                                         Func<int, int> g = b ? null : static (int x) => x + 1;

                                         return i switch
                                                {
                                                    0 => static (int x) => x + 1,
                                                    _ => f ?? g
                                                };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a static anonymous method in an array initializer, in a collection expression, and in an object initializer
    /// becomes a static lambda
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    public async Task FixKeepsStaticInAnArrayInitializerACollectionExpressionAndAnObjectInitializer()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class H
                                {
                                    public Func<int, int> F { get; set; }
                                }

                                class C
                                {
                                    void M()
                                    {
                                        var a = new Func<int, int>[] { static {|RH3004:delegate|} (int x) { return x + 1; } };
                                        List<Func<int, int>> b = [static {|RH3004:delegate|} (int x) { return x + 1; }];
                                        var h = new H { F = static {|RH3004:delegate|} (int x) { return x + 1; } };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 class H
                                 {
                                     public Func<int, int> F { get; set; }
                                 }

                                 class C
                                 {
                                     void M()
                                     {
                                         var a = new Func<int, int>[] { static (int x) => x + 1 };
                                         List<Func<int, int>> b = [static (int x) => x + 1];
                                         var h = new H { F = static (int x) => x + 1 };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a static anonymous method in parentheses that are the operand of a cast becomes a static lambda
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    public async Task FixKeepsStaticInAParenthesizedOperandOfACast()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int M()
                                    {
                                        return ((Func<int, int>)(static {|RH3004:delegate|} (int x) { return x + 1; }))(1);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     int M()
                                     {
                                         return ((Func<int, int>)(static (int x) => x + 1))(1);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a static anonymous method returned by another static anonymous method: both become static lambdas, the
    /// inner one as the expression body of the outer one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    public async Task FixKeepsStaticOnAnAnonymousMethodNestedInTheExpressionBodyOfAnother()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<Func<int, int>> f = static {|RH3004:delegate|} () { return static {|RH3004:delegate|} (int x) { return x + 1; }; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<Func<int, int>> f = static () => static (int x) => x + 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies Fix All on a static anonymous method nested in the block of another static anonymous method: both become
    /// static lambdas, and each block aligns under the opening parenthesis of its parameter list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-006")]
    public async Task FixAllKeepsStaticOnAnAnonymousMethodNestedInTheBlockOfAnother()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action<int> a = static {|RH3004:delegate|} (int x)
                                        {
                                            Action<int> b = static {|RH3004:delegate|} (int y)
                                            {
                                                Console.WriteLine(y);
                                            };
                                            b(x);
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
                                         Action<int> a = static (int x) =>
                                                                {
                                                                    Action<int> b = static (int y) =>
                                                                                           {
                                                                                               Console.WriteLine(y);
                                                                                           };
                                                                    b(x);
                                                                };
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         // One Fix All application corrects both diagnostics
                         test.NumberOfIncrementalIterations = 2;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the static lambda the fix writes compiles with C# 9, the first version that accepts a static anonymous
    /// method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FixKeepsStaticWhenCompiledWithCSharp9()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = static {|RH3004:delegate|} (int x) { return x + 1; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> a = static (int x) => x + 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp9)));
    }

    /// <summary>
    /// Verifies a line break between static and delegate is joined: static and the parameter list stand on one line,
    /// separated by one space, in a document whose line breaks are LF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-006")]
    public async Task FixJoinsALineBreakBetweenStaticAndDelegate()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = static
                                            {|RH3004:delegate|} (int x) { return x + 1; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> a = static (int x) => x + 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies a line break between static and delegate is joined in a document whose line breaks are CRLF, and that the
    /// line breaks stay CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-006")]
    public async Task FixJoinsALineBreakBetweenStaticAndDelegateWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = static
                                            {|RH3004:delegate|} (int x) { return x + 1; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> a = static (int x) => x + 1;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies a line break between static and async is joined: both modifiers stand on one line, separated by one space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-006")]
    public async Task FixJoinsALineBreakBetweenStaticAndAsync()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M()
                                    {
                                        Func<Task<int>> c = static
                                            async {|RH3004:delegate|} () { return await Task.FromResult(1); };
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
                                         Func<Task<int>> c = static async () => await Task.FromResult(1);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies several spaces between static and delegate become one space between static and the parameter list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-006")]
    public async Task FixWritesOneSpaceBetweenStaticAndTheParameterList()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = static   {|RH3004:delegate|} (int x) { return x + 1; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int> a = static (int x) => x + 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a comment in front of static, outside the anonymous method, stays in front of the static lambda
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task FixKeepsACommentInFrontOfStatic()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      N(
                                          /* lead */
                                          static {|RH3004:delegate|} (int x) { return x + 1; });
                                  }

                                  void N(Func<int, int> f)
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           N(
                                               /* lead */
                                               static (int x) => x + 1);
                                       }

                                       void N(Func<int, int> f)
                                       {
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies a comment between static and delegate keeps the diagnostic and withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-004")]
    public async Task CommentBetweenStaticAndDelegateWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = static /* c */ {|RH3004:delegate|} (int x) { return x + 1; };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a documentation-style delimited comment between static and delegate keeps the diagnostic and withholds the
    /// fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-004")]
    public async Task DocumentationStyleCommentBetweenStaticAndDelegateWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = static /** c */ {|RH3004:delegate|} (int x) { return x + 1; };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies an end-of-line comment behind static, with delegate on the next line, keeps the diagnostic and withholds
    /// the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-004")]
    public async Task EndOfLineCommentBehindStaticWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = static // c
                                            {|RH3004:delegate|} (int x) { return x + 1; };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a conditional directive whose disabled group holds text, between static and delegate, keeps the diagnostic
    /// and withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-004")]
    [Requirement("RH3004-009")]
    public async Task ConditionalDirectiveWithDisabledTextBetweenStaticAndDelegateWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = static
                                #if DEBUG
                                            delegate (int x) { return x; };
                                #else
                                            {|RH3004:delegate|} (int x) { return x + 1; };
                                #endif
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a pragma directive between static and delegate keeps the diagnostic and withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-004")]
    [Requirement("RH3004-009")]
    public async Task PragmaDirectiveBetweenStaticAndDelegateWithholdsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = static
                                #pragma warning disable CS0168
                                            {|RH3004:delegate|} (int x) { return x + 1; };
                                #pragma warning restore CS0168
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a comment between static and async keeps the diagnostic and withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-004")]
    public async Task CommentBetweenStaticAndAsyncWithholdsTheFix()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M()
                                    {
                                        Func<Task> c = static /* c */ async {|RH3004:delegate|} () { await Task.Delay(1); };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a comment between async and static keeps the diagnostic and withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-004")]
    public async Task CommentBetweenAsyncAndStaticWithholdsTheFix()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M()
                                    {
                                        Func<Task> d = async /* c */ static {|RH3004:delegate|} () { await Task.Delay(1); };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a comment between the last of the modifiers static and async and delegate keeps the diagnostic and
    /// withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-004")]
    public async Task CommentBetweenStaticAsyncAndDelegateWithholdsTheFix()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M()
                                    {
                                        Func<Task> c = static async /* c */ {|RH3004:delegate|} () { await Task.Delay(1); };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment over two lines on a line of its own in the parameter list of a
    /// static anonymous method: the parameter list moves behind static and one space, the later line of the comment keeps its
    /// column, in a document whose line breaks are LF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task SpecExampleStaticParameterListCommentKeepsItsLaterLineInItsColumn()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int, int> a = static {|RH3004:delegate|} (int x,
                                                                                 /* first
                                                                                    second */
                                                                                 int y) { return x + y; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int, int> a = static (int x,

                                                                         /* first
                                                                                     second */
                                                                         int y) => x + y;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies the specification example of a delimited comment over two lines on a line of its own in the parameter list of a
    /// static anonymous method in a document whose line breaks are CRLF, and that the line breaks stay CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task SpecExampleStaticParameterListCommentKeepsItsLaterLineInItsColumnWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int, int> a = static {|RH3004:delegate|} (int x,
                                                                                 /* first
                                                                                    second */
                                                                                 int y) { return x + y; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int, int, int> a = static (int x,

                                                                         /* first
                                                                                     second */
                                                                         int y) => x + y;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines on a line of its own in the parameter list of a static async anonymous
    /// method: the parameter list moves behind async, the last modifier, and one space, and the later line of the comment keeps
    /// its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentOfAStaticAsyncAnonymousMethod()
    {
        const string source = """
                              using System;
                              using System.Threading.Tasks;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int, Task<int>> g = static async {|RH3004:delegate|} (int x,
                                                  /* first
                                                                  second */
                                                  int y) { return await Task.FromResult(x + y); };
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
                                           Func<int, int, Task<int>> g = static async (int x,

                                                                                       /* first
                                                                       second */
                                                                                       int y) => await Task.FromResult(x + y);
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines on a line of its own in the parameter list of an async static anonymous
    /// method: the parameter list moves behind static, the last modifier, and one space, and the later line of the comment
    /// keeps its column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixKeepsTheLaterLineOfAParameterListCommentOfAnAsyncStaticAnonymousMethod()
    {
        const string source = """
                              using System;
                              using System.Threading.Tasks;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int, Task<int>> g = async static {|RH3004:delegate|} (int x,
                                                  /* first
                                                                  second */
                                                  int y) { return await Task.FromResult(x + y); };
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
                                           Func<int, int, Task<int>> g = async static (int x,

                                                                                       /* first
                                                                       second */
                                                                                       int y) => await Task.FromResult(x + y);
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines on lines of its own behind the last parameter of a static anonymous method,
    /// with the closing parenthesis on the line after the comment: the later line of the comment keeps its column, and the
    /// arrow and the expression body follow the closing parenthesis on its line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixPlacesTheExpressionBodyBehindAClosingParenthesisOnALineAfterTheParameterListCommentOfAStaticAnonymousMethod()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> g = static {|RH3004:delegate|} (int x
                                            /* first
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
                                         Func<int, int> g = static (int x

                                                                    /* first
                                             second */
                                                                    ) => x;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies a delimited comment over two lines on lines of its own behind a comma in the parameter list of a static
    /// anonymous method keeps the fix, while one between a parameter and the comma behind it, with the comma on a later line,
    /// withholds it and keeps the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-011")]
    public async Task FixOfAStaticAnonymousMethodIsWithheldOnlyForAParameterListCommentBetweenAParameterAndALaterComma()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int, int, int> a = static {|RH3004:delegate|} (int x,
                                          /* first
                                          second */
                                          int y) { return x + y; };
                                      Func<int, int, int> b = static {|RH3004:delegate|} (int x
                                          /* first
                                          second */
                                          , int y) { return x + y; };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M()
                                       {
                                           Func<int, int, int> a = static (int x,

                                                                           /* first
                                               second */
                                                                           int y) => x + y;
                                           Func<int, int, int> b = static {|RH3004:delegate|} (int x
                                               /* first
                                               second */
                                               , int y) { return x + y; };
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        N(static {|#0:delegate|} (int x) { return x + 1; });
                                        N(static {|#1:delegate|} (int x) { return x * 2; });
                                    }

                                    void N(Func<int, int> f)
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         N(static (int x) => x + 1);
                                         N(static (int x) => x * 2);
                                     }

                                     void N(Func<int, int> f)
                                     {
                                     }
                                 }
                                 """;

        // Verifying several static anonymous methods in one document become static lambdas
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3004UseLambdaSyntaxAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}