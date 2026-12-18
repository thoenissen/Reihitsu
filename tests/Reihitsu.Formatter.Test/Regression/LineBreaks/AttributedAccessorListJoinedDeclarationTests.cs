using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// An accessor list with an attribute on an accessor is judged on the lines the line-break phase gives its declaration: a
/// declaration the phase joins onto one line keeps the list on that line, whichever requirement joins the line break, and
/// a line break the phase keeps lays the list out over several lines (FMT-BREAK-024)
/// </summary>
[TestClass]
public class AttributedAccessorListJoinedDeclarationTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the example of the requirement: the list stays on the joined line whether the wrap stood in front of the
    /// opening bracket or behind a parameter's attribute list, and is laid out behind a declaration a comment keeps over two
    /// lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void JoinedDeclarationExampleOfTheRequirement()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this
                                     [int a] { [A] get; }

                                 public abstract int this[[A]
                                                          long a] { [B] get; }

                                 public abstract int this[short a, // a
                                                          short b] { [A] get; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[int a] { [A] get; }

                                    public abstract int this[[A] long a] { [B] get; }

                                    public abstract int this[short a, // a
                                                             short b]
                                    {
                                        [A]
                                        get;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer whose two parameters each have their attribute list wrapped from the parameter keeps its
    /// attributed accessor list on the joined line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IndexerWithTwoWrappedParameterAttributeListsKeepsItsAttributedAccessorListOnTheJoinedLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[[A]
                                                          ulong a,
                                                          [A]
                                                          char b] { [B] get; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[[A] ulong a, [A] char b] { [B] get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer whose parameter's attribute list is wrapped from the parameter keeps its attributed accessor
    /// list on the joined line when an end-of-line comment follows the list, and that the comment stays behind the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IndexerWithWrappedParameterAttributeListAndTrailingCommentKeepsItsAttributedAccessorListOnTheJoinedLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[[A]
                                                          byte a] { [B] get; } // e
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[[A] byte a] { [B] get; } // e
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer whose parameter's default value is a member access wrapped behind its dot keeps its
    /// attributed accessor list on the joined line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IndexerWithDefaultValueWrappedBehindTheDotKeepsItsAttributedAccessorListOnTheJoinedLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[uint a = uint.
                                                               MaxValue] { [A] get; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[uint a = uint.MaxValue] { [A] get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer whose parameter's default value is a member access wrapped in front of its dot keeps its
    /// attributed accessor list on the joined line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IndexerWithDefaultValueWrappedInFrontOfTheDotKeepsItsAttributedAccessorListOnTheJoinedLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[sbyte a = sbyte
                                                                .MaxValue] { [A] get; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[sbyte a = sbyte.MaxValue] { [A] get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer whose parameter attribute's argument is a member access wrapped behind its dot keeps its
    /// attributed accessor list on the joined line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IndexerWithWrappedMemberAccessInAParameterAttributeArgumentKeepsItsAttributedAccessorListOnTheJoinedLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[[A(int.
                                                             MaxValue)] ushort a] { [B] get; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[[A(int.MaxValue)] ushort a] { [B] get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a property whose modifier the phase joins onto its line, and an indexer whose two parameters the phase
    /// joins, keep their attributed accessor lists on the joined line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void DeclarationsJoinedBeforeTheAccessorListLayoutKeepTheirAttributedAccessorListsOnTheJoinedLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public
                                     int P { [A] get; set; }

                                 public abstract int this[string a,
                                                          string b] { [A] get; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public int P { [A] get; set; }

                                    public abstract int this[string a, string b] { [A] get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment that keeps a parameter's attribute list wrapped from its parameter keeps the indexer over
    /// two lines, so its attributed accessor list is laid out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void BlockCommentKeepingTheParameterAttributeListWrappedLaysOutTheAttributedAccessorList()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[[A] /* c */
                                                          uint a] { [B] get; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[[A] /* c */
                                                             uint a]
                                    {
                                        [B]
                                        get;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional directive that keeps a parameter's attribute list wrapped from its parameter keeps the
    /// indexer over several lines, so its attributed accessor list is laid out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ConditionalDirectiveKeepingTheParameterAttributeListWrappedLaysOutTheAttributedAccessorList()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[[A]
                             #if DEBUG
                             #endif
                                                          long a] { [B] get; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[[A]
                                #if DEBUG
                                #endif
                                                             long a]
                                    {
                                        [B]
                                        get;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attribute argument list the author wrapped, which the phase keeps, keeps the indexer over two lines,
    /// so its attributed accessor list is laid out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void KeptWrapInsideAParameterAttributeArgumentListLaysOutTheAttributedAccessorList()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[[A(1,
                                                             2)] short a] { [B] get; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[[A(1,
                                                                2)] short a]
                                    {
                                        [B]
                                        get;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break inside an attributed accessor list, which the phase does not join, lays the list out on a
    /// declaration written on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void LineBreakInsideTheAttributedAccessorListLaysTheListOut()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[byte a] { [B] get;
                                     protected set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[byte a]
                                    {
                                        [B]
                                        get;
                                        protected set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break directly in front of an attributed accessor list's opening brace, which the phase does not
    /// join, lays the list out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void LineBreakInFrontOfTheOpeningBraceLaysTheAttributedAccessorListOut()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[char a]
                                 { [B] get; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[char a]
                                    {
                                        [B]
                                        get;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}