using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Test.Unit.LineBreaks;

/// <summary>
/// Tests for <see cref="LineBreakDetection"/>
/// </summary>
[TestClass]
public class LineBreakDetectionTests
{
    #region Methods

    /// <summary>
    /// Verifies that a node spanning a single line is not reported as multi-line
    /// </summary>
    [TestMethod]
    public void IsMultiLineReturnsFalseForSingleLineNode()
    {
        // Arrange
        var statement = SyntaxFactory.ParseStatement("var x = 1;");

        // Act
        var result = LineBreakDetection.IsMultiLine(statement);

        // Assert
        Assert.IsFalse(result, "A single-line node should not be reported as multi-line.");
    }

    /// <summary>
    /// Verifies that a node spanning multiple lines is reported as multi-line
    /// </summary>
    [TestMethod]
    public void IsMultiLineReturnsTrueForMultiLineNode()
    {
        // Arrange
        var statement = SyntaxFactory.ParseStatement("var x =\n    1;");

        // Act
        var result = LineBreakDetection.IsMultiLine(statement);

        // Assert
        Assert.IsTrue(result, "A node spanning multiple lines should be reported as multi-line.");
    }

    /// <summary>
    /// Verifies that a node whose own text is single-line is not reported as multi-line when a
    /// blank line precedes it in leading trivia.
    /// </summary>
    [TestMethod]
    public void IsMultiLineReturnsFalseForSingleLineNodeWithLeadingBlankLine()
    {
        // Arrange
        var statement = SyntaxFactory.ParseStatement("\n\nvar x = 1;");

        // Act
        var result = LineBreakDetection.IsMultiLine(statement);

        // Assert
        Assert.IsFalse(result, "A single-line node preceded by a blank line should not be reported as multi-line.");
    }

    /// <summary>
    /// Verifies that a node whose own text is single-line is not reported as multi-line when a
    /// comment line precedes it in leading trivia.
    /// </summary>
    [TestMethod]
    public void IsMultiLineReturnsFalseForSingleLineNodeWithLeadingCommentLine()
    {
        // Arrange
        var statement = SyntaxFactory.ParseStatement("// note\nvar x = 1;");

        // Act
        var result = LineBreakDetection.IsMultiLine(statement);

        // Assert
        Assert.IsFalse(result, "A single-line node preceded by a comment line should not be reported as multi-line.");
    }

    /// <summary>
    /// Verifies that a node whose own text is single-line is not reported as multi-line when a
    /// trailing comment on its last token pushes trailing trivia onto a new line.
    /// </summary>
    [TestMethod]
    public void IsMultiLineReturnsFalseForSingleLineNodeWithTrailingCommentLine()
    {
        // Arrange
        var statement = SyntaxFactory.ParseStatement("var x = 1; // note\n");

        // Act
        var result = LineBreakDetection.IsMultiLine(statement);

        // Assert
        Assert.IsFalse(result, "A single-line node followed by a trailing comment should not be reported as multi-line.");
    }

    #endregion // Methods
}