using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// A <c>param:</c> or <c>typevar:</c> attribute list attached to a node that is neither a parameter, a type parameter, nor a
/// parenthesized lambda is laid out like every other list of its declaration: it starts its own line and the declaration starts
/// its own line behind it (FMT-BREAK-027), a list with several attributes is split and two lists of one target are not merged
/// (FMT-STRUCT-028, FMT-STRUCT-029), and in an accessor list over several lines an accessor's such lists are split and not
/// merged, while on the declaration's line they stay there and are merged (FMT-BREAK-032); a comment or directive in the gap
/// behind such a list keeps its line break (FMT-BREAK-001)
/// </summary>
[TestClass]
public class ParamAndTypevarListOnOtherOwnerPlacementTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the FMT-BREAK-027 example of <c>param:</c> and <c>typevar:</c> lists on a type, a delegate, an enum member, a
    /// method, a local function, a finalizer, and a setter in an accessor list over several lines: each starts its own line,
    /// also next to a list of another target, the declaration starts its own line behind it, and a blank line behind such a
    /// list stays; a parameter's list and a setter's list in an accessor list on the declaration's line stay on their line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void SpecificationExampleParamAndTypevarListsOnDeclarationsStartTheirOwnLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;
                             class R : Attribute;

                             [typevar: A] class D<T>;

                             [param: A] delegate void E(int x);

                             enum G
                             {
                                 [param: A] X
                             }

                             class C
                             {
                                 private int _v;

                                 [param: A] [return: R] void M([param: B]
                                     int a)
                                 {
                                     [param: A] void L()
                                     {
                                     }
                                 }

                                 [param: A] [B] void U()
                                 {
                                 }

                                 [param: A]

                                 void V()
                                 {
                                 }

                                 [B] [param: A] ~C()
                                 {
                                 }

                                 int P { get; [param: A] set; }

                                 int Q
                                 {
                                     get => _v;
                                     [param: A] set => _v = value;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class R : Attribute;

                                [typevar: A]
                                class D<T>;

                                [param: A]
                                delegate void E(int x);

                                enum G
                                {
                                    [param: A]
                                    X
                                }

                                class C
                                {
                                    private int _v;

                                    [param: A]
                                    [return: R]
                                    void M([param: B] int a)
                                    {
                                        [param: A]
                                        void L()
                                        {
                                        }
                                    }

                                    [param: A]
                                    [B]
                                    void U()
                                    {
                                    }

                                    [param: A]

                                    void V()
                                    {
                                    }

                                    [B]
                                    [param: A]
                                    ~C()
                                    {
                                    }

                                    int P { get; [param: A] set; }

                                    int Q
                                    {
                                        get => _v;
                                        [param: A]
                                        set => _v = value;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-032 example for <c>param:</c> lists: in an accessor list over several lines a setter's
    /// <c>param:</c> lists are split and not merged, and on the declaration's line they are merged and not split
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-032")]
    public void SpecificationExampleTheSpecifierDoesNotChangeTheShapeOfAnAccessorsLists()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;
                             class F : Attribute;

                             class C
                             {
                                 private int _v;

                                 int P { get; [param: A] [param: B] set; }

                                 int R { get; [param: A, B] set; }

                                 int S
                                 {
                                     get => _v;
                                     [param: A] [param: B, F] set => _v = value;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class F : Attribute;

                                class C
                                {
                                    private int _v;

                                    int P { get; [param: A, B] set; }

                                    int R { get; [param: A, B] set; }

                                    int S
                                    {
                                        get => _v;
                                        [param: A]
                                        [param: B]
                                        [param: F]
                                        set => _v = value;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-028 example of <c>param:</c> and <c>typevar:</c> lists on a method: each is split like every
    /// other list of the method, also where a line break stands between its attributes, while the list of the method's
    /// parameter is not split
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-028")]
    public void SpecificationExampleParamAndTypevarListsOnAMethodAreSplit()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;
                             class F : Attribute;

                             class C
                             {
                                 [param: A, B] [typevar: F, A] void M<T>([param: A, B] int a) { }

                                 [param: A,
                                     B] void N() { }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class F : Attribute;

                                class C
                                {
                                    [param: A]
                                    [param: B]
                                    [typevar: F]
                                    [typevar: A]
                                    void M<T>([param: A, B] int a)
                                    {
                                    }

                                    [param: A]
                                    [param: B]
                                    void N()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-029 example of <c>param:</c> and <c>typevar:</c> lists on a method: they are not merged, while
    /// the <c>param:</c> lists of the method's parameter are
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-029")]
    public void SpecificationExampleParamAndTypevarListsOnAMethodAreNotMerged()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;
                             class F : Attribute;

                             class C
                             {
                                 [param: A] [param: B] [typevar: F] [typevar: A] void O<T>([param: A] [param: B] int a) { }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class F : Attribute;

                                class C
                                {
                                    [param: A]
                                    [param: B]
                                    [typevar: F]
                                    [typevar: A]
                                    void O<T>([param: A, B] int a)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <c>param:</c> and <c>typevar:</c> lists on a struct, an interface and its method, a record, a record
    /// struct, an enum, a class with a primary constructor, and a generic delegate start their own line and are split and not
    /// merged, while the lists of a record struct's, a primary constructor's, a delegate's, and an extension block's parameter
    /// stay on the parameter's line and are merged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-STRUCT-028")]
    [Requirement("FMT-STRUCT-029")]
    public void ParamAndTypevarListsOnTypesStartTheirOwnLineAndAreSplit()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;

                             [param: A] struct S1;

                             [typevar: A, B] interface I1<T>
                             {
                                 [param: A] void M();
                             }

                             [param: A, B] record R1(int X);

                             [param: A] [param: B] record struct RS<T>([param: A] [param: B] int Y);

                             [param: A] enum E1
                             {
                                 X
                             }

                             [param: A] class P1([param: A] int z);

                             [typevar: A] [typevar: B] delegate void D1<T>([param: A] T x);

                             static class Ext
                             {
                                 extension([param: A] [param: B] int i)
                                 {
                                     [param: A] public int Twice() => i * 2;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                [param: A]
                                struct S1;

                                [typevar: A]
                                [typevar: B]
                                interface I1<T>
                                {
                                    [param: A]
                                    void M();
                                }

                                [param: A]
                                [param: B]
                                record R1(int X);

                                [param: A]
                                [param: B]
                                record struct RS<T>([param: A, B] int Y);

                                [param: A]
                                enum E1
                                {
                                    X
                                }

                                [param: A]
                                class P1([param: A] int z);

                                [typevar: A]
                                [typevar: B]
                                delegate void D1<T>([param: A] T x);

                                static class Ext
                                {
                                    extension([param: A, B] int i)
                                    {
                                        [param: A]
                                        public int Twice()
                                        {
                                            return i * 2;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <c>param:</c> lists on a constructor, a field, a conversion operator, an operator, an event field, a
    /// method with a tuple return type, an indexer, and a property start their own line and are split and not merged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-STRUCT-028")]
    [Requirement("FMT-STRUCT-029")]
    public void ParamListsOnMembersStartTheirOwnLineAndAreSplit()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 private int _v;

                                 [param: A, B] public C()
                                 {
                                 }

                                 [param: A] private int _f;

                                 [param: A] public static implicit operator int(C c) => 0;

                                 [param: A] [param: B] public static C operator +(C a, C b) => a;

                                 [param: A] event Action E1;

                                 [param: A] (int, int) T() => (1, 2);

                                 [param: A] int this[int i] => i;

                                 [param: A] int P => _v;
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    private int _v;

                                    [param: A]
                                    [param: B]
                                    public C()
                                    {
                                    }

                                    [param: A]
                                    private int _f;

                                    [param: A]
                                    public static implicit operator int(C c)
                                    {
                                        return 0;
                                    }

                                    [param: A]
                                    [param: B]
                                    public static C operator +(C a, C b)
                                    {
                                        return a;
                                    }

                                    [param: A]
                                    event Action E1;

                                    [param: A]
                                    (int, int) T()
                                    {
                                        return (1, 2);
                                    }

                                    [param: A]
                                    int this[int i] => i;

                                    [param: A]
                                    int P => _v;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>param:</c> lists of an event and of its <c>add</c> and <c>remove</c> accessors, of a getter and an
    /// <c>init</c> accessor with expression bodies, and of an indexer setter with a block body, in accessor lists the phase lays
    /// out over several lines, start their own line and are split and not merged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-032")]
    public void ParamListsOfAnEventAndOfAccessorsOverSeveralLinesStartTheirOwnLineAndAreSplit()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 private int _v;

                                 [param: A] event Action E2 { [param: A] [param: B] add { } [param: A] remove { } }

                                 int Q { [param: A] get => _v; [param: A, B] init => _v = value; }

                                 int this[long i] { get => 1; [param: A] [B] set { } }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    private int _v;

                                    [param: A]
                                    event Action E2
                                    {
                                        [param: A]
                                        [param: B]
                                        add
                                        {
                                        }
                                        [param: A]
                                        remove
                                        {
                                        }
                                    }

                                    int Q
                                    {
                                        [param: A]
                                        get => _v;
                                        [param: A]
                                        [param: B]
                                        init => _v = value;
                                    }

                                    int this[long i]
                                    {
                                        get => 1;
                                        [param: A]
                                        [B]
                                        set
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>param:</c> list of a static local function, the <c>typevar:</c> lists of a local function inside a
    /// lambda's block, and the <c>param:</c> lists of a top-level local function start their own line and are not merged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-STRUCT-029")]
    public void ParamAndTypevarListsOfLocalFunctionsStartTheirOwnLine()
    {
        // Arrange
        const string input = """
                             using System;

                             [param: A] [B] static void T()
                             {
                             }

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 void M()
                                 {
                                     [param: A] static void L()
                                     {
                                     }

                                     Action f = () =>
                                     {
                                         [typevar: A] [typevar: B] void K<T>()
                                         {
                                         }
                                     };
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                [param: A]
                                [B]
                                static void T()
                                {
                                }

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    void M()
                                    {
                                        [param: A]
                                        static void L()
                                        {
                                        }

                                        Action f = () =>
                                                   {
                                                       [typevar: A]
                                                       [typevar: B]
                                                       void K<T>()
                                                       {
                                                       }
                                                   };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the line break between two attributes of a setter's <c>param:</c> list: the declaration is laid out over several
    /// lines and the list is split, each created list on its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-032")]
    public void LineBreakBetweenTwoAttributesOfASettersParamListLaysTheListOutAndSplitsIt()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 int P1 { get; [param: A,
                                     B] set; }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    int P1
                                    {
                                        get;
                                        [param: A]
                                        [param: B]
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the accessor layout: in accessor lists that stay on the declaration's line, a <c>param:</c>
    /// list keeps its line after the line break inside its brackets is joined, two <c>param:</c> lists are merged in front of an
    /// initializer, and a getter's <c>param:</c> list and a setter's <c>param:</c> list in front of a list of another target
    /// stay on that line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-032")]
    public void ParamListsOfAccessorsOnTheDeclarationsLineStayOnThatLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 int P2 { get; [param:
                                     A] set; }

                                 int P3 { get; [param: A] [param: B] set; } = 1;

                                 int P4 { [param: A] get; set; }

                                 int P5 { get; [param: A] [B] set; }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    int P2 { get; [param: A] set; }

                                    int P3 { get; [param: A, B] set; } = 1;

                                    int P4 { [param: A] get; set; }

                                    int P5 { get; [param: A] [B] set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line behind a setter's <c>param:</c> list in an accessor list over several lines stays, as behind
    /// every list of a declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void BlankLineBehindASettersParamListStays()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 private int _v;

                                 int P
                                 {
                                     get => _v;
                                     [param: A]

                                     set
                                     {
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list spanning several lines through its attribute's argument list starts its own line,
    /// judged from the line of its closing bracket, and the method starts its own line behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void ParamListSpanningSeveralLinesThroughAnArgumentStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A(int a, int b)
                                 {
                                 }
                             }

                             class C
                             {
                                 [param: A(1,
                                     2)] void M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A(int a, int b)
                                    {
                                    }
                                }

                                class C
                                {
                                    [param: A(1,
                                              2)]
                                    void M()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment behind a <c>param:</c> list on the list's line keeps its place, and the method, another
    /// <c>param:</c> list, or a setter behind the comment starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void BlockCommentBehindAParamListOnItsLineStaysAndTheTokenBehindStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 private int _v;

                                 [param: A] /* c1 */ void M1()
                                 {
                                 }

                                 [param: A] /* c7 */ [param: B] void M7()
                                 {
                                 }

                                 int P9
                                 {
                                     get => _v;
                                     [param: A] /* c9 */ set => _v = value;
                                 }

                                 int W { get; [param: A] /* c10 */ set; }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    private int _v;

                                    [param: A] /* c1 */
                                    void M1()
                                    {
                                    }

                                    [param: A] /* c7 */
                                    [param: B]
                                    void M7()
                                    {
                                    }

                                    int P9
                                    {
                                        get => _v;
                                        [param: A] /* c9 */
                                        set => _v = value;
                                    }

                                    int W
                                    {
                                        get;
                                        [param: A] /* c10 */
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind a <c>param:</c> list, and a block comment on the list's own line, keep the
    /// line break behind the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    public void CommentBehindAParamListKeepsTheLineBreak()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 [param: A] // c2
                                 void M2()
                                 {
                                 }

                                 [param: A] /* c */
                                 void M()
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a block comment in front of the method's first token, on the method's line, keeps the line break behind a
    /// <c>param:</c> list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    public void BlockCommentInFrontOfTheMethodKeepsTheLineBreakBehindAParamList()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 [param: A]
                                 /* c */ void M()
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a block comment and a block documentation comment on a line of their own behind a <c>param:</c> list
    /// keep the line break behind the list, and each comment gets the blank line in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BLANK-011")]
    public void BlockCommentsOnTheirOwnLineBehindAParamListKeepTheLineBreak()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 [param: A]
                                 /* block */
                                 void Block()
                                 {
                                 }

                                 [param: A]
                                 /** block doc */
                                 void BlockDoc()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    [param: A]

                                    /* block */
                                    void Block()
                                    {
                                    }

                                    [param: A]

                                    /** block doc */
                                    void BlockDoc()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an <c>#if false</c> block with disabled text, a <c>#pragma</c> directive, and an <c>#if</c> block around a
    /// second <c>param:</c> list behind a <c>param:</c> list keep the line breaks around them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    public void DirectivesBehindAParamListKeepTheLineBreak()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class B : Attribute;

                             class C
                             {
                                 [param: A]
                             #if false
                                 disabled
                             #endif
                                 void Disabled()
                                 {
                                 }

                                 [param: A]
                             #pragma warning disable CS0168
                                 void Pragma()
                                 {
                                 }

                                 [param: A]
                             #if DEBUG
                                 [param: B]
                             #endif
                                 void M8()
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a documentation comment in front of two <c>param:</c> lists on the method's line stays in front of the
    /// first list, while the lists start their own lines and are not merged, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-STRUCT-029")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentInFrontOfTwoParamListsStaysInFrontOfTheFirst(DocumentationMode documentationMode)
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 /// <summary>
                                 /// Doc.
                                 /// </summary>
                                 [param: A] [param: B] void M5()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    [param: A]
                                    [param: B]
                                    void M5()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that a documentation comment between a <c>param:</c> list and the method's first modifier keeps the line break
    /// behind the list and still documents the method, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BLANK-011")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentBehindAParamListKeepsTheLineBreak(DocumentationMode documentationMode)
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 [param: A]
                                 /// <summary>
                                 /// Doc.
                                 /// </summary>
                                 public void Doc()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    [param: A]

                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    public void Doc()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that a documentation comment between a list of another target and a <c>param:</c> list, and one between two
    /// <c>param:</c> lists, keep their line break and stay in front of the list behind them, and the method starts its own line
    /// behind the last <c>param:</c> list, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-027")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentBetweenTwoListsKeepsItsLineBreak(DocumentationMode documentationMode)
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 [B]
                                 /// <summary>
                                 /// Doc.
                                 /// </summary>
                                 [param: A]
                                 public void DocBetween()
                                 {
                                 }

                                 [param: A]
                                 /// <summary>
                                 /// Doc.
                                 /// </summary>
                                 [param: B] void DocTwo()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class B : Attribute;

                                class C
                                {
                                    [B]

                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    [param: A]
                                    public void DocBetween()
                                    {
                                    }

                                    [param: A]

                                    /// <summary>
                                    /// Doc.
                                    /// </summary>
                                    [param: B]
                                    void DocTwo()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that a block documentation comment behind a <c>param:</c> list on the list's line, parsed as documentation, is
    /// moved in front of the method with a blank line in front of it, and the list keeps its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void BlockDocumentationCommentBehindAParamListOnItsLineMovesInFrontOfTheMethod()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 [param: A] /** c3 */ void M3()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    [param: A]

                                    /** c3 */ void M3()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(DocumentationMode.Parse));
    }

    /// <summary>
    /// Verifies that a block documentation comment behind a <c>param:</c> list on the list's line, not parsed as documentation,
    /// stays behind the list like a block comment, and the method starts its own line behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void BlockDocumentationCommentNotParsedAsDocumentationStaysBehindAParamList()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 [param: A] /** c3 */ void M3()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    [param: A] /** c3 */
                                    void M3()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(DocumentationMode.None));
    }

    #endregion // Methods
}