using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Naming;
using Reihitsu.Analyzer.Rules.Naming;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Naming;

/// <summary>
/// Test methods for <see cref="RH4103MethodNameCasingAnalyzer"/> and <see cref="RH4103MethodNameCasingCodeFixProvider"/>: what is reported, the rename and the members it cascades to, and native entry points
/// </summary>
[TestClass]
public class RH4103MethodNameCasingAnalyzerTests : BatchCodeFixTestsBase<RH4103MethodNameCasingAnalyzer, RH4103MethodNameCasingCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// Source of the referenced assembly that declares members with names that are not in PascalCase
    /// </summary>
    private const string MetaAssemblySource = """
                                              namespace Meta
                                              {
                                                  public abstract class MetaBase
                                                  {
                                                      public abstract void process();
                                                  }

                                                  public interface IMeta
                                                  {
                                                      void process();
                                                  }

                                                  public class MetaImpl
                                                  {
                                                      public void process()
                                                      {
                                                      }
                                                  }
                                              }
                                              """;

    /// <summary>
    /// Source of a base type whose virtual method an excluded <c>#if</c> branch references
    /// </summary>
    private const string BaseWithExcludedReferenceSource = """
                                                           public class Base
                                                           {
                                                               public virtual void {|RH4103:process|}()
                                                               {
                                                               }

                                                               public void Run()
                                                               {
                                                           #if NEVER
                                                                   process();
                                                           #endif
                                                               }
                                                           }
                                                           """;

    /// <summary>
    /// Source of a file-local type that overrides the virtual method of <see cref="BaseWithExcludedReferenceSource"/>
    /// </summary>
    private const string FileLocalLeafSource = """
                                               file class Leaf : Base
                                               {
                                                   public override void {|RH4103:process|}()
                                                   {
                                                   }
                                               }
                                               """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies that the rename is not offered when a document it changes, besides the diagnostic's own, holds a comment that
    /// another build compiles as code: the reference to the method stands behind the carrier, and the diagnostic is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    public async Task NoRenameIsOfferedWhenAnotherDocumentItChangesHoldsAHidingCarrier()
    {
        const string source = """
                              namespace Reihitsu.Analyzer.Test.Naming.Resources
                              {
                                  public class Calculator
                                  {
                                      public int {|RH4103:computeTotal|}(int value)
                                      {
                                          return value * 2;
                                      }
                                  }
                              }
                              """;
        const string otherSource = """
                                   namespace Reihitsu.Analyzer.Test.Naming.Resources
                                   {
                                       public class Client
                                       {
                                           public int Use(Calculator calculator)
                                           {
                                   #if !X
                                               /*
                                   #else
                                               var s = @"
                                               */
                                               int c = 1; //";
                                   #endif
                                               return calculator.computeTotal(1);
                                           }
                                       }
                                   }
                                   """;

        await Verify(source,
                     source,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherSource));
                         test.FixedState.Sources.Add(("/0/Test1.cs", otherSource));
                     });
    }

    /// <summary>
    /// Verifies that a Fix All in the solution, started from a document without a hiding carrier, renames there and leaves the
    /// method of a second document that holds a hiding carrier as it is, with its diagnostic still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-012")]
    public async Task FixAllLeavesADocumentWithAHidingCarrierUnchanged()
    {
        const string source = """
                              namespace Reihitsu.Analyzer.Test.Naming.Resources
                              {
                                  public class Calculator
                                  {
                                      public int {|RH4103:computeTotal|}(int value)
                                      {
                                          return value * 2;
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   namespace Reihitsu.Analyzer.Test.Naming.Resources
                                   {
                                       public class Calculator
                                       {
                                           public int ComputeTotal(int value)
                                           {
                                               return value * 2;
                                           }
                                       }
                                   }
                                   """;
        const string otherSource = """
                                   namespace Reihitsu.Analyzer.Test.Naming.Resources
                                   {
                                       public class Client
                                       {
                                           public int {|RH4103:useTotal|}(int value)
                                           {
                                   #if !X
                                               /*
                                   #else
                                               var s = @"
                                               */
                                               int c = 1; //";
                                   #endif
                                               return value;
                                           }
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherSource));
                         test.FixedState.Sources.Add(("/0/Test1.cs", otherSource));

                         // The diagnostic in the carrier document stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    /// <summary>
    /// Verifying diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-001")]
    [Requirement("RH4103-003")]
    public async Task VerifyDiagnostics()
    {
        const string testCode = """
                                using System;

                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    /// <summary>
                                    /// Test class
                                    /// </summary>
                                    public class TestClass
                                    {
                                        /// <summary>
                                        /// Test method
                                        /// </summary>
                                        public void {|#0:testmethod|}()
                                        {
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     /// <summary>
                                     /// Test class
                                     /// </summary>
                                     public class TestClass
                                     {
                                         /// <summary>
                                         /// Test method
                                         /// </summary>
                                         public void Testmethod()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4103MethodNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying no diagnostics for a PascalCase method name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-001")]
    public async Task VerifyNoDiagnosticsForPascalCaseMethod()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class TestClass
                                    {
                                        public void ProcessData()
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying diagnostics for a static method with wrong casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-001")]
    [Requirement("RH4103-003")]
    public async Task VerifyDiagnosticsForStaticMethodWrongCasing()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class TestClass
                                    {
                                        public static void {|#0:calculateTotal|}()
                                        {
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class TestClass
                                     {
                                         public static void CalculateTotal()
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4103MethodNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for an async method with wrong casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-001")]
    [Requirement("RH4103-003")]
    public async Task VerifyDiagnosticsForAsyncMethodWrongCasing()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class TestClass
                                    {
                                        public async Task {|#0:loadDataAsync|}()
                                        {
                                            await Task.CompletedTask;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Threading.Tasks;

                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class TestClass
                                     {
                                         public async Task LoadDataAsync()
                                         {
                                             await Task.CompletedTask;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4103MethodNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying no diagnostics for a PascalCase async method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-001")]
    public async Task VerifyNoDiagnosticsForAsyncMethod()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class TestClass
                                    {
                                        public async Task LoadDataAsync()
                                        {
                                            await Task.CompletedTask;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying diagnostics for an interface method with wrong casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-001")]
    [Requirement("RH4103-003")]
    public async Task VerifyDiagnosticsForInterfaceMethodWrongCasing()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public interface IProcessor
                                    {
                                        void {|#0:execute|}();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public interface IProcessor
                                     {
                                         void Execute();
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4103MethodNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for an abstract method with wrong casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-001")]
    [Requirement("RH4103-003")]
    public async Task VerifyDiagnosticsForAbstractMethodWrongCasing()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public abstract class AbstractBase
                                    {
                                        public abstract void {|#0:compute|}();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public abstract class AbstractBase
                                     {
                                         public abstract void Compute();
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4103MethodNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for a generic method with wrong casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-001")]
    [Requirement("RH4103-003")]
    public async Task VerifyDiagnosticsForGenericMethodWrongCasing()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class TestClass
                                    {
                                        public T {|#0:createInstance|}<T>()
                                            where T : new()
                                        {
                                            return new T();
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class TestClass
                                     {
                                         public T CreateInstance<T>()
                                             where T : new()
                                         {
                                             return new T();
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4103MethodNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying no diagnostics for a PascalCase override method
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-001")]
    public async Task VerifyNoDiagnosticsForOverrideMethod()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class BaseClass
                                    {
                                        public virtual void ProcessData()
                                        {
                                        }
                                    }

                                    public class DerivedClass : BaseClass
                                    {
                                        public override void ProcessData()
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying no diagnostics for an explicit interface implementation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-002")]
    public async Task VerifyNoDiagnosticsForExplicitInterfaceImplementation()
    {
        const string testCode = """
                                public interface IProcessor
                                {
                                    void {|#0:process|}();
                                }

                                public class Test : IProcessor
                                {
                                    void IProcessor.process()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, Diagnostics(RH4103MethodNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that interface, static, async, abstract, generic, and virtual methods, and overrides and implicit implementations of source methods are reported on their identifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-001")]
    public async Task EveryKindOfMethodWhoseOriginalDefinitionIsInSourceIsChecked()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                public interface IProcessor
                                {
                                    void {|RH4103:execute|}();
                                }

                                public abstract class C
                                {
                                    public void ProcessData()
                                    {
                                    }

                                    public static void {|RH4103:calculateTotal|}()
                                    {
                                    }

                                    public async Task {|RH4103:loadDataAsync|}()
                                    {
                                        await Task.CompletedTask;
                                    }

                                    public abstract void {|RH4103:compute|}();

                                    public T {|RH4103:createInstance|}<T>()
                                        where T : new()
                                    {
                                        return new T();
                                    }

                                    public virtual void {|RH4103:run|}()
                                    {
                                    }
                                }

                                public class Derived : C, IProcessor
                                {
                                    public override void {|RH4103:compute|}()
                                    {
                                    }

                                    public override void {|RH4103:run|}()
                                    {
                                    }

                                    public void {|RH4103:execute|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an explicit interface method implementation is not reported, and that the fix for the interface method renames it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-002")]
    public async Task ExplicitInterfaceMethodImplementationIsNotReportedAndIsRenamedWithTheInterfaceMethod()
    {
        const string testCode = """
                                public interface IProcessor
                                {
                                    void {|RH4103:process|}();
                                }

                                public class Processor : IProcessor
                                {
                                    void IProcessor.process()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public interface IProcessor
                                 {
                                     void Process();
                                 }

                                 public class Processor : IProcessor
                                 {
                                     void IProcessor.Process()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix renames each method to PascalCase together with its call, splits at the separator, and treats a name without separator or uppercase letter as one word
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-003")]
    public async Task FixRenamesMethodAndEveryCallTreatingUnseparatedLowercaseNameAsOneWord()
    {
        const string testCode = """
                                public class C
                                {
                                    public void {|RH4103:testmethod|}()
                                    {
                                    }

                                    public void {|RH4103:run_all|}()
                                    {
                                        testmethod();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class C
                                 {
                                     public void Testmethod()
                                     {
                                     }

                                     public void RunAll()
                                     {
                                         Testmethod();
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that renaming a source interface method or virtual method also renames its implicit implementation or override
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4103-003")]
    public async Task FixRenamesOverridesAndImplementationsWithTheirBase()
    {
        const string testCode = """
                                public interface IProcessor
                                {
                                    void {|RH4103:execute|}();
                                }

                                public class Processor : IProcessor
                                {
                                    public void {|RH4103:execute|}()
                                    {
                                    }
                                }

                                public class Base
                                {
                                    public virtual void {|RH4103:run|}()
                                    {
                                    }
                                }

                                public class Derived : Base
                                {
                                    public override void {|RH4103:run|}()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public interface IProcessor
                                 {
                                     void Execute();
                                 }

                                 public class Processor : IProcessor
                                 {
                                     public void Execute()
                                     {
                                     }
                                 }

                                 public class Base
                                 {
                                     public virtual void Run()
                                     {
                                     }
                                 }

                                 public class Derived : Base
                                 {
                                     public override void Run()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the fix renames each method through the renamer, so the declarations and the call in the other method change together
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("RH4103-003")]
    public async Task FixRenamesTheDeclarationAndEveryReference()
    {
        const string testCode = """
                                public class Calculator
                                {
                                    public int {|RH4103:computeTotal|}(int value)
                                    {
                                        return computeFactor(value) * 2;
                                    }

                                    private int {|RH4103:computeFactor|}(int value)
                                    {
                                        return value + 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Calculator
                                 {
                                     public int ComputeTotal(int value)
                                     {
                                         return ComputeFactor(value) * 2;
                                     }

                                     private int ComputeFactor(int value)
                                     {
                                         return value + 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a method bound to a native entry point by its own name is not reported, while a method whose literal entry point stays is reported and renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("SHARED-FIX-003")]
    public async Task ANativeEntryPointTakenFromTheMethodNameIsNotReportedAndALiteralEntryPointIsRenamed()
    {
        const string testCode = """
                                using System.Runtime.InteropServices;

                                public static class C
                                {
                                    [DllImport("libc")]
                                    public static extern int getpid();

                                    [DllImport("libc", EntryPoint = "getppid")]
                                    public static extern int {|RH4103:parentId|}();
                                }
                                """;

        const string fixedCode = """
                                 using System.Runtime.InteropServices;

                                 public static class C
                                 {
                                     [DllImport("libc")]
                                     public static extern int getpid();

                                     [DllImport("libc", EntryPoint = "getppid")]
                                     public static extern int ParentId();
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a method declared with <c>DllImport</c> and no entry point is not reported, also when it is called, because the runtime binds it by its name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("RH4103-001")]
    public async Task ADllImportMethodWithoutEntryPointIsNotReported()
    {
        const string testCode = """
                                using System.Runtime.InteropServices;

                                internal static class Native
                                {
                                    [DllImport("libc")]
                                    internal static extern int getpid();

                                    internal static int Current()
                                    {
                                        return getpid();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a method whose entry point is <c>nameof</c> of the method itself keeps its diagnostic but gets no fix, because the rename would change the entry point
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedForADllImportMethodWhoseEntryPointIsNameofTheMethod()
    {
        const string testCode = """
                                using System.Runtime.InteropServices;

                                internal static class Native
                                {
                                    [DllImport("libc", EntryPoint = nameof(getpid))]
                                    internal static extern int {|RH4103:getpid|}();
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a method declared with <c>DllImport</c> and a literal entry point is renamed, because the native function it calls stays the same
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    public async Task FixRenamesADllImportMethodWithALiteralEntryPoint()
    {
        const string testCode = """
                                using System.Runtime.InteropServices;

                                internal static class Native
                                {
                                    [DllImport("libc", EntryPoint = "getpid")]
                                    internal static extern int {|RH4103:getpid|}();

                                    internal static int Current()
                                    {
                                        return getpid();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Runtime.InteropServices;

                                 internal static class Native
                                 {
                                     [DllImport("libc", EntryPoint = "getpid")]
                                     internal static extern int Getpid();

                                     internal static int Current()
                                     {
                                         return Getpid();
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a <c>partial</c> method declared with <c>LibraryImport</c> and no entry point is not reported. No source generator runs in the test, so the missing implementation is reported by the compiler
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("RH4103-001")]
    public async Task ALibraryImportMethodWithoutEntryPointIsNotReported()
    {
        const string testCode = """
                                using System.Runtime.InteropServices;

                                internal static partial class Native
                                {
                                    [LibraryImport("libc")]
                                    internal static partial int {|CS8795:getpid|}();
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a <c>partial</c> method declared with <c>LibraryImport</c> and a literal entry point is renamed, because the native function it calls stays the same
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    public async Task FixRenamesALibraryImportMethodWithALiteralEntryPoint()
    {
        const string testCode = """
                                using System.Runtime.InteropServices;

                                internal static partial class Native
                                {
                                    [LibraryImport("libc", EntryPoint = "getpid")]
                                    internal static partial int {|CS8795:{|RH4103:getpid|}|}();
                                }
                                """;

        const string fixedCode = """
                                 using System.Runtime.InteropServices;

                                 internal static partial class Native
                                 {
                                     [LibraryImport("libc", EntryPoint = "getpid")]
                                     internal static partial int {|CS8795:Getpid|}();
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an interface method whose rename would cascade to its implementation, which overrides a member declared in a referenced assembly, keeps its diagnostic but gets no fix, because the implementing type would no longer compile; the implementation itself is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-CASING-014")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameCascadesToAnOverrideOfAReferencedAssemblyMember()
    {
        const string testCode = """
                                using Meta;

                                public interface IWorker
                                {
                                    void {|RH4103:process|}();
                                }

                                public class Middle : MetaBase, IWorker
                                {
                                    public override void process()
                                    {
                                    }
                                }
                                """;

        var reference = await CompiledAssemblyReference.CreateAsync("Meta", MetaAssemblySource);

        await Verify(testCode, testCode, test => test.TestState.AdditionalReferences.Add(reference));
    }

    /// <summary>
    /// Verifies that a direct override of a member declared in a referenced assembly is not reported, because the referenced assembly dictates its name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("RH4103-001")]
    public async Task ADirectOverrideOfAReferencedAssemblyMemberIsNotReported()
    {
        const string testCode = """
                                using Meta;

                                public class Middle : MetaBase
                                {
                                    public override void process()
                                    {
                                    }
                                }
                                """;

        var reference = await CompiledAssemblyReference.CreateAsync("Meta", MetaAssemblySource);

        await Verify(testCode, test => test.TestState.AdditionalReferences.Add(reference));
    }

    /// <summary>
    /// Verifies that every method of an override chain declared entirely in source is reported and renamed together, so the fix stays offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-CASING-014")]
    public async Task FixRenamesAnOverrideChainDeclaredInSourceTogether()
    {
        const string testCode = """
                                public abstract class SourceBase
                                {
                                    public abstract void {|RH4103:process|}();
                                }

                                public class Middle : SourceBase
                                {
                                    public override void {|RH4103:process|}()
                                    {
                                    }
                                }

                                public class Leaf : Middle
                                {
                                    public override void {|RH4103:process|}()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public abstract class SourceBase
                                 {
                                     public abstract void Process();
                                 }

                                 public class Middle : SourceBase
                                 {
                                     public override void Process()
                                     {
                                     }
                                 }

                                 public class Leaf : Middle
                                 {
                                     public override void Process()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an implicit implementation of an interface method declared in a referenced assembly is not reported, and neither is an override of that implementation in another source type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("RH4103-001")]
    public async Task AnImplementationOfAReferencedAssemblyInterfaceAndItsOverrideAreNotReported()
    {
        const string testCode = """
                                using Meta;

                                public class Middle : IMeta
                                {
                                    public virtual void process()
                                    {
                                    }
                                }

                                public class Leaf : Middle
                                {
                                    public override void process()
                                    {
                                    }
                                }
                                """;

        var reference = await CompiledAssemblyReference.CreateAsync("Meta", MetaAssemblySource);

        await Verify(testCode, test => test.TestState.AdditionalReferences.Add(reference));
    }

    /// <summary>
    /// Verifies that a method that a derived source type uses to implement an interface declared in a referenced assembly keeps its diagnostic but gets no fix, because the derived type would no longer implement the interface; the method's own type does not implement the interface, so its name is not dictated
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-CASING-014")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenADerivedTypeImplementsAReferencedAssemblyInterfaceWithTheMethod()
    {
        const string testCode = """
                                using Meta;

                                public class A
                                {
                                    public void {|RH4103:process|}()
                                    {
                                    }
                                }

                                public class B : A, IMeta
                                {
                                }
                                """;

        var reference = await CompiledAssemblyReference.CreateAsync("Meta", MetaAssemblySource);

        await Verify(testCode, testCode, test => test.TestState.AdditionalReferences.Add(reference));
    }

    /// <summary>
    /// Verifies that a method that a derived type uses to implement an interface declared in source is renamed together with the interface member, so the fix stays offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task FixRenamesAMethodThatADerivedTypeUsesToImplementASourceInterface()
    {
        const string testCode = """
                                public interface ISource
                                {
                                    void {|RH4103:process|}();
                                }

                                public class A
                                {
                                    public void {|RH4103:process|}()
                                    {
                                    }
                                }

                                public class B : A, ISource
                                {
                                }
                                """;

        const string fixedCode = """
                                 public interface ISource
                                 {
                                     void Process();
                                 }

                                 public class A
                                 {
                                     public void Process()
                                     {
                                     }
                                 }

                                 public class B : A, ISource
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an interface method declared in source, which a type implements with a method inherited from a referenced assembly, keeps its diagnostic but gets no fix, because the implementing type would no longer implement the interface
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenASourceInterfaceMethodIsImplementedByAReferencedAssemblyMember()
    {
        const string testCode = """
                                using Meta;

                                public interface ISource
                                {
                                    void {|RH4103:process|}();
                                }

                                public class Impl : MetaImpl, ISource
                                {
                                }
                                """;

        var reference = await CompiledAssemblyReference.CreateAsync("Meta", MetaAssemblySource);

        await Verify(testCode, testCode, test => test.TestState.AdditionalReferences.Add(reference));
    }

    /// <summary>
    /// Verifies that a static abstract interface method keeps its diagnostic but gets no fix when the rename would reach a <c>DllImport</c> method without entry point that implements it, because that method would then call another native function; the implementation itself is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameCascadesToADllImportImplementationWithoutEntryPoint()
    {
        const string testCode = """
                                using System.Runtime.InteropServices;

                                public interface INative
                                {
                                    static abstract int {|RH4103:getpid|}();
                                }

                                public class Native : INative
                                {
                                    [DllImport("libc")]
                                    public static extern int getpid();
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a static abstract interface method keeps its diagnostic but gets no fix when the rename would reach a <c>DllImport</c> method whose entry point is <c>nameof</c> of itself, because the entry point would change
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameCascadesToADllImportImplementationWhoseEntryPointIsNameofTheMethod()
    {
        const string testCode = """
                                using System.Runtime.InteropServices;

                                public interface INative
                                {
                                    static abstract int {|RH4103:getpid|}();
                                }

                                public class Native : INative
                                {
                                    [DllImport("libc", EntryPoint = nameof(getpid))]
                                    public static extern int {|RH4103:getpid|}();
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a static abstract interface method keeps its diagnostic but gets no fix when the rename would reach a <c>LibraryImport</c> method without entry point that implements it, which itself is not reported. No source generator runs in the test, so the missing implementation is reported before and after
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameCascadesToALibraryImportImplementationWithoutEntryPoint()
    {
        const string testCode = """
                                using System.Runtime.InteropServices;

                                public interface INative
                                {
                                    static abstract int {|RH4103:getpid|}();
                                }

                                public partial class Native : INative
                                {
                                    [LibraryImport("libc")]
                                    public static partial int {|CS8795:getpid|}();
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a static virtual interface method keeps its diagnostic but gets no fix when the rename would reach a <c>DllImport</c> method without entry point that implements it, which itself is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameOfAStaticVirtualMethodCascadesToADllImportImplementation()
    {
        const string testCode = """
                                using System.Runtime.InteropServices;

                                public interface INative
                                {
                                    static virtual int {|RH4103:getpid|}()
                                    {
                                        return 0;
                                    }
                                }

                                public class Native : INative
                                {
                                    [DllImport("libc")]
                                    public static extern int getpid();
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a static abstract interface method keeps its diagnostic but gets no fix when the rename would reach a <c>DllImport</c> method without entry point that implements it in another project, which itself is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameCascadesToADllImportImplementationInADependentProject()
    {
        const string contractCode = """
                                    public interface INative
                                    {
                                        static abstract int {|RH4103:getpid|}();
                                    }
                                    """;

        const string testCode = """
                                using System.Runtime.InteropServices;

                                public class Native : INative
                                {
                                    [DllImport("libc")]
                                    public static extern int getpid();
                                }
                                """;

        await Verify(testCode,
                     testCode,
                     test =>
                     {
                         test.TestState.AdditionalProjects["Contracts"].Sources.Add(("/Contracts/INative.cs", contractCode));
                         test.TestState.AdditionalProjectReferences.Add("Contracts");
                     });
    }

    /// <summary>
    /// Verifies that a static abstract interface method is renamed together with a <c>DllImport</c> method that implements it with a literal entry point, because the native function it calls stays the same
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    public async Task FixRenamesAStaticAbstractMethodTogetherWithADllImportImplementationWithALiteralEntryPoint()
    {
        const string testCode = """
                                using System.Runtime.InteropServices;

                                public interface INative
                                {
                                    static abstract int {|RH4103:getpid|}();
                                }

                                public class Native : INative
                                {
                                    [DllImport("libc", EntryPoint = "getpid")]
                                    public static extern int {|RH4103:getpid|}();
                                }
                                """;

        const string fixedCode = """
                                 using System.Runtime.InteropServices;

                                 public interface INative
                                 {
                                     static abstract int Getpid();
                                 }

                                 public class Native : INative
                                 {
                                     [DllImport("libc", EntryPoint = "getpid")]
                                     public static extern int Getpid();
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an override in a file-local type keeps its diagnostic but gets no fix when the rename would reach the overridden method, whose document references it in an excluded <c>#if</c> branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameCascadesFromAFileLocalOverrideToAMethodReferencedInExcludedCode()
    {
        await Verify(BaseWithExcludedReferenceSource,
                     BaseWithExcludedReferenceSource,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", FileLocalLeafSource));
                         test.FixedState.Sources.Add(("/0/Test1.cs", FileLocalLeafSource));
                     });
    }

    /// <summary>
    /// Verifies that an override in a file-local type keeps its diagnostic but gets no fix when the rename would reach the overridden method referenced in excluded code, also in documents with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameCascadesFromAFileLocalOverrideToAMethodReferencedInExcludedCodeWithCarriageReturnLineFeed()
    {
        var baseCode = NormalizeToCarriageReturnLineFeed(BaseWithExcludedReferenceSource);
        var leafCode = NormalizeToCarriageReturnLineFeed(FileLocalLeafSource);

        await Verify(baseCode,
                     baseCode,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", leafCode));
                         test.FixedState.Sources.Add(("/0/Test1.cs", leafCode));
                     });
    }

    /// <summary>
    /// Verifies that an override in a private nested type keeps its diagnostic but gets no fix when the rename would reach the overridden method, whose document references it in an excluded <c>#if</c> branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameCascadesFromAPrivateNestedOverrideToAMethodReferencedInExcludedCode()
    {
        const string leafCode = """
                                public class Outer
                                {
                                    private class Leaf : Base
                                    {
                                        public override void {|RH4103:process|}()
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(BaseWithExcludedReferenceSource,
                     BaseWithExcludedReferenceSource,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", leafCode));
                         test.FixedState.Sources.Add(("/0/Test1.cs", leafCode));
                     });
    }

    /// <summary>
    /// Verifies that a method of a private nested type keeps its diagnostic but gets no fix when the rename would reach the interface method it implements, which another document references in an excluded <c>#if</c> branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameCascadesFromAPrivateNestedImplementationToAnInterfaceMethodReferencedInExcludedCode()
    {
        const string interfaceCode = """
                                     public interface IRunner
                                     {
                                         void {|RH4103:process|}();
                                     }

                                     public static class Use
                                     {
                                         public static void Run(IRunner runner)
                                         {
                                     #if NEVER
                                             runner.process();
                                     #endif
                                         }
                                     }
                                     """;

        const string implementationCode = """
                                          public class Outer
                                          {
                                              private class Impl : IRunner
                                              {
                                                  public void {|RH4103:process|}()
                                                  {
                                                  }
                                              }
                                          }
                                          """;

        await Verify(interfaceCode,
                     interfaceCode,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", implementationCode));
                         test.FixedState.Sources.Add(("/0/Test1.cs", implementationCode));
                     });
    }

    /// <summary>
    /// Verifies that an override in a file-local type keeps its diagnostic but gets no fix when an excluded <c>#if</c> branch of the overridden method's document declares the new name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameCascadesFromAFileLocalOverrideToATypeWhoseExcludedCodeDeclaresTheNewName()
    {
        const string baseCode = """
                                public class Base
                                {
                                    public virtual void {|RH4103:process|}()
                                    {
                                    }

                                #if NEVER
                                    public void Process()
                                    {
                                    }
                                #endif
                                }
                                """;

        await Verify(baseCode,
                     baseCode,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", FileLocalLeafSource));
                         test.FixedState.Sources.Add(("/0/Test1.cs", FileLocalLeafSource));
                     });
    }

    /// <summary>
    /// Verifies that an override of a method of a referenced project is not reported, and that the overridden method keeps its diagnostic but gets no fix when its document references it in an excluded <c>#if</c> branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-CASING-014")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameCascadesFromAnOverrideToAMethodOfAReferencedProjectReferencedInExcludedCode()
    {
        const string leafCode = """
                                public class Leaf : Base
                                {
                                    public override void process()
                                    {
                                    }
                                }
                                """;

        await Verify(leafCode,
                     leafCode,
                     test =>
                     {
                         test.TestState.AdditionalProjects["BaseProject"].Sources.Add(("/BaseProject/Base.cs", BaseWithExcludedReferenceSource));
                         test.TestState.AdditionalProjectReferences.Add("BaseProject");
                     });
    }

    /// <summary>
    /// Verifies that an override in a file-local type is renamed together with the overridden method when no excluded code names either name, so the fix stays offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    public async Task FixRenamesAFileLocalOverrideTogetherWithTheOverriddenMethodWhenNoExcludedCodeNamesIt()
    {
        const string baseCode = """
                                public class Base
                                {
                                    public virtual void {|RH4103:process|}()
                                    {
                                    }

                                    public void Run()
                                    {
                                #if NEVER
                                        Stop();
                                #else
                                        process();
                                #endif
                                    }

                                    public void Stop()
                                    {
                                    }
                                }
                                """;

        const string fixedBaseCode = """
                                     public class Base
                                     {
                                         public virtual void Process()
                                         {
                                         }

                                         public void Run()
                                         {
                                     #if NEVER
                                             Stop();
                                     #else
                                             Process();
                                     #endif
                                         }

                                         public void Stop()
                                         {
                                         }
                                     }
                                     """;

        const string fixedLeafCode = """
                                     file class Leaf : Base
                                     {
                                         public override void Process()
                                         {
                                         }
                                     }
                                     """;

        await Verify(baseCode,
                     fixedBaseCode,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", FileLocalLeafSource));
                         test.FixedState.Sources.Add(("/0/Test1.cs", fixedLeafCode));
                     });
    }

    /// <summary>
    /// Verifies that an override of a method of a referenced project is not reported, and that the fix of the overridden method renames the override with it when no excluded code names either name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-CASING-014")]
    public async Task FixRenamesAnOverrideTogetherWithTheOverriddenMethodOfAReferencedProject()
    {
        const string baseCode = """
                                public class Base
                                {
                                    public virtual void {|RH4103:process|}()
                                    {
                                    }

                                    public void Run()
                                    {
                                        process();
                                    }
                                }
                                """;

        const string fixedBaseCode = """
                                     public class Base
                                     {
                                         public virtual void Process()
                                         {
                                         }

                                         public void Run()
                                         {
                                             Process();
                                         }
                                     }
                                     """;

        const string leafCode = """
                                public class Leaf : Base
                                {
                                    public override void process()
                                    {
                                    }
                                }
                                """;

        const string fixedLeafCode = """
                                     public class Leaf : Base
                                     {
                                         public override void Process()
                                         {
                                         }
                                     }
                                     """;

        await Verify(leafCode,
                     fixedLeafCode,
                     test =>
                     {
                         test.TestState.AdditionalProjects["BaseProject"].Sources.Add(("/BaseProject/Base.cs", baseCode));
                         test.TestState.AdditionalProjectReferences.Add("BaseProject");
                         test.FixedState.AdditionalProjects["BaseProject"].Sources.Add(("/BaseProject/Base.cs", fixedBaseCode));
                         test.FixedState.AdditionalProjectReferences.Add("BaseProject");
                     });
    }

    /// <summary>
    /// Verifies that overrides and implicit implementations of members declared in a referenced assembly are not reported,
    /// also through a second level of overrides declared in source
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("RH4103-001")]
    public async Task MethodsWhoseNamesAReferencedAssemblyDictatesAreNotReported()
    {
        const string metaSource = """
                                  namespace Meta
                                  {
                                      public abstract class MetaBase
                                      {
                                          public abstract void process();

                                          public abstract (int first, int second) pair();
                                      }

                                      public interface IMeta
                                      {
                                          void run();
                                      }
                                  }
                                  """;

        const string testCode = """
                                using Meta;

                                public class Worker : MetaBase, IMeta
                                {
                                    public override void process()
                                    {
                                    }

                                    public override (int first, int second) pair() => default;

                                    public void run()
                                    {
                                    }
                                }

                                public class Leaf : Worker
                                {
                                    public override void process()
                                    {
                                    }
                                }
                                """;

        var reference = await CompiledAssemblyReference.CreateAsync("Meta", metaSource);

        await Verify(testCode, test => test.TestState.AdditionalReferences.Add(reference));
    }

    /// <summary>
    /// Verifies that an implementation of a static abstract interface method declared in a referenced assembly is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("RH4103-001")]
    public async Task AnImplementationOfAStaticAbstractMethodOfAReferencedAssemblyIsNotReported()
    {
        const string metaSource = """
                                  namespace Meta
                                  {
                                      public interface IFactory
                                      {
                                          static abstract int create();
                                      }
                                  }
                                  """;

        const string testCode = """
                                using Meta;

                                public class Factory : IFactory
                                {
                                    public static int create()
                                    {
                                        return 0;
                                    }
                                }
                                """;

        var reference = await CompiledAssemblyReference.CreateAsync("Meta", metaSource);

        await Verify(testCode, test => test.TestState.AdditionalReferences.Add(reference));
    }

    /// <summary>
    /// Verifies that an implementation of an interface method of a referenced project is not reported, and that the fix of
    /// the interface method, which is reported in its own project, renames the implementation with it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("SHARED-CASING-007")]
    public async Task AnImplementationOfAnInterfaceMethodOfAReferencedProjectIsNotReportedAndRenamedWithIt()
    {
        const string contractCode = """
                                    public interface IContract
                                    {
                                        void {|RH4103:run|}();
                                    }
                                    """;

        const string fixedContractCode = """
                                         public interface IContract
                                         {
                                             void Run();
                                         }
                                         """;

        const string testCode = """
                                public class Impl : IContract
                                {
                                    public void run()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class Impl : IContract
                                 {
                                     public void Run()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.TestState.AdditionalProjects["Contracts"].Sources.Add(("/Contracts/IContract.cs", contractCode));
                         test.TestState.AdditionalProjectReferences.Add("Contracts");
                         test.FixedState.AdditionalProjects["Contracts"].Sources.Add(("/Contracts/IContract.cs", fixedContractCode));
                         test.FixedState.AdditionalProjectReferences.Add("Contracts");
                     });
    }

    /// <summary>
    /// Verifies that a Fix All, at every scope, renames the method of the document without a tab, also where a document that
    /// holds a tab uses it, keeps that document's tabs, and leaves the method declared there as it is, with its diagnostic
    /// still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    public async Task FixAllLeavesTheDiagnosticsOfADocumentWithATabAndRenamesUsesThere()
    {
        const string source = """
                              public class C
                              {
                                  public int {|RH4103:compute|}(int value)
                                  {
                                      return value;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   public class C
                                   {
                                       public int Compute(int value)
                                       {
                                           return value;
                                       }
                                   }
                                   """;
        const string otherSource = """
                                   public class D
                                   {
                                   →public int {|RH4103:use|}(C c)
                                   →{
                                   →→return c.compute(1);
                                   →}
                                   }
                                   """;
        const string fixedOtherSource = """
                                        public class D
                                        {
                                        →public int {|RH4103:use|}(C c)
                                        →{
                                        →→return c.Compute(1);
                                        →}
                                        }
                                        """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ExpandWhitespaceMarkers(otherSource)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ExpandWhitespaceMarkers(fixedOtherSource)));

                         // The diagnostic in the document that holds the tab stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that a Fix All renames a method whose overload would receive the same name and shares its line with a comment:
    /// the two renames do not conflict, so the methods are no group, and only the overload is left as it is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-010")]
    [Requirement("SHARED-FIX-017")]
    public async Task FixAllRenamesAMethodWhoseOverloadSharesItsLineWithAComment()
    {
        const string source = """
                              public class C
                              {
                                  public int {|RH4103:compute|}()
                                  {
                                      return 1;
                                  }

                                  public int {|RH4103:compute|}(int value) // echo
                                  {
                                      return value;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   public class C
                                   {
                                       public int Compute()
                                       {
                                           return 1;
                                       }

                                       public int {|RH4103:compute|}(int value) // echo
                                       {
                                           return value;
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     static test =>
                            {
                                // The diagnostic that keeps no fix is marked in the expected source
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                test.NumberOfIncrementalIterations = 1;
                                test.NumberOfFixAllIterations = 1;
                            });
    }

    /// <summary>
    /// Verifies that a Fix All renames a method whose overload would receive the same name and stands in a document that holds
    /// a tab RH5601 reports: the two renames do not conflict, so the methods are no group, and only the overload is left as it is
    /// </summary>
    /// <param name="otherPath">Path of the document that lets no fix be offered, which sorts in front of or behind the other document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-010")]
    [Requirement("SHARED-FIX-015")]
    [DataRow("/0/Other.cs", DisplayName = "Withheld document first")]
    [DataRow("/0/Test1.cs", DisplayName = "Withheld document last")]
    public async Task FixAllRenamesAMethodWhoseOverloadStandsInADocumentWithATab(string otherPath)
    {
        const string source = """
                              public partial class C
                              {
                                  public int {|RH4103:compute|}()
                                  {
                                      return 1;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   public partial class C
                                   {
                                       public int Compute()
                                       {
                                           return 1;
                                       }
                                   }
                                   """;
        const string otherSource = """
                                   public partial class C
                                   {
                                   →public int {|RH4103:compute|}(int value)
                                   →{
                                   →→return value;
                                   →}
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add((otherPath, ExpandWhitespaceMarkers(otherSource)));
                         test.FixedState.Sources.Add((otherPath, ExpandWhitespaceMarkers(otherSource)));

                         // The diagnostic that keeps no fix is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that a Fix All renames a method whose overload would receive the same name and stands in a document that holds
    /// a hiding carrier: the two renames do not conflict, so the methods are no group, and only the overload is left as it is
    /// </summary>
    /// <param name="otherPath">Path of the document that lets no fix be offered, which sorts in front of or behind the other document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-010")]
    [Requirement("SHARED-FIX-012")]
    [DataRow("/0/Other.cs", DisplayName = "Withheld document first")]
    [DataRow("/0/Test1.cs", DisplayName = "Withheld document last")]
    public async Task FixAllRenamesAMethodWhoseOverloadStandsInADocumentWithAHidingCarrier(string otherPath)
    {
        const string source = """
                              public partial class C
                              {
                                  public int {|RH4103:compute|}()
                                  {
                                      return 1;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   public partial class C
                                   {
                                       public int Compute()
                                       {
                                           return 1;
                                       }
                                   }
                                   """;
        const string otherSource = """
                                   public partial class C
                                   {
                                       public int {|RH4103:compute|}(int value)
                                       {
                                   #if !X
                                           /*
                                   #else
                                           var s = @"
                                           */
                                           int c = 1; //";
                                   #endif
                                           return value;
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add((otherPath, otherSource));
                         test.FixedState.Sources.Add((otherPath, otherSource));

                         // The diagnostic that keeps no fix is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that a Fix All renames one of two overloads that would receive the same name when a third document that uses
    /// the other one holds a hiding carrier: the two renames do not conflict, so the methods are no group, and only the
    /// overload whose rename would change the third document is left as it is
    /// </summary>
    /// <param name="call">Call in the document with the hiding carrier</param>
    /// <param name="firstName">Name of the overload without a parameter after the fix</param>
    /// <param name="secondName">Name of the overload with a parameter after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-010")]
    [Requirement("SHARED-FIX-012")]
    [DataRow("compute()", "{|RH4103:compute|}", "Compute", DisplayName = "First overload used next to the carrier")]
    [DataRow("compute(1)", "Compute", "{|RH4103:compute|}", DisplayName = "Second overload used next to the carrier")]
    public async Task FixAllRenamesAMethodWhoseOverloadIsUsedInADocumentWithAHidingCarrier(string call, string firstName, string secondName)
    {
        const string source = """
                              public partial class C
                              {
                                  public int {|RH4103:compute|}()
                                  {
                                      return 1;
                                  }
                              }
                              """;
        var fixedSource = $$"""
                            public partial class C
                            {
                                public int {{firstName}}()
                                {
                                    return 1;
                                }
                            }
                            """;
        const string secondSource = """
                                    public partial class C
                                    {
                                        public int {|RH4103:compute|}(int value)
                                        {
                                            return value;
                                        }
                                    }
                                    """;
        var fixedSecondSource = $$"""
                                  public partial class C
                                  {
                                      public int {{secondName}}(int value)
                                      {
                                          return value;
                                      }
                                  }
                                  """;
        var otherSource = $$"""
                            public partial class C
                            {
                                private int M()
                                {
                            #if !X
                                    /*
                            #else
                                    var s = @"
                                    */
                                    int c = 1; //";
                            #endif
                                    return {{call}};
                                }
                            }
                            """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add(secondSource);
                         test.TestState.Sources.Add(otherSource);
                         test.FixedState.Sources.Add(fixedSecondSource);
                         test.FixedState.Sources.Add(otherSource);

                         // The diagnostic that keeps no fix is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that no fix is offered where the new name alone would refer to the parameter there, so the renamer qualifies the
    /// reference and lays out the directive lines above it, which can be text of a string in another build
    /// </summary>
    /// <param name="lines">Lines inside the string of the uncompiled branch</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("··#pragma warning disable X", "\n", DisplayName = "Pragma, LF")]
    [DataRow("··#pragma warning disable X", "\r\n", DisplayName = "Pragma, CRLF")]
    [DataRow("→#region→A···\n#endregion", "\n", DisplayName = "Region with tabs, LF")]
    [DataRow("→#region→A···\n#endregion", "\r\n", DisplayName = "Region with tabs, CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task NoFixIsOfferedWhenAQualifiedReferenceStandsBelowADirectiveLineNextToAnOpeningOfAString(string lines, string endOfLine)
    {
        var source = $$"""
                       class C
                       {
                           void {|RH4103:run|}()
                           {
                           }

                           void Use(System.Action Run)
                           {
                       #if NEVER
                           var s = @"
                       {{lines}}
                       ";
                       #endif
                               run();
                           }
                       }
                       """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class Calculator
                                    {
                                        public int {|#0:computeTotal|}(int value)
                                        {
                                            return computeFactor(value) * 2;
                                        }

                                        private int {|#1:computeFactor|}(int value)
                                        {
                                            return value + 1;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class Calculator
                                     {
                                         public int ComputeTotal(int value)
                                         {
                                             return ComputeFactor(value) * 2;
                                         }

                                         private int ComputeFactor(int value)
                                         {
                                             return value + 1;
                                         }
                                     }
                                 }
                                 """;

        // The first reported method calls the second, so the batch has to rewrite the invocation together
        // with both declarations
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH4103MethodNameCasingAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}