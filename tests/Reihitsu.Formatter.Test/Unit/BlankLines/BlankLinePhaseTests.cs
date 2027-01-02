using System.Threading;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.BlankLines;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.BlankLines;

/// <summary>
/// Tests for <see cref="BlankLinePhase"/>
/// </summary>
[TestClass]
public class BlankLinePhaseTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a blank line is inserted before a try statement when preceded by another statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-001")]
    public void InsertsBlankLineBeforeTryStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var x = 1;
                                     try { } catch { }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;

                                        try { } catch { }
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a blank line is inserted before an if statement when preceded by another statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-001")]
    public void InsertsBlankLineBeforeIfStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var x = 1;
                                     if (x > 0) { }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;

                                        if (x > 0) { }
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a blank line is inserted before a return statement when preceded by another statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-001")]
    public void InsertsBlankLineBeforeReturnStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M()
                                 {
                                     var x = 1;
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M()
                                    {
                                        var x = 1;

                                        return x;
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a blank line is inserted before a foreach statement when preceded by another statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-001")]
    public void InsertsBlankLineBeforeForEachStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var items = new int[0];
                                     foreach (var item in items) { }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var items = new int[0];

                                        foreach (var item in items) { }
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a blank line is inserted before a while statement when preceded by another statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-001")]
    public void InsertsBlankLineBeforeWhileStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var x = 1;
                                     while (x > 0) { x--; }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;

                                        while (x > 0) { x--; }
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a blank line is inserted before a throw statement when preceded by another statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-001")]
    public void InsertsBlankLineBeforeThrowStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var x = 1;
                                     throw new System.Exception();
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;

                                        throw new System.Exception();
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that a blank line is inserted before a switch statement when preceded by another statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-001")]
    public void InsertsBlankLineBeforeSwitchStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var x = 1;
                                     switch (x)
                                     {
                                         case 1:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;

                                        switch (x)
                                        {
                                            case 1:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that no blank line is inserted before the first statement in a block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-001")]
    public void DoesNotInsertBlankLineForFirstStatementInBlock()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     return;
                                 }
                             }
                             """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(input, actual);
    }

    /// <summary>
    /// Verifies that no blank line is inserted after an else keyword before a statement
    /// </summary>
    [TestMethod]
    public void DoesNotInsertBlankLineAfterElseKeyword()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     if (true)
                                     {
                                     }
                                     else
                                     {
                                         return;
                                     }
                                 }
                             }
                             """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(input, actual);
    }

    /// <summary>
    /// Verifies that no blank line is inserted after a case label for the first statement in the section
    /// </summary>
    [TestMethod]
    public void DoesNotInsertBlankLineAfterCaseLabel()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     switch (1)
                                     {
                                         case 1:
                                             break;
                                     }
                                 }
                             }
                             """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(input, actual);
    }

    /// <summary>
    /// Verifies that blank lines after an opening brace are removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-007")]
    public void RemovesBlankLineAfterOpenBrace()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {

                                     var x = 1;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that the mandatory line break after a multi-line documentation comment is preserved
    /// when no blank line separates the comment from its declaration
    /// </summary>
    [TestMethod]
    public void PreservesLineBreakAfterMultiLineDocumentationComment()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /** <summary>
                                  * Does something.
                                  * </summary> */
                                 void M()
                                 {
                                 }
                             }
                             """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(input, actual);
    }

    /// <summary>
    /// Verifies that the mandatory CRLF after a multi-line documentation comment is preserved
    /// when no blank line separates the comment from its declaration
    /// </summary>
    [TestMethod]
    public void PreservesCrlfAfterMultiLineDocumentationComment()
    {
        // Arrange
        const string inputWithLf = """
                                   class C
                                   {
                                       /** <summary>
                                        * Does something.
                                        * </summary> */
                                       void M()
                                       {
                                       }
                                   }
                                   """;
        var input = inputWithLf.ReplaceLineEndings("\r\n");

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(input, actual);
    }

    /// <summary>
    /// Verifies that a genuine blank line after a multi-line documentation comment is removed
    /// while the mandatory line break before the declaration is preserved
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-010")]
    public void RemovesBlankLineAfterMultiLineDocumentationComment()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /** <summary>
                                  * Does something.
                                  * </summary> */

                                 void M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /** <summary>
                                     * Does something.
                                     * </summary> */
                                    void M()
                                    {
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
        Assert.AreEqual(expected, ApplyRewriter(actual));
    }

    /// <summary>
    /// Verifies that a genuine blank line after a single-line documentation comment is still removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-010")]
    public void RemovesBlankLineAfterSingleLineDocumentationComment()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /// <summary>
                                 /// Does something.
                                 /// </summary>

                                 void M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /// <summary>
                                    /// Does something.
                                    /// </summary>
                                    void M()
                                    {
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that removing a blank line after a documentation comment preserves an ordinary comment
    /// in the gap before the declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-010")]
    public void PreservesCommentAfterDocumentationBlankLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /** <summary>Does something.</summary> */

                                 // Keep this comment.
                                 void M()
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /** <summary>Does something.</summary> */
                                    // Keep this comment.
                                    void M()
                                    {
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
        Assert.AreEqual(expected, ApplyRewriter(actual));
    }

    /// <summary>
    /// Verifies that removing a blank line after a documentation comment preserves a preprocessor directive
    /// in the gap before the declaration
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-010")]
    public void PreservesDirectiveAfterDocumentationBlankLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /** <summary>Does something.</summary> */

                             #if !DEBUG
                                 void M()
                                 {
                                 }
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    /** <summary>Does something.</summary> */
                                #if !DEBUG
                                    void M()
                                    {
                                    }
                                #endif
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
        Assert.AreEqual(expected, ApplyRewriter(actual));
    }

    /// <summary>
    /// Verifies that the blank line after a comment that documents nothing stays, because the declaration below it is
    /// disabled text
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-010")]
    public void KeepsBlankLineBelowDocumentationCommentAboveDisabledDeclaration()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 /** <summary>Does something.</summary> */

                             #if DEBUG
                                 void M()
                                 {
                                 }
                             #endif
                             }
                             """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(input, actual);
    }

    /// <summary>
    /// Verifies that no duplicate blank line is inserted when one already exists before a statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-001")]
    public void PreservesExistingBlankLineBeforeStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int M()
                                 {
                                     var x = 1;

                                     return x;
                                 }
                             }
                             """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(input, actual);
    }

    /// <summary>
    /// Verifies that blank lines are inserted between switch sections when the previous section ends with a break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-004")]
    public void HandlesSwitchSectionBlankLines()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     switch (1)
                                     {
                                         case 1:
                                             break;
                                         case 2:
                                             break;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        switch (1)
                                        {
                                            case 1:
                                                break;

                                            case 2:
                                                break;
                                        }
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that extra blank lines before a commented statement are collapsed to a single blank line without merging the comment with the statement
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-011")]
    public void CollapsesExtraBlankLinesBeforeCommentedStatement()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var value = 0;


                                     // Keep comment on its own line
                                     if (value > 0)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var value = 0;

                                        // Keep comment on its own line
                                        if (value > 0)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that blank lines are correctly inserted in nested blocks
    /// </summary>
    [TestMethod]
    public void HandlesNestedBlocks()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var x = 1;
                                     if (x > 0)
                                     {
                                         var y = 2;
                                         return;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                        var x = 1;

                                        if (x > 0)
                                        {
                                            var y = 2;

                                            return;
                                        }
                                    }
                                }
                                """;

        // Act
        var actual = ApplyRewriter(input);

        // Assert
        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Verifies that the blank line is inserted before #endregion, not after the following #region
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BLANK-013")]
    public void InsertsBlankLineBeforeEndRegionNotAfterNextRegion()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region Constructor

                                 public C()
                                 {
                                 }
                                 #endregion // Constructor

                                 #region Properties

                                 public string Value { get; }

                                 #endregion // Properties
                             }
                             """;

        const string expected = """
                                class C
                                {
                                    #region Constructor

                                    public C()
                                    {
                                    }

                                    #endregion // Constructor

                                    #region Properties

                                    public string Value { get; }

                                    #endregion // Properties
                                }
                                """;

        // Act & Assert
        var actual = ApplyRewriter(input);

        Assert.AreEqual(expected, actual);
    }

    /// <summary>
    /// Applies the <see cref="BlankLinePhase"/> to the given source text
    /// </summary>
    /// <param name="source">The source text to rewrite</param>
    /// <returns>The rewritten source text</returns>
    private static string ApplyRewriter(string source)
    {
        var tree = CSharpSyntaxTree.ParseText(source);
        var context = new FormattingContext(Environment.NewLine);
        var result = new BlankLinePhase().Execute(tree.GetRoot(), context, CancellationToken.None);

        return result.ToFullString();
    }

    #endregion // Methods
}