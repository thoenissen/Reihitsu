using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.DocumentationComments;

/// <summary>
/// Full-pipeline tests for a <c>///</c> comment below a blank line behind <c>{ /// x</c>: the blank line goes, and the comment stays
/// a comment of its own, which is placed like any other line and not like a later line of the comment behind the brace
/// </summary>
[TestClass]
public class DocumentationCommentBelowTheOneBehindABraceTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The place behind the brace in a row's code, which stands for the comment there, the line breaks, and the second comment
    /// </summary>
    private const string CommentPlace = "@";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// The positions of the brace, each with a name, the formatted code around the comments, and the column of the block's content
    /// </summary>
    public static IEnumerable<object[]> BracePositions => [
                                                              ["Method body", CreateMethod("    { @\n        a++;\n    }"), 8],
                                                              ["Empty method body", CreateMethod("    { @\n    }"), 8],
                                                              [
                                                                  "If block",
                                                                  CreateStatement("if (a > 0)\n        { @\n            a++;\n        }"),
                                                                  12
                                                              ],
                                                              [
                                                                  "Try block",
                                                                  CreateStatement("try\n        { @\n            a++;\n        }\n        finally\n        {\n            a--;\n        }"),
                                                                  12
                                                              ],
                                                              [
                                                                  "Catch block",
                                                                  CreateStatement("try\n        {\n            a++;\n        }\n        catch\n        { @\n            a--;\n        }"),
                                                                  12
                                                              ],
                                                              [
                                                                  "Unchecked block",
                                                                  CreateStatement("unchecked\n        { @\n            a++;\n        }"),
                                                                  12
                                                              ],
                                                              [
                                                                  "Block in a switch section",
                                                                  CreateStatement("switch (a)\n        {\n            case 1:\n                { @\n                    a++;\n                }\n                break;\n        }"),
                                                                  20
                                                              ],
                                                              [
                                                                  "Switch statement",
                                                                  CreateStatement("switch (a)\n        { @\n            case 1:\n                a++;\n                break;\n        }"),
                                                                  12
                                                              ],
                                                              [
                                                                  "Lambda",
                                                                  CreateStatement("F(() =>\n          { @\n              a++;\n          });"),
                                                                  14
                                                              ],
                                                              [
                                                                  "Switch expression",
                                                                  CreateStatement("var x = a switch\n                { @\n                    1 => 2,\n                    _ => 3\n                };"),
                                                                  20
                                                              ],
                                                              [
                                                                  "Array initializer",
                                                                  CreateStatement("var x = new int[]\n                { @\n                    1,\n                    2\n                };"),
                                                                  20
                                                              ],
                                                              [
                                                                  "Object initializer",
                                                                  CreateStatement("var x = new P\n                { @\n                    A = 1,\n                    B = 2\n                };"),
                                                                  20
                                                              ],
                                                              [
                                                                  "Anonymous-object initializer",
                                                                  CreateStatement("var x = new\n                { @\n                    A = 1,\n                    B = 2\n                };"),
                                                                  20
                                                              ],
                                                              [
                                                                  "Property pattern",
                                                                  CreateStatement("if (z is\n              { @\n                  Length: 1\n              })\n        {\n            a++;\n        }"),
                                                                  18
                                                              ],
                                                              [
                                                                  "Accessor list",
                                                                  CreateType("    int _p;\n\n    int P\n    { @\n        get => _p;\n        set => _p = value;\n    }"),
                                                                  8
                                                              ],
                                                              [
                                                                  "Accessor body",
                                                                  CreateType("    int _p;\n\n    int P\n    {\n        get => _p;\n        set\n        { @\n            _p = value;\n            _p++;\n        }\n    }"),
                                                                  12
                                                              ],
                                                              [
                                                                  "Namespace in front of a using directive",
                                                                  "namespace N\n{ @\n    using System;\n\n    class C\n    {\n        int x;\n    }\n}",
                                                                  4
                                                              ],
                                                              [
                                                                  "Namespace in front of an extern alias directive",
                                                                  "namespace N\n{ @\n    extern alias A;\n\n    class C\n    {\n        int x;\n    }\n}",
                                                                  4
                                                              ],
                                                              ["Empty type", "class C\n{ @\n}", 4]
                                                          ];

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies the example of FMT-DOC-003: the blank line below the brace goes, and the comment below it is placed at the column of
    /// the block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("FMT-PIPE-021")]
    public void CommentBelowTheBlankLineIsPlacedAtTheColumnOfTheBlock()
    {
        // Arrange
        const string input = """
                             class C {
                               void M(int a) {
                                 if (a > 0) { /// why

                                   /// what
                                   a++;
                                 }
                               }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (a > 0)
                                        { /// why
                                            /// what
                                            a++;
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the comment is placed at the column of the block's content in every position of the brace, whether it was written
    /// left or right of its place and below one or two blank lines
    /// </summary>
    /// <param name="position">The name of the position</param>
    /// <param name="code">The formatted code, with the place of the comments marked</param>
    /// <param name="column">The column of the block's content</param>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-007")]
    [DynamicData(nameof(BracePositions))]
    public void CommentBelowTheBlankLineIsPlacedWithTheBlockInEveryPosition(string position, string code, int column)
    {
        // Act & Assert
        AssertSecondCommentIsPlaced(code, column, "/// x", "/// y");
    }

    /// <summary>
    /// Verifies the same behind a <c>/** */</c> and a <c>///</c> comment behind the brace
    /// </summary>
    /// <param name="position">The name of the position</param>
    /// <param name="code">The formatted code, with the place of the comments marked</param>
    /// <param name="column">The column of the block's content</param>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-BLANK-007")]
    [DynamicData(nameof(BracePositions))]
    public void CommentBelowTheBlankLineBehindTwoCommentsIsPlacedWithTheBlockInEveryPosition(string position, string code, int column)
    {
        // Act & Assert
        AssertSecondCommentIsPlaced(code, column, "/** x */ /// x", "/// y");
    }

    /// <summary>
    /// Verifies that an ordinary comment is placed in the same column, which is the layout FMT-DOC-014 demands for the documentation
    /// comment
    /// </summary>
    /// <param name="position">The name of the position</param>
    /// <param name="code">The formatted code, with the place of the comments marked</param>
    /// <param name="column">The column of the block's content</param>
    [TestMethod]
    [Requirement("FMT-BLANK-007")]
    [DynamicData(nameof(BracePositions))]
    public void OrdinaryCommentBelowTheBlankLineIsPlacedInTheSameColumn(string position, string code, int column)
    {
        // Act & Assert
        AssertSecondCommentIsPlaced(code, column, "// x", "// y");
    }

    /// <summary>
    /// Verifies the other side: without a blank line in the source, the second line is part of the comment behind the brace and keeps
    /// its column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    public void LaterLineOfTheCommentBehindTheBraceKeepsItsColumn()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 { /// x
                               /// y
                                     a++;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the other side: behind a statement the blank line stays, and the comment below it is placed with the statements
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-DOC-014")]
    public void CommentBelowTheBlankLineBehindAStatementIsPlacedWithTheStatements()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(int a)
                                 {
                                     a++; /// x

                               /// y
                                     a--;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; /// x

                                        /// y
                                        a--;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the first comment moves off the brace where it documents a declaration, and that the comment below the blank line
    /// follows it directly
    /// </summary>
    /// <param name="input">The input source text</param>
    /// <param name="expected">The expected output</param>
    [TestMethod]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-BLANK-007")]
    [Requirement("FMT-PIPE-021")]
    [DataRow("enum E\n{ /// x\n\n/// y\n    A\n}", "enum E\n{\n    /// x\n    /// y\n    A\n}", DisplayName = "Enum")]
    [DataRow("class C\n{ /// x\n\n/// y\n    int a;\n}", "class C\n{\n    /// x\n    /// y\n    int a;\n}", DisplayName = "Type")]
    [DataRow("namespace N\n{ /// x\n\n/// y\n    class C\n    {\n        int a;\n    }\n}", "namespace N\n{\n    /// x\n    /// y\n    class C\n    {\n        int a;\n    }\n}", DisplayName = "Namespace")]
    public void CommentsInFrontOfADeclarationStandDirectlyBelowEachOther(string input, string expected)
    {
        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two comments around the semicolon behind a type's brace both stand in front of the next type once the semicolon is
    /// removed, and stay as they are in a second run
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [Requirement("FMT-DOC-001")]
    [Requirement("FMT-BLANK-012")]
    [Requirement("FMT-PIPE-021")]
    public void CommentsAroundARemovedSemicolonStandDirectlyBelowEachOther()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int a;
                             } /// x
                             ;
                             /// y
                             class D
                             {
                                 int b;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int a;
                                }

                                /// x
                                /// y
                                class D
                                {
                                    int b;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the exception of FMT-PIPE-021: every phase keeps the two comments between which it removes the blank line or a token
    /// as two comments of the tree
    /// </summary>
    /// <param name="input">The input source text</param>
    [TestMethod]
    [Requirement("FMT-PIPE-021")]
    [DataRow("class C\n{\n    void M(int a)\n    { /// x\n\n        /// y\n        a++;\n    }\n}", DisplayName = "Behind the brace of a block")]
    [DataRow("enum E\n{ /// x\n\n    /// y\n    A\n}", DisplayName = "Behind the brace of an enum")]
    [DataRow("class C\n{ /// x\n\n    /// y\n    int a;\n}", DisplayName = "Behind the brace of a type")]
    [DataRow("namespace N\n{ /// x\n\n    /// y\n    class C\n    {\n    }\n}", DisplayName = "Behind the brace of a namespace")]
    [DataRow("namespace N\n{ /// x\n    using Microsoft.Win32;\n    /// y\n    using System.Text;\n\n    class C\n    {\n    }\n}", DisplayName = "Sorted below the brace of a namespace")]
    [DataRow("/// h\n\nusing Beta;\n/// v\nusing Alpha;\n\nclass C\n{\n    int x;\n}", DisplayName = "Sorted below a header with a blank line")]
    [DataRow("class C\n{\n    int a;\n} /// x\n;\n/// y\nclass D\n{\n    int b;\n}", DisplayName = "Around a removed semicolon")]
    [DataRow("class C { } /// x\n;\n/// y\nstruct S\n{\n    int b;\n}", DisplayName = "Around a semicolon that replaces the braces")]
    public void TwoCommentsThatLoseWhatStoodBetweenThemStayTwoInEveryPhase(string input)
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

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Asserts that the second comment is placed in the given column, for every written column and number of blank lines
    /// </summary>
    /// <param name="code">The formatted code, with the place of the comments marked</param>
    /// <param name="column">The column of the block's content</param>
    /// <param name="behindBrace">The comments behind the brace</param>
    /// <param name="ownLine">The comment on a line of its own</param>
    private static void AssertSecondCommentIsPlaced(string code, int column, string behindBrace, string ownLine)
    {
        var expected = code.Replace(CommentPlace, $"{behindBrace}\n{new string(' ', column)}{ownLine}");

        foreach (var writtenColumn in new[] { 2, 14 })
        {
            foreach (var blankLines in new[] { "\n", "\n\n" })
            {
                AssertRuleResult(code.Replace(CommentPlace, $"{behindBrace}\n{blankLines}{new string(' ', writtenColumn)}{ownLine}"), expected);
            }
        }
    }

    /// <summary>
    /// Creates a document that holds a method with the given body
    /// </summary>
    /// <param name="body">The body</param>
    /// <returns>The document</returns>
    private static string CreateMethod(string body)
    {
        return CreateType($"    void M(int a, string z)\n{body}");
    }

    /// <summary>
    /// Creates a document that holds a statement in a method body
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <returns>The document</returns>
    private static string CreateStatement(string statement)
    {
        return CreateMethod($"    {{\n        {statement}\n    }}");
    }

    /// <summary>
    /// Creates a document that holds the members in a type body
    /// </summary>
    /// <param name="members">The members</param>
    /// <returns>The document</returns>
    private static string CreateType(string members)
    {
        return $"class C\n{{\n{members}\n}}";
    }

    #endregion // Methods
}