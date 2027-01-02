using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Regression tests for the whitespace in front of a token that follows a stray documentation comment written behind
/// the previous token. The documentation comment ends its line, so that whitespace is the token's indentation and not
/// a same-line gap.
/// </summary>
[TestClass]
public class StrandedDocumentationTokenSpacingTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a closing bracket below a stray documentation comment behind an attribute argument list gets the
    /// column it gets below a single-line comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-002")]
    public void ClosingBracketBelowStrayDocumentationCommentBehindAttributeArgumentsIsPlacedAsBelowSingleLineComment()
    {
        const string input = """
                             public class C
                             {
                                 [System.Obsolete("x") /// stray
                                 ]
                                 public int P { get; set; }
                             }
                             """;
        const string expected = """
                                public class C
                                {
                                    [System.Obsolete("x") /// stray
                                     ]
                                    public int P { get; set; }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a stray documentation comment in front of an over-indented member terminator is refused, because a comment
    /// in front of the <c>;</c> of a declaration is unsupported, and that the input is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void StrayDocumentationCommentInFrontOfAnOverIndentedMemberTerminatorIsRefused()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /// stray
                                         ;
                             }
                             """;

        AssertUnsupportedFor(DeclarationSemicolonCommentReason, input, "/// stray");
    }

    /// <summary>
    /// Verifies that a stray documentation comment in front of a member terminator is refused, because a comment in front of
    /// the <c>;</c> of a declaration is unsupported, and that the input is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void StrayDocumentationCommentInFrontOfAMemberTerminatorIsRefused()
    {
        const string input = """
                             public class C
                             {
                                 private int Value => 1 /// stray
                                     ;
                             }
                             """;

        AssertUnsupportedFor(DeclarationSemicolonCommentReason, input, "/// stray");
    }

    /// <summary>
    /// Verifies that a closing parenthesis below a stray documentation comment is aligned with the first argument, as it
    /// is below a single-line comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-002")]
    public void ClosingParenthesisBelowStrayDocumentationCommentIsAlignedWithFirstArgument()
    {
        const string input = """
                             public class C
                             {
                                 public void M()
                                 {
                                     System.Math.Abs(1 /// stray
                                         );
                                 }
                             }
                             """;
        const string expected = """
                                public class C
                                {
                                    public void M()
                                    {
                                        System.Math.Abs(1 /// stray
                                                        );
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member access dot below a stray documentation comment is aligned behind its receiver, as it is
    /// below a single-line comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-002")]
    public void MemberAccessDotBelowStrayDocumentationCommentIsAlignedBehindReceiver()
    {
        const string input = """
                             public class C
                             {
                                 public string M()
                                 {
                                     return this /// stray
                                         .ToString();
                                 }
                             }
                             """;
        const string expected = """
                                public class C
                                {
                                    public string M()
                                    {
                                        return this /// stray
                                               .ToString();
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a two-line block comment and a stray documentation comment in front of a member terminator are refused,
    /// because a comment in front of the <c>;</c> of a declaration is unsupported, and that the input is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void BlockAndStrayDocumentationCommentInFrontOfAMemberTerminatorAreRefused()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /* a
                                 b */ /// stray
                                     ;
                             }
                             """;

        AssertUnsupportedFor(DeclarationSemicolonCommentReason, input, "/* a\n    b */");
    }

    /// <summary>
    /// Verifies that a two-line stray documentation comment in front of a member terminator is refused, because a comment in
    /// front of the <c>;</c> of a declaration is unsupported, that the input is returned unchanged, and that the location spans
    /// both lines of the comment, which the parser reads as one documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void TwoLineStrayDocumentationCommentInFrontOfAMemberTerminatorIsRefused()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /// a
                                 /// b
                                     ;
                             }
                             """;

        AssertUnsupportedFor(DeclarationSemicolonCommentReason, input, "/// a\n    /// b");
    }

    /// <summary>
    /// Verifies the specification example: the whitespace in front of a stray documentation comment and the whitespace
    /// behind it, which is the indentation of the chain link on the next line, are both kept
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-001")]
    public void KeepsWhitespaceInFrontOfAndBehindStrayDocumentationComment()
    {
        const string input = """
                             class C
                             {
                                 string M(object o)
                                 {
                                     return o    /// stray
                                            .ToString();
                                 }
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a stray documentation comment in front of a tab-indented member terminator is refused, because a comment
    /// in front of the <c>;</c> of a declaration is unsupported, and that the input is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void StrayDocumentationCommentInFrontOfATabIndentedMemberTerminatorIsRefused()
    {
        const string input = "public class C\n{\n    public int M => 1 /// stray\n\t\t;\n}";

        AssertUnsupportedFor(DeclarationSemicolonCommentReason, input, "/// stray");
    }

    /// <summary>
    /// Verifies that a stray documentation comment and a blank line in front of a member terminator are refused, because a
    /// comment in front of the <c>;</c> of a declaration is unsupported, and that the input is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void StrayDocumentationCommentAndABlankLineInFrontOfAMemberTerminatorAreRefused()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /// stray

                                     ;
                             }
                             """;

        AssertUnsupportedFor(DeclarationSemicolonCommentReason, input, "/// stray");
    }

    /// <summary>
    /// Verifies that a stray documentation comment and a conditional directive in front of a member terminator are refused,
    /// because a comment in front of the <c>;</c> of a declaration is unsupported, and that the input is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void StrayDocumentationCommentAndADirectiveInFrontOfAMemberTerminatorAreRefused()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /// stray
                             #if DEBUG
                             #endif
                                     ;
                             }
                             """;

        AssertUnsupportedFor(DeclarationSemicolonCommentReason, input, "/// stray");
    }

    /// <summary>
    /// Verifies that a stray documentation comment and disabled text in front of a member terminator are refused, because a
    /// comment in front of the <c>;</c> of a declaration is unsupported, and that the input is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void StrayDocumentationCommentAndDisabledTextInFrontOfAMemberTerminatorAreRefused()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /// stray
                             #if NEVER
                                 + 2
                             #endif
                                     ;
                             }
                             """;

        AssertUnsupportedFor(DeclarationSemicolonCommentReason, input, "/// stray");
    }

    /// <summary>
    /// Verifies that a stray documentation comment and a block comment in front of a member terminator are refused, because a
    /// comment in front of the <c>;</c> of a declaration is unsupported, and that the input is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void StrayDocumentationCommentAndABlockCommentInFrontOfAMemberTerminatorAreRefused()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /// stray
                                     /* b */ ;
                             }
                             """;

        AssertUnsupportedFor(DeclarationSemicolonCommentReason, input, "/// stray");
    }

    /// <summary>
    /// Verifies that a delimited documentation comment in front of a member terminator on its line is refused, because a
    /// comment in front of the <c>;</c> of a declaration is unsupported, and that the input is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void DelimitedDocumentationCommentInFrontOfAMemberTerminatorIsRefused()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /** a */ ;
                             }
                             """;

        AssertUnsupportedFor(DeclarationSemicolonCommentReason, input, "/** a */");
    }

    #endregion // Methods
}