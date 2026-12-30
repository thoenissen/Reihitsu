using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for the region names that the grouping rules prescribe, which
/// <see cref="RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer"/> does not report
/// </summary>
[TestClass]
public class RH7302RegionsShouldStartWithAUpperCaseLetterPrescribedNameTests : AnalyzerTestsBase<RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: a region named after the base type of an override and one named after the
    /// interface of an implementation are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-006")]
    public async Task RegionsNamedAfterTheBaseTypeAndTheInterfaceOfTheirMembersAreNotReported()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                interface iFoo
                                {
                                    void N();
                                }

                                class C : myBase, iFoo
                                {
                                    #region myBase

                                    public override void M()
                                    {
                                    }

                                    #endregion // myBase

                                    #region iFoo

                                    public void N()
                                    {
                                    }

                                    #endregion // iFoo
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a region named after an interface that no member of the type implements a
    /// member of is reported, and so is an ordinary lower-case name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-006")]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task RegionNamedAfterAnInterfaceNoMemberComesFromIsReported()
    {
        const string testData = """
                                interface iFoo
                                {
                                }

                                class C : iFoo
                                {
                                    {|RH7302:#region iFoo|}

                                    int _a;

                                    #endregion // iFoo

                                    {|RH7302:#region fields|}

                                    int _b;

                                    #endregion // fields
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: the override in one part of a partial type prescribes the name in every
    /// part, in a method body, and in an excluded branch, but not for a longer description, in a nested enum, or in a
    /// type that overrides nothing
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task NameDecidesWhateverTheRegionHoldsAndWhereverItLies()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                partial class C : myBase
                                {
                                    public override void M()
                                    {
                                        #region myBase
                                        System.Console.WriteLine();
                                        #endregion
                                    }

                                    {|RH7302:#region myBase members|}

                                    int _a;

                                    #endregion

                                    enum E
                                    {
                                        {|RH7302:#region myBase|}
                                        A
                                        #endregion
                                    }
                                }

                                partial class C
                                {
                                    #region myBase

                                    int _b;

                                    #endregion

                                #if false
                                    #region myBase

                                    int _c;

                                    #endregion
                                #endif
                                }

                                class D : myBase
                                {
                                    {|RH7302:#region myBase|}

                                    int _a;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: an override that a generated part of the partial type declares prescribes
    /// the name in the part the user wrote
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task OverrideInAGeneratedPartOfTheTypePrescribesTheName()
    {
        const string testData = """
                                partial class C
                                {
                                    #region myBase

                                    int _a;

                                    #endregion
                                }
                                """;

        const string overridePart = """
                                    // <auto-generated/>
                                    class myBase
                                    {
                                        public virtual void M()
                                        {
                                        }
                                    }

                                    partial class C : myBase
                                    {
                                        public override void M()
                                        {
                                        }
                                    }
                                    """;

        await Verify(testData, test => test.TestState.Sources.Add(("/0/C.g.cs", overridePart)));
    }

    /// <summary>
    /// Verifies that an override that another file of the partial type declares prescribes the name in the part the
    /// user wrote
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task OverrideInAHandwrittenPartOfTheTypePrescribesTheName()
    {
        const string testData = """
                                partial class C
                                {
                                    #region myBase

                                    int _a;

                                    #endregion
                                }
                                """;

        const string overridePart = """
                                    class myBase
                                    {
                                        public virtual void M()
                                        {
                                        }
                                    }

                                    partial class C : myBase
                                    {
                                        public override void M()
                                        {
                                        }
                                    }
                                    """;

        await Verify(testData, test => test.TestState.Sources.Add(("/0/Test1.cs", overridePart)));
    }

    /// <summary>
    /// Verifies the specification example: the property of a positional record parameter, the synthesized members of a
    /// derived record, and an operator prescribe no name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task MembersNoGroupingRuleChecksDoNotPrescribeTheName()
    {
        const string testData = """
                                interface iFoo
                                {
                                    int P { get; }
                                }

                                record R(int P) : iFoo
                                {
                                    {|RH7302:#region iFoo|}

                                    public int A { get; set; }

                                    #endregion
                                }

                                record myBase
                                {
                                    public int Q { get; set; }
                                }

                                record D : myBase
                                {
                                    {|RH7302:#region myBase|}

                                    public int A { get; set; }

                                    #endregion
                                }

                                interface iAdd<T>
                                    where T : iAdd<T>
                                {
                                    static abstract T operator +(T a, T b);
                                }

                                class C : iAdd<C>
                                {
                                    {|RH7302:#region iAdd|}

                                    public static C operator +(C a, C b)
                                    {
                                        return a;
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the property of a positional record parameter that overrides an abstract property of the base
    /// record prescribes no name, while the same property declared in the body does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task PositionalRecordPropertyThatOverridesDoesNotPrescribeTheName()
    {
        const string testData = """
                                abstract record myBase
                                {
                                    public abstract int P { get; init; }
                                }

                                record C(int P) : myBase
                                {
                                    {|RH7302:#region myBase|}

                                    int _a;

                                    #endregion
                                }

                                record D : myBase
                                {
                                    public override int P { get; init; }

                                    #region myBase

                                    int _a;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an override of every kind the grouping rules check prescribes the name of the base type
    /// </summary>
    /// <param name="baseMember">Abstract member of the base type</param>
    /// <param name="member">Override in the derived type</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("public abstract void M();", "public override void M() { }")]
    [DataRow("public abstract int P { get; set; }", "public override int P { get; set; }")]
    [DataRow("public abstract int this[int index] { get; }", "public override int this[int index] => index;")]
    [DataRow("public abstract event System.EventHandler E;", "public override event System.EventHandler E { add { } remove { } }")]
    [DataRow("public abstract event System.EventHandler E;", "public override event System.EventHandler E;")]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task EveryKindOfOverridePrescribesTheNameOfTheBaseType(string baseMember, string member)
    {
        var testData = $$"""
                         abstract class myBase
                         {
                             {{baseMember}}
                         }

                         class C : myBase
                         {
                             {{member}}

                             #region myBase

                             int _a;

                             #endregion
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an implicit and an explicit implementation of every kind the grouping rules check prescribes the
    /// name of the interface, also as the second declarator of a field-like event and for a static member
    /// </summary>
    /// <param name="interfaceMember">Member of the interface</param>
    /// <param name="member">Implementation in the type</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("void N();", "public void N() { }")]
    [DataRow("void N();", "void iFoo.N() { }")]
    [DataRow("int P { get; }", "public int P { get; }")]
    [DataRow("int P { get; }", "int iFoo.P => 1;")]
    [DataRow("int this[int index] { get; }", "public int this[int index] => index;")]
    [DataRow("int this[int index] { get; }", "int iFoo.this[int index] => index;")]
    [DataRow("event System.EventHandler E;", "event System.EventHandler iFoo.E { add { } remove { } }")]
    [DataRow("event System.EventHandler E;", "public event System.EventHandler D, E;")]
    [DataRow("static abstract void N();", "public static void N() { }")]
    [DataRow("static abstract void N();", "static void iFoo.N() { }")]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task EveryKindOfImplementationPrescribesTheNameOfTheInterface(string interfaceMember, string member)
    {
        var testData = $$"""
                         interface iFoo
                         {
                             {{interfaceMember}}
                         }

                         class C : iFoo
                         {
                             {{member}}

                             #region iFoo

                             int _a;

                             #endregion
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an implementation prescribes the name in every kind of type the grouping rules check
    /// </summary>
    /// <param name="typeHeader">Keywords, name, and parameter list of the type</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C")]
    [DataRow("struct C")]
    [DataRow("record C")]
    [DataRow("record C(int P)")]
    [DataRow("record struct C")]
    [DataRow("union C(int, string)")]
    [DataRow("class C(int value)")]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task ImplementationInEveryKindOfTypePrescribesTheName(string typeHeader)
    {
        var testData = $$"""
                         interface iFoo
                         {
                             void N();
                         }

                         {{typeHeader}} : iFoo
                         {
                             #region iFoo

                             public void N()
                             {
                             }

                             #endregion
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an explicit implementation in an interface prescribes no name, because the grouping rules do not
    /// check the members of an interface
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task InterfaceDoesNotPrescribeANameWithItsOwnMembers()
    {
        const string testData = """
                                interface iFoo
                                {
                                    void N();
                                }

                                interface J : iFoo
                                {
                                    {|RH7302:#region iFoo|}

                                    void iFoo.N()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an override of an override prescribes the name of the type that introduced the member and not the
    /// name of the type in between
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task OnlyTheTypeThatIntroducedTheMemberIsPrescribed()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class midBase : myBase
                                {
                                    public override void M()
                                    {
                                    }
                                }

                                class C : midBase
                                {
                                    public override void M()
                                    {
                                    }

                                    #region myBase

                                    int _a;

                                    #endregion

                                    {|RH7302:#region midBase|}

                                    int _b;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a member that implements members of two interfaces prescribes both names, and that an override
    /// that also implements an interface member prescribes the name of the base type only
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task EveryInterfaceAMemberImplementsIsPrescribed()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                interface iFoo
                                {
                                    void N();
                                }

                                interface iBar
                                {
                                    void N();
                                }

                                interface iBaz
                                {
                                    void M();
                                }

                                class C : myBase, iFoo, iBar, iBaz
                                {
                                    public override void M()
                                    {
                                    }

                                    public void N()
                                    {
                                    }

                                    #region iFoo

                                    int _a;

                                    #endregion

                                    #region iBar

                                    int _b;

                                    #endregion

                                    #region myBase

                                    int _c;

                                    #endregion

                                    {|RH7302:#region iBaz|}

                                    int _d;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a generic type and a type spelled with a verbatim identifier prescribe their simple name, and that
    /// a description with another casing is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task NameIsPrescribedAsTheSimpleNameInItsExactCasing()
    {
        const string testData = """
                                class myBase<T>
                                {
                                    public virtual void M(T value)
                                    {
                                    }
                                }

                                interface @event
                                {
                                    void N();
                                }

                                class C : myBase<int>, @event
                                {
                                    public override void M(int value)
                                    {
                                    }

                                    public void N()
                                    {
                                    }

                                    #region myBase

                                    int _a;

                                    #endregion

                                    #region event

                                    int _b;

                                    #endregion

                                    {|RH7302:#region mybase|}

                                    int _c;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an override in a branch the build excludes prescribes no name for a region the build compiles
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task OverrideInAnExcludedBranchDoesNotPrescribeTheNameInCompiledCode()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : myBase
                                {
                                #if FEATURE
                                    public override void M()
                                    {
                                    }
                                #endif

                                    {|RH7302:#region myBase|}

                                    int _a;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region in front of a nested type and a region in front of the closing brace belong to the type
    /// whose braces enclose them, and a region in front of the closing brace of a nested enum to the enum
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task RegionsBetweenMembersBelongToTheTypeAroundThem()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : myBase
                                {
                                    public override void M()
                                    {
                                    }

                                    #region myBase

                                    class Nested
                                    {
                                    }

                                    #endregion

                                    enum E
                                    {
                                        A
                                        {|RH7302:#region myBase|}
                                        #endregion
                                    }

                                    #region myBase
                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region in front of the first token of the type, also in front of its attribute list, and a region
    /// behind the last token of the type, a closing brace or a semicolon, does not belong to the type and is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionsInFrontOfAndBehindTheTypeAreReported()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                {|RH7302:#region myBase|}
                                [System.Serializable]
                                class C : myBase
                                {
                                    public override void M()
                                    {
                                    }
                                }
                                #endregion

                                {|RH7302:#region myBase|}
                                #endregion
                                partial class D : myBase
                                {
                                    public override void M()
                                    {
                                    }
                                };
                                {|RH7302:#region myBase|}
                                #endregion

                                partial class D;
                                {|RH7302:#region myBase|}
                                #endregion
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region belongs to the type wherever it opens between the first token of the declaration and the
    /// opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionsInTheHeaderOfTheTypeBelongToTheType()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                [System.Serializable]
                                #region myBase
                                #endregion
                                sealed
                                #region myBase
                                #endregion
                                class C<T>(
                                    #region myBase
                                    int value
                                    #endregion
                                    )
                                    #region myBase
                                    #endregion
                                    :
                                    #region myBase
                                    #endregion
                                    myBase
                                    #region myBase
                                    #endregion
                                    where T : class
                                    #region myBase
                                {
                                    int _a = value;

                                    public override void M()
                                    {
                                    }

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a region in front of the type is reported, a region in its header belongs to the
    /// type, and a region in the header of a nested type belongs to the nested type, whose members ask for no such name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionInAHeaderIsJudgedByTheTypeOfThatHeader()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                {|RH7302:#region myBase|}

                                class C
                                    #region myBase
                                    : myBase
                                    #endregion
                                {
                                    public override void M()
                                    {
                                    }

                                    class N
                                        {|RH7302:#region myBase|}
                                    {
                                        int _a;

                                        #endregion
                                    }

                                    enum E
                                        {|RH7302:#region myBase|}
                                        #endregion
                                    {
                                        A
                                    }
                                }

                                #endregion
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region between the closing brace or the header of a type and the semicolon that ends its declaration
    /// belongs to the type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task RegionInFrontOfTheTrailingSemicolonBelongsToTheType()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                partial class C : myBase
                                {
                                    public override void M()
                                    {
                                    }
                                }
                                #region myBase
                                #endregion
                                ;

                                partial class C
                                #region myBase
                                #endregion
                                ;
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that regions inside an accessor, a lambda, and a local function belong to the type around them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task RegionsInsideElementBodiesBelongToTheTypeAroundThem()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : myBase
                                {
                                    int P
                                    {
                                        get
                                        {
                                            #region myBase
                                            return 1;
                                            #endregion
                                        }
                                    }

                                    public override void M()
                                    {
                                        System.Action action = () =>
                                        {
                                            #region myBase
                                            System.Console.WriteLine();
                                            #endregion
                                        };

                                        void Local()
                                        {
                                            #region myBase
                                            action();
                                            #endregion
                                        }

                                        Local();
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the members of a type prescribe no name in a class or an interface nested in it, and that the
    /// members of a nested class prescribe none in the type around it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task NestedTypeIsJudgedByItsOwnMembers()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                interface iFoo
                                {
                                    void N();
                                }

                                class C : myBase
                                {
                                    public override void M()
                                    {
                                    }

                                    class Nested : iFoo
                                    {
                                        public void N()
                                        {
                                        }

                                        {|RH7302:#region myBase|}

                                        int _a;

                                        #endregion

                                        #region iFoo

                                        int _b;

                                        #endregion
                                    }

                                    interface INested
                                    {
                                        {|RH7302:#region myBase|}

                                        void O();

                                        #endregion
                                    }

                                    {|RH7302:#region iFoo|}

                                    int _c;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region in a nested type that the build excludes as a whole belongs to the compiled type around
    /// it, and that a region in an excluded type outside every type is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task RegionInAnExcludedTypeBelongsToTheCompiledTypeAroundIt()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : myBase
                                {
                                    public override void M()
                                    {
                                    }

                                #if false
                                    class Nested
                                    {
                                        #region myBase

                                        int _a;

                                        #endregion
                                    }
                                #endif
                                }

                                #if false
                                class D : myBase
                                {
                                    {|RH7302:#region myBase|}

                                    public override void M()
                                    {
                                    }

                                    #endregion
                                }
                                #endif
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that whitespace in front of the keyword and around the description does not keep the name from being
    /// prescribed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    public async Task PrescribedNameBehindWhitespaceIsNotReported()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : myBase
                                {
                                    public override void M()
                                    {
                                    }

                                    # region myBase

                                    int _a;

                                    #endregion

                                    #region   myBase··

                                    int _b;

                                    #endregion
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies the specification example: in a branch the build excludes, a region named after a direct or inherited
    /// base type or interface is not reported, whatever it holds, while any other lower-case name is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-008")]
    [Requirement("RH7302-006")]
    public async Task ExcludedRegionNamedAfterAnyBaseTypeOrInterfaceIsNotReported()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class B : myBase
                                {
                                }

                                interface iFoo
                                {
                                }

                                class C : B, iFoo
                                {
                                #if FEATURE
                                    #region myBase

                                    public override void M()
                                    {
                                    }

                                    #endregion

                                    #region iFoo

                                    int _a;

                                    #endregion

                                    {|RH7302:#region fields|}

                                    int _b;

                                    #endregion
                                #endif
                                }

                                interface J : iFoo
                                {
                                #if FEATURE
                                    #region iFoo

                                    void N();

                                    #endregion
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the other side of the specification example: in the build that compiles the branch, only the region
    /// whose name an override asks for is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task SameRegionsAreJudgedByTheMembersWhenTheBranchIsCompiled()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class B : myBase
                                {
                                }

                                interface iFoo
                                {
                                }

                                class C : B, iFoo
                                {
                                #if FEATURE
                                    #region myBase

                                    public override void M()
                                    {
                                    }

                                    #endregion

                                    {|RH7302:#region iFoo|}

                                    int _a;

                                    #endregion

                                    {|RH7302:#region fields|}

                                    int _b;

                                    #endregion
                                #endif
                                }

                                interface J : iFoo
                                {
                                #if FEATURE
                                    {|RH7302:#region iFoo|}

                                    void N();

                                    #endregion
                                #endif
                                }
                                """;

        await VerifyWithPreprocessorSymbols(testData, "FEATURE");
    }

    /// <summary>
    /// Verifies the specification example: in code the build compiles, the name of an interface alone does not
    /// prescribe the name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task CompiledRegionNamedAfterAnInterfaceNoMemberComesFromIsReported()
    {
        const string testData = """
                                interface iFoo
                                {
                                }

                                class C : iFoo
                                {
                                #if !FEATURE
                                    {|RH7302:#region iFoo|}

                                    int _a;

                                    #endregion
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the boundary in an excluded branch: an interface inherited through another interface counts, while a
    /// longer description, another casing, and a region in an enum or in a nested type without that base type are
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task ExcludedRegionWithAnotherNameOrInAnotherTypeIsReported()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                interface iFoo
                                {
                                }

                                interface IBar : iFoo
                                {
                                }

                                class C : myBase, IBar
                                {
                                #if FEATURE
                                    #region iFoo
                                    #endregion

                                    {|RH7302:#region myBase members|}
                                    #endregion

                                    {|RH7302:#region mybase|}
                                    #endregion
                                #endif

                                    enum E
                                    {
                                #if FEATURE
                                        {|RH7302:#region myBase|}
                                        #endregion
                                #endif
                                        A
                                    }

                                    class Nested
                                    {
                                #if FEATURE
                                        {|RH7302:#region myBase|}
                                        #endregion
                                #endif
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a base list the build excludes adds no base type: a region in an excluded branch that is named
    /// after the type only that base list names is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task ExcludedRegionNamedAfterABaseTypeOfAnExcludedBaseListIsReported()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class E
                                #if FEATURE
                                    : myBase
                                #endif
                                {
                                #if FEATURE
                                    {|RH7302:#region myBase|}

                                    public override void M()
                                    {
                                    }

                                    #endregion
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the specification example: a compiled region that encloses an excluded branch and is named after a base
    /// type or an interface is not reported, while another name, and a region whose excluded override lies outside it, are
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7302-006")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task CompiledRegionAroundAnExcludedBranchNamedAfterABaseTypeOrInterfaceIsNotReported()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                interface iFoo
                                {
                                }

                                class C : myBase, iFoo
                                {
                                    #region myBase

                                #if FEATURE
                                    public override void M()
                                    {
                                    }
                                #endif

                                    #endregion

                                    #region iFoo

                                    int _a;

                                #if FEATURE
                                    int _b;
                                #endif

                                    #endregion

                                    {|RH7302:#region fields|}

                                #if FEATURE
                                    int _c;
                                #endif

                                    #endregion
                                }

                                class D : myBase
                                {
                                #if FEATURE
                                    public override void M()
                                    {
                                    }
                                #endif

                                    {|RH7302:#region myBase|}

                                    int _a;

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the other side of the specification example: in the build that compiles the branches, no region encloses an
    /// excluded one, so the members decide
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-007")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task CompiledRegionAroundACompiledBranchIsJudgedByTheMembers()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                interface iFoo
                                {
                                }

                                class C : myBase, iFoo
                                {
                                    #region myBase

                                #if FEATURE
                                    public override void M()
                                    {
                                    }
                                #endif

                                    #endregion

                                    {|RH7302:#region iFoo|}

                                    int _a;

                                #if FEATURE
                                    int _b;
                                #endif

                                    #endregion

                                    {|RH7302:#region fields|}

                                #if FEATURE
                                    int _c;
                                #endif

                                    #endregion
                                }

                                class D : myBase
                                {
                                #if FEATURE
                                    public override void M()
                                    {
                                    }
                                #endif

                                    #region myBase

                                    int _a;

                                    #endregion
                                }
                                """;

        await VerifyWithPreprocessorSymbols(testData, "FEATURE");
    }

    /// <summary>
    /// Verifies that a compiled region named after an interface is not reported when it encloses an excluded branch, whichever
    /// branch that is, also when it is empty
    /// </summary>
    /// <param name="content">Content of the region</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#if FEATURE\n#endif", DisplayName = "Empty branch")]
    [DataRow("#if FEATURE\nint _a;\n#else\nint _b;\n#endif", DisplayName = "Excluded if with a compiled else")]
    [DataRow("#if !FEATURE\nint _a;\n#else\nint _b;\n#endif", DisplayName = "Excluded else")]
    [DataRow("#if !FEATURE\nint _a;\n#else\n#endif", DisplayName = "Empty excluded else")]
    [DataRow("#if !FEATURE\nint _a;\n#elif FEATURE\nint _b;\n#endif", DisplayName = "Excluded elif")]
    [DataRow("#if !FEATURE\nint _a;\n#elif !OTHER\nint _b;\n#endif", DisplayName = "Excluded elif whose condition is true")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task KindOfTheEnclosedExcludedBranchDoesNotMatter(string content)
    {
        await VerifyRegionThatEnclosesAnExcludedBranchIsNotReported(content);
    }

    /// <summary>
    /// Verifies that a compiled region named after an interface is not reported when it encloses an excluded branch, wherever in the
    /// region it lies
    /// </summary>
    /// <param name="content">Content of the region</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#if !FEATURE\n#if FEATURE\n#endif\n#endif", DisplayName = "Branch nested in a compiled branch")]
    [DataRow("void N()\n{\n#if FEATURE\nreturn;\n#endif\n}", DisplayName = "Branch in the body of a member")]
    [DataRow("class Nested\n{\n#if FEATURE\nint _a;\n#endif\n}", DisplayName = "Branch in a nested type")]
    [DataRow("#region Inner\n#if FEATURE\n#endif\n#endregion", DisplayName = "Branch in a nested region")]
    [DataRow("#region Inner\n#endregion\n#if FEATURE\n#endif", DisplayName = "Branch behind a nested region")]
    [DataRow("#if FEATURE\n#region Inner\n#endregion\n#endif", DisplayName = "Branch that holds a region")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task PlaceOfTheEnclosedExcludedBranchDoesNotMatter(string content)
    {
        await VerifyRegionThatEnclosesAnExcludedBranchIsNotReported(content);
    }

    /// <summary>
    /// Verifies that a compiled region named after an interface is reported when no branch inside it is excluded: it holds
    /// none, only a compiled one, or a directive that opens no branch
    /// </summary>
    /// <param name="content">Content of the region</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("int _a;", DisplayName = "No directive")]
    [DataRow("#if !FEATURE\nint _a;\n#endif", DisplayName = "Compiled if")]
    [DataRow("#pragma warning disable\nint _a;", DisplayName = "Pragma")]
    [DataRow("#region Inner\nint _a;\n#endregion", DisplayName = "Nested region")]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task CompiledRegionWithoutAnExcludedBranchInsideIsReported(string content)
    {
        var testData = $$"""
                         interface iFoo
                         {
                         }

                         class C : iFoo
                         {
                             {|RH7302:#region iFoo|}
                         {{content}}
                             #endregion
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that an excluded branch outside the two directives of the region does not count: right in front of the
    /// region, right behind it, in the region around it, or as the other branch of the directive around it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task ExcludedBranchNextToOrAroundTheRegionDoesNotCount()
    {
        const string testData = """
                                interface iFoo
                                {
                                }

                                class C : iFoo
                                {
                                #if FEATURE
                                #endif
                                    {|RH7302:#region iFoo|}
                                    #endregion
                                #if FEATURE
                                #endif

                                    int _a;

                                    #region Outer
                                    {|RH7302:#region iFoo|}
                                    #endregion
                                #if FEATURE
                                #endif
                                    #endregion

                                    int _b;

                                #if FEATURE
                                    int _c;
                                #else
                                    {|RH7302:#region iFoo|}
                                    #endregion
                                #endif

                                    int _d;

                                #if !FEATURE
                                    {|RH7302:#region iFoo|}
                                    #endregion
                                #else
                                    int _e;
                                #endif
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that around an excluded branch the names of inherited base types and interfaces count, in a class and in an
    /// interface, and for a region in the body of a member as well as for one in the header of the type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-008")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task InheritedTypesCountForARegionAroundAnExcludedBranchWhereverItLies()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                interface iFoo
                                {
                                }

                                interface IBar : iFoo
                                {
                                }

                                class B : myBase
                                {
                                }

                                class C : B, IBar
                                #region iFoo
                                {
                                #if FEATURE
                                    int _a;
                                #endif

                                    #endregion

                                    void N()
                                    {
                                        #region myBase
                                #if FEATURE
                                        M();
                                #endif
                                        #endregion
                                    }
                                }

                                interface J : IBar
                                {
                                    #region iFoo

                                #if FEATURE
                                    void N();
                                #endif

                                    #endregion
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the boundary around an excluded branch: a longer description, another casing, a region in a nested type or
    /// an enum without that base type, a type whose base list is excluded, and a region outside every type are reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-008")]
    public async Task RegionAroundAnExcludedBranchWithAnotherNameOrInAnotherTypeIsReported()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                {|RH7302:#region myBase|}

                                class C : myBase
                                {
                                    {|RH7302:#region myBase members|}
                                #if FEATURE
                                #endif
                                    #endregion

                                    {|RH7302:#region mybase|}
                                #if FEATURE
                                #endif
                                    #endregion

                                    enum E
                                    {
                                        {|RH7302:#region myBase|}
                                #if FEATURE
                                #endif
                                        #endregion
                                        A
                                    }

                                    class Nested
                                    {
                                        {|RH7302:#region myBase|}
                                #if FEATURE
                                #endif
                                        #endregion
                                    }
                                }

                                class D
                                #if FEATURE
                                    : myBase
                                #endif
                                {
                                    {|RH7302:#region myBase|}
                                #if FEATURE
                                #endif
                                    #endregion
                                }

                                #endregion
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a region in an excluded branch in the header of a type belongs to that type, so the name of its base
    /// type is enough, while in the header of a nested type without that base type it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-REGGROUP-008")]
    [Requirement("SHARED-TYPEREGION-006")]
    public async Task ExcludedRegionInTheHeaderOfATypeBelongsToThatType()
    {
        const string testData = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C
                                #if FEATURE
                                    #region myBase
                                    #endregion
                                #endif
                                    : myBase
                                {
                                    class N
                                #if FEATURE
                                        {|RH7302:#region myBase|}
                                        #endregion
                                #endif
                                    {
                                    }
                                }
                                """;

        await Verify(testData);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that a compiled region with the given content that is named after an interface is not reported
    /// </summary>
    /// <param name="content">Content of the region</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyRegionThatEnclosesAnExcludedBranchIsNotReported(string content)
    {
        var testData = $$"""
                         interface iFoo
                         {
                         }

                         class C : iFoo
                         {
                             #region iFoo
                         {{content}}
                             #endregion
                         }
                         """;

        await Verify(testData);
    }

    #endregion // Methods
}