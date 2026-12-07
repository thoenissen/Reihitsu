using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Full-pipeline tests for an empty type declaration followed by a semicolon behind its closing brace: the semicolon goes,
/// whatever lies between it and the closing brace, and the braces become one semicolon behind the header where the
/// declaration's kind and C# version allow it
/// </summary>
[TestClass]
public class EmptyTypeDeclarationTrailingSemicolonTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that an empty struct, interface, record class, record struct, and positional record followed by a semicolon
    /// each become one semicolon behind the header
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-017")]
    public void EveryEmptyTypeKindFollowedByASemicolonBecomesOneSemicolon()
    {
        const string input = """
                             struct S
                             {
                             };

                             interface I
                             {
                             };

                             record class Q { };

                             record R(int Value)
                             {
                             };

                             record struct T(int Value)
                             {
                             };
                             """;
        const string expected = """
                                struct S;

                                interface I;

                                record class Q;

                                record R(int Value);

                                record struct T(int Value);
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that whitespace and a blank line between the closing brace and the semicolon go with the braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-017")]
    public void WhitespaceAndBlankLineBetweenClosingBraceAndSemicolonAreRemoved()
    {
        const string input = """
                             class A
                             {
                             } ;

                             class B
                             {
                             }

                             ;
                             """;
        const string expected = """
                                class A;

                                class B;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment behind the semicolon that follows the closing brace follows the new semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-017")]
    public void BlockCommentBehindTheSemicolonFollowsTheNewSemicolon()
    {
        const string input = """
                             class A
                             {
                             }; /* note */
                             """;
        const string expected = """
                                class A; /* note */
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an empty class followed by a semicolon and nested in another class becomes one semicolon behind its
    /// header, while the outer class keeps its braces
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-017")]
    public void NestedEmptyClassFollowedByASemicolonBecomesOneSemicolon()
    {
        const string input = """
                             class H
                             {
                                 class I
                                 {
                                 };
                             }
                             """;
        const string expected = """
                                class H
                                {
                                    class I;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two one-line empty classes with a semicolon behind their braces on one line become one semicolon
    /// declaration each, every one on a line of its own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-017")]
    public void TwoEmptyClassesFollowedBySemicolonsOnOneLineBecomeOneSemicolonEach()
    {
        const string input = """
                             class A { }; class B { };
                             """;
        const string expected = """
                                class A;
                                class B;
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that under C# 11, below the version of semicolon class declarations, an empty class followed by a semicolon
    /// keeps its braces and loses the semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public void EmptyClassFollowedByASemicolonKeepsItsBracesAndLosesTheSemicolonUnderCSharp11()
    {
        const string input = """
                             class A
                             {
                             };
                             """;
        const string expected = """
                                class A
                                {
                                }
                                """;

        AssertRuleResult(input, expected, new CSharpParseOptions(LanguageVersion.CSharp11));
    }

    /// <summary>
    /// Verifies that under C# 11, at or above the version of semicolon record declarations, an empty record followed by a
    /// semicolon becomes one semicolon behind the header
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-017")]
    public void EmptyRecordFollowedByASemicolonBecomesOneSemicolonUnderCSharp11()
    {
        const string input = """
                             record R
                             {
                             };
                             """;
        const string expected = """
                                record R;
                                """;

        AssertRuleResult(input, expected, new CSharpParseOptions(LanguageVersion.CSharp11));
    }

    /// <summary>
    /// Verifies that a line comment behind the closing brace, with the semicolon on the next line, does not keep the braces:
    /// the semicolon goes, and the comment follows the new semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-STRUCT-031")]
    public void LineCommentBetweenClosingBraceAndSemicolonFollowsTheNewSemicolon()
    {
        const string input = """
                             class A
                             {
                             } // note
                             ;
                             """;
        const string expected = """
                                class A; // note
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment on a line of its own between the closing brace and the semicolon does not keep the braces: the
    /// semicolon goes, and the comment stays on a line of its own behind the new semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-STRUCT-031")]
    public void CommentOnItsOwnLineBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon()
    {
        const string input = """
                             class A
                             {
                             }
                             // note
                             ;
                             """;
        const string expected = """
                                class A;

                                // note
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an empty <c>#if</c> block between the closing brace and the semicolon does not keep the braces: the
    /// semicolon goes, and the directives stay behind the new semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-STRUCT-031")]
    public void DirectiveBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon()
    {
        const string input = """
                             class A
                             {
                             }
                             #if X
                             #endif
                             ;
                             """;
        const string expected = """
                                class A;
                                #if X
                                #endif

                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that code a conditional directive excludes between the closing brace and the semicolon does not keep the
    /// braces: the semicolon goes, and the disabled text stays as written behind the new semicolon
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-STRUCT-031")]
    public void DisabledTextBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon()
    {
        const string input = """
                             class A
                             {
                             }
                             #if X
                             class B;
                             #endif
                             ;
                             """;
        const string expected = """
                                class A;
                                #if X
                                class B;
                                #endif

                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment between the closing brace and the semicolon does not keep the braces,
    /// whether the documentation mode parses it as documentation or as a comment: the semicolon goes, and the comment follows
    /// the new semicolon
    /// </summary>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow(DocumentationMode.None)]
    [DataRow(DocumentationMode.Parse)]
    [DataRow(DocumentationMode.Diagnose)]
    public void DocumentationCommentBetweenClosingBraceAndSemicolonFollowsTheNewSemicolon(DocumentationMode documentationMode)
    {
        const string input = """
                             class A
                             {
                             } /** note */;
                             """;
        const string expected = """
                                class A; /** note */
                                """;

        AssertRuleResult(input, expected, CSharpParseOptions.Default.WithDocumentationMode(documentationMode));
    }

    #endregion // Tests
}