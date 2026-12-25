using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.DocumentationComments;

/// <summary>
/// Full-pipeline tests for elements inside a <c>&lt;code&gt;</c> documentation element, which stay as written, and for
/// the tags of that element itself
/// </summary>
[TestClass]
public class DocumentationCodeElementTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: every element inside a code element keeps its line breaks at any depth, a
    /// summary included, and the end tag of the code element moves
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-016")]
    [Requirement("FMT-DOC-018")]
    public void ElementsInsideACodeElementStayAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <example>
                                 /// <code>
                                 /// <Text>
                                 /// Hello
                                 /// world</Text>
                                 /// <Text>Hello
                                 /// world</Text>
                                 /// <Grid><Text>Hello
                                 /// </Text></Grid>
                                 /// <summary>Sample</summary></code>
                                 /// </example>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <example>
                                    /// <code>
                                    /// <Text>
                                    /// Hello
                                    /// world</Text>
                                    /// <Text>Hello
                                    /// world</Text>
                                    /// <Grid><Text>Hello
                                    /// </Text></Grid>
                                    /// <summary>Sample</summary>
                                    /// </code>
                                    /// </example>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an element beside a code element is laid out, and the same element inside it
    /// is not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-018")]
    public void ElementBesideACodeElementIsLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <example>
                                 /// <Text>Hello
                                 /// world</Text>
                                 /// <code>
                                 /// <Text>Hello
                                 /// world</Text>
                                 /// </code>
                                 /// </example>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <example>
                                    /// <Text>
                                    /// Hello
                                    /// world
                                    /// </Text>
                                    /// <code>
                                    /// <Text>Hello
                                    /// world</Text>
                                    /// </code>
                                    /// </example>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the name of the code element is compared without regard to casing, and that a further code element
    /// inside it is not laid out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-018")]
    public void CodeElementInsideACodeElementStaysAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <CODE>First
                                 /// <code>Second
                                 /// third</code></CODE>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <CODE>
                                    /// First
                                    /// <code>Second
                                    /// third</code>
                                    /// </CODE>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a name with a prefix is another name than that of the code element, so an element inside it is laid
    /// out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-018")]
    public void ElementInsideAPrefixedCodeElementIsLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <x:code xmlns:x="urn:x">
                                 /// <Text>Hello
                                 /// world</Text>
                                 /// </x:code>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <x:code xmlns:x="urn:x">
                                    /// <Text>
                                    /// Hello
                                    /// world
                                    /// </Text>
                                    /// </x:code>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the separators of the lines inside a code element are normalized while the line breaks of the
    /// elements in it stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-005")]
    [Requirement("FMT-DOC-018")]
    public void SeparatorsInsideACodeElementAreNormalized()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 ///<code>
                                 ///<Text>Hello
                                 ///world</Text>
                                 ///</code>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <code>
                                    /// <Text>Hello
                                    /// world</Text>
                                    /// </code>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}