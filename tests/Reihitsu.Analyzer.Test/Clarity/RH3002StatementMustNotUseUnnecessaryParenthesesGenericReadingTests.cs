using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> and <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider"/> on parenthesized arguments and operands that would join into a generic name once their parentheses are gone
/// </summary>
[TestClass]
public class RH3002StatementMustNotUseUnnecessaryParenthesesGenericReadingTests : BatchCodeFixTestsBase<RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer, RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying only the opening argument's parentheses are reported when removing both pairs would join the arguments into a
    /// generic invocation and the parenthesized operand behind the greater-than operator is not a primary expression
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundArgumentsJoiningIntoGenericInvocationAroundNonPrimaryOperandKeepTheClosingPair()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int G;
                                    private int A;
                                    private int B;
                                    private int C;

                                    private void M(bool x, bool y)
                                    {
                                    }

                                    public void Run()
                                    {
                                        M({|#0:(G < A)|}, (B > (C + 7)));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private int G;
                                     private int A;
                                     private int B;
                                     private int C;

                                     private void M(bool x, bool y)
                                     {
                                     }

                                     public void Run()
                                     {
                                         M(G < A, (B > (C + 7)));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the parenthesized literal operand of a closing argument is reported when the opening argument has no parentheses,
    /// and the closing argument's parentheses are reported once the literal has lost its pair
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundClosingArgumentAfterBareOpeningArgumentAreReportedOnceTheLiteralIsFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int G;
                                    private int A;
                                    private int B;
                                    private int C;

                                    private void M(bool x, bool y)
                                    {
                                    }

                                    private void M3(bool x, int c, bool y)
                                    {
                                    }

                                    public void Run()
                                    {
                                        M(G < A, (B > {|#0:(7)|}));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private int G;
                                     private int A;
                                     private int B;
                                     private int C;

                                     private void M(bool x, bool y)
                                     {
                                     }

                                     private void M3(bool x, int c, bool y)
                                     {
                                     }

                                     public void Run()
                                     {
                                         M(G < A, B > 7);
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static config =>
                            {
                                config.NumberOfIncrementalIterations = 2;
                                config.NumberOfFixAllIterations = 2;
                            },
                     Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying parentheses around a closing argument are reported when the opening argument has no parentheses and no
    /// parenthesis follows the greater-than operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundClosingArgumentWithoutTypeArgumentFollowerAfterBareOpeningArgumentAreReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int G;
                                    private int A;
                                    private int B;

                                    private void M(bool x, bool y)
                                    {
                                    }

                                    public void Run()
                                    {
                                        M(G < A, {|#0:(B > 7)|});
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private int G;
                                     private int A;
                                     private int B;

                                     private void M(bool x, bool y)
                                     {
                                     }

                                     public void Run()
                                     {
                                         M(G < A, B > 7);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the parenthesized literal operand of a bare closing argument is reported, and the opening argument's
    /// parentheses are reported once the literal has lost its pair
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundOpeningArgumentBeforeBareClosingArgumentAreReportedOnceTheLiteralIsFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int G;
                                    private int A;
                                    private int B;
                                    private int C;

                                    private void M(bool x, bool y)
                                    {
                                    }

                                    private void M3(bool x, int c, bool y)
                                    {
                                    }

                                    public void Run()
                                    {
                                        M((G < A), B > {|#0:(7)|});
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private int G;
                                     private int A;
                                     private int B;
                                     private int C;

                                     private void M(bool x, bool y)
                                     {
                                     }

                                     private void M3(bool x, int c, bool y)
                                     {
                                     }

                                     public void Run()
                                     {
                                         M(G < A, B > 7);
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static config =>
                            {
                                config.NumberOfIncrementalIterations = 2;
                                config.NumberOfFixAllIterations = 2;
                            },
                     Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying of two operands that would join into a generic invocation, the parenthesized operand behind the greater-than
    /// operator is reported first and the parenthesized operand behind the less-than operator once the first pair is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundOperandsJoiningArgumentsIntoGenericInvocationAreReportedOneAfterTheOther()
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

                                    public void Run()
                                    {
                                        F(a < (b), c > {|#0:(d)|});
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

                                     public void Run()
                                     {
                                         F(a < b, c > d);
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static config =>
                            {
                                config.NumberOfIncrementalIterations = 2;
                                config.NumberOfFixAllIterations = 2;
                            },
                     Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the parenthesized operand behind the less-than operator is reported when the operand behind the greater-than
    /// operator has no parentheses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundOperandBeforeBareOperandOfLaterArgumentAreReportedAndFixed()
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

                                    public void Run()
                                    {
                                        F(a < {|#0:(b)|}, c > d);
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

                                     public void Run()
                                     {
                                         F(a < b, c > d);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the parenthesized operand behind the less-than operator is not reported when its removal would join the
    /// arguments into a generic invocation and the parenthesized operand behind the greater-than operator is not a primary expression
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundOperandJoiningArgumentsIntoGenericInvocationBeforeNonPrimaryOperandAreNotReported()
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

                                    public void Run()
                                    {
                                        F(a < (b), c > (d + 1));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying of two operands in one expression that would join into a generic invocation, the parenthesized operand behind
    /// the greater-than operator is reported first and the parenthesized operand behind the less-than operator once the first pair is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundOperandsOfAChainJoiningIntoGenericInvocationAreReportedOneAfterTheOther()
    {
        const string testCode = """
                                public class Test
                                {
                                    private Test a;
                                    private Test b;
                                    private Test c;

                                    public static Test operator <(Test left, Test right) => left;

                                    public static Test operator >(Test left, Test right) => left;

                                    public void Run()
                                    {
                                        var x = a < (b) > {|#0:(c)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private Test a;
                                     private Test b;
                                     private Test c;

                                     public static Test operator <(Test left, Test right) => left;

                                     public static Test operator >(Test left, Test right) => left;

                                     public void Run()
                                     {
                                         var x = a < b > c;
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static config =>
                            {
                                config.NumberOfIncrementalIterations = 2;
                                config.NumberOfFixAllIterations = 2;
                            },
                     Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                public class Test
                                {
                                    private int G;
                                    private int A;
                                    private int B;

                                    private void M(bool x, bool y)
                                    {
                                    }

                                    public void Run()
                                    {
                                        M({|#0:(G < A)|}, {|#1:(B > 7)|});
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private int G;
                                     private int A;
                                     private int B;

                                     private void M(bool x, bool y)
                                     {
                                     }

                                     public void Run()
                                     {
                                         M(G < A, B > 7);
                                     }
                                 }
                                 """;

        // Two arguments that no parenthesis behind the greater-than operator joins into a generic name are fixed together
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}