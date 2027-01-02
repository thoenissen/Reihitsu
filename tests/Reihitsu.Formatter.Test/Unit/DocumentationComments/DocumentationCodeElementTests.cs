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

    /// <summary>
    /// Verifies the specification example: the tags of a code element in another casing move, and the sample in it stays as
    /// written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-009")]
    [Requirement("FMT-DOC-018")]
    public void SampleInsideACodeElementInAnotherCasingStaysAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <Code><Grid><Text>Hello
                                 /// world</Text></Grid></Code>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <Code>
                                    /// <Grid><Text>Hello
                                    /// world</Text></Grid>
                                    /// </Code>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an element in an XML namespace is no code element, so the elements inside it are
    /// laid out, while an empty default namespace changes nothing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-018")]
    [Requirement("SHARED-DOC-023")]
    public void ElementInsideACodeElementInANamespaceIsLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <code xmlns="urn:x">
                                 /// <Text>Hello
                                 /// world</Text>
                                 /// </code>
                                 int A;

                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <x:code xmlns:x="urn:x">
                                 /// <Text>Hello
                                 /// world</Text>
                                 /// </x:code>
                                 int B;

                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <code xmlns="">
                                 /// <Text>Hello
                                 /// world</Text>
                                 /// </code>
                                 int D;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <code xmlns="urn:x">
                                    /// <Text>
                                    /// Hello
                                    /// world
                                    /// </Text>
                                    /// </code>
                                    int A;

                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <x:code xmlns:x="urn:x">
                                    /// <Text>
                                    /// Hello
                                    /// world
                                    /// </Text>
                                    /// </x:code>
                                    int B;

                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <code xmlns="">
                                    /// <Text>Hello
                                    /// world</Text>
                                    /// </code>
                                    int D;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a code element in another casing and in a default namespace, and a code element in the namespace of an
    /// element around it, are no code elements either
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-018")]
    [Requirement("SHARED-DOC-023")]
    public void NamespaceCountsForACodeElementInAnyCasingAndFromAnElementAroundIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <Code xmlns="urn:x">
                                 /// <Text>Hello
                                 /// world</Text>
                                 /// </Code>
                                 int A;

                                 /// <summary>
                                 /// Gets the value.
                                 /// </summary>
                                 /// <remarks xmlns="urn:x">
                                 /// Text <b>bold
                                 /// still bold</b>
                                 /// <code>
                                 /// <Text>Hello
                                 /// world</Text>
                                 /// </code>
                                 /// </remarks>
                                 int B;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <Code xmlns="urn:x">
                                    /// <Text>
                                    /// Hello
                                    /// world
                                    /// </Text>
                                    /// </Code>
                                    int A;

                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// <remarks xmlns="urn:x">
                                    /// Text <b>
                                    /// bold
                                    /// still bold
                                    /// </b>
                                    /// <code>
                                    /// <Text>
                                    /// Hello
                                    /// world
                                    /// </Text>
                                    /// </code>
                                    /// </remarks>
                                    int B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a namespace declared inside a code element does not end the sample: an element in a namespace, and one
    /// inside a further code element in a namespace, stay as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-018")]
    public void NamespaceInsideACodeElementKeepsTheSampleAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <code>
                                 /// <Text xmlns="urn:x">Hello
                                 /// world</Text>
                                 /// </code>
                                 int A;

                                 /// <code>
                                 /// <code xmlns="urn:x"><Text>Hello
                                 /// world</Text></code>
                                 /// </code>
                                 int B;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    #endregion // Methods
}