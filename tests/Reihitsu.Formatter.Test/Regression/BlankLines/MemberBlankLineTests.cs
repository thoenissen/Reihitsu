using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the blank line between two members of a member list — of the compilation unit, a namespace,
/// a type, or an extension block — which goes above the comments and attribute lists in front of the second member and
/// behind a comment that trails the first
/// </summary>
[TestClass]
public class MemberBlankLineTests : FormatterTestsBase
{
    #region Methods

    #region Spec examples

    /// <summary>
    /// Verifies the spec example: the members of a type, a nested type, a delegate, and the types of a namespace are
    /// separated by a blank line, while the members of the enum stay as they are
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void MembersOfTypesAndTypesOfNamespaceAreSeparated()
    {
        // Arrange
        const string input = """
                             namespace N
                             {
                                 class A
                                 {
                                     int _a;
                                     public int P { get; }
                                     void M()
                                     {
                                     }
                                     class Nested
                                     {
                                     }
                                     delegate void D();
                                 }
                                 class B
                                 {
                                 }
                                 enum E
                                 {
                                     X,
                                     Y
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class A
                                    {
                                        int _a;

                                        public int P { get; }

                                        void M()
                                        {
                                        }

                                        class Nested;

                                        delegate void D();
                                    }

                                    class B;

                                    enum E
                                    {
                                        X,
                                        Y
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: the blank line goes behind a comment that trails the first member, above a comment on its
    /// own line, and above a comment glued to the second member, and an existing blank line is kept, not doubled
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    [Requirement("FMT-BLANK-018")]
    public void BlankLineGoesBehindTrailingCommentAndAboveLeadingComments()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 } // m
                                 void N()
                                 {
                                 }
                                 // about O
                                 void O()
                                 {
                                 }
                                 /* p */ void P()
                                 {
                                 }

                                 void Q()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    } // m

                                    void N()
                                    {
                                    }

                                    // about O
                                    void O()
                                    {
                                    }

                                    /* p */ void P()
                                    {
                                    }

                                    void Q()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: the members of an interface, an extension block, a static class, and a record struct are
    /// separated by a blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void MembersOfInterfaceExtensionBlockStaticClassAndRecordStructAreSeparated()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 void M();
                                 void N();
                             }
                             static class E
                             {
                                 extension(int i)
                                 {
                                     public int A => i;
                                     public int B => i;
                                 }
                                 public static int C => 1;
                             }
                             record struct R(int X)
                             {
                                 public int Y => X;
                                 public int Z => X;
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    void M();

                                    void N();
                                }

                                static class E
                                {
                                    extension(int i)
                                    {
                                        public int A => i;

                                        public int B => i;
                                    }

                                    public static int C => 1;
                                }

                                record struct R(int X)
                                {
                                    public int Y => X;

                                    public int Z => X;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a nested namespace is separated from the type in front of it, and two namespaces of the
    /// file are separated
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void NamespacesAreSeparatedLikeTypes()
    {
        // Arrange
        const string input = """
                             namespace A
                             {
                                 class C
                                 {
                                 }
                                 namespace B
                                 {
                                     class D
                                     {
                                     }
                                 }
                             }
                             namespace E
                             {
                                 class F
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                namespace A
                                {
                                    class C;

                                    namespace B
                                    {
                                        class D;
                                    }
                                }

                                namespace E
                                {
                                    class F;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: the type declaration behind the last top-level statement is separated from it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void TypeBehindTopLevelStatementsIsSeparated()
    {
        // Arrange
        const string input = """
                             using System;

                             Console.WriteLine(new P(1));
                             record P(int X);
                             """;
        const string expected = """
                                using System;

                                Console.WriteLine(new P(1));

                                record P(int X);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Spec examples

    #region Member kinds and lists

    /// <summary>
    /// Verifies that every kind of member — a field, an event with accessors, a property, an indexer, a constructor, a
    /// finalizer, a method, an operator, a conversion operator, a nested type, a delegate, and a field-like event — is
    /// separated from the member in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void EveryMemberKindIsSeparatedFromTheNext()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 private int _a;
                                 public event EventHandler E
                                 {
                                     add
                                     {
                                     }
                                     remove
                                     {
                                     }
                                 }
                                 public int P { get; set; }
                                 public int this[int i] => i;
                                 public C()
                                 {
                                 }
                                 ~C()
                                 {
                                 }
                                 public void M()
                                 {
                                 }
                                 public static C operator +(C a, C b) => a;
                                 public static implicit operator int(C c) => 0;
                                 class Nested
                                 {
                                 }
                                 delegate void D();
                                 public event EventHandler F;
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    private int _a;

                                    public event EventHandler E
                                    {
                                        add
                                        {
                                        }
                                        remove
                                        {
                                        }
                                    }

                                    public int P { get; set; }

                                    public int this[int i] => i;

                                    public C()
                                    {
                                    }

                                    ~C()
                                    {
                                    }

                                    public void M()
                                    {
                                    }

                                    public static C operator +(C a, C b)
                                    {
                                        return a;
                                    }

                                    public static implicit operator int(C c)
                                    {
                                        return 0;
                                    }

                                    class Nested;

                                    delegate void D();

                                    public event EventHandler F;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the members of a struct and of a record class are separated, and that the two types are separated from
    /// each other
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void MembersOfStructAndRecordAreSeparated()
    {
        // Arrange
        const string input = """
                             struct S
                             {
                                 int _a;
                                 void M()
                                 {
                                 }
                             }
                             record R(int X)
                             {
                                 public int Y => X;
                                 public int Z => X;
                             }
                             """;
        const string expected = """
                                struct S
                                {
                                    int _a;

                                    void M()
                                    {
                                    }
                                }

                                record R(int X)
                                {
                                    public int Y => X;

                                    public int Z => X;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the members of a union are separated by a blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void MembersOfUnionAreSeparated()
    {
        // Arrange
        const string input = """
                             union U(int, string)
                             {
                                 public int X => 1;
                                 public int Y => 2;
                             }
                             """;
        const string expected = """
                                union U(int, string)
                                {
                                    public int X => 1;

                                    public int Y => 2;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the types and the delegate of a file-scoped namespace are separated from each other
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void TypesAndDelegateOfFileScopedNamespaceAreSeparated()
    {
        // Arrange
        const string input = """
                             namespace N;

                             class A
                             {
                             }
                             class B
                             {
                             }
                             delegate void D();
                             """;
        const string expected = """
                                namespace N;

                                class A;

                                class B;

                                delegate void D();
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a namespace declaration behind the last top-level statement is separated from it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void NamespaceBehindTopLevelStatementsIsSeparated()
    {
        // Arrange
        const string input = """
                             using System;

                             Console.WriteLine(1);
                             namespace N
                             {
                                 class C
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                Console.WriteLine(1);

                                namespace N
                                {
                                    class C;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the top-level exception: two top-level statements are decided by the statement rules, and
    /// the member rule inserts no blank line between them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void TwoTopLevelStatementsGetNoBlankLineFromTheMemberRule()
    {
        // Arrange
        const string input = """
                             using System;

                             Console.WriteLine(1);
                             Console.WriteLine(2);
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the non-goal: the accessors of an accessor list are not members of a member list, and no blank line is
    /// inserted between them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void AccessorsOfAnAccessorListAreNotSeparated()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private int _a;

                                 public int P
                                 {
                                     get
                                     {
                                         M();

                                         return _a;
                                     }
                                     set
                                     {
                                         M();
                                         _a = value;
                                     }
                                 }

                                 void M()
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that two members written on one line start their own lines and are separated by a blank line in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    [Requirement("FMT-BREAK-007")]
    public void MembersOnOneLineAreBrokenAndSeparated()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M() { } void N() { }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                    void N()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Member kinds and lists

    #region Trivia in the gap

    /// <summary>
    /// Verifies that the blank line in front of a member goes above its single-line and its delimited documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void BlankLineGoesAboveDocumentationComments()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                                 /// <summary>
                                 /// N
                                 /// </summary>
                                 void N()
                                 {
                                 }
                                 /** <summary>O</summary> */
                                 void O()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    }

                                    /// <summary>
                                    /// N
                                    /// </summary>
                                    void N()
                                    {
                                    }

                                    /** <summary>O</summary> */
                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank line in front of a member goes above its attribute list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void BlankLineGoesAboveAttributeList()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 void M()
                                 {
                                 }
                                 [Obsolete]
                                 void N()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                    }

                                    [Obsolete]
                                    void N()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited comment that trails the first member stays on its line, and the blank line goes behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void BlankLineGoesBehindTrailingDelimitedComment()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 } /* m */
                                 void N()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                    } /* m */

                                    void N()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member behind a delimited comment that spans lines and ends on the member's line continues that
    /// line, so no blank line is inserted and the gap stays as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void MemberBehindMultiLineDelimitedCommentKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 } /* a
                                 b */ void N()
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a field behind a delimited comment that spans lines and ends on the field's line continues that line,
    /// and the gap stays as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void FieldBehindMultiLineDelimitedCommentKeepsItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int _x; /* c
                                 d */ int _y;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    #endregion // Trivia in the gap

    #region Change examples

    /// <summary>
    /// Verifies the maintainer's decided example: code written without trivia gets a blank line behind the using block,
    /// behind the head of the file-scoped namespace, between the field group and the property, between the property and the
    /// method, between the two switch sections, and between the two types, while the two fields stay together
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-024")]
    [Requirement("FMT-BLANK-025")]
    public void DecidedExampleIsSeparatedAtEveryHeaderMemberAndSwitchSectionGap()
    {
        // Arrange
        const string input = """
                             using System;namespace N;class C{private int _a;private int _b;public int P{get;}void M(int x){switch(x){case 1:{M(2);break;}default:{M(3);break;}}}}class D{}
                             """;
        const string expected = """
                                using System;

                                namespace N;

                                class C
                                {
                                    private int _a;
                                    private int _b;

                                    public int P { get; }

                                    void M(int x)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                {
                                                    M(2);

                                                    break;
                                                }

                                            default:
                                                {
                                                    M(3);

                                                    break;
                                                }
                                        }
                                    }
                                }

                                class D;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change example: the members, the delegate, and the types of a namespace are separated, behind a
    /// trailing comment, above a comment on its own line, and above a glued comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    public void ChangeExampleMembersTypesAndCommentsAreSeparated()
    {
        // Arrange
        const string input = """
                             namespace N
                             {
                                 class A
                                 {
                                     void M()
                                     {
                                     } // m
                                     void N()
                                     {
                                     }
                                     // about O
                                     void O()
                                     {
                                     }
                                     /* p */ void P()
                                     {
                                     }
                                     delegate void D();
                                 }
                                 class B
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class A
                                    {
                                        void M()
                                        {
                                        } // m

                                        void N()
                                        {
                                        }

                                        // about O
                                        void O()
                                        {
                                        }

                                        /* p */ void P()
                                        {
                                        }

                                        delegate void D();
                                    }

                                    class B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change example: constants, static fields, and instance fields are separated; blank lines between
    /// undocumented fields of one group are removed, also between fields that span several lines or carry attribute lists;
    /// and a field behind a comment gets the blank line above the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void ChangeExampleFieldsAreGroupedAndCommentedFieldsAreSeparated()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 private const int A = 1;
                                 private const int B = 2;
                                 private static int s_a;
                                 private int _a;

                                 private int _b; // b

                                 private int _c;
                                 /// <summary>D</summary>
                                 private int _d;

                                 private int _e;
                                 // f
                                 private int _f;

                                 private int _g;
                                 /* h */ private int _h;
                                 private int[] _i = new[]
                                                    {
                                                        1,
                                                        2
                                                    };

                                 [System.NonSerialized]
                                 private int _j;
                                 public int P { get; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    private const int A = 1;
                                    private const int B = 2;

                                    private static int s_a;

                                    private int _a;
                                    private int _b; // b
                                    private int _c;

                                    /// <summary>
                                    /// D
                                    /// </summary>
                                    private int _d;

                                    private int _e;

                                    // f
                                    private int _f;

                                    private int _g;

                                    /* h */ private int _h;
                                    private int[] _i = new[]
                                                       {
                                                           1,
                                                           2
                                                       };
                                    [System.NonSerialized]
                                    private int _j;

                                    public int P { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change example: field-like events with the same static modifier stay together and are separated from
    /// the fields and from the static events
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-022")]
    [Requirement("FMT-BLANK-021")]
    public void ChangeExampleFieldLikeEventsWithTheSameStaticModifierStayTogether()
    {
        // Arrange
        const string input = """
                             using System;

                             class C
                             {
                                 private int _a;
                                 public event EventHandler E1;
                                 public event EventHandler E2;

                                 public static event EventHandler S1;
                                 private int _b;
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    private int _a;

                                    public event EventHandler E1;
                                    public event EventHandler E2;

                                    public static event EventHandler S1;

                                    private int _b;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change example: a top-level statement is separated from the using block in front of it and from the
    /// type declaration behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-021")]
    [Requirement("FMT-BLANK-023")]
    public void ChangeExampleTopLevelStatementIsSeparatedFromUsingBlockAndType()
    {
        // Arrange
        const string input = """
                             using System;
                             Console.WriteLine(new P(1));
                             record P(int X);
                             """;
        const string expected = """
                                using System;

                                Console.WriteLine(new P(1));

                                record P(int X);
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Change examples

    #endregion // Methods
}