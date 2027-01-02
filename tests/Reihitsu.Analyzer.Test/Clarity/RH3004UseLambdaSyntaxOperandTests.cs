using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3004UseLambdaSyntaxCodeFixProvider"/> on the pair of parentheses the lambda of an operand of a cast, a binary operator, or the null-forgiving operator is written in, and the trivia around it; and on the cases where the fix is withheld because the lambda would change what the code binds to — an operand, an argument, an indexer argument, or a collection-initializer element whose binding changes, an anonymous method the compiler reports no conversion for, and Fix All over several anonymous methods of one call
/// </summary>
[TestClass]
public class RH3004UseLambdaSyntaxOperandTests : BatchCodeFixTestsBase<RH3004UseLambdaSyntaxAnalyzer, RH3004UseLambdaSyntaxCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: the lambda of an anonymous method that is the operand of a cast, a left, right,
    /// or middle operand of a binary operator, or the right operand of <c>??</c> is written inside one pair of parentheses,
    /// and a block body aligns under the parameter list, not under the added parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task SpecExampleCastBinaryAndNullCoalescingOperandsAreWrittenInParentheses()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Func<int> p, Action q)
                                    {
                                        var a = (Func<int, int>){|RH3004:delegate|} (int x) { return x + 1; };
                                        var b = (Func<int, int>)static {|RH3004:delegate|} (int x) { return x; };
                                        var c = {|RH3004:delegate|} () { return 1; } + p;
                                        var d = p + {|RH3004:delegate|} () { return 1; };
                                        var e = {|RH3004:delegate|} () { } + q;
                                        var f = q + {|RH3004:delegate|} () { Console.WriteLine(1); } + q;
                                        var g = q ?? {|RH3004:delegate|} () { };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Func<int> p, Action q)
                                     {
                                         var a = (Func<int, int>)((int x) => x + 1);
                                         var b = (Func<int, int>)(static (int x) => x);
                                         var c = (() => 1) + p;
                                         var d = p + (() => 1);
                                         var e = (() =>
                                                  {
                                                  }) + q;
                                         var f = q + (() =>
                                                      {
                                                          Console.WriteLine(1);
                                                      }) + q;
                                         var g = q ?? (() =>
                                                       {
                                                       });
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: a block body behind a cast and one in a left operand align under the parameter list
    /// inside the added pair
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task SpecExampleBlockBehindACastAndInALeftOperand()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M(Func<int> p, Action q)
                                  {
                                      var a = (Func<int, int>){|RH3004:delegate|} (int x) { return x + 1; };
                                      var b = (Func<int, int>)static {|RH3004:delegate|} (int x) { return x; };
                                      var c = {|RH3004:delegate|} () { return 1; } + p;
                                      var d = p + {|RH3004:delegate|} () { return 1; };
                                      var e = {|RH3004:delegate|} () { } + q;
                                      var f = q + {|RH3004:delegate|} () { Console.WriteLine(1); } + q;
                                      var g = q ?? {|RH3004:delegate|} () { };
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M(Func<int> p, Action q)
                                       {
                                           var a = (Func<int, int>)((int x) => x + 1);
                                           var b = (Func<int, int>)(static (int x) => x);
                                           var c = (() => 1) + p;
                                           var d = p + (() => 1);
                                           var e = (() =>
                                                    {
                                                    }) + q;
                                           var f = q + (() =>
                                                        {
                                                            Console.WriteLine(1);
                                                        }) + q;
                                           var g = q ?? (() =>
                                                         {
                                                         });
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);

        AssertFormattingChangesNothing(fixedSource);
    }

    /// <summary>
    /// Verifies the specification example of a block body behind a cast and one in a left operand in a document whose line
    /// breaks are CRLF, and that the fix keeps those line breaks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task SpecExampleBlockBehindACastAndInALeftOperandWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Func<int> p, Action q)
                                    {
                                        var a = (Func<int, int>){|RH3004:delegate|} (int x) { return x + 1; };
                                        var b = (Func<int, int>)static {|RH3004:delegate|} (int x) { return x; };
                                        var c = {|RH3004:delegate|} () { return 1; } + p;
                                        var d = p + {|RH3004:delegate|} () { return 1; };
                                        var e = {|RH3004:delegate|} () { } + q;
                                        var f = q + {|RH3004:delegate|} () { Console.WriteLine(1); } + q;
                                        var g = q ?? {|RH3004:delegate|} () { };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Func<int> p, Action q)
                                     {
                                         var a = (Func<int, int>)((int x) => x + 1);
                                         var b = (Func<int, int>)(static (int x) => x);
                                         var c = (() => 1) + p;
                                         var d = p + (() => 1);
                                         var e = (() =>
                                                  {
                                                  }) + q;
                                         var f = q + (() =>
                                                      {
                                                          Console.WriteLine(1);
                                                      }) + q;
                                         var g = q ?? (() =>
                                                       {
                                                       });
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies the specification example: the lambda of an anonymous method that is the operand of the null-forgiving
    /// <c>!</c> is written inside one pair of parentheses, so the <c>!</c> stays on the lambda instead of moving into its
    /// expression body, and the compiler's nullability warning on the returned value stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task SpecExampleNullForgivingOperandKeepsTheBangOnTheLambda()
    {
        const string testCode = """
                                #nullable enable
                                using System;

                                class C
                                {
                                    void M(string? s)
                                    {
                                        Func<string> f = {|RH3004:delegate|} () { return {|CS8603:s|}; }!;
                                        Action a = {|RH3004:delegate|} () { }!;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable
                                 using System;

                                 class C
                                 {
                                     void M(string? s)
                                     {
                                         Func<string> f = (() => {|CS8603:s|})!;
                                         Action a = (() =>
                                                     {
                                                     })!;
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         // The compiler's nullability warning on the returned value stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies an anonymous method with a block body that is the operand of the null-forgiving <c>!</c>, in a document
    /// whose line breaks are CRLF, is written inside parentheses, and that the fix keeps those line breaks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task NullForgivingOperandWithABlockBodyKeepsTheBangOnTheLambdaWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                #nullable enable
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a = {|RH3004:delegate|} () { }!;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action a = (() =>
                                                     {
                                                     })!;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies the specification example: an anonymous method whose lambda would bind the user-defined operator that takes
    /// an expression tree, directly, behind parentheses, the null-forgiving <c>!</c>, <c>checked</c> or <c>unchecked</c>, as
    /// an element of a collection expression or of a tuple, and as the value of a compound assignment, or whose lambda would
    /// make a switch expression or a conditional expression fail to compile, is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task SpecExampleOperandOfAUserDefinedOperatorThatTheLambdaWouldRebindIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                using System;
                                using System.Linq.Expressions;

                                class D
                                {
                                    public static D operator +(D d, Delegate f) => d;

                                    public static D operator +(D d, Expression<Func<int>> f) => d;

                                    public static D operator -(Delegate f, D d) => d;

                                    public static D operator -(Expression<Func<int>> f, D d) => d;

                                    public static D operator +(D d, Delegate[] f) => d;

                                    public static D operator +(D d, Expression<Func<int>>[] f) => d;

                                    public static D operator +(D d, (Delegate, int) f) => d;

                                    public static D operator +(D d, (Expression<Func<int>>, int) f) => d;
                                }

                                class C
                                {
                                    void M(D d, bool b, int x)
                                    {
                                        var a = d + {|RH3004:delegate|} () { return 1; };
                                        var c = d + ({|RH3004:delegate|} () { return 1; });
                                        var e = d + {|RH3004:delegate|} () { return 1; }!;
                                        var f = {|RH3004:delegate|} () { return 1; }! - d;
                                        var g = d + checked({|RH3004:delegate|} () { return 1; });
                                        var h = d + unchecked({|RH3004:delegate|} () { return 1; });
                                        var i = d + [{|RH3004:delegate|} () { return 1; }];
                                        var j = d + ({|RH3004:delegate|} () { return 1; }, 1);
                                        var k = d + (x switch { _ => {|RH3004:delegate|} () { return 1; } });
                                        var l = d + (b ? {|RH3004:delegate|} () { return 1; } : null);
                                        d += {|RH3004:delegate|} () { return 1; };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies members of the specification example, each on its own: an anonymous method that is the operand of a
    /// user-defined operator, also behind parentheses, <c>!</c>, <c>checked</c>, or <c>unchecked</c>, is reported and
    /// no code fix is offered, because the lambda would bind the operator that takes an expression tree
    /// </summary>
    /// <param name="statement">The statement that holds the anonymous method</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    [DataRow("var a = d + {|RH3004:delegate|} () { return 1; };")]
    [DataRow("var c = d + ({|RH3004:delegate|} () { return 1; });")]
    [DataRow("var e = d + {|RH3004:delegate|} () { return 1; }!;")]
    [DataRow("var f = {|RH3004:delegate|} () { return 1; }! - d;")]
    [DataRow("var g = d + checked({|RH3004:delegate|} () { return 1; });")]
    [DataRow("var h = d + unchecked({|RH3004:delegate|} () { return 1; });")]
    [DataRow("d += {|RH3004:delegate|} () { return 1; };")]
    public async Task OperandOfAUserDefinedOperatorThatTheLambdaWouldRebindIsReportedWithoutACodeFix(string statement)
    {
        await VerifyNoCodeFixIsOfferedNextToAUserDefinedOperator(statement);
    }

    /// <summary>
    /// Verifies members of the specification example, each on its own: an anonymous method inside a collection
    /// expression, a tuple, a switch expression, or a conditional expression that is the operand of a user-defined
    /// operator is reported and no code fix is offered, because the lambda would bind the operator that takes an
    /// expression tree, or would make the code around it fail to compile
    /// </summary>
    /// <param name="statement">The statement that holds the anonymous method</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    [DataRow("var i = d + [{|RH3004:delegate|} () { return 1; }];")]
    [DataRow("var j = d + ({|RH3004:delegate|} () { return 1; }, 1);")]
    [DataRow("var k = d + (x switch { _ => {|RH3004:delegate|} () { return 1; } });")]
    [DataRow("var l = d + (b ? {|RH3004:delegate|} () { return 1; } : null);")]
    public async Task AnonymousMethodInsideAnOperandThatTheLambdaWouldRebindIsReportedWithoutACodeFix(string statement)
    {
        await VerifyNoCodeFixIsOfferedNextToAUserDefinedOperator(statement);
    }

    /// <summary>
    /// Verifies the specification example: an anonymous method that is an argument of an invocation whose overloads take an
    /// expression tree, so the lambda would make the call ambiguous or bind the other overload, and of an object creation
    /// whose constructors take an expression tree, is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task SpecExampleArgumentWhoseOverloadsTakeAnExpressionTreeIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                using System;
                                using System.Linq.Expressions;

                                class P
                                {
                                    public P(Delegate f)
                                    {
                                    }

                                    public P(Expression<Func<int>> f)
                                    {
                                    }
                                }

                                class C
                                {
                                    void N(Func<int> f)
                                    {
                                    }

                                    void N(Expression<Func<int>> f)
                                    {
                                    }

                                    void O(Delegate f)
                                    {
                                    }

                                    void O(Expression<Func<int>> f)
                                    {
                                    }

                                    void M()
                                    {
                                        N({|RH3004:delegate|} () { return 1; });
                                        O({|RH3004:delegate|} () { return 1; });
                                        var p = new P({|RH3004:delegate|} () { return 1; });
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies each argument of the specification example on its own is reported without a code fix: the ambiguous call,
    /// the invocation that would bind the other overload, and the object creation that would bind the other constructor
    /// </summary>
    /// <param name="statement">The statement that holds the anonymous method</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    [DataRow("N({|RH3004:delegate|} () { return 1; });")]
    [DataRow("O({|RH3004:delegate|} () { return 1; });")]
    [DataRow("var p = new P({|RH3004:delegate|} () { return 1; });")]
    public async Task EachArgumentWhoseOverloadsTakeAnExpressionTreeIsReportedWithoutACodeFix(string statement)
    {
        var testCode = $$"""
                         using System;
                         using System.Linq.Expressions;

                         class P
                         {
                             public P(Delegate f)
                             {
                             }

                             public P(Expression<Func<int>> f)
                             {
                             }
                         }

                         class C
                         {
                             void N(Func<int> f)
                             {
                             }

                             void N(Expression<Func<int>> f)
                             {
                             }

                             void O(Delegate f)
                             {
                             }

                             void O(Expression<Func<int>> f)
                             {
                             }

                             void M()
                             {
                                 {{statement}}
                             }
                         }
                         """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method that is the argument of an indexer, or an element of a collection initializer, whose
    /// accessors or <c>Add</c> methods take an expression tree is reported and no code fix is offered: the lambda would
    /// bind the other indexer or <c>Add</c> method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task IndexerArgumentAndCollectionInitializerElementWhoseMembersTakeAnExpressionTreeAreReportedWithoutACodeFix()
    {
        const string testCode = """
                                using System;
                                using System.Collections;
                                using System.Linq.Expressions;

                                class R : IEnumerable
                                {
                                    public int this[Delegate f] => 1;

                                    public int this[Expression<Func<int>> f] => 2;

                                    public void Add(Delegate f)
                                    {
                                    }

                                    public void Add(Expression<Func<int>> f)
                                    {
                                    }

                                    public IEnumerator GetEnumerator() => null;
                                }

                                class C
                                {
                                    void M(R r)
                                    {
                                        var a = r[{|RH3004:delegate|} () { return 1; }];
                                        var b = new R { {|RH3004:delegate|} () { return 1; } };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the other side of the indexer, collection initializer, and object creation: where those members take no
    /// expression tree, the lambda binds them as the anonymous method did and the fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task IndexerArgumentCollectionInitializerElementAndConstructorArgumentThatBindAsBeforeKeepTheFix()
    {
        const string testCode = """
                                using System;
                                using System.Collections;

                                class R : IEnumerable
                                {
                                    public R()
                                    {
                                    }

                                    public R(Delegate f)
                                    {
                                    }

                                    public int this[Delegate f] => 1;

                                    public void Add(Delegate f)
                                    {
                                    }

                                    public IEnumerator GetEnumerator() => null;
                                }

                                class C
                                {
                                    void M(R r)
                                    {
                                        var a = r[{|RH3004:delegate|} () { return 1; }];
                                        var b = new R { {|RH3004:delegate|} () { return 2; } };
                                        var c = new R({|RH3004:delegate|} () { return 3; });
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections;

                                 class R : IEnumerable
                                 {
                                     public R()
                                     {
                                     }

                                     public R(Delegate f)
                                     {
                                     }

                                     public int this[Delegate f] => 1;

                                     public void Add(Delegate f)
                                     {
                                     }

                                     public IEnumerator GetEnumerator() => null;
                                 }

                                 class C
                                 {
                                     void M(R r)
                                     {
                                         var a = r[() => 1];
                                         var b = new R { () => 2 };
                                         var c = new R(() => 3);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example of the other side: an anonymous method inside parentheses that are the operand
    /// of a cast, the value of a compound assignment, a branch of a conditional expression, and an argument are rewritten
    /// without an added pair
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-003")]
    [Requirement("RH3004-012")]
    public async Task SpecExampleOtherPositionsGetNoAddedPair()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<int> p, Action q)
                                    {
                                        var a = (Func<int, int>)({|RH3004:delegate|} (int x) { return x + 1; });
                                        p += {|RH3004:delegate|} () { return 1; };
                                        Func<int> c = b ? {|RH3004:delegate|} () { return 1; } : p;
                                        N({|RH3004:delegate|} () { });
                                    }

                                    void N(Action a)
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<int> p, Action q)
                                     {
                                         var a = (Func<int, int>)((int x) => x + 1);
                                         p += () => 1;
                                         Func<int> c = b ? () => 1 : p;
                                         N(() =>
                                           {
                                           });
                                     }

                                     void N(Action a)
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method that is the right operand of the built-in delegate <c>-</c>, which is not a user-defined
    /// operator, is written inside parentheses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task DelegateSubtractionOperandIsWrittenInParentheses()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action g)
                                    {
                                        Action f = g - {|RH3004:delegate|} () { Console.WriteLine(1); };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Action g)
                                     {
                                         Action f = g - (() =>
                                                         {
                                                             Console.WriteLine(1);
                                                         });
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an <see langword="async"/> and a <see langword="static"/> <see langword="async"/> anonymous method that
    /// are the operand of a cast are written inside parentheses with their modifiers, and a block body aligns under
    /// <see langword="async"/>, not under the added parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task AsyncCastOperandsAlignTheirBlockUnderAsyncInsideThePair()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M()
                                    {
                                        var a = (Func<Task>)async {|RH3004:delegate|} () { await Task.Yield(); };
                                        var b = (Func<Task<int>>)static async {|RH3004:delegate|} () { return 1; };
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
                                         var a = (Func<Task>)(async () =>
                                                              {
                                                                  await Task.Yield();
                                                              });
                                         var b = (Func<Task<int>>)(static async () => 1);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method inside parentheses that are a binary operand or the operand of the null-forgiving
    /// <c>!</c> is rewritten without an added pair, because its parent is the parenthesized expression
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task ParenthesizedBinaryAndNullForgivingOperandsGetNoAddedPair()
    {
        const string testCode = """
                                #nullable enable
                                using System;

                                class C
                                {
                                    void M(Func<int> p, string? s)
                                    {
                                        var c = ({|RH3004:delegate|} () { return 1; }) + p;
                                        Func<string> f = ({|RH3004:delegate|} () { return {|CS8603:s|}; })!;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 #nullable enable
                                 using System;

                                 class C
                                 {
                                     void M(Func<int> p, string? s)
                                     {
                                         var c = (() => 1) + p;
                                         Func<string> f = (() => {|CS8603:s|})!;
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         // The compiler's nullability warning on the returned value stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies an anonymous method that is the left operand of a user-defined operator without a candidate that takes an
    /// expression tree keeps the fix: the lambda binds the same operator, and it is written inside parentheses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    [Requirement("RH3004-013")]
    public async Task LeftOperandOfAUserDefinedOperatorThatTheLambdaBindsAsBeforeKeepsTheFix()
    {
        const string testCode = """
                                using System;

                                class D
                                {
                                    public static D operator +(Delegate f, D d) => d;
                                }

                                class C
                                {
                                    void M(D d)
                                    {
                                        var a = {|RH3004:delegate|} () { return 1; } + d;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class D
                                 {
                                     public static D operator +(Delegate f, D d) => d;
                                 }

                                 class C
                                 {
                                     void M(D d)
                                     {
                                         var a = (() => 1) + d;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example of the other side: an operand of a user-defined operator that the lambda binds as
    /// the anonymous method did, an operand behind a cast in front of a user-defined operator that takes an expression tree,
    /// and an argument whose only overload takes no expression tree keep the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task SpecExampleCodeThatTheLambdaBindsAsBeforeKeepsTheFix()
    {
        const string testCode = """
                                using System;
                                using System.Linq.Expressions;

                                class D
                                {
                                    public static D operator +(D d, Delegate f) => d;

                                    public static D operator +(D d, Expression<Func<int>> f) => d;
                                }

                                class E
                                {
                                    public static E operator +(E e, Delegate f) => e;
                                }

                                class C
                                {
                                    void Q(Delegate f)
                                    {
                                    }

                                    void M(D d, E e)
                                    {
                                        var a = e + {|RH3004:delegate|} () { return 1; };
                                        var b = d + (Func<int>){|RH3004:delegate|} () { return 1; };
                                        Q({|RH3004:delegate|} () { return 1; });
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq.Expressions;

                                 class D
                                 {
                                     public static D operator +(D d, Delegate f) => d;

                                     public static D operator +(D d, Expression<Func<int>> f) => d;
                                 }

                                 class E
                                 {
                                     public static E operator +(E e, Delegate f) => e;
                                 }

                                 class C
                                 {
                                     void Q(Delegate f)
                                     {
                                     }

                                     void M(D d, E e)
                                     {
                                         var a = e + (() => 1);
                                         var b = d + (Func<int>)(() => 1);
                                         Q(() => 1);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an operand of a user-defined operator that the lambda would rebind is reported without a code fix also behind
    /// parentheses and the null-forgiving <c>!</c> in any order and any number: a pair of parentheses followed by <c>!</c>,
    /// two pairs, and <c>!</c> between two pairs
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task OperandBehindParenthesesAndNullForgivingInAnyOrderAndNumberOfAUserDefinedOperatorIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                using System;
                                using System.Linq.Expressions;

                                class D
                                {
                                    public static D operator +(D d, Delegate f) => d;

                                    public static D operator +(D d, Expression<Func<int>> f) => d;
                                }

                                class C
                                {
                                    void M(D d)
                                    {
                                        var a = d + ({|RH3004:delegate|} () { return 1; })!;
                                        var b = d + (({|RH3004:delegate|} () { return 1; }));
                                        var c = d + (({|RH3004:delegate|} () { return 1; })!);
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method that reaches a binary expression binding the built-in delegate <c>+</c> through
    /// parentheses or the null-forgiving <c>!</c> keeps the fix: the lambda binds the same built-in operator, so it is written
    /// as stated for a parenthesized or a null-forgiving operand
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task OperandBehindParenthesesOrNullForgivingOfTheBuiltInDelegateOperatorKeepsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Func<int> p)
                                    {
                                        var a = p + ({|RH3004:delegate|} () { return 1; });
                                        var b = p + {|RH3004:delegate|} () { return 2; }!;
                                        var c = {|RH3004:delegate|} () { return 3; }! + p;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Func<int> p)
                                     {
                                         var a = p + (() => 1);
                                         var b = p + (() => 2)!;
                                         var c = (() => 3)! + p;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: an anonymous method that is an operand of a binary expression whose operator
    /// resolution is already ambiguous between two user-defined operators keeps the fix, because the lambda leaves the same
    /// candidates and the same error
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task SpecExampleOperandOfAnAmbiguousUserDefinedOperatorKeepsTheFixAndTheError()
    {
        // The operator resolution is ambiguous (CS9342) before and after the fix, so the code does not compile either way
        const string testCode = """
                                delegate int F1();

                                delegate int F2();

                                class D
                                {
                                    public static D operator +(D d, F1 f) => d;

                                    public static D operator +(D d, F2 f) => d;
                                }

                                class C
                                {
                                    void M(D d)
                                    {
                                        var a = d {|CS9342:+|} {|RH3004:delegate|} () { return 1; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 delegate int F1();

                                 delegate int F2();

                                 class D
                                 {
                                     public static D operator +(D d, F1 f) => d;

                                     public static D operator +(D d, F2 f) => d;
                                 }

                                 class C
                                 {
                                     void M(D d)
                                     {
                                         var a = d {|CS9342:+|} (() => 1);
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         // The compiler's ambiguity error stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies the specification example: an anonymous method whose body calls methods that are not declared, so that
    /// the compiler reports no conversion for it, is reported without a code fix, on the expression-body and the
    /// block-body path
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task SpecExampleAnonymousMethodWhoseBodyHasAnErrorIsReportedWithoutACodeFix()
    {
        // Increment and Log are not declared (CS0103), so the compiler reports no conversion for the anonymous methods in these variable initializers
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int, int> a = {|RH3004:delegate|} (int value) { return {|CS0103:Increment|}(value); };
                                        Action<int> b = {|RH3004:delegate|} (int value) { {|CS0103:Log|}(value); };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example: an anonymous method in an argument whose body calls a method that is not
    /// declared keeps the conversion to the parameter's delegate type, so it keeps the fix and the error
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task SpecExampleAnonymousMethodArgumentWhoseBodyHasAnErrorKeepsTheFix()
    {
        // Foo is not declared (CS0103) before and after the fix, and the compiler reports the conversion to Action for both
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N(Action a)
                                    {
                                    }

                                    void M()
                                    {
                                        N({|RH3004:delegate|} () { {|CS0103:Foo|}(); });
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N(Action a)
                                     {
                                     }

                                     void M()
                                     {
                                         N(() =>
                                           {
                                               {|CS0103:Foo|}();
                                           });
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         // The compiler's error in the body stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies the other side of the specification example: with the methods the body calls declared, the anonymous
    /// methods on the expression-body and the block-body path get the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task AnonymousMethodWhoseBodyCallsDeclaredMethodsKeepsTheFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int Increment(int value) => value + 1;

                                    void Log(int value)
                                    {
                                    }

                                    void M()
                                    {
                                        Func<int, int> a = {|RH3004:delegate|} (int value) { return Increment(value); };
                                        Action<int> b = {|RH3004:delegate|} (int value) { Log(value); };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     int Increment(int value) => value + 1;

                                     void Log(int value)
                                     {
                                     }

                                     void M()
                                     {
                                         Func<int, int> a = (int value) => Increment(value);
                                         Action<int> b = (int value) =>
                                                         {
                                                             Log(value);
                                                         };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: an anonymous method whose target type does not bind, because
    /// <c>Func&lt;int, int&gt;</c> is used without <c>using System;</c>, is reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task SpecExampleAnonymousMethodWhoseTargetTypeDoesNotBindIsReportedWithoutACodeFix()
    {
        // Without using System; the target type does not bind (CS0246), so the compiler reports no conversion for the anonymous method
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        {|CS0246:Func<int, int>|} a = {|RH3004:delegate|} (int value) { return value + 1; };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example: an anonymous method whose target type is not a delegate type is reported
    /// without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task SpecExampleAnonymousMethodWhoseTargetTypeIsNotADelegateTypeIsReportedWithoutACodeFix()
    {
        // The target type int is not a delegate type (CS1660, reported on the delegate keyword), so the compiler reports no conversion for the anonymous method
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        int b = {|CS1660:{|RH3004:delegate|}|} (int value) { return value + 1; };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example under Fix All: two anonymous methods that each keep the call's binding when
    /// rewritten alone, but would make it ambiguous together, get the first rewritten, and the second stays reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task SpecExampleFixAllRewritesOnlyTheAnonymousMethodsThatKeepTheBindingOneAfterAnother()
    {
        const string testCode = """
                                using System;
                                using System.Linq.Expressions;

                                class C
                                {
                                    void T(Func<int> a, Func<int> b)
                                    {
                                    }

                                    void T(Expression<Func<int>> a, Expression<Func<int>> b)
                                    {
                                    }

                                    void M()
                                    {
                                        T({|RH3004:delegate|} () { return 1; }, {|RH3004:delegate|} () { return 2; });
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq.Expressions;

                                 class C
                                 {
                                     void T(Func<int> a, Func<int> b)
                                     {
                                     }

                                     void T(Expression<Func<int>> a, Expression<Func<int>> b)
                                     {
                                     }

                                     void M()
                                     {
                                         T(() => 1, {|RH3004:delegate|} () { return 2; });
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         // The second anonymous method stays reported, without a fix, and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the other side of the Fix All example: two anonymous methods of one call that keep the binding also
    /// together are both rewritten
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-013")]
    public async Task FixAllRewritesBothAnonymousMethodsOfACallThatKeepsTheBindingTogether()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void T(Func<int> a, Func<int> b)
                                    {
                                    }

                                    void T(Delegate a, Delegate b)
                                    {
                                    }

                                    void M()
                                    {
                                        T({|RH3004:delegate|} () { return 1; }, {|RH3004:delegate|} () { return 2; });
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void T(Func<int> a, Func<int> b)
                                     {
                                     }

                                     void T(Delegate a, Delegate b)
                                     {
                                     }

                                     void M()
                                     {
                                         T(() => 1, () => 2);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method whose own binary expression binds the built-in delegate <c>+</c> is written inside
    /// parentheses although that binary expression is the left operand of a user-defined operator: the lambda binds the
    /// same operators as the anonymous method did
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task UserDefinedOperatorOfAnOuterBinaryExpressionKeepsTheFix()
    {
        const string testCode = """
                                using System;

                                class D
                                {
                                    public static D operator +(Func<int> f, D d) => d;
                                }

                                class C
                                {
                                    void M(D d, Func<int> p)
                                    {
                                        var a = p + {|RH3004:delegate|} () { return 1; } + d;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class D
                                 {
                                     public static D operator +(Func<int> f, D d) => d;
                                 }

                                 class C
                                 {
                                     void M(D d, Func<int> p)
                                     {
                                         var a = p + (() => 1) + d;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the closing parenthesis follows the closing brace of a left operand whose operator stands on the next
    /// line, and the operator's line stays as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task LeftOperandWithTheOperatorOnTheNextLineKeepsTheOperatorLine()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action q)
                                    {
                                        var e = {|RH3004:delegate|} () { }
                                                + q;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Action q)
                                     {
                                         var e = (() =>
                                                  {
                                                  })
                                                 + q;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a left operand whose operator stands on the next line in a document whose line breaks are CRLF, and that
    /// the fix keeps those line breaks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task LeftOperandWithTheOperatorOnTheNextLineKeepsTheOperatorLineWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action q)
                                    {
                                        var e = {|RH3004:delegate|} () { }
                                                + q;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Action q)
                                     {
                                         var e = (() =>
                                                  {
                                                  })
                                                 + q;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies a right operand behind an operator that starts its line is written inside parentheses and its block aligns
    /// under the parameter list, not under the added parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task RightOperandBehindAnOperatorThatStartsItsLineAlignsUnderTheParameterList()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action q)
                                    {
                                        var f = q
                                                + {|RH3004:delegate|} () { Console.WriteLine(1); };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Action q)
                                     {
                                         var f = q
                                                 + (() =>
                                                    {
                                                        Console.WriteLine(1);
                                                    });
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an end-of-line comment behind a left operand whose operator stands on the next line stays behind the closing
    /// parenthesis, in an interpolated string that spans lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task EndOfLineCommentBehindALeftOperandStaysBehindTheClosingParenthesis()
    {
        const string source = """"
                              using System;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> q) => $"""
                                      {N({|RH3004:delegate|} () { return 1; } // c
                                          + q)}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> q) => $"""
                                           {N((() => 1) // c
                                               + q)}
                                           """;
                                   }
                                   """";

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies a <c>/** */</c> comment on a line of its own below a left operand with a block body, and a <c>#pragma</c> and
    /// an <c>#if</c> group with disabled text in front of the operator on the next line, stay behind the closing parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task TriviaBehindALeftOperandStaysBehindTheClosingParenthesis()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M(Action g, Func<int> h)
                                  {
                                      Action a = {|RH3004:delegate|} () { }
                                                 /** c */
                                                 + g;
                                      Func<int> b = {|RH3004:delegate|} () { return 1; }
                              #pragma warning disable CS0219
                                                    + h;
                                      Func<int> c = {|RH3004:delegate|} () { return 1; }
                              #if NEVER
                                                    + h
                              #endif
                                                    + h;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M(Action g, Func<int> h)
                                       {
                                           Action a = (() =>
                                                       {
                                                       })
                                                      /** c */
                                                      + g;
                                           Func<int> b = (() => 1)
                                   #pragma warning disable CS0219
                                                         + h;
                                           Func<int> c = (() => 1)
                                   #if NEVER
                                                         + h
                                   #endif
                                                         + h;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies a <c>/* */</c> comment between a binary operator and its right operand on one line stays in front of the
    /// opening parenthesis, in an interpolated string that spans lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task DelimitedCommentInFrontOfARightOperandStaysInFrontOfTheOpeningParenthesis()
    {
        const string source = """"
                              using System;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(Func<int> h) => $"""
                                      {N(h + /* c */ {|RH3004:delegate|} () { return 1; })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(Func<int> h) => $"""
                                           {N(h + /* c */ (() => 1))}
                                           """;
                                   }
                                   """";

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies a <c>//</c> comment in front of a right operand and a <c>/** */</c> comment in front of a cast operand, each
    /// on a line of its own, stay in front of the opening parenthesis, and a block body aligns under the parameter list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task CommentsOnALineOfTheirOwnInFrontOfAnOperandStayInFrontOfTheOpeningParenthesis()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action g)
                                    {
                                        Action f = g +
                                                   // c
                                                   {|RH3004:delegate|} () { };
                                        var h = (Func<int>)
                                                /** c */
                                                {|RH3004:delegate|} () { return 1; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Action g)
                                     {
                                         Action f = g +
                                                    // c
                                                    (() =>
                                                     {
                                                     });
                                         var h = (Func<int>)
                                                 /** c */
                                                 (() => 1);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an <c>#if</c> group with disabled text and a <c>#pragma</c> in front of a right operand stay in front of the
    /// opening parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task DirectivesInFrontOfARightOperandStayInFrontOfTheOpeningParenthesis()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Func<int> h)
                                    {
                                        Func<int> f = h +
                                #if NEVER
                                                      delegate () { return 2; } +
                                #endif
                                                      {|RH3004:delegate|} () { return 1; };
                                        Func<int> g = h +
                                #pragma warning disable CS0219
                                                      {|RH3004:delegate|} () { return 1; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Func<int> h)
                                     {
                                         Func<int> f = h +
                                 #if NEVER
                                                       delegate () { return 2; } +
                                 #endif
                                                       (() => 1);
                                         Func<int> g = h +
                                 #pragma warning disable CS0219
                                                       (() => 1);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a comment between an anonymous method and the null-forgiving <c>!</c> stays behind the closing parenthesis, in
    /// an interpolated string that spans lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task CommentInFrontOfTheNullForgivingOperatorStaysBehindTheClosingParenthesis()
    {
        const string source = """"
                              #nullable enable
                              using System;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M() => $"""
                                      {N({|RH3004:delegate|} () { return 1; } /* c */!)}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   #nullable enable
                                   using System;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M() => $"""
                                           {N((() => 1) /* c */!)}
                                           """;
                                   }
                                   """";

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies the spacing around an operator and behind a cast stays as written: an operand without spaces around its
    /// operator gets the pair without spaces, and a cast followed by a space keeps it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task OperandWithoutSpacesKeepsTheOperatorAndCastSpacingAsWritten()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Func<int> h, Action q)
                                    {
                                        Func<int> a = h+{|RH3004:delegate|} () { return 1; };
                                        var b = (Func<int>) {|RH3004:delegate|} () { return 1; };
                                        Action c = q+{|RH3004:delegate|} () { };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Func<int> h, Action q)
                                     {
                                         Func<int> a = h+(() => 1);
                                         var b = (Func<int>) (() => 1);
                                         Action c = q+(() =>
                                                       {
                                                       });
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method that is a binary operand inside the body of another that is the operand of a cast gets
    /// its own pair inside the outer one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task OperandInsideTheExpressionBodyOfACastOperandGetsItsOwnPair()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Func<int> p)
                                    {
                                        Func<Func<int>> b = (Func<Func<int>>){|RH3004:delegate|} () { return {|RH3004:delegate|} () { return 1; } + p; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Func<int> p)
                                     {
                                         Func<Func<int>> b = (Func<Func<int>>)(() => (() => 1) + p);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method that is a binary operand inside the block of another binary operand gets its own pair
    /// where the outer fix moved it, and its block aligns under its own parameter list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task OperandInsideTheBlockOfABinaryOperandGetsItsOwnPair()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action q)
                                    {
                                        Action x = {|RH3004:delegate|} () { var y = {|RH3004:delegate|} () { } + q; } + q;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Action q)
                                     {
                                         Action x = (() =>
                                                     {
                                                         var y = (() =>
                                                                  {
                                                                  }) + q;
                                                     }) + q;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies Fix All writes two block-body operands of one binary expression each inside its own pair, the second
    /// aligned under its parameter list behind the first one's closing parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task FixAllWritesEveryOperandOfOneExpressionInItsOwnPair()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action q)
                                    {
                                        var i = q + {|RH3004:delegate|} () { } + {|RH3004:delegate|} () { };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Action q)
                                     {
                                         var i = q + (() =>
                                                      {
                                                      }) + (() =>
                                                            {
                                                            });
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);

        AssertFormattingChangesNothing(fixedCode);
    }

    /// <summary>
    /// Verifies two block-body operands of one binary expression, fixed one after the other in a document whose line breaks
    /// are CRLF, each get their own pair, and that the fixes keep those line breaks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    public async Task FixAllWritesEveryOperandOfOneExpressionInItsOwnPairWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action q)
                                    {
                                        var i = q + {|RH3004:delegate|} () { } + {|RH3004:delegate|} () { };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Action q)
                                     {
                                         var i = q + (() =>
                                                      {
                                                      }) + (() =>
                                                            {
                                                            });
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies an anonymous method that is a binary operand and whose block holds a comment the formatter refuses is
    /// reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    public async Task OperandWhoseLambdaTheFormatterRefusesIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action g)
                                    {
                                        Action f = g + {|RH3004:delegate|} () { int /* c */ y = 1; };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example: an operand whose block only returns a value becomes an expression body inside the
    /// added pair, for a left binary operand and a cast operand, while a comment in front of the closing brace stays in the
    /// block and keeps a block body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    [Requirement("RH3004-003")]
    public async Task SpecExampleCommentInFrontOfTheClosingBraceOfAnOperandThatOnlyReturnsAValue()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M(Func<int> p)
                                  {
                                      var a = {|RH3004:delegate|} () { return 1; } + p;
                                      var b = (Func<int>){|RH3004:delegate|} () { return 2; };
                                      var c = {|RH3004:delegate|} ()
                                              {
                                                  return 3;

                                                  /* e */
                                              } + p;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       void M(Func<int> p)
                                       {
                                           var a = (() => 1) + p;
                                           var b = (Func<int>)(() => 2);
                                           var c = (() =>
                                                    {
                                                        return 3;

                                                        /* e */
                                                    }) + p;
                                       }
                                   }
                                   """;

        await Verify(source, fixedSource);

        AssertFormattingChangesNothing(fixedSource);
    }

    /// <summary>
    /// Verifies the specification example of a comment in front of the closing brace of an operand whose block only returns a
    /// value in a document whose line breaks are CRLF, and that the fix keeps those line breaks
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    [Requirement("RH3004-003")]
    public async Task SpecExampleCommentInFrontOfTheClosingBraceOfAnOperandThatOnlyReturnsAValueWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Func<int> p)
                                    {
                                        var a = {|RH3004:delegate|} () { return 1; } + p;
                                        var b = (Func<int>){|RH3004:delegate|} () { return 2; };
                                        var c = {|RH3004:delegate|} ()
                                                {
                                                    return 3;
                                                    /* e */
                                                } + p;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Func<int> p)
                                     {
                                         var a = (() => 1) + p;
                                         var b = (Func<int>)(() => 2);
                                         var c = (() =>
                                                  {
                                                      return 3;
                                                      /* e */
                                                  }) + p;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies a comment behind the closing brace of a right binary operand whose block only returns a value stands behind the
    /// closing parenthesis and the block becomes an expression body, in an interpolated string that spans lines, where RH5104
    /// does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3004-012")]
    [Requirement("RH3004-003")]
    public async Task CommentBehindTheClosingBraceOfARightOperandThatOnlyReturnsAValue()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int N(Func<int> f) => f();

                                    string M(Func<int> p) => $"""
                                        {N(p + {|RH3004:delegate|} () { return 1; } /* c */)}
                                        """;
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int N(Func<int> f) => f();

                                     string M(Func<int> p) => $"""
                                         {N(p + (() => 1) /* c */)}
                                         """;
                                 }
                                 """";

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         // The compiler's nullability warning on the returned value stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that an anonymous method in a statement next to the operators of a class that also take an expression
    /// tree is reported and no code fix is offered
    /// </summary>
    /// <param name="statement">The statement that holds the anonymous method</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoCodeFixIsOfferedNextToAUserDefinedOperator(string statement)
    {
        var testCode = $$"""
                         using System;
                         using System.Linq.Expressions;

                         class D
                         {
                             public static D operator +(D d, Delegate f) => d;

                             public static D operator +(D d, Expression<Func<int>> f) => d;

                             public static D operator -(Delegate f, D d) => d;

                             public static D operator -(Expression<Func<int>> f, D d) => d;

                             public static D operator +(D d, Delegate[] f) => d;

                             public static D operator +(D d, Expression<Func<int>>[] f) => d;

                             public static D operator +(D d, (Delegate, int) f) => d;

                             public static D operator +(D d, (Expression<Func<int>>, int) f) => d;
                         }

                         class C
                         {
                             void M(D d, bool b, int x)
                             {
                                 {{statement}}
                             }
                         }
                         """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Func<int> p)
                                    {
                                        Func<int> c = p + {|#0:delegate|} () { return 1; } + {|#1:delegate|} () { return 2; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Func<int> p)
                                     {
                                         Func<int> c = p + (() => 1) + (() => 2);
                                     }
                                 }
                                 """;

        // Verifying two operands of one binary expression are each written inside their own pair
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3004UseLambdaSyntaxAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}