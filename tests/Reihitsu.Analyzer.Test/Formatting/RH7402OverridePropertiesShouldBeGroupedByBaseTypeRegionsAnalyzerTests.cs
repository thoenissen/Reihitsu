using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7402OverridePropertiesShouldBeGroupedByBaseTypeRegionsAnalyzer"/>
/// </summary>
[TestClass]
public class RH7402OverridePropertiesShouldBeGroupedByBaseTypeRegionsAnalyzerTests : AnalyzerTestsBase<RH7402OverridePropertiesShouldBeGroupedByBaseTypeRegionsAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that override properties implementing interface members still require the base-type region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7402-001")]
    public async Task VerifyDiagnosticForOverridePropertyImplementingInterfaceInInterfaceRegion()
    {
        const string testData = """
                                internal interface INamed
                                {
                                    string Name { get; }
                                }

                                internal abstract class BaseProcessor
                                {
                                    public abstract string Name { get; }
                                }

                                internal class DerivedProcessor : BaseProcessor, INamed
                                {
                                    #region INamed

                                    public override string {|#0:Name|} => string.Empty;

                                    #endregion // INamed
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7402OverridePropertiesShouldBeGroupedByBaseTypeRegionsAnalyzer.DiagnosticId, CreateMessage("BaseProcessor")));
    }

    /// <summary>
    /// Verifies that override properties in a matching base-type region do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7402-001")]
    public async Task VerifyNoDiagnosticsForOverridePropertyInMatchingRegion()
    {
        const string testData = """
                                internal abstract class BaseProcessor
                                {
                                    public virtual string Name => string.Empty;
                                }

                                internal class DerivedProcessor : BaseProcessor
                                {
                                    #region BaseProcessor

                                    public override string Name => base.Name;

                                    #endregion // BaseProcessor
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that override properties outside any top-level region produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7402-001")]
    public async Task VerifyDiagnosticForOverridePropertyOutsideRegion()
    {
        const string testData = """
                                internal abstract class BaseProcessor
                                {
                                    public virtual string Name => string.Empty;
                                }

                                internal class DerivedProcessor : BaseProcessor
                                {
                                    public override string {|#0:Name|} => base.Name;
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7402OverridePropertiesShouldBeGroupedByBaseTypeRegionsAnalyzer.DiagnosticId, CreateMessage("BaseProcessor")));
    }

    /// <summary>
    /// Verifies that properties from different declaring base types are validated independently
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7402-001")]
    [Requirement("SHARED-REGGROUP-003")]
    public async Task VerifyDiagnosticsForOverridePropertiesFromDifferentBaseTypes()
    {
        const string testData = """
                                internal abstract class BaseProcessor
                                {
                                    public virtual string Name => string.Empty;
                                }

                                internal abstract class IntermediateProcessor : BaseProcessor
                                {
                                    public override string {|#0:Name|}  => base.Name;
                                    public virtual string Title => string.Empty;
                                }

                                internal class DerivedProcessor : IntermediateProcessor
                                {
                                    #region Properties

                                    public override string {|#1:Name|} => base.Name;
                                    public override string {|#2:Title|} => base.Title;

                                    #endregion // Properties
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7402OverridePropertiesShouldBeGroupedByBaseTypeRegionsAnalyzer.DiagnosticId,
                                 index => CreateMessage(index <= 1 ? "BaseProcessor" : "IntermediateProcessor"),
                                 3));
    }

    /// <summary>
    /// Verifies that method overrides do not trigger the properties rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7402-002")]
    public async Task VerifyNoDiagnosticsForOverrideMethod()
    {
        const string testData = """
                                internal abstract class BaseProcessor
                                {
                                    public virtual void Execute()
                                    {
                                    }
                                }

                                internal class DerivedProcessor : BaseProcessor
                                {
                                    public override void Execute()
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that override properties in a region of another name or in no region are reported, also when they implement
    /// an interface property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7402-001")]
    public async Task VerifyDiagnosticsForOverridePropertiesOutsideTheirBaseTypeRegion()
    {
        const string testData = """
                                interface INamed
                                {
                                    string Name { get; }
                                }

                                abstract class B
                                {
                                    public abstract string Name { get; }

                                    public virtual int Size => 0;

                                    public virtual int Count => 0;
                                }

                                class C : B, INamed
                                {
                                    #region INamed

                                    public override string {|RH7402:Name|} => "";

                                    #endregion

                                    #region Properties

                                    public override int {|RH7402:Size|} => 1;

                                    #endregion

                                    public override int {|RH7402:Count|} => 1;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a property that overrides nothing, an override method, and an override indexer are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7402-002")]
    public async Task VerifyNoDiagnosticsForPropertyThatOverridesNothingOrOverrideOfOtherKind()
    {
        const string testData = """
                                class B
                                {
                                    public virtual void M()
                                    {
                                    }

                                    public virtual int this[int i] => 0;
                                }

                                class C : B
                                {
                                    public override void M()
                                    {
                                    }

                                    public override int this[int i] => 1;

                                    public int P => 0;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of a <see langword="partial"/> property both of whose parts lie
    /// outside a matching region: it is reported once, on its defining part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7402-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialPropertyIsReportedOnceOnItsDefiningPart()
    {
        const string testData = """
                                abstract class B
                                {
                                    public abstract int P { get; }
                                }

                                partial class C : B
                                {
                                    #region Properties

                                    public override partial int {|#0:P|} { get; }

                                    public override partial int P => 1;

                                    #endregion
                                }
                                """;

        await Verify(testData, Diagnostics(RH7402OverridePropertiesShouldBeGroupedByBaseTypeRegionsAnalyzer.DiagnosticId, CreateMessage("B")));
    }

    /// <summary>
    /// Verifies that a <see langword="partial"/> override property whose defining part lies in generated code, with
    /// both parts outside a matching region, is reported once, on its implementing part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialOverridePropertyWithGeneratedDefiningPartIsReportedOnItsImplementingPart()
    {
        const string userPart = """
                                abstract class B
                                {
                                    public abstract int P { get; }
                                }

                                partial class C : B
                                {
                                    #region Other

                                    public override partial int {|#0:P|} => 1;

                                    #endregion
                                }
                                """;

        const string generatedPart = """
                                     partial class C
                                     {
                                         #region Properties

                                         public override partial int P { get; }

                                         #endregion
                                     }
                                     """;

        await Verify(userPart,
                     test => test.TestState.Sources.Add(("/0/C.g.cs", generatedPart)),
                     Diagnostics(RH7402OverridePropertiesShouldBeGroupedByBaseTypeRegionsAnalyzer.DiagnosticId, CreateMessage("B")));
    }

    /// <summary>
    /// Verifies the specification example: a region that opens between the first token of the declaration and its opening
    /// brace is one of the type, and a region in front of the first token is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionInTheHeaderIsARegionOfTheTypeAndOneInFrontOfTheTypeIsNot()
    {
        const string testData = """
                                abstract class Event
                                {
                                    public abstract string Name { get; }
                                }

                                [System.Serializable]
                                #region Event
                                class A : Event
                                {
                                    public override string Name => "";

                                    #endregion
                                }

                                #region Event
                                [System.Serializable]
                                class B : Event
                                {
                                    public override string {|RH7402:Name|} => "";

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a region that starts in the header of a type and ends between its members holds the
    /// override, and one that ends behind the type does not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task OverrideInARegionThatStartsInTheHeaderIsReportedOnlyWhenTheRegionEndsBehindTheType()
    {
        const string testData = """
                                abstract class Event
                                {
                                    public abstract string Name { get; }
                                }

                                class A : Event
                                #region Event
                                {
                                    public override string Name => "";

                                    public string Path => "";

                                    #endregion
                                }

                                class B : Event
                                #region Event
                                {
                                    public override string {|RH7402:Name|} => "";

                                    public string Path => "";
                                }
                                #endregion
                                """;

        await Verify(testData);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the expected diagnostic message for the given base type
    /// </summary>
    /// <param name="baseTypeName">Base type name</param>
    /// <returns>Diagnostic message</returns>
    private static string CreateMessage(string baseTypeName)
    {
        return string.Format(MessageFormat, baseTypeName);
    }

    #endregion // Methods
}