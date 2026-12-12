using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the members of an enum: every member starts its own line, the comma and a comment behind it stay
/// on the member's line, a line break inside a multi-line comment does not count, a documentation comment behind a comma
/// keeps the line and the blank line the documentation-comment phase gives it, disabled text stays as written, and a comma
/// that starts a line between two members moves behind the member in front of it (FMT-BREAK-065, FMT-BREAK-038)
/// </summary>
[TestClass]
public class EnumMemberLineStartTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the requirement's first example: members on one line each start their own line, also in an enum nested in a
    /// type, where the blank line the author wrote between two members stays
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    public void RequirementExampleEveryEnumMemberStartsItsOwnLine()
    {
        const string input = """
                             enum E{A,B,C}

                             class C
                             {
                                 enum F { A, B,

                                     C }
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B,
                                    C
                                }

                                class C
                                {
                                    enum F
                                    {
                                        A,
                                        B,

                                        C
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the requirement's second example: members with values and attribute lists, a comment behind and in front of a
    /// comma, an end-of-line comment behind a comma, and a member behind a value wrapped at a binary operator; the attribute
    /// list of a member behind a comma and the member itself start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    [Requirement("FMT-BREAK-027")]
    public void RequirementExampleValuesAttributeListsAndCommentsAroundCommas()
    {
        const string input = """
                             using System;

                             enum E
                             {
                                 A = 1, [Obsolete] B = 2, /* c */ C = 4, // d
                                 D = A
                                     | B, F /* e */, G
                             }
                             """;
        const string expected = """
                                using System;

                                enum E
                                {
                                    A = 1,
                                    [Obsolete]
                                    B = 2, /* c */
                                    C = 4, // d
                                    D = A
                                        | B,
                                    F /* e */,
                                    G
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the requirement's third example: a line break inside a multi-line comment does not count, so the member behind
    /// a multi-line comment that starts on the line of the comma in front of it starts a new line, while a member behind a
    /// single-line or multi-line comment that starts its own line keeps that line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    public void RequirementExampleLineBreakInsideAMultiLineCommentDoesNotCount()
    {
        const string input = """
                             enum E
                             {
                                 A, /* x
                                 y */ B,
                                 /* c */ C,
                                 /* u
                                 v */ D
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A, /* x
                                    y */
                                    B,
                                    /* c */ C,
                                    /* u
                                    v */ D
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the requirement's fourth example: in the documentation modes that parse documentation, a delimited
    /// documentation comment behind the comma goes onto a line of its own with a blank line above it, and the member behind it
    /// keeps its line
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    public void RequirementExampleDocumentationCommentBehindTheCommaKeepsItsBlankLine(DocumentationMode documentationMode)
    {
        const string input = """
                             enum E
                             {
                                 A, /** d */ B
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,

                                    /** d */ B
                                }
                                """;

        AssertRuleResult(input, expected, CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies the requirement's fifth example: the members in an inactive branch are disabled text and stay on their line,
    /// while the members of the code start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    public void RequirementExampleMembersOfAnInactiveBranchStayAsWritten()
    {
        const string input = """
                             enum E
                             {
                                 A, B,
                             #if X
                                 C, D,
                             #endif
                                 F
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B,
                                #if X
                                    C, D,
                                #endif
                                    F
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the members of an active conditional branch are members of the code and start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    public void MembersOfAnActiveBranchStartTheirOwnLines()
    {
        const string input = """
                             enum E
                             {
                                 A, B,
                             #if !X
                                 C, D,
                             #endif
                                 F
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B,
                                #if !X
                                    C,
                                    D,
                                #endif
                                    F
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that members between two pragma directives start their own lines, and the directives keep their lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    public void MembersBetweenPragmaDirectivesStartTheirOwnLines()
    {
        const string input = """
                             enum E
                             {
                                 A,
                             #pragma warning disable CS0618
                                 B, C,
                             #pragma warning restore CS0618
                                 D
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                #pragma warning disable CS0618
                                    B,
                                    C,
                                #pragma warning restore CS0618
                                    D
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that members in front of and inside a region start their own lines, and that the line break inserted between
    /// two members writes no blank line, while the region keeps the blank lines around its directives
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    public void MembersAroundARegionStartTheirOwnLines()
    {
        const string input = """
                             enum E
                             {
                                 A, B,
                                 #region R
                                 C, D
                                 #endregion
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B,

                                    #region R

                                    C,
                                    D

                                    #endregion // R
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an end-of-line comment behind the last member stays behind it when that member starts a new line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    public void EndOfLineCommentBehindTheLastMemberMovesWithIt()
    {
        const string input = """
                             enum E
                             {
                                 A, B // c
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B // c
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the last member behind a comma starts its own line when its removed trailing comma carried an end-of-line
    /// comment, which stays behind the last member
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    public void LastMemberWithARemovedTrailingCommaStartsItsOwnLine()
    {
        const string input = """
                             enum E
                             {
                                 A, B, // c
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B // c
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the attribute lists of a member behind a comma no longer stay behind that comma: each attribute list and
    /// the member start their own lines, as for the first member
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    [Requirement("FMT-BREAK-027")]
    public void AttributeListsOfAMemberBehindACommaStartTheirOwnLines()
    {
        const string input = """
                             using System;

                             enum E { [Obsolete] A, [Obsolete][CLSCompliant(false)] B, C }
                             """;
        const string expected = """
                                using System;

                                enum E
                                {
                                    [Obsolete]
                                    A,
                                    [Obsolete]
                                    [CLSCompliant(false)]
                                    B,
                                    C
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the boundaries of the member count: a single member, whose gap is the opening brace's, and two members, of
    /// which the second starts its own line
    /// </summary>
    /// <param name="input">The enum, written on one line</param>
    /// <param name="expected">The expected output</param>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    [DataRow("enum E{A}", "enum E\n{\n    A\n}", DisplayName = "One member")]
    [DataRow("enum E{A,B}", "enum E\n{\n    A,\n    B\n}", DisplayName = "Two members")]
    public void OneAndTwoMembersStartTheirOwnLines(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the members of an enum start their own lines whatever holds the enum: a file with top-level statements, a
    /// block namespace, a file-scoped namespace, a struct, a record, a record struct, and an interface, and also for members
    /// with an underlying type and values that hold operators
    /// </summary>
    /// <param name="input">The source</param>
    /// <param name="expected">The expected output</param>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    [DataRow("System.Console.WriteLine();\n\nenum E { A, B, C }", "System.Console.WriteLine();\n\nenum E\n{\n    A,\n    B,\n    C\n}", DisplayName = "Top-level statements")]
    [DataRow("namespace N { enum E { A, B, C } }", "namespace N\n{\n    enum E\n    {\n        A,\n        B,\n        C\n    }\n}", DisplayName = "Block namespace")]
    [DataRow("namespace N;\n\nenum E { A, B, C }", "namespace N;\n\nenum E\n{\n    A,\n    B,\n    C\n}", DisplayName = "File-scoped namespace")]
    [DataRow("struct S { enum E { A, B, C } }", "struct S\n{\n    enum E\n    {\n        A,\n        B,\n        C\n    }\n}", DisplayName = "Struct")]
    [DataRow("record R { enum E { A, B, C } }", "record R\n{\n    enum E\n    {\n        A,\n        B,\n        C\n    }\n}", DisplayName = "Record")]
    [DataRow("record struct T { enum E { A, B, C } }", "record struct T\n{\n    enum E\n    {\n        A,\n        B,\n        C\n    }\n}", DisplayName = "Record struct")]
    [DataRow("interface I { enum E { A, B, C } }", "interface I\n{\n    enum E\n    {\n        A,\n        B,\n        C\n    }\n}", DisplayName = "Interface")]
    [DataRow("enum E : byte { A = 0x1, B = A << 1, C = A | B }", "enum E : byte\n{\n    A = 0x1,\n    B = A << 1,\n    C = A | B\n}", DisplayName = "Underlying type and values")]
    public void MembersStartTheirOwnLinesInEveryParent(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that in the documentation mode <c>None</c> a delimited comment behind the comma trails the comma, and the member
    /// behind it starts a new line behind the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    public void DelimitedCommentBehindTheCommaTrailsItInDocumentationModeNone()
    {
        const string input = """
                             enum E
                             {
                                 A, /** d */ B
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A, /** d */
                                    B
                                }
                                """;

        AssertRuleResult(input, expected, CreateParseOptions(DocumentationMode.None));
    }

    /// <summary>
    /// Verifies that in the documentation modes that parse documentation, a delimited documentation comment behind the comma in
    /// front of a member's attribute list goes onto a line of its own in front of that list, so it keeps documenting the
    /// member, and the member and the member behind it start their own lines
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    public void DocumentationCommentInFrontOfAnAttributeListBehindTheCommaKeepsDocumentingItsMember(DocumentationMode documentationMode)
    {
        const string input = """
                             enum E
                             {
                                 A, /** d */ [System.Obsolete] B, C
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,

                                    /** d */ [System.Obsolete]
                                    B,
                                    C
                                }
                                """;

        AssertRuleResult(input, expected, CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies that in the documentation mode <c>None</c> a delimited comment behind the comma in front of a member's attribute
    /// list trails the comma, and the attribute list, the member, and the member behind it start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    [Requirement("FMT-BREAK-027")]
    public void DelimitedCommentInFrontOfAnAttributeListTrailsTheCommaInDocumentationModeNone()
    {
        const string input = """
                             enum E
                             {
                                 A, /** d */ [System.Obsolete] B, C
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A, /** d */
                                    [System.Obsolete]
                                    B,
                                    C
                                }
                                """;

        AssertRuleResult(input, expected, CreateParseOptions(DocumentationMode.None));
    }

    /// <summary>
    /// Verifies that in the documentation modes that parse documentation, a single-line documentation comment behind the comma
    /// goes onto a line of its own with a blank line above it and keeps documenting the member below it
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    public void SingleLineDocumentationCommentBehindTheCommaLeadsTheMemberBelowIt(DocumentationMode documentationMode)
    {
        const string input = """
                             enum E
                             {
                                 A, /// d
                                 B
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,

                                    /// d
                                    B
                                }
                                """;

        AssertRuleResult(input, expected, CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies that in the documentation mode <c>None</c> a single-line comment of documentation syntax behind the comma ends
    /// the member's line, and the member below it keeps its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-065")]
    public void SingleLineDocumentationSyntaxBehindTheCommaStaysInDocumentationModeNone()
    {
        const string input = """
                             enum E
                             {
                                 A, /// d
                                 B
                             }
                             """;

        AssertRuleResult(input, null, CreateParseOptions(DocumentationMode.None));
    }

    /// <summary>
    /// Verifies the requirement's enum example: between the members of an enum, a comma that starts a line moves behind the
    /// member in front of it, a comment behind it goes with it, and the member behind it starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-038")]
    [Requirement("FMT-BREAK-065")]
    public void RequirementExampleLeadingCommasBetweenEnumMembersEndTheMembersLine()
    {
        const string input = """
                             enum E
                             {
                                 A
                                 , B
                                 , // c
                                 C
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B, // c
                                    C
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that in the documentation modes that parse documentation, a delimited documentation comment behind an enum
    /// comma that starts a line goes onto a line of its own in front of the member behind the comma, with a blank line above
    /// it, as for the same code written comma-last
    /// </summary>
    /// <param name="documentationMode">The documentation mode the input is parsed with</param>
    [TestMethod]
    [Requirement("FMT-BREAK-038")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.Diagnose, DisplayName = "Diagnose")]
    public void DocumentationCommentBehindALeadingEnumCommaLeadsTheMember(DocumentationMode documentationMode)
    {
        const string input = """
                             enum E
                             {
                                 A
                                 , /** d */ B
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,

                                    /** d */ B
                                }
                                """;

        AssertRuleResult(input, expected, CreateParseOptions(documentationMode));
    }

    /// <summary>
    /// Verifies that in the documentation mode <c>None</c> a delimited comment behind an enum comma that starts a line moves
    /// with the comma, and the member behind it starts a new line behind the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-038")]
    [Requirement("FMT-BREAK-065")]
    public void DelimitedCommentBehindALeadingEnumCommaMovesWithItInDocumentationModeNone()
    {
        const string input = """
                             enum E
                             {
                                 A
                                 , /** d */ B
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A, /** d */
                                    B
                                }
                                """;

        AssertRuleResult(input, expected, CreateParseOptions(DocumentationMode.None));
    }

    /// <summary>
    /// Verifies that a trailing comma that starts a line and stays in front of a conditional directive moves behind the last
    /// member, and the members in front of it start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-038")]
    public void LeadingTrailingCommaKeptInFrontOfAConditionalDirectiveMovesBehindTheLastMember()
    {
        const string input = """
                             enum E
                             {
                                 A
                                 , B
                                 ,
                             #if X
                                 C,
                             #endif
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B,
                                #if X
                                    C,
                                #endif
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a trailing comma that starts a line without a conditional directive behind it is removed, and the members
    /// keep one line each
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-038")]
    public void LeadingTrailingCommaWithoutADirectiveIsRemoved()
    {
        const string input = """
                             enum E
                             {
                                 A
                                 , B
                                 ,
                             }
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

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the parse options of a fixture with the given documentation mode
    /// </summary>
    /// <param name="documentationMode">The documentation mode</param>
    /// <returns>The parse options</returns>
    private static CSharpParseOptions CreateParseOptions(DocumentationMode documentationMode)
    {
        return CSharpParseOptions.Default.WithDocumentationMode(documentationMode);
    }

    #endregion // Methods
}