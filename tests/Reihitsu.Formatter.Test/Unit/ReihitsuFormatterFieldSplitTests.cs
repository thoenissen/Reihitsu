using System.Collections.Generic;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests that <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> writes back every field the field split makes
/// of a combined field declaration given as its target, with the declaring type as context, as the RH7101 code fix passes them
/// </summary>
[TestClass]
public class ReihitsuFormatterFieldSplitTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the spec example: the comment in front of the declaration stays on the first field, and the other combined field
    /// of the class and the combined field of a nested type stay as they are
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    public async Task SplitTargetIsWrittenBackWithTheLayoutOfThePhasesAndNothingElseOfTheContext()
    {
        const string input = """
                             class C
                             {
                                 // The coordinates
                                 private int _x, _y;
                                 private int _a, _b;

                                 class D
                                 {
                                     private int _c, _d;
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    // The coordinates
                                    private int _x;
                                    private int _y;
                                    private int _a, _b;

                                    class D
                                    {
                                        private int _c, _d;
                                    }
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the spec example: a target off its member column keeps the column of its first token, and the later field stands
    /// where the class's depth places a member
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    public async Task LaterFieldOfATargetOffItsMemberColumnStandsAtTheMemberColumn()
    {
        const string input = """
                             class C
                             {
                                   private int _x, _y;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                      private int _x;
                                    private int _y;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the spec example: a target behind another member on its line has its first field start the next line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-018")]
    [Requirement("FMT-PIPE-010")]
    public async Task FirstFieldOfATargetBehindAMemberOnItsLineStartsTheNextLine()
    {
        const string input = """
                             class C
                             {
                                 private int _p; private int _x, _y;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _p;
                                    private int _x;
                                    private int _y;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the spec example: a member behind the target on its line starts the next line, and a comment in each gap stays
    /// behind the token in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-010")]
    public async Task CommentsInTheGapsStayBehindTheTokenInFrontOfThem()
    {
        const string input = """
                             class C
                             {
                                 private int _p; /* c */ private int _x, _y; /* d */ private int _q;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _p; /* c */
                                    private int _x;
                                    private int _y; /* d */
                                    private int _q;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies that a member behind the target on its line, with only whitespace in the gap, starts the next line with one line
    /// break and no blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-010")]
    public async Task MemberBehindTheTargetOnItsLineStartsTheNextLine()
    {
        const string input = """
                             class C
                             {
                                 private int _x, _y; private int _q;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _x;
                                    private int _y;
                                    private int _q;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the spec example: a documentation comment behind the target goes with the member behind it onto the next line,
    /// and no blank line is written above it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-018")]
    public async Task DocumentationCommentBehindTheTargetGoesWithTheMemberBehindIt()
    {
        const string input = """
                             class C
                             {
                                 private int _x, _y; /** Q. */ private int _q;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _x;
                                    private int _y;
                                    /** Q. */ private int _q;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the spec example: a target on two lines with a member behind its last line has that member start the next line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    public async Task MemberBehindTheLastLineOfATwoLineTargetStartsTheNextLine()
    {
        const string input = """
                             class C
                             {
                                 private int _x,
                                             _y; private int _q;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _x;
                                    private int _y;
                                    private int _q;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the spec example: a tab in front of the target stays in front of the first field, and the later field stands at
    /// the member column, indented with spaces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    public async Task TabInFrontOfTheTargetStaysAndTheLaterFieldIsIndentedWithSpaces()
    {
        const string input = "class C\n{\n\tprivate int _x, _y;\n}";
        const string expected = "class C\n{\n\tprivate int _x;\n    private int _y;\n}";

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies that the tab in front of a tab-indented context counts as one column, so the later field of a target in it stands
    /// one column plus the depth of a member from the line start
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    public async Task TabInFrontOfTheContextCountsAsOneColumn()
    {
        const string input = "namespace N\n{\n\tclass C\n\t{\n\t\tprivate int _x, _y;\n\t}\n}";
        const string expected = "namespace N\n{\n\tclass C\n\t{\n\t\tprivate int _x;\n     private int _y;\n\t}\n}";

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies that a target behind the opening brace and in front of the closing brace of its type keeps its line, because
    /// neither brace is a member, and the later field stands at the member column. The input holds no line break, so the formatter
    /// writes <see cref="Environment.NewLine"/> (FMT-PIPE-007), and the test runs under that line ending only
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    public async Task TargetBetweenTheBracesOfItsTypeKeepsItsLine()
    {
        const string input = "class C { private int _x, _y; }";
        const string expected = "class C { private int _x;\n    private int _y; }";

        await AssertSplitsTarget(input, expected, "_x", "C", [Environment.NewLine]);
    }

    /// <summary>
    /// Verifies that a method in front of the target on its line is not formatted, and the first field starts the next line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-010")]
    public async Task MethodInFrontOfTheTargetOnItsLineIsNotFormatted()
    {
        const string input = """
                             class C
                             {
                                 void M() { } private int _x, _y;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    void M() { }
                                    private int _x;
                                    private int _y;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies that the second of two combined declarations on one line has its first field start the next line, while the
    /// first declaration stays combined
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    public async Task SecondOfTwoCombinedDeclarationsOnOneLineStartsTheNextLine()
    {
        const string input = """
                             class C
                             {
                                 private int _a, _b; private int _c, _d;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _a, _b;
                                    private int _c;
                                    private int _d;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_c", "C");
    }

    /// <summary>
    /// Verifies that the first of two combined declarations on one line has the other declaration start the next line, while
    /// that declaration stays combined
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    public async Task FirstOfTwoCombinedDeclarationsOnOneLineStartsTheOtherOnTheNextLine()
    {
        const string input = """
                             class C
                             {
                                 private int _a, _b; private int _c, _d;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _a;
                                    private int _b;
                                    private int _c, _d;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_a", "C");
    }

    /// <summary>
    /// Verifies that the entry point writes back the split fields whatever the target's first token is: a modifier, the type, or
    /// the opening bracket of an attribute list that is or is not split
    /// </summary>
    /// <param name="declaration">The combined declaration</param>
    /// <param name="fields">The fields the split makes of it, one per line, without indentation</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [DataRow("int _x, _y;", "int _x;\nint _y;")]
    [DataRow("private int _x, _y;", "private int _x;\nprivate int _y;")]
    [DataRow("[A]\n    private int _x, _y;", "[A]\nprivate int _x;\n[A]\nprivate int _y;")]
    [DataRow("[A] private int _x, _y;", "[A]\nprivate int _x;\n[A]\nprivate int _y;")]
    [DataRow("[A, B] private int _x, _y;", "[A]\n[B]\nprivate int _x;\n[A]\n[B]\nprivate int _y;")]
    public async Task SplitFieldsAreWrittenBackWhateverTheFirstTokenOfTheTarget(string declaration, string fields)
    {
        var input = $"class C\n{{\n    {declaration}\n}}";
        var expected = $"class C\n{{\n{string.Join("\n", fields.Split('\n').Select(line => "    " + line))}\n}}";

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies that the entry point writes back the split fields of a target in every type kind the field split splits in
    /// </summary>
    /// <param name="keyword">The keyword that declares the context</param>
    /// <param name="modifiers">The modifiers of the target</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [DataRow("class", "private")]
    [DataRow("struct", "private")]
    [DataRow("record", "private")]
    [DataRow("record struct", "private")]
    [DataRow("interface", "private static")]
    public async Task SplitFieldsAreWrittenBackInEveryTypeKind(string keyword, string modifiers)
    {
        var input = $"{keyword} T\n{{\n    {modifiers} int _x, _y;\n}}";
        var expected = $"{keyword} T\n{{\n    {modifiers} int _x;\n    {modifiers} int _y;\n}}";

        await AssertSplitsTarget(input, expected, "_x", "T");
    }

    /// <summary>
    /// Verifies that the blank lines and comments above the target stay as they stand in the document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    public async Task LeadingTriviaOfTheTargetStaysAsInTheDocument()
    {
        const string input = """
                             class C
                             {
                                 private int _p;


                               // about the fields
                                 private int _x, _y;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _p;


                                  // about the fields
                                    private int _x;
                                    private int _y;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the spec example on the other side of the condition: the first token of the member behind the target already
    /// starts its line, so the documentation comment that spans lines behind the target stays where it stands, although
    /// document-level formatting moves it onto a line of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-PIPE-018")]
    public async Task DocumentationCommentThatSpansLinesInFrontOfAMemberThatStartsItsLineStaysWhereItStands()
    {
        const string input = """
                             class C
                             {
                                 private int _x, _y; /** c
                                    d */
                                 private int _q;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _x;
                                    private int _y; /** c
                                       d */
                                    private int _q;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the other side of the condition with a <c>///</c> comment behind the target: the first token behind the comment
    /// already starts its line, so the comment stays where it stands
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-PIPE-018")]
    public async Task SingleLineDocumentationCommentInFrontOfAMemberThatStartsItsLineStaysWhereItStands()
    {
        const string input = """
                             class C
                             {
                                 private int _x, _y; /// c
                                 private int _q;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _x;
                                    private int _y; /// c
                                    private int _q;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the spec example: a documentation comment that starts its line in front of the member behind the target, with
    /// that member behind it on that line, keeps its trivia, because the gap holds a line break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-010")]
    [Requirement("FMT-PIPE-018")]
    public async Task DocumentationCommentThatStartsItsLineInFrontOfTheMemberBehindTheTargetStaysWhereItStands()
    {
        const string input = """
                             class C
                             {
                                 private int _x, _y;
                                 /** q */ private int _q;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _x;
                                    private int _y;
                                    /** q */ private int _q;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the spec example: the phases remove the semicolon behind the class, and a comment starts the line in their layout,
    /// so the first field keeps its place, and the second line of its attribute list stays aligned with the first argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-017")]
    public async Task SplitFieldBehindACommentAndARemovedSemicolonKeepsItsPlace()
    {
        const string input = """
                             class C
                             {
                                 class D
                                 {
                                     int a;
                                 } // c
                                 ; /* d */ [System.Obsolete("a",
                                                            false)]
                                 private int _x, _y;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    class D
                                    {
                                        int a;
                                    } // c
                                    ; /* d */ [System.Obsolete("a",
                                                               false)]
                                    private int _x;
                                    [System.Obsolete("a",
                                                     false)]
                                    private int _y;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the spec example: the phases remove the semicolon behind the class, and no comment stands behind it, so the first
    /// field starts its line in their layout and the next line in the document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    public async Task SplitFieldBehindARemovedSemicolonStartsTheNextLine()
    {
        const string input = """
                             class C
                             {
                                 class D
                                 {
                                     int a;
                                 } // c
                                 ; [System.Obsolete("a",
                                                    false)]
                                 private int _x, _y;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    class D
                                    {
                                        int a;
                                    } // c
                                    ;
                                    [System.Obsolete("a",
                                                     false)]
                                    private int _x;
                                    [System.Obsolete("a",
                                                     false)]
                                    private int _y;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies that the second argument in the value of a first field that keeps its place stays aligned with the first argument
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-017")]
    public async Task ValueOfASplitFieldThatKeepsItsPlaceStaysAligned()
    {
        const string input = """
                             class C
                             {
                                 class D
                                 {
                                     int a;
                                 } // c
                                 ; /* d */ private int _x = System.Math.Max(1,
                                                                            2), _y;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    class D
                                    {
                                        int a;
                                    } // c
                                    ; /* d */ private int _x = System.Math.Max(1,
                                                                               2);
                                    private int _y;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies that a member behind the target on its last line starts the next line, also when the first field keeps its place
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-017")]
    public async Task MemberBehindASplitFieldThatKeepsItsPlaceStartsTheNextLine()
    {
        const string input = """
                             class C
                             {
                                 class D
                                 {
                                     int a;
                                 } // c
                                 ; /* d */ [System.Obsolete("a",
                                                            false)]
                                 private int _x, _y; private int _q;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    class D
                                    {
                                        int a;
                                    } // c
                                    ; /* d */ [System.Obsolete("a",
                                                               false)]
                                    private int _x;
                                    [System.Obsolete("a",
                                                     false)]
                                    private int _y;
                                    private int _q;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies that a target on one line keeps its place behind a removed semicolon and a comment, when a line break stands in
    /// front of the semicolon in the layout of the phases
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    public async Task SplitFieldOnOneLineBehindACommentAndARemovedSemicolonKeepsItsPlace()
    {
        const string input = """
                             class C
                             {
                                 class D
                                 {
                                     int a;
                                 } // c
                                 ; /* d */ private int _x, _y;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    class D
                                    {
                                        int a;
                                    } // c
                                    ; /* d */ private int _x;
                                    private int _y;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies that the first field starts the next line when the line break in front of the semicolon is removed with it, because
    /// no comment or directive stands between the closing brace and the semicolon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    public async Task SplitFieldBehindASemicolonRemovedWithItsLineBreakStartsTheNextLine()
    {
        const string input = """
                             class C
                             {
                                 class D
                                 {
                                     int a;
                                 }
                                 ; /* d */ private int _x, _y;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    class D
                                    {
                                        int a;
                                    }
                                    ; /* d */
                                    private int _x;
                                    private int _y;
                                }
                                """;

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies that a first field keeps its place, with the second line of its attribute list aligned with the first argument, in
    /// every form of the gap that holds a line break only once the semicolon in front of the field is removed
    /// </summary>
    /// <param name="front">The type in front of the target, up to the target's first token</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-029")]
    [Requirement("FMT-PIPE-017")]
    [DataRow("    class D\n    {\n        int a;\n    }\n    /* c */ ; ", DisplayName = "Comment in front of the semicolon on its line")]
    [DataRow("    class D\n    {\n        int a;\n    } /* c */\n    ; /* d */ ", DisplayName = "Delimited comment behind the brace")]
    [DataRow("    class D\n    {\n        int a;\n    } /* c\n       e */\n    ; /* d */ ", DisplayName = "Comment over several lines behind the brace")]
    [DataRow("    class D\n    {\n        int a;\n    }\n    // c\n    ; /* d */ ", DisplayName = "Comment on a line of its own")]
    [DataRow("    class D\n    {\n        int a;\n    }\n#pragma warning disable CS0169\n    ; /* d */ ", DisplayName = "Directive in front of the semicolon")]
    [DataRow("    class D\n    {\n    } // c\n    ; /* d */ ", DisplayName = "Empty class")]
    [DataRow("    struct D\n    {\n        int a;\n    } // c\n    ; /* d */ ", DisplayName = "Struct")]
    [DataRow("    enum D\n    {\n        A\n    } // c\n    ; /* d */ ", DisplayName = "Enum")]
    public async Task SplitFieldKeepsItsPlaceInEveryGapWithALineBreakInFrontOfTheRemovedSemicolon(string front)
    {
        const string attributeStart = "[System.Obsolete(";

        var firstLine = front.Split('\n')[^1];
        var alignment = new string(' ', firstLine.Length + attributeStart.Length);
        var input = $"class C\n{{\n{front}{attributeStart}\"a\",\n{alignment}false)]\n    private int _x, _y;\n}}";
        var expected = $"class C\n{{\n{front}{attributeStart}\"a\",\n{alignment}false)]\n    private int _x;\n    {attributeStart}\"a\",\n                     false)]\n    private int _y;\n}}";

        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the spec example: the comment behind the <c>+</c> in <c>M</c> is a shape the formatter refuses, but <c>M</c> stands
    /// on lines of its own and is left out, so the input is not refused and the fields are written back
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-039")]
    public async Task SpecExampleMethodWithARefusedCommentOnLinesOfItsOwnDoesNotRefuseTheInput()
    {
        const string input = """
                             class C
                             {
                                 private int _a, _b;

                                 int M(int x)
                                 {
                                     return x + /* c */ 1;
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _a;
                                    private int _b;

                                    int M(int x)
                                    {
                                        return x + /* c */ 1;
                                    }
                                }
                                """;

        await AssertNotRefused(input, "_a", "C");
        await AssertSplitsTarget(input, expected, "_a", "C");
    }

    /// <summary>
    /// Verifies the spec example: a conditional group that holds the target and ends in front of a member left out keeps its
    /// <c>#if</c> in the target's leading trivia and its <c>#endif</c> in front of the member
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-039")]
    public async Task SpecExampleConditionalGroupThatEndsInFrontOfAMemberLeftOutKeepsBothDirectives()
    {
        const string input = """
                             class C
                             {
                             #if !RELEASE
                                 private int _a, _b;
                             #endif
                                 int M(int x)
                                 {
                                     return x + /* c */ 1;
                                 }
                             }
                             """;

        const string expected = """
                                class C
                                {
                                #if !RELEASE
                                    private int _a;
                                    private int _b;
                                #endif
                                    int M(int x)
                                    {
                                        return x + /* c */ 1;
                                    }
                                }
                                """;

        await AssertNotRefused(input, "_a", "C");
        await AssertSplitsTarget(input, expected, "_a", "C");
    }

    /// <summary>
    /// Verifies the spec example: a member on the target's line reaches the phases, so its comment behind the <c>+</c> refuses the
    /// input, which is returned unchanged and reported with the comment's location in the document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-039")]
    public async Task SpecExampleMemberOnTheTargetsLineWithARefusedCommentRefusesTheInput()
    {
        const string input = """
                             class C
                             {
                                 private int _p = 1 + /* c */ 2; private int _x, _y;
                             }
                             """;

        await AssertRefused(input, "_x", "C", "/* c */");
    }

    /// <summary>
    /// Verifies the spec example: with the member on a line of its own, it is left out, and the fields are written back
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-039")]
    public async Task SpecExampleMemberOnALineOfItsOwnWithARefusedCommentIsLeftOut()
    {
        const string input = """
                             class C
                             {
                                 private int _p = 1 + /* c */ 2;
                                 private int _x, _y;
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    private int _p = 1 + /* c */ 2;
                                    private int _x;
                                    private int _y;
                                }
                                """;

        await AssertNotRefused(input, "_x", "C");
        await AssertSplitsTarget(input, expected, "_x", "C");
    }

    /// <summary>
    /// Verifies the spec example: the comment behind the keyword <c>class</c> stands among the type's own tokens, which reach the
    /// phases with the target, so the input is refused and returned unchanged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-039")]
    public async Task SpecExampleRefusedCommentAmongTheTypesOwnTokensRefusesTheInput()
    {
        const string input = """
                             class /* c */ C
                             {
                                 private int _a, _b;
                             }
                             """;

        await AssertRefused(input, "_a", "C", "/* c */");
    }

    /// <summary>
    /// Verifies that a comment the formatter refuses in the target, behind a method left out in front of it, is reported at its
    /// location in the document, not at a location shifted by the member left out
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-039")]
    [Requirement("FMT-UNSUP-001")]
    public async Task RefusedCommentInTheTargetBehindAMemberLeftOutIsReportedWhereItStands()
    {
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     return x;
                                 }

                                 private int _a /* c */, _b;
                             }
                             """;

        await AssertRefused(input, "_a", "C", "/* c */");
    }

    /// <summary>
    /// Verifies that a comment the formatter refuses in a member behind the target on its line, with a method left out in front of
    /// the target, is reported at its location in the document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-039")]
    [Requirement("FMT-UNSUP-001")]
    public async Task RefusedCommentInAMemberOnTheTargetsLineBehindAMemberLeftOutIsReportedWhereItStands()
    {
        const string input = """
                             class C
                             {
                                 int M(int x)
                                 {
                                     return x;
                                 }

                                 private int _a, _b; private int _q = 1 + /* c */ 2;
                             }
                             """;

        await AssertRefused(input, "_a", "C", "/* c */");
    }

    /// <summary>
    /// Verifies the other side of the target condition: a field declaration with one declarator, which the split does not split,
    /// is formatted with the whole context, so a method on lines of its own with a refused comment refuses the input
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-039")]
    public async Task TargetTheSplitDoesNotSplitIsFormattedWithTheWholeContext()
    {
        const string input = """
                             class C
                             {
                                 private int _a;

                                 int M(int x)
                                 {
                                     return x + /* c */ 1;
                                 }
                             }
                             """;

        await AssertRefused(input, "_a", "C", "/* c */");
    }

    /// <summary>
    /// Verifies that the fields written back are the same whatever a member left out holds: a target with a value that spans
    /// lines inside a region, behind which a method with a refused comment stands in another region, gets the output it gets when
    /// the method holds no comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-039")]
    public async Task FieldsWrittenBackDoNotDependOnWhatAMemberLeftOutHolds()
    {
        const string template = """
                                class C
                                {
                                    #region Fields

                                    private int[] _a = { 1,
                                        2 }, _b;

                                    #endregion

                                    #region Methods

                                    int M(int x)
                                    {
                                        return x + {0}1;
                                    }

                                    #endregion
                                }
                                """;

        foreach (var endOfLine in _lineEndings)
        {
            var withComment = await Format(NormalizeLineEndings(template.Replace("{0}", "/* c */ "), endOfLine), "_a", "C");
            var withoutComment = await Format(NormalizeLineEndings(template.Replace("{0}", string.Empty), endOfLine), "_a", "C");

            Assert.Contains("private int[] _b;",
                            withoutComment,
                            $"The target must be split without the comment under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.AreEqual(withoutComment.Replace("x + 1;", "x + /* c */ 1;"),
                            withComment,
                            $"The fields must not depend on the method under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Finds the field declaration that declares the variable with the given name
    /// </summary>
    /// <param name="root">The root to search</param>
    /// <param name="variableName">The declared variable name</param>
    /// <returns>The field declaration</returns>
    private static FieldDeclarationSyntax FindField(SyntaxNode root, string variableName)
    {
        return root.DescendantNodes()
                   .OfType<FieldDeclarationSyntax>()
                   .Single(field => field.Declaration.Variables.Any(variable => variable.Identifier.ValueText == variableName));
    }

    /// <summary>
    /// Finds the type declaration with the given name
    /// </summary>
    /// <param name="root">The root to search</param>
    /// <param name="typeName">The declared type name</param>
    /// <returns>The type declaration</returns>
    private static TypeDeclarationSyntax FindType(SyntaxNode root, string typeName)
    {
        return root.DescendantNodes()
                   .OfType<TypeDeclarationSyntax>()
                   .Single(type => type.Identifier.ValueText == typeName);
    }

    /// <summary>
    /// Formats the field that declares the named variable with the named type as context under LF and CRLF, and asserts that the
    /// input is not reported as unsupported
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="variableName">A variable the target declares</param>
    /// <param name="typeName">The name of the context type</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertNotRefused(string inputWithLf, string variableName, string typeName)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var (_, unsupported) = await FormatWithOutcome(NormalizeLineEndings(inputWithLf, endOfLine), variableName, typeName);

            Assert.IsNull(unsupported, $"The input must not be refused under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Formats the field that declares the named variable with the named type as context under LF and CRLF, and asserts that the
    /// document is returned unchanged and reported as unsupported with the location of the given shape in the document
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="variableName">A variable the target declares</param>
    /// <param name="typeName">The name of the context type</param>
    /// <param name="shape">The text of the refused shape</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertRefused(string inputWithLf, string variableName, string typeName, string shape)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(inputWithLf, endOfLine);
            var (output, unsupported) = await FormatWithOutcome(text, variableName, typeName);

            Assert.AreEqual(text, output, $"The document must be returned unchanged under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.IsNotNull(unsupported, $"The input must be refused under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.AreEqual(text,
                            (await unsupported.Location.SourceTree.GetTextAsync(TestContext.CancellationToken)).ToString(),
                            "The location must be in the caller's syntax tree.");
            Assert.AreEqual(new TextSpan(text.IndexOf(shape, StringComparison.Ordinal), shape.Length),
                            unsupported.Location.SourceSpan,
                            $"The location must be the shape under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Formats the field that declares the named variable with the named type as context and returns the document's text and the
    /// reported unsupported outcome
    /// </summary>
    /// <param name="text">Document text</param>
    /// <param name="variableName">A variable the target declares</param>
    /// <param name="typeName">The name of the context type</param>
    /// <returns>The document's text after formatting, and the unsupported outcome or null</returns>
    private async Task<(string Output, UnsupportedSyntax Unsupported)> FormatWithOutcome(string text, string variableName, string typeName)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(text));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

            if (root == null)
            {
                throw new InvalidOperationException("Expected a syntax root.");
            }

            var result = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                      FindField(root, variableName),
                                                                                      FindType(root, typeName),
                                                                                      cancellationToken: TestContext.CancellationToken);

            return ((await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString(), result.Unsupported);
        }
    }

    /// <summary>
    /// Formats the field that declares the named variable with the named type as context through
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> under LF and CRLF, asserts the document's text after one
    /// pass, and that a second pass with the field that now declares the variable as target leaves it unchanged
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="expectedWithLf">Expected output with LF line endings</param>
    /// <param name="variableName">A variable the target declares</param>
    /// <param name="typeName">The name of the context type</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private Task AssertSplitsTarget(string inputWithLf, string expectedWithLf, string variableName, string typeName)
    {
        return AssertSplitsTarget(inputWithLf, expectedWithLf, variableName, typeName, _lineEndings);
    }

    /// <summary>
    /// Formats the field that declares the named variable with the named type as context through
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> under the given line endings, asserts the document's text
    /// after one pass, and that a second pass with the field that now declares the variable as target leaves it unchanged
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="expectedWithLf">Expected output with LF line endings</param>
    /// <param name="variableName">A variable the target declares</param>
    /// <param name="typeName">The name of the context type</param>
    /// <param name="lineEndings">The line endings to run under</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertSplitsTarget(string inputWithLf,
                                          string expectedWithLf,
                                          string variableName,
                                          string typeName,
                                          IEnumerable<string> lineEndings)
    {
        foreach (var endOfLine in lineEndings)
        {
            var expected = NormalizeLineEndings(expectedWithLf, endOfLine);
            var firstPass = await Format(NormalizeLineEndings(inputWithLf, endOfLine), variableName, typeName);

            Assert.AreEqual(expected, firstPass, $"Unexpected first pass under {DescribeLineEnding(endOfLine)} line endings.");

            var secondPass = await Format(firstPass, variableName, typeName);

            Assert.AreEqual(expected, secondPass, $"The second pass must not change the output under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Formats the field that declares the named variable with the named type as context
    /// </summary>
    /// <param name="text">Document text</param>
    /// <param name="variableName">A variable the target declares</param>
    /// <param name="typeName">The name of the context type</param>
    /// <returns>The document's text after formatting</returns>
    private async Task<string> Format(string text, string variableName, string typeName)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(text));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

            if (root == null)
            {
                throw new InvalidOperationException("Expected a syntax root.");
            }

            var result = (await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                       FindField(root, variableName),
                                                                                       FindType(root, typeName),
                                                                                       cancellationToken: TestContext.CancellationToken)).Output;

            return (await result.GetTextAsync(TestContext.CancellationToken)).ToString();
        }
    }

    #endregion // Methods
}