using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7406NonOverridePropertiesShouldNotBePlacedInOverrideRegionsAnalyzer"/>
/// </summary>
[TestClass]
public class RH7406NonOverridePropertiesShouldNotBePlacedInOverrideRegionsAnalyzerTests : AnalyzerTestsBase<RH7406NonOverridePropertiesShouldNotBePlacedInOverrideRegionsAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that non-override properties inside override regions produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7406-001")]
    public async Task VerifyDiagnosticForNonOverridePropertyInOverrideRegion()
    {
        const string testData = """
                                internal abstract class BaseProcessor
                                {
                                    public virtual string Name => string.Empty;
                                }

                                internal sealed class ReportProcessor : BaseProcessor
                                {
                                    #region BaseProcessor

                                    public override string Name => base.Name;
                                    public string {|#0:DisplayName|} => Name;

                                    #endregion // BaseProcessor
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7406NonOverridePropertiesShouldNotBePlacedInOverrideRegionsAnalyzer.DiagnosticId, CreateMessage("BaseProcessor")));
    }

    /// <summary>
    /// Verifies that mixed override kinds in the same base-type region do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7406-002")]
    public async Task VerifyNoDiagnosticsForMixedOverrideKindsInSameRegion()
    {
        const string testData = """
                                internal abstract class BaseProcessor
                                {
                                    public virtual void Execute()
                                    {
                                    }

                                    public virtual string Name => string.Empty;
                                }

                                internal class DerivedProcessor : BaseProcessor
                                {
                                    #region BaseProcessor

                                    public override void Execute()
                                    {
                                    }

                                    public override string Name => base.Name;

                                    #endregion // BaseProcessor
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that non-override properties in generic regions do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7406-002")]
    public async Task VerifyNoDiagnosticsForNonOverridePropertyInGenericRegion()
    {
        const string testData = """
                                internal abstract class BaseProcessor
                                {
                                    public virtual string Name => string.Empty;
                                }

                                internal sealed class ReportProcessor : BaseProcessor
                                {
                                    #region BaseProcessor

                                    public override string Name => base.Name;

                                    #endregion // BaseProcessor

                                    #region Properties

                                    public string DisplayName => Name;

                                    #endregion // Properties
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that base-type named regions without override properties do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7406-002")]
    [Requirement("SHARED-REGGROUP-006")]
    public async Task VerifyNoDiagnosticsForBaseTypeNamedRegionWithoutOverrideProperties()
    {
        const string testData = """
                                internal abstract class BaseProcessor
                                {
                                }

                                internal sealed class ReportProcessor : BaseProcessor
                                {
                                    #region BaseProcessor

                                    public string DisplayName => string.Empty;

                                    #endregion // BaseProcessor
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a property that overrides nothing is reported in an override region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7406-001")]
    public async Task VerifyDiagnosticForPropertyOfOwnInOverrideRegion()
    {
        const string testData = """
                                class B
                                {
                                    public virtual int P => 0;
                                }

                                class C : B
                                {
                                    #region B

                                    public override int P => 1;

                                    public int {|RH7406:Q|} => 0;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an override property in an override region and a property that overrides nothing in an ordinary region
    /// are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7406-002")]
    public async Task VerifyNoDiagnosticsForOverridePropertyAndPropertyInOrdinaryRegion()
    {
        const string testData = """
                                class B
                                {
                                    public virtual int P => 0;
                                }

                                class C : B
                                {
                                    #region B

                                    public override int P => 1;

                                    #endregion

                                    #region Properties

                                    public int Q => 0;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a static property, a new property, and an interface implementation that override nothing are reported
    /// in an override region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7406-001")]
    public async Task VerifyDiagnosticsForStaticNewAndInterfacePropertiesInOverrideRegion()
    {
        const string testData = """
                                interface INamed
                                {
                                    string Name { get; }
                                }

                                class B
                                {
                                    public virtual int P => 0;

                                    public int H => 0;
                                }

                                class C : B, INamed
                                {
                                    #region B

                                    public override int P => 1;

                                    public static int {|RH7406:S|} => 0;

                                    public new int {|RH7406:H|} => 1;

                                    public string {|RH7406:Name|} => "";

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an override method makes the region named after its base type an override region, so a property
    /// that overrides nothing in it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7406-001")]
    [Requirement("SHARED-REGGROUP-006")]
    public async Task VerifyOverrideOfOtherMemberKindMakesPropertyOverrideRegion()
    {
        const string testData = """
                                class B
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : B
                                {
                                    #region B

                                    public override void M()
                                    {
                                    }

                                    public int {|RH7406:Q|} => 0;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of a <see langword="partial"/> property that overrides nothing and
    /// both of whose parts lie in an override region: it is reported once, on its defining part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7406-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialPropertyIsReportedOnceOnItsDefiningPart()
    {
        const string testData = """
                                class B
                                {
                                    public virtual int Size => 0;
                                }

                                partial class C : B
                                {
                                    #region B

                                    public override int Size => 1;

                                    public partial int {|#0:P|} { get; }

                                    public partial int P => 1;

                                    #endregion
                                }
                                """;

        await Verify(testData, Diagnostics(RH7406NonOverridePropertiesShouldNotBePlacedInOverrideRegionsAnalyzer.DiagnosticId, CreateMessage("B")));
    }

    /// <summary>
    /// Verifies that a <see langword="partial"/> non-override property whose defining part lies in generated code, with
    /// both parts in an override region, is reported once, on its implementing part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialNonOverridePropertyWithGeneratedDefiningPartIsReportedOnItsImplementingPart()
    {
        const string userPart = """
                                class B
                                {
                                    public virtual int Size => 0;
                                }

                                partial class C : B
                                {
                                    #region B

                                    public override int Size => 1;

                                    public partial int {|#0:P|} => 1;

                                    #endregion
                                }
                                """;

        const string generatedPart = """
                                     partial class C
                                     {
                                         #region B

                                         public partial int P { get; }

                                         #endregion
                                     }
                                     """;

        await Verify(userPart,
                     test => test.TestState.Sources.Add(("/0/C.g.cs", generatedPart)),
                     Diagnostics(RH7406NonOverridePropertiesShouldNotBePlacedInOverrideRegionsAnalyzer.DiagnosticId, CreateMessage("B")));
    }

    /// <summary>
    /// Verifies that a non-override property in the Object region of a union that overrides ToString is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-001")]
    [Requirement("RH7406-001")]
    public async Task UnionNonOverridePropertyInOverrideRegionIsReported()
    {
        const string testCode = """
                                union U(int, string)
                                {
                                    #region Object

                                    public override string ToString()
                                    {
                                        return "";
                                    }

                                    public int {|RH7406:Count|} => 1;

                                    #endregion
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example: a region that starts in the header of a type and ends between its members holds a
    /// property that overrides nothing, and one that ends behind the type does not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task NonOverrideInARegionThatStartsInTheHeaderIsReportedOnlyWhenTheRegionEndsInTheBody()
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

                                    public string {|RH7406:Path|} => "";

                                    #endregion
                                }

                                class B : Event
                                #region Event
                                {
                                    public override string Name => "";

                                    public string Path => "";
                                }
                                #endregion
                                """;

        await Verify(testData);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the expected diagnostic message for the given region
    /// </summary>
    /// <param name="regionName">Region name</param>
    /// <returns>Diagnostic message</returns>
    private static string CreateMessage(string regionName)
    {
        return string.Format(MessageFormat, regionName);
    }

    #endregion // Methods
}