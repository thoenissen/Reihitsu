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
    /// Verifies that a member terminator below a stray documentation comment that the author indented deeper than its
    /// continuation column takes that column, as it does below a single-line comment. An expression-bodied property carries
    /// the comment, because a comment in front of a statement's semicolon makes the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-002")]
    public void OverIndentedMemberTerminatorBelowStrayDocumentationCommentTakesContinuationColumn()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /// stray
                                         ;
                             }
                             """;
        const string expected = """
                                public class C
                                {
                                    public int M => 1 /// stray
                                        ;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member terminator below a stray documentation comment keeps its indentation. An expression-bodied
    /// property carries the comment, because a comment in front of a variable declaration's or a statement's semicolon makes
    /// the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-001")]
    public void KeepsMemberTerminatorIndentationBelowStrayDocumentationComment()
    {
        const string input = """
                             public class C
                             {
                                 private int Value => 1 /// stray
                                     ;
                             }
                             """;

        AssertRuleResult(input);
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
    /// Verifies that a member terminator below a stray documentation comment that follows a two-line block comment keeps
    /// its indentation
    /// </summary>
    [TestMethod]
    public void KeepsMemberTerminatorIndentationBelowStrayDocumentationCommentBehindTwoLineBlockComment()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /* a
                                 b */ /// stray
                                     ;
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a member terminator below a two-line stray documentation comment keeps its indentation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-001")]
    public void KeepsMemberTerminatorIndentationBelowTwoLineStrayDocumentationComment()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /// a
                                 /// b
                                     ;
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example: the whitespace in front of a stray documentation comment and the whitespace
    /// behind it, which is the indentation of the terminator on the next line, are both kept
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-001")]
    public void KeepsWhitespaceInFrontOfAndBehindStrayDocumentationComment()
    {
        const string input = """
                             delegate void D()    /// stray
                                 ;
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a tab-indented member terminator below a stray documentation comment keeps its indentation, with the
    /// tabs expanded to spaces as everywhere else
    /// </summary>
    [TestMethod]
    public void KeepsTabIndentedMemberTerminatorBelowStrayDocumentationCommentAsSpaces()
    {
        const string input = "public class C\n{\n    public int M => 1 /// stray\n\t\t;\n}";
        const string expected = """
                                public class C
                                {
                                    public int M => 1 /// stray
                                        ;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member terminator separated from a stray documentation comment by a blank line keeps its
    /// indentation once the blank line is removed
    /// </summary>
    [TestMethod]
    public void KeepsMemberTerminatorIndentationWhenBlankLineFollowsStrayDocumentationComment()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /// stray

                                     ;
                             }
                             """;
        const string expected = """
                                public class C
                                {
                                    public int M => 1 /// stray
                                        ;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member terminator keeps its indentation when a conditional directive sits between a stray
    /// documentation comment and the terminator
    /// </summary>
    [TestMethod]
    public void KeepsMemberTerminatorIndentationWhenDirectiveFollowsStrayDocumentationComment()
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

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a member terminator keeps its indentation when disabled text sits between a stray documentation
    /// comment and the terminator
    /// </summary>
    [TestMethod]
    public void KeepsMemberTerminatorIndentationWhenDisabledTextFollowsStrayDocumentationComment()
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

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the gap between a block comment and a terminator on the line below a stray documentation comment is
    /// kept, because the gap between the property's expression and the terminator holds the line break that ends the
    /// documentation comment, as it is kept below a single-line comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-001")]
    public void KeepsGapBetweenBlockCommentAndMemberTerminatorBelowStrayDocumentationComment()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /// stray
                                     /* b */ ;
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the gap between a delimited documentation comment and a member terminator on the same line is still
    /// removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-014")]
    public void RemovesGapBetweenDelimitedDocumentationCommentAndMemberTerminatorOnSameLine()
    {
        const string input = """
                             public class C
                             {
                                 public int M => 1 /** a */ ;
                             }
                             """;
        const string expected = """
                                public class C
                                {
                                    public int M => 1 /** a */;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}