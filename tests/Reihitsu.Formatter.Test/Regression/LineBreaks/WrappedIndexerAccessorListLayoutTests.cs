using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// The accessor list of an interface, abstract, partial, or extern member whose accessors have no bodies is laid out as
/// that of an auto-property, and the declaration is judged on the lines the line-break phase gives it: a wrap that the
/// phase joins inside the declaration does not keep a list of auto accessors without attributes off the declaration's
/// line (FMT-BREAK-024)
/// </summary>
[TestClass]
public class WrappedIndexerAccessorListLayoutTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example of interface indexers wrapped in front of the opening bracket or the closing
    /// bracket of their parameter list: the brackets are joined, and each accessor list stays on, or joins, the
    /// declaration's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void InterfaceIndexersWrappedAtTheirBracketsKeepTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this
                                     [int a] { get; }

                                 int this
                                     [string a]
                                 {
                                     get;
                                 }

                                 int this[long a
                                     ] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[int a] { get; }

                                    int this[string a] { get; }

                                    int this[long a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of an abstract indexer wrapped in front of its opening bracket
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AbstractIndexerWrappedInFrontOfOpeningBracketKeepsTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this
                                     [int a] { get; set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[int a] { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an interface indexer wrapped in front of its opening bracket, with its accessor list written on the
    /// wrapped line, gives the same output as the indexer written without the wrap
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void InterfaceIndexerWrappedInFrontOfOpeningBracketKeepsTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this
                                     [int a] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[int a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the expanded accessor list of an interface indexer wrapped in front of its opening bracket joins the
    /// line of the joined declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExpandedAccessorListOfInterfaceIndexerWrappedInFrontOfOpeningBracketJoinsTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this
                                     [string a]
                                 {
                                     get;
                                 }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[string a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an interface indexer wrapped in front of its closing bracket, with its accessor list written behind
    /// that bracket, keeps the accessor list on the joined declaration's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void InterfaceIndexerWrappedInFrontOfClosingBracketKeepsTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[long a
                                     ] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[long a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an interface indexer wrapped behind its opening bracket keeps the accessor list on the joined
    /// declaration's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void InterfaceIndexerWrappedBehindOpeningBracketKeepsTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[
                                     int a] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[int a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line between <c>this</c> and the opening bracket is joined like a plain wrap and does not
    /// keep the accessor list off the declaration's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void InterfaceIndexerWithBlankLineInFrontOfOpeningBracketKeepsTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this

                                     [int a] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[int a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an explicit re-abstraction of an indexer in an interface, wrapped in front of its opening bracket,
    /// keeps the accessor list on the joined declaration's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExplicitReabstractedIndexerWrappedInFrontOfOpeningBracketKeepsTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             interface J
                             {
                                 int this[int a] { get; }
                             }

                             interface I : J
                             {
                                 abstract int J.this
                                     [int a] { get; }
                             }
                             """;
        const string expected = """
                                interface J
                                {
                                    int this[int a] { get; }
                                }

                                interface I : J
                                {
                                    abstract int J.this[int a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an abstract indexer whose modifiers are wrapped keeps the accessor list on the joined declaration's
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AbstractIndexerWithWrappedModifiersKeepsTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public
                                     abstract int this[int a] { get; set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[int a] { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an interface indexer whose parameter is wrapped in front of its default value keeps the accessor
    /// list on the joined declaration's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void InterfaceIndexerWithWrappedParameterDefaultKeepsTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[int a
                                     = 5] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[int a = 5] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an interface indexer whose parameter is wrapped between its modifier and its type keeps the accessor
    /// list on the joined declaration's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void InterfaceIndexerWithWrappedParameterModifierKeepsTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[in
                                     int a] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[in int a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an interface indexer whose type is wrapped inside its type argument list keeps the accessor list on
    /// the joined declaration's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void InterfaceIndexerWithWrappedTypeArgumentKeepsTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             interface I
                             {
                                 List<
                                     int> this[int a] { get; }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                interface I
                                {
                                    List<int> this[int a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an extern indexer wrapped in front of its opening bracket, whose accessors have no bodies, keeps the
    /// accessor list on the joined declaration's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExternIndexerWrappedInFrontOfOpeningBracketKeepsTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 extern int this
                                     [int a] { get; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    extern int this[int a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the declaring part of a partial indexer, wrapped in front of its opening bracket, keeps the accessor
    /// list on the joined declaration's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void PartialIndexerWrappedInFrontOfOpeningBracketKeepsTheAccessorListOnTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             partial class C
                             {
                                 public partial int this
                                     [int a] { get; }
                             }
                             """;
        const string expected = """
                                partial class C
                                {
                                    public partial int this[int a] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the expanded accessor list of an interface property collapses onto the declaration's line, as that of
    /// an auto-property does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExpandedAccessorListOfInterfacePropertyCollapses()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int P
                                 {
                                     get;
                                     set;
                                 }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int P { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the expanded accessor list of an abstract property with wrapped modifiers joins the line of the
    /// joined declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExpandedAccessorListOfAbstractPropertyWithWrappedModifiersJoinsTheDeclarationLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public
                                     abstract int P
                                 {
                                     get;
                                 }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int P { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}