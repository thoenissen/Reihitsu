using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> and <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider"/> on parenthesized operands that a less-than and a later greater-than operator could join into a type argument list once their parentheses are gone
/// </summary>
[TestClass]
public class RH3002StatementMustNotUseUnnecessaryParenthesesTypeArgumentListJoinTests : BatchCodeFixTestsBase<RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer, RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying the parenthesized right operand of a less-than operator and left operand of a later greater-than operator in
    /// one argument list are not reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInOneArgumentListAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < (b), (c) > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized left operand of a less-than operator is not reported when a later greater-than operator in
    /// the same argument list is followed by an opening parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task LeftOperandOfLessThanBeforeGreaterThanInOneArgumentListIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F((a) < b, (c) > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized operands of a less-than and a later greater-than operator in two elements of one tuple are not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInOneTupleAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        var t = (a < (b), (c) > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized operands of a less-than and a later greater-than operator in two arguments of one element access
    /// are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInOneBracketedArgumentListAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        var e = this[a < (b), (c) > (d + 1)];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized operands of a less-than and a later greater-than operator in two arguments of one object
    /// creation are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInOneObjectCreationAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        var n = new Test(a < (b), (c) > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than operator in a chain with a later greater-than operator, followed by
    /// an opening parenthesis, are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanInAChainWithALaterGreaterThanAreNotReported()
    {
        const string testCode = """
                                using System;

                                public class T
                                {
                                    public static T operator <(T l, T r) => l;

                                    public static T operator >(T l, T r) => l;

                                    public static T operator <(T l, Index r) => l;

                                    public static T operator >(T l, Index r) => l;

                                    public static T operator <(T l, int[] r) => l;

                                    public static T operator >(T l, int[] r) => l;
                                }

                                public class Test
                                {
                                    private void H(T x, T y)
                                    {
                                    }

                                    public void Run(T u, T v, T w)
                                    {
                                        var x = (u) < (v) > (w ?? u);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized operands of a less-than and a later greater-than operator in one argument list are not reported
    /// when a hat follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanFollowedByHatAreNotReported()
    {
        const string testCode = """
                                using System;

                                public class T
                                {
                                    public static T operator <(T l, T r) => l;

                                    public static T operator >(T l, T r) => l;

                                    public static T operator <(T l, Index r) => l;

                                    public static T operator >(T l, Index r) => l;

                                    public static T operator <(T l, int[] r) => l;

                                    public static T operator >(T l, int[] r) => l;
                                }

                                public class Test
                                {
                                    private void H(T x, T y)
                                    {
                                    }

                                    public void Run(T u, T v, T w)
                                    {
                                        H(u < (v), (w) > ^1);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized operands of a less-than and a later greater-than operator in one argument list are not reported
    /// when an opening bracket follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanFollowedByOpenBracketAreNotReported()
    {
        const string testCode = """
                                using System;

                                public class T
                                {
                                    public static T operator <(T l, T r) => l;

                                    public static T operator >(T l, T r) => l;

                                    public static T operator <(T l, Index r) => l;

                                    public static T operator >(T l, Index r) => l;

                                    public static T operator <(T l, int[] r) => l;

                                    public static T operator >(T l, int[] r) => l;
                                }

                                public class Test
                                {
                                    private void H(T x, T y)
                                    {
                                    }

                                    public void Run(T u, T v, T w)
                                    {
                                        H(u < (v), (w) > [1]);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized operands of a less-than and a later greater-than operator in one argument list are not reported
    /// when an ampersand follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanFollowedByAmpersandAreNotReported()
    {
        const string testCode = """
                                public unsafe class Test
                                {
                                    private void F(bool x, bool y)
                                    {
                                    }

                                    public void Run()
                                    {
                                        int d = 0;
                                        int* p = &d;
                                        int* q = &d;
                                        F(p < (q), (p) > &d);
                                    }
                                }
                                """;

        await Verify(testCode, static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifying parenthesized receivers whose opening parenthesis is the first token of an operand of a less-than and a later
    /// greater-than operator in one argument list are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiversStartingOperandsOfLessThanAndGreaterThanAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < (s).Length, (s).Length > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying a parenthesized receiver of a conditional access whose opening parenthesis is the first token of the right
    /// operand of a less-than operator is not reported when a later greater-than operator in the same argument list is followed
    /// by an opening parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ConditionalAccessReceiverStartingOperandOfLessThanIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < (s)?.Length, (c) > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying a parenthesized operand whose opening parenthesis is the first token of the right operand of a less-than
    /// operator is not reported when a later greater-than operator in the same argument list is followed by an opening
    /// parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandStartingABinaryOperandOfLessThanIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < (b) + 1, (c) > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying neither a parenthesized opening argument nor the parenthesized left operand of the greater-than operator in
    /// the next argument is reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesizedOpeningArgumentNextToOperandOfGreaterThanIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F((a < b), (c) > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying neither the parenthesized right operand of a less-than operator nor the parenthesized closing argument behind
    /// it is reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesizedClosingArgumentNextToOperandOfLessThanIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < (b), (c > (d + 1)));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized operands of a less-than and a later greater-than operator in two arguments of one attribute are
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInOneAttributeArgumentListAreNotReported()
    {
        const string testCode = """
                                using System;

                                public class A : Attribute
                                {
                                    public A(bool x, bool y)
                                    {
                                    }
                                }

                                public class Test
                                {
                                    private const int G = 1;
                                    private const int X = 2;
                                    private const int B = 3;
                                    private const int Y = 4;

                                    [A(G < (X), (B) > (Y + 1))]
                                    public void Run()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying neither the parenthesized right operand of a less-than operator nor the parenthesized closing attribute
    /// argument behind it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandOfLessThanNextToParenthesizedClosingAttributeArgumentIsNotReported()
    {
        const string testCode = """
                                using System;

                                public class A : Attribute
                                {
                                    public A(bool x, bool y)
                                    {
                                    }
                                }

                                public class Test
                                {
                                    private const int G = 1;
                                    private const int X = 2;
                                    private const int B = 3;
                                    private const int Y = 4;

                                    [A(G < (X), (B > (Y + 1)))]
                                    public void Run()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the specification example of pairs that a less-than and a later greater-than operator of the same span could
    /// join into a type argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task PairsThatALessThanAndALaterGreaterThanCouldJoinAreNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;

                                class A : Attribute
                                {
                                    public A(bool x, bool y)
                                    {
                                    }
                                }

                                class T
                                {
                                    public static T operator <(T l, T r) => l;

                                    public static T operator >(T l, T r) => l;

                                    public static T operator <(T l, Index r) => l;

                                    public static T operator >(T l, Index r) => l;
                                }

                                class I
                                {
                                    public static int operator <(I l, I r) => 0;

                                    public static int operator >(I l, I r) => 0;
                                }

                                class C
                                {
                                    const int G = 1;
                                    const int X = 2;
                                    const int B = 3;
                                    const int Y = 4;

                                    int a;
                                    int b;
                                    int c;
                                    int d;

                                    C(bool x, bool y)
                                    {
                                    }

                                    bool this[bool x, bool y] => x;

                                    void F(bool x, bool y)
                                    {
                                    }

                                    void H(T x, T y)
                                    {
                                    }

                                    void K(bool[] x)
                                    {
                                    }

                                    void L(Func<int, bool> f, bool y)
                                    {
                                    }

                                    [A(G < (X), (B) > (Y + 1))]
                                    void M(string s, T u, T v, T w, I p, I q, I r, I? z, bool[] bs, int[] xs)
                                    {
                                        F(a < (b), (c) > (d + 1));
                                        F((a) < b, (c) > (d + 1));
                                        var t = (a < (b), (c) > (d + 1));
                                        var e = this[a < (b), (c) > (d + 1)];
                                        var n = new C(a < (b), (c) > (d + 1));
                                        var x = (u) < (v) > (w ?? u);
                                        H(u < (v), (w) > ^1);
                                        F(a < (s).Length, (s).Length > (d + 1));
                                        F((a < b), (c) > (d + 1));
                                        F(a < (b), (c > (d + 1)));
                                        bool[] k1 = [a < (b), (c) > (d + 1)];
                                        K([a < (b), (c) > (d + 1)]);
                                        bool[] k2 = [.. bs, a < (b), (c) > (d + 1)];
                                        bool[] k3 = [(a) < b, (c) > (d + 1)];
                                        bool[] k4 = [a < (s).Length, (s).Length > (d + 1)];
                                        var o = from i in xs orderby a < (b), (c) > (d + 1) select i;
                                        var g = new int[p < (q), (r) > (z ?? p)];
                                        var l = new List<bool> { a < (b), (c) > (d + 1) };
                                        L(i => a < (b), (c) > (d + 1));
                                    }

                                    [A(G < (X), (B > (Y + 1)))]
                                    void N()
                                    {
                                    }
                                }
                                """;

        // The example declares the nullable parameter "I? z", so it is verified in a nullable annotation context without nullable warnings
        await Verify(testCode,
                     static test => test.SolutionTransforms.Add(static (solution, projectId) => solution.WithProjectCompilationOptions(projectId,
                                                                                                                                       ((CSharpCompilationOptions)solution.GetProject(projectId).CompilationOptions).WithNullableContextOptions(NullableContextOptions.Annotations))));
    }

    /// <summary>
    /// Verifying parenthesized operands of a less-than and a later greater-than operator are not reported when a comment stands
    /// between the greater-than operator and the opening parenthesis behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanWithACommentInFrontOfTheOpeningParenthesisAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < (b), (c) > /* d */ (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized operands of a less-than and a later greater-than operator are not reported when a directive
    /// stands between the greater-than operator and the opening parenthesis behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanWithADirectiveInFrontOfTheOpeningParenthesisAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < (b), (c) >
                                #pragma warning disable CS0168
                                          (d + 1));
                                #pragma warning restore CS0168
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized operands of a less-than and a later greater-than operator are not reported when the arguments
    /// span several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanOnSeveralLinesAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < (b),
                                          (c) > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying of two parenthesized attribute arguments that would join into a generic name, the opening argument is reported
    /// and fixed and the closing argument stays, as for two arguments of an invocation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task FirstOfTwoParenthesizedAttributeArgumentsJoiningIntoAGenericNameIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                public class A : Attribute
                                {
                                    public A(bool x, bool y)
                                    {
                                    }
                                }

                                public class Test
                                {
                                    private const int G = 1;
                                    private const int X = 2;
                                    private const int B = 3;
                                    private const int Y = 4;

                                    [A({|#0:(G < X)|}, (B > (Y + 1)))]
                                    public void Run()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class A : Attribute
                                 {
                                     public A(bool x, bool y)
                                     {
                                     }
                                 }

                                 public class Test
                                 {
                                     private const int G = 1;
                                     private const int X = 2;
                                     private const int B = 3;
                                     private const int Y = 4;

                                     [A(G < X, (B > (Y + 1)))]
                                     public void Run()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parenthesized operands of a less-than and a later greater-than operator in one argument list are reported and
    /// fixed when a minus sign follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanFollowedByMinusAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < {|#0:(b)|}, {|#1:(c)|} > -d);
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     public void Run(string s)
                                     {
                                         F(a < b, c > -d);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying the parenthesized left operand of a less-than operator is reported and fixed when an identifier follows the
    /// later greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task LeftOperandOfLessThanBeforeGreaterThanFollowedByIdentifierIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F({|#0:(a)|} < b, c > d);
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     public void Run(string s)
                                     {
                                         F(a < b, c > d);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parenthesized operands are reported and fixed when the greater-than operator stands in front of the less-than
    /// operator in one argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandsOfGreaterThanBeforeLessThanAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F({|#0:(c)|} > (d + 1), a < {|#1:(b)|});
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     public void Run(string s)
                                     {
                                         F(c > (d + 1), a < b);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying parenthesized operands are reported and fixed when the less-than operator stands inside a nested argument list
    /// whose parentheses make its span another one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanInsideANestedArgumentListAndOfGreaterThanBehindItAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(K(a < {|#0:(b)|}), {|#1:(c)|} > (d + 1));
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     public void Run(string s)
                                     {
                                         F(K(a < b), c > (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying parenthesized operands of a less-than and a greater-than operator in two statements are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInTwoStatementsAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        var p = a < {|#0:(b)|};
                                        var q = {|#1:(c)|} > (d + 1);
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     public void Run(string s)
                                     {
                                         var p = a < b;
                                         var q = c > (d + 1);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying parenthesized operands are reported and fixed when the greater-than operator stands inside a nested argument
    /// list behind the less-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndOfGreaterThanInsideANestedArgumentListAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < {|#0:(b)|}, K({|#1:(c)|} > (d + 1)));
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     public void Run(string s)
                                     {
                                         F(a < b, K(c > (d + 1)));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying parenthesized operands are reported and fixed when a less-than-or-equal or a greater-than-or-equal operator
    /// stands where a less-than or a greater-than operator would join the arguments
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanOrEqualAndGreaterThanOrEqualAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a <= {|#0:(b)|}, {|#1:(c)|} > (d + 1));
                                        F(a < {|#2:(b)|}, {|#3:(c)|} >= (d + 1));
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     public void Run(string s)
                                     {
                                         F(a <= b, c > (d + 1));
                                         F(a < b, c >= (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying the parenthesized right operand of a less-than operator is reported and fixed when the only later greater-than
    /// token closes a type argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandOfLessThanBeforeTheClosingBracketOfATypeArgumentListIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    private bool N<TValue>(int x) => true;

                                    public void Run(string s)
                                    {
                                        F(a < {|#0:(b)|}, N<int>(c));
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     private bool N<TValue>(int x) => true;

                                     public void Run(string s)
                                     {
                                         F(a < b, N<int>(c));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying a parenthesized operand whose opening parenthesis is not the first token of the right operand of a less-than
    /// operator is not reported, because it stands between the less-than and the later greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandNotStartingABinaryOperandOfLessThanIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < 1 + (b), (c) > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying a parenthesized receiver whose opening parenthesis is not the first token of the right operand of a less-than
    /// operator is not reported, because it stands between the less-than and the later greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiverNotStartingABinaryOperandOfLessThanIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < b + (s).Length, (c) > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying a parenthesized operand whose opening parenthesis is not the first token of the left operand of a greater-than
    /// operator is not reported, because it stands between the earlier less-than and the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandNotStartingABinaryOperandOfGreaterThanIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < b, c + (d) > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying a parenthesized operand whose opening parenthesis is not the first token of the left operand of a less-than
    /// operator is reported and fixed, because it stands in front of the less-than operator, while the left operand of the later
    /// greater-than operator stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandNotStartingTheLeftOperandOfLessThanIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(1 + {|#0:(b)|} < a, (c) > (d + 1));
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     public void Run(string s)
                                     {
                                         F(1 + b < a, (c) > (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying a pair directly inside a parenthesized operand of a less-than operator that is kept for a later greater-than
    /// operator is reported and fixed, and the kept pair stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task PairInsideAKeptOperandOfLessThanIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < ({|#0:(b)|}), (c) > (d + 1));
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     public void Run(string s)
                                     {
                                         F(a < (b), (c) > (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the right operand of a greater-than operator is reported first and the kept operands of the less-than and the
    /// greater-than operator are reported once no opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task KeptOperandsAreReportedOnceTheRightOperandOfGreaterThanIsFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < (b), (c) > {|#0:(d)|});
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     public void Run(string s)
                                     {
                                         F(a < b, c > d);
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static config =>
                            {
                                config.NumberOfIncrementalIterations = 3;
                                config.NumberOfFixAllIterations = 2;
                            },
                     Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying in a chain the right operand of the greater-than operator is reported first and the kept operands of the
    /// less-than operator are reported once no opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task KeptOperandsOfAChainAreReportedOnceTheRightOperandOfGreaterThanIsFixed()
    {
        const string testCode = """
                                using System;

                                public class T
                                {
                                    public static T operator <(T l, T r) => l;

                                    public static T operator >(T l, T r) => l;

                                    public static T operator <(T l, Index r) => l;

                                    public static T operator >(T l, Index r) => l;

                                    public static T operator <(T l, int[] r) => l;

                                    public static T operator >(T l, int[] r) => l;
                                }

                                public class Test
                                {
                                    private void H(T x, T y)
                                    {
                                    }

                                    public void Run(T u, T v, T w)
                                    {
                                        var x = (u) < (v) > {|#0:(w)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class T
                                 {
                                     public static T operator <(T l, T r) => l;

                                     public static T operator >(T l, T r) => l;

                                     public static T operator <(T l, Index r) => l;

                                     public static T operator >(T l, Index r) => l;

                                     public static T operator <(T l, int[] r) => l;

                                     public static T operator >(T l, int[] r) => l;
                                 }

                                 public class Test
                                 {
                                     private void H(T x, T y)
                                     {
                                     }

                                     public void Run(T u, T v, T w)
                                     {
                                         var x = u < v > w;
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static config =>
                            {
                                config.NumberOfIncrementalIterations = 3;
                                config.NumberOfFixAllIterations = 2;
                            },
                     Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the specification example of pairs outside a span that a less-than and a later greater-than operator could
    /// join is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task PairsOutsideTheJoinedRangeAreReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class A : Attribute
                                {
                                    public A(bool x, bool y)
                                    {
                                    }
                                }

                                class C
                                {
                                    const int G = 1;
                                    const int X = 2;
                                    const int B = 3;
                                    const int Y = 4;

                                    int a;
                                    int b;
                                    int c;
                                    int d;

                                    void F(bool x, bool y)
                                    {
                                    }

                                    void FI(bool x, int y)
                                    {
                                    }

                                    bool K(bool x) => x;

                                    void L(Func<int, bool> f, bool y)
                                    {
                                    }

                                    [A({|RH3002:(G < X)|}, (B > (Y + 1)))]
                                    void M()
                                    {
                                        F(a < (b), c > {|RH3002:(d)|});
                                        F({|RH3002:(a)|} < b, c > d);
                                        F(c > {|RH3002:(d)|}, a < {|RH3002:(b)|});
                                        F(K(a < {|RH3002:(b)|}), {|RH3002:(c)|} > (d + 1));
                                        FI(a < {|RH3002:(b)|}, {|RH3002:(c)|} >> (d + 1));
                                        var p = a < {|RH3002:(b)|};
                                        var q = {|RH3002:(c)|} > (d + 1);

                                        if (a == 0)
                                            p = a < {|RH3002:(b)|};
                                        else
                                            q = {|RH3002:(c)|} > (d + 1);

                                        L(i => {|RH3002:(a < b)|}, (c) > (d + 1));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class A : Attribute
                                 {
                                     public A(bool x, bool y)
                                     {
                                     }
                                 }

                                 class C
                                 {
                                     const int G = 1;
                                     const int X = 2;
                                     const int B = 3;
                                     const int Y = 4;

                                     int a;
                                     int b;
                                     int c;
                                     int d;

                                     void F(bool x, bool y)
                                     {
                                     }

                                     void FI(bool x, int y)
                                     {
                                     }

                                     bool K(bool x) => x;

                                     void L(Func<int, bool> f, bool y)
                                     {
                                     }

                                     [A(G < X, (B > (Y + 1)))]
                                     void M()
                                     {
                                         F(a < b, c > d);
                                         F(a < b, c > d);
                                         F(c > d, a < b);
                                         F(K(a < b), c > (d + 1));
                                         FI(a < b, c >> (d + 1));
                                         var p = a < b;
                                         var q = c > (d + 1);

                                         if (a == 0)
                                             p = a < b;
                                         else
                                             q = c > (d + 1);

                                         L(i => a < b, (c) > (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, static config => (config.NumberOfIncrementalIterations, config.NumberOfFixAllIterations) = (15, 2));
    }

    /// <summary>
    /// Verifying Fix All removes the reported pairs of a document and keeps every pair that a less-than and a later
    /// greater-than operator of the same span could join, so the fixed code still compiles
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task FixAllKeepsPairsThatALessThanAndALaterGreaterThanCouldJoin()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F(a < (b), (c) > (d + 1));
                                        F((a) < b, (c) > (d + 1));
                                        var t = (a < (b), (c) > (d + 1));
                                        var e = this[a < (b), (c) > (d + 1)];
                                        var n = new Test(a < (b), (c) > (d + 1));
                                        F(a < (s).Length, (s).Length > (d + 1));
                                        F((a < b), (c) > (d + 1));
                                        F(a < (b), (c > (d + 1)));
                                        F({|#0:(a)|} == b, c == {|#1:(d)|});
                                        var z = {|#2:(s)|}.Length;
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     public void Run(string s)
                                     {
                                         F(a < (b), (c) > (d + 1));
                                         F((a) < b, (c) > (d + 1));
                                         var t = (a < (b), (c) > (d + 1));
                                         var e = this[a < (b), (c) > (d + 1)];
                                         var n = new Test(a < (b), (c) > (d + 1));
                                         F(a < (s).Length, (s).Length > (d + 1));
                                         F((a < b), (c) > (d + 1));
                                         F(a < (b), (c > (d + 1)));
                                         F(a == b, c == d);
                                         var z = s.Length;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public Test(bool x, bool y)
                                    {
                                    }

                                    private bool this[bool x, bool y] => x;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private bool K(bool x) => x;

                                    public void Run(string s)
                                    {
                                        F({|#0:(c)|} > (d + 1), a < {|#1:(b)|});
                                        F(a < (b), (c) > (d + 1));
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

                                     public Test(bool x, bool y)
                                     {
                                     }

                                     private bool this[bool x, bool y] => x;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private bool K(bool x) => x;

                                     public void Run(string s)
                                     {
                                         F(c > (d + 1), a < b);
                                         F(a < (b), (c) > (d + 1));
                                     }
                                 }
                                 """;

        // Operands of a greater-than operator in front of a less-than operator are fixed together, while the operands of a less-than
        // operator in front of a greater-than operator followed by an opening parenthesis stay
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}