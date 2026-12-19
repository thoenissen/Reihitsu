using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// An attribute list that holds a comment, a directive, or disabled text between its brackets is placed like every other list of
/// its owner, in both directions (FMT-BREAK-069): a declaration starts its own line behind it, and the token behind a list of a
/// parameter, a type parameter, or a lambda is joined onto the line of its <c>]</c>; only the gap behind the <c>]</c> changes,
/// and the trivia between the brackets stays between the same two tokens
/// </summary>
[TestClass]
public class AttributeListInteriorTriviaPlacementTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the first FMT-BREAK-069 example: an accessor's, a method's, and a directive-holding list start their own line,
    /// and a parameter's and a lambda's list are joined onto the line of what follows them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    [Requirement("FMT-BREAK-027")]
    public void SpecificationExampleListsWithACommentOrDirectiveBetweenTheirBracketsArePlacedLikeEveryOtherList()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 public int Value { [A /* c */] get; set; }

                                 [A /* c */] void M()
                                 {
                                 }

                                 void N([A /* c */]
                                     int a, int b)
                                 {
                                     Func<int, int> f = [A /* c */]
                                         (int x) => x;
                                 }

                                 [A
                             #if DEBUG
                                 , Obsolete
                             #endif
                                 ] void O()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                class C
                                {
                                    public int Value
                                    {
                                        [A /* c */]
                                        get;
                                        set;
                                    }

                                    [A /* c */]
                                    void M()
                                    {
                                    }

                                    void N([A /* c */] int a, int b)
                                    {
                                        Func<int, int> f = [A /* c */] (int x) => x;
                                    }

                                    [A
                                #if DEBUG
                                    , Obsolete
                                #endif
                                     ]
                                    void O()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the second FMT-BREAK-069 example: a list whose line comment keeps its <c>]</c> on a later line is placed by the
    /// line of that <c>]</c>, on a method and on a parameter; a comment in an attribute's argument list and a list the split
    /// leaves whole do not change the placement; and a comment in front of the <c>[</c> or behind the <c>]</c> keeps the
    /// placement it gets without this requirement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public void SpecificationExampleALineCommentAnArgumentCommentAnUnsplitListAndTheBoundary()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute
                             {
                                 public A(int x = 0)
                                 {
                                 }
                             }

                             class B : Attribute;

                             class C
                             {
                                 [A // c
                                 ] void M()
                                 {
                                 }

                                 [A(1 /* c */)] void N()
                                 {
                                 }

                                 [A /* c */, B] void O()
                                 {
                                 }

                                 void P([A // c
                                     ]
                                     int a)
                                 {
                                 }

                                 /* c */ [A] void Q()
                                 {
                                 }

                                 [A] /* c */ void R()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute
                                {
                                    public A(int x = 0)
                                    {
                                    }
                                }

                                class B : Attribute;

                                class C
                                {
                                    [A // c
                                     ]
                                    void M()
                                    {
                                    }

                                    [A(1 /* c */)]
                                    void N()
                                    {
                                    }

                                    [A /* c */, B]
                                    void O()
                                    {
                                    }

                                    void P([A // c
                                            ] int a)
                                    {
                                    }

                                    /* c */ [A]
                                    void Q()
                                    {
                                    }

                                    [A] /* c */
                                    void R()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the third FMT-BREAK-069 example: a file attribute list behind a file attribute list with a comment between its
    /// brackets starts its own line, for <c>assembly:</c> and <c>module:</c> lists alike
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    [Requirement("FMT-BREAK-064")]
    public void SpecificationExampleAFileAttributeListBehindAListWithACommentBetweenItsBracketsStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             using System;

                             [assembly: A /* c */] [assembly: B]
                             [module: A /* c */] [module: B]

                             [AttributeUsage(AttributeTargets.All)]
                             class A : Attribute;

                             [AttributeUsage(AttributeTargets.All)]
                             class B : Attribute;
                             """;
        const string expected = """
                                using System;

                                [assembly: A /* c */]
                                [assembly: B]
                                [module: A /* c */]
                                [module: B]

                                [AttributeUsage(AttributeTargets.All)]
                                class A : Attribute;

                                [AttributeUsage(AttributeTargets.All)]
                                class B : Attribute;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-069 case of a comment behind the target's colon: the declaration starts its own line behind the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public void ACommentBehindTheTargetsColonDoesNotChangeThePlacement()
    {
        // Arrange
        const string input = """
                             class A : System.Attribute;

                             class C
                             {
                                 [return: /* c */ A] int M()
                                 {
                                     return 0;
                                 }
                             }
                             """;
        const string expected = """
                                class A : System.Attribute;

                                class C
                                {
                                    [return: /* c */ A]
                                    int M()
                                    {
                                        return 0;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-069 case of an accessor list on the declaration's line: a comment between an accessor's brackets lays
    /// the accessor list out over several lines, and the accessor's list then starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    [Requirement("FMT-BREAK-024")]
    public void AnAccessorsListWithACommentBetweenItsBracketsStartsItsOwnLineInTheAccessorListItLaysOut()
    {
        // Arrange
        const string input = """
                             class A : System.Attribute;

                             class C
                             {
                                 int P { get; [A /* c */] set; }
                             }
                             """;
        const string expected = """
                                class A : System.Attribute;

                                class C
                                {
                                    int P
                                    {
                                        get;
                                        [A /* c */]
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-BREAK-069 case of a field: a comment between the brackets of a field's list refuses the input, which is
    /// returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    [Requirement("FMT-UNSUP-004")]
    public void AFieldWithACommentBetweenItsListsBracketsIsRefused()
    {
        // Arrange
        const string input = """
                             class A : System.Attribute;

                             class C
                             {
                                 [A /* c */] int _a;
                             }
                             """;

        // Act & Assert
        AssertUnsupported(input, "/* c */");
    }

    /// <summary>
    /// Verifies that a comment between the brackets of an event field's list refuses the input, as for a field
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    [Requirement("FMT-UNSUP-004")]
    public void AnEventFieldWithACommentBetweenItsListsBracketsIsRefused()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             class C
                             {
                                 [A /* c */] event Action E;
                             }
                             """;

        // Act & Assert
        AssertUnsupported(input, "/* c */");
    }

    /// <summary>
    /// Verifies the FMT-BREAK-069 case of a field with only a directive and disabled text between its list's brackets: the list
    /// is placed like the others, and the field starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public void AFieldWithOnlyADirectiveBetweenItsListsBracketsIsPlaced()
    {
        // Arrange
        const string input = """
                             class A : System.Attribute;

                             class B : System.Attribute;

                             class C
                             {
                                 [A
                             #if DEBUG
                                 , B
                             #endif
                                 ] int _b;
                             }
                             """;
        const string expected = """
                                class A : System.Attribute;

                                class B : System.Attribute;

                                class C
                                {
                                    [A
                                #if DEBUG
                                    , B
                                #endif
                                     ]
                                    int _b;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the token behind a type parameter's list and an indexer parameter's list with a comment between its brackets
    /// is joined onto the line of the list's <c>]</c>, and that a type parameter list whose interior holds that comment keeps its
    /// later line breaks
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public void TheTokenBehindATypeParametersOrAnIndexerParametersListWithACommentBetweenItsBracketsIsJoined()
    {
        // Arrange
        const string input = """
                             class A : System.Attribute;

                             class D<[A /* c */]
                                 T,
                                 U>
                             {
                                 int this[[A /* c */]
                                     int a, int b] => a;

                                 void M<[A /* c */]
                                     V, W>()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class A : System.Attribute;

                                class D<[A /* c */] T,
                                        U>
                                {
                                    int this[[A /* c */] int a, int b] => a;

                                    void M<[A /* c */] V, W>()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment between a list's brackets does not change the placement, on a method and on
    /// a parameter, whether the parser reads it as structured trivia or not
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [DataRow(DocumentationMode.None)]
    public void ADelimitedDocumentationCommentBetweenTheBracketsDoesNotChangeThePlacement(DocumentationMode documentationMode)
    {
        // Arrange
        const string input = """
                             class A : System.Attribute;

                             class C
                             {
                                 [A /** c */] void M()
                                 {
                                 }

                                 void N([A /** c */]
                                     int a)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class A : System.Attribute;

                                class C
                                {
                                    [A /** c */]
                                    void M()
                                    {
                                    }

                                    void N([A /** c */] int a)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that a single-line documentation comment in front of a list's <c>]</c> does not change the placement, whether the
    /// parser reads it as structured trivia or not
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    [DataRow(DocumentationMode.None)]
    public void ASingleLineDocumentationCommentInFrontOfTheClosingBracketDoesNotChangeThePlacement(DocumentationMode documentationMode)
    {
        // Arrange
        const string input = """
                             class A : System.Attribute;

                             class C
                             {
                                 [A /// c
                                 ] void M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class A : System.Attribute;

                                class C
                                {
                                    [A /// c
                                     ]
                                    void M()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that a documentation comment in front of a list with a comment between its brackets stays in front of the list
    /// and keeps documenting the method, which starts its own line behind the list
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.None)]
    public void ADocumentationCommentInFrontOfAListWithACommentBetweenItsBracketsStaysInFrontOfTheList(DocumentationMode documentationMode)
    {
        // Arrange
        const string input = """
                             class A : System.Attribute;

                             class C
                             {
                                 /// <summary>
                                 /// M
                                 /// </summary>
                                 [A /* c */] void M()
                                 {
                                 }

                                 /** <summary>N</summary> */
                                 [A /* c */] void N()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class A : System.Attribute;

                                class C
                                {
                                    /// <summary>
                                    /// M
                                    /// </summary>
                                    [A /* c */]
                                    void M()
                                    {
                                    }

                                    /** <summary>N</summary> */
                                    [A /* c */]
                                    void N()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> between a list's brackets, an <c>#if false</c> block with disabled text between them, and
    /// an <c>#if</c> group whose <c>#else</c> branch holds another declaration as disabled text do not change the placement of
    /// the active list, and that the disabled text stays as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public void DirectivesAndDisabledTextBetweenTheBracketsDoNotChangeThePlacement()
    {
        // Arrange
        const string input = """
                             class A : System.Attribute;

                             class B : System.Attribute;

                             class C
                             {
                                 [A
                             #pragma warning disable CS0618
                                 ] void M2()
                                 {
                                 }
                             #pragma warning restore CS0618

                                 [A
                             #if false
                                 , B
                             #endif
                                 ] [B] void M4()
                                 {
                                 }

                                 [A
                             #if !DEBUG
                                 ] void M5()
                                 {
                                 }
                             #else
                                 ] void M6()
                                 {
                                 }
                             #endif
                             }
                             """;
        const string expected = """
                                class A : System.Attribute;

                                class B : System.Attribute;

                                class C
                                {
                                    [A
                                #pragma warning disable CS0618
                                     ]
                                    void M2()
                                    {
                                    }
                                #pragma warning restore CS0618

                                    [A
                                #if false
                                    , B
                                #endif
                                     ]
                                    [B]
                                    void M4()
                                    {
                                    }

                                    [A
                                #if !DEBUG
                                     ]
                                    void M5()
                                    {
                                    }
                                #else
                                    ] void M6()
                                    {
                                    }
                                #endif
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter's list with a directive between its brackets is joined onto the parameter's line, and that the
    /// directive, the disabled text, and the line breaks they keep stay between the same two tokens
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public void AParametersListWithADirectiveBetweenItsBracketsIsJoinedOntoTheParametersLine()
    {
        // Arrange
        const string input = """
                             class A : System.Attribute;

                             class B : System.Attribute;

                             class C
                             {
                                 void M3([A
                             #if DEBUG
                                     , B
                             #endif
                                     ]
                                     int a)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class A : System.Attribute;

                                class B : System.Attribute;

                                class C
                                {
                                    void M3([A
                                #if DEBUG
                                        , B
                                #endif
                                             ] int a)
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that every list of a declaration starts its own line when the first, the last, or each of two lists on one line
    /// holds a comment between its brackets
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public void EveryListOfADeclarationStartsItsOwnLineWhenOneOrBothHoldACommentBetweenTheirBrackets()
    {
        // Arrange
        const string input = """
                             class A : System.Attribute;

                             class B : System.Attribute;

                             class C
                             {
                                 [A /* c */][B] void M4()
                                 {
                                 }

                                 [A][B /* c */] void M5()
                                 {
                                 }

                                 [A /* c */] [B /* d */] void M6()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class A : System.Attribute;

                                class B : System.Attribute;

                                class C
                                {
                                    [A /* c */]
                                    [B]
                                    void M4()
                                    {
                                    }

                                    [A]
                                    [B /* c */]
                                    void M5()
                                    {
                                    }

                                    [A /* c */]
                                    [B /* d */]
                                    void M6()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the lists of further owners — a class, a delegate, an enum member, a constructor, an operator, an indexer, an
    /// event's accessor, a <c>return:</c> list, and a local function — start their own line when they hold a comment between
    /// their brackets
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public void TheListsOfFurtherDeclarationsWithACommentBetweenTheirBracketsStartTheirOwnLine()
    {
        // Arrange
        const string input = """
                             using System;

                             class A : Attribute;

                             [A /* c */] class K;

                             [A /* c */] delegate void D();

                             enum E
                             {
                                 [A /* c */] V,
                                 W
                             }

                             class C
                             {
                                 [A /* c */] C()
                                 {
                                 }

                                 [A /* c */] public static C operator +(C a)
                                 {
                                     return a;
                                 }

                                 [A /* c */] int this[int i] => i;

                                 event Action F
                                 {
                                     [A /* c */] add
                                     {
                                     }
                                     remove
                                     {
                                     }
                                 }

                                 [return: A /* c */] int G()
                                 {
                                     return 0;
                                 }

                                 void M()
                                 {
                                     [A /* c */] void L()
                                     {
                                     }

                                     L();
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class A : Attribute;

                                [A /* c */]
                                class K;

                                [A /* c */]
                                delegate void D();

                                enum E
                                {
                                    [A /* c */]
                                    V,
                                    W
                                }

                                class C
                                {
                                    [A /* c */]
                                    C()
                                    {
                                    }

                                    [A /* c */]
                                    public static C operator +(C a)
                                    {
                                        return a;
                                    }

                                    [A /* c */]
                                    int this[int i] => i;

                                    event Action F
                                    {
                                        [A /* c */]
                                        add
                                        {
                                        }
                                        remove
                                        {
                                        }
                                    }

                                    [return: A /* c */]
                                    int G()
                                    {
                                        return 0;
                                    }

                                    void M()
                                    {
                                        [A /* c */]
                                        void L()
                                        {
                                        }

                                        L();
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment behind the <c>]</c> of a declaration's list that also holds a comment between its brackets
    /// stays on the list's line, and the declaration starts the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    public void ABlockCommentBehindAListWithACommentBetweenItsBracketsStaysOnTheListsLine()
    {
        // Arrange
        const string input = """
                             class A : System.Attribute;

                             class C
                             {
                                 [A /* c */] /* d */ void M1()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class A : System.Attribute;

                                class C
                                {
                                    [A /* c */] /* d */
                                    void M1()
                                    {
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment, a line comment, or a directive behind the <c>]</c> of a parameter's list that also holds a
    /// comment between its brackets keeps the line break in front of the parameter
    /// </summary>
    /// <param name="gap">The trivia behind the list's <c>]</c> up to the parameter</param>
    /// <param name="front">The text the line in front of the kept line break ends with</param>
    /// <param name="behind">The text the line behind the kept line break starts with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-069")]
    [DataRow(" /* d */\n        int a)", "[A /* c */] /* d */", "int a)", DisplayName = "Block comment")]
    [DataRow(" // d\n        int a)", "[A /* c */] // d", "int a)", DisplayName = "Line comment")]
    [DataRow("\n#if DEBUG\n        int a)\n#else\n        long a)\n#endif", "[A /* c */]", "#if DEBUG", DisplayName = "Directive")]
    public void TriviaBehindAParametersListWithACommentBetweenItsBracketsKeepsTheLineBreak(string gap, string front, string behind)
    {
        // Arrange
        var input = $"class A : System.Attribute;\n\nclass C\n{{\n    void M([A /* c */]{gap}\n    {{\n    }}\n}}";

        // Act & Assert
        AssertLineBreakIsKept(input, front, behind);
    }

    #endregion // Methods
}