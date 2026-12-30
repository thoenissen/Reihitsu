using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.DocumentationComments;

/// <summary>
/// Full-pipeline tests for a documentation comment that documents a declaration and is written behind an opening brace, behind
/// an earlier comment, or behind a removed semicolon: it starts its own line, whichever form it has
/// </summary>
[TestClass]
public class DocumentationCommentThatDocumentsADeclarationTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example of FMT-DOC-001 for a delimited comment behind the opening brace of a type, at the end of the
    /// brace's line and with the documented member behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-001")]
    public void DelimitedCommentBehindATypesOpeningBraceStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             { /** doc */
                                 void M()
                                 {
                                 }
                             }

                             class D { /** d */ int A; /** e */ int B; }
                             """;
        const string expected = """
                                class C
                                {
                                    /** doc */
                                    void M()
                                    {
                                    }
                                }

                                class D
                                {
                                    /** d */ int A;

                                    /** e */ int B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-DOC-001 for a comment between a type's closing brace and the semicolon that is removed: it
    /// documents the type behind the semicolon and starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-DOC-015")]
    public void CommentInFrontOfARemovedSemicolonMovesToTheTypeBehindIt()
    {
        // Arrange
        const string input = """
                             class A
                             {
                                 int _a;
                             } /** x */ ;

                             class E
                             {
                                 int _e;
                             }
                             """;
        const string expected = """
                                class A
                                {
                                    int _a;
                                }

                                /** x */
                                class E
                                {
                                    int _e;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of FMT-DOC-001: a comment behind a field stays when an ordinary comment stands between it and
    /// the documentation comment of the next field, and a comment in front of a namespace stays behind the brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-DOC-003")]
    public void CommentDetachedByAnOrdinaryCommentAndCommentInFrontOfANamespaceStay()
    {
        // Arrange
        const string input = """
                             namespace N
                             { /** n */
                                 namespace O
                                 {
                                     class C
                                     {
                                         int _a; /// a

                                         // note
                                         /// b
                                         int _b;
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment behind a field stays, in both forms, when a directive stands between it and the documentation
    /// comment of the next field
    /// </summary>
    /// <param name="comment">The comment behind the field</param>
    [TestMethod]
    [DataRow("/// a", DisplayName = "Single-line comment")]
    [DataRow("/** a */", DisplayName = "Delimited comment")]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-DOC-003")]
    public void CommentDetachedByADirectiveStays(string comment)
    {
        // Arrange
        var input = $$"""
                      class C
                      {
                          int _a; {{comment}}
                      #pragma warning disable CS0618
                          /// b
                          int _b;
                      }
                      """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the example of FMT-DOC-002 for delimited comments behind an earlier comment, at the end of the line and with
    /// the declaration behind them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-002")]
    public void EachDelimitedCommentBehindAnEarlierCommentStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /* a */ /** b */
                                 int A;

                                 /** c */ /** d */
                                 int B;

                                 /* e */ /** f */ int D; /** g */ /** h */ int E;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /* a */
                                    /** b */
                                    int A;

                                    /** c */
                                    /** d */
                                    int B;

                                    /* e */
                                    /** f */ int D;

                                    /** g */
                                    /** h */ int E;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of FMT-DOC-002: in front of a using directive and of a statement, a documentation comment
    /// documents nothing and stays behind the earlier comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-002")]
    [Requirement("FMT-DOC-003")]
    public void CommentBehindAnEarlierCommentStaysInFrontOfAUsingDirectiveAndAStatement()
    {
        // Arrange
        const string input = """
                             /* banner */ /// license
                             using System;

                             class C
                             {
                                 void M(int a)
                                 {
                                     a++;

                                     /* b */ /** c */
                                     a++;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the other side of FMT-BREAK-003: a delimited comment behind a type's opening brace that documents the member
    /// behind it leaves the brace's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-003")]
    [Requirement("FMT-DOC-001")]
    public void OpeningBraceEndsItsLineInFrontOfADocumentedMember()
    {
        // Arrange
        const string input = """
                             class C
                             { /** a */
                                 int _a;
                             }

                             class D { /** b */ int _b; }
                             """;
        const string expected = """
                                class C
                                {
                                    /** a */
                                    int _a;
                                }

                                class D
                                {
                                    /** b */ int _b;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of FMT-BREAK-038: in an enum written comma-first, the comments behind the commas document the
    /// members and start their own lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-038")]
    [Requirement("FMT-DOC-001")]
    public void CommentsBehindLeadingCommasOfAnEnumStartTheirOwnLines()
    {
        // Arrange
        const string input = """
                             enum E
                             {
                                 A
                                 , /** x */ B
                                 , /// y
                                 D
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,

                                    /** x */ B,

                                    /// y
                                    D
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the example of FMT-INDENT-006: a documentation comment behind a type's brace takes the column of the
    /// re-indented member, and one behind a method's brace stays behind the brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-006")]
    public void MovedCommentTakesTheColumnOfTheMemberWhileACommentOfABlockStays()
    {
        // Arrange
        const string input = """
                             public class C
                             { /** Doc */
                                     public string Description { get; set; }

                                 void M(int a)
                                 { /** note */
                                         a++;
                                 }
                             }
                             """;
        const string expected = """
                                public class C
                                {
                                    /** Doc */
                                    public string Description { get; set; }

                                    void M(int a)
                                    { /** note */
                                        a++;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an ordinary comment behind a type's opening brace stays there, while the delimited documentation comment
    /// behind it starts the next line without a blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-002")]
    [Requirement("FMT-BREAK-003")]
    public void CommentBehindAnOrdinaryCommentBehindTheBraceStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             { /* a */ /** b */ int A; }
                             """;
        const string expected = """
                                class C
                                { /* a */
                                    /** b */ int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that three delimited comments in front of one member stand on three lines without a blank line between them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-002")]
    public void EachOfThreeCommentsStartsItsOwnLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int A; /** a */ /** b */ /** c */ int B;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int A;

                                    /** a */
                                    /** b */
                                    /** c */ int B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited comment detached by an ordinary comment stays behind the field in front, together with that
    /// comment, while the documentation comment behind them starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-002")]
    [Requirement("FMT-DOC-003")]
    public void CommentsInFrontOfADetachingCommentStayWhileTheOneBehindItMoves()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int A; /** c */ /* x */ /** d */ int B;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int A; /** c */ /* x */

                                    /** d */ int B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an ordinary comment that only follows the documentation comment detaches nothing: the documentation
    /// comment documents the next field and starts its own line with that comment behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-001")]
    public void OrdinaryCommentBehindTheCommentMovesWithIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int A; /** c */ // x
                                 int B;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int A;

                                    /** c */ // x
                                    int B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment behind the opening brace of every kind of type starts its own line and takes the column of the
    /// member it documents, whether the member stands on the next line, behind a blank line, or behind the comment
    /// </summary>
    /// <param name="header">The type's header</param>
    /// <param name="behind">The text between the comment and the member</param>
    [TestMethod]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-BREAK-003")]
    [DataRow("class C", "\n    ")]
    [DataRow("class C", " ")]
    [DataRow("struct C", "\n    ")]
    [DataRow("struct C", " ")]
    [DataRow("interface C", "\n    ")]
    [DataRow("interface C", " ")]
    [DataRow("record C", "\n    ")]
    [DataRow("record C", " ")]
    [DataRow("record struct C", "\n    ")]
    [DataRow("record struct C", " ")]
    public void CommentBehindTheOpeningBraceOfEveryKindOfTypeStartsItsOwnLine(string header, string behind)
    {
        // Act & Assert
        AssertRuleResult($"{header}\n{{ /** a */{behind}int P {{ get; set; }}\n}}", $"{header}\n{{\n    /** a */{behind}int P {{ get; set; }}\n}}");
    }

    /// <summary>
    /// Verifies that both forms of a comment behind a field start their own line in front of every kind of member on one line they document,
    /// and of one behind an attribute or a modifier
    /// </summary>
    /// <param name="member">The documented member, formatted</param>
    [TestMethod]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-BLANK-012")]
    [DataRow("int _b;")]
    [DataRow("const int B = 1;")]
    [DataRow("int B { get; set; }")]
    [DataRow("int B => 1;")]
    [DataRow("int this[int i] => i;")]
    [DataRow("event System.Action B;")]
    [DataRow("delegate void B();")]
    [DataRow("[System.Obsolete]\n    int _b;")]
    [DataRow("public int _b;")]
    public void CommentBehindAFieldStartsItsOwnLineInFrontOfAMemberWithoutABlock(string member)
    {
        AssertCommentBehindAFieldStartsItsOwnLine(member);
    }

    /// <summary>
    /// Verifies that both forms of a comment behind a field start their own line in front of every kind of member over several lines they
    /// document
    /// </summary>
    /// <param name="member">The documented member, formatted</param>
    [TestMethod]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-BLANK-012")]
    [DataRow("void B()\n    {\n        B();\n    }")]
    [DataRow("C()\n    {\n        _a = 1;\n    }")]
    [DataRow("~C()\n    {\n        _a = 1;\n    }")]
    [DataRow("public static C operator +(C a, C b)\n    {\n        return a;\n    }")]
    [DataRow("class D\n    {\n        int _d;\n    }")]
    [DataRow("enum D\n    {\n        A\n    }")]
    public void CommentBehindAFieldStartsItsOwnLineInFrontOfAMemberWithABlock(string member)
    {
        AssertCommentBehindAFieldStartsItsOwnLine(member);
    }

    /// <summary>
    /// Asserts that both forms of a comment behind a field start their own line in front of the member
    /// </summary>
    /// <param name="member">The documented member, formatted</param>
    private static void AssertCommentBehindAFieldStartsItsOwnLine(string member)
    {
        foreach (var comment in new[] { "/** d */", "/// d" })
        {
            AssertRuleResult($"class C\n{{\n    int _a; {comment}\n    {member}\n}}", $"class C\n{{\n    int _a;\n\n    {comment}\n    {member}\n}}");
        }
    }

    #endregion // Tests
}