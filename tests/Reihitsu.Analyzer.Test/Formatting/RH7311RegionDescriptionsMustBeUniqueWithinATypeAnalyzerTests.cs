using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer"/>
/// </summary>
[TestClass]
public class RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzerTests : AnalyzerTestsBase<RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that two regions sharing the same description produce a diagnostic on the second one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("RH7311-003")]
    public async Task VerifyDuplicateRegionDescriptionIsReported()
    {
        const string testData = """
                                public class C
                                {
                                    #region Methods

                                    public void First()
                                    {
                                    }

                                    #endregion // Methods

                                    {|#0:#region Methods|}

                                    public void Second()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData, Diagnostics(RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer.DiagnosticId, CreateMessage("Methods")));
    }

    /// <summary>
    /// Verifies that region descriptions are compared case-insensitively
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    public async Task VerifyDuplicateRegionDescriptionIsReportedCaseInsensitively()
    {
        const string testData = """
                                public class C
                                {
                                    #region Methods

                                    public void First()
                                    {
                                    }

                                    #endregion // Methods

                                    {|#0:#region methods|}

                                    public void Second()
                                    {
                                    }

                                    #endregion // methods
                                }
                                """;

        await Verify(testData, Diagnostics(RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer.DiagnosticId, CreateMessage("methods")));
    }

    /// <summary>
    /// Verifies that the third and every further repeat of a description is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("RH7311-003")]
    public async Task VerifyEveryFurtherDuplicateRegionDescriptionIsReported()
    {
        const string testData = """
                                public class C
                                {
                                    #region Methods

                                    public void First()
                                    {
                                    }

                                    #endregion // Methods

                                    {|#0:#region Methods|}

                                    public void Second()
                                    {
                                    }

                                    #endregion // Methods

                                    {|#1:#region Methods|}

                                    public void Third()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData, Diagnostics(RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer.DiagnosticId, CreateMessage("Methods"), 2));
    }

    /// <summary>
    /// Verifies that duplicate region descriptions are reported inside an interface declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    public async Task VerifyDuplicateRegionDescriptionIsReportedInInterface()
    {
        const string testData = """
                                public interface IWidget
                                {
                                    #region Methods

                                    void First();

                                    #endregion // Methods

                                    {|#0:#region Methods|}

                                    void Second();

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData, Diagnostics(RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer.DiagnosticId, CreateMessage("Methods")));
    }

    /// <summary>
    /// Verifies that duplicate region descriptions are reported inside a struct declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    public async Task VerifyDuplicateRegionDescriptionIsReportedInStruct()
    {
        const string testData = """
                                public struct C
                                {
                                    #region Methods

                                    public void First()
                                    {
                                    }

                                    #endregion // Methods

                                    {|#0:#region Methods|}

                                    public void Second()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData, Diagnostics(RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer.DiagnosticId, CreateMessage("Methods")));
    }

    /// <summary>
    /// Verifies that duplicate region descriptions are reported inside a record declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    public async Task VerifyDuplicateRegionDescriptionIsReportedInRecord()
    {
        const string testData = """
                                public record C
                                {
                                    #region Methods

                                    public void First()
                                    {
                                    }

                                    #endregion // Methods

                                    {|#0:#region Methods|}

                                    public void Second()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData, Diagnostics(RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer.DiagnosticId, CreateMessage("Methods")));
    }

    /// <summary>
    /// Verifies that duplicate region descriptions are reported inside a record struct declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    public async Task VerifyDuplicateRegionDescriptionIsReportedInRecordStruct()
    {
        const string testData = """
                                public record struct C
                                {
                                    #region Methods

                                    public void First()
                                    {
                                    }

                                    #endregion // Methods

                                    {|#0:#region Methods|}

                                    public void Second()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData, Diagnostics(RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer.DiagnosticId, CreateMessage("Methods")));
    }

    /// <summary>
    /// Verifies that distinct region descriptions do not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    public async Task VerifyNoDiagnosticForDistinctRegionDescriptions()
    {
        const string testData = """
                                public class C
                                {
                                    #region Fields

                                    private int _value;

                                    #endregion // Fields

                                    #region Methods

                                    public void First()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a single region does not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticForSingleRegion()
    {
        const string testData = """
                                public class C
                                {
                                    #region Methods

                                    public void First()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that identical region descriptions in two unrelated types do not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-002")]
    public async Task VerifyNoDiagnosticForDuplicateDescriptionsInDifferentTypes()
    {
        const string testData = """
                                public class First
                                {
                                    #region Methods

                                    public void Method()
                                    {
                                    }

                                    #endregion // Methods
                                }

                                public class Second
                                {
                                    #region Methods

                                    public void Method()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region in a nested type does not collide with the same description in the outer type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-002")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task VerifyNoDiagnosticForDuplicateDescriptionInNestedType()
    {
        const string testData = """
                                public class Outer
                                {
                                    #region Methods

                                    public void Method()
                                    {
                                    }

                                    #endregion // Methods

                                    #region Nested

                                    public class Inner
                                    {
                                        #region Methods

                                        public void Method()
                                        {
                                        }

                                        #endregion // Methods
                                    }

                                    #endregion // Nested
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that two regions without a description do not produce a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    public async Task VerifyNoDiagnosticForRegionsWithoutADescription()
    {
        const string testData = """
                                public class C
                                {
                                    #region

                                    public void First()
                                    {
                                    }

                                    #endregion

                                    #region

                                    public void Second()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that every later top-level region repeating an earlier description, ignoring case, is reported, while regions without a description are not compared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("RH7311-003")]
    [Requirement("SHARED-REGDESC-001")]
    public async Task RepeatedDescriptionsAreReportedOnTheLaterRegions()
    {
        const string testData = """
                                class C
                                {
                                    #region Methods

                                    void A()
                                    {
                                    }

                                    #endregion

                                    {|RH7311:#region  methods|}

                                    void B()
                                    {
                                    }

                                    #endregion

                                    {|RH7311:#region Methods|}

                                    void D()
                                    {
                                    }

                                    #endregion

                                    #region

                                    int _a;

                                    #endregion

                                    #region

                                    int _b;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the regions of two declarations of a partial type are not compared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-002")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionsOfAnotherPartialDeclarationAreNotCompared()
    {
        const string testData = """
                                partial class P
                                {
                                    #region Methods

                                    void A()
                                    {
                                    }

                                    #endregion
                                }

                                partial class P
                                {
                                    #region Methods

                                    void B()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a nested region and a region of a nested type are not top-level regions of the declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-002")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task NestedRegionsAndRegionsOfNestedTypesAreNotTopLevelRegions()
    {
        const string testData = """
                                class C
                                {
                                    #region Methods

                                    #region Methods

                                    void M()
                                    {
                                    }

                                    #endregion

                                    #endregion

                                    class D
                                    {
                                        #region Methods

                                        void N()
                                        {
                                        }

                                        #endregion
                                    }

                                    {|RH7311:#region Methods|}

                                    void O()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the regions of an <c>#if</c> and an <c>#else</c> branch with the same description are not compared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task SameDescriptionInIfAndElseBranchIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                #if DEBUG
                                    #region Fields

                                    int _a;

                                    #endregion
                                #else
                                    #region Fields

                                    int _b;

                                    #endregion
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the regions of an <c>#if</c> and an <c>#else</c> branch with the same description are not compared
    /// when the <c>#if</c> branch is the one the configuration compiles
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task SameDescriptionInIfAndElseBranchIsNotReportedWhenTheIfBranchIsCompiled()
    {
        const string testData = """
                                class C
                                {
                                #if DEBUG
                                    #region Fields

                                    int _a;

                                    #endregion
                                #else
                                    #region Fields

                                    int _b;

                                    #endregion
                                #endif
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(DefineDebug));
    }

    /// <summary>
    /// Verifies that the regions of an <c>#if</c> and an <c>#elif</c> branch with the same description are not compared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task SameDescriptionInIfAndElifBranchIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                #if DEBUG
                                    #region Fields

                                    int _a;

                                    #endregion
                                #elif TRACE
                                    #region Fields

                                    int _b;

                                    #endregion
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example in which the regions of an <c>#if</c> and an <c>#else</c> branch are not
    /// compared with each other, and the region of the branch the build compiles is compared with the region outside
    /// every branch, with and without the symbol defined
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("SHARED-DIAG-008")]
    public async Task RegionOfTheCompiledBranchIsComparedWithARegionOutsideEveryBranch()
    {
        const string testData = """
                                class C
                                {
                                #if DEBUG
                                    #region Fields

                                    int _a;

                                    #endregion
                                #else
                                    #region Fields

                                    int _b;

                                    #endregion
                                #endif

                                    {|RH7311:#region Fields|}

                                    int _c;

                                    #endregion
                                }
                                """;

        await Verify(testData);
        await Verify(testData, test => test.SolutionTransforms.Add(DefineDebug));
    }

    /// <summary>
    /// Verifies that a region in a branch the build excludes is not compared with a region outside every branch, for an
    /// <c>#if</c> whose symbol is not defined and for <c>#if false</c>
    /// </summary>
    /// <param name="condition">The condition of the <c>#if</c> that excludes the branch</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("NEVER", DisplayName = "Undefined symbol")]
    [DataRow("false", DisplayName = "If false")]
    [Requirement("RH7311-001")]
    [Requirement("SHARED-DIAG-008")]
    public async Task RegionInAnExcludedBranchIsNotComparedWithARegionOutsideEveryBranch(string condition)
    {
        var testData = $$"""
                         class C
                         {
                             #region Fields

                             int _a;

                             #endregion

                         #if {{condition}}
                             #region Fields

                             int _b;

                             #endregion
                         #endif
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region in the compiled branch of an <c>#elif</c> is compared with a region outside every branch,
    /// and the region of the excluded <c>#if</c> branch is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("SHARED-DIAG-008")]
    public async Task RegionOfTheCompiledElifBranchIsComparedWithARegionOutsideEveryBranch()
    {
        const string testData = """
                                class C
                                {
                                    #region Fields

                                    int _a;

                                    #endregion

                                #if NEVER
                                    #region Fields

                                    int _b;

                                    #endregion
                                #elif !NEVER
                                    {|RH7311:#region Fields|}

                                    int _c;

                                    #endregion
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that two regions outside every branch are still compared when a conditional directive with a region of
    /// the same description stands between them, and that the region in the branch is compared as well where the build
    /// compiles it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("SHARED-DIAG-008")]
    public async Task RegionsOutsideEveryBranchAreComparedAcrossAConditionalDirective()
    {
        const string testData = """
                                class C
                                {
                                    #region Fields

                                    int _a;

                                    #endregion

                                #if DEBUG
                                    #region Fields

                                    int _b;

                                    #endregion
                                #endif

                                    {|RH7311:#region Fields|}

                                    int _c;

                                    #endregion
                                }
                                """;

        const string withSymbol = """
                                  class C
                                  {
                                      #region Fields

                                      int _a;

                                      #endregion

                                  #if DEBUG
                                      {|RH7311:#region Fields|}

                                      int _b;

                                      #endregion
                                  #endif

                                      {|RH7311:#region Fields|}

                                      int _c;

                                      #endregion
                                  }
                                  """;

        await Verify(testData);
        await Verify(withSymbol, test => test.SolutionTransforms.Add(DefineDebug));
    }

    /// <summary>
    /// Verifies the specification example in which the region of a nested enum is not compared with the regions of the
    /// type that holds the enum
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-002")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionOfANestedEnumIsNotComparedWithTheRegionsOfTheType()
    {
        const string testData = """
                                class C
                                {
                                    #region Values

                                    int _a;

                                    #endregion

                                    enum E
                                    {
                                        #region Values
                                        A,
                                        #endregion
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the region of a nested enum that stands in front of the regions of the type is not compared with them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-002")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionOfANestedEnumInFrontOfTheRegionsOfTheTypeIsNotCompared()
    {
        const string testData = """
                                class C
                                {
                                    enum E
                                    {
                                        #region Values
                                        A,
                                        #endregion
                                    }

                                    #region Values

                                    int _a;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that two regions with the same description inside a nested enum are not top-level regions of the type
    /// that holds the enum
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-002")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task TwoRegionsWithTheSameDescriptionInsideANestedEnumAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                    enum E
                                    {
                                        #region Values
                                        A,
                                        #endregion

                                        #region Values
                                        B,
                                        #endregion
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the top-level regions of a type are still compared when a nested enum with a region of the same
    /// description stands between them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("RH7311-002")]
    public async Task TopLevelRegionsAreComparedAcrossANestedEnumWithARegion()
    {
        const string testData = """
                                class C
                                {
                                    #region Values

                                    int _a;

                                    #endregion

                                    enum E
                                    {
                                        #region Values
                                        A,
                                        #endregion
                                    }

                                    {|RH7311:#region Values|}

                                    int _b;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example in which a conditional directive encloses the whole declaration, so its
    /// regions lie in no branch and are compared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    public async Task RegionsOfADeclarationThatAConditionalDirectiveEnclosesAreCompared()
    {
        const string testData = """
                                #if !NEVER
                                class C
                                {
                                    #region Methods

                                    void A()
                                    {
                                    }

                                    #endregion

                                    {|RH7311:#region Methods|}

                                    void B()
                                    {
                                    }

                                    #endregion
                                }
                                #endif
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that two regions in the compiled branch of a conditional directive that starts inside the declaration
    /// are compared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("SHARED-DIAG-008")]
    public async Task RegionsInACompiledBranchThatStartsInsideTheDeclarationAreCompared()
    {
        const string testData = """
                                class C
                                {
                                #if !NEVER
                                    #region Methods

                                    void A()
                                    {
                                    }

                                    #endregion

                                    {|RH7311:#region Methods|}

                                    void B()
                                    {
                                    }

                                    #endregion
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region in a compiled branch that starts inside the declaration is compared, also when another
    /// conditional directive encloses the whole declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("SHARED-DIAG-008")]
    public async Task RegionInACompiledBranchInsideADeclarationThatAConditionalDirectiveEnclosesIsCompared()
    {
        const string testData = """
                                #if !NEVER
                                class C
                                {
                                    #region Methods

                                    void A()
                                    {
                                    }

                                    #endregion

                                #if !NEVER
                                    {|RH7311:#region Methods|}

                                    void B()
                                    {
                                    }

                                    #endregion
                                #endif
                                }
                                #endif
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the union example of RH7311-001: a top-level region of a union whose description repeats an earlier one
    /// is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    [Requirement("RH7311-003")]
    public async Task UnionRepeatedRegionDescriptionIsReported()
    {
        const string testCode = """
                                union U(int, string)
                                {
                                    #region Methods

                                    int A() => 1;

                                    #endregion

                                    {|RH7311:#region Methods|}

                                    int B() => 2;

                                    #endregion
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a region of a union nested in a class is not compared with a region of the class, and a region of
    /// the class not with one of the union
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-002")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task NestedUnionRegionIsNotComparedWithRegionsOfTheClass()
    {
        const string testCode = """
                                public class C
                                {
                                    #region Methods

                                    public int A() => 1;

                                    #endregion

                                    union N(int, string)
                                    {
                                        #region Methods

                                        public int B() => 2;

                                        #endregion
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that the regions of two declarations of a partial union are not compared with each other
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-002")]
    public async Task RegionsOfTwoPartsOfPartialUnionAreNotCompared()
    {
        const string testCode = """
                                public partial union U(int, string)
                                {
                                    #region Methods

                                    public int A() => 1;

                                    #endregion
                                }

                                public partial union U
                                {
                                    #region Methods

                                    public int B() => 2;

                                    #endregion
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example in which the region of an extension block belongs to the block, so only the
    /// second top-level region of the containing type with the same description is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionOfAnExtensionBlockIsNotATopLevelRegionOfTheContainingType()
    {
        const string testData = """
                                public static class E
                                {
                                    #region Methods

                                    public static int Zero() => 0;

                                    #endregion

                                    extension(int value)
                                    {
                                        #region Methods

                                        public int Twice() => value * 2;

                                        #endregion
                                    }

                                    {|RH7311:#region Methods|}

                                    public static int One() => 1;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region of the containing type around an extension block is not compared with the region of the
    /// block that has the same description
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionAroundAnExtensionBlockIsNotComparedWithTheRegionOfTheBlock()
    {
        const string testData = """
                                public static class E
                                {
                                    #region Extensions

                                    extension(int value)
                                    {
                                        #region Extensions

                                        public int Twice() => value * 2;

                                        #endregion
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the regions of two extension blocks of one type are not compared with each other
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionsOfTwoExtensionBlocksAreNotCompared()
    {
        const string testData = """
                                public static class E
                                {
                                    extension(int value)
                                    {
                                        #region Methods

                                        public int Twice() => value * 2;

                                        #endregion
                                    }

                                    extension(string text)
                                    {
                                        #region Methods

                                        public int Length() => text.Length;

                                        #endregion
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: two prescribed names that differ in casing are not compared, while an exact
    /// repeat of a prescribed name is reported, and so is a pair of which only one name is prescribed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-004")]
    public async Task PrescribedNamesThatDifferInCasingAreNotCompared()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }

                                    public virtual void O()
                                    {
                                    }
                                }

                                interface MyBase
                                {
                                    void N();
                                }

                                class C : myBase, MyBase
                                {
                                    #region MyBase

                                    public void N()
                                    {
                                    }

                                    #endregion

                                    #region myBase

                                    public override void M()
                                    {
                                    }

                                    #endregion

                                    {|RH7311:#region myBase|}

                                    public override void O()
                                    {
                                    }

                                    #endregion
                                }

                                class D : myBase
                                {
                                    #region MyBase

                                    int _a;

                                    #endregion

                                    {|RH7311:#region myBase|}

                                    public override void M()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that three regions whose names differ at most in casing are compared pair by pair, where <c>myBase</c>
    /// and <c>MyBase</c> are prescribed and <c>MYBASE</c> is not, whatever their order
    /// </summary>
    /// <param name="first">Directive of the first region</param>
    /// <param name="second">Directive of the second region</param>
    /// <param name="third">Directive of the third region</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#region myBase", "#region MyBase", "{|RH7311:#region myBase|}")]
    [DataRow("#region MyBase", "#region myBase", "{|RH7311:#region MyBase|}")]
    [DataRow("#region myBase", "#region MyBase", "{|RH7311:#region MYBASE|}")]
    [DataRow("#region MYBASE", "{|RH7311:#region myBase|}", "{|RH7311:#region MyBase|}")]
    [DataRow("#region myBase", "{|RH7311:#region MYBASE|}", "{|RH7311:#region MyBase|}")]
    [DataRow("#region myBase", "{|RH7311:#region myBase|}", "#region MyBase")]
    [Requirement("RH7311-004")]
    [Requirement("RH7311-001")]
    public async Task ThreeRegionsAreComparedPairByPair(string first, string second, string third)
    {
        var testData = $$"""
                         class myBase
                         {
                             public virtual void M()
                             {
                             }
                         }

                         interface MyBase
                         {
                             void N();
                         }

                         class C : myBase, MyBase
                         {
                             public override void M()
                             {
                             }

                             public void N()
                             {
                             }

                             {{first}}

                             int _a;

                             #endregion

                             {{second}}

                             int _b;

                             #endregion

                             {{third}}

                             int _c;

                             #endregion
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a region around an excluded branch that is named after a base type counts as one
    /// with a prescribed name, and a region without an excluded branch does not when no compiled member asks for its name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-004")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task NameOfARegionAroundAnExcludedBranchCountsAsPrescribed()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                interface MyBase
                                {
                                    void N();
                                }

                                class C : myBase, MyBase
                                {
                                    #region MyBase

                                    public void N()
                                    {
                                    }

                                    #endregion

                                    #region myBase

                                #if FEATURE
                                    public override void M()
                                    {
                                    }
                                #endif

                                    #endregion
                                }

                                class D : myBase, MyBase
                                {
                                    #region MyBase

                                    public void N()
                                    {
                                    }

                                    #endregion

                                    {|RH7311:#region myBase|}

                                    int _a;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an exact repeat of a prescribed name stays reported when the regions enclose an excluded branch, and
    /// that two names no base type has are still compared ignoring case
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-004")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task ExactRepeatAndOtherNamesAroundAnExcludedBranchAreReported()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                interface MyBase
                                {
                                    void N();
                                }

                                class C : myBase, MyBase
                                {
                                    public void N()
                                    {
                                    }

                                    #region myBase
                                #if FEATURE
                                #endif
                                    #endregion

                                    #region MyBase
                                #if FEATURE
                                #endif
                                    #endregion

                                    {|RH7311:#region myBase|}
                                #if FEATURE
                                #endif
                                    #endregion

                                    #region fields
                                #if FEATURE
                                #endif
                                    #endregion

                                    {|RH7311:#region Fields|}
                                #if FEATURE
                                #endif
                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that each region is judged on its own: the same name counts as prescribed only for the region that encloses
    /// an excluded branch, so a later region is reported because of the one that encloses none
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-004")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task ExcludedBranchInOneRegionDoesNotCountForAnotherRegionWithTheSameName()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                interface MyBase
                                {
                                    void N();
                                }

                                class C : myBase, MyBase
                                {
                                    #region myBase
                                    #endregion

                                    {|RH7311:#region myBase|}
                                #if FEATURE
                                #endif
                                    #endregion

                                    {|RH7311:#region MyBase|}

                                    public void N()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a region that opens in the header of the type is one of the type, so its name is
    /// prescribed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-004")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task PrescribedNameInTheHeaderIsNotCompared()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                interface MyBase
                                {
                                    void N();
                                }

                                class C : myBase, MyBase
                                #region myBase
                                {
                                    public override void M()
                                    {
                                    }

                                    #endregion

                                    #region MyBase

                                    public void N()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: the regions inside two initializers are no regions of the type, so their equal
    /// descriptions are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionsInsideTheInitializersOfTwoFieldsAreNotCompared()
    {
        const string testData = """
                                class C
                                {
                                    int[] _a =
                                    [
                                        #region Values
                                        1,
                                        2
                                        #endregion
                                    ];

                                    int[] _b =
                                    [
                                        #region Values
                                        3,
                                        4
                                        #endregion
                                    ];
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a region that starts in the header of a type and ends behind the type does not enclose
    /// the regions of the type, so the second one with the same description is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionsInsideARegionThatStartsInTheHeaderAreCompared()
    {
        const string testData = """
                                class C
                                #region Body
                                {
                                    #region Methods

                                    void M()
                                    {
                                    }

                                    #endregion

                                    {|RH7311:#region Methods|}

                                    void N()
                                    {
                                    }

                                    #endregion
                                }
                                #endregion
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a region that starts in the header of a type and ends in its body encloses the first region
    /// with the same description, which is then no top-level region, so the second one is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionNestedInARegionThatStartsInTheHeaderIsNotComparedWithTheRegionBehind()
    {
        const string testData = """
                                class C
                                #region Body
                                {
                                    #region Methods

                                    void M()
                                    {
                                    }

                                    #endregion

                                    #endregion

                                    #region Methods

                                    void N()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a region that starts in the header of a type and ends in its body is a top-level region, so
    /// the region behind it with the same description is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionThatStartsInTheHeaderIsComparedWithTheRegionBehind()
    {
        const string testData = """
                                class C
                                #region Methods
                                {
                                    void M()
                                    {
                                    }

                                    #endregion

                                    {|RH7311:#region Methods|}

                                    void N()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region that starts in the header of a type and that nothing closes encloses no region of the type, so the second
    /// one with the same description is reported. Only an unclosed region inside the braces encloses the regions behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task UnclosedRegionInTheHeaderDoesNotEncloseTheRegionsOfTheType()
    {
        const string testData = """
                                class C
                                #region Body
                                {
                                    #region Methods

                                    void M()
                                    {
                                    }

                                    #endregion

                                    {|RH7311:#region Methods|}

                                    void N()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData,
                     static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a description that starts with <c>//</c> is compared like any other, so the second region with it is reported,
    /// while a region with the same words and no slashes has another description
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7311-001")]
    public async Task RepeatedDescriptionStartingWithSlashesIsReported()
    {
        const string testData = """
                                class C
                                {
                                    #region // Fields

                                    int _a;

                                    #endregion // // Fields

                                    #region Fields

                                    int _b;

                                    #endregion // Fields

                                    {|RH7311:#region // Fields|}

                                    int _c;

                                    #endregion // // Fields
                                }
                                """;

        await Verify(testData);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Defines the preprocessor symbol <c>DEBUG</c> for the test project
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <returns>Solution</returns>
    private static Solution DefineDebug(Solution solution, ProjectId projectId)
    {
        return solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                   ? solution.WithProjectParseOptions(projectId, parseOptions.WithPreprocessorSymbols("DEBUG"))
                   : solution;
    }

    /// <summary>
    /// Creates the expected diagnostic message for the given region description
    /// </summary>
    /// <param name="regionDescription">Region description</param>
    /// <returns>Diagnostic message</returns>
    private static string CreateMessage(string regionDescription)
    {
        return string.Format(MessageFormat, regionDescription);
    }

    #endregion // Methods
}