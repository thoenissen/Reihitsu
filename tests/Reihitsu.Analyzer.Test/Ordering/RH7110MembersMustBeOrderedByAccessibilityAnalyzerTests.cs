using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Test methods for <see cref="RH7110MembersMustBeOrderedByAccessibilityAnalyzer"/>
/// </summary>
[TestClass]
public class RH7110MembersMustBeOrderedByAccessibilityAnalyzerTests : AnalyzerTestsBase<RH7110MembersMustBeOrderedByAccessibilityAnalyzer>
{
    #region Diagnostic cases

    /// <summary>
    /// Verifying a public method after a private method of the same kind is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    [Requirement("RH7110-004")]
    public async Task PublicMethodAfterPrivateMethodIsReported()
    {
        const string testCode = """
                                public class TestClass
                                {
                                    private void Helper()
                                    {
                                    }

                                    public void {|#0:Run|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, Diagnostics(RH7110MembersMustBeOrderedByAccessibilityAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying a protected member after a private member of the same kind is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    public async Task ProtectedMethodAfterPrivateMethodIsReported()
    {
        const string testCode = """
                                public class TestClass
                                {
                                    private void Helper()
                                    {
                                    }

                                    protected void {|#0:Run|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, Diagnostics(RH7110MembersMustBeOrderedByAccessibilityAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying an internal member after a protected member of the same kind is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    public async Task InternalMethodAfterProtectedMethodIsReported()
    {
        const string testCode = """
                                public class TestClass
                                {
                                    protected void Helper()
                                    {
                                    }

                                    internal void {|#0:Run|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, Diagnostics(RH7110MembersMustBeOrderedByAccessibilityAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying a protected internal member after a protected member of the same kind is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    public async Task ProtectedInternalMethodAfterProtectedMethodIsReported()
    {
        const string testCode = """
                                public class TestClass
                                {
                                    protected void Helper()
                                    {
                                    }

                                    protected internal void {|#0:Run|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, Diagnostics(RH7110MembersMustBeOrderedByAccessibilityAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying a public field after a private field is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    [Requirement("RH7110-004")]
    public async Task PublicFieldAfterPrivateFieldIsReported()
    {
        const string testCode = """
                                public class TestClass
                                {
                                    private int _value;

                                    public int {|#0:Value|};
                                }
                                """;

        await Verify(testCode, Diagnostics(RH7110MembersMustBeOrderedByAccessibilityAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying a public member after a private member of the same kind within the same region is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-003")]
    [Requirement("SHARED-ORDER-004")]
    public async Task PublicMemberAfterPrivateMemberOfSameKindWithinSameRegionIsReported()
    {
        const string testCode = """
                                public class TestClass
                                {
                                    #region Methods
                                    private void Helper()
                                    {
                                    }

                                    public void {|#0:Run|}()
                                    {
                                    }
                                    #endregion
                                }
                                """;

        await Verify(testCode, Diagnostics(RH7110MembersMustBeOrderedByAccessibilityAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying the specification example: a member is reported when its accessibility comes earlier in the order
    /// than that of the previous member of its group, and both spellings of the compound accessibilities share one
    /// position
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    public async Task MembersAfterAMemberLaterInTheAccessibilityOrderAreReported()
    {
        const string source = """
                              class C
                              {
                                  private int _a;
                                  public int {|RH7110:B|};

                                  protected void M()
                                  {
                                  }

                                  protected private void N()
                                  {
                                  }

                                  internal protected void {|RH7110:O|}()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying that a member is compared with every earlier member of its group: it is also reported when its
    /// accessibility comes earlier in the order than that of an earlier member of its group that is not the previous one,
    /// such as <c>D</c> after <c>_a</c> although <c>B</c> right before it comes earlier in the order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-007")]
    public async Task MembersAreComparedWithTheLatestAccessibilitySeenInTheirGroup()
    {
        const string source = """
                              class C
                              {
                                  private int _a;
                                  public int {|RH7110:B|};
                                  internal int {|RH7110:D|};
                                  internal protected int {|RH7110:E|};

                                  protected void M()
                                  {
                                  }

                                  protected private void N()
                                  {
                                  }

                                  internal protected void {|RH7110:O|}()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying the specification example: only members of the same kind are compared, and the diagnostic is on the
    /// constructor's identifier, the delegate's identifier, and the indexer's <c>this</c> keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-002")]
    [Requirement("RH7110-004")]
    public async Task OnlyMembersOfTheSameKindAreCompared()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  private int _value;
                                  public int Value { get; set; }

                                  private event Action _changed;
                                  public event Action Changed
                                  {
                                      add
                                      {
                                      }

                                      remove
                                      {
                                      }
                                  }

                                  private C()
                                  {
                                  }

                                  public {|RH7110:C|}(int value)
                                  {
                                  }

                                  private delegate void Handler();
                                  public delegate void {|RH7110:Callback|}();

                                  private int this[int index] => index;
                                  public int {|RH7110:this|}[string key] => 0;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying the specification example: an event field is reported on the identifier of its first declarator,
    /// and an indexer on its <c>this</c> keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-004")]
    public async Task EventFieldIsReportedOnItsFirstDeclarator()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  private event Action _changed;
                                  public event Action {|RH7110:Changed|}, Updated;

                                  private int this[int index] => index;
                                  public int {|RH7110:this|}[string key] => 0;
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying the specification example: a member in a nested region is compared within its top-level region, and
    /// a member outside every region is not compared with the members of the region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-003")]
    [Requirement("SHARED-ORDER-004")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task MemberInANestedRegionIsComparedWithinItsTopLevelRegion()
    {
        const string source = """
                              class C
                              {
                                  #region Members

                                  private void A()
                                  {
                                  }

                                  #region Inner

                                  public void {|RH7110:B|}()
                                  {
                                  }

                                  #endregion

                                  #endregion

                                  public void D()
                                  {
                                  }
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifying the specification example: an operator is reported on its operator token and a conversion operator
    /// on its <c>operator</c> keyword. Operators must be public, so the input does not compile and only the location
    /// is checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-004")]
    public async Task OperatorsAreReportedOnTheirOperatorTokens()
    {
        const string source = """
                              class C
                              {
                                  private static C operator +(C a, C b) => a;
                                  public static C operator {|RH7110:-|}(C a, C b) => a;

                                  private static explicit operator long(C c) => 0;
                                  public static implicit {|RH7110:operator|} int(C c) => 0;
                              }
                              """;

        await Verify(source, test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a member outside every region is compared with a member of its kind outside every region, also
    /// when a top-level region lies between them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-004")]
    public async Task MemberOutsideEveryRegionIsComparedWithMembersOutsideEveryRegion()
    {
        const string testCode = """
                                public class C
                                {
                                    private void A()
                                    {
                                    }

                                    #region Api

                                    private void B()
                                    {
                                    }

                                    #endregion

                                    public void {|#0:D|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, Diagnostics(RH7110MembersMustBeOrderedByAccessibilityAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the union example of RH7110-001: a public method after a private method in a union is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    public async Task UnionMemberAfterMemberLaterInTheOrderIsReported()
    {
        const string testCode = """
                                union U(int, string)
                                {
                                    private int A() => 1;

                                    public int {|RH7110:B|}() => 2;
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the example of RH7110-001 that compares a member with every earlier member of its group: a member whose
    /// accessibility comes after the previous member's but before an earlier member's is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    public async Task MemberIsComparedWithEveryEarlierMemberOfItsGroup()
    {
        const string testCode = """
                                class C
                                {
                                    private int _a;
                                    public int {|RH7110:B|};
                                    internal int {|RH7110:D|};
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the members of change doc example 3 in a union: each method and field that follows a member of its
    /// group later in the accessibility order is reported, as in a struct
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    public async Task UnionMembersAreOrderedByAccessibilityAsInAStruct()
    {
        const string testCode = """
                                public union U(int, string)
                                {
                                    private void A()
                                    {
                                    }

                                    public void {|RH7110:B|}()
                                    {
                                    }

                                    public static int S;
                                    public static readonly int RO = 1;
                                    public const int K = 2;
                                    public static void {|RH7110:Z|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying a member without an explicit accessibility modifier counts as private in a class, so a public member
    /// after it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    [Requirement("SHARED-ORDACC-002")]
    public async Task MembersWithoutExplicitAccessibilityCountAsPrivate()
    {
        const string testCode = """
                                public class TestClass
                                {
                                    void Helper()
                                    {
                                    }

                                    public void {|#0:Run|}()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode, Diagnostics(RH7110MembersMustBeOrderedByAccessibilityAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a region that starts in the header of a type does not count, so a public field behind its end is compared with the
    /// field in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task MembersOnBothSidesOfTheEndOfARegionThatStartsInTheHeaderAreCompared()
    {
        const string testData = """
                                class C
                                #region Members
                                {
                                    private int _a;

                                    #endregion

                                    public int {|RH7110:B|};
                                }
                                """;

        await Verify(testData);
    }

    #endregion // Diagnostic cases

    #region Non-diagnostic cases

    /// <summary>
    /// Verifying members ordered from most to least accessible produce no diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-001")]
    public async Task MembersOrderedFromMostToLeastAccessibleProduceNoDiagnostic()
    {
        const string testCode = """
                                public class TestClass
                                {
                                    public void Run()
                                    {
                                    }

                                    internal void Configure()
                                    {
                                    }

                                    protected void Prepare()
                                    {
                                    }

                                    private void Helper()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the static ordering within an accessibility group does not conflict with this rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task StaticBeforeInstanceWithinAccessibilityGroupProducesNoDiagnostic()
    {
        const string testCode = """
                                public class TestClass
                                {
                                    public static void Create()
                                    {
                                    }

                                    public void Run()
                                    {
                                    }

                                    private static void CreateHelper()
                                    {
                                    }

                                    private void Helper()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying members of different kinds are not compared against each other
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-002")]
    public async Task DifferentKindsAreNotComparedAgainstEachOther()
    {
        const string testCode = """
                                public class TestClass
                                {
                                    private int _value;

                                    public void Run()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying accessibility ordering is evaluated within each region independently
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-003")]
    public async Task OrderingIsEvaluatedWithinEachRegionIndependently()
    {
        const string testCode = """
                                public class TestClass
                                {
                                    #region First
                                    private void FirstHelper()
                                    {
                                    }
                                    #endregion

                                    #region Second
                                    public void SecondRun()
                                    {
                                    }
                                    #endregion
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifying the specification example: a member in a region is not compared with a member outside every region
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7110-003")]
    [Requirement("SHARED-ORDER-004")]
    public async Task MemberInARegionIsNotComparedWithAMemberOutsideEveryRegion()
    {
        const string source = """
                              class C
                              {
                                  private void A()
                                  {
                                  }

                                  #region Api

                                  public void B()
                                  {
                                  }

                                  #endregion
                              }
                              """;

        await Verify(source);
    }

    /// <summary>
    /// Verifies the specification example of the region scope: members are compared only within their own top-level
    /// region, so a public field after a private field of another top-level region is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-ORDER-004")]
    public async Task MembersAreComparedOnlyWithinTheirOwnTopLevelRegion()
    {
        const string testCode = """
                                public class C
                                {
                                    #region Instance

                                    private int _a;

                                    public void Run()
                                    {
                                    }

                                    #endregion

                                    #region Shared

                                    public int B;

                                    public static void Create()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a region that starts in an expression body and ends behind the next member is no scope of its own, so both
    /// members lie outside every region and the later public one is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    [Requirement("RH7110-001")]
    public async Task MembersThatARegionStartingInAMemberCrossesAreCompared()
    {
        const string testData = """
                                class B
                                {
                                    public virtual void N()
                                    {
                                    }
                                }

                                class C : B
                                {
                                    int M() =>
                                        #region B
                                        1;

                                    public override void {|RH7110:N|}()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the <c>#endregion</c> of a region that starts in a body and ends directly behind the member does not close the
    /// region around it, so the members in front of it and behind it are compared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    [Requirement("SHARED-TYPEREGION-007")]
    [Requirement("RH7110-001")]
    public async Task RegionThatEndsDirectlyBehindItsMemberDoesNotCloseTheRegionAroundIt()
    {
        const string testData = """
                                class C
                                {
                                    #region Members

                                    private void M()
                                    {
                                        #region Work
                                    }
                                    #endregion

                                    public void {|RH7110:O|}()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region that starts in the header of a type and ends behind the type does not enclose the regions of the
    /// type, so the members of two of them are not compared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task MembersOfTwoRegionsInsideARegionThatStartsInTheHeaderAreNotCompared()
    {
        const string testData = """
                                class C
                                #region Body
                                {
                                    #region First

                                    private void M()
                                    {
                                    }

                                    #endregion

                                    #region Second

                                    public void N()
                                    {
                                    }

                                    #endregion
                                }
                                #endregion
                                """;

        await Verify(testData);
    }

    #endregion // Non-diagnostic cases
}