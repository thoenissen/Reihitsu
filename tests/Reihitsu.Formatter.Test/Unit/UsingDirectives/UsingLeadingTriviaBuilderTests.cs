using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Pipeline.UsingDirectives.Utilities;

namespace Reihitsu.Formatter.Test.Unit.UsingDirectives;

/// <summary>
/// Tests for <see cref="UsingLeadingTriviaBuilder"/>, the leading-trivia reconstruction half of the
/// using-directive ordering phase. These pin how indentation, attached comments and group separators
/// are rebuilt independently of the ordering policy
/// </summary>
[TestClass]
public class UsingLeadingTriviaBuilderTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the whitespace prefix stops at the first significant trivia
    /// </summary>
    [TestMethod]
    public void GetWhitespacePrefixStopsAtFirstSignificantTrivia()
    {
        // Arrange
        var triviaList = SyntaxFactory.TriviaList(SyntaxFactory.Whitespace("    "),
                                                  SyntaxFactory.Comment("// note"),
                                                  SyntaxFactory.Whitespace("  "));

        // Act
        var result = UsingLeadingTriviaBuilder.GetWhitespacePrefix(triviaList);

        // Assert
        Assert.AreEqual("    ", result.ToFullString());
    }

    /// <summary>
    /// Verifies that an empty prefix is returned when the first trivia is significant
    /// </summary>
    [TestMethod]
    public void GetWhitespacePrefixReturnsEmptyWhenFirstTriviaIsSignificant()
    {
        // Arrange
        var triviaList = SyntaxFactory.TriviaList(SyntaxFactory.Comment("// note"));

        // Act
        var result = UsingLeadingTriviaBuilder.GetWhitespacePrefix(triviaList);

        // Assert
        Assert.AreEqual(string.Empty, result.ToFullString());
    }

    /// <summary>
    /// Verifies that the whole list is returned when it contains only whitespace and end-of-line trivia
    /// </summary>
    [TestMethod]
    public void GetWhitespacePrefixReturnsWholeListWhenAllWhitespace()
    {
        // Arrange
        var triviaList = SyntaxFactory.TriviaList(SyntaxFactory.EndOfLine("\n"), SyntaxFactory.Whitespace("    "));

        // Act
        var result = UsingLeadingTriviaBuilder.GetWhitespacePrefix(triviaList);

        // Assert
        Assert.AreEqual("\n    ", result.ToFullString());
    }

    /// <summary>
    /// Verifies that the first directive without significant trivia receives the shared prefix
    /// </summary>
    [TestMethod]
    public void CreateLeadingTriviaForFirstDirectiveReturnsPrefix()
    {
        // Arrange
        var usingDirective = ParseFirstUsing("using System;");
        var prefix = SyntaxFactory.TriviaList(SyntaxFactory.Whitespace("    "));

        // Act
        var result = UsingLeadingTriviaBuilder.CreateLeadingTrivia(usingDirective,
                                                                   prefix,
                                                                   startsNewGroup: false,
                                                                   isFirst: true,
                                                                   lineIndentation: null,
                                                                   "\n");

        // Assert
        Assert.AreEqual("    ", result.ToFullString());
    }

    /// <summary>
    /// Verifies that a following directive in the same group keeps only its indentation
    /// </summary>
    [TestMethod]
    public void CreateLeadingTriviaForSameGroupReturnsIndentationOnly()
    {
        // Arrange
        var usingDirective = ParseFirstUsing("using System;").WithLeadingTrivia(SyntaxFactory.Whitespace("    "));

        // Act
        var result = UsingLeadingTriviaBuilder.CreateLeadingTrivia(usingDirective,
                                                                   SyntaxFactory.TriviaList(),
                                                                   startsNewGroup: false,
                                                                   isFirst: false,
                                                                   lineIndentation: null,
                                                                   "\n");

        // Assert
        Assert.AreEqual("    ", result.ToFullString());
    }

    /// <summary>
    /// Verifies that a following directive starting a new group is prefixed with a blank line
    /// </summary>
    [TestMethod]
    public void CreateLeadingTriviaForNewGroupPrependsEndOfLine()
    {
        // Arrange
        var usingDirective = ParseFirstUsing("using System;").WithLeadingTrivia(SyntaxFactory.Whitespace("    "));

        // Act
        var result = UsingLeadingTriviaBuilder.CreateLeadingTrivia(usingDirective,
                                                                   SyntaxFactory.TriviaList(),
                                                                   startsNewGroup: true,
                                                                   isFirst: false,
                                                                   lineIndentation: null,
                                                                   "\n");

        // Assert
        Assert.AreEqual("\n    ", result.ToFullString());
    }

    /// <summary>
    /// Verifies that an attached comment and its indentation survive a new-group move
    /// </summary>
    [TestMethod]
    public void CreateLeadingTriviaForNewGroupPreservesAttachedComment()
    {
        // Arrange
        var leadingTrivia = SyntaxFactory.TriviaList(SyntaxFactory.Whitespace("    "),
                                                     SyntaxFactory.Comment("// keep"),
                                                     SyntaxFactory.EndOfLine("\n"),
                                                     SyntaxFactory.Whitespace("    "));
        var usingDirective = ParseFirstUsing("using System;").WithLeadingTrivia(leadingTrivia);

        // Act
        var result = UsingLeadingTriviaBuilder.CreateLeadingTrivia(usingDirective,
                                                                   SyntaxFactory.TriviaList(),
                                                                   startsNewGroup: true,
                                                                   isFirst: false,
                                                                   lineIndentation: null,
                                                                   "\n");

        // Assert
        Assert.AreEqual("\n    // keep\n    ", result.ToFullString());
    }

    /// <summary>
    /// Verifies that the first directive keeps its attached comment after the shared prefix
    /// </summary>
    [TestMethod]
    public void CreateLeadingTriviaForFirstDirectivePreservesAttachedComment()
    {
        // Arrange
        var leadingTrivia = SyntaxFactory.TriviaList(SyntaxFactory.Comment("// header"), SyntaxFactory.EndOfLine("\n"));
        var usingDirective = ParseFirstUsing("using System;").WithLeadingTrivia(leadingTrivia);
        var prefix = SyntaxFactory.TriviaList(SyntaxFactory.Whitespace("  "));

        // Act
        var result = UsingLeadingTriviaBuilder.CreateLeadingTrivia(usingDirective,
                                                                   prefix,
                                                                   startsNewGroup: false,
                                                                   isFirst: true,
                                                                   lineIndentation: null,
                                                                   "\n");

        // Assert
        Assert.AreEqual("  // header\n", result.ToFullString());
    }

    /// <summary>
    /// Verifies that a comment block separated from the directive by a blank line becomes the whole
    /// header, leaving nothing attached to the directive
    /// </summary>
    [TestMethod]
    public void SplitOriginalFirstHeaderTriviaReturnsWholeBlockAsHeaderWhenSeparatedByBlankLine()
    {
        // Arrange
        var leadingTrivia = SyntaxFactory.TriviaList(SyntaxFactory.Comment("// header"),
                                                     SyntaxFactory.EndOfLine("\n"),
                                                     SyntaxFactory.EndOfLine("\n"));

        // Act
        var (header, remainder) = UsingLeadingTriviaBuilder.SplitOriginalFirstHeaderTrivia(leadingTrivia);

        // Assert
        Assert.AreEqual("// header\n\n", header.ToFullString());
        Assert.AreEqual(string.Empty, remainder.ToFullString());
    }

    /// <summary>
    /// Verifies that a comment with no blank line before the directive is still treated as header
    /// trivia, since the directive is about to be reordered away from the first position
    /// </summary>
    [TestMethod]
    public void SplitOriginalFirstHeaderTriviaTreatsWholeBlockAsHeaderWhenNoBlankLineSeparatesDirective()
    {
        // Arrange
        var leadingTrivia = SyntaxFactory.TriviaList(SyntaxFactory.Comment("// note"), SyntaxFactory.EndOfLine("\n"));

        // Act
        var (header, remainder) = UsingLeadingTriviaBuilder.SplitOriginalFirstHeaderTrivia(leadingTrivia);

        // Assert
        Assert.AreEqual("// note\n", header.ToFullString());
        Assert.AreEqual(string.Empty, remainder.ToFullString());
    }

    /// <summary>
    /// Verifies that a comment following the last blank line stays out of the header and is returned
    /// as the remainder that keeps traveling with the directive
    /// </summary>
    [TestMethod]
    public void SplitOriginalFirstHeaderTriviaKeepsCommentAfterLastBlankLineAsRemainder()
    {
        // Arrange
        var leadingTrivia = SyntaxFactory.TriviaList(SyntaxFactory.Comment("// header"),
                                                     SyntaxFactory.EndOfLine("\n"),
                                                     SyntaxFactory.EndOfLine("\n"),
                                                     SyntaxFactory.Comment("// attached"),
                                                     SyntaxFactory.EndOfLine("\n"));

        // Act
        var (header, remainder) = UsingLeadingTriviaBuilder.SplitOriginalFirstHeaderTrivia(leadingTrivia);

        // Assert
        Assert.AreEqual("// header\n\n", header.ToFullString());
        Assert.AreEqual("// attached\n", remainder.ToFullString());
    }

    /// <summary>
    /// Verifies that indentation before the first significant trivia is excluded from the header so it
    /// is not duplicated with the whitespace prefix the caller already tracks separately
    /// </summary>
    [TestMethod]
    public void SplitOriginalFirstHeaderTriviaExcludesIndentationBeforeFirstSignificantTrivia()
    {
        // Arrange
        var leadingTrivia = SyntaxFactory.TriviaList(SyntaxFactory.Whitespace("    "),
                                                     SyntaxFactory.Comment("// header"),
                                                     SyntaxFactory.EndOfLine("\n"),
                                                     SyntaxFactory.EndOfLine("\n"),
                                                     SyntaxFactory.Whitespace("    "));

        // Act
        var (header, remainder) = UsingLeadingTriviaBuilder.SplitOriginalFirstHeaderTrivia(leadingTrivia);

        // Assert
        Assert.AreEqual("// header\n\n", header.ToFullString());
        Assert.AreEqual("    ", remainder.ToFullString());
    }

    /// <summary>
    /// Verifies that trivia without any comment produces an empty header and returns the trivia
    /// unchanged as the remainder
    /// </summary>
    [TestMethod]
    public void SplitOriginalFirstHeaderTriviaReturnsEmptyHeaderWhenNoSignificantTrivia()
    {
        // Arrange
        var leadingTrivia = SyntaxFactory.TriviaList(SyntaxFactory.Whitespace("    "));

        // Act
        var (header, remainder) = UsingLeadingTriviaBuilder.SplitOriginalFirstHeaderTrivia(leadingTrivia);

        // Assert
        Assert.AreEqual(string.Empty, header.ToFullString());
        Assert.AreEqual("    ", remainder.ToFullString());
    }

    /// <summary>
    /// Parses the given source and returns the first using directive
    /// </summary>
    /// <param name="code">The C# code to parse</param>
    /// <returns>The first using directive</returns>
    private UsingDirectiveSyntax ParseFirstUsing(string code)
    {
        var tree = CSharpSyntaxTree.ParseText(code, cancellationToken: TestContext.CancellationToken);
        var root = (CompilationUnitSyntax)tree.GetRoot(TestContext.CancellationToken);

        return root.Usings[0];
    }

    #endregion // Methods
}