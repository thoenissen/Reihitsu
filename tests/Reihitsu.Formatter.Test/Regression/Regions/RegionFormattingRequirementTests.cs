using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Regions;

/// <summary>
/// Full-pipeline tests for the region-formatting behavior no narrower test pins: non-ASCII and digit-led
/// descriptions, a block comment after <c>#endregion</c>, the label of an undescribed region, and a region that
/// straddles a member body
/// </summary>
[TestClass]
public class RegionFormattingRequirementTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a description that starts with a non-ASCII lower-case letter is kept as written, that the rewritten
    /// line carries one space in front of it, and that the <c>#endregion</c> repeats it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-008")]
    public void NonAsciiLowerCaseFirstLetterIsKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region   äpfel und birnen

                                 int _value;

                                 #endregion // Äpfel und birnen
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region äpfel und birnen

                                    int _value;

                                    #endregion // äpfel und birnen
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a description starting with a digit keeps its first character
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-008")]
    public void DescriptionStartingWithDigitIsKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region 1st fields

                                 int _value;

                                 #endregion // 1st fields
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the spec example: a region named after a base type whose name starts with a lower-case letter keeps that name
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-008")]
    public void RegionNamedAfterLowerCaseBaseTypeKeepsItsName()
    {
        // Arrange
        const string input = """
                             class myBase
                             {
                                 public virtual void M()
                                 {
                                 }
                             }

                             class C : myBase
                             {
                                 #region myBase

                                 public override void M()
                                 {
                                 }

                                 #endregion
                             }
                             """;
        const string expected = """
                                class myBase
                                {
                                    public virtual void M()
                                    {
                                    }
                                }

                                class C : myBase
                                {
                                    #region myBase

                                    public override void M()
                                    {
                                    }

                                    #endregion // myBase
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a lower-case region without blank lines around it gets them and keeps its description, although RH7302
    /// reports it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-008")]
    public void LowerCaseRegionWithoutBlankLinesKeepsItsName()
    {
        // Arrange
        const string input = """
                             internal class Example
                             {
                                 #region fields
                                 private readonly int _value;
                                 #endregion // fields
                             }
                             """;
        const string expected = """
                                internal class Example
                                {
                                    #region fields

                                    private readonly int _value;

                                    #endregion // fields
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment after <c>#endregion</c> is replaced by the line-comment form of the region
    /// description
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    public void BlockCommentAfterEndRegionIsReplaced()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region Fields

                                 int _value;

                                 #endregion /* Fields */
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region Fields

                                    int _value;

                                    #endregion // Fields
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the text after the <c>#endregion</c> of a region without a description is kept
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-004")]
    public void TextAfterEndRegionOfUndescribedRegionIsKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region

                                 int _value;

                                 #endregion // Stale
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a region opened among the members and closed inside the body of a nested type keeps both directives in
    /// place and is still named
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-005")]
    public void RegionClosedInsideNestedTypeBodyKeepsItsDirectivesAndIsNamed()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region members

                                 class D
                                 {
                                     int _x;

                                     #endregion
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region members

                                    class D
                                    {
                                        int _x;

                                        #endregion // members
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}