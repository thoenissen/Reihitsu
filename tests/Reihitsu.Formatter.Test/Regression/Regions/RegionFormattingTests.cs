using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Regions;

/// <summary>
/// Tests for <see cref="Reihitsu.Formatter.Pipeline.FormattingPipeline"/>
/// </summary>
[TestClass]
public class RegionFormattingTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a region name starting with a lowercase letter is kept and that an endregion
    /// comment that differs from it in casing is replaced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-008")]
    [Requirement("FMT-REGION-002")]
    public void LowercaseRegionNameIsKept()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region methods

                                 void M()
                                 {
                                 }

                                 #endregion // Methods
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region methods

                                    void M()
                                    {
                                    }

                                    #endregion // methods
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a region name already starting with an uppercase letter is not changed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-008")]
    public void AlreadyUppercaseNoChange()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region Methods

                                 void M()
                                 {
                                 }

                                 #endregion // Methods
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    #region Methods

                                    void M()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a missing endregion comment is added to match the region name
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    public void EndRegionCommentSynchronizedWithRegionName()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region Methods

                                 void M()
                                 {
                                 }

                                 #endregion
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region Methods

                                    void M()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a correct endregion comment is not modified
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    public void EndRegionCommentAlreadyCorrectNoChange()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region Constructor

                                 C()
                                 {
                                 }

                                 #endregion // Constructor
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    #region Constructor

                                    C()
                                    {
                                    }

                                    #endregion // Constructor
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a mismatched endregion comment is corrected to match the region name
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    public void MismatchedEndRegionCommentCorrected()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region Methods

                                 void M()
                                 {
                                 }

                                 #endregion // Wrong
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region Methods

                                    void M()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that nested region pairs are both corrected
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-003")]
    public void NestedRegionsBothCorrected()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region outer

                                 #region inner

                                 void M()
                                 {
                                 }

                                 #endregion

                                 #endregion
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region outer

                                    #region inner

                                    void M()
                                    {
                                    }

                                    #endregion // inner

                                    #endregion // outer
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a region directive without a name is skipped and not modified
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-004")]
    public void RegionWithoutNameIsSkipped()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region

                                 void M()
                                 {
                                 }

                                 #endregion
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that multiple region pairs in one file are all corrected
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    public void MultipleRegionsAllCorrected()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region fields

                                 int _x;

                                 #endregion

                                 #region methods

                                 void M()
                                 {
                                 }

                                 #endregion
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region fields

                                    int _x;

                                    #endregion // fields

                                    #region methods

                                    void M()
                                    {
                                    }

                                    #endregion // methods
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that trailing whitespace behind an opening description that already has its one-space separator is
    /// removed while the canonical close stays unchanged, under LF and CRLF
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-007")]
    public void TrailingOpeningWhitespaceWithCanonicalCloseIsRemoved()
    {
        const string source = """
                              class C
                              {
                                  #region Fields

                                  int _value;

                                  #endregion // Fields
                              }
                              """;
        var input = source.Replace("#region Fields", "#region Fields   ");

        AssertRuleResult(input, source);
    }

    /// <summary>
    /// Verifies that a mismatched close repeats the trimmed opening description and that the whitespace behind the
    /// opening description is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-002")]
    [Requirement("FMT-REGION-007")]
    public void MismatchedCloseUsesTrimmedOpeningDescription()
    {
        const string source = """
                              class C
                              {
                                  #region Fields

                                  int _value;

                                  #endregion // Wrong
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       #region Fields

                                       int _value;

                                       #endregion // Fields
                                   }
                                   """;
        var input = source.Replace("#region Fields", "#region Fields   ");

        AssertRuleResult(input, fixedSource);
    }

    /// <summary>
    /// Verifies that a lowercase opening description with trailing whitespace is trimmed and keeps its casing, and
    /// that the bare close repeats it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-REGION-008")]
    [Requirement("FMT-REGION-002")]
    public void LowercaseTrailingOpeningAndBareCloseAreCanonicalized()
    {
        const string source = """
                              class C
                              {
                                  #region methods

                                  int _value;

                                  #endregion
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    #region methods

                                    int _value;

                                    #endregion // methods
                                }
                                """;
        var input = source.Replace("#region methods", "#region methods   ");

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that misindented region directives are aligned with their containing code
    /// </summary>
    [TestMethod]
    public void MisindentedRegionDirectivesAreAlignedWithContainingCode()
    {
        // Arrange
        const string input = """
                             class C
                             {
                             #region Methods

                                 void M()
                                 {
                                 }

                             #endregion // Methods
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region Methods

                                    void M()
                                    {
                                    }

                                    #endregion // Methods
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that code without any region directives is not modified
    /// </summary>
    [TestMethod]
    public void NoRegionsNoChanges()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    #endregion // Methods
}