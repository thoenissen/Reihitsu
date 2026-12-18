using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// An accessor list with an attribute on an accessor is judged without what follows its closing brace: a property's
/// initializer, however many lines it spans and whatever makes it span them, keeps no such list from staying on the
/// property's line, and the initializer is laid out as it is for the same property without the attribute (FMT-BREAK-024)
/// </summary>
[TestClass]
public class AttributedAccessorListInitializerTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the example of the requirement: the list stays on the property's line whether the formatter lays the value
    /// out over several lines, the author wrote it so, or a comment keeps the equals sign on a line of its own, and a list
    /// written over several lines is laid out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void InitializerExampleOfTheRequirement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 X P { [A] get; set; } = new X { A = 1 };

                                 int U { [A] get; set; } = Compute(1,
                                                                   2);

                                 int V { [A] get; set; } // v
                                     = 1;

                                 int W
                                 {
                                     [A] get; set;
                                 } = 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    X P { [A] get; set; } = new X
                                                            {
                                                                A = 1
                                                            };

                                    int U { [A] get; set; } = Compute(1,
                                                                      2);

                                    int V { [A] get; set; } // v
                                        = 1;

                                    int W
                                    {
                                        [A]
                                        get;
                                        set;
                                    } = 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an accessor list whose accessor carries one list of two attributes stays on the property's line behind
    /// an object creation the formatter lays out over several lines, and that the list keeps its merged shape
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void MergedAccessorAttributeListStaysOnThePropertyLineBehindAMultiLineObjectCreation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 X R { [A, B] get; set; } = new X { A = 1 };
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    X R { [A, B] get; set; } = new X
                                                               {
                                                                   A = 1
                                                               };
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed accessor list stays on the property's line behind a verbatim string literal that spans
    /// several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineBehindAMultiLineVerbatimString()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 string S { [A] get; set; } = @"a
                             b";
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an attributed accessor list stays on the property's line behind a lambda with a block body, and that the
    /// block is aligned as it is without the attribute
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineBehindALambdaBlock()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 Func<int> T { [A] get; set; } = () =>
                                 {
                                     return 1;
                                 };
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    Func<int> T { [A] get; set; } = () =>
                                                                    {
                                                                        return 1;
                                                                    };
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed accessor list stays on the property's line behind a collection expression the formatter
    /// lays out over several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineBehindAMultiLineCollectionExpression()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int[] L { [A] get; set; } = [1,
                                     2];
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int[] L { [A] get; set; } = [
                                                                    1,
                                                                    2
                                                                ];
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed accessor list stays on the property's line behind a switch expression the formatter lays
    /// out over several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineBehindASwitchExpression()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M { [A] get; set; } = 1 switch { _ => 2 };
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M { [A] get; set; } = 1 switch
                                                              {
                                                                  _ => 2
                                                              };
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed accessor list stays on the property's line behind an anonymous object creation the
    /// formatter lays out over several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineBehindAnAnonymousObjectCreation()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 object N { [A] get; set; } = new { A = 1 };
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    object N { [A] get; set; } = new
                                                                 {
                                                                     A = 1
                                                                 };
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed accessor list stays on the property's line behind a member-access chain written over two
    /// lines, and that the chain's second link is aligned as it is without the attribute
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineBehindAMultiLineChain()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int O { [A] get; set; } = new[] { 1 }.Select(x => x)
                                     .First();
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int O { [A] get; set; } = new[] { 1 }.Select(x => x)
                                                                         .First();
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed accessor list stays on the property's line behind a raw string literal, and that the
    /// literal's content and closing quotes move under its opening quotes as they do without the attribute
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineBehindARawString()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 string R { [A] get; set; } = """
                                     a
                                     """;
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    string R { [A] get; set; } = """
                                                                 a
                                                                 """;
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed accessor list stays on the property's line when a block comment on a line of its own
    /// stands in front of the initializer's equals sign, and that the gap gets the output it has without the attribute
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineWhenABlockCommentLineStandsInFrontOfTheEqualsSign()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int G { [A] get; set; }
                                     /* g */
                                     = 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int G { [A] get; set; }

                                        /* g */
                                        = 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed accessor list stays on the property's line when a block comment stands between the list
    /// and the equals sign on the list's line and the value spans two lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineWithABlockCommentInFrontOfTheEqualsSignOnItsLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int K { [A] get; set; } /* k */ = 1 +
                                                                   2;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int K { [A] get; set; } /* k */ = 1
                                                                      + 2;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed accessor list stays on the property's line when a delimited documentation comment stands
    /// between the list and the equals sign, and that the comment is relocated as it is without the attribute
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineWithADelimitedDocumentationCommentInFrontOfTheEqualsSign()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int E { [A] get; set; } /** e */ = 1 +
                                                                    2;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int E { [A] get; set; }

                                        /** e */ = 1
                                                   + 2;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed accessor list stays on the property's line when a pragma directive stands in front of the
    /// initializer's equals sign
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineWithAPragmaDirectiveInFrontOfTheEqualsSign()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int H { [A] get; set; }
                             #pragma warning disable CS0169
                                     = 1;
                             #pragma warning restore CS0169
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an attributed accessor list stays on the property's line when a conditional directive with disabled text
    /// stands in front of the initializer's equals sign
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineWithAConditionalDirectiveInFrontOfTheEqualsSign()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int D { [A] get; set; }
                             #if DEBUG
                                     = 1;
                             #else
                                     = 2;
                             #endif
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a line break in front of the initializer's equals sign, which the phase joins, leaves an attributed
    /// accessor list on the property's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListStaysOnThePropertyLineWhenTheEqualsSignIsJoined()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int F { [A] get; set; }
                                     = 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int F { [A] get; set; } = 1;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an accessor list whose second accessor carries the attribute stays on the property's line behind an
    /// object creation the formatter lays out over several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AccessorListWithAttributedSecondAccessorStaysOnThePropertyLineBehindAMultiLineInitializer()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 X Q { get; [A] set; } = new X { A = 1 };
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    X Q { get; [A] set; } = new X
                                                            {
                                                                A = 1
                                                            };
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an accessor list whose init accessor carries the attribute stays on the property's line behind an object
    /// creation the formatter lays out over several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AccessorListWithAttributedInitAccessorStaysOnThePropertyLineBehindAMultiLineInitializer()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 X I { get; [A] init; } = new X { A = 1 };
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    X I { get; [A] init; } = new X
                                                             {
                                                                 A = 1
                                                             };
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a property whose modifier the phase joins onto its line keeps its attributed accessor list on that line
    /// behind an object creation the formatter lays out over several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void JoinedPropertyKeepsItsAttributedAccessorListOnItsLineBehindAMultiLineInitializer()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public
                                     X Y { [A] get; set; } = new X { A = 1 };
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public X Y { [A] get; set; } = new X
                                                                   {
                                                                       A = 1
                                                                   };
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed accessor list whose opening brace stands on a line of its own is laid out over several
    /// lines also behind an initializer, and that the initializer follows the closing brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void AttributedAccessorListWithItsOpeningBraceOnALineOfItsOwnIsLaidOutBehindAMultiLineInitializer()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 X P
                                 { [A] get; set; } = new X { A = 1 };
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    X P
                                    {
                                        [A]
                                        get;
                                        set;
                                    } = new X
                                        {
                                            A = 1
                                        };
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attributed accessor list written over several lines is laid out over several lines behind an
    /// initializer written over two lines, and that the initializer keeps its layout behind the closing brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void MultiLineAttributedAccessorListIsLaidOutBehindAMultiLineInitializer()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int Z
                                 {
                                     [A] get; set;
                                 } = Compute(1,
                                             2);
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int Z
                                    {
                                        [A]
                                        get;
                                        set;
                                    } = Compute(1,
                                                2);
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the merged attribute list of an accessor in an accessor list written over several lines is split into
    /// one list per attribute behind an initializer the formatter lays out over several lines, as the list is laid out
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-032")]
    public void MultiLineAccessorListSplitsTheMergedAttributeListBehindAMultiLineInitializer()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 X W
                                 {
                                     [A, B] get; set;
                                 } = new X { A = 1 };
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    X W
                                    {
                                        [A]
                                        [B]
                                        get;
                                        set;
                                    } = new X
                                        {
                                            A = 1
                                        };
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    #endregion // Methods
}