using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Naming;
using Reihitsu.Analyzer.Rules.Naming;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Naming;

/// <summary>
/// Test methods for <see cref="RH4114PublicPropertyCasingAnalyzer"/> and <see cref="RH4114PublicPropertyCasingCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH4114PublicPropertyCasingAnalyzerTests : BatchCodeFixTestsBase<RH4114PublicPropertyCasingAnalyzer, RH4114PublicPropertyCasingCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies diagnostics are reported for public properties that are not PascalCase and that references are renamed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4114-001")]
    [Requirement("RH4114-002")]
    public async Task VerifyDiagnosticsForPublicPropertyAndReferenceAreFixed()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class ResourceSettings
                                    {
                                        public int {|#0:resourceCount|} { get; set; }

                                        public int GetCount()
                                        {
                                            return resourceCount;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class ResourceSettings
                                     {
                                         public int ResourceCount { get; set; }

                                         public int GetCount()
                                         {
                                             return ResourceCount;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4114PublicPropertyCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported for PascalCase public properties
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4114-001")]
    public async Task VerifyNoDiagnosticsForPascalCasePublicProperty()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class ResourceSettings
                                    {
                                        public int ResourceCount { get; set; }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies expression-bodied public properties are also covered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4114-001")]
    [Requirement("RH4114-002")]
    public async Task VerifyDiagnosticsForExpressionBodiedPublicPropertyWrongCasing()
    {
        const string testCode = """
                                namespace Reihitsu.Analyzer.Test.Naming.Resources
                                {
                                    public class ResourceSettings
                                    {
                                        public int {|#0:resourceCount|} => 42;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class ResourceSettings
                                     {
                                         public int ResourceCount => 42;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4114PublicPropertyCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an interface property without an accessibility modifier is treated as effectively public
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4114-001")]
    [Requirement("RH4114-002")]
    public async Task VerifyImplicitlyPublicInterfacePropertyIsDetectedAndFixed()
    {
        const string testCode = """
                                internal interface IResourceSettings
                                {
                                    int {|#0:resourceCount|} { get; }
                                }
                                """;

        const string fixedCode = """
                                 internal interface IResourceSettings
                                 {
                                     int ResourceCount { get; }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4114PublicPropertyCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an implicit class property is owned by the private property rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4114-001")]
    public async Task VerifyNoDiagnosticsForImplicitClassProperty()
    {
        const string testCode = """
                                internal class ResourceSettings
                                {
                                    int resourceCount { get; set; }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the interface declaration owns casing and its explicit implementation is renamed through the symbol
    /// </summary>
    /// <returns>A task that represents the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4114-001")]
    [Requirement("RH4114-002")]
    public async Task VerifyInterfacePropertyOwnsExplicitImplementationCasing()
    {
        const string testCode = """
                                internal interface IResourceSettings
                                {
                                    int {|#0:resourceCount|} { get; }
                                }

                                internal class ResourceSettings : IResourceSettings
                                {
                                    int IResourceSettings.resourceCount => 42;
                                }
                                """;

        const string fixedCode = """
                                 internal interface IResourceSettings
                                 {
                                     int ResourceCount { get; }
                                 }

                                 internal class ResourceSettings : IResourceSettings
                                 {
                                     int IResourceSettings.ResourceCount => 42;
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH4114PublicPropertyCasingAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies interface, static interface, public, and static public properties are reported, while PascalCase names, explicit implementations, and other accessibility groups are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4114-001")]
    public async Task PublicPropertiesOfEveryKindAreCheckedWhileOtherGroupsAreNot()
    {
        const string testCode = """
                                public interface I
                                {
                                    int {|RH4114:value|} { get; }
                                    static int {|RH4114:shared|} { get; set; }
                                }

                                public class C : I
                                {
                                    public int {|RH4114:count|} { get; set; }
                                    public static int {|RH4114:instance_count|} => 0;
                                    public int Limit { get; set; }
                                    int I.value => 0;
                                    int total { get; set; }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies abstract and virtual public properties are reported, and so are overrides and implicit interface implementations whose original definition is declared in source
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4114-001")]
    public async Task AbstractVirtualOverridingAndImplementingPublicPropertiesAreChecked()
    {
        const string testCode = """
                                public interface I
                                {
                                    int {|RH4114:size|} { get; }
                                }

                                public abstract class C
                                {
                                    public abstract int {|RH4114:row_count|} { get; }
                                    public virtual int {|RH4114:column_count|} => 0;
                                }

                                public class D : C, I
                                {
                                    public override int {|RH4114:row_count|} => 1;
                                    public int {|RH4114:size|} => 2;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies each part of a partial public property gets its own diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4114-001")]
    public async Task PartialPublicPropertyIsReportedOnEachPart()
    {
        const string testCode = """
                                public partial class C
                                {
                                    public partial int {|RH4114:count|} { get; }
                                }

                                public partial class C
                                {
                                    public partial int {|RH4114:count|} => 0;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the fix renames public properties, every reference to them, and the explicit implementations of an interface property to the derived PascalCase name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4114-002")]
    public async Task FixRenamesPublicPropertiesTheirReferencesAndExplicitImplementationsToPascalCase()
    {
        const string testCode = """
                                public interface IResourceSettings
                                {
                                    int {|RH4114:resourceCount|} { get; }
                                }

                                public class ResourceSettings : IResourceSettings
                                {
                                    int IResourceSettings.resourceCount => 42;

                                    public string {|RH4114:display_name|} { get; set; }

                                    public int Length => display_name.Length;
                                }
                                """;

        const string fixedCode = """
                                 public interface IResourceSettings
                                 {
                                     int ResourceCount { get; }
                                 }

                                 public class ResourceSettings : IResourceSettings
                                 {
                                     int IResourceSettings.ResourceCount => 42;

                                     public string DisplayName { get; set; }

                                     public int Length => DisplayName.Length;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies renaming a public property also renames its implicit implementation or interface property and its overridden or overriding property in source
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH4114-002")]
    public async Task FixRenamesImplicitImplementationsAndOverridesOfPublicPropertiesInSource()
    {
        const string testCode = """
                                public interface I
                                {
                                    int {|RH4114:value|} { get; }
                                }

                                public class C : I
                                {
                                    public int {|RH4114:value|} => 0;
                                }

                                public class B
                                {
                                    public virtual int {|RH4114:size|} => 0;
                                }

                                public class D : B
                                {
                                    public override int {|RH4114:size|} => 1;
                                }
                                """;

        const string fixedCode = """
                                 public interface I
                                 {
                                     int Value { get; }
                                 }

                                 public class C : I
                                 {
                                     public int Value => 0;
                                 }

                                 public class B
                                 {
                                     public virtual int Size => 0;
                                 }

                                 public class D : B
                                 {
                                     public override int Size => 1;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a public property override of a property declared in a referenced assembly is not reported, and neither is an override of it in another source type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("RH4114-001")]
    public async Task APropertyOverrideOfAReferencedAssemblyPropertyIsNotReported()
    {
        const string metaSource = """
                                  namespace Meta
                                  {
                                      public abstract class MetaBase
                                      {
                                          public abstract int count { get; }
                                      }
                                  }
                                  """;

        const string testCode = """
                                using Meta;

                                public class Middle : MetaBase
                                {
                                    public override int count => 0;
                                }

                                public class Leaf : Middle
                                {
                                    public override int count => 1;
                                }
                                """;

        var reference = await CompiledAssemblyReference.CreateAsync("Meta", metaSource);

        await Verify(testCode, test => test.TestState.AdditionalReferences.Add(reference));
    }

    /// <summary>
    /// Verifies that an implicit implementation of an interface property declared in a referenced assembly is not reported, and neither is an override of it in another source type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("RH4114-001")]
    public async Task AnImplementationOfAReferencedAssemblyInterfacePropertyAndItsOverrideAreNotReported()
    {
        const string metaSource = """
                                  namespace Meta
                                  {
                                      public interface IMeta
                                      {
                                          int count { get; }
                                      }
                                  }
                                  """;

        const string testCode = """
                                using Meta;

                                public class Middle : IMeta
                                {
                                    public virtual int count => 0;
                                }

                                public class Leaf : Middle
                                {
                                    public override int count => 1;
                                }
                                """;

        var reference = await CompiledAssemblyReference.CreateAsync("Meta", metaSource);

        await Verify(testCode, test => test.TestState.AdditionalReferences.Add(reference));
    }

    /// <summary>
    /// Verifies that a property keeps its diagnostic but gets no fix when it is the member of a record's positional parameter of the same name, because after the rename the compiler would declare a second public property for the parameter
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameWouldSplitThePropertyFromItsPositionalParameter()
    {
        const string testCode = """
                                public record R(int count)
                                {
                                    public int {|RH4114:count|} { get; init; } = count;
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a property of a record struct keeps its diagnostic but gets no fix when it is the member of a positional parameter of the same name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameWouldSplitARecordStructPropertyFromItsPositionalParameter()
    {
        const string testCode = """
                                public record struct R(int count)
                                {
                                    public int {|RH4114:count|} { get; init; } = count;
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that renaming an interface property also renames the record property that implements it and the positional parameter that declares that property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-007")]
    public async Task FixRenamesThePositionalParameterOfARecordPropertyThatImplementsTheInterfaceProperty()
    {
        const string testCode = """
                                public interface IShape
                                {
                                    int {|RH4114:count|} { get; }
                                }

                                public record Shape(int count) : IShape;
                                """;

        const string fixedCode = """
                                 public interface IShape
                                 {
                                     int Count { get; }
                                 }

                                 public record Shape(int Count) : IShape;
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an interface property keeps its diagnostic but gets no fix when its rename would also rename a positional parameter of a record that a caller-argument expression of the same primary constructor names by a string
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheRenameReachesAPositionalParameterThatACallerArgumentExpressionNames()
    {
        const string testCode = """
                                using System.Runtime.CompilerServices;

                                public interface IShape
                                {
                                    int {|RH4114:count|} { get; }
                                }

                                public record Shape(int count, [CallerArgumentExpression("count")] string Expression = null) : IShape;
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a property keeps its diagnostic but gets no fix when its new name would hide, inside its class, a type that a
    /// member access there binds to today
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NoFixIsOfferedWhenTheNewNameWouldHideATypeUsedInTheClass()
    {
        const string testCode = """
                                namespace N
                                {
                                    public static class Node
                                    {
                                        public static int Create() => 1;
                                    }

                                    public class Tree
                                    {
                                        public int {|RH4114:node|} { get; set; }

                                        public int Build() => Node.Create();
                                    }
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a property keeps its diagnostic but gets no fix when its new name would hide an inherited property that a member
    /// access on the derived type reads today, so that the unchanged access would read the renamed property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheNewNameWouldHideAnInheritedPropertyReadOnTheDerivedType()
    {
        const string testCode = """
                                public class Base
                                {
                                    public int Size { get; set; } = 1;
                                }

                                public class Derived : Base
                                {
                                    public int {|RH4114:size|} { get; set; } = 2;
                                }

                                public class User
                                {
                                    public int Use(Derived derived) => derived.Size;
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a property is renamed when its new name hides an inherited property, but the only access of that property has
    /// the base type as its receiver, so its binding does not change and it is left as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task FixRenamesAPropertyThatHidesAnInheritedPropertyReadOnlyOnTheBaseType()
    {
        const string testCode = """
                                public class Base
                                {
                                    public int Size { get; set; } = 1;
                                }

                                public class Derived : Base
                                {
                                    public int {|RH4114:size|} { get; set; } = 2;
                                }

                                public class User
                                {
                                    public int Use(Base item) => item.Size;
                                }
                                """;

        const string fixedCode = """
                                 public class Base
                                 {
                                     public int Size { get; set; } = 1;
                                 }

                                 public class Derived : Base
                                 {
                                     public int Size { get; set; } = 2;
                                 }

                                 public class User
                                 {
                                     public int Use(Base item) => item.Size;
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that Fix All renames the property whose new name meets no existing binding and skips the property whose new name would
    /// hide an inherited property read on the derived type, which keeps its diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task FixAllSkipsTheRenameThatWouldHideAnInheritedPropertyReadOnTheDerivedType()
    {
        const string testCode = """
                                public class Base
                                {
                                    public int Size { get; set; } = 1;
                                }

                                public class Derived : Base
                                {
                                    public int {|RH4114:size|} { get; set; } = 2;

                                    public int {|RH4114:weight|} { get; set; } = 3;
                                }

                                public class User
                                {
                                    public int Use(Derived derived) => derived.Size + derived.weight;
                                }
                                """;

        const string fixedCode = """
                                 public class Base
                                 {
                                     public int Size { get; set; } = 1;
                                 }

                                 public class Derived : Base
                                 {
                                     public int {|RH4114:size|} { get; set; } = 2;

                                     public int Weight { get; set; } = 3;
                                 }

                                 public class User
                                 {
                                     public int Use(Derived derived) => derived.Size + derived.Weight;
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     static test =>
                            {
                                // The diagnostic that keeps no fix is marked in the expected source
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                                test.NumberOfFixAllIterations = 1;
                            });
    }

    /// <summary>
    /// Verifies that a property keeps its diagnostic but gets no fix when its new name would make it implement an interface property
    /// that its type lists among its own base types and that an inherited property implements today
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenTheNewNameWouldChangeWhichPropertyImplementsAnInterfaceProperty()
    {
        const string testCode = """
                                public interface ISized
                                {
                                    int Size { get; }
                                }

                                public class Base : ISized
                                {
                                    public int Size => 1;
                                }

                                public class Derived : Base, ISized
                                {
                                    public int {|RH4114:size|} => 2;
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a property keeps its diagnostic but gets no fix when its new name is that of an interface property that its type
    /// implements only through its base type, although the inherited property keeps implementing the interface property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    public async Task NoFixIsOfferedWhenTheNewNameIsThatOfAnInterfacePropertyThatTheTypeImplementsThroughItsBaseType()
    {
        const string testCode = """
                                public interface ISized
                                {
                                    int Size { get; }
                                }

                                public class Base : ISized
                                {
                                    public int Size => 1;
                                }

                                public class Derived : Base
                                {
                                    public int {|RH4114:size|} => 2;
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a property keeps its diagnostic but gets no fix when its type implements no interface, but a type derived from it
    /// lists an interface whose property has the new name and is implemented today by a property of the property's base type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenATypeDerivedFromThePropertysTypeListsAnInterfaceWithAPropertyOfTheNewName()
    {
        const string testCode = """
                                public interface ISized
                                {
                                    int Size { get; }
                                }

                                public class Root
                                {
                                    public int Size => 1;
                                }

                                public class Base : Root
                                {
                                    public int {|RH4114:size|} => 2;
                                }

                                public class Derived : Base, ISized
                                {
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that a property keeps its diagnostic but gets no fix when another implementer of the interface property it implements is
    /// declared in a type that implements an interface with a property of the new name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenAnotherImplementerOfTheSameInterfacePropertyImplementsAnInterfaceWithAPropertyOfTheNewName()
    {
        const string testCode = """
                                public interface ISized
                                {
                                    int {|RH4114:size|} { get; }
                                }

                                public interface IOther
                                {
                                    int Size => 1;
                                }

                                public class A : ISized
                                {
                                    public int {|RH4114:size|} => 0;
                                }

                                public class B : ISized, IOther
                                {
                                    public int {|RH4114:size|} => 2;
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that an overriding property keeps its diagnostic but gets no fix when another type derived from the overridden
    /// property's type implements an interface with a property of the new name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-009")]
    [Requirement("SHARED-FIX-003")]
    public async Task NoFixIsOfferedWhenATypeDerivedFromTheOverriddenPropertysTypeImplementsAnInterfaceWithAPropertyOfTheNewName()
    {
        const string testCode = """
                                public interface IOther
                                {
                                    int Size => 1;
                                }

                                public class Base
                                {
                                    public virtual int {|RH4114:size|} => 2;
                                }

                                public class Derived : Base
                                {
                                    public override int {|RH4114:size|} => 3;
                                }

                                public class Sibling : Base, IOther
                                {
                                }
                                """;

        await Verify(testCode, testCode);
    }

    /// <summary>
    /// Verifies that neither part of a partial property that implicitly implements an interface property declared in a
    /// referenced assembly is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-014")]
    [Requirement("RH4114-001")]
    public async Task NeitherPartOfAPartialPropertyThatImplementsAReferencedAssemblyInterfacePropertyIsReported()
    {
        const string metaSource = """
                                  namespace Meta
                                  {
                                      public interface IMeta
                                      {
                                          int count { get; }
                                      }
                                  }
                                  """;

        const string testCode = """
                                using Meta;

                                public partial class C : IMeta
                                {
                                    public partial int count { get; }
                                }

                                public partial class C
                                {
                                    public partial int count => 0;
                                }
                                """;

        var reference = await CompiledAssemblyReference.CreateAsync("Meta", metaSource);

        await Verify(testCode, test => test.TestState.AdditionalReferences.Add(reference));
    }

    /// <summary>
    /// Verifies the fix of a public property keeps the name of an anonymous object member that the compiler takes from a renamed reference
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-CASING-015")]
    public async Task FixKeepsTheNameOfAnAnonymousObjectMemberNamedAfterTheRenamedName()
    {
        const string testCode = """
                                public class C
                                {
                                    public int {|RH4114:value|} { get; set; }

                                    public string M()
                                    {
                                        return new { value }.ToString();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 public class C
                                 {
                                     public int Value { get; set; }

                                     public string M()
                                     {
                                         return new { value = Value }.ToString();
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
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
                           public int {|RH4114:value|} { get; set; }

                           void Use(int Value)
                           {
                       #if NEVER
                           var s = @"
                       {{lines}}
                       ";
                       #endif
                               value = 1;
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
                                    public class Message
                                    {
                                        public string {|#0:subject|} { get; set; }

                                        public string {|#1:body|} { get; set; }

                                        public int Length => subject.Length + body.Length;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 namespace Reihitsu.Analyzer.Test.Naming.Resources
                                 {
                                     public class Message
                                     {
                                         public string Subject { get; set; }

                                         public string Body { get; set; }

                                         public int Length => Subject.Length + Body.Length;
                                     }
                                 }
                                 """;

        // Both properties are read by the same expression body, so each rename has to reach a reference
        // outside its own declaration
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH4114PublicPropertyCasingAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}