using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Structural;

/// <summary>
/// Full-pipeline tests that the removal of a trailing comma with a space on both sides leaves no whitespace at the end of the
/// last element's line, with a comment in front of the comma and without one
/// </summary>
[TestClass]
public class TrailingCommaWhitespaceTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that a documentation comment in front of an enum's trailing comma stays behind the last member
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-019")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void DocumentationCommentInFrontOfTheTrailingCommaOfAnEnumLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             enum E { A, B /** d */ , }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B /** d */
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for an enum with one member
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-019")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void DocumentationCommentInFrontOfTheTrailingCommaOfTheOnlyEnumMemberLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             enum E { A /** d */ , }
                             """;
        const string expected = """
                                enum E
                                {
                                    A /** d */
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for a documentation comment with a block comment behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-019")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void DocumentationAndBlockCommentInFrontOfTheTrailingCommaOfAnEnumLeaveNoWhitespace()
    {
        // Arrange
        const string input = """
                             enum E { A, B /** d */ /* c */ , }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B /** d */ /* c */
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for a block comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-019")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void BlockCommentInFrontOfTheTrailingCommaOfAnEnumLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             enum E { A, B /* d */ , }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B /* d */
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for a space without a comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-019")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void SpaceInFrontOfTheTrailingCommaOfAnEnumLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             enum E { A, B , }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for a collection initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-020")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void DocumentationCommentInFrontOfTheTrailingCommaOfACollectionInitializerLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M()
                                 {
                                     var l = new List<int> { 1, 2 /** d */ , };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var l = new List<int>
                                                {
                                                    1,
                                                    2 /** d */
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for a space without a comment in a collection initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-020")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void SpaceInFrontOfTheTrailingCommaOfACollectionInitializerLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M()
                                 {
                                     var l = new List<int> { 1, 2 , };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var l = new List<int>
                                                {
                                                    1,
                                                    2
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for a dictionary initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-020")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void DocumentationCommentInFrontOfTheTrailingCommaOfADictionaryInitializerLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M()
                                 {
                                     var d = new Dictionary<int, int> { { 1, 2 }, { 3, 4 } /** d */ , };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var d = new Dictionary<int, int>
                                                {
                                                    { 1, 2 },
                                                    { 3, 4 } /** d */
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for a collection initializer assigned inside an object initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-020")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void DocumentationCommentInFrontOfTheTrailingCommaOfANestedCollectionInitializerLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class D
                             {
                                 public List<int> L { get; } = new List<int>();
                             }

                             class C
                             {
                                 void M()
                                 {
                                     var d = new D { L = { 1, 2 /** d */ , } };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class D
                                {
                                    public List<int> L { get; } = new List<int>();
                                }

                                class C
                                {
                                    void M()
                                    {
                                        var d = new D
                                                {
                                                    L = {
                                                            1,
                                                            2 /** d */
                                                        }
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same behind an object initializer nested in a collection initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-020")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void DocumentationCommentInFrontOfTheTrailingCommaBehindANestedObjectInitializerLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class D
                             {
                                 public int X { get; set; }
                             }

                             class C
                             {
                                 void M()
                                 {
                                     var l = new List<D> { new D { X = 1 } /** d */ , };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class D
                                {
                                    public int X { get; set; }
                                }

                                class C
                                {
                                    void M()
                                    {
                                        var l = new List<D>
                                                {
                                                    new D
                                                    {
                                                        X = 1
                                                    } /** d */
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the same for an array initializer on several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-020")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void DocumentationCommentInFrontOfTheTrailingCommaOfAWrappedArrayInitializerLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M()
                                 {
                                     var a = new[] { 1,
                                                     2 /** d */ , };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var a = new[]
                                                {
                                                    1,
                                                    2 /** d */
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an array initializer on one line keeps one space behind the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-020")]
    [Requirement("FMT-SPACE-014")]
    public void DocumentationCommentInFrontOfTheTrailingCommaOfAnArrayInitializerOnOneLineKeepsOneSpace()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M()
                                 {
                                     var a = new[] { 1, 2 /** d */ , };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var a = new[] { 1, 2 /** d */ };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the output for a trailing comma that touches the comment in front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-019")]
    [Requirement("FMT-PIPE-004")]
    [Requirement("FMT-CLEAN-001")]
    public void DocumentationCommentThatTouchesTheTrailingCommaOfAnEnumLeavesNoWhitespace()
    {
        // Arrange
        const string input = """
                             enum E { A, B /** d */, }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B /** d */
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the spaces on both sides of an enum's trailing comma go with it when a line break follows
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-019")]
    [Requirement("FMT-CLEAN-001")]
    [Requirement("FMT-PIPE-004")]
    public void SpacesAroundTheTrailingCommaOfAnEnumInFrontOfALineBreakLeaveNoWhitespace()
    {
        // Arrange
        const string input = """
                             enum E
                             {
                                 A,
                                 B ,·
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B
                                }
                                """;

        // Act & Assert
        AssertRuleResult(ReplacePlaceholders(input), expected);
    }

    /// <summary>
    /// Verifies the same behind a documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-019")]
    [Requirement("FMT-CLEAN-001")]
    [Requirement("FMT-PIPE-004")]
    public void SpacesAroundTheTrailingCommaBehindADocumentationCommentInFrontOfALineBreakLeaveNoWhitespace()
    {
        // Arrange
        const string input = """
                             enum E
                             {
                                 A,
                                 B /** d */ ,·
                             }
                             """;
        const string expected = """
                                enum E
                                {
                                    A,
                                    B /** d */
                                }
                                """;

        // Act & Assert
        AssertRuleResult(ReplacePlaceholders(input), expected);
    }

    /// <summary>
    /// Verifies the same for a wrapped array initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-020")]
    [Requirement("FMT-CLEAN-001")]
    [Requirement("FMT-PIPE-004")]
    public void SpacesAroundTheTrailingCommaOfAWrappedArrayInitializerInFrontOfALineBreakLeaveNoWhitespace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var a = new[]
                                             {
                                                 1,
                                                 2 ,·
                                             };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var a = new[]
                                                {
                                                    1,
                                                    2
                                                };
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(ReplacePlaceholders(input), expected);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Replaces the visible placeholder <c>·</c> of a fixture with the space it stands for
    /// </summary>
    /// <param name="text">Fixture text with placeholders</param>
    /// <returns>The fixture text with spaces</returns>
    private static string ReplacePlaceholders(string text)
    {
        return text.Replace('·', ' ');
    }

    #endregion // Methods
}