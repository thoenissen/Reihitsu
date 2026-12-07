using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// The accessor list of an indexer whose accessors are auto accessors without attributes joins the line the declaration ends
/// on in one pass, also when the only wrap in the indexer's signature is one that the line-break phase joins after it lays
/// out the indexer's braces — a parameter's attribute list wrapped from its parameter, or a member access wrapped inside a
/// parameter's default value — and a second pass changes nothing (FMT-BREAK-024, FMT-PIPE-004)
/// </summary>
[TestClass]
public class IndexerSignatureJoinedAfterAccessorListLayoutTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that an interface indexer whose parameter's attribute list is wrapped from its parameter gets the one-line
    /// accessor list in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void InterfaceIndexerWithParameterAttributeListWrappedFromItsParameterGetsTheOneLineAccessorList()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[[A]
                                          int a] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[[A] int a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an abstract indexer with a getter and a setter whose parameter's attribute list is wrapped from its
    /// parameter gets the one-line accessor list in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void AbstractIndexerWithParameterAttributeListWrappedFromItsParameterGetsTheOneLineAccessorList()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[[A]
                                                          int a] { get; set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[[A] int a] { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an interface indexer wrapped behind its opening bracket and behind its parameter's attribute list gets
    /// the one-line accessor list in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void InterfaceIndexerWrappedBehindOpeningBracketAndParameterAttributeListGetsTheOneLineAccessorList()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[
                                     [A]
                                     int a] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[[A] int a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an interface indexer wrapped in front of its opening bracket and behind its parameter's attribute list
    /// gets the one-line accessor list in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void InterfaceIndexerWrappedInFrontOfOpeningBracketAndBehindParameterAttributeListGetsTheOneLineAccessorList()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this
                                     [[A]
                                      int a] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[[A] int a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an interface indexer whose parameter's default value is a member access on a predefined type wrapped
    /// in front of its dot gets the one-line accessor list in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void InterfaceIndexerWithWrappedPredefinedTypeMemberAccessDefaultValueGetsTheOneLineAccessorList()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[int a = int
                                                  .MaxValue] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[int a = int.MaxValue] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an interface indexer whose parameter's default value is a constant of the interface wrapped in front of
    /// its dot gets the one-line accessor list in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void InterfaceIndexerWithWrappedConstantMemberAccessDefaultValueGetsTheOneLineAccessorList()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 const int C = 1;

                                 int this[int a = I
                                                  .C] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    const int C = 1;

                                    int this[int a = I.C] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the accessor list of an interface indexer whose parameter's attribute list is wrapped from its
    /// parameter joins the declaration's line in one pass also when the list was written over several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void ExpandedAccessorListOfInterfaceIndexerWithWrappedParameterAttributeListJoinsTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[[A]
                                          int a]
                                 {
                                     get;
                                 }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[[A] int a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the accessor list of an abstract indexer with a setter that carries an accessor modifier, whose
    /// parameter's attribute list is wrapped from its parameter, joins the declaration's line in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void AccessorListWithModifiedSetterOfAbstractIndexerWithWrappedParameterAttributeListJoinsTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[[A]
                                                          int a] { get;
                                     protected set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[[A] int a] { get; protected set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the accessor list of an interface indexer stays on the line the declaration ends on when an end-of-line
    /// comment keeps the parameter's attribute list wrapped from its parameter
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void AccessorListStaysOnTheEndLineWhenACommentKeepsTheParameterAttributeListWrapped()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[[A] // c
                                          int a] { get; }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the accessor list of an interface indexer stays on the line the declaration ends on when a directive
    /// keeps the parameter's attribute list wrapped from its parameter
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void AccessorListStaysOnTheEndLineWhenADirectiveKeepsTheParameterAttributeListWrapped()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[[A]
                             #if DEBUG
                             #else
                             #endif
                                          int a] { get; }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an indexer of an interface nested in a class, whose parameter's attribute list is wrapped from its
    /// parameter, gets the one-line accessor list in one pass
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-PIPE-004")]
    public void NestedInterfaceIndexerWithParameterAttributeListWrappedFromItsParameterGetsTheOneLineAccessorList()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 interface I
                                 {
                                     int this[[A]
                                              int a] { get; }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    interface I
                                    {
                                        int this[[A] int a] { get; }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}