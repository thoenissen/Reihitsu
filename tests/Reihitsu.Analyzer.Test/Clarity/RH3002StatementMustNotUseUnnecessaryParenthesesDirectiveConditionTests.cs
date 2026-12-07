using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> and <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider"/> on parentheses in the condition of an <c>#if</c> or <c>#elif</c> directive
/// </summary>
[TestClass]
public class RH3002StatementMustNotUseUnnecessaryParenthesesDirectiveConditionTests : BatchCodeFixTestsBase<RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer, RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: parentheses around an operand of <c>!</c>, <c>&amp;&amp;</c>, and <c>||</c> in
    /// an <c>#if</c> and an <c>#elif</c> condition and the inner of two pairs are reported, the pair around the whole
    /// condition is not, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-011")]
    public async Task ParenthesesAroundOperandsInADirectiveConditionAreReportedWithoutCodeFix()
    {
        const string testCode = """
                                #if !{|RH3002:(DEBUG)|}
                                #endif
                                #if {|RH3002:(DEBUG)|} && {|RH3002:(TRACE)|}
                                #endif
                                #if ({|RH3002:(DEBUG)|})
                                #endif
                                #if (DEBUG)
                                #elif {|RH3002:(TRACE)|} || {|RH3002:(RELEASE)|}
                                #endif
                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the specification example: parentheses around an operand whose content is a binary expression in a
    /// directive condition are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-011")]
    public async Task ParenthesesAroundABinaryOperandInADirectiveConditionAreNotReported()
    {
        const string testCode = """
                                #if !(DEBUG && TRACE)
                                #endif
                                class C
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies parentheses around the operands of <c>==</c> and <c>!=</c> and around <c>true</c> and <c>false</c> in a
    /// directive condition are reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-011")]
    public async Task ParenthesesAroundOperandsOfEqualityOperatorsAndBooleanLiteralsInADirectiveConditionAreReportedWithoutCodeFix()
    {
        const string testCode = """
                                #if {|RH3002:(DEBUG)|} == {|RH3002:(true)|}
                                #endif
                                #if {|RH3002:(TRACE)|} != {|RH3002:(false)|}
                                #endif
                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that of two nested pairs around a name as the operand of <c>!</c> in a directive condition both are
    /// reported, and of two nested pairs around a binary operand only the inner one is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-011")]
    public async Task NestedParenthesesAroundAnOperandInADirectiveConditionAreReportedWithoutCodeFix()
    {
        const string testCode = """
                                #if !{|RH3002:({|RH3002:(DEBUG)|})|}
                                #endif
                                #if !({|RH3002:(DEBUG && TRACE)|})
                                #endif
                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the pair around the whole condition of an <c>#elif</c> directive is not reported, while the inner of two
    /// such pairs is reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-011")]
    public async Task ParenthesesAroundTheWholeConditionOfAnElifDirectiveAreNotReported()
    {
        const string testCode = """
                                #if DEBUG
                                #elif (TRACE)
                                #endif
                                #if DEBUG
                                #elif ({|RH3002:(TRACE)|})
                                #endif
                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies the parentheses in an <c>#elif</c> condition are reported as marked also when the symbol of the
    /// <c>#if</c> in front of it is defined, so the <c>#elif</c> condition is not evaluated
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-011")]
    public async Task ParenthesesInAnElifConditionBehindATakenBranchAreReportedWithoutCodeFix()
    {
        const string testCode = """
                                #if (DEBUG)
                                #elif {|RH3002:(TRACE)|} || {|RH3002:(RELEASE)|}
                                #endif
                                class C
                                {
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, DocumentationMode.Parse, "DEBUG");
    }

    /// <summary>
    /// Verifies Fix All removes the parentheses of the code and leaves the reported parentheses of a directive condition
    /// in the same document unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-011")]
    public async Task FixAllLeavesTheReportedParenthesesOfADirectiveConditionUnchanged()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                #if !{|RH3002:(DEBUG)|}
                                        a = {|RH3002:(a)|} + 1;
                                #endif
                                        return {|RH3002:(a)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                 #if !{|RH3002:(DEBUG)|}
                                         a = a + 1;
                                 #endif
                                         return a;
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static test =>
                            {
                                // The diagnostic in the directive condition has no fix and stays, marked in the expected source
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
                                #if DEBUG
                                #endif
                                class C
                                {
                                    int M(int a)
                                    {
                                        return {|#0:(a)|} + {|#1:(a)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 #if DEBUG
                                 #endif
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         return a + a;
                                     }
                                 }
                                 """;

        // Two operands in a document with a directive whose condition holds no parentheses are fixed together
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}