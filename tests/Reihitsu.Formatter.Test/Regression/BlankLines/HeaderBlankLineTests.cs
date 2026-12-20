using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.BlankLines;

/// <summary>
/// Full-pipeline tests for the blank line behind the using block of the file, a namespace, or a file-scoped namespace,
/// and behind the head of a file-scoped namespace
/// </summary>
[TestClass]
public class HeaderBlankLineTests : FormatterTestsBase
{
    #region Methods

    #region Using block

    /// <summary>
    /// Verifies the spec example: the using block of the file and the using block of a namespace are each followed by a
    /// blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-023")]
    public void UsingBlocksOfFileAndNamespaceAreFollowedByBlankLine()
    {
        // Arrange
        const string input = """
                             using System;
                             namespace N
                             {
                                 using System.Text;
                                 class C
                                 {
                                     StringBuilder _b;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                namespace N
                                {
                                    using System.Text;

                                    class C
                                    {
                                        StringBuilder _b;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a top-level statement behind the using block is separated from it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-023")]
    public void TopLevelStatementBehindUsingBlockIsSeparated()
    {
        // Arrange
        const string input = """
                             using System;
                             Console.WriteLine();
                             """;
        const string expected = """
                                using System;

                                Console.WriteLine();
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a file attribute list behind the using block is separated from it, while the type behind the attribute
    /// list keeps its line without a blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-021")]
    public void FileAttributeListBehindUsingBlockIsSeparated()
    {
        // Arrange
        const string input = """
                             using System;
                             [assembly: CLSCompliant(true)]
                             class C
                             {
                             }
                             """;
        const string expected = """
                                using System;

                                [assembly: CLSCompliant(true)]
                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no blank line is inserted between the last using directive of a namespace and the namespace's closing
    /// brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-007")]
    public void UsingBlockInFrontOfClosingBraceGetsNoBlankLine()
    {
        // Arrange
        const string input = """
                             namespace N
                             {
                                 using System;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a using block at the end of the file gets no blank line behind it, and none is inserted between its
    /// directives
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-023")]
    public void UsingBlockAtEndOfFileGetsNoBlankLine()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Text;
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the blank line behind the using block goes above a comment on its own line in front of the type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-023")]
    public void BlankLineBehindUsingBlockGoesAboveComment()
    {
        // Arrange
        const string input = """
                             using System;
                             // c
                             class C;
                             """;
        const string expected = """
                                using System;

                                // c
                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank line behind the using block goes above a comment glued to the first token of the type
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-018")]
    public void BlankLineBehindUsingBlockGoesAboveGluedComment()
    {
        // Arrange
        const string input = """
                             using System;
                             /* c */ class C;
                             """;
        const string expected = """
                                using System;

                                /* c */ class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment that trails the last using directive stays on its line, and the blank line goes behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-023")]
    public void BlankLineBehindUsingBlockGoesBehindTrailingComment()
    {
        // Arrange
        const string input = """
                             using System; // u
                             class C;
                             """;
        const string expected = """
                                using System; // u

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a type behind a delimited comment that spans lines and ends on the type's line continues that line, so
    /// no blank line is inserted behind the using block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-021")]
    public void TypeBehindMultiLineCommentOfUsingBlockKeepsItsLine()
    {
        // Arrange
        const string input = """
                             using System; /* c
                             d */ class C;
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the using block the using phase reorders is followed by a blank line in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-023")]
    public void ReorderedUsingBlockIsFollowedByBlankLine()
    {
        // Arrange
        const string input = """
                             using System.Text;
                             using System;
                             class C;
                             """;
        const string expected = """
                                using System;
                                using System.Text;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an existing blank line behind the using block is kept, a run of them collapsed to one, and not doubled
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-014")]
    public void ExistingBlankLinesBehindUsingBlockCollapseToOne()
    {
        // Arrange
        const string input = """
                             using System;


                             class C;
                             """;
        const string expected = """
                                using System;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Using block

    #region Head of a file-scoped namespace

    /// <summary>
    /// Verifies the spec example: the head of a file-scoped namespace and the using block behind it are each followed by a
    /// blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-024")]
    [Requirement("FMT-BLANK-023")]
    public void HeadOfFileScopedNamespaceAndUsingBlockAreFollowedByBlankLine()
    {
        // Arrange
        const string input = """
                             namespace N;
                             using System;
                             class C
                             {
                                 int _a;
                             }
                             """;
        const string expected = """
                                namespace N;

                                using System;

                                class C
                                {
                                    int _a;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an extern alias directive behind the head of a file-scoped namespace is separated from the head, and
    /// no blank line is inserted between the extern alias and the using directive behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-024")]
    [Requirement("FMT-BLANK-023")]
    public void ExternAliasBehindHeadIsSeparated()
    {
        // Arrange
        const string input = """
                             namespace N;
                             extern alias X;
                             using System;
                             class C;
                             """;
        const string expected = """
                                namespace N;

                                extern alias X;
                                using System;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a member directly behind the head of a file-scoped namespace is separated from it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-024")]
    public void MemberBehindHeadIsSeparated()
    {
        // Arrange
        const string input = """
                             namespace N;
                             class C;
                             """;
        const string expected = """
                                namespace N;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment that trails the head of a file-scoped namespace stays on its line, and the blank line goes
    /// behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-024")]
    public void BlankLineBehindHeadGoesBehindTrailingComment()
    {
        // Arrange
        const string input = """
                             namespace N; // n
                             class C;
                             """;
        const string expected = """
                                namespace N; // n

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the blank line behind the head of a file-scoped namespace goes above a comment on its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-024")]
    public void BlankLineBehindHeadGoesAboveComment()
    {
        // Arrange
        const string input = """
                             namespace N;
                             // c
                             class C;
                             """;
        const string expected = """
                                namespace N;

                                // c
                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an existing blank line behind the head of a file-scoped namespace is kept, a run of them collapsed to
    /// one, and not doubled
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-024")]
    [Requirement("FMT-BLANK-014")]
    public void ExistingBlankLinesBehindHeadCollapseToOne()
    {
        // Arrange
        const string input = """
                             namespace N;


                             class C;
                             """;
        const string expected = """
                                namespace N;

                                class C;
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Head of a file-scoped namespace

    #endregion // Methods
}