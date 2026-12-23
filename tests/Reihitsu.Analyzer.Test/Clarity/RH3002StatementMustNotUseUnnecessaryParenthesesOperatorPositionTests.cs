using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> and <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider"/> on parentheses around the condition of a conditional expression, the operand of a prefix <c>&amp;</c>, <c>*</c>, or <c>^</c>, an operand of a range, the expression in front of <c>switch</c> and <c>with</c>, and the operand of a postfix <c>++</c>, <c>--</c>, or <c>!</c>
/// </summary>
[TestClass]
public class RH3002StatementMustNotUseUnnecessaryParenthesesOperatorPositionTests : BatchCodeFixTestsBase<RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer, RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// The specification example of a member access whose receiver is a pair, inside a pair in front of <c>with</c> and of
    /// a postfix <c>!</c>, with the outer pairs marked as the first pass reports them
    /// </summary>
    private const string ReceiverChainSource = """
                                               class C
                                               {
                                                   C _t;
                                                   R _v;
                                                   string? _s;

                                                   void M()
                                                   {
                                                       var w = {|RH3002:((_t)._v)|} with { P = 1 };
                                                       var n = {|RH3002:((_t)._s)|}!.Length;
                                                   }
                                               }

                                               record R
                                               {
                                                   public int P { get; init; }
                                               }
                                               """;

    /// <summary>
    /// The specification example of <see cref="ReceiverChainSource"/> after the first pass, with the inner pairs marked as
    /// the second pass reports them
    /// </summary>
    private const string ReceiverChainFirstPassSource = """
                                                        class C
                                                        {
                                                            C _t;
                                                            R _v;
                                                            string? _s;

                                                            void M()
                                                            {
                                                                var w = {|RH3002:(_t)|}._v with { P = 1 };
                                                                var n = {|RH3002:(_t)|}._s!.Length;
                                                            }
                                                        }

                                                        record R
                                                        {
                                                            public int P { get; init; }
                                                        }
                                                        """;

    /// <summary>
    /// The specification example of <see cref="ReceiverChainSource"/> after the second pass
    /// </summary>
    private const string ReceiverChainFixedSource = """
                                                    class C
                                                    {
                                                        C _t;
                                                        R _v;
                                                        string? _s;

                                                        void M()
                                                        {
                                                            var w = _t._v with { P = 1 };
                                                            var n = _t._s!.Length;
                                                        }
                                                    }

                                                    record R
                                                    {
                                                        public int P { get; init; }
                                                    }
                                                    """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies the specification example: parentheses around a primary expression as the condition of a conditional
    /// expression, the operand of a prefix <c>^</c>, either operand of a range, the expression in front of <c>switch</c>
    /// and <c>with</c>, and the operand of a postfix <c>++</c>, <c>--</c>, or <c>!</c> are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundAPrimaryExpressionInTheRemainingOperatorPositionsAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    string? Get() => "";

                                    R GetR() => new R();

                                    void M(bool c, int a, int b, int[] arr, int[] xs)
                                    {
                                        var x = {|RH3002:(c)|} ? 1 : 2;
                                        int[] z = {|RH3002:(c)|} ? [1] : [2];
                                        var i = arr[^{|RH3002:(a)|}];
                                        var r1 = arr[{|RH3002:(a)|}..{|RH3002:(b)|}];
                                        var r2 = arr[..{|RH3002:(b)|}];
                                        var r3 = arr[{|RH3002:(1)|}..{|RH3002:(2)|}];
                                        var s = {|RH3002:(a)|} switch { 1 => 1, _ => 2 };
                                        var w1 = {|RH3002:(GetR())|} with { };
                                        var w2 = {|RH3002:(new R())|} with { };
                                        {|RH3002:(a)|}++;
                                        {|RH3002:(xs[0])|}--;
                                        var n = {|RH3002:(Get())|}!.Length;
                                    }
                                }

                                record R;
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     string? Get() => "";

                                     R GetR() => new R();

                                     void M(bool c, int a, int b, int[] arr, int[] xs)
                                     {
                                         var x = c ? 1 : 2;
                                         int[] z = c ? [1] : [2];
                                         var i = arr[^a];
                                         var r1 = arr[a..b];
                                         var r2 = arr[..b];
                                         var r3 = arr[1..2];
                                         var s = a switch { 1 => 1, _ => 2 };
                                         var w1 = GetR() with { };
                                         var w2 = new R() with { };
                                         a++;
                                         xs[0]--;
                                         var n = Get()!.Length;
                                     }
                                 }

                                 record R;
                                 """;

        await Verify(testCode, fixedCode, static test => test.SolutionTransforms.Add(ApplyNullableAnnotationsToTestProject));
    }

    /// <summary>
    /// Verifies the specification example: parentheses around a name as the operand of a prefix <c>&amp;</c> or
    /// <c>*</c> are reported and fixed, compiled with unsafe code allowed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundTheOperandOfAddressOfAndIndirectionAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    unsafe void M(int a, int* p)
                                    {
                                        int* q = &{|RH3002:(a)|};
                                        int v = *{|RH3002:(p)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     unsafe void M(int a, int* p)
                                     {
                                         int* q = &a;
                                         int v = *p;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies parentheses around a method group as the operand of a prefix <c>&amp;</c> that creates a function pointer are
    /// reported and fixed, compiled with unsafe code allowed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundAMethodGroupAsTheOperandOfAddressOfAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    static void N()
                                    {
                                    }

                                    unsafe void M()
                                    {
                                        delegate*<void> f = &{|RH3002:(N)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     static void N()
                                     {
                                     }

                                     unsafe void M()
                                     {
                                         delegate*<void> f = &N;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies parentheses around other content than a primary expression as the operand of a prefix <c>*</c>, compiled
    /// with unsafe code allowed, are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundOtherContentAsTheOperandOfIndirectionAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    unsafe void M(int* p, int* r, bool c)
                                    {
                                        int v = *(p + 1);
                                        int w = *(c ? p : r);
                                    }
                                }
                                """;

        await Verify(testCode, static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies the specification example: parentheses around other content than a primary expression as the condition
    /// of a conditional expression, the operand of a prefix <c>^</c>, the left operand of a range, and the expression in
    /// front of <c>switch</c> and <c>with</c> are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundOtherContentInTheRemainingOperatorPositionsAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b, int[] arr, R r)
                                    {
                                        var x = (a > 0) ? 1 : 2;
                                        var i = arr[^(a + 1)];
                                        var r1 = arr[(a + 1)..b];
                                        var r2 = arr[(^1)..];
                                        var t = (a + b) switch { 1 => 1, _ => 2 };
                                        var w = (r!) with { };
                                    }
                                }

                                record R;
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies parentheses around other content than a primary expression as the right operand of a range, the operand
    /// of a postfix <c>!</c>, the condition of a conditional expression, and the expression in front of <c>switch</c>
    /// and <c>with</c> are not reported: a binary, a unary, a conditional, an <c>is</c>, a conditional access, and a
    /// postfix expression
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundOtherContentInFrontOfAPostfixOperatorAndBehindARangeAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b, int[] arr, object o, string? s, R r, R q, bool c)
                                    {
                                        var r1 = arr[a..(b + 1)];
                                        var r2 = arr[..(-b)];
                                        var r3 = arr[(^a)..(^b)];
                                        var n = (s?.Length)!;
                                        var x = (o is int) ? 1 : 2;
                                        var y = (!c) ? 1 : 2;
                                        var t = (s?.Length) switch { _ => 1 };
                                        var u = (a++) switch { _ => 1 };
                                        var w = (c ? r : q) with { };
                                    }
                                }

                                record R;
                                """;

        await Verify(testCode, static test => test.SolutionTransforms.Add(ApplyNullableAnnotationsToTestProject));
    }

    /// <summary>
    /// Verifies the condition of a conditional expression is reported and fixed while the parentheses around its branches
    /// stay
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-001")]
    public async Task OnlyTheConditionOfAConditionalExpressionIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, int a, int b)
                                    {
                                        var x = {|RH3002:(c)|} ? (a) : (b);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool c, int a, int b)
                                     {
                                         var x = c ? (a) : (b);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that in a conditional expression whose condition is a conditional expression, and in a <c>switch</c>
    /// expression in front of another, the inner pair is reported and fixed while the pair around the inner expression
    /// stays, and that the operand of a postfix <c>++</c> inside an element access is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesInsideAnOperatorPositionOfTheSameKindAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, bool d, bool e, int a, int b, int i, int[] arr)
                                    {
                                        var x = ({|RH3002:(c)|} ? d : e) ? 1 : 2;
                                        var s = ({|RH3002:(a)|} switch { _ => b }) switch { _ => 1 };
                                        var v = arr[{|RH3002:(i)|}++];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool c, bool d, bool e, int a, int b, int i, int[] arr)
                                     {
                                         var x = (c ? d : e) ? 1 : 2;
                                         var s = (a switch { _ => b }) switch { _ => 1 };
                                         var v = arr[i++];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that of two pairs around a primary expression in front of <c>?</c> and as the operand of a postfix
    /// <c>++</c>, both are reported and removed in one Fix All iteration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task NestedParenthesesAroundAPrimaryExpressionInTheRemainingOperatorPositionsAreAllReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, int a)
                                    {
                                        var x = {|RH3002:({|RH3002:(c)|})|} ? 1 : 2;
                                        {|RH3002:({|RH3002:(a)|})|}++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool c, int a)
                                     {
                                         var x = c ? 1 : 2;
                                         a++;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, static config => config.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies that of two pairs around other content than a primary expression in front of <c>?</c>, <c>switch</c>, and
    /// a range's <c>..</c>, the outermost stays and the inner pair is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-006")]
    public async Task NestedParenthesesAroundOtherContentInTheRemainingOperatorPositionsKeepTheOutermostPair()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b, int[] arr)
                                    {
                                        var x = ({|RH3002:(a > 0)|}) ? 1 : 2;
                                        var s = ({|RH3002:(a + b)|}) switch { _ => 1 };
                                        var r = arr[({|RH3002:(a + 1)|})..b];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int b, int[] arr)
                                     {
                                         var x = (a > 0) ? 1 : 2;
                                         var s = (a + b) switch { _ => 1 };
                                         var r = arr[(a + 1)..b];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: two pairs around a name in front of <c>with</c> and of a postfix <c>!</c> are
    /// not reported, because removing either pair would leave a cast
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-004")]
    public async Task TwoPairsAroundANameInFrontOfWithAndOfASuppressionAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(string? s, R r)
                                    {
                                        var w = ((r)) with { };
                                        var n = ((s))!.Length;
                                    }
                                }

                                record R;
                                """;

        await Verify(testCode, static test => test.SolutionTransforms.Add(ApplyNullableAnnotationsToTestProject));
    }

    /// <summary>
    /// Verifies the specification example: around a member access whose receiver is a pair, in front of <c>with</c> and of
    /// a postfix <c>!</c>, the outer pair is reported first and the inner pair in the next pass, so Fix All takes two
    /// iterations
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task ParenthesesAroundAMemberAccessOfAPairInFrontOfWithAndOfASuppressionAreReportedInTwoPasses()
    {
        await Verify(ReceiverChainSource,
                     ReceiverChainFixedSource,
                     static config =>
                            {
                                config.SolutionTransforms.Add(ApplyNullableAnnotationsToTestProject);
                                config.NumberOfIncrementalIterations = 4;
                                config.NumberOfFixAllIterations = 2;
                            });
    }

    /// <summary>
    /// Verifies the specification example: the single fixes of the first pass leave the inner pairs, which the second pass
    /// reports and fixes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-004")]
    public async Task TheFirstPassOverAMemberAccessOfAPairLeavesTheInnerPairToTheSecondPass()
    {
        // The first fix in document order removes the outer pair in front of with; the second fix is applied to the outer
        // pair in front of the suppression, because the inner pair in front of with is reported by then and comes first
        var firstFix = await ApplyCodeFixAsync(RemoveMarkup(ReceiverChainSource));
        var secondFix = await TryApplyCodeFixAtAsync(firstFix,
                                                     RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId,
                                                     static root => root.DescendantNodes()
                                                                        .OfType<ParenthesizedExpressionSyntax>()
                                                                        .Single(parenthesizedExpression => parenthesizedExpression.ToString()
                                                                                                           == "((_t)._s)")
                                                                        .GetLocation());

        Assert.AreEqual(RemoveMarkup(ReceiverChainFirstPassSource), secondFix);

        await Verify(ReceiverChainFirstPassSource,
                     ReceiverChainFixedSource,
                     static test => test.SolutionTransforms.Add(ApplyNullableAnnotationsToTestProject));
    }

    /// <summary>
    /// Verifies parentheses around an invocation that spans two lines in front of <c>switch</c> and of <c>?</c> are
    /// reported and fixed, and the line break inside them stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-008")]
    public async Task MultiLineParenthesesInTheRemainingOperatorPositionsAreReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    static int F(int x, int y) => x;

                                    static bool G(int x, int y) => true;

                                    void M(int a)
                                    {
                                        var s = {|RH3002:(F(a,
                                                   a))|} switch { _ => 1 };
                                        var x = {|RH3002:(G(a,
                                                   a))|} ? 1 : 2;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     static int F(int x, int y) => x;

                                     static bool G(int x, int y) => true;

                                     void M(int a)
                                     {
                                         var s = F(a,
                                                    a) switch { _ => 1 };
                                         var x = G(a,
                                                    a) ? 1 : 2;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Compiles the test project in a nullable annotations context, so the <c>string?</c> of the specification examples
    /// compiles
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <returns>Solution</returns>
    private static Solution ApplyNullableAnnotationsToTestProject(Solution solution, ProjectId projectId)
    {
        return solution.WithProjectCompilationOptions(projectId,
                                                      ((CSharpCompilationOptions)solution.GetProject(projectId).CompilationOptions).WithNullableContextOptions(NullableContextOptions.Annotations));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b, int c)
                                    {
                                        {|#0:(a)|}++;
                                        {|#1:(b)|}--;
                                        {|#2:(c)|}++;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int b, int c)
                                     {
                                         a++;
                                         b--;
                                         c++;
                                     }
                                 }
                                 """;

        // Three operands of postfix operators in one method are fixed together
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}