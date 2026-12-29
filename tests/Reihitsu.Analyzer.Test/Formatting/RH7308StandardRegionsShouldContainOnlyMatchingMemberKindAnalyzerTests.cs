using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer"/>
/// </summary>
[TestClass]
public class RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzerTests : AnalyzerTestsBase<RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that a property placed in a <c>Fields</c> region produces a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    [Requirement("RH7308-003")]
    public async Task VerifyDiagnosticForPropertyInFieldsRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Fields

                                    private int _value;

                                    public int {|#0:Value|} => _value;

                                    #endregion // Fields
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("Fields", "field declarations")));
    }

    /// <summary>
    /// Verifies that a method placed in a <c>Fields</c> region produces a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task VerifyDiagnosticForMethodInFieldsRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Fields

                                    private int _value;

                                    public void {|#0:Reset|}()
                                    {
                                    }

                                    #endregion // Fields
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("Fields", "field declarations")));
    }

    /// <summary>
    /// Verifies that a field placed in a <c>Properties</c> region produces a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task VerifyDiagnosticForFieldInPropertiesRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Properties

                                    private int {|#0:_value|};

                                    public int Value { get; set; }

                                    #endregion // Properties
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("Properties", "property declarations")));
    }

    /// <summary>
    /// Verifies that a constructor placed in a <c>Methods</c> region produces a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task VerifyDiagnosticForConstructorInMethodsRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Methods

                                    public {|#0:TestClass|}()
                                    {
                                    }

                                    public void Run()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("Methods", "method declarations")));
    }

    /// <summary>
    /// Verifies that an event placed in a <c>Methods</c> region produces a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task VerifyDiagnosticForEventInMethodsRegion()
    {
        const string testData = """
                                using System;

                                internal class TestClass
                                {
                                    #region Methods

                                    public event Action {|#0:Changed|};

                                    public void Run()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("Methods", "method declarations")));
    }

    /// <summary>
    /// Verifies that members placed in their matching standard regions do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task VerifyNoDiagnosticsForMatchingStandardRegions()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Fields

                                    private int _value;

                                    #endregion // Fields

                                    #region Constructors

                                    public TestClass()
                                    {
                                    }

                                    #endregion // Constructors

                                    #region Properties

                                    public int Value => _value;

                                    #endregion // Properties

                                    #region Methods

                                    public void Run()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a member placed in a non-standard region does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-002")]
    public async Task VerifyNoDiagnosticsForNonStandardRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Helpers

                                    private int _value;

                                    public int Value => _value;

                                    #endregion // Helpers
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a nested type placed in a standard region does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task VerifyNoDiagnosticsForNestedTypeInStandardRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Fields

                                    private int _value;

                                    private class Nested
                                    {
                                    }

                                    #endregion // Fields
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an untracked member kind placed in a standard region does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsForUntrackedMemberKindInStandardRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Fields

                                    private int _value;

                                    private delegate void Handler();

                                    #endregion // Fields
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that members outside of any region do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsForMembersWithoutRegions()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    private int _value;

                                    public int Value => _value;
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a singular region label is recognized
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-002")]
    public async Task VerifyDiagnosticForPropertyInSingularFieldRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Field

                                    private int _value;

                                    public int {|#0:Value|} => _value;

                                    #endregion // Field
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("Field", "field declarations")));
    }

    /// <summary>
    /// Verifies that a region label is matched case-insensitively
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-002")]
    public async Task VerifyDiagnosticForRegionLabelMatchedCaseInsensitively()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region FIELDS

                                    private int _value;

                                    public int {|#0:Value|} => _value;

                                    #endregion // FIELDS
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("FIELDS", "field declarations")));
    }

    /// <summary>
    /// Verifies that a modifier-qualified region label is recognized by its member kind noun
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-002")]
    public async Task VerifyDiagnosticForPropertyInPrivateMethodsRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Private methods

                                    private int {|#0:Value|} => 0;

                                    private void Run()
                                    {
                                    }

                                    #endregion // Private methods
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("Private methods", "method declarations")));
    }

    /// <summary>
    /// Verifies that a matching member in a modifier-qualified region does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-002")]
    public async Task VerifyNoDiagnosticsForMethodInProtectedMethodsRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Protected methods

                                    protected void Run()
                                    {
                                    }

                                    #endregion // Protected methods
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a combined region label accepts every listed member kind
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-002")]
    public async Task VerifyNoDiagnosticsForCombinedConstructorsAndFinalizerRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Constructors / Finalizer

                                    public TestClass()
                                    {
                                    }

                                    ~TestClass()
                                    {
                                    }

                                    #endregion // Constructors / Finalizer
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a member not listed in a combined region label produces a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-002")]
    public async Task VerifyDiagnosticForMethodInCombinedConstructorsAndFinalizerRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Constructors / Finalizer

                                    public TestClass()
                                    {
                                    }

                                    public void {|#0:Run|}()
                                    {
                                    }

                                    #endregion // Constructors / Finalizer
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("Constructors / Finalizer", "constructor or finalizer declarations")));
    }

    /// <summary>
    /// Verifies that a <c>Constants</c> region is treated as a field region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-002")]
    public async Task VerifyDiagnosticForPropertyInConstantsRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Constants

                                    private const int Limit = 1;

                                    public int {|#0:Value|} => Limit;

                                    #endregion // Constants
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("Constants", "field declarations")));
    }

    /// <summary>
    /// Verifies that a finalizer placed in a <c>Methods</c> region produces a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task VerifyDiagnosticForFinalizerInMethodsRegion()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Methods

                                    ~{|#0:TestClass|}()
                                    {
                                    }

                                    public void Run()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("Methods", "method declarations")));
    }

    /// <summary>
    /// Verifies that interface members are also checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task VerifyDiagnosticForMethodInInterfacePropertiesRegion()
    {
        const string testData = """
                                internal interface ITestInterface
                                {
                                    #region Properties

                                    int Value { get; }

                                    void {|#0:Run|}();

                                    #endregion // Properties
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("Properties", "property declarations")));
    }

    /// <summary>
    /// Verifies that members of a kind the recognized label does not name are reported, also in a nested type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task MembersOfKindsTheLabelDoesNotNameAreReported()
    {
        const string testData = """
                                class C
                                {
                                    #region Fields

                                    private int _value;

                                    public int {|RH7308:Value|} => _value;

                                    #endregion

                                    #region Constructors / Finalizer

                                    public C()
                                    {
                                    }

                                    ~C()
                                    {
                                    }

                                    public void {|RH7308:Run|}()
                                    {
                                    }

                                    #endregion

                                    #region Operators

                                    public static C operator +(C left, C right) => left;

                                    public static implicit operator int(C value) => 0;

                                    public int {|RH7308:this|}[int index] => index;

                                    #endregion

                                    class D
                                    {
                                        #region Methods

                                        private int {|RH7308:_b|};

                                        #endregion
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that events of both forms in an events region, nested types, and delegates are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task NestedTypesAndDelegatesAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    #region Events

                                    public event System.EventHandler A;

                                    public event System.EventHandler B
                                    {
                                        add { }
                                        remove { }
                                    }

                                    public delegate void D();

                                    class E
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that labels made of member-kind nouns, qualifiers, and separators are recognized case-insensitively
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-002")]
    public async Task LabelsOfNounsQualifiersAndSeparatorsAreRecognized()
    {
        const string testData = """
                                class C
                                {
                                    #region private methods

                                    public int {|RH7308:P|} => 1;

                                    #endregion

                                    #region Ctors - Finalizer

                                    public C()
                                    {
                                    }

                                    public void {|RH7308:M|}()
                                    {
                                    }

                                    #endregion

                                    #region Const

                                    public int {|RH7308:Q|} => 1;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a label containing any other word is not checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-002")]
    public async Task LabelWithAnyOtherWordIsNotChecked()
    {
        const string testData = """
                                class C
                                {
                                    #region Helper methods

                                    public int P => 1;

                                    #endregion

                                    #region IDisposable

                                    public int Q => 1;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the diagnostic is on the first declarator of a field, the event name, the operator token, and the operator keyword of a conversion operator
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-003")]
    public async Task DiagnosticIsOnTheMemberName()
    {
        const string testData = """
                                class C
                                {
                                    #region Methods

                                    private int {|RH7308:_a|}, _b;

                                    public event System.EventHandler {|RH7308:Changed|};

                                    public static C operator {|RH7308:+|}(C left, C right) => left;

                                    public static implicit {|RH7308:operator|} int(C value) => 0;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example in which a member in a nested region is judged by the innermost region, not by
    /// the top-level region around it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task MemberInANestedRegionIsJudgedByTheInnermostRegion()
    {
        const string testData = """
                                class C
                                {
                                    #region Fields

                                    private int _value;

                                    #region Properties

                                    public int Value => _value;

                                    private int {|RH7308:_other|};

                                    #endregion

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example in which a member in a nested region whose label is not recognized is not
    /// checked, and the region around it does not judge it instead
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    [Requirement("RH7308-002")]
    public async Task MemberInANestedRegionWithAnUnrecognizedLabelIsNotChecked()
    {
        const string testData = """
                                class C
                                {
                                    #region Fields

                                    private int _value;

                                    #region Helpers

                                    public int Value => _value;

                                    #endregion

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a member in a nested region without a description is not checked, and the region around it does
    /// not judge it instead
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task MemberInANestedRegionWithoutADescriptionIsNotChecked()
    {
        const string testData = """
                                class C
                                {
                                    #region Fields

                                    private int _value;

                                    #region

                                    public int Value => _value;

                                    #endregion

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a member of the kind the top-level region names is reported when the nested region that encloses it
    /// names another kind
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task MemberOfTheKindOfTheOuterRegionIsReportedInANestedRegionOfAnotherKind()
    {
        const string testData = """
                                class C
                                {
                                    #region Properties

                                    public int Value => 1;

                                    #region Fields

                                    public int {|RH7308:Other|} => 2;

                                    #endregion

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a member in a region nested two levels deep is judged by the innermost of the three regions
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task MemberInARegionNestedTwoLevelsDeepIsJudgedByTheInnermostRegion()
    {
        const string testData = """
                                class C
                                {
                                    #region Fields

                                    #region Properties

                                    #region Methods

                                    public void M()
                                    {
                                    }

                                    public int {|RH7308:P|} => 1;

                                    #endregion

                                    #endregion

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a member behind a nested region, still inside the top-level region, is judged by the top-level region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task MemberBehindANestedRegionIsJudgedByTheTopLevelRegion()
    {
        const string testData = """
                                class C
                                {
                                    #region Fields

                                    #region Properties

                                    public int Value => 1;

                                    #endregion

                                    private int _value;

                                    public int {|RH7308:Other|} => 2;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the union example of RH7308-001: a field in a Methods region of a union is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task UnionMemberOfOtherKindInStandardRegionIsReported()
    {
        const string testCode = """
                                union U(int, string)
                                {
                                    #region Methods

                                    public static int {|RH7308:Count|};

                                    #endregion
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a member of a union nested in a class is judged by the union's own region, not by the class region
    /// around the union
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task NestedUnionMemberIsJudgedByTheUnionsRegion()
    {
        const string testCode = """
                                public class C
                                {
                                    #region Fields

                                    union N(int, string)
                                    {
                                        #region Methods

                                        public int Get() => 1;

                                        #endregion
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a method in a region of an extension block is not judged by that region, and the block is not judged
    /// by the region of the containing type around it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    public async Task MethodInARegionOfAnExtensionBlockIsNotJudged()
    {
        const string testCode = """
                                public static class E
                                {
                                    #region Methods

                                    public static int Zero() => 0;

                                    extension(int value)
                                    {
                                        #region Properties

                                        public int Twice() => value * 2;

                                        #endregion
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a method of an extension block is not a member of the containing type, so the region of the type
    /// around the block does not judge it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-001")]
    [Requirement("SHARED-TYPEREGION-002")]
    public async Task MethodOfAnExtensionBlockIsNotJudgedByTheRegionOfTheContainingType()
    {
        const string testCode = """
                                public static class E
                                {
                                    #region Properties

                                    public static int Zero => 0;

                                    extension(int value)
                                    {
                                        public int Twice() => value * 2;
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example: no member of a region named after the base type <c>Event</c> of an override
    /// is reported, while the region is a label in a type that overrides nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-004")]
    public async Task MembersInARegionWithAPrescribedNameAreNotReported()
    {
        const string testData = """
                                abstract class Event
                                {
                                    public abstract string Name { get; }
                                }

                                class Created : Event
                                {
                                    #region Event

                                    public override string Name => "";

                                    int _a;

                                    #endregion
                                }

                                abstract class Moved : Event
                                {
                                    #region Event

                                    public string {|RH7308:Path|} => "";

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a label that differs from the prescribed name, in its number or only in its
    /// casing, stays a label
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-004")]
    public async Task LabelThatDiffersFromThePrescribedNameIsChecked()
    {
        const string testData = """
                                abstract class Event
                                {
                                    public abstract string Name { get; }
                                }

                                class Created : Event
                                {
                                    #region Events

                                    public override string {|RH7308:Name|} => "";

                                    #endregion

                                    #region event

                                    int {|RH7308:_a|};

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region named after an interface that a member of the type implements is not checked, also when
    /// an override or implementation in another part prescribes the name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-004")]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task RegionNamedAfterAnImplementedInterfaceIsNotChecked()
    {
        const string testData = """
                                interface Methods
                                {
                                    int P { get; }
                                }

                                partial class C : Methods
                                {
                                    #region Methods

                                    int Methods.P => 1;

                                    #endregion
                                }

                                partial class C
                                {
                                    #region Methods

                                    int _a;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the innermost region decides: a label nested in a region with a prescribed name is checked, and a
    /// region with a prescribed name nested in a label is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-004")]
    public async Task InnermostRegionDecidesWhetherTheNameIsPrescribed()
    {
        const string testData = """
                                abstract class Event
                                {
                                    public abstract string Name { get; }
                                }

                                class Created : Event
                                {
                                    #region Event

                                    public override string Name => "";

                                    #region Fields

                                    public string {|RH7308:Path|} => "";

                                    #endregion

                                    #endregion

                                    #region Methods

                                    #region Event

                                    int _a;

                                    #endregion

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the property of a positional record parameter prescribes no name, so the region named after its
    /// base record stays a label
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-004")]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task RegionNamedAfterTheBaseRecordOfAPositionalPropertyIsChecked()
    {
        const string testData = """
                                abstract record Event
                                {
                                    public abstract string Name { get; init; }
                                }

                                record Created(string Name) : Event
                                {
                                    #region Event

                                    int {|RH7308:_a|};

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a member in a region with a prescribed name that opens in the header of the type
    /// is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-004")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionWithAPrescribedNameInTheHeaderIsNotChecked()
    {
        const string testData = """
                                abstract class Event
                                {
                                    public abstract string Name { get; }
                                }

                                class Created : Event
                                #region Event
                                {
                                    public override string Name => "";

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region that opens in the header of a nested type is judged by the nested type, which overrides
    /// nothing, and not by the type around it, whose override asks for the name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-004")]
    [Requirement("SHARED-REGGROUP-007")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionInTheHeaderOfANestedTypeIsJudgedByTheNestedType()
    {
        const string testData = """
                                abstract class Event
                                {
                                    public abstract string Name { get; }
                                }

                                class Created : Event
                                {
                                    public override string Name => "";

                                    class Nested
                                    #region Event
                                    {
                                        int {|RH7308:_a|};

                                        #endregion
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: an override in an excluded branch inside the region prescribes no name, so a
    /// member of another kind that the build compiles is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-004")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task RegionAroundAnExcludedOverrideIsChecked()
    {
        const string testData = """
                                class Event
                                {
                                    public virtual string Name => "";
                                }

                                class Created : Event
                                {
                                    #region Event

                                #if FEATURE
                                    public override string Name => "a";
                                #else
                                    public string {|RH7308:Path|} => "";
                                #endif

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region that starts in an expression body and ends behind the next member is no region of the type, so its
    /// description does not judge that member
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task MemberBehindAMemberThatStartsARegionIsNotInThatRegion()
    {
        const string testData = """
                                class C
                                {
                                    int M() =>
                                        #region Fields
                                        1;

                                    public void N()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region that starts in the header of a type and ends behind the type does not enclose the regions of the
    /// type, so a method in its region <c>Fields</c> is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    [Requirement("RH7308-001")]
    public async Task MemberInARegionInsideARegionThatStartsInTheHeaderIsJudged()
    {
        const string testData = """
                                class C
                                #region Body
                                {
                                    #region Fields

                                    public void {|RH7308:N|}()
                                    {
                                    }

                                    #endregion
                                }
                                #endregion
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a region that starts in the header of a type and ends between its members judges the
    /// method in it, and one that ends behind the type does not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task MemberInARegionThatStartsInTheHeaderIsJudgedOnlyWhenTheRegionEndsInTheBody()
    {
        const string testData = """
                                class C
                                #region Fields
                                {
                                    void {|RH7308:M|}()
                                    {
                                    }

                                    #endregion
                                }

                                class D
                                #region Fields
                                {
                                    void M()
                                    {
                                    }
                                }
                                #endregion
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region that starts at any place behind the start of the type's first token and in front of its opening brace
    /// judges the member in front of its end, and not the member behind it
    /// </summary>
    /// <param name="header">Header of the type, in which the region starts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    [DataRow("[System.Serializable\n#region Fields\n]\nclass C", DisplayName = "in an attribute list")]
    [DataRow("sealed\n#region Fields\nclass C", DisplayName = "between a modifier and the keyword")]
    [DataRow("class C<T\n#region Fields\n>", DisplayName = "in the type parameters")]
    [DataRow("class C(int value\n#region Fields\n)", DisplayName = "in the primary-constructor parameters")]
    [DataRow("class C :\n#region Fields\nobject", DisplayName = "in the base list")]
    [DataRow("class C<T>\n#region Fields\nwhere T : class", DisplayName = "in front of the constraints")]
    public async Task RegionThatStartsAnywhereInTheHeaderJudgesTheMembersInFrontOfItsEnd(string header)
    {
        const string testData = """
                                HEADER
                                {
                                    void {|RH7308:M|}()
                                    {
                                    }

                                    #endregion

                                    void N()
                                    {
                                    }
                                }
                                """;

        await Verify(testData.Replace("HEADER", header));
    }

    /// <summary>
    /// Verifies that a member in a region nested in one that starts in the header is judged by the nested region, and a member beside
    /// the nested region by the one that starts in the header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task InnermostRegionJudgesAMemberInsideARegionThatStartsInTheHeader()
    {
        const string testData = """
                                class C
                                #region Fields
                                {
                                    #region Methods

                                    void M()
                                    {
                                    }

                                    #endregion

                                    void {|RH7308:N|}()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region that starts in the header of a type and ends among the members of its nested type is no region of the
    /// type, and neither is one that starts in the header of the nested type and ends among the members of the type around it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionWithADirectiveInAHeaderAndOneInAnotherDeclarationJudgesNoMember()
    {
        const string testData = """
                                class C
                                #region Fields
                                {
                                    void M()
                                    {
                                    }

                                    class D
                                    {
                                        #endregion

                                        void N()
                                        {
                                        }
                                    }
                                }

                                class E
                                {
                                    class F
                                    #region Fields
                                    {
                                        void O()
                                        {
                                        }
                                    }

                                    void P()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a label behind the <c>//</c> of a description is recognized, because a label is split at its slashes, and
    /// that the message names the whole description
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7308-002")]
    [Requirement("RH7308-001")]
    public async Task LabelBehindSlashesIsRecognized()
    {
        const string testData = """
                                class C
                                {
                                    #region // Methods

                                    int {|#0:_a|};

                                    void M()
                                    {
                                    }

                                    #endregion // // Methods
                                }
                                """;

        await Verify(testData,
                     Diagnostics(RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer.DiagnosticId,
                                 CreateMessage("// Methods", "method declarations")));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the expected diagnostic message for the given region and expected member kind
    /// </summary>
    /// <param name="regionName">Region name</param>
    /// <param name="expectedKind">Expected member kind</param>
    /// <returns>Diagnostic message</returns>
    private static string CreateMessage(string regionName, string expectedKind)
    {
        return string.Format(MessageFormat, regionName, expectedKind);
    }

    #endregion // Methods
}