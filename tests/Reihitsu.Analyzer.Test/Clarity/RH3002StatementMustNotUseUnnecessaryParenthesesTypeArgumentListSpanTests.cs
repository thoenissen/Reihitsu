using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> and <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider"/> on parenthesized operands that a less-than and a later greater-than operator of one span, stated by the statement or declaration and the innermost bracket pair that hold them, could join into a type argument list
/// </summary>
[TestClass]
public class RH3002StatementMustNotUseUnnecessaryParenthesesTypeArgumentListSpanTests : BatchCodeFixTestsBase<RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer, RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator in one collection expression are
    /// not reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInOneCollectionExpressionAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(string s)
                                    {
                                        bool[] e = [a < (b), (c) > (d + 1)];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator in one collection expression passed
    /// as an argument are not reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInACollectionExpressionArgumentAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void K(bool[] x)
                                    {
                                    }

                                    public void Run(string s)
                                    {
                                        K([a < (b), (c) > (d + 1)]);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator behind a spread element of one
    /// collection expression are not reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanAfterASpreadElementAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(bool[] bs)
                                    {
                                        bool[] e = [.. bs, a < (b), (c) > (d + 1)];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized left operand of a less-than operator is not reported when a later greater-than operator in the
    /// same collection expression is followed by an opening parenthesis
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task LeftOperandOfLessThanBeforeGreaterThanInOneCollectionExpressionIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(string s)
                                    {
                                        bool[] e = [(a) < b, (c) > (d + 1)];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized receivers that begin the operands of a less-than and a later greater-than operator in one
    /// collection expression are not reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiversStartingOperandsOfLessThanAndGreaterThanInOneCollectionExpressionAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(string s)
                                    {
                                        bool[] e = [a < (s).Length, (s).Length > (d + 1)];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator in the orderings of one orderby
    /// clause are not reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInOneOrderByClauseAreNotReported()
    {
        const string testCode = """
                                using System.Linq;

                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(int[] xs)
                                    {
                                        var o = from i in xs orderby a < (b), (c) > (d + 1) select i;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator in the sizes of one array creation
    /// are not reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInOneArraySizeAreNotReported()
    {
        const string testCode = """
                                public class I
                                {
                                    public static int operator <(I l, I r) => 0;

                                    public static int operator >(I l, I r) => 0;
                                }

                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(I p, I q, I r, I z)
                                    {
                                        var g = new int[p < (q), (r) > (z ?? p)];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator in one collection initializer are
    /// not reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInOneCollectionInitializerAreNotReported()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(string s)
                                    {
                                        var l = new List<bool> { a < (b), (c) > (d + 1) };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized operand of a less-than operator in a lambda body and the operand of a later greater-than
    /// operator in the same argument list are not reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandOfLessThanInALambdaBodyAndOfGreaterThanInTheSameArgumentListAreNotReported()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void L(Func<int, bool> f, bool y)
                                    {
                                    }

                                    public void Run(string s)
                                    {
                                        L(i => a < (b), (c) > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator of one condition are not reported
    /// when a conditional-and operator stands between them and an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanJoinedByConditionalAndAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(string s)
                                    {
                                        if (a < (b) && (c) > (d + 1))
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator in two declarators of one local
    /// declaration are not reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInTwoDeclaratorsOfOneDeclarationAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(string s)
                                    {
                                        bool p = a < (b), q = (c) > (d + 1);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator in two arms of one switch expression
    /// written on several lines are not reported when an opening parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInTwoArmsOfOneSwitchExpressionAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(string s)
                                    {
                                        var r = a switch
                                        {
                                            0 => a < (b),
                                            _ => (c) > (d + 1)
                                        };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized operand of a less-than operator in the when clause of a switch expression arm and the operand
    /// of a greater-than operator in the arm's expression are not reported when an opening parenthesis follows the greater-than
    /// operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanInAWhenClauseAndOfGreaterThanInTheArmAreNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(string s)
                                    {
                                        var r = a switch { _ when a < (b) => (c) > (d + 1) };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying parenthesized receivers that begin the operands of a less-than and a later greater-than operator of one span are
    /// not reported in a collection expression, an orderby clause, a condition, two declarators, and two switch expression arms
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ReceiversStartingOperandsOfLessThanAndGreaterThanInOneSpanAreNotReported()
    {
        const string testCode = """
                                using System.Linq;

                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(string s, int[] xs)
                                    {
                                        bool[] k = [a < (s).Length, (s).Length > (d + 1)];
                                        var o = from i in xs orderby a < (s).Length, (s).Length > (d + 1) select i;

                                        if (a < (s).Length && (s).Length > (d + 1))
                                        {
                                        }

                                        bool p = a < (s).Length, q = (s).Length > (d + 1);
                                        var r = a switch { 0 => a < (s).Length, _ => (s).Length > (d + 1) };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later right-shift operator in one argument list are reported
    /// and fixed, as a right-shift operator is not a greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndRightShiftAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void FI(bool x, int y)
                                    {
                                    }

                                    public void Run(string s)
                                    {
                                        FI(a < {|#0:(b)|}, {|#1:(c)|} >> (d + 1));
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

                                     private void FI(bool x, int y)
                                     {
                                     }

                                     public void Run(string s)
                                     {
                                         FI(a < b, c >> (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator in the two branches of one if
    /// statement are reported and fixed, as each branch is a statement of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInTwoBranchesOfOneIfStatementAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(bool p, bool q)
                                    {
                                        if (a == 0)
                                            p = a < {|#0:(b)|};
                                        else
                                            q = {|#1:(c)|} > (d + 1);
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

                                     public void Run(bool p, bool q)
                                     {
                                         if (a == 0)
                                             p = a < b;
                                         else
                                             q = c > (d + 1);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator in two accessors of one property
    /// are reported and fixed, as each accessor is a declaration of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInTwoAccessorsOfOnePropertyAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private bool q;

                                    private bool P
                                    {
                                        get => a < {|#0:(b)|};
                                        set => q = {|#1:(c)|} > (d + 1);
                                    }

                                    public void Run(string s)
                                    {
                                        _ = P;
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

                                     private bool q;

                                     private bool P
                                     {
                                         get => a < b;
                                         set => q = c > (d + 1);
                                     }

                                     public void Run(string s)
                                     {
                                         _ = P;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator in the initializers of two field
    /// declarations are reported and fixed, as each field is a declaration of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInTwoFieldDeclarationsAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private static int e;

                                    private static int f;

                                    private bool p = e < {|#0:(f)|};

                                    private bool q = {|#1:(e)|} > (f + 1);

                                    public void Run(string s)
                                    {
                                        _ = p == q;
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

                                     private static int e;

                                     private static int f;

                                     private bool p = e < f;

                                     private bool q = e > (f + 1);

                                     public void Run(string s)
                                     {
                                         _ = p == q;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than operator inside a collection expression and of a later greater-than
    /// operator behind it in one argument list are reported and fixed, as their innermost bracket pairs differ
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInDifferentBracketPairsOfOneStatementAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void K2(bool[] x, bool y)
                                    {
                                    }

                                    public void Run(string s)
                                    {
                                        K2([a < {|#0:(b)|}], {|#1:(c)|} > (d + 1));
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

                                     private void K2(bool[] x, bool y)
                                     {
                                     }

                                     public void Run(string s)
                                     {
                                         K2([a < b], c > (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying the parenthesized operands of a less-than and a later greater-than operator in two interpolations of one
    /// interpolated string are reported and fixed, as each interpolation has braces of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task OperandsOfLessThanAndGreaterThanInTwoInterpolationsAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    public void Run(string s)
                                    {
                                        s = $"{a < {|#0:(b)|}}{{|#1:(c)|} > (d + 1)}";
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

                                     public void Run(string s)
                                     {
                                         s = $"{a < b}{c > (d + 1)}";
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying the parentheses of a lambda body around a less-than operator are reported and fixed, as they do not count for
    /// the span, while the parenthesized operand of a later greater-than operator in the same argument list stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesizedLambdaBodyIsReportedAndFixedWhileOperandOfGreaterThanStays()
    {
        const string testCode = """
                                using System;

                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void L(Func<int, bool> f, bool y)
                                    {
                                    }

                                    public void Run(string s)
                                    {
                                        L(i => {|#0:(a < b)|}, (c) > (d + 1));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 public class Test
                                 {
                                     private int a;
                                     private int b;
                                     private int c;
                                     private int d;

                                     private void L(Func<int, bool> f, bool y)
                                     {
                                     }

                                     public void Run(string s)
                                     {
                                         L(i => a < b, (c) > (d + 1));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 1));
    }

    /// <summary>
    /// Verifying the specification example of pairs of one span that stay although other operators between the less-than and
    /// the greater-than operator keep the parser from reading a type argument list is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task PairsOfOneSpanSeparatedByOtherOperatorsAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int a;
                                    int b;
                                    int c;
                                    int d;

                                    void M()
                                    {
                                        if (a < (b) && (c) > (d + 1))
                                        {
                                        }

                                        bool p = a < (b), q = (c) > (d + 1);
                                        var r = a switch { 0 => a < (b), _ => (c) > (d + 1) };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying Fix All removes the reported pairs of a document and keeps every pair that a less-than and a later greater-than
    /// operator of the same span in a collection expression, an orderby clause, an array size, a collection initializer, or an
    /// argument list with a lambda body could join, so the fixed code still compiles
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task FixAllKeepsPairsOfOneSpanInCollectionsQueriesAndArraySizes()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;

                                public class I
                                {
                                    public static int operator <(I l, I r) => 0;

                                    public static int operator >(I l, I r) => 0;
                                }

                                public class Test
                                {
                                    private int a;
                                    private int b;
                                    private int c;
                                    private int d;

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private void K(bool[] x)
                                    {
                                    }

                                    private void L(Func<int, bool> f, bool y)
                                    {
                                    }

                                    public void Run(string s, bool[] bs, int[] xs, I p, I q, I r, I z)
                                    {
                                        bool[] k1 = [a < (b), (c) > (d + 1)];
                                        K([a < (b), (c) > (d + 1)]);
                                        bool[] k2 = [.. bs, a < (b), (c) > (d + 1)];
                                        bool[] k3 = [(a) < b, (c) > (d + 1)];
                                        bool[] k4 = [a < (s).Length, (s).Length > (d + 1)];
                                        var o = from i in xs orderby a < (b), (c) > (d + 1) select i;
                                        var g = new int[p < (q), (r) > (z ?? p)];
                                        var l = new List<bool> { a < (b), (c) > (d + 1) };
                                        L(i => a < (b), (c) > (d + 1));
                                        F({|#0:(a)|} == b, c == {|#1:(d)|});
                                        var n = {|#2:(s)|}.Length;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 public class I
                                 {
                                     public static int operator <(I l, I r) => 0;

                                     public static int operator >(I l, I r) => 0;
                                 }

                                 public class Test
                                 {
                                     private int a;
                                     private int b;
                                     private int c;
                                     private int d;

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private void K(bool[] x)
                                     {
                                     }

                                     private void L(Func<int, bool> f, bool y)
                                     {
                                     }

                                     public void Run(string s, bool[] bs, int[] xs, I p, I q, I r, I z)
                                     {
                                         bool[] k1 = [a < (b), (c) > (d + 1)];
                                         K([a < (b), (c) > (d + 1)]);
                                         bool[] k2 = [.. bs, a < (b), (c) > (d + 1)];
                                         bool[] k3 = [(a) < b, (c) > (d + 1)];
                                         bool[] k4 = [a < (s).Length, (s).Length > (d + 1)];
                                         var o = from i in xs orderby a < (b), (c) > (d + 1) select i;
                                         var g = new int[p < (q), (r) > (z ?? p)];
                                         var l = new List<bool> { a < (b), (c) > (d + 1) };
                                         L(i => a < (b), (c) > (d + 1));
                                         F(a == b, c == d);
                                         var n = s.Length;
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

                                    private void F(bool x, bool y)
                                    {
                                    }

                                    private void K2(bool[] x, bool y)
                                    {
                                    }

                                    public void Run(string s)
                                    {
                                        K2([a < {|#0:(b)|}], {|#1:(c)|} > (d + 1));
                                        bool[] e = [a < (b), (c) > (d + 1)];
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

                                     private void F(bool x, bool y)
                                     {
                                     }

                                     private void K2(bool[] x, bool y)
                                     {
                                     }

                                     public void Run(string s)
                                     {
                                         K2([a < b], c > (d + 1));
                                         bool[] e = [a < (b), (c) > (d + 1)];
                                     }
                                 }
                                 """;

        // Operands in different bracket pairs are fixed together, while the operands of one collection expression stay
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}