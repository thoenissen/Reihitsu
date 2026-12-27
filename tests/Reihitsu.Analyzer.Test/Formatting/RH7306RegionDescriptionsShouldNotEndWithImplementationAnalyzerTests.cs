using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7306RegionDescriptionsShouldNotEndWithImplementationAnalyzer"/>
/// </summary>
[TestClass]
public class RH7306RegionDescriptionsShouldNotEndWithImplementationAnalyzerTests : BatchCodeFixTestsBase<RH7306RegionDescriptionsShouldNotEndWithImplementationAnalyzer, RH7306RegionDescriptionsShouldNotEndWithImplementationCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that concise region descriptions do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsForConciseDescriptions()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region Methods

                                    public void DoWork()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that region descriptions ending with implementation are detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-001")]
    public async Task VerifyRegionDescriptionsEndingWithImplementationAreDetected()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    {|#0:#region Methods implementation|}

                                    public void DoWork()
                                    {
                                    }

                                    {|#1:#endregion // Methods implementation|}
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     #region Methods

                                     public void DoWork()
                                     {
                                     }

                                     #endregion // Methods
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7306RegionDescriptionsShouldNotEndWithImplementationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that case-insensitive implementation suffixes are detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-001")]
    public async Task VerifyImplementationSuffixIsDetectedCaseInsensitively()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    {|#0:#region IDisposable IMPLEMENTATION|}

                                    public void Dispose()
                                    {
                                    }

                                    {|#1:#endregion // IDisposable IMPLEMENTATION|}
                                }
                                """;

        await Verify(testData, Diagnostics(RH7306RegionDescriptionsShouldNotEndWithImplementationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that words merely containing implementation are not detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-002")]
    public async Task VerifyDescriptionsContainingImplementationAsPartOfAnotherWordAreIgnored()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    #region ImplementationDetails

                                    public void DoWork()
                                    {
                                    }

                                    #endregion // ImplementationDetails
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that region and end directives whose description ends with the word implementation, in any casing, are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-001")]
    [Requirement("SHARED-REGDESC-002")]
    public async Task DescriptionsEndingWithTheWordImplementationAreReported()
    {
        const string testData = """
                                class C
                                {
                                    {|RH7306:#region IDisposable implementation|}

                                    int _a;

                                    #endregion

                                    {|RH7306:#region Implementation|}

                                    int _b;

                                    {|RH7306:#endregion // IComparable IMPLEMENTATION|}
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that implementation as part of a longer word or followed by other text is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-002")]
    public async Task WordInsideOrBeforeOtherTextIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    #region Reimplementation

                                    int _a;

                                    #endregion // Reimplementation

                                    #region IDisposable implementation details

                                    int _b;

                                    #endregion // IDisposable implementation details
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the code fix removes the trailing word from the reported directive and from its partner when that ends with the word as well
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-003")]
    public async Task CodeFixRemovesTheTrailingWordFromBothDirectives()
    {
        const string testData = """
                                class C
                                {
                                    {|RH7306:#region IDisposable implementation|}

                                    int _a;

                                    {|RH7306:#endregion // IDisposable implementation|}

                                    {|RH7306:#region IComparable implementation|}

                                    int _b;

                                    #endregion

                                    #region ICloneable

                                    int _c;

                                    {|RH7306:#endregion ICloneable Implementation|}
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     #region IDisposable

                                     int _a;

                                     #endregion // IDisposable

                                     #region IComparable

                                     int _b;

                                     #endregion

                                     #region ICloneable

                                     int _c;

                                     #endregion ICloneable
                                 }
                                 """;

        await Verify(testData, fixedData);
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered for a directive whose description is the word alone, in
    /// any casing and also without a space behind the comment marker
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-004")]
    public async Task NoCodeFixWhenNothingRemainsOfTheDescription()
    {
        const string source = """
                              class C
                              {
                                  {|RH7306:#region Implementation|}

                                  int _a;

                                  {|RH7306:#endregion // Implementation|}

                                  #region IDisposable

                                  int _b;

                                  {|RH7306:#endregion //Implementation|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the specification example: no code fix is offered for either directive when the partner's description is
    /// the word alone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-004")]
    public async Task NoCodeFixWhenNothingWouldRemainOfThePartnerDescription()
    {
        const string source = """
                              class C
                              {
                                  {|RH7306:#region IDisposable implementation|}

                                  int _a;

                                  {|RH7306:#endregion // implementation|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that no code fix is offered for either directive when the partner's description, written without a space
    /// behind the comment marker, is the word alone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-004")]
    public async Task NoCodeFixWhenNothingWouldRemainOfAPartnerDescriptionWithoutASpace()
    {
        const string source = """
                              class C
                              {
                                  {|RH7306:#region IDisposable implementation|}

                                  int _a;

                                  {|RH7306:#endregion //implementation|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that the fix removes the word from a partner whose description follows the comment marker without a space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-003")]
    public async Task CodeFixRemovesTheTrailingWordFromAPartnerWithoutASpaceBehindTheCommentMarker()
    {
        const string source = """
                              class C
                              {
                                  {|RH7306:#region IDisposable implementation|}

                                  int _a;

                                  {|RH7306:#endregion //IDisposable implementation|}
                              }
                              """;

        const string fixedSource = """
                                   class C
                                   {
                                       #region IDisposable

                                       int _a;

                                       #endregion //IDisposable
                                   }
                                   """;

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies that an end-region description ending with implementation in front of the closing brace of a class with
    /// a primary constructor is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-001")]
    [Requirement("SHARED-REGDESC-002")]
    public async Task VerifyEndRegionInFrontOfClosingBraceOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                public class Service(int value)
                                {
                                    #region Properties
                                    public int Value => value;
                                    {|#0:#endregion // Member Implementation|}
                                }
                                """;

        await Verify(testData, Diagnostics(RH7306RegionDescriptionsShouldNotEndWithImplementationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a region description ending with implementation in front of a positional record is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-001")]
    [Requirement("SHARED-REGDESC-002")]
    public async Task VerifyRegionInFrontOfPositionalRecordIsReportedOnce()
    {
        const string testData = """
                                {|#0:#region Record Implementation|}
                                public record R(int A);
                                #endregion // Record
                                """;

        await Verify(testData, Diagnostics(RH7306RegionDescriptionsShouldNotEndWithImplementationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a region named after the base type <c>Implementation</c> of an override is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-005")]
    public async Task RegionNamedAfterTheBaseTypeOfAnOverrideIsNotReported()
    {
        const string testData = """
                                class Implementation
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Implementation
                                {
                                    #region Implementation

                                    public override void M()
                                    {
                                    }

                                    #endregion // Implementation
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a region named after the base type <c>Implementation</c> is reported in a
    /// type that overrides nothing of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-005")]
    public async Task RegionNamedAfterABaseTypeNoMemberComesFromIsReported()
    {
        const string testData = """
                                class Implementation
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Implementation
                                {
                                    {|RH7306:#region Implementation|}

                                    int _a;

                                    {|RH7306:#endregion // Implementation|}
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that each directive is judged on its own description: with another casing than the prescribed name it
    /// is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-005")]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task PrescribedNameIsMatchedInItsExactCasing()
    {
        const string testData = """
                                class Implementation
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Implementation
                                {
                                    #region Implementation

                                    public override void M()
                                    {
                                    }

                                    {|RH7306:#endregion // implementation|}
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region named after an interface <c>implementation</c> that a member of the type implements is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-005")]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task RegionNamedAfterALowerCaseInterfaceIsNotReported()
    {
        const string testData = """
                                interface implementation
                                {
                                    void N();
                                }

                                class C : implementation
                                {
                                    #region implementation

                                    void implementation.N()
                                    {
                                    }

                                    #endregion // implementation
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the name decides, not where the region lies or what it holds, and that a nested type is judged by
    /// its own members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-005")]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task PrescribedNameInAMethodBodyAndInAnotherPartIsNotReported()
    {
        const string testData = """
                                class Implementation
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                partial class C : Implementation
                                {
                                    public override void M()
                                    {
                                        #region Implementation
                                        System.Console.WriteLine();
                                        #endregion // Implementation
                                    }

                                    class Nested
                                    {
                                        {|RH7306:#region Implementation|}

                                        int _a;

                                        {|RH7306:#endregion // Implementation|}
                                    }
                                }

                                partial class C
                                {
                                    #region Implementation

                                    int _b;

                                    #endregion // Implementation
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that in a branch the build excludes, the name of a base type is enough, whatever the region holds, and
    /// that the same name in a type without that base type is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-005")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task ExcludedRegionNamedAfterABaseTypeIsNotReported()
    {
        const string testData = """
                                class Implementation
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Implementation
                                {
                                #if FEATURE
                                    #region Implementation

                                    int _a;

                                    #endregion // Implementation
                                #endif
                                }

                                class D
                                {
                                #if FEATURE
                                    {|RH7306:#region Implementation|}

                                    int _a;

                                    {|RH7306:#endregion // Implementation|}
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a directive whose partner has the prescribed name <c>Implementation</c> is reported without a code
    /// fix, because nothing would remain of the partner's description
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-005")]
    [Requirement("RH7306-004")]
    public async Task NoCodeFixWhenThePartnerDescriptionIsAPrescribedName()
    {
        const string testData = """
                                class Implementation
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Implementation
                                {
                                    {|RH7306:#region Foo implementation|}

                                    public override void M()
                                    {
                                    }

                                    #endregion // Implementation
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    /// <summary>
    /// Verifies that both directives of a compiled region around an excluded branch are left out when they name a base
    /// type, and that both are reported in a type without that base type and in a region without an excluded branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-005")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task CompiledRegionAroundAnExcludedBranchNamedAfterABaseTypeIsNotReported()
    {
        const string testData = """
                                class Implementation
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Implementation
                                {
                                    #region Implementation

                                #if FEATURE
                                    public override void M()
                                    {
                                    }
                                #endif

                                    #endregion // Implementation

                                    {|RH7306:#region Implementation|}

                                    int _a;

                                    {|RH7306:#endregion // Implementation|}
                                }

                                class D
                                {
                                    {|RH7306:#region Implementation|}

                                #if FEATURE
                                    int _a;
                                #endif

                                    {|RH7306:#endregion // Implementation|}
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that around an excluded branch each directive is judged by its own description: the directive that names
    /// the base type is left out, and its partner with a longer description is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-005")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task DirectivesAroundAnExcludedBranchAreJudgedByTheirOwnDescription()
    {
        const string testData = """
                                class Implementation
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Implementation
                                {
                                    #region Implementation

                                #if FEATURE
                                #endif

                                    {|RH7306:#endregion // Foo implementation|}

                                    {|RH7306:#region Foo implementation|}

                                #if FEATURE
                                #endif

                                    #endregion // Implementation
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region that opens in the header of the type belongs to the type, and one that opens in the header of
    /// a nested type to the nested type, whose members ask for no such name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-005")]
    [Requirement("SHARED-REGGROUP-007")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionInAHeaderIsJudgedByTheTypeOfThatHeader()
    {
        const string testData = """
                                class Implementation
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Implementation
                                #region Implementation
                                {
                                    public override void M()
                                    {
                                    }

                                    #endregion // Implementation

                                    class N
                                    {|RH7306:#region Implementation|}
                                    {
                                        int _a;

                                        {|RH7306:#endregion // Implementation|}
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that both directives are reported when their description starts with <c>//</c> and ends with the word, and that
    /// the fix removes the word and keeps the slashes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-001")]
    [Requirement("RH7306-003")]
    public async Task TrailingWordOfADescriptionStartingWithSlashesIsReportedAndRemoved()
    {
        const string testData = """
                                class C
                                {
                                    {|#0:#region // IDisposable implementation|}

                                    int _a;

                                    {|#1:#endregion // // IDisposable implementation|}
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     #region // IDisposable

                                     int _a;

                                     #endregion // // IDisposable
                                 }
                                 """;

        await Verify(testData,
                     fixedData,
                     Diagnostics(RH7306RegionDescriptionsShouldNotEndWithImplementationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifies that a <c>#region</c> whose description is <c>//</c> and the word is reported, and that no code fix is offered
    /// for either directive when the description of the <c>#endregion</c> is the word alone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7306-001")]
    [Requirement("RH7306-004")]
    public async Task NoCodeFixForADescriptionStartingWithSlashesWhenThePartnerIsTheWordAlone()
    {
        const string testData = """
                                class C
                                {
                                    {|RH7306:#region // Implementation|}

                                    int _a;

                                    {|RH7306:#endregion // Implementation|}
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testData);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    {|#0:#region Methods implementation|}

                                    public void DoWork()
                                    {
                                    }

                                    {|#1:#endregion // Methods implementation|}
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     #region Methods

                                     public void DoWork()
                                     {
                                     }

                                     #endregion // Methods
                                 }
                                 """;

        // Both diagnostics belong to the same region's #region and #endregion description; the fix registered
        // for either one strips the "implementation" suffix from both directive lines, so the two computed
        // fixes target the exact same span, the strongest form of interference in this batch, and the batch
        // fixer must still converge to correcting them once
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH7306RegionDescriptionsShouldNotEndWithImplementationAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}