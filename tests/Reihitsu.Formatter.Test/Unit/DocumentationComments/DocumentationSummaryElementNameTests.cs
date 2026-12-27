using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.DocumentationComments;

/// <summary>
/// Full-pipeline tests for which elements the formatter lays out as a summary: those named exactly <c>summary</c> in no XML
/// namespace, while every other element is laid out like an unknown one
/// </summary>
[TestClass]
public class DocumentationSummaryElementNameTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: an element whose name differs from <c>summary</c> in casing or by a prefix, and
    /// one in a default XML namespace, stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("SHARED-DOC-023")]
    public void OneLineElementsThatAreNoSummaryStayAsWritten()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <Summary>Gets the value.</Summary>
                                 int A;

                                 /// <x:summary xmlns:x="urn:x">Gets the value.</x:summary>
                                 int B;

                                 /// <summary xmlns="urn:x">Gets the value.</summary>
                                 int D;

                                 /// <remarks xmlns="urn:x"><summary>Gets the value.</summary></remarks>
                                 int E;

                                 /// <Summary></Summary>
                                 int F;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the specification example: an empty default namespace and a declared prefix that the element does not use
    /// leave the element a summary
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("SHARED-DOC-023")]
    public void SummaryInNoNamespaceIsLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary xmlns="">Gets the value.</summary>
                                 int A;

                                 /// <summary xmlns:x="urn:x">Gets the value.</summary>
                                 int B;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary xmlns="">
                                    /// Gets the value.
                                    /// </summary>
                                    int A;

                                    /// <summary xmlns:x="urn:x">
                                    /// Gets the value.
                                    /// </summary>
                                    int B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: an element on several lines that is no summary is laid out like every other
    /// element, so one content line beside the start tag is collapsed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("FMT-DOC-009")]
    [Requirement("SHARED-DOC-023")]
    public void ElementsOnSeveralLinesThatAreNoSummaryAreLaidOutLikeEveryOther()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <Summary>Only line.
                                 /// </Summary>
                                 int A;

                                 /// <Summary>First line.
                                 /// Second line.</Summary>
                                 int B;

                                 /// <x:summary xmlns:x="urn:x">Only line.
                                 /// </x:summary>
                                 int D;

                                 /// <summary xmlns="urn:x">Only line.
                                 /// </summary>
                                 int E;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <Summary>Only line.</Summary>
                                    int A;

                                    /// <Summary>
                                    /// First line.
                                    /// Second line.
                                    /// </Summary>
                                    int B;

                                    /// <x:summary xmlns:x="urn:x">Only line.</x:summary>
                                    int D;

                                    /// <summary xmlns="urn:x">Only line.</summary>
                                    int E;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a summary in another casing gets no line between its tags when it is empty, while an end tag behind its
    /// last content line moves, as in every other element
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("FMT-DOC-010")]
    [Requirement("FMT-DOC-016")]
    public void TwoLineElementsInAnotherCasingAreLaidOutLikeEveryOther()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <Summary>
                                 /// Only line.</Summary>
                                 int A;

                                 /// <Summary>
                                 /// </Summary>
                                 int B;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <Summary>
                                    /// Only line.
                                    /// </Summary>
                                    int A;

                                    /// <Summary>
                                    /// </Summary>
                                    int B;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a prefix without a declaration, and a default namespace declared on an element whose own name has a
    /// prefix, put an element into a namespace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("SHARED-DOC-023")]
    public void UndeclaredPrefixAndNamespaceDeclaredOnAPrefixedElementCount()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <x:summary>Gets the value.</x:summary>
                                 int A;

                                 /// <x:custom xmlns:x="urn:x" xmlns="urn:y"><summary>Gets the value.</summary></x:custom>
                                 int B;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the innermost default namespace declaration decides: an empty one between a namespace and the summary
    /// makes it a summary, and one that is not empty inside an empty one does not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("SHARED-DOC-023")]
    public void InnermostDefaultNamespaceDecidesWhetherAnElementIsASummary()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <custom xmlns="urn:x"><list xmlns=""><summary>Gets the value.</summary></list></custom>
                                 int A;

                                 /// <custom xmlns=""><list xmlns="urn:x"><summary>Gets the value.</summary></list></custom>
                                 int B;

                                 /// <custom xmlns="urn:x">Text</custom>
                                 /// <summary>Gets the value.</summary>
                                 int D;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <custom xmlns="urn:x">
                                    /// <list xmlns="">
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    /// </list>
                                    /// </custom>
                                    int A;

                                    /// <custom xmlns=""><list xmlns="urn:x"><summary>Gets the value.</summary></list></custom>
                                    int B;

                                    /// <custom xmlns="urn:x">Text</custom>
                                    /// <summary>
                                    /// Gets the value.
                                    /// </summary>
                                    int D;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a default namespace declared on a later line of the start tag counts, and that the start tag keeps its
    /// line breaks when the element is collapsed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("FMT-DOC-009")]
    [Requirement("SHARED-DOC-023")]
    public void NamespaceOnALaterLineOfTheStartTagCounts()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary
                                 ///     xmlns="urn:x">Only line.
                                 /// </summary>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary
                                    ///     xmlns="urn:x">Only line.</summary>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an element in another casing inside a summary is judged on its own, so the summary is rebuilt and the
    /// nested element is collapsed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-008")]
    [Requirement("FMT-DOC-009")]
    public void ElementInAnotherCasingInsideASummaryIsCollapsed()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>One <Summary>Two
                                 /// </Summary></summary>
                                 int A;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// One <Summary>Two</Summary>
                                    /// </summary>
                                    int A;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}