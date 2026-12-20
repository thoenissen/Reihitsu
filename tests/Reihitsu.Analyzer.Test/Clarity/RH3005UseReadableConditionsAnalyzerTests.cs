using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3005UseReadableConditionsAnalyzer"/> and <see cref="RH3005UseReadableConditionsCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH3005UseReadableConditionsAnalyzerTests : BatchCodeFixTestsBase<RH3005UseReadableConditionsAnalyzer, RH3005UseReadableConditionsCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying Yoda conditions with less-than operator are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-001")]
    [Requirement("RH3005-003")]
    [Requirement("RH3005-004")]
    public async Task YodaConditionWithLessThanIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(int count)
                                    {
                                        return 0 {|#0:<|} count;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public bool Run(int count)
                                     {
                                         return count > 0;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Yoda conditions with greater-than operator are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-001")]
    [Requirement("RH3005-003")]
    [Requirement("RH3005-004")]
    public async Task YodaConditionWithGreaterThanIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(int count)
                                    {
                                        return 100 {|#0:>|} count;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public bool Run(int count)
                                     {
                                         return count < 100;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Yoda conditions with equality operator are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-001")]
    [Requirement("RH3005-003")]
    [Requirement("RH3005-004")]
    public async Task YodaConditionWithEqualsIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(string input)
                                    {
                                        return null {|#0:==|} input;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public bool Run(string input)
                                     {
                                         return input == null;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Yoda conditions with not-equals operator are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-001")]
    [Requirement("RH3005-003")]
    [Requirement("RH3005-004")]
    public async Task YodaConditionWithNotEqualsIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(int value)
                                    {
                                        return 0 {|#0:!=|} value;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public bool Run(int value)
                                     {
                                         return value != 0;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Yoda conditions with less-than-or-equal operator are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-001")]
    [Requirement("RH3005-003")]
    [Requirement("RH3005-004")]
    public async Task YodaConditionWithLessThanOrEqualIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(int count)
                                    {
                                        return 5 {|#0:<=|} count;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public bool Run(int count)
                                     {
                                         return count >= 5;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Yoda conditions with greater-than-or-equal operator are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-001")]
    [Requirement("RH3005-003")]
    [Requirement("RH3005-004")]
    public async Task YodaConditionWithGreaterThanOrEqualIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(int count)
                                    {
                                        return 10 {|#0:>=|} count;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public bool Run(int count)
                                     {
                                         return count <= 10;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Yoda conditions with const fields are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-001")]
    [Requirement("RH3005-003")]
    [Requirement("RH3005-004")]
    public async Task YodaConditionWithConstFieldIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private const int MaxValue = 100;

                                    public bool Run(int count)
                                    {
                                        return MaxValue {|#0:>|} count;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private const int MaxValue = 100;

                                     public bool Run(int count)
                                     {
                                         return count < MaxValue;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Yoda conditions with static readonly fields are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-001")]
    [Requirement("RH3005-003")]
    [Requirement("RH3005-004")]
    public async Task YodaConditionWithStaticReadonlyFieldIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    private static readonly int MinValue = 0;

                                    public bool Run(int count)
                                    {
                                        return MinValue {|#0:<|} count;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     private static readonly int MinValue = 0;

                                     public bool Run(int count)
                                     {
                                         return count > MinValue;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying Yoda conditions with default expressions are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-001")]
    [Requirement("RH3005-003")]
    [Requirement("RH3005-004")]
    public async Task YodaConditionWithDefaultExpressionIsReportedAndFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(string input)
                                    {
                                        return default(string) {|#0:==|} input;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public bool Run(string input)
                                     {
                                         return input == default(string);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying normal (non-Yoda) conditions are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-002")]
    public async Task NormalConditionIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(int count)
                                    {
                                        return count > 0;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying comparisons between two constants are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-002")]
    public async Task ConstantToConstantComparisonIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run()
                                    {
                                        return 5 > 3;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying comparisons between two variables are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-002")]
    public async Task VariableToVariableComparisonIsNotReported()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(int left, int right)
                                    {
                                        return left > right;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying that no fix is offered when swapping the operands would require a user-defined operator overload that
    /// does not exist, which would produce non-compiling output
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-005")]
    public async Task AsymmetricUserDefinedOperatorWithoutMirrorIsNotFixed()
    {
        const string testCode = """
                                public class MyType
                                {
                                    public static bool operator <(int left, MyType right)
                                    {
                                        return true;
                                    }

                                    public static bool operator >(int left, MyType right)
                                    {
                                        return false;
                                    }
                                }

                                public class Test
                                {
                                    public bool Run(MyType value)
                                    {
                                        return 5 < value;
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode, RH3005UseReadableConditionsAnalyzer.DiagnosticId, FirstComparisonOperatorLocation);

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that no fix is offered when the mirrored user-defined operator exists but is not the mirror of the
    /// original, which would silently change behavior
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-005")]
    public async Task AsymmetricUserDefinedOperatorWithUnrelatedMirrorIsNotFixed()
    {
        const string testCode = """
                                public class MyType
                                {
                                    public static bool operator <(int left, MyType right)
                                    {
                                        return true;
                                    }

                                    public static bool operator >(int left, MyType right)
                                    {
                                        return false;
                                    }

                                    public static bool operator <(MyType left, int right)
                                    {
                                        return false;
                                    }

                                    public static bool operator >(MyType left, int right)
                                    {
                                        return true;
                                    }
                                }

                                public class Test
                                {
                                    public bool Run(MyType value)
                                    {
                                        return 5 < value;
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode, RH3005UseReadableConditionsAnalyzer.DiagnosticId, FirstComparisonOperatorLocation);

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that the fix is still offered for built-in comparison operators
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-004")]
    [Requirement("RH3005-005")]
    public async Task BuiltInComparisonIsStillFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(int count)
                                    {
                                        return 0 < count;
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode, RH3005UseReadableConditionsAnalyzer.DiagnosticId, FirstComparisonOperatorLocation);

        Assert.HasCount(1, actions);
    }

    /// <summary>
    /// Verifying that no fix is offered when an operand is dynamic, because the comparison operator is rebound at
    /// runtime and the mirrored operator is not guaranteed to exist or match
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-005")]
    public async Task DynamicOperandIsNotFixed()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(dynamic value)
                                    {
                                        return 5 < value;
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode, RH3005UseReadableConditionsAnalyzer.DiagnosticId, FirstComparisonOperatorLocation);

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that no fix is offered for a user-defined equality operator, because its commutativity cannot be
    /// verified statically and swapping the operands could silently change behavior
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-005")]
    public async Task UserDefinedEqualityOperatorIsNotFixed()
    {
        const string testCode = """
                                public struct MyType
                                {
                                    public static bool operator ==(MyType left, MyType right)
                                    {
                                        return true;
                                    }

                                    public static bool operator !=(MyType left, MyType right)
                                    {
                                        return false;
                                    }
                                }

                                public class Test
                                {
                                    public bool Run(MyType value)
                                    {
                                        return default(MyType) == value;
                                    }
                                }
                                """;

        var actions = await GetCodeFixActionsAsync(testCode, RH3005UseReadableConditionsAnalyzer.DiagnosticId, FirstComparisonOperatorLocation);

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that a documentation comment inside the condition keeps the fix from being offered. The swap
    /// reparses both operands without their trivia, so offering the fix would delete the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-006")]
    public async Task DocumentationCommentedYodaConditionIsNotOfferedACodeFix()
    {
        const string codeFixData = """
                                   public class Test
                                   {
                                       public bool Run(int count)
                                       {
                                           return 0 < /** The counter. */ count;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH3005UseReadableConditionsAnalyzer.DiagnosticId,
                                                   root => root.DescendantNodes()
                                                               .OfType<BinaryExpressionSyntax>()
                                                               .First()
                                                               .GetLocation());

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifying that a documentation comment on the member itself does not block the fix. It sits in the leading
    /// trivia of the member, outside the comparison, so the swap cannot touch it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task DocumentedMemberWithYodaConditionIsFixedAndKeepsItsComment()
    {
        const string codeFixData = """
                                   public class Test
                                   {
                                       /// <summary>Checks the counter.</summary>
                                       public bool Run(int count)
                                       {
                                           return 0 < count;
                                       }
                                   }
                                   """;

        var fixedCode = await ApplyCodeFixAsync(codeFixData);

        Assert.Contains("/// <summary>Checks the counter.</summary>", fixedCode);
        Assert.Contains("return count > 0;", fixedCode);
    }

    /// <summary>
    /// Verifying that a comment written before the comparison does not withhold the code fix. The swap transplants
    /// the comparison's own outer trivia onto the replacement, so that comment is never crossed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-006")]
    public async Task VerifyCommentBeforeTheComparisonIsOfferedACodeFix()
    {
        const string codeFixData = """
                                   public class Test
                                   {
                                       public bool Run(int count)
                                       {
                                           return
                                               /* note */ 0 < count;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH3005UseReadableConditionsAnalyzer.DiagnosticId,
                                                   FirstComparisonOperatorLocation);

        Assert.IsNotEmpty(actions);

        var fixedCode = await ApplyCodeFixAsync(codeFixData);

        Assert.Contains("/* note */ count > 0;", fixedCode);
    }

    /// <summary>
    /// Verifying that a comment written inside the comparison still withholds the code fix, because the swap would
    /// relocate it relative to the operands
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-006")]
    public async Task VerifyCommentInsideTheComparisonWithholdsTheCodeFix()
    {
        const string codeFixData = """
                                   public class Test
                                   {
                                       public bool Run(int count)
                                       {
                                           return 0 < /* note */ count;
                                       }
                                   }
                                   """;

        var actions = await GetCodeFixActionsAsync(codeFixData,
                                                   RH3005UseReadableConditionsAnalyzer.DiagnosticId,
                                                   FirstComparisonOperatorLocation);

        Assert.IsEmpty(actions);
    }

    /// <summary>
    /// Verifies comparisons with a literal, a <c>const</c> field, a <c>static readonly</c> field, <c>null</c>, and a
    /// <c>default</c> expression on the left are reported on the operator and fixed with the mirrored operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-001")]
    [Requirement("RH3005-003")]
    [Requirement("RH3005-004")]
    public async Task ConstantLikeLeftOperandsAreReportedAndSwappedWithMirroredOperator()
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;
                                    static readonly int Min = 0;

                                    void M(int a, string s)
                                    {
                                        if (0 {|RH3005:<|} a) { }
                                        if (Max {|RH3005:==|} a) { }
                                        if (Min {|RH3005:>=|} a) { }
                                        if (null {|RH3005:==|} s) { }
                                        if (default(int) {|RH3005:!=|} a) { }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 10;
                                     static readonly int Min = 0;

                                     void M(int a, string s)
                                     {
                                         if (a > 0) { }
                                         if (a == Max) { }
                                         if (a <= Min) { }
                                         if (s == null) { }
                                         if (a != default(int)) { }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies comparisons with a value on the left, or with two constant-like operands, are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-002")]
    public async Task ComparisonsWithoutAConstantOnlyOnTheLeftAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 10;

                                    void M(int a, int b)
                                    {
                                        if (a < 0) { }
                                        if (a < b) { }
                                        if (Max > 0) { }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a comparison bound to a user-defined operator and a comparison with a <c>dynamic</c> operand are
    /// reported without a code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-005")]
    public async Task UserDefinedAndDynamicComparisonsAreReportedWithoutACodeFix()
    {
        const string testCode = """
                                class V
                                {
                                    public static bool operator ==(int a, V b) => true;
                                    public static bool operator !=(int a, V b) => false;
                                    public override bool Equals(object o) => false;
                                    public override int GetHashCode() => 0;
                                }

                                class C
                                {
                                    void M(V v, dynamic d)
                                    {
                                        if (1 {|RH3005:==|} v) { }
                                        if (0 {|RH3005:<|} d) { }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a built-in comparison whose swapped form would bind to a user-defined operator is reported without a
    /// code fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-005")]
    public async Task BuiltInComparisonWhoseMirrorBindsToAUserDefinedOperatorIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                class V
                                {
                                    public static implicit operator int(V v) => 0;
                                    public static bool operator <(V a, int b) => true;
                                    public static bool operator >(V a, int b) => true;
                                }

                                class C
                                {
                                    bool M(V v)
                                    {
                                        return 1 {|RH3005:<|} v;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a comment between the left operand and the operator keeps the diagnostic and withholds the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-006")]
    public async Task CommentBeforeTheOperatorIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (0 /* x */ {|RH3005:<|} a) { }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a comment in front of the comparison stays in front of the swapped comparison
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-004")]
    [Requirement("RH3005-006")]
    public async Task CommentInFrontOfTheComparisonStaysInFront()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a)
                                    {
                                        return /* x */ 0 {|RH3005:<|} a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int a)
                                     {
                                         return /* x */ a > 0;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a comparison whose left operand is an equality comparison of the same level is reported without a code
    /// fix, because the swapped comparison would group its operands differently
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-007")]
    public async Task ComparisonWithAComparisonOperandThatWouldRegroupIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool b)
                                    {
                                        if (1 == 1 {|RH3005:==|} b) { }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a comparison whose left operand is an inequality comparison of the same level is reported without a
    /// code fix, because the swapped comparison would group its operands differently
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-007")]
    public async Task ComparisonWithAnInequalityOperandThatWouldRegroupIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool b)
                                    {
                                        if (1 != 2 {|RH3005:==|} b) { }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a comparison whose right operand is a relational comparison is still fixed, because the swapped
    /// comparison groups its operands the same way
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-007")]
    public async Task ComparisonWithAComparisonOperandThatKeepsItsGroupingIsFixed()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a, int b)
                                    {
                                        return true {|RH3005:==|} a < b;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int a, int b)
                                     {
                                         return a < b == true;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a comparison whose left operand is a relational comparison of constants is still fixed, because the
    /// swapped comparison groups its operands the same way
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-007")]
    public async Task ComparisonWithARelationalLeftOperandThatKeepsItsGroupingIsFixed()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(bool b)
                                    {
                                        return 1 < 2 {|RH3005:==|} b;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(bool b)
                                     {
                                         return b == 1 < 2;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a constant-left comparison in an argument is reported without a code fix, because the <c>&lt;</c> the
    /// fix writes would, with the <c>&gt;</c> of the next argument, read as a generic invocation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-008")]
    public async Task ConstantLeftArgumentBeforeAGreaterThanArgumentIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 1;

                                    int G;
                                    int B;

                                    void M(bool x, bool y)
                                    {
                                    }

                                    void Run()
                                    {
                                        M(Max {|RH3005:>|} G, B > (7));
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a comparison with a <c>static readonly</c> left operand in an array initializer is reported without a
    /// code fix, because the <c>&lt;</c> the fix writes would, with the <c>&gt;</c> of the next element, read as a
    /// generic invocation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-008")]
    public async Task StaticReadonlyLeftElementBeforeAGreaterThanElementIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    static readonly int Min = 1;
                                    int G;
                                    int B;

                                    void Run()
                                    {
                                        var a = new[] { Min {|RH3005:>|} G, B > (7) };
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a literal-left comparison in an argument is reported without a code fix, because the <c>&gt;</c> the
    /// fix
    /// writes would, with the <c>&lt;</c> of the previous argument, read as a generic invocation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-008")]
    public async Task LiteralLeftArgumentAfterALessThanArgumentIsReportedWithoutACodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    int G;
                                    int A;
                                    int B;

                                    void M(bool x, bool y)
                                    {
                                    }

                                    void Run()
                                    {
                                        M(G < A, (7) {|RH3005:<|} B);
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies a constant-left comparison in an argument is still fixed where the <c>&lt;</c> the fix writes and the
    /// <c>&gt;</c> of the next argument still read as comparisons
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-008")]
    public async Task ConstantLeftArgumentWhoseSwapStillReadsAsAComparisonIsFixed()
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 1;

                                    int G;
                                    int B;

                                    void M(bool x, bool y)
                                    {
                                    }

                                    void Run()
                                    {
                                        M(Max {|RH3005:>|} G, B > 7);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 1;

                                     int G;
                                     int B;

                                     void M(bool x, bool y)
                                     {
                                     }

                                     void Run()
                                     {
                                         M(G < Max, B > 7);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a constant-left comparison in an argument is fixed where the next argument compares with <c>&gt;=</c>,
    /// so the <c>&lt;</c> the fix writes still reads as a comparison
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-008")]
    public async Task ConstantLeftArgumentBeforeAGreaterThanOrEqualArgumentIsFixed()
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 1;

                                    int G;
                                    int B;

                                    void M(bool x, bool y)
                                    {
                                    }

                                    void Run()
                                    {
                                        M(Max {|RH3005:>|} G, B >= (7));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 1;

                                     int G;
                                     int B;

                                     void M(bool x, bool y)
                                     {
                                     }

                                     void Run()
                                     {
                                         M(G < Max, B >= (7));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a constant-left comparison against an addition in an argument is fixed where the next argument compares
    /// with <c>&gt;</c> against a parenthesized value, so the <c>&lt;</c> the fix writes still reads as a comparison
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-008")]
    public async Task ConstantLeftArgumentWithAnAdditionBeforeAGreaterThanArgumentIsFixed()
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 1;

                                    int G;
                                    int B;

                                    void M(bool x, bool y)
                                    {
                                    }

                                    void Run()
                                    {
                                        M(Max {|RH3005:>|} G + 1, B > (7));
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 1;

                                     int G;
                                     int B;

                                     void M(bool x, bool y)
                                     {
                                     }

                                     void Run()
                                     {
                                         M(G + 1 < Max, B > (7));
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies Fix All leaves a comparison whose swap would read as a generic name as written and reported, and fixes
    /// the other comparisons of the document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-008")]
    public async Task FixAllLeavesAComparisonThatWouldReadAsAGenericNameReported()
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 1;

                                    int G;
                                    int B;

                                    void M(bool x, bool y)
                                    {
                                    }

                                    bool Run()
                                    {
                                        M(Max {|RH3005:>|} G, B > (7));

                                        return 0 {|RH3005:<|} G && 1 {|RH3005:==|} B;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 1;

                                     int G;
                                     int B;

                                     void M(bool x, bool y)
                                     {
                                     }

                                     bool Run()
                                     {
                                         M(Max {|RH3005:>|} G, B > (7));

                                         return G > 0 && B == 1;
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         // The diagnostics whose fix is withheld stay and are marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies Fix All decides each swap on the code the fixes in front of it produce: of two swaps that are each safe
    /// alone, the one that would complete a generic reading stays reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-008")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllLeavesTheComparisonThatWouldCompleteAGenericReadingReported()
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 1;

                                    int G;
                                    int B;

                                    void M(bool x, bool y)
                                    {
                                    }

                                    void Run()
                                    {
                                        M(Max {|RH3005:>|} G, (7) {|RH3005:<|} B);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 1;

                                     int G;
                                     int B;

                                     void M(bool x, bool y)
                                     {
                                     }

                                     void Run()
                                     {
                                         M(G < Max, (7) {|RH3005:<|} B);
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         // The diagnostic whose fix is withheld once the fixes in front of it have run stays and is marked
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies Fix All swaps every comparison when the code the swaps write together still reads as comparisons
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-008")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllSwapsComparisonsThatTogetherStillReadAsComparisons()
    {
        const string testCode = """
                                class C
                                {
                                    const int Max = 1;

                                    int G;
                                    int B;

                                    void M(bool x, bool y)
                                    {
                                    }

                                    void Run()
                                    {
                                        M(Max {|RH3005:>|} G, 7 {|RH3005:<|} B);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     const int Max = 1;

                                     int G;
                                     int B;

                                     void M(bool x, bool y)
                                     {
                                     }

                                     void Run()
                                     {
                                         M(G < Max, B > 7);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies one Fix All application swaps a comparison nested in an operand of another one: the outer fix moves the
    /// inner comparison, and the same application swaps it where it now stands
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllSwapsAComparisonNestedInTheOperandOfAnotherInTheSameApplication()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var b = 1 {|RH3005:<|} (1 {|RH3005:<|} x ? 2 : 3);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         var b = (x > 1 ? 2 : 3) > 1;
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
    /// Verifies one Fix All application swaps an equality and a comparison nested in its operand
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllSwapsAComparisonNestedInTheOperandOfAnEqualityInTheSameApplication()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int x)
                                    {
                                        var b = 2 {|RH3005:==|} (3 {|RH3005:>|} x ? 4 : 5);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int x)
                                     {
                                         var b = (x < 3 ? 4 : 5) == 2;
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
    /// Verifies that a constant on the left of a comparison in an <c>#if</c> condition in front of the closing brace
    /// of a class with a primary constructor is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-001")]
    [Requirement("RH3005-003")]
    public async Task ConstantOnLeftInIfConditionInFrontOfClosingBraceOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                public class Service(int value)
                                {
                                    public int Value => value;
                                #if true {|#0:==|} A
                                #endif
                                }
                                """;

        await Verify(testData, Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a constant on the left of a comparison in an <c>#if</c> condition in front of a class with a
    /// primary constructor is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3005-001")]
    [Requirement("RH3005-003")]
    public async Task ConstantOnLeftInIfConditionInFrontOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                #if true {|#0:==|} A
                                #endif
                                public class Service(int value)
                                {
                                    public int Value => value;
                                }
                                """;

        await Verify(testData, Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the fix of a comparison on the line after <c>return</c>, with a comment in front of it, keeps the line break in
    /// front of it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("RH3005-004")]
    public async Task FixOfCommentedComparisonOnTheNextLineKeepsTheLineBreakInFrontOfIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a, bool b)
                                    {
                                        return
                                            /* x */ 0 {|RH3005:<|} a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int a, bool b)
                                     {
                                         return
                                             /* x */ a > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix of a comparison behind a line that holds only a comment keeps the line break behind <c>return</c> and the
    /// one behind the comment, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("RH3005-004")]
    public async Task FixOfComparisonBehindACommentLineKeepsBothLineBreaksInFrontOfIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a, bool b)
                                    {
                                        return
                                            // c
                                            0 {|RH3005:<|} a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int a, bool b)
                                     {
                                         return
                                             // c
                                             a > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix of a comparison on the line after <c>&amp;&amp;</c>, with a comment in front of it, keeps the line break in
    /// front of it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("RH3005-004")]
    public async Task FixOfCommentedComparisonBehindALogicalOperatorKeepsTheLineBreakInFrontOfIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a, bool b)
                                    {
                                        return b &&
                                            /* x */ 0 {|RH3005:<|} a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int a, bool b)
                                     {
                                         return b &&
                                             /* x */ a > 0;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix of a comparison followed by a comment and a line break keeps the line break behind it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-006")]
    [Requirement("RH3005-004")]
    public async Task FixOfComparisonFollowedByACommentAndALineBreakKeepsTheLineBreakBehindIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(int a, bool b)
                                    {
                                        return 0 {|RH3005:<|} a /* x */ &&
                                            b;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(int a, bool b)
                                     {
                                         return a > 0 /* x */ &&
                                             b;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the location of the operator token of the first comparison expression in the syntax tree
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <returns>The operator token location</returns>
    private static Location FirstComparisonOperatorLocation(SyntaxNode root)
    {
        return root.DescendantNodes().OfType<BinaryExpressionSyntax>().First().OperatorToken.GetLocation();
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                public class Test
                                {
                                    public bool Run(int count, string name)
                                    {
                                        return 0 {|#0:<|} count && null {|#1:!=|} name;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Test
                                 {
                                     public bool Run(int count, string name)
                                     {
                                         return count > 0 && name != null;
                                     }
                                 }
                                 """;

        // Both operands of the same AND expression are swapped, so the two rewrites replace siblings of one parent node
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3005UseReadableConditionsAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}