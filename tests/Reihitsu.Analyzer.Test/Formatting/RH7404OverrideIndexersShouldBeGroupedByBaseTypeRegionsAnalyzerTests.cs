using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7404OverrideIndexersShouldBeGroupedByBaseTypeRegionsAnalyzer"/>
/// </summary>
[TestClass]
public class RH7404OverrideIndexersShouldBeGroupedByBaseTypeRegionsAnalyzerTests : AnalyzerTestsBase<RH7404OverrideIndexersShouldBeGroupedByBaseTypeRegionsAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that override indexers implementing interface members still require the base-type region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7404-001")]
    public async Task VerifyDiagnosticForOverrideIndexerImplementingInterfaceInInterfaceRegion()
    {
        const string testData = """
                                internal interface IIndexable
                                {
                                    string this[int index] { get; }
                                }

                                internal abstract class BaseProcessor
                                {
                                    public abstract string this[int index] { get; }
                                }

                                internal class DerivedProcessor : BaseProcessor, IIndexable
                                {
                                    #region IIndexable

                                    public override string {|#0:this|}[int index] => string.Empty;

                                    #endregion // IIndexable
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7404OverrideIndexersShouldBeGroupedByBaseTypeRegionsAnalyzer.DiagnosticId, CreateMessage("BaseProcessor")));
    }

    /// <summary>
    /// Verifies that override indexers in a matching base-type region do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7404-001")]
    public async Task VerifyNoDiagnosticsForOverrideIndexerInMatchingRegion()
    {
        const string testData = """
                                internal abstract class BaseProcessor
                                {
                                    public virtual string this[int index]
                                    {
                                        get
                                        {
                                            return string.Empty;
                                        }
                                        set
                                        {
                                        }
                                    }
                                }

                                internal class DerivedProcessor : BaseProcessor
                                {
                                    #region BaseProcessor

                                    public override string this[int index]
                                    {
                                        get
                                        {
                                            return base[index];
                                        }
                                        set
                                        {
                                            base[index] = value;
                                        }
                                    }

                                    #endregion // BaseProcessor
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that override indexers in generic regions produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7404-001")]
    [Requirement("SHARED-REGGROUP-005")]
    public async Task VerifyDiagnosticForOverrideIndexerInGenericRegion()
    {
        const string testData = """
                                internal abstract class BaseProcessor
                                {
                                    public virtual string this[int index]
                                    {
                                        get
                                        {
                                            return string.Empty;
                                        }
                                        set
                                        {
                                        }
                                    }
                                }

                                internal class DerivedProcessor : BaseProcessor
                                {
                                    #region Indexers

                                    public override string {|#0:this|}[int index]
                                    {
                                        get
                                        {
                                            return base[index];
                                        }
                                        set
                                        {
                                            base[index] = value;
                                        }
                                    }

                                    #endregion // Indexers
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7404OverrideIndexersShouldBeGroupedByBaseTypeRegionsAnalyzer.DiagnosticId, CreateMessage("BaseProcessor")));
    }

    /// <summary>
    /// Verifies that override indexers use the type that introduced the original declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7404-001")]
    [Requirement("SHARED-REGGROUP-003")]
    public async Task VerifyDiagnosticsForOverrideIndexersFromDifferentBaseTypes()
    {
        const string testData = """
                                internal abstract class BaseProcessor
                                {
                                    public virtual string this[int index]
                                    {
                                        get
                                        {
                                            return string.Empty;
                                        }
                                        set
                                        {
                                        }
                                    }
                                }

                                internal abstract class IntermediateProcessor : BaseProcessor
                                {
                                    public override string {|#0:this|}[int index]
                                    {
                                        get
                                        {
                                            return base[index];
                                        }
                                        set
                                        {
                                            base[index] = value;
                                        }
                                    }

                                    public virtual string this[string key]
                                    {
                                        get
                                        {
                                            return string.Empty;
                                        }
                                        set
                                        {
                                        }
                                    }
                                }

                                internal class DerivedProcessor : IntermediateProcessor
                                {
                                    #region Indexers

                                    public override string {|#1:this|}[int index]
                                    {
                                        get
                                        {
                                            return base[index];
                                        }
                                        set
                                        {
                                            base[index] = value;
                                        }
                                    }

                                    public override string {|#2:this|}[string key]
                                    {
                                        get
                                        {
                                            return base[key];
                                        }
                                        set
                                        {
                                            base[key] = value;
                                        }
                                    }

                                    #endregion // Indexers
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7404OverrideIndexersShouldBeGroupedByBaseTypeRegionsAnalyzer.DiagnosticId,
                                 index => CreateMessage(index <= 1 ? "BaseProcessor" : "IntermediateProcessor"),
                                 3));
    }

    /// <summary>
    /// Verifies that property overrides do not trigger the indexers rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7404-002")]
    public async Task VerifyNoDiagnosticsForOverrideProperty()
    {
        const string testData = """
                                internal abstract class BaseProcessor
                                {
                                    public virtual string Name => string.Empty;
                                }

                                internal class DerivedProcessor : BaseProcessor
                                {
                                    public override string Name => base.Name;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that override indexers in a region of another name or in no region are reported, also when they implement
    /// an interface indexer
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7404-001")]
    public async Task VerifyDiagnosticsForOverrideIndexersOutsideTheirBaseTypeRegion()
    {
        const string testData = """
                                interface IIndexed
                                {
                                    int this[int index] { get; }
                                }

                                abstract class B
                                {
                                    public abstract int this[int index] { get; }

                                    public virtual int this[string key] => 0;

                                    public virtual int this[long index] => 0;
                                }

                                class C : B, IIndexed
                                {
                                    #region IIndexed

                                    public override int {|RH7404:this|}[int index] => 1;

                                    #endregion

                                    #region Indexers

                                    public override int {|RH7404:this|}[string key] => 1;

                                    #endregion

                                    public override int {|RH7404:this|}[long index] => 1;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an indexer that overrides nothing and an override property are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7404-002")]
    public async Task VerifyNoDiagnosticsForIndexerThatOverridesNothingOrOverrideOfOtherKind()
    {
        const string testData = """
                                class B
                                {
                                    public virtual int P => 0;
                                }

                                class C : B
                                {
                                    public override int P => 1;

                                    public int this[int index] => index;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example of a <see langword="partial"/> indexer both of whose parts lie
    /// outside a matching region: it is reported once, on its defining part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7404-001")]
    [Requirement("SHARED-DIAG-004")]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialIndexerIsReportedOnceOnItsDefiningPart()
    {
        const string testData = """
                                abstract class B
                                {
                                    public abstract int this[int index] { get; }
                                }

                                partial class C : B
                                {
                                    #region Indexers

                                    public override partial int {|#0:this|}[int index] { get; }

                                    public override partial int this[int index] => index;

                                    #endregion
                                }
                                """;

        await Verify(testData, Diagnostics(RH7404OverrideIndexersShouldBeGroupedByBaseTypeRegionsAnalyzer.DiagnosticId, CreateMessage("B")));
    }

    /// <summary>
    /// Verifies that a <see langword="partial"/> override indexer whose defining part lies in generated code, with
    /// both parts outside a matching region, is reported once, on its implementing part
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-DIAG-012")]
    public async Task VerifyPartialOverrideIndexerWithGeneratedDefiningPartIsReportedOnItsImplementingPart()
    {
        const string userPart = """
                                abstract class B
                                {
                                    public abstract int this[int index] { get; }
                                }

                                partial class C : B
                                {
                                    #region Other

                                    public override partial int {|#0:this|}[int index] => index;

                                    #endregion
                                }
                                """;

        const string generatedPart = """
                                     partial class C
                                     {
                                         #region Indexers

                                         public override partial int this[int index] { get; }

                                         #endregion
                                     }
                                     """;

        await Verify(userPart,
                     test => test.TestState.Sources.Add(("/0/C.g.cs", generatedPart)),
                     Diagnostics(RH7404OverrideIndexersShouldBeGroupedByBaseTypeRegionsAnalyzer.DiagnosticId, CreateMessage("B")));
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