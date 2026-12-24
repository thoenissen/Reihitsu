using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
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
    /// Verifies that an XML element that spans a lead below a blank line and the comment that moves below that lead belongs to one comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-DOC-004")]
    [Requirement("FMT-PIPE-004")]
    public void LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneComment()
    {
        // Arrange
        const string input = """
                             using System;

                             /// <summary>m
                             using Zeta; /// t</summary>
                             using Beta;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System;

                                using Beta;

                                /// <summary>
                                /// m
                                /// t
                                /// </summary>
                                using Zeta;

                                class C
                                {
                                    int x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an XML element that spans a header below another line and the comment that leads the new first directive belongs to one comment
    /// </summary>
    /// <param name="lineAbove">The line above the header</param>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-DOC-004")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("// c")]
    [DataRow("#pragma warning disable CS1")]
    public void HeaderBelowAnotherLineAndLeadWithACommonElementBecomeOneComment(string lineAbove)
    {
        // Arrange
        var input = $$"""
                      {{lineAbove}}
                      /// <summary>h
                      using Microsoft.Win32;
                      /// v</summary>
                      using System;

                      class C
                      {
                          int x;
                      }
                      """;
        var expected = $$"""
                         {{lineAbove}}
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
    /// Verifies that an XML element that spans a header and the comment that leads the new first directive belongs to one comment in an indented block, with nothing and with another line above the header
    /// </summary>
    /// <param name="lineAbove">The line above the header, with its line break, or an empty string</param>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-DOC-004")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("")]
    [DataRow("    // c\n")]
    public void HeaderAndLeadWithACommonElementBecomeOneCommentInAnIndentedBlock(string lineAbove)
    {
        // Arrange
        var input = $$"""
                      namespace N
                      {
                      {{lineAbove}}    /// <summary>h
                          using Microsoft.Win32;
                          /// v</summary>
                          using System;

                          class C
                          {
                              int x;
                          }
                      }
                      """;
        var expected = $$"""
                         namespace N
                         {
                         {{lineAbove}}    /// <summary>
                             /// h
                             /// v
                             /// </summary>
                             using System;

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
    /// Verifies that an XML element that spans a lead below a blank line and the comment that moves below that lead belongs to one comment in an indented block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    [Requirement("FMT-DOC-004")]
    [Requirement("FMT-PIPE-004")]
    public void LeadBelowABlankLineAndMovedCommentWithACommonElementBecomeOneCommentInAnIndentedBlock()
    {
        // Arrange
        const string input = """
                             namespace N
                             {
                                 using System;

                                 /// <summary>m
                                 using Zeta; /// t</summary>
                                 using Beta;

                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    using System;

                                    using Beta;

                                    /// <summary>
                                    /// m
                                    /// t
                                    /// </summary>
                                    using Zeta;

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
    /// Verifies that the <c>#endregion</c> of a region in the header stays the end of that region directly below a <c>///</c> comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-012")]
    [Requirement("FMT-PIPE-021")]
    public void EndRegionBelowACommentInTheHeaderStaysTheEndOfItsRegion()
    {
        // Arrange
        const string input = """
                             #region R

                             /// r
                             #endregion // R

                             using Beta;
                             using Alpha;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                #region R

                                /// r

                                #endregion // R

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
    /// Verifies that the <c>#endregion</c> of a region in the header stays the end of that region directly above a <c>///</c> comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-012")]
    [Requirement("FMT-PIPE-021")]
    public void EndRegionAboveACommentInTheHeaderStaysTheEndOfItsRegion()
    {
        // Arrange
        const string input = """
                             #region R

                             #endregion // R
                             /// h
                             using Beta;
                             using Alpha;

                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                #region R

                                #endregion // R

                                /// h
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
    /// Verifies that the comment that leads the new first directive stays a comment of its own directly below a header behind a delimited documentation comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    public void LeadStandsDirectlyBelowAHeaderBehindADelimitedComment()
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
    /// Verifies that a comment that moves below a lead behind a delimited comment stands in the block's column, whatever column it was written in
    /// </summary>
    /// <param name="lead">The comments that lead the directive</param>
    /// <param name="writtenColumn">The column the block is written in</param>
    [TestMethod]
    [Requirement("FMT-USING-006")]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-PIPE-021")]
    [DataRow("/* l */ /// m", 2)]
    [DataRow("/* l */ /// m", 6)]
    [DataRow("/** l */ /// m", 2)]
    [DataRow("/** l */ /// m", 6)]
    public void CommentMovedBelowALeadBehindADelimitedCommentStandsInTheColumnOfTheBlock(string lead, int writtenColumn)
    {
        // Arrange
        var indentation = new string(' ', writtenColumn);
        var input = $$"""
                      namespace N
                      {
                      {{indentation}}using System;
                      {{indentation}}{{lead}}
                      {{indentation}}using Zeta; /// t
                      {{indentation}}using Beta;

                          class C
                          {
                              int x;
                          }
                      }
                      """;
        var expected = $$"""
                         namespace N
                         {
                             using System;

                             using Beta;

                             {{lead}}
                             /// t
                             using Zeta;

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
    /// Verifies that both lines of the lead of the new first directive stand in the block's column below a header behind a delimited comment, whatever column they were written in
    /// </summary>
    /// <param name="header">The header of the block</param>
    /// <param name="writtenColumn">The column the block is written in</param>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-PIPE-021")]
    [DataRow("/** a */ /// b", 2)]
    [DataRow("/** a */ /// b", 6)]
    [DataRow("/* a */ /// b", 2)]
    [DataRow("/* a */ /// b", 6)]
    public void LeadOfTwoLinesBelowAHeaderBehindADelimitedCommentStandsInTheColumnOfTheBlock(string header, int writtenColumn)
    {
        // Arrange
        var indentation = new string(' ', writtenColumn);
        var input = $$"""
                      namespace N
                      {
                      {{indentation}}{{header}}
                      {{indentation}}using Microsoft.Win32;
                      {{indentation}}/// w
                      {{indentation}}/// v
                      {{indentation}}using System;

                          class C
                          {
                              int x;
                          }
                      }
                      """;
        var expected = $$"""
                         namespace N
                         {
                             {{header}}
                             /// w
                             /// v
                             using System;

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
    /// Verifies that both lines of the lead of the new first directive stand in column 0 below the header of a compilation unit behind a delimited comment
    /// </summary>
    /// <param name="header">The header of the block</param>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-PIPE-021")]
    [DataRow("/** a */ /// b")]
    [DataRow("/* a */ /// b")]
    public void LeadOfTwoLinesBelowAHeaderBehindADelimitedCommentStandsInColumnZero(string header)
    {
        // Arrange
        var input = $$"""
                      {{header}}
                      using Microsoft.Win32;
                        /// w
                            /// v
                      using System;

                      class C
                      {
                          int x;
                      }
                      """;
        var expected = $$"""
                         {{header}}
                         /// w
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
    /// Verifies that the reorder does not join a comment to one behind a delimited comment, so the tree holds two comments after every phase
    /// </summary>
    /// <param name="input">The input source text</param>
    [TestMethod]
    [Requirement("FMT-USING-010")]
    [Requirement("FMT-PIPE-021")]
    [DataRow("using System;\n/* l */ /// m\nusing Zeta; /// t\nusing Beta;\n\nclass C\n{\n}", DisplayName = "Moved comment below a lead")]
    [DataRow("/** a */ /// b\nusing Microsoft.Win32;\n/// v\nusing System;", DisplayName = "Lead below a header")]
    public void CommentBelowOneBehindADelimitedCommentStaysOnItsOwnInEveryPhase(string input)
    {
        foreach (var endOfLine in _lineEndings)
        {
            foreach (var phase in ObservedPipeline.Run(NormalizeLineEndings(input, endOfLine), endOfLine))
            {
                var count = phase.Output.DescendantTrivia().Count(trivia => trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia));

                Assert.AreEqual(2, count, $"{phase.Name} under {DescribeLineEnding(endOfLine)} line endings");
            }
        }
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