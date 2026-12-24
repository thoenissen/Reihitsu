using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.UsingDirectives;

/// <summary>
/// Full-pipeline tests for two <c>///</c> comments that sorting using directives puts directly below each other
/// </summary>
[TestClass]
public class UsingDirectiveAdjacentDocumentationCommentTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that a blank line separates the comment behind a directive from the one that leads the next directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-USING-008")]
    [Requirement("FMT-PIPE-021")]
    public void CommentThatLeadsADirectiveIsSeparatedFromTheOneBehindTheDirectiveInFront()
    {
        // Arrange
        const string input = """
                             using System.Linq; /// linq
                             using System.IO;
                             /// text
                             using System.Text;

                             namespace N;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.IO;
                                using System.Linq; /// linq

                                /// text
                                using System.Text;

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line separates the comment behind an extern alias directive from the one that leads the new first
    /// using directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-USING-008")]
    [Requirement("FMT-PIPE-021")]
    public void CommentThatLeadsTheFirstDirectiveIsSeparatedFromTheOneBehindAnExternAlias()
    {
        // Arrange
        const string input = """
                             extern alias A; /// a
                             using System.Linq;
                             /// io
                             using System.IO;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                extern alias A; /// a

                                /// io
                                using System.IO;
                                using System.Linq;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line separates the comment behind the new last directive from the one that leads a namespace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    public void CommentThatLeadsANamespaceIsSeparatedFromTheOneBehindTheNewLastDirective()
    {
        // Arrange
        const string input = """
                             using System.Linq; /// linq
                             using System.IO;
                             /// n
                             namespace N;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.IO;
                                using System.Linq; /// linq

                                /// n
                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that lines that already form one comment in the source move together and get no blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-USING-006")]
    public void LinesOfOneCommentBehindADirectiveStayTogether()
    {
        // Arrange
        const string input = """
                             using System.Linq; /// linq
                             /// text
                             using System.Text;
                             using System.IO;

                             namespace N;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.IO;
                                using System.Linq; /// linq
                                /// text
                                using System.Text;

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}