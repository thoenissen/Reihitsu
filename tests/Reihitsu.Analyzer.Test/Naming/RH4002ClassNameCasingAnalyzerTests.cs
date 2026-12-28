using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Naming;
using Reihitsu.Analyzer.Rules.Naming;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Naming;

/// <summary>
/// Test methods for <see cref="RH4002ClassNameCasingAnalyzer"/> and <see cref="RH4002ClassNameCasingCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH4002ClassNameCasingAnalyzerTests : BatchCodeFixTestsBase<RH4002ClassNameCasingAnalyzer, RH4002ClassNameCasingCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4002-001")]
    [Requirement("RH4002-002")]
    public async Task VerifyDiagnostics()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;
                                using System.Text;
                                using System.Threading.Tasks;

                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    /// <summary>
                                    /// Test class
                                    /// </summary>
                                    public class {|#0:testClass|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;
                                 using System.Linq;
                                 using System.Text;
                                 using System.Threading.Tasks;

                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     /// <summary>
                                     /// Test class
                                     /// </summary>
                                     public class TestClass
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4002ClassNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying no diagnostics for a PascalCase class name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4002-001")]
    public async Task VerifyNoDiagnosticsForPascalCaseClass()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class OrderProcessor
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying diagnostics for an abstract class with wrong casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4002-001")]
    [Requirement("RH4002-002")]
    public async Task VerifyDiagnosticsForAbstractClassWrongCasing()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public abstract class {|#0:abstractService|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public abstract class AbstractService
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4002ClassNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for a static class with wrong casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4002-001")]
    [Requirement("RH4002-002")]
    public async Task VerifyDiagnosticsForStaticClassWrongCasing()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public static class {|#0:helperUtils|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public static class HelperUtils
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4002ClassNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for a sealed class with wrong casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4002-001")]
    [Requirement("RH4002-002")]
    public async Task VerifyDiagnosticsForSealedClassWrongCasing()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public sealed class {|#0:sealedImpl|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public sealed class SealedImpl
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4002ClassNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for a nested class with wrong casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4002-001")]
    [Requirement("RH4002-002")]
    public async Task VerifyDiagnosticsForNestedClassWrongCasing()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class OuterClass
                                    {
                                        public class {|#0:nestedHelper|}
                                        {
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class OuterClass
                                     {
                                         public class NestedHelper
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4002ClassNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying no diagnostics for a PascalCase generic class
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4002-001")]
    public async Task VerifyNoDiagnosticsForGenericClass()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class Container<T>
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying diagnostics for a generic class with wrong casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4002-001")]
    [Requirement("RH4002-002")]
    public async Task VerifyDiagnosticsForGenericClassWrongCasing()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class {|#0:container|}<T>
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class Container<T>
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4002ClassNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying diagnostics for an internal class with wrong casing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4002-001")]
    [Requirement("RH4002-002")]
    public async Task VerifyDiagnosticsForInternalClassWrongCasing()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    internal class {|#0:internalHelper|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     internal class InternalHelper
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4002ClassNameCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying no diagnostics for an internal PascalCase class
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4002-001")]
    public async Task VerifyNoDiagnosticsForInternalPascalCaseClass()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    internal class InternalHelper
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that PascalCase accepts an uppercase start followed by letters and digits, an acronym included, and rejects a lowercase start, a separator, and a leading underscore
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-001")]
    [Requirement("RH4002-001")]
    public async Task PascalCaseAcceptsLettersAndDigitsAndRejectsLowercaseStartsAndSeparators()
    {
        const string testCode = """
                                class Order2
                                {
                                }

                                class HTTPClient
                                {
                                }

                                class {|RH4002:order|}
                                {
                                }

                                class {|RH4002:Order_Line|}
                                {
                                }

                                class {|RH4002:_Invoice|}
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that nested, static, generic, and internal classes are checked and reported on their identifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4002-001")]
    public async Task ClassesAreCheckedWhateverTheirModifiersTypeParametersOrNesting()
    {
        const string testCode = """
                                public class OrderProcessor
                                {
                                    public class {|RH4002:nestedHelper|}
                                    {
                                    }
                                }

                                public static class {|RH4002:helperUtils|}
                                {
                                }

                                public class {|RH4002:container|}<T>
                                {
                                }

                                internal class InternalHelper
                                {
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix renames each class to PascalCase together with its uses as a field type and in an object creation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4002-002")]
    public async Task FixRenamesClassAndEveryReference()
    {
        const string testCode = """
                                public class {|RH4002:orderProcessor|}
                                {
                                    private readonly paymentGateway _gateway = new paymentGateway();

                                    public int Total => _gateway.Amount;
                                }

                                public class {|RH4002:paymentGateway|}
                                {
                                    public int Amount { get; set; }
                                }
                                """;

        const string fixedCode = """
                                 public class OrderProcessor
                                 {
                                     private readonly PaymentGateway _gateway = new PaymentGateway();

                                     public int Total => _gateway.Amount;
                                 }

                                 public class PaymentGateway
                                 {
                                     public int Amount { get; set; }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that the class is still reported but no fix is offered when another file declares a class of the new name in the same namespace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NoFixIsOfferedWhenAnotherFileOfTheNamespaceDeclaresTheNewName()
    {
        const string testCode = """
                                namespace N
                                {
                                    class {|RH4002:order|}
                                    {
                                    }
                                }
                                """;

        const string otherFileCode = """
                                     namespace N
                                     {
                                         class Order
                                         {
                                         }
                                     }
                                     """;

        await Verify(testCode,
                     testCode,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherFileCode));
                         test.FixedState.Sources.Add(("/0/Test1.cs", otherFileCode));
                     });
    }

    /// <summary>
    /// Verifies that a file-local type of the new name in another file does not collide, so the class is renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task FixIsOfferedWhenAnotherFileDeclaresFileLocalTypeOfTheNewName()
    {
        const string testCode = """
                                namespace N
                                {
                                    class {|RH4002:order|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     class Order
                                     {
                                     }
                                 }
                                 """;

        const string otherFileCode = """
                                     namespace N
                                     {
                                         file class Order
                                         {
                                         }
                                     }
                                     """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherFileCode));
                         test.FixedState.Sources.Add(("/0/Test1.cs", otherFileCode));
                     });
    }

    /// <summary>
    /// Verifies that a type of the new name with another number of type parameters does not collide, so the generic class is renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task FixIsOfferedWhenTheTypeOfTheNewNameHasAnotherNumberOfTypeParameters()
    {
        const string testCode = """
                                namespace N
                                {
                                    class {|RH4002:order|}<T>
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     class Order<T>
                                     {
                                     }
                                 }
                                 """;

        const string otherFileCode = """
                                     namespace N
                                     {
                                         class Order
                                         {
                                         }
                                     }
                                     """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherFileCode));
                         test.FixedState.Sources.Add(("/0/Test1.cs", otherFileCode));
                     });
    }

    /// <summary>
    /// Verifies that a file-local type of the new name in the same file collides, so the class is still reported but no fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NoFixIsOfferedWhenFileLocalTypeOfTheNewNameIsInTheSameFile()
    {
        const string testCode = """
                                namespace N
                                {
                                    class {|RH4002:order|}
                                    {
                                    }

                                    file class Order
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a nested class is still reported but no fix is offered when the new name would equal the name of one of its members, which adds a compile error inside the containing type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NoFixIsOfferedWhenRenamingANestedClassAddsACompileErrorInItsContainingType()
    {
        const string testCode = """
                                class Outer
                                {
                                    class {|RH4002:order|}
                                    {
                                        public int Order;
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a class declared directly in a namespace keeps its diagnostic but gets no fix when its new name is the name of one of its fields
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenANamespaceClassWouldHaveAFieldOfItsName()
    {
        const string testCode = """
                                namespace N
                                {
                                    class {|RH4002:order|}
                                    {
                                        public int Order;
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a class declared in a file-scoped namespace keeps its diagnostic but gets no fix when its new name is the name of one of its methods
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenAFileScopedNamespaceClassWouldHaveAMethodOfItsName()
    {
        const string testCode = """
                                namespace N;

                                class {|RH4002:order|}
                                {
                                    public void Order()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a class declared at file level keeps its diagnostic but gets no fix when its new name is the name of one of its nested types
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenAFileLevelClassWouldHaveANestedTypeOfItsName()
    {
        const string testCode = """
                                class {|RH4002:order|}
                                {
                                    class Order
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a class declared directly in a namespace keeps its diagnostic but gets no fix when its new name is the name of one of its type parameters
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenANamespaceClassWouldHaveATypeParameterOfItsName()
    {
        const string testCode = """
                                namespace N
                                {
                                    class {|RH4002:order|}<Order>
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a class is renamed when a reference to it would bind to a nested type of the new name, because the renamer qualifies that reference so it keeps referring to the class
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task FixQualifiesAReferenceThatANestedTypeOfTheNewNameWouldCapture()
    {
        const string testCode = """
                                namespace N
                                {
                                    class X
                                    {
                                        class Order
                                        {
                                        }

                                        order _value;
                                    }

                                    class {|RH4002:order|}
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     class X
                                     {
                                         class Order
                                         {
                                         }

                                         N.Order _value;
                                     }

                                     class Order
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a nested class of a generic base type is renamed when a reference to it in a derived type would bind to a
    /// nested type of the new name, because the renamer qualifies that reference with the generic base type, whatever type argument
    /// that base type has
    /// </summary>
    /// <param name="typeArgument">Type argument of the base type, as the derived type and the qualifier write it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [DataRow("int")]
    [DataRow("int[]")]
    [DataRow("(int, int)")]
    public async Task FixQualifiesAReferenceWithTheGenericBaseTypeThatANestedTypeOfTheNewNameWouldCapture(string typeArgument)
    {
        var testCode = $$"""
                         class Base<T>
                         {
                             public class {|RH4002:item|}
                             {
                             }
                         }

                         class Derived : Base<{{typeArgument}}>
                         {
                             private class Item
                             {
                             }

                             item _value;
                         }
                         """;

        var fixedCode = $$"""
                          class Base<T>
                          {
                              public class Item
                              {
                              }
                          }

                          class Derived : Base<{{typeArgument}}>
                          {
                              private class Item
                              {
                              }

                              Base<{{typeArgument}}>.Item _value;
                          }
                          """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a class declared outside every namespace is renamed when a reference to it would bind to a nested type of
    /// the new name, because the renamer qualifies that reference with <c>global::</c> so it keeps referring to the class
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task FixQualifiesAReferenceWithGlobalThatANestedTypeOfTheNewNameWouldCapture()
    {
        const string testCode = """
                                class X
                                {
                                    class Order
                                    {
                                    }

                                    order _value;
                                }

                                class {|RH4002:order|}
                                {
                                }
                                """;

        const string fixedCode = """
                                 class X
                                 {
                                     class Order
                                     {
                                     }

                                     global::Order _value;
                                 }

                                 class Order
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a class keeps its diagnostic but gets no fix when code in an excluded <c>#if</c> branch references it, because the rename would leave that reference behind
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenExcludedCodeReferencesTheClass()
    {
        const string testCode = """
                                public class C
                                {
                                #if NEVER
                                    public order Create() => new order();
                                #endif

                                    public order Get() => new order();
                                }

                                public class {|RH4002:order|}
                                {
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a partial class keeps its diagnostic but gets no fix when another part, declared in another file, has a member of its new name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenAnotherPartOfAPartialClassHasAMemberOfTheNewName()
    {
        const string testCode = """
                                namespace N
                                {
                                    partial class {|RH4002:order|}
                                    {
                                    }
                                }
                                """;

        const string otherFileCode = """
                                     namespace N
                                     {
                                         partial class {|RH4002:order|}
                                         {
                                             public int Order;
                                         }
                                     }
                                     """;

        await Verify(testCode,
                     testCode,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherFileCode));
                         test.FixedState.Sources.Add(("/0/Test1.cs", otherFileCode));
                     });
    }

    /// <summary>
    /// Verifies that a class keeps its diagnostic but gets no fix when code in an excluded <c>#if</c> branch of another file references it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenExcludedCodeOfAnotherFileReferencesTheClass()
    {
        const string testCode = """
                                public class {|RH4002:order|}
                                {
                                }
                                """;

        const string otherFileCode = """
                                     public class C
                                     {
                                     #if NEVER
                                         public order Create() => new order();
                                     #endif
                                     }
                                     """;

        await Verify(testCode,
                     testCode,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", otherFileCode));
                         test.FixedState.Sources.Add(("/0/Test1.cs", otherFileCode));
                     });
    }

    /// <summary>
    /// Verifies that a class declared directly in a namespace is renamed when only an inherited member has its new name, because a member that the class does not declare may have its name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task FixIsOfferedWhenOnlyAnInheritedMemberHasTheNewName()
    {
        const string testCode = """
                                namespace N
                                {
                                    class Base
                                    {
                                        public int Order;
                                    }

                                    class {|RH4002:order|} : Base
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace N
                                 {
                                     class Base
                                     {
                                         public int Order;
                                     }

                                     class Order : Base
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the example of a derived name that the rule still reports: <c>_注文</c> becomes <c>注文</c>, which does
    /// not start with an uppercase letter, so the class is still reported but not fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-008")]
    [Requirement("RH4002-002")]
    public async Task NoFixIsOfferedWhenTheRuleStillReportsTheDerivedNameOfACaselessName()
    {
        const string testCode = """
                                class {|RH4002:_注文|}
                                {
                                    void M(int _ϒx)
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies, one name at a time, that a class whose derived name the rule still reports is still reported but not
    /// fixed: the first word starts with a letter without case, or with a letter without a one-character uppercase mapping
    /// </summary>
    /// <param name="oldName">The reported class name</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-008")]
    [Requirement("RH4002-002")]
    [DataRow("_注文")]
    [DataRow("注文_明細")]
    [DataRow("_ßx")]
    [DataRow("ß_x")]
    [DataRow("_ŉx")]
    public async Task NoFixIsOfferedWhenTheRuleStillReportsTheDerivedName(string oldName)
    {
        var testCode = $$"""
                         public class {|RH4002:{{oldName}}|}
                         {
                         }
                         """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that Fix All leaves the class whose derived name the rule still reports, and renames the other class of
    /// the document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-008")]
    [Requirement("RH4002-002")]
    public async Task FixAllSkipsTheClassWhoseDerivedNameTheRuleStillReports()
    {
        const string testCode = """
                                public class {|RH4002:_注文|}
                                {
                                }

                                public class {|RH4002:order_line|}
                                {
                                }
                                """;

        const string fixedCode = """
                                 public class {|RH4002:_注文|}
                                 {
                                 }

                                 public class OrderLine
                                 {
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static test =>
                            {
                                // The diagnostics that keep no fix are marked in the expected source
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                test.NumberOfFixAllIterations = 1;
                            });
    }

    /// <summary>
    /// Verifies that a class keeps its diagnostic but gets no fix when its new name would win over a class that a <c>using</c>
    /// directive imports and its namespace uses today
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NoFixIsOfferedWhenTheNewNameWouldWinOverAnImportedClass()
    {
        const string testCode = """
                                namespace Other
                                {
                                    public class Order
                                    {
                                    }
                                }

                                namespace N
                                {
                                    using Other;

                                    public class {|RH4002:order|}
                                    {
                                    }

                                    public class Shop
                                    {
                                        public Order Create() => new Order();
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a class is renamed to the name of a member of an interface it implements, because its rename cascade holds only its constructor besides the class, and a constructor cannot implement an interface member
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task FixRenamesAClassToTheNameOfAMemberOfAnInterfaceItImplements()
    {
        const string testCode = """
                                public interface IHasProcessor
                                {
                                    int Processor => 1;
                                }

                                public class {|RH4002:processor|} : IHasProcessor
                                {
                                }
                                """;

        const string fixedCode = """
                                 public interface IHasProcessor
                                 {
                                     int Processor => 1;
                                 }

                                 public class Processor : IHasProcessor
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a class is renamed to the name of a member of an interface that a class derived from it implements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task FixRenamesAClassToTheNameOfAMemberOfAnInterfaceThatADerivedClassImplements()
    {
        const string testCode = """
                                public interface IHasProcessor
                                {
                                    int Processor => 1;
                                }

                                public class {|RH4002:processor|}
                                {
                                }

                                public class Derived : processor, IHasProcessor
                                {
                                }
                                """;

        const string fixedCode = """
                                 public interface IHasProcessor
                                 {
                                     int Processor => 1;
                                 }

                                 public class Processor
                                 {
                                 }

                                 public class Derived : Processor, IHasProcessor
                                 {
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a combining mark and a letter number are accepted in a PascalCase class name, while a name that starts
    /// with a lowercase letter is still reported and keeps its combining mark in the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-001")]
    [Requirement("RH4002-001")]
    public async Task CombiningMarksAndLetterNumbersAreAcceptedInPascalCase()
    {
        const string acute = "\u0301";
        const string twelve = "\u216B";

        const string testCode = $$"""
                                  class Cafe{{acute}}
                                  {
                                  }

                                  class Class{{twelve}}
                                  {
                                  }

                                  class {|RH4002:re{{acute}}sume|}
                                  {
                                  }
                                  """;

        const string fixedCode = $$"""
                                   class Cafe{{acute}}
                                   {
                                   }

                                   class Class{{twelve}}
                                   {
                                   }

                                   class Re{{acute}}sume
                                   {
                                   }
                                   """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that connector punctuation other than <c>_</c>, such as a fullwidth low line or an undertie, is accepted in a
    /// PascalCase class name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-001")]
    [Requirement("RH4002-001")]
    public async Task ConnectorPunctuationOtherThanUnderscoreIsAcceptedInPascalCase()
    {
        const string fullwidthLowLine = "\uFF3F";
        const string undertie = "\u203F";

        const string testCode = $$"""
                                  class First{{fullwidthLowLine}}Name
                                  {
                                  }

                                  class Order{{undertie}}line
                                  {
                                  }
                                  """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the fix keeps a combining mark and connector punctuation other than <c>_</c> in their word, and splits
    /// words only at <c>_</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-006")]
    [Requirement("RH4002-002")]
    public async Task FixKeepsCombiningMarksAndConnectorPunctuationInTheirWord()
    {
        const string acute = "\u0301";
        const string undertie = "\u203F";

        const string testCode = $$"""
                                  class {|RH4002:cafe{{acute}}_bar|}
                                  {
                                  }

                                  class {|RH4002:order{{undertie}}line|}
                                  {
                                  }
                                  """;

        const string fixedCode = $$"""
                                   class Cafe{{acute}}Bar
                                   {
                                   }

                                   class Order{{undertie}}line
                                   {
                                   }
                                   """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that no fix is offered where the new name alone would refer to the nested class there, so the renamer qualifies the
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
                           class Order
                           {
                           }
                       #if NEVER
                           string _s = @"
                       {{lines}}
                       ";
                       #endif
                           order _value;
                       }

                       class {|RH4002:order|}
                       {
                       }
                       """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies the other side: without a nested class of the new name, the renamer only replaces the name, so the fix is offered
    /// and leaves the directive line above the reference as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixKeepsADirectiveLineAboveARenamedReferenceNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"
                              ··#pragma warning disable X
                              ";
                              #endif
                                  order _value;
                              }

                              class {|RH4002:order|}
                              {
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = @"
                                   ··#pragma warning disable X
                                   ";
                                   #endif
                                       Order _value;
                                   }

                                   class Order
                                   {
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered where the renamer qualifies a reference and the directive line stands above another member,
    /// which the renamer leaves as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixIsOfferedWhenTheDirectiveLineStandsAboveAnotherMemberThanTheQualifiedReference(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  class Order
                                  {
                                  }
                              #if NEVER
                                  string _s = @"
                              ··#pragma warning disable X
                              ";
                              #endif
                                  int _a;
                                  order _value;
                              }

                              class {|RH4002:order|}
                              {
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       class Order
                                       {
                                       }
                                   #if NEVER
                                       string _s = @"
                                   ··#pragma warning disable X
                                   ";
                                   #endif
                                       int _a;
                                       global::Order _value;
                                   }

                                   class Order
                                   {
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered where the renamer qualifies the reference below the directive line but leaves the line as
    /// written, because it starts in column 0
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixIsOfferedWhenTheResultKeepsTheDirectiveLineAboveTheQualifiedReference(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  class Order
                                  {
                                  }
                              #if NEVER
                                  string _s = @"
                              #pragma→warning disable X···
                              ";
                              #endif
                                  order _value;
                              }

                              class {|RH4002:order|}
                              {
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       class Order
                                       {
                                       }
                                   #if NEVER
                                       string _s = @"
                                   #pragma→warning disable X···
                                   ";
                                   #endif
                                       global::Order _value;
                                   }

                                   class Order
                                   {
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies the other side: a regular string is no opening, so the directive line above the reference the renamer qualifies
    /// does not withhold the fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-018")]
    public async Task FixIsOfferedWhenAQualifiedReferenceStandsBelowADirectiveLineNextToARegularString()
    {
        const string source = """
                              class C
                              {
                                  class Order
                                  {
                                  }
                              #if NEVER
                                  string _s = "a";
                              ··#pragma warning disable X
                              #endif
                                  order _value;
                              }

                              class {|RH4002:order|}
                              {
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       class Order
                                       {
                                       }
                                   #if NEVER
                                       string _s = "a";
                                   #pragma warning disable X
                                   #endif
                                       global::Order _value;
                                   }

                                   class Order
                                   {
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), "\n");
    }

    /// <summary>
    /// Verifies that the directives that open and close the uncompiled branch, which are active, do not withhold the fix where the
    /// renamer lays them out next to an opening
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-018")]
    public async Task FixIsOfferedWhenOnlyTheDirectivesOfTheBranchItselfStandAboveTheQualifiedReference()
    {
        const string source = """
                              class C
                              {
                                  class Order
                                  {
                                  }
                              ··#if NEVER
                                  string _s = @"a";
                              ··#endif
                                  order _value;
                              }

                              class {|RH4002:order|}
                              {
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       class Order
                                       {
                                       }
                                   #if NEVER
                                       string _s = @"a";
                                   #endif
                                       global::Order _value;
                                   }

                                   class Order
                                   {
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), "\n");
    }

    /// <summary>
    /// Verifies that no fix is offered where the rename changes one directive line and leaves another one with the same text as
    /// written: what happens to the changed line decides
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task NoFixIsOfferedWhenAnotherDirectiveLineWithTheSameTextStaysNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  class Order
                                  {
                                  }
                              #if NEVER
                                  string _s = @"
                              ··#pragma warning disable X
                              ";
                              #endif
                                  int _a;
                              #if NEVER
                                  string _t = @"
                              ··#pragma warning disable X
                              ";
                              #endif
                                  order _value;
                              }

                              class {|RH4002:order|}
                              {
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies that no fix is offered where the directive line the rename changes stands in another document, although the
    /// document of the diagnostic holds no directive
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task NoFixIsOfferedWhenTheQualifiedReferenceStandsBelowADirectiveLineOfAnotherDocumentNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class {|RH4002:order|}
                              {
                              }
                              """;
        const string otherSource = """
                                   class C
                                   {
                                       class Order
                                       {
                                       }
                                   #if NEVER
                                       string _s = @"
                                   ··#pragma warning disable X
                                   ";
                                   #endif
                                       order _value;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine),
                     ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine),
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(ExpandWhitespaceMarkers(otherSource), endOfLine)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(ExpandWhitespaceMarkers(otherSource), endOfLine)));
                     });
    }

    /// <summary>
    /// Verifies the other side: without a nested class of the new name in the other document, the fix is offered and leaves the
    /// directive line there as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixKeepsADirectiveLineAboveARenamedReferenceInAnotherDocumentNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class {|RH4002:order|}
                              {
                              }
                              """;
        const string otherSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = @"
                                   ··#pragma warning disable X
                                   ";
                                   #endif
                                       order _value;
                                   }
                                   """;
        const string fixedSource = """
                                   class Order
                                   {
                                   }
                                   """;
        const string fixedOtherSource = """
                                        class C
                                        {
                                        #if NEVER
                                            string _s = @"
                                        ··#pragma warning disable X
                                        ";
                                        #endif
                                            Order _value;
                                        }
                                        """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine),
                     ConvertEndOfLine(ExpandWhitespaceMarkers(fixedSource), endOfLine),
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(ExpandWhitespaceMarkers(otherSource), endOfLine)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ConvertEndOfLine(ExpandWhitespaceMarkers(fixedOtherSource), endOfLine)));
                     });
    }

    /// <summary>
    /// Verifies that an opening in the document of the diagnostic says nothing about a directive line in the other document, which
    /// holds none, so the fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-018")]
    public async Task FixIsOfferedWhenTheOpeningOfAStringStandsInAnotherDocumentThanTheDirectiveLine()
    {
        const string source = """
                              #if NEVER
                              class A
                              {
                                  string _s = @"a";
                              }
                              #endif

                              class {|RH4002:order|}
                              {
                              }
                              """;
        const string otherSource = """
                                   class C
                                   {
                                       class Order
                                       {
                                       }
                                   #if NEVER
                                       string _s = "a";
                                   ··#pragma warning disable X
                                   #endif
                                       order _value;
                                   }
                                   """;
        const string fixedSource = """
                                   #if NEVER
                                   class A
                                   {
                                       string _s = @"a";
                                   }
                                   #endif

                                   class Order
                                   {
                                   }
                                   """;
        const string fixedOtherSource = """
                                        class C
                                        {
                                            class Order
                                            {
                                            }
                                        #if NEVER
                                            string _s = "a";
                                        #pragma warning disable X
                                        #endif
                                            global::Order _value;
                                        }
                                        """;

        await Verify(ExpandWhitespaceMarkers(source),
                     ExpandWhitespaceMarkers(fixedSource),
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ExpandWhitespaceMarkers(otherSource)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ExpandWhitespaceMarkers(fixedOtherSource)));
                     });
    }

    /// <summary>
    /// Verifies that a Fix All at every scope corrects the class whose rename changes no directive line and leaves the other one
    /// reported
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-018")]
    public async Task FixAllCorrectsTheOtherClassAndKeepsTheOneWhoseRenameChangesADirectiveLineNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  class Order
                                  {
                                  }
                              #if NEVER
                                  string _s = @"
                              ··#pragma warning disable X
                              ";
                              #endif
                                  order _value;
                              }

                              class {|RH4002:order|}
                              {
                              }

                              class {|RH4002:invoice|}
                              {
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       class Order
                                       {
                                       }
                                   #if NEVER
                                       string _s = @"
                                   ··#pragma warning disable X
                                   ";
                                   #endif
                                       order _value;
                                   }

                                   class {|RH4002:order|}
                                   {
                                   }

                                   class Invoice
                                   {
                                   }
                                   """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine),
                     ConvertEndOfLine(ExpandWhitespaceMarkers(fixedSource), endOfLine),
                     test =>
                     {
                         // The diagnostic that keeps no fix is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = -2;
                     });
    }

    /// <summary>
    /// Verifies that a Fix All leaves a class reported whose rename changes a directive line only once the nested class has its new
    /// name, as single fixes applied one after another do
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("SHARED-FIX-018")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllKeepsAClassWhoseRenameChangesADirectiveLineOnlyBehindAnotherRename(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  class {|RH4002:_order|}
                                  {
                                  }
                              #if NEVER
                                  string _s = @"
                              ··#pragma warning disable X
                              ";
                              #endif
                                  order _value;
                              }

                              class {|RH4002:order|}
                              {
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       class Order
                                       {
                                       }
                                   #if NEVER
                                       string _s = @"
                                   ··#pragma warning disable X
                                   ";
                                   #endif
                                       order _value;
                                   }

                                   class {|RH4002:order|}
                                   {
                                   }
                                   """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine),
                     ConvertEndOfLine(ExpandWhitespaceMarkers(fixedSource), endOfLine),
                     test =>
                     {
                         // The diagnostic that keeps no fix is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = -2;
                     });
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class {|#0:orderProcessor|}
                                    {
                                        private readonly paymentGateway _gateway = new paymentGateway();

                                        public int Total => _gateway.Amount;
                                    }

                                    public class {|#1:paymentGateway|}
                                    {
                                        public int Amount { get; set; }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class OrderProcessor
                                     {
                                         private readonly PaymentGateway _gateway = new PaymentGateway();

                                         public int Total => _gateway.Amount;
                                     }

                                     public class PaymentGateway
                                     {
                                         public int Amount { get; set; }
                                     }
                                 }
                                 """;

        // One reported class is used as the field type of the other, so the batch has to rewrite the
        // reference together with both declarations
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH4002ClassNameCasingAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}