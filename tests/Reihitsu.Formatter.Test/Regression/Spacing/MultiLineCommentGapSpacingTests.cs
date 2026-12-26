using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline tests for a same-line gap that holds a multi-line delimited comment: a line break inside the comment's
/// text is not a line break of the gap, so the gap behind the comment follows the rule for the token pair exactly as it
/// does behind a single-line comment
/// </summary>
[TestClass]
public class MultiLineCommentGapSpacingTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that a multi-line comment, and a delimited comment on one line, behind the dot of a qualified parameter type
    /// refuse the input; the first one is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void MultiLineCommentBehindTheDotOfAQualifiedParameterTypeIsUnsupported()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(System. /* a
                                     b */ IDisposable x)
                                 {
                                 }

                                 void N(System. /* a b */ IDisposable x)
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(NameSeparatorCommentReason, input, "/* a\n        b */");
    }

    /// <summary>
    /// Verifies that a multi-line comment, and a delimited comment on one line, behind the dot of a qualified constraint refuse
    /// the input; the first one is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void MultiLineCommentBehindTheDotOfAQualifiedConstraintIsUnsupported()
    {
        // Arrange
        const string input = """
                             class D<T>
                                 where T : System. /* a
                                     b */ IDisposable
                             {
                                 private T _value;
                             }

                             class E<T>
                                 where T : System. /* a b */ IDisposable
                             {
                                 private T _value;
                             }
                             """;

        // Act & Assert
        AssertUnsupportedFor(NameSeparatorCommentReason, input, "/* a\n        b */");
    }

    /// <summary>
    /// Verifies that the runs of spaces in front of and behind a delimited comment in front of a binary operator become one space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-001")]
    [Requirement("FMT-SPACE-013")]
    public void SpacesAroundACommentInFrontOfABinaryOperatorBecomeOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {

                                 int z = 1  /* a b */  + 2;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int z = 1 /* a b */ + 2;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}