using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer"/> and <see cref="RH3106UnnecessaryDelegateParenthesesShouldBeRemovedCodeFixProvider"/> on anonymous methods that are elements of implicitly typed array creations
/// </summary>
[TestClass]
public class RH3106UnnecessaryDelegateParenthesesShouldBeRemovedArrayElementTests : BatchCodeFixTestsBase<RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer, RH3106UnnecessaryDelegateParenthesesShouldBeRemovedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies an element of an implicitly typed array creation whose delegate is invoked after an element access in
    /// the same expression, directly or through <c>Invoke</c>, is not reported, because the array takes its element
    /// type from the anonymous method's natural type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodsInImplicitlyTypedArraysWhoseElementIsInvokedInTheSameExpressionAreNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        var r = new[] { delegate () { return 1; } }[0]();
                                        new[] { delegate () { } }[0]();
                                        new[] { delegate () { } }[0].Invoke();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an element of an implicitly typed array creation whose delegate is invoked after an element access,
    /// with its result assigned to a local, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWhoseElementResultIsAssignedIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var r = new[] { delegate () { return 1; } }[0]();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an element of an implicitly typed array creation whose delegate is invoked after an element access as
    /// an expression statement is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsInvokedAsAStatementIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        new[] { delegate () { } }[0]();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an element of an implicitly typed array creation whose delegate is invoked through <c>Invoke</c> after
    /// an element access is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsInvokedThroughInvokeIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        new[] { delegate () { } }[0].Invoke();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation, with an element invoked through
    /// <c>BeginInvoke</c>, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsInvokedThroughBeginInvokeIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        new[] { delegate () { } }[0].BeginInvoke(null, null);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation, with an element that initializes a local of
    /// type <c>Action</c>, is not reported, because the array creation does not take the type of the local
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWhoseElementInitializesADelegateTypedLocalIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action x = new[] { delegate () { } }[0];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation, with an element that initializes a local of
    /// type <c>Func&lt;int&gt;</c>, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWhoseElementInitializesAFuncTypedLocalIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int> g = new[] { delegate () { return 1; } }[0];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation, with an element assigned to a local of type
    /// <c>Action</c>, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsAssignedToADelegateTypedLocalIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action y;
                                        y = new[] { delegate () { } }[0];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation, with an element passed as the argument of
    /// the only overload, which takes an <c>Action</c>, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsPassedAsADelegateArgumentIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static void Run(Action a)
                                    {
                                    }

                                    void M()
                                    {
                                        Run(new[] { delegate () { } }[0]);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that initializes a local of type
    /// <c>Action[]</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayThatInitializesADelegateArrayLocalIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action[] arr = new[] { delegate () { } };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that initializes a local of type
    /// <c>IEnumerable&lt;Action&gt;</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayThatInitializesADelegateCollectionLocalIsNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        IEnumerable<Action> e = new[] { delegate () { } };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that is the argument of a
    /// <c>List&lt;Action&gt;</c> constructor is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayPassedToAListConstructorIsNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var l = new List<Action>(new[] { delegate () { } });
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example of implicitly typed array creations used without invoking an element in the
    /// same expression: the length, an element's <c>Method</c>, and a type test on an element do not keep the anonymous
    /// method from taking its natural type, and none is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodsInImplicitlyTypedArraysUsedWithoutInvokingAnElementAreNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        var n = new[] { delegate () { } }.Length;
                                        var m = new[] { delegate () { } }[0].Method;
                                        var t = new[] { delegate () { } }[0] is Action;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation, with an element that is the receiver of
    /// <c>DynamicInvoke()</c>: the anonymous method takes its natural type, and nothing is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsInvokedThroughDynamicInvokeIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = new[] { delegate () { } }[0].DynamicInvoke();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation, with an element that initializes a local of
    /// type <c>object</c>: the anonymous method takes its natural type, and nothing is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWhoseElementInitializesAnObjectLocalIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        object o = new[] { delegate () { } }[0];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation, with an element that initializes a local of
    /// type <c>System.Delegate</c>: the anonymous method takes its natural type, and nothing is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWhoseElementInitializesADelegateLocalIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Delegate d = new[] { delegate () { } }[0];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation whose element is taken through <c>First()</c>
    /// into a local of type <c>Action</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsTakenThroughFirstIsNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Linq;

                                class C
                                {
                                    void M()
                                    {
                                        Action z = new[] { delegate () { } }.First();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example of the uses of an implicitly typed array creation or of a value taken from
    /// it: an element invoked, converted to a delegate type, an array of delegates, or a collection of delegates,
    /// assigned, passed, or used as the receiver of a member access, none is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodsInImplicitlyTypedArraysOfTheSpecificationExampleOfUsesAreNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    static void Run(Action a)
                                    {
                                    }

                                    void M()
                                    {
                                        var r = new[] { delegate () { return 1; } }[0]();
                                        new[] { delegate () { } }[0]();
                                        new[] { delegate () { } }[0].Invoke();
                                        new[] { delegate () { } }[0].BeginInvoke(null, null);
                                        Action x = new[] { delegate () { } }[0];
                                        Func<int> g = new[] { delegate () { return 1; } }[0];
                                        Action y;
                                        y = new[] { delegate () { } }[0];
                                        Run(new[] { delegate () { } }[0]);
                                        Action[] arr = new[] { delegate () { } };
                                        IEnumerable<Action> e = new[] { delegate () { } };
                                        var l = new List<Action>(new[] { delegate () { } });
                                        Action z = new[] { delegate () { } }.First();
                                        var n = new[] { delegate () { } }.Length;
                                        var m = new[] { delegate () { } }[0].Method;
                                        var t = new[] { delegate () { } }[0] is Action;
                                        var v = new[] { delegate () { } }[0].DynamicInvoke();
                                        object o = new[] { delegate () { } }[0];
                                        Delegate d = new[] { delegate () { } }[0];
                                        var w = new[] { delegate () { }, new object() };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that initializes a field of type
    /// <c>Action[]</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInAFieldInitializerIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    Action[] f = new[] { delegate () { } };
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that is the arrow body of a property of type
    /// <c>Action[]</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInAPropertyArrowBodyIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    Action[] P => new[] { delegate () { } };
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that a method of return type <c>Action[]</c>
    /// returns is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInAReturnStatementIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    Action[] R()
                                    {
                                        return new[] { delegate () { } };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation spread over several lines that a method of
    /// return type <c>Action[]</c> returns is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAMultiLineImplicitlyTypedArrayInAReturnStatementIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    Action[] R()
                                    {
                                        return new[]
                                               {
                                                   delegate ()
                                                   {
                                                   }
                                               };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation whose element an iterator of
    /// <c>IEnumerable&lt;Action&gt;</c> yields is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInAYieldReturnStatementIsNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    IEnumerable<Action> Y()
                                    {
                                        yield return new[] { delegate () { } }[0];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that is the expression body of a lambda whose
    /// target is <c>Func&lt;Action[]&gt;</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInTheBodyOfALambdaWithADelegateTargetIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<Action[]> g = () => new[] { delegate () { } };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation cast to <c>Action[]</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInACastIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        var c = (Action[])new[] { delegate () { } };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that is a branch of a conditional expression
    /// of type <c>Action[]</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInABranchOfAConditionalIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b)
                                    {
                                        Action[] h = b ? new[] { delegate () { } } : null;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that is an element of a tuple literal with a
    /// typed target is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInATupleElementIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        (Action[] x, int y) t = (new[] { delegate () { } }, 1);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation whose element is an element of a collection
    /// initializer of <c>List&lt;Action&gt;</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInACollectionInitializerElementIsNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var l = new List<Action> { new[] { delegate () { } }[0] };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that is spread into a collection expression
    /// of <c>List&lt;Action&gt;</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInASpreadOfACollectionExpressionIsNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        List<Action> k = [.. new[] { delegate () { } }];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation whose element is an arm of a switch
    /// expression of type <c>Action</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInAnArmOfASwitchExpressionIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int i)
                                    {
                                        Action a = i switch
                                                   {
                                                       _ => new[] { delegate () { } }[0]
                                                   };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation whose element is the right operand of
    /// <c>??</c> with an <c>Action</c> on the left is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInAnOperandOfACoalesceIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action s)
                                    {
                                        Action n = s ?? new[] { delegate () { } }[0];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation passed to a <see langword="params"/>
    /// parameter of type <c>Action[]</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayPassedAsAParamsArgumentIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void RunMany(params Action[] a)
                                    {
                                    }

                                    void M()
                                    {
                                        RunMany(new[] { delegate () { } });
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation passed to a generic method whose type
    /// argument is inferred from the array is not reported, because the array creation, not the anonymous method, is
    /// the argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayPassedToAGenericMethodIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static T Id<T>(T t) => t;

                                    void M()
                                    {
                                        var u = Id(new[] { delegate () { } });
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation passed to overloads that take <c>Action[]</c>
    /// and <c>Action&lt;int&gt;[]</c> is not reported, because the array creation, not the anonymous method, is the
    /// argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayPassedToOverloadedMethodsIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void Run(Action[] a)
                                    {
                                    }

                                    void Run(Action<int>[] a)
                                    {
                                    }

                                    void M()
                                    {
                                        Run(new[] { delegate () { } });
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that a <see langword="foreach"/> statement
    /// with a variable of type <c>Action</c> iterates is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayIteratedByAForeachWithATypedVariableIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        foreach (Action a in new[] { delegate () { } })
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that a <see langword="foreach"/> statement
    /// with an implicitly typed variable iterates is not reported, also where the body invokes the variable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayIteratedByAForeachWithAnImplicitlyTypedVariableIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        foreach (var a in new[] { delegate () { } })
                                        {
                                            a();
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation whose element is the expression of an
    /// interpolation is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInAnInterpolationIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var s = $"{new[] { delegate () { } }[0]}";
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example of further positions of an implicitly typed array creation: field and
    /// property initializers, <see langword="return"/> and <see langword="yield"/> <see langword="return"/>, a lambda
    /// body, a cast, a conditional branch, a tuple element, a collection initializer, a spread, a switch arm,
    /// <c>??</c>, a <see langword="params"/> argument, and the argument of a generic method or of overloaded methods,
    /// none is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodsInImplicitlyTypedArraysOfTheSpecificationExampleOfFurtherPositionsAreNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    Action[] f = new[] { delegate () { } };

                                    Action[] P => new[] { delegate () { } };

                                    static T Id<T>(T t) => t;

                                    void Run(Action[] a)
                                    {
                                    }

                                    void Run(Action<int>[] a)
                                    {
                                    }

                                    void RunMany(params Action[] a)
                                    {
                                    }

                                    Action[] R()
                                    {
                                        return new[] { delegate () { } };
                                    }

                                    IEnumerable<Action> Y()
                                    {
                                        yield return new[] { delegate () { } }[0];
                                    }

                                    void M(bool b, int i, Action s)
                                    {
                                        Func<Action[]> g = () => new[] { delegate () { } };
                                        var c = (Action[])new[] { delegate () { } };
                                        Action[] h = b ? new[] { delegate () { } } : null;
                                        (Action[] x, int y) t = (new[] { delegate () { } }, 1);
                                        var l = new List<Action> { new[] { delegate () { } }[0] };
                                        List<Action> k = [.. new[] { delegate () { } }];
                                        Action a = i switch
                                                   {
                                                       _ => new[] { delegate () { } }[0]
                                                   };
                                        Action n = s ?? new[] { delegate () { } }[0];
                                        RunMany(new[] { delegate () { } });
                                        var u = Id(new[] { delegate () { } });
                                        Run(new[] { delegate () { } });
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation whose only other element is <see
    /// langword="null"/> is not reported, because <see langword="null"/> gives the array no delegate type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWithANullOtherElementIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var n = new[] { delegate () { }, null };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation whose only other element is <see
    /// langword="default"/> is not reported, because <see langword="default"/> gives the array no delegate type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWithADefaultOtherElementIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var e = new[] { delegate () { }, default };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation whose only other element is of type <see
    /// cref="System.Delegate"/> is not reported, because <see cref="System.Delegate"/> is not a delegate type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWithAnOtherElementOfTypeDelegateIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Delegate d)
                                    {
                                        var f = new[] { delegate () { }, d };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation whose only other element is a method group of
    /// overloaded methods is not reported, because such a method group has no natural type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWithAnOverloadedMethodGroupAsOtherElementIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void O()
                                    {
                                    }

                                    void O(int i)
                                    {
                                    }

                                    void M()
                                    {
                                        var g = new[] { delegate () { }, O };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in the middle of an implicitly typed array creation of three elements, between <see
    /// langword="null"/> and <see langword="default"/>, is not reported, because neither gives the array a delegate
    /// type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayBetweenANullAndADefaultElementIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = new[] { null, delegate () { }, default };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method inside parentheses as the only element of an implicitly typed array creation is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task ParenthesizedAnonymousMethodInAnImplicitlyTypedArrayIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var p = new[] { (delegate () { }) }[0];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that is the element of another implicitly
    /// typed array creation is not reported, also where an element of the inner array initializes a local of type
    /// <c>Action</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInsideAnotherImplicitlyTypedArrayIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action t = new[] { new[] { delegate () { } } }[0][0];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation that is an element of <c>new Action[][]</c>
    /// is not reported, because the inner array creation does not take the outer element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayInsideAnArrayCreationThatNamesItsElementTypeIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        var x = new Action[][] { new[] { delegate () { } } };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method that the expression body of a lambda returns, where the lambda is the only element
    /// of an implicitly typed array creation, is not reported, also where the result of the invoked element initializes
    /// a local of type <c>Action</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedByALambdaThatIsAnElementOfAnImplicitlyTypedArrayIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action a = new[] { () => delegate () { } }[0]();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies neither list of an anonymous method that another anonymous method returns, where the outer one is the
    /// only element of an implicitly typed array creation, is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedByAnAnonymousMethodThatIsAnElementOfAnImplicitlyTypedArrayIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        new[] { delegate () { return delegate () { }; } }[0]()();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in an implicitly typed array creation of rank two is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayOfAHigherRankIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var q = new[,] { { delegate () { } } };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example of implicitly typed array creations whose other elements give no delegate
    /// type, of an element inside parentheses, of nested array creations, of anonymous methods returned by an element,
    /// and of an array creation of a higher rank, none is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodsInImplicitlyTypedArraysWhoseOtherElementsGiveNoDelegateTypeAreNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void O()
                                    {
                                    }

                                    void O(int i)
                                    {
                                    }

                                    void M(Delegate d)
                                    {
                                        var n = new[] { delegate () { }, null };
                                        var e = new[] { delegate () { }, default };
                                        var f = new[] { delegate () { }, d };
                                        var g = new[] { delegate () { }, O };
                                        var p = new[] { (delegate () { }) }[0];
                                        Action t = new[] { new[] { delegate () { } } }[0][0];
                                        var x = new Action[][] { new[] { delegate () { } } };
                                        Action a = new[] { () => delegate () { } }[0]();
                                        new[] { delegate () { return delegate () { }; } }[0]()();
                                        var q = new[,] { { delegate () { } } };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example of implicitly typed array creations whose other element, a lambda, a method
    /// group, an expression of a delegate type, or a lambda that returns one, gives the array a delegate type: each
    /// empty parameter list is reported and removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodsInImplicitlyTypedArraysWhoseOtherElementGivesADelegateTypeAreReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void N()
                                    {
                                    }

                                    void M(Action someAction)
                                    {
                                        var x = new[] { delegate {|RH3106:()|} { }, () => { } };
                                        var y = new[] { delegate {|RH3106:()|} { }, N };
                                        Action w = new[] { delegate {|RH3106:()|} { }, someAction }[0];
                                        var z = new[] { () => delegate {|RH3106:()|} { }, () => someAction };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void N()
                                     {
                                     }

                                     void M(Action someAction)
                                     {
                                         var x = new[] { delegate { }, () => { } };
                                         var y = new[] { delegate { }, N };
                                         Action w = new[] { delegate { }, someAction }[0];
                                         var z = new[] { () => delegate { }, () => someAction };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in an implicitly typed array creation under <see
    /// langword="var"/> whose other element is a lambda is reported and removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWithALambdaAsOtherElementIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = new[] { delegate {|RH3106:()|} { }, () => { } };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                         var x = new[] { delegate { }, () => { } };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in an implicitly typed array creation under <see
    /// langword="var"/> whose other element is the method group of a method that is not overloaded is reported and
    /// removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWithAMethodGroupAsOtherElementIsReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void N()
                                    {
                                    }

                                    void M()
                                    {
                                        var y = new[] { delegate {|RH3106:()|} { }, N };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void N()
                                     {
                                     }

                                     void M()
                                     {
                                         var y = new[] { delegate { }, N };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in an implicitly typed array creation under <see
    /// langword="var"/> whose other element is of a delegate type the code declares is reported and removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWithACustomDelegateTypedOtherElementIsReportedAndFixed()
    {
        const string testCode = """
                                delegate void D();

                                class C
                                {
                                    void M(D d)
                                    {
                                        var x = new[] { delegate {|RH3106:()|} { }, d };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 delegate void D();

                                 class C
                                 {
                                     void M(D d)
                                     {
                                         var x = new[] { delegate { }, d };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in an implicitly typed array creation whose other
    /// element is of type <c>Action</c> and whose element initializes a local of type <c>Action</c> is reported and
    /// removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWithADelegateTypedOtherElementUnderADelegateTypedLocalIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action someAction)
                                    {
                                        Action w = new[] { delegate {|RH3106:()|} { }, someAction }[0];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Action someAction)
                                     {
                                         Action w = new[] { delegate { }, someAction }[0];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in an implicitly typed array creation whose other
    /// element is a lambda and that initializes a local of type <c>Action[]</c> is reported and removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWithALambdaAsOtherElementUnderADelegateArrayLocalIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action[] v = new[] { delegate {|RH3106:()|} { }, () => { } };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action[] v = new[] { delegate { }, () => { } };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in an implicitly typed array creation whose other
    /// element is of type <c>Action</c> and that is passed to a generic method is reported and removed, because the
    /// array creation, not the anonymous method, decides the type argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayWithADelegateTypedOtherElementPassedToAGenericMethodIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static T Id<T>(T t) => t;

                                    void M(Action someAction)
                                    {
                                        var u = Id(new[] { delegate {|RH3106:()|} { }, someAction });
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     static T Id<T>(T t) => t;

                                     void M(Action someAction)
                                     {
                                         var u = Id(new[] { delegate { }, someAction });
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method that a lambda element of an implicitly typed array
    /// creation returns is reported and removed where another lambda element gives the array its delegate type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedByALambdaElementWithALambdaSiblingIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action someAction)
                                    {
                                        var z = new[] { () => delegate {|RH3106:()|} { }, () => someAction };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Action someAction)
                                     {
                                         var z = new[] { () => delegate { }, () => someAction };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in the middle of an implicitly typed array creation of
    /// three elements, between <see langword="null"/> and an element of type <c>Action</c>, is reported and removed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAnImplicitlyTypedArrayBetweenANullAndADelegateTypedElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Action someAction)
                                    {
                                        var x = new[] { null, delegate {|RH3106:()|} { }, someAction };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Action someAction)
                                     {
                                         var x = new[] { null, delegate { }, someAction };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies both empty parameter lists of two anonymous methods in an implicitly typed array creation under <see
    /// langword="var"/> are reported, and once the first is removed, the second is no longer reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task TwoAnonymousMethodsInAnImplicitlyTypedArrayUnderVarAreReportedAndTheFirstIsFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var u = new[] { delegate {|RH3106:()|} { }, delegate {|RH3106:()|} { } };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                         var u = new[] { delegate { }, delegate () { } };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies both empty parameter lists of two anonymous methods in an implicitly typed array creation that
    /// initializes a local of type <c>Action[]</c> are reported, and once the first is removed, the second is no longer
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task TwoAnonymousMethodsInAnImplicitlyTypedArrayUnderADelegateArrayLocalAreReportedAndTheFirstIsFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Action[] a = new[] { delegate {|RH3106:()|} { }, delegate {|RH3106:()|} { } };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         Action[] a = new[] { delegate { }, delegate () { } };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example of two anonymous methods in implicitly typed array creations under <see
    /// langword="var"/> and under <c>Action[]</c>: both lists of each array are reported, and once the first is
    /// removed, the second is no longer reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task TwoAnonymousMethodsInImplicitlyTypedArraysOfTheSpecificationExampleAreReportedAndTheFirstIsFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        var u = new[] { delegate {|RH3106:()|} { }, delegate {|RH3106:()|} { } };
                                        Action[] a = new[] { delegate {|RH3106:()|} { }, delegate {|RH3106:()|} { } };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         var u = new[] { delegate { }, delegate () { } };
                                         Action[] a = new[] { delegate { }, delegate () { } };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in a branch of a conditional expression whose other
    /// branch is of type <c>Action</c>, as an element of an implicitly typed array creation whose other element is of
    /// type <see langword="object"/>, is reported and removed, because the other branch gives the anonymous method the
    /// delegate type <c>Action</c>, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action s)
                                    {
                                        var x = new[] { b ? delegate {|RH3106:()|} { } : s, new object() };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action s)
                                     {
                                         var x = new[] { b ? delegate { } : s, new object() };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in a branch of a conditional expression whose other
    /// branch is of type <c>Action</c>, as an element of an implicitly typed array creation whose other element is of
    /// type <see cref="System.Delegate"/>, is reported and removed, because the other branch gives the anonymous method
    /// the delegate type <c>Action</c>, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnImplicitlyTypedArrayWithADelegateElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action s, Delegate d)
                                    {
                                        var x = new[] { b ? delegate {|RH3106:()|} { } : s, d };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action s, Delegate d)
                                     {
                                         var x = new[] { b ? delegate { } : s, d };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in a branch of a conditional expression whose other
    /// branch is of type <c>Action</c>, as an element of an implicitly typed array creation whose other element is of
    /// the interface type <see cref="System.ICloneable"/>, is reported and removed, because the other branch gives the
    /// anonymous method the delegate type <c>Action</c>, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnImplicitlyTypedArrayWithAnInterfaceElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action s, ICloneable k)
                                    {
                                        var x = new[] { b ? delegate {|RH3106:()|} { } : s, k };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action s, ICloneable k)
                                     {
                                         var x = new[] { b ? delegate { } : s, k };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in a branch of a parenthesized conditional expression
    /// whose other branch is of type <c>Action</c>, as an element of an implicitly typed array creation whose other
    /// element is of type <see langword="object"/>, is reported and removed, because the other branch gives the
    /// anonymous method the delegate type <c>Action</c>, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAParenthesizedConditionalWithADelegateTypedOtherBranchInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action s)
                                    {
                                        var x = new[] { (b ? delegate {|RH3106:()|} { } : s), new object() };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action s)
                                     {
                                         var x = new[] { (b ? delegate { } : s), new object() };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in a branch of a conditional expression whose other
    /// branch is of type <c>Action</c>, as an element of an implicitly typed array creation of <see langword="object"/>
    /// elements whose element initializes a local of type <see langword="object"/>, is reported and removed, because
    /// the other branch gives the anonymous method the delegate type <c>Action</c>, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnImplicitlyTypedArrayWhoseElementInitializesAnObjectLocalIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action s)
                                    {
                                        object o = new[] { b ? delegate {|RH3106:()|} { } : s, new object() }[0];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action s)
                                     {
                                         object o = new[] { b ? delegate { } : s, new object() }[0];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in a branch of a conditional expression whose other
    /// branch is of type <c>Action</c>, as the only element of an implicitly typed array creation, is reported and
    /// removed, because the other branch gives the anonymous method the delegate type <c>Action</c>, whatever the
    /// array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnImplicitlyTypedArrayOfOneElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action s)
                                    {
                                        var x = new[] { b ? delegate {|RH3106:()|} { } : s };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action s)
                                     {
                                         var x = new[] { b ? delegate { } : s };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in an arm of a switch expression whose other arm is of
    /// type <c>Action</c>, as an element of an implicitly typed array creation whose other element is of type <see
    /// langword="object"/>, is reported and removed, because the other arm gives the anonymous method the delegate type
    /// <c>Action</c>, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInASwitchArmWithADelegateTypedOtherArmInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int i, Action s)
                                    {
                                        var x = new[] { i switch { 0 => delegate {|RH3106:()|} { }, _ => s }, new object() };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int i, Action s)
                                     {
                                         var x = new[] { i switch { 0 => delegate { }, _ => s }, new object() };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in an arm of a switch expression whose other arm is of
    /// type <c>Action</c>, as an element of an implicitly typed array creation whose other element is of type <see
    /// cref="System.Delegate"/>, is reported and removed, because the other arm gives the anonymous method the delegate
    /// type <c>Action</c>, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInASwitchArmWithADelegateTypedOtherArmInAnImplicitlyTypedArrayWithADelegateElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int i, Action s, Delegate d)
                                    {
                                        var x = new[] { i switch { 0 => delegate {|RH3106:()|} { }, _ => s }, d };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int i, Action s, Delegate d)
                                     {
                                         var x = new[] { i switch { 0 => delegate { }, _ => s }, d };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in an arm of a switch expression whose other arm is of
    /// type <c>Action</c>, as the only element of an implicitly typed array creation, is reported and removed, because
    /// the other arm gives the anonymous method the delegate type <c>Action</c>, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInASwitchArmWithADelegateTypedOtherArmInAnImplicitlyTypedArrayOfOneElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int i, Action s)
                                    {
                                        var x = new[] { i switch { 0 => delegate {|RH3106:()|} { }, _ => s } };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int i, Action s)
                                     {
                                         var x = new[] { i switch { 0 => delegate { }, _ => s } };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in the expression body of a lambda that declares the
    /// return type <c>Action</c>, as an element of an implicitly typed array creation whose other element is of type
    /// <see langword="object"/>, is reported and removed, because the lambda's declared return type gives the anonymous
    /// method the delegate type <c>Action</c> as its target, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedByALambdaWithADeclaredReturnTypeInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        var x = new[] { Action () => delegate {|RH3106:()|} { }, new object() };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         var x = new[] { Action () => delegate { }, new object() };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in the expression body of a lambda that declares the
    /// return type <c>Action</c>, as an element of an implicitly typed array creation whose other element is of type
    /// <see cref="System.Delegate"/>, is reported and removed, because the lambda's declared return type gives the
    /// anonymous method the delegate type <c>Action</c> as its target, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedByALambdaWithADeclaredReturnTypeInAnImplicitlyTypedArrayWithADelegateElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(Delegate d)
                                    {
                                        var x = new[] { Action () => delegate {|RH3106:()|} { }, d };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(Delegate d)
                                     {
                                         var x = new[] { Action () => delegate { }, d };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in a <see langword="return"/> statement of a
    /// block-bodied lambda that declares the return type <c>Action</c>, as an element of an implicitly typed array
    /// creation whose other element is of type <see langword="object"/>, is reported and removed, because the lambda's
    /// declared return type gives the anonymous method the delegate type <c>Action</c> as its target, whatever the
    /// array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedByABlockBodiedLambdaWithADeclaredReturnTypeInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        var x = new[] { Action () => { return delegate {|RH3106:()|} { }; }, new object() };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         var x = new[] { Action () => { return delegate { }; }, new object() };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in a <see langword="return"/> statement of a lambda
    /// whose other <see langword="return"/> statement returns a value of type <c>Action</c>, as an element of an
    /// implicitly typed array creation whose other element is of type <see langword="object"/>, is reported and
    /// removed, because the other <see langword="return"/> statement gives the lambda the return type <c>Action</c>,
    /// the anonymous method's target, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedByALambdaWithADelegateTypedOtherReturnInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action s)
                                    {
                                        var x = new[] { () => { if (b) { return s; } return delegate {|RH3106:()|} { }; }, new object() };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action s)
                                     {
                                         var x = new[] { () => { if (b) { return s; } return delegate { }; }, new object() };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in a <see langword="return"/> statement of a lambda
    /// whose other <see langword="return"/> statement returns a value of type <c>Action</c>, as an element of an
    /// implicitly typed array creation whose other element is of type <see cref="System.Delegate"/>, is reported and
    /// removed, because the other <see langword="return"/> statement gives the lambda the return type <c>Action</c>,
    /// the anonymous method's target, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedByALambdaWithADelegateTypedOtherReturnInAnImplicitlyTypedArrayWithADelegateElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action s, Delegate d)
                                    {
                                        var x = new[] { () => { if (b) { return s; } return delegate {|RH3106:()|} { }; }, d };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action s, Delegate d)
                                     {
                                         var x = new[] { () => { if (b) { return s; } return delegate { }; }, d };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an empty parameter list of an anonymous method in a branch of a conditional expression whose other
    /// branch is of type <c>Action</c>, as the expression body of a lambda that is an element of an implicitly typed
    /// array creation whose other element is of type <see langword="object"/>, is reported and removed, because the
    /// other branch gives the anonymous method the delegate type <c>Action</c>, whatever the array's element type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-001")]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalReturnedByALambdaInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Action s)
                                    {
                                        var x = new[] { () => b ? delegate {|RH3106:()|} { } : s, new object() };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(bool b, Action s)
                                     {
                                         var x = new[] { () => b ? delegate { } : s, new object() };
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies an anonymous method in a branch of a conditional expression whose other branch is <see
    /// langword="null"/>, as an element of an implicitly typed array creation whose other element is of type <see
    /// langword="object"/>, is not reported, because nothing around it gives it a delegate type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInAConditionalWithANullOtherBranchInAnImplicitlyTypedArrayWithAnObjectElementIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b)
                                    {
                                        var x = new[] { b ? delegate () { } : null, new object() };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in the only arm of a switch expression, as an element of an implicitly typed array
    /// creation whose other element is of type <see langword="object"/>, is not reported, because nothing around it
    /// gives it a delegate type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodInTheOnlySwitchArmInAnImplicitlyTypedArrayWithAnObjectElementIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int i)
                                    {
                                        var x = new[] { i switch { _ => delegate () { } }, new object() };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in the expression body of a lambda that declares no return type, as an element of
    /// an implicitly typed array creation whose other element is of type <see langword="object"/>, is not reported,
    /// because nothing around it gives it a delegate type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedByALambdaWithoutADeclaredReturnTypeInAnImplicitlyTypedArrayWithAnObjectElementIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        var x = new[] { () => delegate () { }, new object() };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in a <see langword="return"/> statement of a lambda whose other <see
    /// langword="return"/> statement returns <see langword="null"/>, as an element of an implicitly typed array
    /// creation whose other element is of type <see langword="object"/>, is not reported, because nothing around it
    /// gives it a delegate type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedByALambdaWithANullOtherReturnInAnImplicitlyTypedArrayWithAnObjectElementIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b)
                                    {
                                        var x = new[] { () => { if (b) { return null; } return delegate () { }; }, new object() };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an anonymous method in the expression body of a lambda in a branch of a conditional expression whose
    /// other branch is of type <c>Func&lt;Action&gt;</c>, as an element of an implicitly typed array creation whose
    /// other element is of type <see langword="object"/>, is not reported, because nothing around it gives it a
    /// delegate type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3106-003")]
    public async Task AnonymousMethodReturnedByALambdaInAConditionalWithAFuncTypedOtherBranchInAnImplicitlyTypedArrayWithAnObjectElementIsNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(bool b, Func<Action> fs)
                                    {
                                        var x = new[] { b ? () => delegate () { } : fs, new object() };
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
                                    void N()
                                    {
                                    }

                                    void M(Action someAction)
                                    {
                                        var x = new[] { delegate{|#0:()|} { }, () => { } };
                                        var y = new[] { delegate{|#1:()|} { }, N };
                                        Action w = new[] { delegate{|#2:()|} { }, someAction }[0];
                                        var z = new[] { () => delegate{|#3:()|} { }, () => someAction };
                                    }
                                }
                                """;

        const string resultData = """
                                  using System;

                                  class C
                                  {
                                      void N()
                                      {
                                      }

                                      void M(Action someAction)
                                      {
                                          var x = new[] { delegate { }, () => { } };
                                          var y = new[] { delegate { }, N };
                                          Action w = new[] { delegate { }, someAction }[0];
                                          var z = new[] { () => delegate { }, () => someAction };
                                      }
                                  }
                                  """;

        return new FixAllScenario(testData, resultData, Diagnostics(RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    #endregion // BatchCodeFixTestsBase
}