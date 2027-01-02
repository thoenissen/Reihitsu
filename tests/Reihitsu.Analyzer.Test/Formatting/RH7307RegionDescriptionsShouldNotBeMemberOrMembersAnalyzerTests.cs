using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7307RegionDescriptionsShouldNotBeMemberOrMembersAnalyzer"/>
/// </summary>
[TestClass]
public class RH7307RegionDescriptionsShouldNotBeMemberOrMembersAnalyzerTests : AnalyzerTestsBase<RH7307RegionDescriptionsShouldNotBeMemberOrMembersAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that descriptive region labels do not produce diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyNoDiagnosticsForDescriptiveRegionLabels()
    {
        const string testData = """
                                internal class Example
                                {
                                    #region Methods

                                    internal void DoWork()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that region descriptions equal to Member are detected
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-001")]
    public async Task VerifyRegionDescriptionEqualToMemberIsDetected()
    {
        const string testData = """
                                internal class Example
                                {
                                    {|#0:#region Member|}

                                    internal void DoWork()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        await Verify(testData, Diagnostics(RH7307RegionDescriptionsShouldNotBeMemberOrMembersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that endregion descriptions equal to Members are detected case-insensitively
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-001")]
    public async Task VerifyEndRegionDescriptionEqualToMembersIsDetectedCaseInsensitively()
    {
        const string testData = """
                                internal class Example
                                {
                                    #region Methods

                                    internal void DoWork()
                                    {
                                    }

                                    {|#0:#endregion // mEmBeRs|}
                                }
                                """;

        await Verify(testData, Diagnostics(RH7307RegionDescriptionsShouldNotBeMemberOrMembersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that longer descriptions containing the forbidden words are ignored
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-002")]
    public async Task VerifyLongerDescriptionsContainingForbiddenWordsAreIgnored()
    {
        const string testData = """
                                internal class Example
                                {
                                    #region Member helpers

                                    internal void DoWork()
                                    {
                                    }

                                    #endregion // Members of Example
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that region and end directives whose whole description is Member or Members, in any casing, are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-001")]
    [Requirement("SHARED-REGDESC-001")]
    [Requirement("SHARED-REGDESC-002")]
    public async Task DescriptionThatIsOnlyMemberOrMembersIsReported()
    {
        const string testData = """
                                class C
                                {
                                    {|RH7307:#region members|}

                                    int _a;

                                    {|RH7307:#endregion //Member|}

                                    #region Fields

                                    int _b;

                                    {|RH7307:#endregion MEMBERS|}
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a description containing Member or Members together with other text is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-002")]
    public async Task LongerDescriptionIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    #region Static members

                                    static int _a;

                                    #endregion // Static members

                                    #region Member list

                                    int _b;

                                    #endregion // Member list
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the region and the end directive are each checked and reported on their own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-001")]
    [Requirement("SHARED-REGDESC-002")]
    public async Task EveryRegionDirectiveIsReportedOnItsOwn()
    {
        const string testData = """
                                class C
                                {
                                    #region Methods

                                    void M()
                                    {
                                    }

                                    {|RH7307:#endregion // Members|}

                                    {|RH7307:#region Members|}

                                    int _a;

                                    {|RH7307:#endregion // Members|}
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that region directives inside an element body and inside an excluded branch are checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-001")]
    [Requirement("SHARED-REGDESC-002")]
    public async Task DirectivesInAnElementBodyAndAnExcludedBranchAreChecked()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        {|RH7307:#region Members|}
                                        var a = 1;
                                        #endregion // Locals
                                    }

                                #if false
                                    {|RH7307:#region Members|}

                                    #endregion // Inactive
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an end-region description equal to Members in front of the closing brace of a class with a primary
    /// constructor is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-001")]
    [Requirement("SHARED-REGDESC-002")]
    public async Task VerifyEndRegionInFrontOfClosingBraceOfClassWithPrimaryConstructorIsReportedOnce()
    {
        const string testData = """
                                public class Other(int value)
                                {
                                    #region Properties
                                    public int Value => value;
                                    {|#0:#endregion // Members|}
                                }
                                """;

        await Verify(testData, Diagnostics(RH7307RegionDescriptionsShouldNotBeMemberOrMembersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a region description equal to Members in front of a positional record is reported once
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-001")]
    [Requirement("SHARED-REGDESC-002")]
    public async Task VerifyRegionInFrontOfPositionalRecordIsReportedOnce()
    {
        const string testData = """
                                {|#0:#region Members|}
                                public record R(int A);
                                #endregion // Records
                                """;

        await Verify(testData, Diagnostics(RH7307RegionDescriptionsShouldNotBeMemberOrMembersAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example: a region named after the base type <c>Member</c> of an override is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-003")]
    public async Task RegionNamedAfterTheBaseTypeOfAnOverrideIsNotReported()
    {
        const string testData = """
                                class Member
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Member
                                {
                                    #region Member

                                    public override void M()
                                    {
                                    }

                                    #endregion // Member
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a region named after the base type <c>Member</c> is reported in a type that
    /// overrides nothing of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-003")]
    public async Task RegionNamedAfterABaseTypeNoMemberComesFromIsReported()
    {
        const string testData = """
                                class Member
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Member
                                {
                                    {|RH7307:#region Member|}

                                    int _a;

                                    {|RH7307:#endregion // Member|}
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
    [Requirement("RH7307-003")]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task PrescribedNameIsMatchedInItsExactCasing()
    {
        const string testData = """
                                class Member
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Member
                                {
                                    #region Member

                                    public override void M()
                                    {
                                    }

                                    {|RH7307:#endregion // member|}
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region named after an interface <c>member</c> that a member of the type implements is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-003")]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task RegionNamedAfterALowerCaseInterfaceIsNotReported()
    {
        const string testData = """
                                interface member
                                {
                                    void N();
                                }

                                class C : member
                                {
                                    #region member

                                    void member.N()
                                    {
                                    }

                                    #endregion // member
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
    [Requirement("RH7307-003")]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task PrescribedNameInAMethodBodyAndInAnotherPartIsNotReported()
    {
        const string testData = """
                                class Member
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                partial class C : Member
                                {
                                    public override void M()
                                    {
                                        #region Member
                                        System.Console.WriteLine();
                                        #endregion // Member
                                    }

                                    class Nested
                                    {
                                        {|RH7307:#region Member|}

                                        int _a;

                                        {|RH7307:#endregion // Member|}
                                    }
                                }

                                partial class C
                                {
                                    #region Member

                                    int _b;

                                    #endregion // Member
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
    [Requirement("RH7307-003")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task ExcludedRegionNamedAfterABaseTypeIsNotReported()
    {
        const string testData = """
                                class Member
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Member
                                {
                                #if FEATURE
                                    #region Member

                                    int _a;

                                    #endregion // Member
                                #endif
                                }

                                class D
                                {
                                #if FEATURE
                                    {|RH7307:#region Member|}

                                    int _a;

                                    {|RH7307:#endregion // Member|}
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region named after the base type <c>Members</c> of an override is not reported, while
    /// <c>Member</c> in the same type is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-003")]
    public async Task RegionNamedAfterABaseTypeMembersIsNotReported()
    {
        const string testData = """
                                class Members
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Members
                                {
                                    #region Members

                                    public override void M()
                                    {
                                    }

                                    #endregion // Members

                                    {|RH7307:#region Member|}

                                    int _a;

                                    {|RH7307:#endregion // Member|}
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that both directives of a compiled region around an excluded branch are left out when they name a base
    /// type, and that both are reported in a type without that base type and in a region without an excluded branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-003")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task CompiledRegionAroundAnExcludedBranchNamedAfterABaseTypeIsNotReported()
    {
        const string testData = """
                                class Member
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Member
                                {
                                    #region Member

                                #if FEATURE
                                    public override void M()
                                    {
                                    }
                                #endif

                                    #endregion // Member

                                    {|RH7307:#region Member|}

                                    int _a;

                                    {|RH7307:#endregion // Member|}
                                }

                                class D
                                {
                                    {|RH7307:#region Member|}

                                #if FEATURE
                                    int _a;
                                #endif

                                    {|RH7307:#endregion // Member|}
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
    [Requirement("RH7307-003")]
    [Requirement("SHARED-REGGROUP-007")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionInAHeaderIsJudgedByTheTypeOfThatHeader()
    {
        const string testData = """
                                class Member
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : Member
                                #region Member
                                {
                                    public override void M()
                                    {
                                    }

                                    #endregion // Member

                                    class N
                                    {|RH7307:#region Member|}
                                    {
                                        int _a;

                                        {|RH7307:#endregion // Member|}
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a description that holds <c>//</c> in front of the forbidden word is a longer description and not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7307-002")]
    public async Task ForbiddenWordBehindSlashesOfTheDescriptionIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    #region // Members

                                    int _a;

                                    #endregion // // Members
                                }
                                """;

        await Verify(testData);
    }

    #endregion // Tests
}