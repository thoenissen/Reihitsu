using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// An attributed accessor list is judged on the lines the line-break phase gives it: a line break inside the list that the
/// phase joins does not count, and a line break inside the list that the phase keeps lays the list out (FMT-BREAK-024)
/// </summary>
[TestClass]
public class AttributedAccessorListInsideJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a property whose member access in an accessor attribute's argument is wrapped behind the dot, a
    /// line break the phase joins, keeps its attributed accessor list on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void PropertyWithMemberAccessWrappedBehindTheDotInAnAccessorAttributeArgumentKeepsTheListOnItsLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int P { [A(int.
                                     MaxValue)] get; set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int P { [A(int.MaxValue)] get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a property whose member access in the second accessor's attribute argument is wrapped in front of
    /// the dot, a line break the phase joins, keeps its attributed accessor list on its line in front of its
    /// initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void SecondAccessorWithMemberAccessWrappedInFrontOfTheDotKeepsTheListOnThePropertyLineBehindAnInitializer()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int Q { [A] get; [A(int
                                     .MaxValue)] set; } = 1;
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int Q { [A] get; [A(int.MaxValue)] set; } = 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an indexer whose member access in an accessor attribute's argument is wrapped behind the dot, a
    /// line break the phase joins, keeps its attributed accessor list on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void IndexerWithMemberAccessWrappedInAnAccessorAttributeArgumentKeepsTheListOnItsLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[int a] { [A(int.
                                     MaxValue)] get; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[int a] { [A(int.MaxValue)] get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a property whose qualified name in an accessor attribute's argument is wrapped behind the dot, a
    /// line break the phase joins before the list's layout is decided, keeps its attributed accessor list on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void QualifiedNameWrappedInAnAccessorAttributeArgumentBeforeTheLayoutKeepsTheListOnItsLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int R { [A(typeof(System.
                                     String))] get; set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int R { [A(typeof(System.String))] get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break between an accessor's attribute list and the accessor, which the phase keeps, lays
    /// the list out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void LineBreakBetweenTheAccessorAttributeListAndItsAccessorLaysTheListOut()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int S { [A]
                                     get; set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int S
                                    {
                                        [A]
                                        get;
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a binary operator's wrap in an accessor attribute's argument, which the phase keeps, lays the list
    /// out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void KeptBinaryOperatorWrapInAnAccessorAttributeArgumentLaysTheListOut()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int T { [A(1
                                     + 2)] get; set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int T
                                    {
                                        [A(1
                                           + 2)]
                                        get;
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}