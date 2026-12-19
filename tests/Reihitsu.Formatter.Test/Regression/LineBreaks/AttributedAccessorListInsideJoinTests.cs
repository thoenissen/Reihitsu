using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// An attributed accessor list is judged on the lines the line-break phase gives it: a line break inside the list that the
/// phase joins does not count, and a line break inside the list that the phase keeps lays the list out (FMT-BREAK-024); in
/// that layout a <c>param:</c> or <c>typevar:</c> list starts its own line, the accessor starts its own line behind it
/// (FMT-BREAK-027), and two such lists of one target are not merged (FMT-BREAK-032)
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

    /// <summary>
    /// Verifies that a line break behind a setter's <c>param:</c> list lays the attributed accessor list out, and the list
    /// and the setter each start their own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-027")]
    public void LineBreakBehindAParamListOfTheSetterLaysTheListOut()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int U { get; [param: A]
                                     set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int U
                                    {
                                        get;
                                        [param: A]
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break between two <c>param:</c> lists of a setter lays the attributed accessor list out, the lists
    /// are not merged, and each list and the setter start their own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-032")]
    public void LineBreakBetweenTwoParamListsOfTheSetterLaysTheListOut()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int V { get; [param: A]
                                     [param: B] set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int V
                                    {
                                        get;
                                        [param: A]
                                        [param: B]
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break behind the second of two <c>param:</c> lists of a setter lays the attributed accessor list
    /// out, the lists are not merged, and each list and the setter start their own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-027")]
    [Requirement("FMT-BREAK-032")]
    public void LineBreakBehindTwoParamListsOfTheSetterLaysTheListOut()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int M { get; [param: A] [param: B]
                                     set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int M
                                    {
                                        get;
                                        [param: A]
                                        [param: B]
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break behind a setter's <c>param:</c> list lays the attributed accessor list out also when
    /// another accessor carries an attribute
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-027")]
    public void LineBreakBehindAParamListNextToAnotherAttributedAccessorLaysTheListOut()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int P2 { [A] get; [param: A]
                                     set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int P2
                                    {
                                        [A]
                                        get;
                                        [param: A]
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break behind a setter's <c>param:</c> list lays the attributed accessor list out in front of
    /// the property's initializer
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-027")]
    public void LineBreakBehindAParamListLaysTheListOutInFrontOfAnInitializer()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int P5 { get; [param: A]
                                     set; } = 1;
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int P5
                                    {
                                        get;
                                        [param: A]
                                        set;
                                    } = 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break behind an indexer setter's <c>param:</c> list lays the attributed accessor list out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-027")]
    public void LineBreakBehindAParamListOfAnIndexerSetterLaysTheListOut()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract int this[int a] { get; [param: A]
                                     set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract int this[int a]
                                    {
                                        get;
                                        [param: A]
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break behind an <c>init</c> accessor's <c>param:</c> list lays the attributed accessor list out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-027")]
    public void LineBreakBehindAParamListOfAnInitAccessorLaysTheListOut()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public int I { get; [param: A]
                                     init; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public int I
                                    {
                                        get;
                                        [param: A]
                                        init;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break behind a setter's <c>typevar:</c> list lays the attributed accessor list out, and the list
    /// and the accessor each start their own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-027")]
    public void LineBreakBehindATypevarListOfTheSetterLaysTheListOut()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int Y { get; [typevar: A]
                                     set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int Y
                                    {
                                        get;
                                        [typevar: A]
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line break behind a getter's <c>param:</c> list lays the attributed accessor list out, and the list
    /// and the accessor each start their own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-027")]
    public void LineBreakBehindAParamListOfTheGetterLaysTheListOut()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int G { [param: A]
                                     get; set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int G
                                    {
                                        [param: A]
                                        get;
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a setter's <c>param:</c> list written on the accessor's line, with no line break in the
    /// declaration, keeps the attributed accessor list on its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ParamListOfTheSetterOnTheLineKeepsTheListOnItsLine()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 int U { get; [param: A] set; }
                             }
                             """;
        const string expected = """
                                abstract class C
                                {
                                    int U { get; [param: A] set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}