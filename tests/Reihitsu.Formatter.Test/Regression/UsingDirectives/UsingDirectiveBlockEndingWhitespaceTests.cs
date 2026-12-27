using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.UsingDirectives;

/// <summary>
/// Full-pipeline tests that no line with only whitespace is left behind a using block when sorting makes a directive with a
/// comment the last one and the code behind the block stood on the line of the old last directive
/// </summary>
[TestClass]
public class UsingDirectiveBlockEndingWhitespaceTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that a single-line documentation comment behind the old last directive leads the type below an empty line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    [Requirement("FMT-DOC-001")]
    public void SingleLineDocumentationCommentBehindTheOldLastDirectiveLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Text; // l
                             using System.Linq; /// s
                             class C { int _a; }
                             """;
        const string expected = """
                                using System.Linq;
                                using System.Text; // l

                                /// s
                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for a delimited documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    [Requirement("FMT-DOC-001")]
    public void DelimitedDocumentationCommentBehindTheOldLastDirectiveLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Text; // l
                             using System.Linq; /** s */
                             class C { int _a; }
                             """;
        const string expected = """
                                using System.Linq;
                                using System.Text; // l

                                /** s */
                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for a type on the line of the old last directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void TypeBehindTheOldLastDirectiveLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Text; // l
                             using System.Linq; class C { int _a; }
                             """;
        const string expected = """
                                using System.Linq;
                                using System.Text; // l

                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for a type behind a block comment that moves with the old last directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void TypeBehindTheBlockCommentOfTheOldLastDirectiveLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Text; // l
                             using System.Linq; /* s */ class C { int _a; }
                             """;
        const string expected = """
                                using System.Linq; /* s */
                                using System.Text; // l

                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for a namespace on the line of the old last directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void NamespaceBehindTheOldLastDirectiveLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Text; // l
                             using System.Linq; namespace N { class C { int _a; } }
                             """;
        const string expected = """
                                using System.Linq;
                                using System.Text; // l

                                namespace N
                                {
                                    class C
                                    {
                                        int _a;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for a namespace behind a block comment that moves with the old last directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void NamespaceBehindTheBlockCommentOfTheOldLastDirectiveLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Text; // l
                             using System.Linq; /* s */ namespace N { class C { int _a; } }
                             """;
        const string expected = """
                                using System.Linq; /* s */
                                using System.Text; // l

                                namespace N
                                {
                                    class C
                                    {
                                        int _a;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the output when a block comment trails the directive that becomes the last one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    [Requirement("FMT-DOC-001")]
    public void BlockCommentBehindTheNewLastDirectiveLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Text; /* l */
                             using System.Linq; /// s
                             class C { int _a; }
                             """;
        const string expected = """
                                using System.Linq;
                                using System.Text; /* l */

                                /// s
                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the output when no space stands in front of the documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    [Requirement("FMT-DOC-001")]
    public void DocumentationCommentThatTouchesTheOldLastDirectiveLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Text; // l
                             using System.Linq;/// s
                             class C { int _a; }
                             """;
        const string expected = """
                                using System.Linq;
                                using System.Text; // l

                                /// s
                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}