using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for a delimited comment that starts on an earlier line than it ends and shares a gap with another comment
/// or with the assignment in front of a collection initializer
/// </summary>
[TestClass]
public class MultiLineGluedCommentBlankLineTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a multi-line comment between the <c>=</c> of a collection initializer assigned to a member and its opening
    /// brace stands behind an assignment operator, so the input is refused and returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-020")]
    public void MultiLineCommentBehindAssignmentGluedToCollectionInitializerBraceIsUnsupported()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var p = new P
                                             {
                                                 L =
                                                 /* x
                                                  */ {
                                                         1
                                                     }
                                             };
                                 }
                             }
                             """;

        AssertUnsupportedFor(AssignmentCommentReason, input, "/* x\n                     */");
    }

    /// <summary>
    /// Verifies that a multi-line comment between the <c>=</c> of a collection initializer assigned to a member and its opening
    /// brace, behind the author's blank line, stands behind an assignment operator, so the input is refused and returned
    /// unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-020")]
    public void MultiLineCommentBehindAssignmentAndBlankLineGluedToCollectionInitializerBraceIsUnsupported()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var p = new P
                                             {
                                                 L =

                                                 /* x
                                                  */ {
                                                         1
                                                     }
                                             };
                                 }
                             }
                             """;

        AssertUnsupportedFor(AssignmentCommentReason, input, "/* x\n                     */");
    }

    /// <summary>
    /// Verifies that a multi-line comment followed by a line comment on its last line is on its own line: the blank line of
    /// a comment is inserted above it, and the blank line between it and the closing brace is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-011")]
    [Requirement("FMT-BLANK-020")]
    public void SeparatesMultiLineCommentEndingInLineCommentAndRemovesBlankLineBeforeClosingBrace()
    {
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     a++;
                                     /* x
                                      */ // c

                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;

                                        /* x
                                         */ // c
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}