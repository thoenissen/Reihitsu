using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> and <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider"/> on parenthesized expressions whose opening parenthesis stands between a less-than and a later greater-than operator of the same span that could bracket a type argument list
/// </summary>
[TestClass]
public class RH3002StatementMustNotUseUnnecessaryParenthesesBetweenOperatorsTests : BatchCodeFixTestsBase<RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer, RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying parenthesized receivers in two middle arguments between a less-than and a later greater-than operator followed by an
    /// opening parenthesis are not reported, because removing both would read the arguments as a generic invocation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiversInMiddleArgumentsBetweenLessThanAndGreaterThanAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private void F(bool a, int x, int z, bool c)
                                    {
                                    }

                                    public void Run(int a, int b, string x, string z, int c, int d)
                                    {
                                        F(a < b, (x).Length, (z).Length, c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized receivers in middle arguments between a less-than and a later greater-than operator are not reported
    /// when the arguments span several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiversInMiddleArgumentsOnSeveralLinesAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private void F(bool a, int x, int z, bool c)
                                    {
                                    }

                                    public void Run(int a, int b, string x, string z, int c, int d)
                                    {
                                        F(a < b,
                                          (x).Length,
                                          (z).Length,
                                          c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized receivers in middle arguments between a less-than and a later greater-than operator are not reported
    /// when a comment stands in front of an opening parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiversInMiddleArgumentsWithACommentInFrontAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private void F(bool a, int x, int z, bool c)
                                    {
                                    }

                                    public void Run(int a, int b, string x, string z, int c, int d)
                                    {
                                        F(a < b, /* x */ (x).Length, /* z */ (z).Length, c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized receivers in middle arguments between a less-than and a later greater-than operator are not reported
    /// when a conditional directive with disabled text stands between the operators
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiversInMiddleArgumentsWithADirectiveBetweenTheOperatorsAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private void F(bool a, int x, int z, bool c)
                                    {
                                    }

                                    public void Run(int a, int b, string x, string z, int c, int d)
                                    {
                                        F(a < b,
                                #if DEBUG
                                          (z).Length,
                                #else
                                          (x).Length,
                                #endif
                                          (z).Length,
                                          c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized elements of a tuple between a less-than and a later greater-than operator are not reported, because
    /// removing both would write a tuple type into a type argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task TupleElementsBetweenLessThanAndGreaterThanAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void G(bool w, (int, int) t, bool z)
                                    {
                                    }

                                    public void Run()
                                    {
                                        G(a < b, ((a), (b)), c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying a parenthesized argument of a nested invocation between a less-than and a later greater-than operator is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ArgumentOfNestedInvocationBetweenLessThanAndGreaterThanIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private int K(int x) => x;

                                    private void H(bool w, int x, bool z)
                                    {
                                    }

                                    public void Run()
                                    {
                                        H(a < b, K((a)), c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying a parenthesized expression returned from a block-bodied lambda between a less-than and a later greater-than operator
    /// is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReturnedExpressionOfBlockLambdaBetweenLessThanAndGreaterThanIsNotReported()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;
                                    private int x;

                                    private void L(bool w, Func<int> f, bool z)
                                    {
                                    }

                                    public void Run()
                                    {
                                        L(a < b, () => { return (x); }, c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying a parenthesized receiver inside an interpolation between a less-than and a later greater-than operator is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiverInInterpolationBetweenLessThanAndGreaterThanIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void H(bool w, int v, bool z)
                                    {
                                    }

                                    public void Run(string s)
                                    {
                                        H(a < b, $"{(s).Length}".Length, c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying a parenthesized argument of an element access between a less-than and a later greater-than operator is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ElementAccessArgumentBetweenLessThanAndGreaterThanIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;
                                    private int x;

                                    private void H(bool w, int v, bool z)
                                    {
                                    }

                                    public void Run(int[] xs)
                                    {
                                        H(a < b, xs[(x)], c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying a parenthesized receiver in a collection expression element between a less-than and a later greater-than operator
    /// is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiverInCollectionExpressionBetweenLessThanAndGreaterThanIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void K(bool w, int[] v, bool z)
                                    {
                                    }

                                    public void Run(string s)
                                    {
                                        K(a < b, [(s).Length], c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized receivers in middle arguments between a less-than and a later greater-than operator are not reported
    /// when a hat follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiversInMiddleArgumentsBeforeGreaterThanFollowedByHatAreNotReported()
    {
        const string testCode = """
                                using System;

                                public class T
                                {
                                    public static T operator <(T l, T r) => l;

                                    public static T operator >(T l, T r) => l;

                                    public static T operator <(T l, Index r) => l;

                                    public static T operator >(T l, Index r) => l;
                                }

                                public class Test
                                {
                                    private void H(T w, int x, int y, T z)
                                    {
                                    }

                                    public void Run(T u, T v, T w, string s, string t)
                                    {
                                        H(u < v, (s).Length, (t).Length, w > ^1);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized receivers in middle arguments between a less-than and a later greater-than operator are not reported
    /// when an opening bracket follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiversInMiddleArgumentsBeforeGreaterThanFollowedByOpenBracketAreNotReported()
    {
        const string testCode = """
                                public class T
                                {
                                    public static T operator <(T l, T r) => l;

                                    public static T operator >(T l, T r) => l;

                                    public static T operator <(T l, int[] r) => l;

                                    public static T operator >(T l, int[] r) => l;
                                }

                                public class Test
                                {
                                    private void H(T w, int x, int y, T z)
                                    {
                                    }

                                    public void Run(T u, T v, T w, string s, string t)
                                    {
                                        H(u < v, (s).Length, (t).Length, w > [1]);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized receivers in middle arguments between a less-than and a later greater-than operator are not reported
    /// when an ampersand follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiversInMiddleArgumentsBeforeGreaterThanFollowedByAmpersandAreNotReported()
    {
        const string testCode = """
                                public unsafe class Test
                                {
                                    private void F(bool w, int x, int y, bool z)
                                    {
                                    }

                                    public void Run(string s, string t)
                                    {
                                        int d = 0;
                                        int* p = &d;
                                        int* q = &d;
                                        F(p < q, (s).Length, (t).Length, p > &d);
                                    }
                                }
                                """;

        await Verify(testCode, static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifying parenthesized receivers in middle arguments between a less-than and a later greater-than operator are reported and
    /// fixed when an identifier follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task ReceiversInMiddleArgumentsBeforeGreaterThanFollowedByIdentifierAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private void F(bool a, int x, int z, bool c)
                                    {
                                    }

                                    public void Run(int a, int b, string x, string z, int c, int d)
                                    {
                                        F(a < b, {|#0:(x)|}.Length, {|#1:(z)|}.Length, c > d);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private void F(bool a, int x, int z, bool c)
                                     {
                                     }

                                     public void Run(int a, int b, string x, string z, int c, int d)
                                     {
                                         F(a < b, x.Length, z.Length, c > d);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying a parenthesized receiver between a less-than operator inside a nested argument list and a greater-than operator
    /// behind it is reported and fixed, because the operators are of different spans
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task ReceiverBetweenOperatorsOfDifferentSpansIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private bool K(bool x) => x;

                                    private void F(bool a, int x, bool c)
                                    {
                                    }

                                    public void Run(int a, int b, string x, int c, int d)
                                    {
                                        F(K(a < b), {|#0:(x)|}.Length, c > (d + 1));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private bool K(bool x) => x;

                                     private void F(bool a, int x, bool c)
                                     {
                                     }

                                     public void Run(int a, int b, string x, int c, int d)
                                     {
                                         F(K(a < b), x.Length, c > (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying a parenthesized receiver in front of the less-than operator is reported and fixed while the receiver between the
    /// less-than and the later greater-than operator stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task ReceiverInFrontOfLessThanIsReportedAndFixedWhileTheReceiverBetweenStays()
    {
        const string testCode = """
                                public class Test
                                {
                                    private void F(int w, bool a, int x, bool c)
                                    {
                                    }

                                    public void Run(int a, int b, string x, string z, int c, int d)
                                    {
                                        F({|#0:(z)|}.Length, a < b, (x).Length, c > (d + 1));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private void F(int w, bool a, int x, bool c)
                                     {
                                     }

                                     public void Run(int a, int b, string x, string z, int c, int d)
                                     {
                                         F(z.Length, a < b, (x).Length, c > (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying a parenthesized receiver behind the right operand of the greater-than operator is reported and fixed while the
    /// receiver between the less-than and the greater-than operator stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task ReceiverBehindGreaterThanIsReportedAndFixedWhileTheReceiverBetweenStays()
    {
        const string testCode = """
                                public class Test
                                {
                                    private void F(bool a, int x, bool c, int w)
                                    {
                                    }

                                    public void Run(int a, int b, string x, string z, int c, int d)
                                    {
                                        F(a < b, (x).Length, c > (d + 1), {|#0:(z)|}.Length);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private void F(bool a, int x, bool c, int w)
                                     {
                                     }

                                     public void Run(int a, int b, string x, string z, int c, int d)
                                     {
                                         F(a < b, (x).Length, c > (d + 1), z.Length);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying a parenthesized receiver inside a parenthesized middle argument between a less-than and a later greater-than operator
    /// is reported and fixed while the pair around the argument stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task ReceiverInsideAPairBetweenLessThanAndGreaterThanIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void H(bool w, int x, bool z)
                                    {
                                    }

                                    public void Run(string s)
                                    {
                                        H(a < b, ({|#0:(s)|}.Length), c > (d + 1));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private int a;
                                     private int b;
                                     private int c;
                                     private int d;

                                     private void H(bool w, int x, bool z)
                                     {
                                     }

                                     public void Run(string s)
                                     {
                                         H(a < b, (s.Length), c > (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying a pair directly inside a parenthesized middle argument between a less-than and a later greater-than operator is
    /// reported and fixed while the outer pair stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-004")]
    public async Task PairDirectlyInsideAPairBetweenLessThanAndGreaterThanIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void H(bool w, int x, bool z)
                                    {
                                    }

                                    public void Run()
                                    {
                                        H(a < b, ({|#0:(a)|}), c > (d + 1));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private int a;
                                     private int b;
                                     private int c;
                                     private int d;

                                     private void H(bool w, int x, bool z)
                                     {
                                     }

                                     public void Run()
                                     {
                                         H(a < b, (a), c > (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parenthesized tuple elements inside a parenthesized middle argument between a less-than and a later greater-than
    /// operator are reported and fixed together while the pair around the tuple stays, so the fixed code still compiles
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-004")]
    public async Task TupleElementsInsideAPairBetweenLessThanAndGreaterThanAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void G(bool w, (int, int) t, bool z)
                                    {
                                    }

                                    public void Run()
                                    {
                                        G(a < b, (({|#0:(a)|}, {|#1:(b)|})), c > (d + 1));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private int a;
                                     private int b;
                                     private int c;
                                     private int d;

                                     private void G(bool w, (int, int) t, bool z)
                                     {
                                     }

                                     public void Run()
                                     {
                                         G(a < b, ((a, b)), c > (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying the operand pairs of a less-than and a later greater-than operator inside a parenthesized middle argument between
    /// other such operators are not reported, and neither is the pair around the argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfOperatorsInsideAPairBetweenLessThanAndGreaterThanAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;
                                    private int p;
                                    private int q;
                                    private int r;
                                    private int s;

                                    private int K(bool x, bool y) => 0;

                                    private void H(bool w, int x, bool z)
                                    {
                                    }

                                    public void Run()
                                    {
                                        H(a < b, (K(p < (q), (r) > (s + 1))), c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the operand pairs of a chained less-than and greater-than operator directly inside a parenthesized middle argument
    /// between other such operators are not reported, and neither is the pair around the argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfAChainDirectlyInsideAPairBetweenLessThanAndGreaterThanAreNotReported()
    {
        const string testCode = """
                                public class T
                                {
                                    public static T operator <(T l, T r) => l;

                                    public static T operator >(T l, T r) => l;
                                }

                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void HT(bool w, T x, bool z)
                                    {
                                    }

                                    public void Run(T u, T v, T w)
                                    {
                                        HT(a < b, ((u) < (v) > (w ?? u)), c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized receivers between a less-than and a later greater-than operator inside a parenthesized middle argument
    /// between other such operators are not reported, and neither is the pair around the argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiversBetweenOperatorsInsideAPairBetweenLessThanAndGreaterThanAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private int K4(bool w, int x, int y, bool z) => 0;

                                    private void H(bool w, int x, bool z)
                                    {
                                    }

                                    public void Run(string e, string f)
                                    {
                                        H(a < b, (K4(a < b, (e).Length, (f).Length, c > (d + 1))), c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized tuple elements between a less-than and a later greater-than operator of a local variable initializer
    /// are not reported, because removing both would read the tuple as a type argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task TupleElementsBetweenLessThanAndGreaterThanInLocalVariableInitializerAreNotReported()
    {
        const string testCode = """
                                public class Operand
                                {
                                    public static Operand operator <(Operand left, (int, int) right) => left;

                                    public static Operand operator >(Operand left, (int, int) right) => left;

                                    public static Operand operator <(Operand left, Operand right) => left;

                                    public static Operand operator >(Operand left, Operand right) => left;
                                }

                                public class Test
                                {
                                    private int a;
                                    private int b;

                                    public Operand Run(Operand u, Operand w)
                                    {
                                        var x = u < ((a), (b)) > (w ?? u);

                                        return x;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized tuple elements between a less-than and a later greater-than operator of a return statement are not
    /// reported, because removing both would read the tuple as a type argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task TupleElementsBetweenLessThanAndGreaterThanInReturnStatementAreNotReported()
    {
        const string testCode = """
                                public class Operand
                                {
                                    public static Operand operator <(Operand left, (int, int) right) => left;

                                    public static Operand operator >(Operand left, (int, int) right) => left;

                                    public static Operand operator <(Operand left, Operand right) => left;

                                    public static Operand operator >(Operand left, Operand right) => left;
                                }

                                public class Test
                                {
                                    private int a;
                                    private int b;

                                    public Operand Run(Operand u, Operand w)
                                    {
                                        return u < ((a), (b)) > (w ?? u);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized tuple elements between a less-than and a later greater-than operator of an expression body are not
    /// reported, because removing both would read the tuple as a type argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task TupleElementsBetweenLessThanAndGreaterThanInExpressionBodyAreNotReported()
    {
        const string testCode = """
                                public class Operand
                                {
                                    public static Operand operator <(Operand left, (int, int) right) => left;

                                    public static Operand operator >(Operand left, (int, int) right) => left;

                                    public static Operand operator <(Operand left, Operand right) => left;

                                    public static Operand operator >(Operand left, Operand right) => left;
                                }

                                public class Test
                                {
                                    private int a;
                                    private int b;

                                    public Operand Run(Operand u, Operand w) => u < ((a), (b)) > (w ?? u);
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying a parenthesized receiver that begins the left operand of a greater-than operator inside a parenthesized argument
    /// stays until the parenthesized literal behind the greater-than operator is fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task ReceiverBeginningLeftOperandOfGreaterThanInsideAPairStaysUntilTheLiteralIsFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int G;
                                    private int A;

                                    private void M(bool x, bool y)
                                    {
                                    }

                                    public void Run(string s)
                                    {
                                        M({|#0:(G < A)|}, ((s).Length > {|#1:(7)|}));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private int G;
                                     private int A;

                                     private void M(bool x, bool y)
                                     {
                                     }

                                     public void Run(string s)
                                     {
                                         M(G < A, s.Length > 7);
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static config =>
                            {
                                config.NumberOfIncrementalIterations = 4;
                                config.NumberOfFixAllIterations = 2;
                            },
                     Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying a parenthesized pair in the condition of a conditional directive between a less-than and a later greater-than
    /// operator is reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    [Requirement("RH3002-011")]
    public async Task PairInDirectiveConditionBetweenLessThanAndGreaterThanIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void H(bool w, int x, bool z)
                                    {
                                    }

                                    public void Run()
                                    {
                                        H(a < b,
                                #if {|RH3002:(X)|} && Y
                                          1,
                                #else
                                          2,
                                #endif
                                          c > (d + 1));
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                public class Test
                                {
                                    private void F(bool a, int x, int z, bool c)
                                    {
                                    }

                                    public void Run(int a, int b, string x, string z, int c, int d)
                                    {
                                        F(a < b, (x).Length, (z).Length, c > (d + 1));
                                        var n = {|#0:(x)|}.Length;
                                        var m = {|#1:(z)|}.Length;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private void F(bool a, int x, int z, bool c)
                                     {
                                     }

                                     public void Run(int a, int b, string x, string z, int c, int d)
                                     {
                                         F(a < b, (x).Length, (z).Length, c > (d + 1));
                                         var n = x.Length;
                                         var m = z.Length;
                                     }
                                 }
                                 """;

        // Receivers outside the operators are fixed together, while the receivers between a less-than and a later greater-than
        // operator followed by an opening parenthesis stay
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}