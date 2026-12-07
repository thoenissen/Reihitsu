using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Full-pipeline tests for the removal of the semicolon behind the closing brace of a type declaration, an enum, an extension
/// block, or a block-scoped namespace: the output is the output of the same code without the semicolon, under LF and CRLF line
/// endings and stable on a second pass
/// </summary>
[TestClass]
public class DeclarationClosingBraceSemicolonRemovalTests : FormatterTestsBase
{
    #region Fields

    /// <summary>
    /// The parse options of C# 15, the version that introduces union declarations
    /// </summary>
    private static readonly CSharpParseOptions _cSharp15 = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15);

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies the first example of FMT-STRUCT-031: a semicolon on a line of its own and on the brace's line, a comment behind
    /// the semicolon on either line, an enum, and a struct nested in a class each lose the semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfSemicolonsBehindClosingBracesIsRemoved()
    {
        const string input = """
                             class G
                             {
                                 int _x;
                             }
                             ;

                             class H
                             {
                                 int _y;
                             };

                             class D
                             {
                                 int _x;
                             }; // note

                             class F
                             {
                                 int _x;
                             }
                             ; // note

                             enum E
                             {
                                 A
                             }
                             ;

                             class O
                             {
                                 struct S
                                 {
                                     int _x;
                                 }
                                 ;
                             }
                             """;
        const string expected = """
                                class G
                                {
                                    int _x;
                                }

                                class H
                                {
                                    int _y;
                                }

                                class D
                                {
                                    int _x;
                                } // note

                                class F
                                {
                                    int _x;
                                } // note

                                enum E
                                {
                                    A
                                }

                                class O
                                {
                                    struct S
                                    {
                                        int _x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for an extension block and a block-scoped namespace: both lose the semicolon
    /// behind their closing brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfExtensionBlockAndNamespaceLosesTheSemicolon()
    {
        const string input = """
                             namespace N
                             {
                                 static class X
                                 {
                                     extension(int i)
                                     {
                                         public int P => i;
                                     };
                                 }
                             }
                             ;
                             """;
        const string expected = """
                                namespace N
                                {
                                    static class X
                                    {
                                        extension(int i)
                                        {
                                            public int P => i;
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for empty types that FMT-STRUCT-017 leaves braced: an empty enum and a class
    /// whose body holds a comment lose the semicolon and keep their braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfEmptyTypesLeftBracedLosesTheSemicolon()
    {
        const string input = """
                             enum Empty
                             {
                             };

                             class Inside
                             {
                                 // reserved
                             };
                             """;
        const string expected = """
                                enum Empty
                                {
                                }

                                class Inside
                                {
                                    // reserved
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for blank lines: the blank line between a brace and its own-line semicolon goes
    /// with the semicolon, and the blank line behind the semicolon's line stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfBlankLinesAroundTheSemicolon()
    {
        const string input = """
                             class A
                             {
                                 int _x;
                             }

                             ;
                             class B
                             {
                                 int _x;
                             }
                             ;

                             class C
                             {
                                 int _x;
                             }
                             """;
        const string expected = """
                                class A
                                {
                                    int _x;
                                }
                                class B
                                {
                                    int _x;
                                }

                                class C
                                {
                                    int _x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for a comment, a directive, or disabled text between the closing brace and the
    /// semicolon: each stays where it was written and the semicolon goes, an emptied conditional group stays, and a comment on
    /// a line of its own then stands in front of the next declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfTriviaBetweenClosingBraceAndSemicolon()
    {
        const string input = """
                             class A
                             {
                                 int _x;
                             }
                             // c
                             ;

                             class B
                             {
                                 int _x;
                             } // c
                             ;

                             class C
                             {
                                 int _x;
                             }
                             #if X
                             #endif
                             ;

                             class D
                             {
                                 int _x;
                             } /* note */;

                             class E
                             {
                                 int _x;
                             }
                             #if !X
                             ;
                             #endif

                             class F
                             {
                                 int _x;
                             }
                             // about G
                             ;
                             class G
                             {
                                 int _x;
                             }
                             """;
        const string expected = """
                                class A
                                {
                                    int _x;
                                }

                                // c

                                class B
                                {
                                    int _x;
                                } // c

                                class C
                                {
                                    int _x;
                                }
                                #if X
                                #endif

                                class D
                                {
                                    int _x;
                                } /* note */

                                class E
                                {
                                    int _x;
                                }
                                #if !X
                                #endif

                                class F
                                {
                                    int _x;
                                }

                                // about G
                                class G
                                {
                                    int _x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for a comment in front of the semicolon on its line, inside a namespace: the
    /// comment stays behind the class, on a line of its own with the blank line above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfCommentInFrontOfTheSemicolonOnItsLine()
    {
        const string input = """
                             namespace N
                             {
                                 class A
                                 {
                                     int _x;
                                 }
                                 /* c */ ;
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class A
                                    {
                                        int _x;
                                    }

                                    /* c */
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for disabled text: parsed without a symbol <c>X</c>, a semicolon in the group of
    /// <c>#if X</c> is disabled text and stays as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfSemicolonInDisabledTextStays()
    {
        const string input = """
                             class A
                             {
                                 int _x;
                             }
                             #if X
                             ;
                             #endif
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the other side of the disabled-text condition of FMT-STRUCT-031: parsed with the symbol <c>X</c>, the semicolon
    /// in the group of <c>#if X</c> is a token and is removed, and the group stays, empty
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SemicolonInAnActiveConditionalGroupIsRemovedAndTheGroupStays()
    {
        const string input = """
                             class A
                             {
                                 int _x;
                             }
                             #if X
                             ;
                             #endif
                             """;
        const string expected = """
                                class A
                                {
                                    int _x;
                                }
                                #if X
                                #endif
                                """;

        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithPreprocessorSymbols("X"));
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for empty types with a comment, a directive, or disabled text between the closing
    /// brace and the semicolon: each loses the semicolon and is converted as it is without it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfEmptyTypesWithTriviaInTheGapAreConverted()
    {
        const string input = """
                             class A
                             {
                             }
                             // c
                             ;

                             class B
                             {
                             } // c
                             ;

                             class C
                             {
                             } /* note */;

                             class D
                             {
                             }
                             #if X
                             #endif
                             ;
                             """;
        const string expected = """
                                class A;

                                // c

                                class B; // c

                                class C; /* note */

                                class D;
                                #if X
                                #endif

                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a semicolon behind the brace of a struct, an interface, a record, and a record struct with members is
    /// removed, on a line of its own and on the brace's line
    /// </summary>
    /// <param name="input">The declaration with the semicolon</param>
    /// <param name="expected">The declaration without it</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("struct S\n{\n    int _x;\n}\n;", "struct S\n{\n    int _x;\n}", DisplayName = "struct")]
    [DataRow("interface I\n{\n    void M();\n};", "interface I\n{\n    void M();\n}", DisplayName = "interface")]
    [DataRow("record R(int A)\n{\n    int _x;\n}\n;", "record R(int A)\n{\n    int _x;\n}", DisplayName = "record")]
    [DataRow("record struct T(int A)\n{\n    int _x;\n};", "record struct T(int A)\n{\n    int _x;\n}", DisplayName = "record struct")]
    public void SemicolonBehindEveryTypeKindWithMembersIsRemoved(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a semicolon on a line of its own behind the closing brace of a union declaration with a member is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SemicolonBehindUnionDeclarationIsRemoved()
    {
        const string input = """
                             union U(int, string)
                             {
                                 public int Zero => 0;
                             }
                             ;
                             """;
        const string expected = """
                                union U(int, string)
                                {
                                    public int Zero => 0;
                                }
                                """;

        AssertRuleResult(input, expected, _cSharp15);
    }

    /// <summary>
    /// Verifies that the semicolon behind an enum whose last member carries a trailing comma is removed together with that
    /// comma, which FMT-STRUCT-019 removes in the same phase
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SemicolonBehindEnumWithTrailingCommaIsRemovedWithTheComma()
    {
        const string input = """
                             enum E
                             {
                                 A,
                                 B,
                             }
                             ;
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that nested block-scoped namespaces and the class inside them each lose the semicolon behind their closing
    /// brace, one level inside the other
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SemicolonsBehindNestedNamespacesAndTheirClassAreRemoved()
    {
        const string input = """
                             namespace N
                             {
                                 namespace M
                                 {
                                     class C
                                     {
                                         int _x;
                                     };
                                 };
                             };
                             """;
        const string expected = """
                                namespace N
                                {
                                    namespace M
                                    {
                                        class C
                                        {
                                            int _x;
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a class inside a file-scoped namespace loses the semicolon behind its closing brace, while the namespace's
    /// own semicolon, which has no closing brace in front of it, stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SemicolonBehindClassInFileScopedNamespaceIsRemovedAndTheNamespaceSemicolonStays()
    {
        const string input = """
                             namespace N;

                             class C
                             {
                                 int _x;
                             }
                             ;
                             """;
        const string expected = """
                                namespace N;

                                class C
                                {
                                    int _x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a class in a file with top-level statements loses the semicolon behind its closing brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SemicolonBehindClassInFileWithTopLevelStatementsIsRemoved()
    {
        const string input = """
                             System.Console.WriteLine();

                             class C
                             {
                                 int _x;
                             }
                             ;
                             """;
        const string expected = """
                                System.Console.WriteLine();

                                class C
                                {
                                    int _x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that semicolon declarations without braces — a positional record, an empty class, and an empty struct — keep
    /// their semicolon, which has no closing brace in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SemicolonOfDeclarationWithoutBodyStays()
    {
        const string input = """
                             record R(int A);

                             class C;

                             struct S;
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a declaration without braces keeps its semicolon, which has no closing brace in front of it, when a
    /// comment, a directive, or disabled text stands in front of that semicolon
    /// </summary>
    /// <param name="input">The formatted declaration without braces</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class C<T>\n    where T : class\n\n    // c\n    ;", DisplayName = "comment")]
    [DataRow("record R<T>(T A)\n    where T : class\n#if X\n#endif\n    ;", DisplayName = "directive")]
    [DataRow("class C<T>\n    where T : class\n#if X\nclass G { }\n#endif\n    ;", DisplayName = "disabled text")]
    public void SemicolonOfDeclarationWithoutBodyStaysBehindACommentOrDirective(string input)
    {
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a class and an enum with one-line bodies inside a one-line namespace each lose the semicolon behind their
    /// closing brace when the line breaks are placed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SemicolonsBehindOneLineBodiesAreRemoved()
    {
        const string input = """
                             namespace N { class C { int _x; }; enum E { A, B }; }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class C
                                    {
                                        int _x;
                                    }
                                    enum E
                                    {
                                        A, B
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two classes with a semicolon behind their braces on one line each lose their own semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void TwoSemicolonsBehindClassesOnOneLineAreBothRemoved()
    {
        const string input = """
                             class A { int _x; }; class B { int _y; };
                             """;
        const string expected = """
                                class A
                                {
                                    int _x;
                                }
                                class B
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a class written on the semicolon's line directly behind it follows the closing brace once the semicolon is
    /// gone, with and without a space behind the semicolon
    /// </summary>
    /// <param name="separator">The text between the semicolon and the next class</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow(" ", DisplayName = "space")]
    [DataRow("", DisplayName = "no space")]
    public void ClassBehindTheSemicolonOnItsLineFollowsTheBrace(string separator)
    {
        var input = $"class C\n{{\n    int _x;\n}};{separator}class D\n{{\n    int _y;\n}}";
        const string expected = """
                                class C
                                {
                                    int _x;
                                }
                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment between the semicolon and a class on the same line stays behind the closing brace, and the
    /// class starts the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void BlockCommentBehindTheSemicolonInFrontOfAClassOnTheSameLineStaysBehindTheBrace()
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }; /* a */ class D
                             {
                                 int _y;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                } /* a */
                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment behind the semicolon at the end of the file follows the closing brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void BlockCommentBehindTheSemicolonFollowsTheBrace()
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }; /* c */
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                } /* c */
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own between the semicolon and the next class stays in front of that class
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void CommentInFrontOfTheNextClassStaysThere()
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             };
                             // c
                             class D
                             {
                                 int _y;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                }

                                // c
                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an empty conditional group between the semicolon and the next class stays in front of that class
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void DirectiveInFrontOfTheNextClassStaysThere()
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             };
                             #if X
                             #endif
                             class D
                             {
                                 int _y;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                }
                                #if X
                                #endif
                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> directive between the closing brace and the semicolon keeps its line and the semicolon
    /// goes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void PragmaBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes()
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }
                             #pragma warning disable CS0169
                             ;
                             class D
                             {
                                 int _y;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                }
                                #pragma warning disable CS0169
                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that code a conditional directive excludes between the closing brace and the semicolon stays as written and the
    /// semicolon goes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void DisabledTextBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes()
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }
                             #if false
                                 int _y;
                             #endif
                             ;
                             class D
                             {
                                 int _y;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                }
                                #if false
                                    int _y;
                                #endif
                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment on a line of its own between the closing brace and the semicolon stays and gets the blank
    /// line above it, and the semicolon goes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void BlockCommentOnItsOwnLineBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes()
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }
                             /* c */
                             ;
                             class D
                             {
                                 int _y;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                }

                                /* c */
                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change doc's case of a delimited documentation comment between the closing brace and the semicolon, and the
    /// same comment behind the semicolon: where the documentation mode parses it as documentation, it then documents the next
    /// class, on a line of its own behind a blank line, as without the semicolon
    /// </summary>
    /// <param name="input">The two classes with the comment and the semicolon</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class C\n{\n    int _x;\n} /** c */;\nclass D\n{\n    int _y;\n}", DocumentationMode.Parse, DisplayName = "in front of the semicolon, Parse")]
    [DataRow("class C\n{\n    int _x;\n} /** c */;\nclass D\n{\n    int _y;\n}", DocumentationMode.Diagnose, DisplayName = "in front of the semicolon, Diagnose")]
    [DataRow("class C\n{\n    int _x;\n}; /** c */\nclass D\n{\n    int _y;\n}", DocumentationMode.Parse, DisplayName = "behind the semicolon, Parse")]
    [DataRow("class C\n{\n    int _x;\n}; /** c */\nclass D\n{\n    int _y;\n}", DocumentationMode.Diagnose, DisplayName = "behind the semicolon, Diagnose")]
    [DataRow("class C\n{\n    int _x;\n}\n/** c */\n;\nclass D\n{\n    int _y;\n}", DocumentationMode.None, DisplayName = "on a line of its own, None")]
    [DataRow("class C\n{\n    int _x;\n}\n/** c */\n;\nclass D\n{\n    int _y;\n}", DocumentationMode.Parse, DisplayName = "on a line of its own, Parse")]
    [DataRow("class C\n{\n    int _x;\n}\n/** c */\n;\nclass D\n{\n    int _y;\n}", DocumentationMode.Diagnose, DisplayName = "on a line of its own, Diagnose")]
    public void DelimitedDocumentationCommentAroundTheSemicolonDocumentsTheNextClass(string input, DocumentationMode documentationMode)
    {
        const string expected = """
                                class C
                                {
                                    int _x;
                                }

                                /** c */
                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that, where the documentation mode <c>None</c> parses a delimited documentation comment on the brace's line as a
    /// comment, it stays behind the closing brace, in front of the semicolon and behind it alike, as without the semicolon
    /// </summary>
    /// <param name="input">The two classes with the comment and the semicolon</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class C\n{\n    int _x;\n} /** c */;\nclass D\n{\n    int _y;\n}", DisplayName = "in front of the semicolon")]
    [DataRow("class C\n{\n    int _x;\n}; /** c */\nclass D\n{\n    int _y;\n}", DisplayName = "behind the semicolon")]
    public void DelimitedDocumentationCommentOnTheBraceLineStaysBehindTheBraceWithoutDocumentationParsing(string input)
    {
        const string expected = """
                                class C
                                {
                                    int _x;
                                } /** c */
                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(DocumentationMode.None));
    }

    /// <summary>
    /// Verifies that a single-line documentation comment on a line of its own between the closing brace and the semicolon
    /// documents the next class once the semicolon is gone, and is expanded as documentation where the documentation mode
    /// parses it
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public void SingleLineDocumentationCommentBetweenClosingBraceAndSemicolonDocumentsTheNextClass(DocumentationMode documentationMode)
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }
                             /// <summary>c</summary>
                             ;
                             class D
                             {
                                 int _y;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                }

                                /// <summary>
                                /// c
                                /// </summary>
                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that, under the documentation mode <c>None</c>, a single-line documentation comment on a line of its own
    /// between the closing brace and the semicolon stays as written in front of the next class once the semicolon is gone
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SingleLineDocumentationCommentBetweenClosingBraceAndSemicolonStaysWithoutDocumentationParsing()
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }
                             /// <summary>c</summary>
                             ;
                             class D
                             {
                                 int _y;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                }

                                /// <summary>c</summary>
                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(DocumentationMode.None));
    }

    /// <summary>
    /// Verifies that a semicolon on a line of its own as the last token of the file is removed, with and without a line break
    /// behind it
    /// </summary>
    /// <param name="input">The class with the semicolon</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class C\n{\n    int _x;\n}\n;", DisplayName = "without a final line break")]
    [DataRow("class C\n{\n    int _x;\n}\n;\n", DisplayName = "with a final line break")]
    public void SemicolonAtTheEndOfTheFileIsRemoved(string input)
    {
        const string expected = """
                                class C
                                {
                                    int _x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line behind the semicolon's line in front of an enclosing closing brace is removed together with
    /// the semicolon, as no blank line stands in front of a closing brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void BlankLineBehindTheSemicolonInFrontOfAnEnclosingBraceIsRemoved()
    {
        const string input = """
                             namespace N
                             {
                                 class A
                                 {
                                     int _x;
                                 }
                                 ;

                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class A
                                    {
                                        int _x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for code or a comment behind a semicolon on its line: behind a comment or a
    /// directive that ends its line — a <c>//</c> comment, a directive, or a <c>/* */</c> comment on a line of its own — it
    /// follows on the next line, never on the comment's or the directive's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfCodeOrCommentBehindTheSemicolonFollowingACommentOrDirective()
    {
        const string input = """
                             class A
                             {
                                 int _x;
                             }
                             // c
                             ; class B
                             {
                                 int _x;
                             }
                             // d
                             ; /* e */ class C
                             {
                                 int _x;
                             }
                             #pragma warning disable CS0169
                             ; // f

                             class D
                             {
                                 int _x;
                             }
                             /* g */
                             ; class E
                             {
                                 int _x;
                             }
                             """;
        const string expected = """
                                class A
                                {
                                    int _x;
                                }

                                // c
                                class B
                                {
                                    int _x;
                                }

                                // d
                                /* e */ class C
                                {
                                    int _x;
                                }
                                #pragma warning disable CS0169
                                // f

                                class D
                                {
                                    int _x;
                                }

                                /* g */
                                class E
                                {
                                    int _x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a class behind a semicolon on its line follows a <c>//</c> comment in front of the semicolon on the next
    /// line, indented at its level, when the declarations are nested in a namespace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void ClassBehindTheSemicolonFollowsALineCommentOnTheNextLineInsideANamespace()
    {
        const string input = """
                             namespace N
                             {
                                 class A
                                 {
                                     int _x;
                                 }
                                 // c
                                 ; class B
                                 {
                                     int _x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class A
                                    {
                                        int _x;
                                    }

                                    // c
                                    class B
                                    {
                                        int _x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the line that ends at a line break: with a <c>//</c> comment, a <c>///</c> comment, or a directive nearest in
    /// front of the semicolon, exactly one line break stays behind it, so a blank line in front of the semicolon goes, what
    /// stood behind the semicolon on its line follows on the next line, and a blank line behind the semicolon's line stays
    /// </summary>
    /// <param name="input">The two classes with the semicolon</param>
    /// <param name="expected">The two classes without it</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class C\n{\n    int _x;\n}\n// c\n\n;\nclass D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n\n// c\nclass D\n{\n    int _y;\n}",
             DisplayName = "blank line in front of the semicolon behind a comment")]
    [DataRow("class C\n{\n    int _x;\n}\n#if X\n#endif\n\n;\nclass D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n#if X\n#endif\nclass D\n{\n    int _y;\n}",
             DisplayName = "blank line in front of the semicolon behind a directive")]
    [DataRow("class C\n{\n    int _x;\n}\n// c\n;   \n\nclass D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n\n// c\n\nclass D\n{\n    int _y;\n}",
             DisplayName = "blank line behind the semicolon's line")]
    [DataRow("class C\n{\n    int _x;\n}\n// c\n;   \nclass D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n\n// c\nclass D\n{\n    int _y;\n}",
             DisplayName = "whitespace behind the semicolon behind a comment")]
    [DataRow("class C\n{\n    int _x;\n}\n#if X\n#endif\n;   \nclass D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n#if X\n#endif\nclass D\n{\n    int _y;\n}",
             DisplayName = "whitespace behind the semicolon behind a directive")]
    [DataRow("class C\n{\n    int _x;\n}\n#warning w\n; class D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n#warning w\nclass D\n{\n    int _y;\n}",
             DisplayName = "class behind a warning directive")]
    [DataRow("class C\n{\n    int _x;\n}\n#pragma warning disable CS0169\n; class D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n#pragma warning disable CS0169\nclass D\n{\n    int _y;\n}",
             DisplayName = "class behind a pragma directive")]
    [DataRow("class C\n{\n    int _x;\n}\n#if X\nclass E { }\n#endif\n; class D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n#if X\nclass E { }\n#endif\nclass D\n{\n    int _y;\n}",
             DisplayName = "class behind disabled text and its directive")]
    [DataRow("class C\n{\n    int _x;\n}\n// c\n; // d\nclass D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n\n// c\n// d\nclass D\n{\n    int _y;\n}",
             DisplayName = "line comment behind a line comment")]
    public void LineThatEndsAtALineBreakKeepsOneLineBreakInFrontOfTheSemicolon(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a class behind the semicolon on its line follows a <c>///</c> comment in front of the semicolon on the next
    /// line in every documentation mode, so the comment documents the class and the class is not joined to the comment's line
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public void ClassBehindTheSemicolonFollowsASingleLineDocumentationCommentOnTheNextLine(DocumentationMode documentationMode)
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }
                             /// <summary>c</summary>
                             ; class D
                             {
                                 int _y;
                             }
                             """;
        var expected = documentationMode == DocumentationMode.None
                           ? """
                             class C
                             {
                                 int _x;
                             }

                             /// <summary>c</summary>
                             class D
                             {
                                 int _y;
                             }
                             """
                           : """
                             class C
                             {
                                 int _x;
                             }

                             /// <summary>
                             /// c
                             /// </summary>
                             class D
                             {
                                 int _y;
                             }
                             """;

        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies the end-of-file example of FMT-STRUCT-031: a semicolon that ends the file gives the output of the same file
    /// without the semicolon, whether or not a line break follows it; a directive in front of it keeps the line break that ends
    /// its line, and a comment in front of it ends the file without a line break
    /// </summary>
    /// <param name="input">The class with the semicolon at the end of the file</param>
    /// <param name="expected">The class without it</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class A\n{\n    int _x;\n}\n#if X\n#endif\n;",
             "class A\n{\n    int _x;\n}\n#if X\n#endif\n",
             DisplayName = "directive, without a final line break")]
    [DataRow("class A\n{\n    int _x;\n}\n#if X\n#endif\n;\n",
             "class A\n{\n    int _x;\n}\n#if X\n#endif\n",
             DisplayName = "directive, with a final line break")]
    [DataRow("class A\n{\n    int _x;\n}\n#if X\nclass B { }\n#endif\n;",
             "class A\n{\n    int _x;\n}\n#if X\nclass B { }\n#endif\n",
             DisplayName = "disabled text, without a final line break")]
    [DataRow("class A\n{\n    int _x;\n}\n#pragma warning disable CS0169\n;",
             "class A\n{\n    int _x;\n}\n#pragma warning disable CS0169\n",
             DisplayName = "pragma, without a final line break")]
    [DataRow("class A\n{\n    int _x;\n}\n#nullable enable\n;   ",
             "class A\n{\n    int _x;\n}\n#nullable enable\n",
             DisplayName = "nullable, whitespace behind the semicolon")]
    [DataRow("class A\n{\n    int _x;\n}\n// c\n;",
             "class A\n{\n    int _x;\n}\n\n// c",
             DisplayName = "comment, without a final line break")]
    [DataRow("class A\n{\n    int _x;\n}\n// c\n;\n",
             "class A\n{\n    int _x;\n}\n\n// c",
             DisplayName = "comment, with a final line break")]
    [DataRow("class A\n{\n    int _x;\n}\n// c\n;   ",
             "class A\n{\n    int _x;\n}\n\n// c",
             DisplayName = "comment, whitespace behind the semicolon")]
    public void SpecificationExampleOfTheSemicolonAtTheEndOfTheFileLeavesTheFinalLineBreakToCleanup(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the cells of FMT-STRUCT-031 for a delimited comment that ends its line in front of the semicolon: exactly one
    /// line break stays behind it, so what stood behind the semicolon on its line follows on the next line, a blank line in
    /// front of the semicolon goes with it, a blank line behind the semicolon's line stays, and at the end of the file the
    /// output is the one of the same file without the semicolon
    /// </summary>
    /// <param name="input">The two classes with the comment and the semicolon</param>
    /// <param name="expected">The two classes without the semicolon</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class C\n{\n    int _x;\n}\n/* g */\n; // h\nclass D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n\n/* g */\n// h\nclass D\n{\n    int _y;\n}",
             DisplayName = "line comment behind the semicolon")]
    [DataRow("class C\n{\n    int _x;\n}\n/* g */\n\n; class D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n\n/* g */\nclass D\n{\n    int _y;\n}",
             DisplayName = "blank line in front of the semicolon")]
    [DataRow("class C\n{\n    int _x;\n}\n/* g */\n;   \n\nclass D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n\n/* g */\n\nclass D\n{\n    int _y;\n}",
             DisplayName = "blank line behind the semicolon's line")]
    [DataRow("class C\n{\n    int _x;\n}\n/* g */\n;   \nclass D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n\n/* g */\nclass D\n{\n    int _y;\n}",
             DisplayName = "whitespace behind the semicolon")]
    [DataRow("class C\n{\n    int _x;\n}\n/* a */ /* b */\n; class D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n\n/* a */ /* b */\nclass D\n{\n    int _y;\n}",
             DisplayName = "two comments on one line")]
    [DataRow("class C\n{\n    int _x;\n}\n// a\n/* b */\n; class D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n\n// a\n/* b */\nclass D\n{\n    int _y;\n}",
             DisplayName = "line comment above the comment")]
    [DataRow("class C\n{\n    int _x;\n} /* d */\n; // f\nclass D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n} /* d */\n\n// f\nclass D\n{\n    int _y;\n}",
             DisplayName = "comment behind the brace, line comment behind the semicolon")]
    [DataRow("namespace N;\n\nclass C\n{\n    int _x;\n}\n/* g */\n; class D\n{\n    int _y;\n}",
             "namespace N;\n\nclass C\n{\n    int _x;\n}\n\n/* g */\nclass D\n{\n    int _y;\n}",
             DisplayName = "file-scoped namespace")]
    [DataRow("class C\n{\n    int _x;\n}\n/* g */\n;",
             "class C\n{\n    int _x;\n}\n\n/* g */",
             DisplayName = "end of the file, without a final line break")]
    [DataRow("class C\n{\n    int _x;\n}\n/* g */\n;\n",
             "class C\n{\n    int _x;\n}\n\n/* g */",
             DisplayName = "end of the file, with a final line break")]
    public void DelimitedCommentThatEndsItsLineKeepsOneLineBreakInFrontOfTheSemicolon(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the delimited comment that ends its line: a delimited comment that ends on the semicolon's
    /// line has no line break behind it, so what stood behind the semicolon follows on that line
    /// </summary>
    /// <param name="input">The two classes with the comment and the semicolon</param>
    /// <param name="expected">The two classes without the semicolon</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("class C\n{\n    int _x;\n}\n/* a\n   b */ ; class D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n/* a\n   b */ class D\n{\n    int _y;\n}",
             DisplayName = "comment on several lines ending on the semicolon's line")]
    [DataRow("class C\n{\n    int _x;\n}\n/* g */ ; // h\nclass D\n{\n    int _y;\n}",
             "class C\n{\n    int _x;\n}\n\n/* g */ // h\nclass D\n{\n    int _y;\n}",
             DisplayName = "line comment behind a comment on the semicolon's line")]
    public void DelimitedCommentThatEndsOnTheSemicolonsLineKeepsWhatFollowsTheSemicolonOnItsLine(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a class behind the semicolon on its line follows a <c>/** */</c> comment on a line of its own in front of
    /// the semicolon on the next line in every documentation mode, so the class is not joined to the comment's line
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public void ClassBehindTheSemicolonFollowsADelimitedDocumentationCommentOnItsOwnLineOnTheNextLine(DocumentationMode documentationMode)
    {
        const string input = """
                             class C
                             {
                                 int _x;
                             }
                             /** c */
                             ; class D
                             {
                                 int _y;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;
                                }

                                /** c */
                                class D
                                {
                                    int _y;
                                }
                                """;

        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    /// <summary>
    /// Verifies that a class behind the semicolon on its line follows a <c>/* */</c> comment on a line of its own in front of
    /// the semicolon on the next line, indented at its level, when the declarations are nested in a namespace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void ClassBehindTheSemicolonFollowsADelimitedCommentOnTheNextLineInsideANamespace()
    {
        const string input = """
                             namespace N
                             {
                                 class C
                                 {
                                     int _x;
                                 }
                                 /* g */
                                 ; class D
                                 {
                                     int _y;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class C
                                    {
                                        int _x;
                                    }

                                    /* g */
                                    class D
                                    {
                                        int _y;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-031 example of both sides of a delimited comment that ends its line: a comment on several lines,
    /// a documentation comment, a comment behind the closing brace, and a comment followed by a <c>//</c> comment on the
    /// semicolon's line keep their line, and a comment on the semicolon's line keeps what stood behind the semicolon on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfBothSidesOfADelimitedCommentThatEndsItsLine()
    {
        const string input = """
                             class A
                             {
                                 int _x;
                             }
                             /* a
                                b */
                             ; class B
                             {
                                 int _x;
                             }
                             /** c */
                             ; class C
                             {
                                 int _x;
                             } /* d */
                             ; class D
                             {
                                 int _x;
                             }
                             /* e */
                             ; // f
                             class E
                             {
                                 int _x;
                             }
                             /* g */ ; class F
                             {
                                 int _x;
                             }
                             """;
        const string expected = """
                                class A
                                {
                                    int _x;
                                }

                                /* a
                                   b */
                                class B
                                {
                                    int _x;
                                }

                                /** c */
                                class C
                                {
                                    int _x;
                                } /* d */
                                class D
                                {
                                    int _x;
                                }

                                /* e */
                                // f
                                class E
                                {
                                    int _x;
                                }
                                /* g */ class F
                                {
                                    int _x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the FMT-STRUCT-031 example of an empty type behind a delimited comment that ends its line, at top level and
    /// inside a namespace: the comment keeps its line, and FMT-STRUCT-017 then converts both types
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void SpecificationExampleOfEmptyTypeBehindADelimitedCommentThatEndsItsLine()
    {
        const string input = """
                             class A
                             {
                             }
                             /* g */
                             ; class B
                             {
                             }

                             namespace N
                             {
                                 class C
                                 {
                                 }
                                 /* h */
                                 ; class D
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class A;

                                /* g */
                                class B;

                                namespace N
                                {
                                    class C;

                                    /* h */
                                    class D;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}