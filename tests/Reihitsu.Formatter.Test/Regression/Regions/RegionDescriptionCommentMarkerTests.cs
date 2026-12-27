using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Regions;

/// <summary>
/// Full-pipeline tests for region pairs whose <c>#region</c> description starts with a comment marker, such as <c>//</c>,
/// which is part of the description
/// </summary>
[TestClass]
public class RegionDescriptionCommentMarkerTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a <c>#region</c> whose description starts with <c>//</c> stays as written, and that its <c>#endregion</c>
    /// repeats the description with its slashes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    [Requirement("FMT-REGION-007")]
    [Requirement("FMT-REGION-008")]
    public void DescriptionStartingWithSlashesIsKeptAndRepeated()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region // Fields of the type

                                 private int _a;

                                 #endregion // Fields of the type
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region // Fields of the type

                                    private int _a;

                                    #endregion // // Fields of the type
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a description that starts with <c>//</c> is kept and repeated in a branch the build does not compile
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-006")]
    [Requirement("FMT-REGION-007")]
    [Requirement("FMT-REGION-008")]
    public void DescriptionStartingWithSlashesInDisabledBranchIsKeptAndRepeated()
    {
        // Arrange
        const string input = """
                             class C
                             {
                             #if false
                                 #region // Fields of the type

                                 private int _a;

                                 #endregion // Fields of the type
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                #if false
                                    #region // Fields of the type

                                    private int _a;

                                    #endregion // // Fields of the type
                                #endif
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a pair whose <c>#endregion</c> already repeats the description with its slashes is left unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    [Requirement("FMT-REGION-007")]
    [Requirement("FMT-REGION-008")]
    public void PairInItsFinalFormIsLeftUnchanged()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region // Fields

                                 private int _a;

                                 #endregion // // Fields
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a description that starts with <c>//</c> directly behind the keyword gets one space in front of it and no
    /// space behind its slashes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    [Requirement("FMT-REGION-007")]
    [Requirement("FMT-REGION-008")]
    public void SlashesDirectlyBehindTheKeywordGetOneSpace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region//Fields

                                 private int _a;

                                 #endregion //Fields
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region //Fields

                                    private int _a;

                                    #endregion // //Fields
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that whitespace behind the <c>#</c>, in front of the slashes, and behind the description is normalized
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    [Requirement("FMT-REGION-007")]
    public void WhitespaceAroundTheDescriptionIsNormalized()
    {
        // Arrange
        const string input = "class C\n{\n    # region    // Fields   \n\n    private int _a;\n\n    #  endregion\n}";
        const string expected = """
                                class C
                                {
                                    #region // Fields

                                    private int _a;

                                    #endregion // // Fields
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a tab in front of the slashes becomes the one space, a tab inside the description becomes four spaces, and a
    /// tab behind the description is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-007")]
    [Requirement("FMT-REGION-008")]
    [Requirement("FMT-TAB-002")]
    public void TabsAroundAndInsideTheDescriptionAreReplaced()
    {
        // Arrange
        const string input = "class C\n{\n    #region\t// Fi\telds\t\n\n    private int _a;\n\n    #endregion\n}";
        const string expected = """
                                class C
                                {
                                    #region // Fi    elds

                                    private int _a;

                                    #endregion // // Fi    elds
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <c>//</c> with nothing behind it is a description, which is kept and repeated
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    [Requirement("FMT-REGION-008")]
    public void SlashesAloneAreADescription()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region //

                                 private int _a;

                                 #endregion // Stale
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region //

                                    private int _a;

                                    #endregion // //
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a description that starts with more than two slashes or with a block comment is kept and repeated
    /// </summary>
    /// <param name="description">Description of the <c>#region</c></param>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    [Requirement("FMT-REGION-008")]
    [DataRow("//// Fields")]
    [DataRow("/// <c>x</c>")]
    [DataRow("/* Fields */")]
    [DataRow("/** Fields */")]
    public void DescriptionWithAnotherCommentMarkerIsKeptAndRepeated(string description)
    {
        // Arrange
        var input = $$"""
                      class C
                      {
                          #region {{description}}

                          private int _a;

                          #endregion
                      }
                      """;
        var expected = $$"""
                         class C
                         {
                             #region {{description}}

                             private int _a;

                             #endregion // {{description}}
                         }
                         """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that each <c>#endregion</c> of a nested pair repeats the description of its own <c>#region</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    [Requirement("FMT-REGION-003")]
    [Requirement("FMT-REGION-008")]
    public void NestedDescriptionsStartingWithSlashesAreRepeatedByTheirOwnEndRegion()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region // Outer

                                 #region // Inner

                                 private int _a;

                                 #endregion

                                 #endregion
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region // Outer

                                    #region // Inner

                                    private int _a;

                                    #endregion // // Inner

                                    #endregion // // Outer
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}