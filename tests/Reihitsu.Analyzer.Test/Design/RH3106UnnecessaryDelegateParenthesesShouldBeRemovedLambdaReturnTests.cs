using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer"/> and <see cref="RH3106UnnecessaryDelegateParenthesesShouldBeRemovedCodeFixProvider"/> on anonymous methods returned by an anonymous function whose delegate target comes from the expressions around it, such as a conditional or a switch expression
/// </summary>
[TestClass]
public class RH3106UnnecessaryDelegateParenthesesShouldBeRemovedLambdaReturnTests : BatchCodeFixTestsBase<RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer, RH3106UnnecessaryDelegateParenthesesShouldBeRemovedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed under <c>object</c>, because the other branch gives the lambda
    /// its target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        object x = b ? () => delegate {|RH3106:()|} { } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         object x = b ? () => delegate { } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed under <c>object</c> with LF and with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixedUnderEachLineEnding()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        object x = b ? () => delegate {|RH3106:()|} { } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         object x = b ? () => delegate { } : fs;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed under <see cref="System.Delegate"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderDelegateIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        Delegate x = b ? () => delegate {|RH3106:()|} { } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         Delegate x = b ? () => delegate { } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed under <see cref="System.MulticastDelegate"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderMulticastDelegateIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        MulticastDelegate x = b ? () => delegate {|RH3106:()|} { } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         MulticastDelegate x = b ? () => delegate { } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed under <see cref="System.ICloneable"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderAnInterfaceIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        ICloneable x = b ? () => delegate {|RH3106:()|} { } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         ICloneable x = b ? () => delegate { } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed in a cast to <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInACastToObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        var x = (object)(b ? () => delegate {|RH3106:()|} { } : fs);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         var x = (object)(b ? () => delegate { } : fs);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as the argument of a method whose only overload takes
    /// <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchAsAnObjectArgumentIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static void Run(object o)
                                    {
                                    }

                                    void M(bool b, Func<Action> fs)
                                    {
                                        Run(b ? () => delegate {|RH3106:()|} { } : fs);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     static void Run(object o)
                                     {
                                     }

                                     void M(bool b, Func<Action> fs)
                                     {
                                         Run(b ? () => delegate { } : fs);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as an element of an array creation of <c>object</c> elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAnObjectArrayIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        var x = new object[] { b ? () => delegate {|RH3106:()|} { } : fs };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         var x = new object[] { b ? () => delegate { } : fs };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as an element of an implicitly typed array creation with an
    /// <c>object</c> element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        var x = new[] { b ? () => delegate {|RH3106:()|} { } : fs, new object() };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         var x = new[] { b ? () => delegate { } : fs, new object() };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as an element of an implicitly typed array creation with an
    /// <see cref="System.ICloneable"/> element
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAnImplicitlyTypedArrayWithAnInterfaceElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        var x = new[] { b ? () => delegate {|RH3106:()|} { } : fs, (ICloneable)null };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         var x = new[] { b ? () => delegate { } : fs, (ICloneable)null };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as an element of a collection expression of <c>object</c>
    /// elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAnObjectCollectionExpressionIsReportedAndFixed()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        List<object> x = [b ? () => delegate {|RH3106:()|} { } : fs];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         List<object> x = [b ? () => delegate { } : fs];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as an <c>object</c> element of a tuple
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInATupleElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        (object, int) x = (b ? () => delegate {|RH3106:()|} { } : fs, 1);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         (object, int) x = (b ? () => delegate { } : fs, 1);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as the argument of a generic method whose type argument is
    /// <c>object</c> and written explicitly
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchAsAnArgumentWithAnExplicitTypeArgumentIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static T Id<T>(T t) => t;

                                    void M(bool b, Func<Action> fs)
                                    {
                                        var x = Id<object>(b ? () => delegate {|RH3106:()|} { } : fs);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     static T Id<T>(T t) => t;

                                     void M(bool b, Func<Action> fs)
                                     {
                                         var x = Id<object>(b ? () => delegate { } : fs);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is the second branch of a conditional expression whose
    /// first branch has a delegate type is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedFirstBranchUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        object x = b ? fs : () => delegate {|RH3106:()|} { };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         object x = b ? fs : () => delegate { };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is an arm of a switch expression whose other arm has a
    /// delegate type is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInASwitchArmWithAFuncTypedOtherArmUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int i, Func<Action> fs)
                                    {
                                        object x = i switch { 1 => () => delegate {|RH3106:()|} { }, _ => fs };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int i, Func<Action> fs)
                                     {
                                         object x = i switch { 1 => () => delegate { }, _ => fs };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is the last arm of a switch expression whose first arm
    /// has a delegate type is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInTheLastSwitchArmWithAFuncTypedFirstArmUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int i, Func<Action> fs)
                                    {
                                        object x = i switch { 1 => fs, _ => () => delegate {|RH3106:()|} { } };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int i, Func<Action> fs)
                                     {
                                         object x = i switch { 1 => fs, _ => () => delegate { } };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in the <see langword="return"/> statement of a block-bodied lambda that is a branch
    /// of a conditional expression whose other branch has a delegate type is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task ReturnStatementOfABlockBodiedLambdaInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        object x = b ? () => { return delegate {|RH3106:()|} { }; } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         object x = b ? () => { return delegate { }; } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in the <see langword="return"/> statement of a block-bodied lambda that is an arm
    /// of a switch expression whose other arm has a delegate type is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task ReturnStatementOfABlockBodiedLambdaInASwitchArmWithAFuncTypedOtherArmUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int i, Func<Action> fs)
                                    {
                                        object x = i switch { 1 => () => { return delegate {|RH3106:()|} { }; }, _ => fs };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int i, Func<Action> fs)
                                     {
                                         object x = i switch { 1 => () => { return delegate { }; }, _ => fs };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda nested in a lambda that is a branch of a conditional
    /// expression whose other branch has the type <c>Func&lt;Func&lt;Action&gt;&gt;</c> is reported and fixed under
    /// <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnOfANestedLambdaInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Func<Action>> ffs)
                                    {
                                        object x = b ? () => () => delegate {|RH3106:()|} { } : ffs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Func<Action>> ffs)
                                     {
                                         object x = b ? () => () => delegate { } : ffs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by an anonymous method with a parameter that is a branch of a conditional
    /// expression whose other branch has the type <c>Func&lt;int, Action&gt;</c> is reported and fixed under
    /// <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task ReturnOfAnAnonymousMethodWithAParameterInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<int, Action> fis)
                                    {
                                        object x = b ? delegate (int p) { return delegate {|RH3106:()|} { }; } : fis;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<int, Action> fis)
                                     {
                                         object x = b ? delegate (int p) { return delegate { }; } : fis;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed under <c>object</c> where the lambda stands in parentheses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task ParenthesizedLambdaInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        object x = b ? (() => delegate {|RH3106:()|} { }) : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         object x = b ? (() => delegate { }) : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed under <c>object</c> where the lambda's body stands in
    /// parentheses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task ParenthesizedLambdaBodyInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        object x = b ? () => (delegate {|RH3106:()|} { }) : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         object x = b ? () => (delegate { }) : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a <see langword="static"/> lambda that is a branch of a conditional
    /// expression whose other branch is a cast to a delegate type is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task StaticLambdaReturnInAConditionalWithACastOtherBranchUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b)
                                    {
                                        object x = b ? static () => delegate {|RH3106:()|} { } : (Func<Action>)null;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b)
                                     {
                                         object x = b ? static () => delegate { } : (Func<Action>)null;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch is a lambda cast to a delegate type is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithACastLambdaOtherBranchUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        object x = b ? () => delegate {|RH3106:()|} { } : (Func<Action>)(() => a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action a)
                                     {
                                         object x = b ? () => delegate { } : (Func<Action>)(() => a);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed where that conditional is a branch of another conditional under
    /// <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalNestedInAConditionalUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        object x = b ? (b ? () => delegate {|RH3106:()|} { } : fs) : null;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         object x = b ? (b ? () => delegate { } : fs) : null;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an <see langword="async"/> anonymous method returned by a lambda that is a branch of a conditional
    /// expression whose other branch has a delegate type is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AsyncAnonymousMethodReturnedByALambdaInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b)
                                    {
                                        object x = b ? () => async delegate {|RH3106:()|} { await System.Threading.Tasks.Task.Yield(); } : (Func<Func<System.Threading.Tasks.Task>>)null;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b)
                                     {
                                         object x = b ? () => async delegate { await System.Threading.Tasks.Task.Yield(); } : (Func<Func<System.Threading.Tasks.Task>>)null;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as the arrow body of a local function returning <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInALocalFunctionArrowBodyIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        object R() => b ? () => delegate {|RH3106:()|} { } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         object R() => b ? () => delegate { } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as the value assigned to an <c>object</c> local
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchAssignedToAnObjectLocalIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        object o;
                                        
                                        o = b ? () => delegate {|RH3106:()|} { } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         object o;
                                         
                                         o = b ? () => delegate { } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as the body of a lambda of type <c>Func&lt;object&gt;</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInTheBodyOfAnObjectReturningLambdaIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        Func<object> g = () => b ? () => delegate {|RH3106:()|} { } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         Func<object> g = () => b ? () => delegate { } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in the <see langword="return"/> statement of a block-bodied lambda that is a branch
    /// of a conditional expression whose other branch has a delegate type, spread over several lines, is reported and
    /// fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task MultiLineLambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        object o = b
                                            ? () =>
                                            {
                                                return delegate {|RH3106:()|}
                                                {
                                                };
                                            }
                                            : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         object o = b
                                             ? () =>
                                             {
                                                 return delegate
                                                 {
                                                 };
                                             }
                                             : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in the <see langword="return"/> statement of a block-bodied lambda that is a branch
    /// of a conditional expression whose other branch has a delegate type, spread over several lines, is reported and
    /// fixed under <c>object</c> with LF and with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task MultiLineLambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixedUnderEachLineEnding()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        object o = b
                                            ? () =>
                                            {
                                                return delegate {|RH3106:()|}
                                                {
                                                };
                                            }
                                            : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         object o = b
                                             ? () =>
                                             {
                                                 return delegate
                                                 {
                                                 };
                                             }
                                             : fs;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\r\n");
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed in the <see langword="return"/> statement of a method returning
    /// <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAReturnStatementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    object M(bool b, Func<Action> fs)
                                    {
                                        return b ? () => delegate {|RH3106:()|} { } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     object M(bool b, Func<Action> fs)
                                     {
                                         return b ? () => delegate { } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed in a <see langword="yield"/> <see langword="return"/> statement
    /// of an iterator of <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAYieldReturnStatementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    IEnumerable<object> M(bool b, Func<Action> fs)
                                    {
                                        yield return b ? () => delegate {|RH3106:()|} { } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     IEnumerable<object> M(bool b, Func<Action> fs)
                                     {
                                         yield return b ? () => delegate { } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as the expression body of a method returning <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAnExpressionBodiedMethodIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    object M(bool b, Func<Action> fs) => b ? () => delegate {|RH3106:()|} { } : fs;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     object M(bool b, Func<Action> fs) => b ? () => delegate { } : fs;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed in an interpolation hole
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAnInterpolationHoleIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    string M(bool b, Func<Action> fs) => $"{(b ? () => delegate {|RH3106:()|} { } : fs)}";
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     string M(bool b, Func<Action> fs) => $"{(b ? () => delegate { } : fs)}";
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch is a cast to a delegate type is reported and fixed in the initializer of an <c>object</c> field
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithACastOtherBranchInAFieldInitializerIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    object f = true ? () => delegate {|RH3106:()|} { } : (Func<Action>)null;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     object f = true ? () => delegate { } : (Func<Action>)null;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch is a cast to a delegate type is reported and fixed in the initializer of an <c>object</c> property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithACastOtherBranchInAPropertyInitializerIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    object P { get; } = DateTime.Now.Second > 1 ? () => delegate {|RH3106:()|} { } : (Func<Action>)null;
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     object P { get; } = DateTime.Now.Second > 1 ? () => delegate { } : (Func<Action>)null;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed under <c>var</c>, where the conditional takes the other
    /// branch's type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderVarIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        var x = b ? () => delegate {|RH3106:()|} { } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         var x = b ? () => delegate { } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is the second branch of a conditional expression whose
    /// first branch has a delegate type is reported and fixed under <c>var</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedFirstBranchUnderVarIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        var x = b ? fs : () => delegate {|RH3106:()|} { };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         var x = b ? fs : () => delegate { };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is an arm of a switch expression whose other arm has a
    /// delegate type is reported and fixed under <c>var</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInASwitchArmWithAFuncTypedOtherArmUnderVarIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int i, Func<Action> fs)
                                    {
                                        var x = i switch { 1 => () => delegate {|RH3106:()|} { }, _ => fs };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int i, Func<Action> fs)
                                     {
                                         var x = i switch { 1 => () => delegate { }, _ => fs };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda nested in a lambda that is a branch of a conditional
    /// expression whose other branch has the type <c>Func&lt;Func&lt;Action&gt;&gt;</c> is reported and fixed under
    /// <c>var</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnOfANestedLambdaInAConditionalWithAFuncTypedOtherBranchUnderVarIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Func<Action>> ffs)
                                    {
                                        var x = b ? () => () => delegate {|RH3106:()|} { } : ffs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Func<Action>> ffs)
                                     {
                                         var x = b ? () => () => delegate { } : ffs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by an anonymous method with a parameter that is a branch of a conditional
    /// expression whose other branch has the type <c>Func&lt;int, Action&gt;</c> is reported and fixed under <c>var</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task ReturnOfAnAnonymousMethodWithAParameterInAConditionalWithAFuncTypedOtherBranchUnderVarIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<int, Action> fis)
                                    {
                                        var x = b ? delegate (int p) { return delegate {|RH3106:()|} { }; } : fis;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<int, Action> fis)
                                     {
                                         var x = b ? delegate (int p) { return delegate { }; } : fis;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in the <see langword="return"/> statement of a block-bodied lambda that is a branch
    /// of a conditional expression whose other branch has a delegate type is reported and fixed under <c>var</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task ReturnStatementOfABlockBodiedLambdaInAConditionalWithAFuncTypedOtherBranchUnderVarIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        var x = b ? () => { return delegate {|RH3106:()|} { }; } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         var x = b ? () => { return delegate { }; } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as the only element of an implicitly typed array creation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAOneElementImplicitlyTypedArrayIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        var x = new[] { b ? () => delegate {|RH3106:()|} { } : fs };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         var x = new[] { b ? () => delegate { } : fs };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed under the other branch's delegate type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderTheFuncTypeIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        Func<Action> x = b ? () => delegate {|RH3106:()|} { } : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         Func<Action> x = b ? () => delegate { } : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as the argument of a generic method whose type argument is
    /// inferred
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchAsAnInferredGenericArgumentIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static T Id<T>(T t) => t;

                                    void M(bool b, Func<Action> fs)
                                    {
                                        var x = Id(b ? () => delegate {|RH3106:()|} { } : fs);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     static T Id<T>(T t) => t;

                                     void M(bool b, Func<Action> fs)
                                     {
                                         var x = Id(b ? () => delegate { } : fs);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch has a delegate type is reported and fixed as the operand of an <see langword="is"/> type test
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAFuncTypedOtherBranchInATypeTestIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        var x = (b ? () => delegate {|RH3106:()|} { } : fs) is object;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         var x = (b ? () => delegate { } : fs) is object;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is the right operand of a null-coalescing expression
    /// whose left operand has a delegate type is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInACoalesceWithAFuncTypedLeftOperandUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Func<Action> fs)
                                    {
                                        object x = fs ?? (() => delegate {|RH3106:()|} { });
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Func<Action> fs)
                                     {
                                         object x = fs ?? (() => delegate { });
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a block-bodied lambda that also returns an expression of a delegate
    /// type is reported and fixed under <c>object</c>, because that return gives the lambda its return type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedNextToADelegateTypedReturnUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        object x = () => { if (b) return delegate {|RH3106:()|} { }; return a; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action a)
                                     {
                                         object x = () => { if (b) return delegate { }; return a; };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a block-bodied lambda that also returns an expression of a delegate
    /// type is reported and fixed under <c>var</c>, because that return gives the lambda its return type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedNextToADelegateTypedReturnUnderVarIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        var x = () => { if (b) return delegate {|RH3106:()|} { }; return a; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action a)
                                     {
                                         var x = () => { if (b) return delegate { }; return a; };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a block-bodied lambda that also returns an expression of a delegate
    /// type is reported and fixed under <see cref="System.Delegate"/>, because that return gives the lambda its return
    /// type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedNextToADelegateTypedReturnUnderDelegateIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        Delegate x = () => { if (b) return delegate {|RH3106:()|} { }; return a; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action a)
                                     {
                                         Delegate x = () => { if (b) return delegate { }; return a; };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a block-bodied lambda that also returns an expression of a delegate
    /// type is reported and fixed as the argument of a method whose only overload takes <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedNextToADelegateTypedReturnAsAnObjectArgumentIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static void Run(object o)
                                    {
                                    }

                                    void M(bool b, Action a)
                                    {
                                        Run(() => { if (b) return delegate {|RH3106:()|} { }; return a; });
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     static void Run(object o)
                                     {
                                     }

                                     void M(bool b, Action a)
                                     {
                                         Run(() => { if (b) return delegate { }; return a; });
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in a branch of a conditional expression whose other branch has a delegate type,
    /// returned by a lambda, is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalReturnedByALambdaUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        object x = () => b ? delegate {|RH3106:()|} { } : a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action a)
                                     {
                                         object x = () => b ? delegate { } : a;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in a branch of a conditional expression whose other branch has a delegate type,
    /// returned by a lambda, is reported and fixed under <c>var</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalReturnedByALambdaUnderVarIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        var x = () => b ? delegate {|RH3106:()|} { } : a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action a)
                                     {
                                         var x = () => b ? delegate { } : a;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in a branch of a conditional expression returned by a lambda that is itself a
    /// branch of a conditional expression whose other branch has a delegate type is reported and fixed under
    /// <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalReturnedByALambdaInAConditionalUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a, Func<Action> fs)
                                    {
                                        object x = b ? () => b ? delegate {|RH3106:()|} { } : a : fs;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action a, Func<Action> fs)
                                     {
                                         object x = b ? () => b ? delegate { } : a : fs;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by an anonymous method that also returns an expression of a delegate type
    /// is reported and fixed under <c>var</c>, while the outer anonymous method takes its natural type and is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedNextToADelegateTypedReturnByAnAnonymousMethodUnderVarIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        var x = delegate () { if (b) return delegate {|RH3106:()|} { }; return a; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action a)
                                     {
                                         var x = delegate () { if (b) return delegate { }; return a; };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is returned by a block-bodied lambda next to a return of
    /// a delegate type is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnNextToAFuncTypedReturnByALambdaUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        object x = () => { if (b) return () => delegate {|RH3106:()|} { }; return fs; };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Func<Action> fs)
                                     {
                                         object x = () => { if (b) return () => delegate { }; return fs; };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is an element of an implicitly typed array creation whose
    /// other element has a delegate type is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAnImplicitlyTypedArrayWithAFuncTypedElementUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Func<Action> fs)
                                    {
                                        object x = new[] { () => delegate {|RH3106:()|} { }, fs };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Func<Action> fs)
                                     {
                                         object x = new[] { () => delegate { }, fs };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in a branch of a conditional expression whose other branch has a delegate type is
    /// reported and fixed under <see cref="System.Delegate"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalWithADelegateTypedOtherBranchUnderDelegateIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        Delegate x = b ? delegate {|RH3106:()|} { } : a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action a)
                                     {
                                         Delegate x = b ? delegate { } : a;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in a branch of a conditional expression whose other branch has a delegate type is
    /// reported and fixed under <see cref="System.ICloneable"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalWithADelegateTypedOtherBranchUnderAnInterfaceIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        ICloneable x = b ? delegate {|RH3106:()|} { } : a;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action a)
                                     {
                                         ICloneable x = b ? delegate { } : a;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in a branch of a conditional expression whose other branch has a delegate type is
    /// reported and fixed as an element of an array creation of <c>object</c> elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnObjectArrayIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        var x = new object[] { b ? delegate {|RH3106:()|} { } : a };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action a)
                                     {
                                         var x = new object[] { b ? delegate { } : a };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in a branch of a conditional expression whose other branch has a delegate type is
    /// reported and fixed as the argument of a method whose only overload takes <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalWithADelegateTypedOtherBranchAsAnObjectArgumentIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static void Run(object o)
                                    {
                                    }

                                    void M(bool b, Action a)
                                    {
                                        Run(b ? delegate {|RH3106:()|} { } : a);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     static void Run(object o)
                                     {
                                     }

                                     void M(bool b, Action a)
                                     {
                                         Run(b ? delegate { } : a);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an arm of a switch expression whose other arm has a delegate type is reported
    /// and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInASwitchArmWithADelegateTypedOtherArmUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int i, Action a)
                                    {
                                        object x = i switch { 1 => delegate {|RH3106:()|} { }, _ => a };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int i, Action a)
                                     {
                                         object x = i switch { 1 => delegate { }, _ => a };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in a branch of a conditional expression whose other branch has a delegate type is
    /// reported and fixed as an element of a collection expression of <c>object</c> elements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnObjectCollectionExpressionIsReportedAndFixed()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        List<object> x = [b ? delegate {|RH3106:()|} { } : a];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void M(bool b, Action a)
                                     {
                                         List<object> x = [b ? delegate { } : a];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in a branch of a conditional expression whose other branch has a delegate type is
    /// reported and fixed as an <c>object</c> element of a tuple
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInATupleElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        (object, int) x = (b ? delegate {|RH3106:()|} { } : a, 1);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action a)
                                     {
                                         (object, int) x = (b ? delegate { } : a, 1);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method that is the right operand of a null-coalescing expression whose left operand has a
    /// delegate type is reported and fixed under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInACoalesceWithADelegateTypedLeftOperandUnderObjectIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action a)
                                    {
                                        object x = a ?? delegate {|RH3106:()|} { };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Action a)
                                     {
                                         object x = a ?? delegate { };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch is <see langword="null"/> is not reported under <c>object</c>, because nothing gives it a delegate type
    /// as its target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithANullOtherBranchUnderObjectIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b)
                                    {
                                        object x = b ? () => delegate () { } : null;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is an arm of a switch expression whose other arm is a
    /// <see langword="throw"/> expression is not reported under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInASwitchArmWithAThrowOtherArmUnderObjectIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int i)
                                    {
                                        object x = i switch { 1 => () => delegate () { }, _ => throw null };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch is a method group is not reported under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithAMethodGroupOtherBranchUnderObjectIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    Action N() => null;

                                    void M(bool b)
                                    {
                                        object x = b ? () => delegate () { } : N;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method returned by a lambda that is a branch of a conditional expression whose other
    /// branch is another lambda is not reported under <c>object</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnInAConditionalWithALambdaOtherBranchUnderObjectIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action a)
                                    {
                                        object x = b ? () => delegate () { } : () => a;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies anonymous methods returned by lambdas in both branches of a conditional expression are not reported
    /// under <c>object</c>, because neither branch gives the other a delegate type as its target
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task LambdaReturnsInBothBranchesOfAConditionalUnderObjectAreNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b)
                                    {
                                        object x = b ? () => delegate () { } : () => delegate () { };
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
        const string testData = """
                                using System;

                                class C
                                {
                                    void M(bool b, int i, Func<Action> fs)
                                    {
                                        object x = b ? () => delegate{|#0:()|} { } : (b ? () => delegate{|#1:()|} { } : fs);
                                        object y = i switch { 1 => () => delegate{|#2:()|} { }, _ => fs };
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  class C
                                  {
                                      void M(bool b, int i, Func<Action> fs)
                                      {
                                          object x = b ? () => delegate { } : (b ? () => delegate { } : fs);
                                          object y = i switch { 1 => () => delegate { }, _ => fs };
                                      }
                                  }
                                  """;

        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}