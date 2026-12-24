using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.UsingDirectives;

/// <summary>
/// Full-pipeline tests for two <c>///</c> comments that sorting using directives puts directly below each other
/// </summary>
[TestClass]
public class UsingDirectiveAdjacentDocumentationCommentTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that a blank line separates the comment behind a directive from the one that leads the next directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-USING-008")]
    [Requirement("FMT-PIPE-021")]
    public void CommentThatLeadsADirectiveIsSeparatedFromTheOneBehindTheDirectiveInFront()
    {
        // Arrange
        const string input = """
                             using System.Linq; /// linq
                             using System.IO;
                             /// text
                             using System.Text;

                             namespace N;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.IO;
                                using System.Linq; /// linq

                                /// text
                                using System.Text;

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line separates the comment behind an extern alias directive from the one that leads the new first
    /// using directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-USING-008")]
    [Requirement("FMT-PIPE-021")]
    public void CommentThatLeadsTheFirstDirectiveIsSeparatedFromTheOneBehindAnExternAlias()
    {
        // Arrange
        const string input = """
                             extern alias A; /// a
                             using System.Linq;
                             /// io
                             using System.IO;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                extern alias A; /// a

                                /// io
                                using System.IO;
                                using System.Linq;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line separates the comment behind the new last directive from the one that leads a namespace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    public void CommentThatLeadsANamespaceIsSeparatedFromTheOneBehindTheNewLastDirective()
    {
        // Arrange
        const string input = """
                             using System.Linq; /// linq
                             using System.IO;
                             /// n
                             namespace N;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.IO;
                                using System.Linq; /// linq

                                /// n
                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that lines that already form one comment in the source move together and get no blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-USING-006")]
    public void LinesOfOneCommentBehindADirectiveStayTogether()
    {
        // Arrange
        const string input = """
                             using System.Linq; /// linq
                             /// text
                             using System.Text;
                             using System.IO;

                             namespace N;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.IO;
                                using System.Linq; /// linq
                                /// text
                                using System.Text;

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind the opening brace of a namespace no blank line separates the comments, and that a comment written in the column of the directives is
    /// placed like the directive it leads
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("FMT-PIPE-021")]
    public void CommentThatLeadsTheFirstDirectiveStandsDirectlyBelowTheOneBehindANamespaceBrace()
    {
        // Arrange
        const string input = """
                             namespace N
                             { /// t
                                 using Microsoft.Win32;
                                 /// v
                                 using System.Text;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                { /// t
                                    /// v
                                    using System.Text;

                                    using Microsoft.Win32;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind the opening brace of a namespace no blank line separates the comments, and that a comment written left of the directives is
    /// placed like the directive it leads
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-DOC-003")]
    public void CommentThatLeadsTheFirstDirectiveStandsDirectlyBelowTheOneBehindANamespaceBraceWrittenLeftOfItsPlace()
    {
        // Arrange
        const string input = """
                             namespace N
                             { /// t
                                 using Microsoft.Win32;
                             /// v
                                 using System.Text;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                { /// t
                                    /// v
                                    using System.Text;

                                    using Microsoft.Win32;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that behind the opening brace of a namespace no blank line separates the comments, and that a comment written right of the directives is
    /// placed like the directive it leads
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-DOC-003")]
    public void CommentThatLeadsTheFirstDirectiveStandsDirectlyBelowTheOneBehindANamespaceBraceWrittenRightOfItsPlace()
    {
        // Arrange
        const string input = """
                             namespace N
                             { /// t
                                 using Microsoft.Win32;
                                       /// v
                                 using System.Text;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                { /// t
                                    /// v
                                    using System.Text;

                                    using Microsoft.Win32;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a header and the comment that leads the new first directive become one comment, where a comment stood behind the directive between them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    public void HeaderAndLeadBetweenWhichACommentTrailedADirectiveBecomeOneComment()
    {
        // Arrange
        const string input = """
                             /// h
                             using Microsoft.Win32; /** t */ // u
                             /// v
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                /// h
                                /// v
                                using System;

                                /** t */
                                using Microsoft.Win32; // u

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an XML element that spans a header and the comment that leads the new first directive belongs to one comment, where a comment stood
    /// behind the directive between them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-DOC-004")]
    [Requirement("FMT-PIPE-004")]
    public void HeaderAndLeadWithACommonElementBetweenWhichACommentTrailedADirectiveBecomeOneComment()
    {
        // Arrange
        const string input = """
                             /// <summary>h
                             using Microsoft.Win32; /** t */
                             /// v</summary>
                             using System;

                             namespace N;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                /// <summary>
                                /// h
                                /// v
                                /// </summary>
                                using System;

                                using Microsoft.Win32; /** t */

                                namespace N;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a header and the comment that leads the new first directive become one comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    public void HeaderAndLeadBecomeOneComment()
    {
        // Arrange
        const string input = """
                             /// h
                             using Microsoft.Win32;
                             /// v
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                /// h
                                /// v
                                using System;

                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an XML element that spans a header and the comment that leads the new first directive belongs to one comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-DOC-004")]
    [Requirement("FMT-PIPE-004")]
    public void HeaderAndLeadWithACommonElementBecomeOneComment()
    {
        // Arrange
        const string input = """
                             /// <summary>h
                             using Microsoft.Win32;
                             /// v</summary>
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                /// <summary>
                                /// h
                                /// v
                                /// </summary>
                                using System;

                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the comment that leads the new first directive stands directly below a header whose blank line is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-BLANK-010")]
    [Requirement("FMT-PIPE-021")]
    public void LeadStandsDirectlyBelowAHeaderThatLosesItsBlankLine()
    {
        // Arrange
        const string input = """
                             /// h

                             using Beta;
                             /// v
                             using Alpha;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                /// h
                                /// v
                                using Alpha;

                                using Beta;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a header behind a delimited documentation comment and the comment that leads the new first directive become one comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    public void HeaderBehindADelimitedCommentAndLeadBecomeOneComment()
    {
        // Arrange
        const string input = """
                             /** a */ /// b
                             using Microsoft.Win32;
                             /// v
                             using System;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                /** a */ /// b
                                /// v
                                using System;

                                using Microsoft.Win32;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a blank line separates the comment behind the new last directive from the one that leads an attribute list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-007")]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    public void CommentThatLeadsAnAttributeListIsSeparatedFromTheOneBehindTheNewLastDirective()
    {
        // Arrange
        const string input = """
                             using System.Linq; /// linq
                             using System.IO;
                             /// a
                             [assembly: System.CLSCompliant(false)]

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System.IO;
                                using System.Linq; /// linq

                                /// a
                                [assembly: System.CLSCompliant(false)]

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}