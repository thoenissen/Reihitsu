using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// A <c>param:</c> or <c>typevar:</c> attribute list on an owner other than a parameter, a type parameter, or a parenthesized
/// lambda stays on the line of the token behind it, while behind a list of another target the next token starts its own line
/// (FMT-BREAK-027); a comment or directive in the gap behind such a list keeps its line break (FMT-BREAK-001)
/// </summary>
[TestClass]
public class ParamAndTypevarListOnOtherOwnerPlacementTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// Input of <see cref="SpecificationExampleParamAndTypevarListsStayOnTheLineOfTheTokenBehindThem"/>
    /// </summary>
    private const string SpecificationExampleInput = """
                                                     using System;

                                                     class A : Attribute;
                                                     class B : Attribute;
                                                     class F : Attribute;

                                                     [typevar: A]
                                                     class G<T>;

                                                     [param: A]
                                                     delegate void D(int x);

                                                     enum E
                                                     {
                                                         [param: A]
                                                         X,
                                                     }

                                                     class C
                                                     {
                                                         private int _v;

                                                         [param: A]
                                                         public void M()
                                                         {
                                                             [param: A]
                                                             void L()
                                                             {
                                                             }
                                                         }

                                                         [param: A]
                                                         ~C()
                                                         {
                                                         }

                                                         [param: A] [typevar: B]
                                                         void N<T>()
                                                         {
                                                         }

                                                         [B] [param: A] void O()
                                                         {
                                                         }

                                                         [param: A] // c
                                                         void P()
                                                         {
                                                         }

                                                         [param: A] [B] void S()
                                                         {
                                                         }

                                                         [param: A]
                                                         [B]
                                                         void U()
                                                         {
                                                         }

                                                         int Q
                                                         {
                                                             get => _v;
                                                             [param: A]
                                                             set => _v = value;
                                                         }

                                                         int R
                                                         {
                                                             get;
                                                             [param: A]
                                                             set;
                                                         }

                                                         int T
                                                         {
                                                             get => _v;
                                                             [param: A] [B, F]
                                                             set => _v = value;
                                                         }
                                                     }
                                                     """;

    /// <summary>
    /// Expected output of <see cref="SpecificationExampleParamAndTypevarListsStayOnTheLineOfTheTokenBehindThem"/>
    /// </summary>
    private const string SpecificationExampleExpected = """
                                                        using System;

                                                        class A : Attribute;
                                                        class B : Attribute;
                                                        class F : Attribute;

                                                        [typevar: A] class G<T>;

                                                        [param: A] delegate void D(int x);

                                                        enum E
                                                        {
                                                            [param: A] X
                                                        }

                                                        class C
                                                        {
                                                            private int _v;

                                                            [param: A] public void M()
                                                            {
                                                                [param: A] void L()
                                                                {
                                                                }
                                                            }

                                                            [param: A] ~C()
                                                            {
                                                            }

                                                            [param: A] [typevar: B] void N<T>()
                                                            {
                                                            }

                                                            [B]
                                                            [param: A] void O()
                                                            {
                                                            }

                                                            [param: A] // c
                                                            void P()
                                                            {
                                                            }

                                                            [param: A] [B]
                                                            void S()
                                                            {
                                                            }

                                                            [param: A] [B]
                                                            void U()
                                                            {
                                                            }

                                                            int Q
                                                            {
                                                                get => _v;
                                                                [param: A] set => _v = value;
                                                            }

                                                            int R
                                                            {
                                                                get;
                                                                [param: A] set;
                                                            }

                                                            int T
                                                            {
                                                                get => _v;
                                                                [param: A] [B]
                                                                [F]
                                                                set => _v = value;
                                                            }
                                                        }
                                                        """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the FMT-BREAK-027 example of <c>param:</c> and <c>typevar:</c> lists on other owners: each such list stays on
    /// the line of the token behind it, the owner's first token, another such list, or a list of another target, and behind a
    /// list of another target the next token starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void SpecificationExampleParamAndTypevarListsStayOnTheLineOfTheTokenBehindThem()
    {
        // Act & Assert
        AssertRuleResult(SpecificationExampleInput, SpecificationExampleExpected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-027 example of a line break between two attributes of a <c>param:</c> or <c>typevar:</c> list on
    /// another owner: the line break is kept, as in a parameter's list, the list stays on the line of the token behind it, and
    /// a merge of two <c>param:</c> lists keeps no line break between their attributes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-068")]
    public void SpecificationExampleLineBreakBetweenTwoAttributesOfAParamOrTypevarListIsKept()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;
                             class F : Attribute;

                             [typevar: A,
                                 B]
                             class G<T>;

                             class C
                             {
                                 private int _v;

                                 [param: A,
                                     B]
                                 void M()
                                 {
                                 }

                                 [param: A,
                                     B] [param: F]
                                 void N()
                                 {
                                 }

                                 int P
                                 {
                                     get => _v;
                                     [param: A,
                                         B]
                                     set => _v = value;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;
                                class F : Attribute;

                                [typevar: A,
                                          B] class G<T>;

                                class C
                                {
                                    private int _v;

                                    [param: A,
                                            B] void M()
                                    {
                                    }

                                    [param: A, B, F] void N()
                                    {
                                    }

                                    int P
                                    {
                                        get => _v;
                                        [param: A,
                                                B] set => _v = value;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list written above a record, a struct, an interface, and an interface method stays on the
    /// line of the owner's first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void ParamListAboveARecordAStructAnInterfaceAndAnInterfaceMethodStaysOnTheOwnersLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             [param: A]
                             record R1(int X);

                             [param: A]
                             struct S1;

                             [param: A]
                             interface I1
                             {
                                 [param: A]
                                 void M();
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                [param: A] record R1(int X);

                                [param: A] struct S1;

                                [param: A] interface I1
                                {
                                    [param: A] void M();
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list written above a constructor, a field, a conversion operator, an operator, an event
    /// field, a method with a tuple or a <c>ref</c> return type, an indexer, and a property stays on the line of the owner's
    /// first token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void ParamListAboveOtherMembersStaysOnTheMembersLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 private int _v;

                                 [param: A]
                                 public C()
                                 {
                                 }

                                 [param: A]
                                 private int _f;

                                 [param: A]
                                 public static implicit operator int(C c) => 0;

                                 [param: A]
                                 public static C operator +(C a, C b) => a;

                                 [param: A]
                                 event Action E1;

                                 [param: A]
                                 (int, int) T() => (1, 2);

                                 [param: A]
                                 ref int RefM() => ref _v;

                                 [param: A]
                                 int this[int i] => i;

                                 [param: A]
                                 int P => _v;
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    private int _v;

                                    [param: A] public C()
                                    {
                                    }

                                    [param: A] private int _f;

                                    [param: A] public static implicit operator int(C c)
                                    {
                                        return 0;
                                    }

                                    [param: A] public static C operator +(C a, C b)
                                    {
                                        return a;
                                    }

                                    [param: A] event Action E1;

                                    [param: A] (int, int) T()
                                    {
                                        return (1, 2);
                                    }

                                    [param: A] ref int RefM()
                                    {
                                        return ref _v;
                                    }

                                    [param: A] int this[int i] => i;

                                    [param: A] int P => _v;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list written above an event and above its <c>add</c> and <c>remove</c> accessors with
    /// block bodies stays on the line of the event and of each accessor
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void ParamListAboveAnEventAndItsAccessorsWithBlockBodiesStaysOnTheirLines()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 [param: A]
                                 event Action E2
                                 {
                                     [param: A]
                                     add
                                     {
                                     }
                                     [param: A]
                                     remove
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    [param: A] event Action E2
                                    {
                                        [param: A] add
                                        {
                                        }
                                        [param: A] remove
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list written above a static local function inside a method stays on the local function's
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void ParamListAboveAStaticLocalFunctionStaysOnItsLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 void M()
                                 {
                                     [param: A]
                                     static void L()
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    void M()
                                    {
                                        [param: A] static void L()
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list written above a top-level local function stays on the local function's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void ParamListAboveATopLevelLocalFunctionStaysOnItsLine()
    {
        // Arrange
        const string input = """
                             using System;

                             [param: A]
                             static void L()
                             {
                             }

                             class A : Attribute;
                             """;
        const string expected = """
                                using System;

                                [param: A] static void L()
                                {
                                }

                                class A : Attribute;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the line breaks behind a <c>param:</c> list and behind the <c>typevar:</c> list below it are both
    /// removed, so both lists stay on the method's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void ParamListAboveATypevarListOnItsOwnLineJoinsBothOntoTheMethodsLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 [param: A]
                                 [typevar: B]
                                 void N<T>()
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
                                    [param: A] [typevar: B] void N<T>()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>typevar:</c> list written above a generic method stays on the method's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void TypevarListAboveAGenericMethodStaysOnItsLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 [typevar: A]
                                 void V<T>()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    [typevar: A] void V<T>()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that in an accessor list over several lines a setter's <c>param:</c> list followed by a <c>return:</c> list on
    /// its own line takes that list onto its line, and the setter starts its own line behind the <c>return:</c> list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void ParamListOfASetterAboveAReturnListTakesThatListOntoItsLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;
                             class B : Attribute;

                             class C
                             {
                                 private int _v;

                                 int S
                                 {
                                     get => _v;
                                     [param: A]
                                     [return: B]
                                     set => _v = value;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;
                                class B : Attribute;

                                class C
                                {
                                    private int _v;

                                    int S
                                    {
                                        get => _v;
                                        [param: A] [return: B]
                                        set => _v = value;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line behind a <c>param:</c> list is removed with the line break, so the method stays on the list's
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void BlankLineBehindAParamListIsRemovedWithTheLineBreak()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 [param: A]

                                 void M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    [param: A] void M()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment behind a <c>param:</c> list on the list's line keeps the line break behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    public void BlockCommentBehindAParamListOnItsLineKeepsTheLineBreak()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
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
    /// Verifies that an <c>#if false</c> block with disabled text and a <c>#pragma</c> directive behind a <c>param:</c> list
    /// keep the line break behind the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    public void DirectivesBehindAParamListKeepTheLineBreak()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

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
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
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
    /// Verifies that a documentation comment between a list of another target and a <c>param:</c> list keeps its line break,
    /// while the line break behind the <c>param:</c> list is removed, in every documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-BREAK-027")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public void DocumentationCommentBetweenAListOfAnotherTargetAndAParamListKeepsItsLineBreak(DocumentationMode documentationMode)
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
                                    [param: A] public void DocBetween()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that a <c>param:</c> list spanning several lines through its attribute's argument list stays on the line of
    /// the method, judged from the line of its closing bracket
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-027")]
    public void ParamListSpanningSeveralLinesThroughAnArgumentStaysOnTheMethodsLine()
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
                                     2)]
                                 void M()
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
                                              2)] void M()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}