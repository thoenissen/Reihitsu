using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> and <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider"/> on parentheses whose removal the parser would read as a declaration: the operand of an await expression in the declaration positions of a for, a using, a tuple, and a lambda, a conditional out argument, and the arguments and tuple elements that a less-than and a later greater-than operator followed by an identifier would join into a declaration of a generic type
/// </summary>
[TestClass]
public class RH3002StatementMustNotUseUnnecessaryParenthesesDeclarationReadingTests : BatchCodeFixTestsBase<RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer, RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying parentheses around the operand of an await expression that is the first initializer of a for statement
    /// are not reported, since without them the parser reads <c>await task</c> as the declaration of a local named
    /// <c>task</c> of a type named <c>await</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundAwaitOperandInFirstForInitializerAreNotReported()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    public async Task Run(Task task)
                                    {
                                        for (await (task); ; )
                                        {
                                            break;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parentheses around the operand of an await expression that is the first initializer of a for statement
    /// are not reported in a document with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundAwaitOperandInFirstForInitializerAreNotReportedWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    public async Task Run(Task task)
                                    {
                                        for (await (task); ; )
                                        {
                                            break;
                                        }
                                    }
                                }
                                """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode));
    }

    /// <summary>
    /// Verifying parentheses around a field that is the operand of an await expression in the first initializer of a for
    /// statement are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundAwaitedFieldInFirstForInitializerAreNotReported()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    private Task _task;

                                    public async Task Run()
                                    {
                                        for (await (_task); ; )
                                        {
                                            break;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parentheses around the operand of an await expression in the first initializer of a for statement are
    /// not reported when a comment stands between <c>await</c> and the parentheses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundAwaitOperandBehindCommentInFirstForInitializerAreNotReported()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    public async Task Run(Task task)
                                    {
                                        for (await /* c */ (task); ; )
                                        {
                                            break;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parentheses around the receiver of an invocation that an await expression in the first initializer of a
    /// for statement awaits are not reported, since without them the parser reads <c>await task</c> as a declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundReceiverOfAwaitedInvocationInFirstForInitializerAreNotReported()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    public async Task Run(Task<int> task)
                                    {
                                        for (await (task).ConfigureAwait(false); ; )
                                        {
                                            break;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying of two pairs around the operand of an await expression in the first initializer of a for statement, the
    /// inner pair is reported and fixed and the outer pair stays, so the fix leaves no declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    [Requirement("RH3002-006")]
    public async Task NestedParenthesesAroundAwaitOperandInFirstForInitializerKeepOnePair()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    public async Task Run(Task task)
                                    {
                                        for (await ({|#0:(task)|}); ; )
                                        {
                                            break;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Threading.Tasks;

                                 public class Test
                                 {
                                     public async Task Run(Task task)
                                     {
                                         for (await (task); ; )
                                         {
                                             break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Fix All corrects the other pairs of a document and leaves the pair around the awaited operand of the
    /// first initializer of a for statement unreported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundAwaitOperandInFirstForInitializerStayWhenOtherPairsAreFixed()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    private int _i;
                                    private int _j;

                                    public async Task Run(Task task)
                                    {
                                        for (await (task); ; )
                                        {
                                            _i = {|#0:(1)|};
                                            _j = {|#1:(2)|};

                                            break;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Threading.Tasks;

                                 public class Test
                                 {
                                     private int _i;
                                     private int _j;

                                     public async Task Run(Task task)
                                     {
                                         for (await (task); ; )
                                         {
                                             _i = 1;
                                             _j = 2;

                                             break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying parentheses around the operand of an await expression that is the resource of a using statement are
    /// still reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundAwaitOperandInUsingResourceAreReportedAndFixed()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    public async Task Run(Task<IDisposable> resource)
                                    {
                                        using (await {|#0:(resource)|})
                                        {
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Threading.Tasks;

                                 public class Test
                                 {
                                     public async Task Run(Task<IDisposable> resource)
                                     {
                                         using (await resource)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parentheses around the operand of an await expression that is a later initializer of a for statement
    /// are still reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundAwaitOperandInSecondForInitializerAreReportedAndFixed()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    private int _i;

                                    public async Task Run(Task plain)
                                    {
                                        for (_i = 1, await {|#0:(plain)|}; ; )
                                        {
                                            break;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Threading.Tasks;

                                 public class Test
                                 {
                                     private int _i;

                                     public async Task Run(Task plain)
                                     {
                                         for (_i = 1, await plain; ; )
                                         {
                                             break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parentheses around the operand of an await expression that is the incrementor of a for statement are
    /// still reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundAwaitOperandInForIncrementorAreReportedAndFixed()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    public async Task Run(Task plain)
                                    {
                                        for (; ; await {|#0:(plain)|})
                                        {
                                            break;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Threading.Tasks;

                                 public class Test
                                 {
                                     public async Task Run(Task plain)
                                     {
                                         for (; ; await plain)
                                         {
                                             break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parentheses around the operand of an await expression that is the first element of a tuple are still
    /// reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundAwaitOperandInFirstTupleElementAreReportedAndFixed()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    public async Task<(int, int)> Run(Task<int> task, int x)
                                    {
                                        var v = (await {|#0:(task)|}, x);

                                        return v;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Threading.Tasks;

                                 public class Test
                                 {
                                     public async Task<(int, int)> Run(Task<int> task, int x)
                                     {
                                         var v = (await task, x);

                                         return v;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parentheses around the operand of an await expression that is the second element of a tuple are still
    /// reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundAwaitOperandInSecondTupleElementAreReportedAndFixed()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    public async Task<(int, int)> Run(Task<int> task, int x)
                                    {
                                        var v = (x, await {|#0:(task)|});

                                        return v;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Threading.Tasks;

                                 public class Test
                                 {
                                     public async Task<(int, int)> Run(Task<int> task, int x)
                                     {
                                         var v = (x, await task);

                                         return v;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parentheses around the operand of an await expression that is the body of a lambda are still reported
    /// and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundAwaitOperandInLambdaBodyAreReportedAndFixed()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    public Func<Task> Run(Task plain)
                                    {
                                        Func<Task> f = async () => await {|#0:(plain)|};

                                        return f;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Threading.Tasks;

                                 public class Test
                                 {
                                     public Func<Task> Run(Task plain)
                                     {
                                         Func<Task> f = async () => await plain;

                                         return f;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parentheses around a conditional expression that is an out argument are not reported, since without
    /// them the parser reads the argument as <c>out _a</c> followed by a conditional
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundConditionalOutArgumentAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private bool _a;
                                    private int _f;

                                    private void M(out int value) => value = 0;

                                    public void Run()
                                    {
                                        M(out (_a ? _f : 1));
                                    }
                                }
                                """;

        await Verify(testCode, static config => config.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifying parentheses around a ref conditional expression that is an out argument are still reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundRefConditionalOutArgumentAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private bool _a;
                                    private int _f;
                                    private int _g;

                                    private void M(out int value) => value = 0;

                                    public void Run()
                                    {
                                        M(out {|#0:(_a ? ref _f : ref _g)|});
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private bool _a;
                                     private int _f;
                                     private int _g;

                                     private void M(out int value) => value = 0;

                                     public void Run()
                                     {
                                         M(out _a ? ref _f : ref _g);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parentheses around a continuing tuple element are not reported when removing them would declare a generic variable in the tuple
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundContinuingTupleElementBeforeBareClosingElementAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private bool x;
                                    private int G;
                                    private int A;
                                    private int B;
                                    private int E;
                                    private int c;

                                    public void Run()
                                    {
                                        var u = (x, G < A, (E), B > c);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parentheses around a continuing tuple element are reported and fixed when the closing element keeps its own parentheses,
    /// which keep the tuple from declaring a generic variable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundContinuingTupleElementBeforeParenthesizedClosingElementAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private bool x;
                                    private int G;
                                    private int A;
                                    private int B;
                                    private int E;
                                    private int c;

                                    public void Run()
                                    {
                                        var v = (x, G < A, {|#0:(E)|}, (B > c));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private bool x;
                                     private int G;
                                     private int A;
                                     private int B;
                                     private int E;
                                     private int c;

                                     public void Run()
                                     {
                                         var v = (x, G < A, E, (B > c));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parentheses around a continuing argument are not reported when removing them would declare a generic out variable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundContinuingArgumentAfterOutOpeningArgumentAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int G;
                                    private int A;
                                    private int B;
                                    private int E;
                                    private int c;

                                    private void M(bool first, int second, bool third)
                                    {
                                    }

                                    public void Run()
                                    {
                                        M(out G < A, (E), B > c);
                                    }
                                }
                                """;

        await Verify(testCode, static config => config.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifying parentheses around a continuing argument are reported and fixed when the closing argument after an out opening argument
    /// keeps its own parentheses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundContinuingArgumentAfterOutOpeningArgumentBeforeParenthesizedClosingArgumentAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int G;
                                    private int A;
                                    private int B;
                                    private int E;
                                    private int c;

                                    private void M(bool first, int second, bool third)
                                    {
                                    }

                                    public void Run()
                                    {
                                        M(out G < A, {|#0:(E)|}, (B > c));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private int G;
                                     private int A;
                                     private int B;
                                     private int E;
                                     private int c;

                                     private void M(bool first, int second, bool third)
                                     {
                                     }

                                     public void Run()
                                     {
                                         M(out G < A, E, (B > c));
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static config => config.CompilerDiagnostics = CompilerDiagnostics.None,
                     Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parentheses around a continuing argument are not reported when removing them would declare a variable of a generic type pattern
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundContinuingArgumentAfterIsOpeningArgumentAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private bool x;
                                    private int G;
                                    private int A;
                                    private int B;
                                    private int E;
                                    private int c;

                                    private void M(bool first, int second, bool third)
                                    {
                                    }

                                    public void Run()
                                    {
                                        M(x is G < A, (E), B > c);
                                    }
                                }
                                """;

        await Verify(testCode, static config => config.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifying parentheses around a continuing argument are reported and fixed when the closing argument after an is opening argument
    /// keeps its own parentheses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundContinuingArgumentAfterIsOpeningArgumentBeforeParenthesizedClosingArgumentAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private bool x;
                                    private int G;
                                    private int A;
                                    private int B;
                                    private int E;
                                    private int c;

                                    private void M(bool first, int second, bool third)
                                    {
                                    }

                                    public void Run()
                                    {
                                        M(x is G < A, {|#0:(E)|}, (B > c));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private bool x;
                                     private int G;
                                     private int A;
                                     private int B;
                                     private int E;
                                     private int c;

                                     private void M(bool first, int second, bool third)
                                     {
                                     }

                                     public void Run()
                                     {
                                         M(x is G < A, E, (B > c));
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static config => config.CompilerDiagnostics = CompilerDiagnostics.None,
                     Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a pair that opens a <c>using</c> or <c>await using</c> resource which starts with
    /// a name, <c>*</c>, and an identifier is not reported, although the resource is a multiplication without it, while a
    /// pair further inside the resource and a pair around a resource of another shape are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesOpeningAUsingResourceShapedLikeAPointerDeclarationAreNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                class D : IDisposable, IAsyncDisposable
                                {
                                    public D b;

                                    public static D operator *(D l, D r) => l;

                                    public static D operator +(D l, D r) => l;

                                    public void Dispose()
                                    {
                                    }

                                    public ValueTask DisposeAsync() => default;
                                }

                                class C
                                {
                                    async Task M(D a, D b)
                                    {
                                        using ((a * b))
                                        {
                                        }

                                        await using ((a * b))
                                        {
                                        }

                                        using ((a.b * b))
                                        {
                                        }

                                        using ((a * b.b))
                                        {
                                        }

                                        using ((a) * b)
                                        {
                                        }

                                        using ({|RH3002:(a + b)|})
                                        {
                                        }

                                        using (a * {|RH3002:(b)|})
                                        {
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Threading.Tasks;

                                 class D : IDisposable, IAsyncDisposable
                                 {
                                     public D b;

                                     public static D operator *(D l, D r) => l;

                                     public static D operator +(D l, D r) => l;

                                     public void Dispose()
                                     {
                                     }

                                     public ValueTask DisposeAsync() => default;
                                 }

                                 class C
                                 {
                                     async Task M(D a, D b)
                                     {
                                         using ((a * b))
                                         {
                                         }

                                         await using ((a * b))
                                         {
                                         }

                                         using ((a.b * b))
                                         {
                                         }

                                         using ((a * b.b))
                                         {
                                         }

                                         using ((a) * b)
                                         {
                                         }

                                         using (a + b)
                                         {
                                         }

                                         using (a * b)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a pair that opens a <c>using</c> resource which starts with a name, <c>*</c>, and an identifier is not
    /// reported whatever follows the identifier, and neither is a pair that opens a resource which starts with a name with
    /// type arguments and an identifier, although each resource is an expression of user-defined operators without it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesOpeningAUsingResourceShapedLikeADeclarationAreNotReportedWhateverFollowsTheName()
    {
        const string testCode = """
                                using System;

                                class D : IDisposable
                                {
                                    public static D operator *(D l, D r) => l;

                                    public static D operator +(D l, D r) => l;

                                    public static D operator <(D l, D r) => l;

                                    public static D operator >(D l, D r) => l;

                                    public void Dispose()
                                    {
                                    }
                                }

                                class C
                                {
                                    void M(D a, D b, D c)
                                    {
                                        using ((a * b + c))
                                        {
                                        }

                                        using ((a < b > c))
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public class Test
                                {
                                    private int _i;

                                    public async Task Run(Task plain)
                                    {
                                        for (_i = 1, await {|#0:(plain)|}; ; await {|#1:(plain)|})
                                        {
                                            break;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Threading.Tasks;

                                 public class Test
                                 {
                                     private int _i;

                                     public async Task Run(Task plain)
                                     {
                                         for (_i = 1, await plain; ; await plain)
                                         {
                                             break;
                                         }
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}