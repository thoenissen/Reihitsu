using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH2002AsyncVoidShouldNotBeUsedAnalyzer"/>
/// </summary>
[TestClass]
public class RH2002AsyncVoidShouldNotBeUsedAnalyzerTests : AnalyzerTestsBase<RH2002AsyncVoidShouldNotBeUsedAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifying that async void methods trigger diagnostics in various contexts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-001")]
    [Requirement("RH2002-004")]
    [Requirement("RH2002-005")]
    public async Task VerifyAsyncVoidDiagnostics()
    {
        const string testData = """
                                using System;
                                using System.Threading.Tasks;

                                namespace Reihitsu.Analyzer.Test.Design.Resources;

                                internal class RH2002
                                {
                                    public async Task ValidAsyncTask()
                                    {
                                        await Task.Delay(10);
                                    }

                                    public async void {|#0:InvalidAsyncVoid|}()
                                    {
                                        await Task.Delay(10);
                                    }

                                    private async void {|#1:OnClick|}(object sender, EventArgs e)
                                    {
                                        await Task.Delay(10);
                                    }

                                    public void NormalVoid()
                                    {
                                    }

                                    public async Task<int> ValidAsyncTaskWithReturn()
                                    {
                                        await Task.Delay(10);

                                        return 42;
                                    }
                                }

                                public class BaseClass
                                {
                                    public virtual async void {|#2:DoSomething|}() => await Task.Delay(10);
                                }

                                public class DerivedClass : BaseClass
                                {
                                    public override async void {|#3:DoSomething|}() => await Task.Delay(10);
                                }
                                """;

        await Verify(testData, Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies that an async void local function triggers a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-002")]
    [Requirement("RH2002-005")]
    public async Task VerifyAsyncVoidLocalFunctionIsFlagged()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                internal class RH2002
                                {
                                    public void Execute()
                                    {
                                        async void {|#0:LocalFunction|}()
                                        {
                                            await Task.Delay(10);
                                        }

                                        LocalFunction();
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an async Task local function does not trigger a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-004")]
    public async Task VerifyAsyncTaskLocalFunctionIsNotFlagged()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                internal class RH2002
                                {
                                    public async Task Execute()
                                    {
                                        async Task LocalFunction()
                                        {
                                            await Task.Delay(10);
                                        }

                                        await LocalFunction();
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an async void lambda assigned to an <see cref="System.Action"/> triggers a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-003")]
    [Requirement("RH2002-005")]
    public async Task VerifyAsyncVoidLambdaIsFlagged()
    {
        const string testData = """
                                using System;
                                using System.Threading.Tasks;

                                internal class RH2002
                                {
                                    public void Execute()
                                    {
                                        Action action = {|#0:async|} () => await Task.Delay(10);

                                        action();
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an async void anonymous method assigned to an <see cref="System.Action"/> triggers a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-003")]
    [Requirement("RH2002-005")]
    public async Task VerifyAsyncVoidAnonymousMethodIsFlagged()
    {
        const string testData = """
                                using System;
                                using System.Threading.Tasks;

                                internal class RH2002
                                {
                                    public void Execute()
                                    {
                                        Action action = {|#0:async|} delegate
                                        {
                                            await Task.Delay(10);
                                        };

                                        action();
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an async lambda assigned to a <see cref="System.Func{TResult}"/> returning a task does not
    /// trigger a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-003")]
    public async Task VerifyAsyncTaskLambdaIsNotFlagged()
    {
        const string testData = """
                                using System;
                                using System.Threading.Tasks;

                                internal class RH2002
                                {
                                    public void Execute()
                                    {
                                        Func<Task> func = async () => await Task.Delay(10);

                                        func();
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that static, event-handler, virtual, and override async void methods are reported on their identifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-001")]
    [Requirement("RH2002-005")]
    public async Task VerifyStaticEventHandlerVirtualAndOverrideAsyncVoidMethodsAreReported()
    {
        const string testData = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    async void {|#0:Run|}()
                                    {
                                        await Task.Delay(1);
                                    }

                                    static async void {|#1:Start|}()
                                    {
                                        await Task.Delay(1);
                                    }

                                    async void {|#2:OnClick|}(object sender, EventArgs e)
                                    {
                                        await Task.Delay(1);
                                    }

                                    public virtual async void {|#3:Load|}() => await Task.Delay(1);
                                }

                                class D : C
                                {
                                    public override async void {|#4:Load|}() => await Task.Delay(1);
                                }
                                """;

        await Verify(testData, Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 5));
    }

    /// <summary>
    /// Verifying that async anonymous functions converted to void-returning delegates are reported on their
    /// <see langword="async"/> keyword, and that those converted to or inferred as task-returning delegates are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-003")]
    [Requirement("RH2002-005")]
    public async Task VerifyAsyncAnonymousFunctionsAreReportedOnlyForVoidDelegates()
    {
        const string testData = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M()
                                    {
                                        Action a = {|#0:async|} () => await Task.Delay(1);
                                        Action<int> b = {|#1:async|} x => await Task.Delay(x);
                                        EventHandler c = {|#2:async|} (sender, e) => await Task.Delay(1);
                                        Action d = {|#3:async|} delegate
                                        {
                                            await Task.Delay(1);
                                        };
                                        Func<Task> e = async () => await Task.Delay(1);
                                        var f = async () => await Task.Delay(1);
                                        Func<int, Task<int>> g = async x => await Task.FromResult(x);
                                        Task.Run(async () => await Task.Delay(1));
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifying that async functions returning <see cref="ValueTask"/> and synchronous void functions are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-004")]
    public async Task VerifyAsyncValueTaskAndSynchronousVoidFunctionsAreNotReported()
    {
        const string testData = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    async Task Run()
                                    {
                                        await Task.Delay(1);
                                    }

                                    async Task<int> Count()
                                    {
                                        await Task.Delay(1);

                                        return 1;
                                    }

                                    async ValueTask Wait()
                                    {
                                        await Task.Delay(1);
                                    }

                                    void Plain()
                                    {
                                        void Local()
                                        {
                                        }

                                        Action a = () => Local();
                                        Action b = delegate { Local(); };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of async void explicit interface implementations: an instance member and a
    /// <see langword="static"/> <see langword="abstract"/> member are reported on their identifier, like the implicit
    /// implementation next to them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-006")]
    [Requirement("RH2002-005")]
    public async Task VerifyAsyncVoidExplicitInterfaceImplementationsAreReported()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                interface I
                                {
                                    void M();

                                    void N();

                                    static abstract void S();
                                }

                                class C : I
                                {
                                    async void I.{|#0:M|}()
                                    {
                                        await Task.Delay(1);
                                    }

                                    public async void {|#1:N|}()
                                    {
                                        await Task.Delay(1);
                                    }

                                    static async void I.{|#2:S|}()
                                    {
                                        await Task.Delay(1);
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies the specification example of explicit interface implementations that return a task or are not
    /// <see langword="async"/>: neither is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-006")]
    [Requirement("RH2002-004")]
    public async Task VerifyTaskReturningAndSynchronousExplicitInterfaceImplementationsAreNotReported()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                interface I
                                {
                                    void M();

                                    Task O();
                                }

                                class C : I
                                {
                                    void I.M()
                                    {
                                    }

                                    async Task I.O()
                                    {
                                        await Task.Delay(1);
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an async void explicit implementation of a <see langword="static"/> <see langword="virtual"/>
    /// interface member is reported on its identifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-006")]
    [Requirement("RH2002-005")]
    public async Task VerifyAsyncVoidExplicitImplementationOfStaticVirtualMemberIsReported()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                interface I
                                {
                                    static virtual void V()
                                    {
                                    }
                                }

                                class C : I
                                {
                                    static async void I.{|#0:V|}()
                                    {
                                        await Task.Delay(1);
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that async void explicit interface implementations are reported in a struct, a record, and an
    /// interface that implements its base interface's member, and for a generic interface, in block and expression body
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-006")]
    [Requirement("RH2002-005")]
    public async Task VerifyAsyncVoidExplicitInterfaceImplementationsInEveryContainingTypeAreReported()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                interface I
                                {
                                    void M();
                                }

                                interface IG<T>
                                {
                                    void G(T value);
                                }

                                interface J : I
                                {
                                    async void I.{|#0:M|}()
                                    {
                                        await Task.Delay(1);
                                    }
                                }

                                struct S : I
                                {
                                    async void I.{|#1:M|}()
                                    {
                                        await Task.Delay(1);
                                    }
                                }

                                record R : IG<int>
                                {
                                    async void IG<int>.{|#2:G|}(int value)
                                    {
                                        await Task.Delay(value);
                                    }
                                }

                                class E : IG<string>
                                {
                                    async void IG<string>.{|#3:G|}(string value) => await Task.Delay(1);
                                }
                                """;

        await Verify(testData, Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 4));
    }

    /// <summary>
    /// Verifies that an async void explicit interface implementation whose interface is written with its namespace is
    /// reported once, on its identifier and not on the interface name in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-006")]
    [Requirement("RH2002-005")]
    public async Task VerifyAsyncVoidExplicitImplementationOfQualifiedInterfaceIsReportedOnIdentifier()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                namespace Contracts
                                {
                                    interface I
                                    {
                                        void M();
                                    }
                                }

                                class C : Contracts.I
                                {
                                    async void Contracts.I.{|#0:M|}()
                                    {
                                        await Task.Delay(1);
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of an async void partial method: it is reported once, on the implementing
    /// part, which is the part that writes <see langword="async"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyAsyncVoidPartialMethodIsReportedOnceOnItsImplementingPart()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                partial class P
                                {
                                    partial void Q();

                                    async partial void {|#0:Q|}()
                                    {
                                        await Task.Delay(1);
                                    }
                                }
                                """;

        await Verify(testData, Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an async void partial method whose implementing part stands first is reported once, on the
    /// implementing part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-001")]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyAsyncVoidPartialMethodWithImplementingPartFirstIsReportedOnItsImplementingPart()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                partial class P
                                {
                                    async partial void {|#0:Q|}()
                                    {
                                        await Task.Delay(1);
                                    }

                                    partial void Q();
                                }
                                """;

        await Verify(testData, Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an async void partial method whose parts lie in two documents is reported once, on the
    /// implementing part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyAsyncVoidPartialMethodInTwoDocumentsIsReportedOnItsImplementingPart()
    {
        const string definingPart = """
                                    partial class P
                                    {
                                        partial void Q();
                                    }
                                    """;

        const string implementingPart = """
                                        using System.Threading.Tasks;

                                        partial class P
                                        {
                                            async partial void {|#0:Q|}()
                                            {
                                                await Task.Delay(1);
                                            }
                                        }
                                        """;

        await Verify(definingPart,
                     test => test.TestState.Sources.Add(("/0/Test1.cs", implementingPart)),
                     Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an async void partial method whose implementing part lies in generated code is reported once, on
    /// its defining part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2002-001")]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyAsyncVoidPartialMethodWithGeneratedImplementingPartIsReportedOnItsDefiningPart()
    {
        const string definingPart = """
                                    partial class P
                                    {
                                        partial void {|#0:Q|}();
                                    }
                                    """;

        const string implementingPart = """
                                        using System.Threading.Tasks;

                                        partial class P
                                        {
                                            async partial void Q()
                                            {
                                                await Task.Delay(1);
                                            }
                                        }
                                        """;

        await Verify(definingPart,
                     test => test.TestState.Sources.Add(("/0/P.g.cs", implementingPart)),
                     Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an async void partial method whose defining part lies in generated code is reported once, on its
    /// implementing part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyAsyncVoidPartialMethodWithGeneratedDefiningPartIsReportedOnItsImplementingPart()
    {
        const string implementingPart = """
                                        using System.Threading.Tasks;

                                        partial class P
                                        {
                                            async partial void {|#0:Q|}()
                                            {
                                                await Task.Delay(1);
                                            }
                                        }
                                        """;

        const string definingPart = """
                                    partial class P
                                    {
                                        partial void Q();
                                    }
                                    """;

        await Verify(implementingPart,
                     test => test.TestState.Sources.Add(("/0/P.g.cs", definingPart)),
                     Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that every generated name and marker of the implementing part's file moves the diagnostic to the defining part
    /// </summary>
    /// <param name="fileName">The name of the implementing part's file</param>
    /// <param name="header">The first line of that file, or an empty text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    [Requirement("SHARED-GEN-001")]
    [Requirement("SHARED-GEN-002")]
    [DataRow("P.g.i.cs", "")]
    [DataRow("P.designer.cs", "")]
    [DataRow("P.Generated.cs", "")]
    [DataRow("TemporaryGeneratedFile_P.cs", "")]
    [DataRow("temporarygeneratedfile_p.cs", "")]
    [DataRow("P.cs", "// <auto-generated/>\n")]
    [DataRow("P.cs", "// <autogenerated/>\n")]
    [DataRow("P.cs", "/* <auto-generated/> */\n")]
    [DataRow("P.cs", "// Copyright\n// <auto-generated/>\n")]
    public async Task VerifyGeneratedNameOrMarkerOfTheImplementingPartMovesTheDiagnosticToTheDefiningPart(string fileName, string header)
    {
        const string definingPart = "partial class P\n{\n    partial void {|#0:Q|}();\n}";
        const string implementingPart = "partial class P\n{\n    async partial void Q()\n    {\n        await System.Threading.Tasks.Task.Delay(1);\n    }\n}";

        await Verify(definingPart,
                     test => test.TestState.Sources.Add(($"/0/{fileName}", header + implementingPart)),
                     Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a name or a marker that only resembles a generated one leaves the diagnostic on the implementing part
    /// </summary>
    /// <param name="fileName">The name of the implementing part's file</param>
    /// <param name="header">The first line of that file, or an empty text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    [Requirement("SHARED-GEN-001")]
    [Requirement("SHARED-GEN-002")]
    [DataRow("Pgenerated.cs", "")]
    [DataRow("MyTemporaryGeneratedFile_P.cs", "")]
    [DataRow("P.cs", "// <Auto-Generated/>\n")]
    [DataRow("P.cs", "/// <auto-generated/>\n")]
    [DataRow("P.cs", "/** <auto-generated/> */\n")]
    [DataRow("P.cs", "#nullable enable // <auto-generated/>\n")]
    public async Task VerifyNameOrMarkerThatDoesNotCountLeavesTheDiagnosticOnTheImplementingPart(string fileName, string header)
    {
        const string definingPart = "partial class P\n{\n    partial void Q();\n}";
        const string implementingPart = "partial class P\n{\n    async partial void {|#0:Q|}()\n    {\n        await System.Threading.Tasks.Task.Delay(1);\n    }\n}";

        await Verify(definingPart,
                     test => test.TestState.Sources.Add(($"/0/{fileName}", header + implementingPart)),
                     Diagnostics(RH2002AsyncVoidShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    #endregion // Tests
}