using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Core.Test;

/// <summary>
/// Contains unit tests for <see cref="AdjacentTokenSpacingUtilities"/>
/// </summary>
[TestClass]
public class AdjacentTokenSpacingUtilitiesTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a colon spaced on both sides is reported as spaced on both sides
    /// </summary>
    [TestMethod]
    public void DetermineLineBreakTolerantSpacingReturnsBothSidesSpacedWhenBothSidesHaveASpace()
    {
        var (token, sourceText) = GetColonToken("class C : System.IDisposable { }");

        var (hasLeadingSpace, hasTrailingSpace) = AdjacentTokenSpacingUtilities.DetermineLineBreakTolerantSpacing(token, sourceText);

        Assert.IsTrue(hasLeadingSpace);
        Assert.IsTrue(hasTrailingSpace);
    }

    /// <summary>
    /// Verifies that a colon without a leading space is reported as unspaced on the leading side
    /// </summary>
    [TestMethod]
    public void DetermineLineBreakTolerantSpacingReturnsLeadingSideUnspacedWhenLeadingSpaceIsMissing()
    {
        var (token, sourceText) = GetColonToken("class C: System.IDisposable { }");

        var (hasLeadingSpace, hasTrailingSpace) = AdjacentTokenSpacingUtilities.DetermineLineBreakTolerantSpacing(token, sourceText);

        Assert.IsFalse(hasLeadingSpace);
        Assert.IsTrue(hasTrailingSpace);
    }

    /// <summary>
    /// Verifies that a colon without a trailing space is reported as unspaced on the trailing side
    /// </summary>
    [TestMethod]
    public void DetermineLineBreakTolerantSpacingReturnsTrailingSideUnspacedWhenTrailingSpaceIsMissing()
    {
        var (token, sourceText) = GetColonToken("class C :System.IDisposable { }");

        var (hasLeadingSpace, hasTrailingSpace) = AdjacentTokenSpacingUtilities.DetermineLineBreakTolerantSpacing(token, sourceText);

        Assert.IsTrue(hasLeadingSpace);
        Assert.IsFalse(hasTrailingSpace);
    }

    /// <summary>
    /// Verifies that a colon starting a continuation line is treated as spaced on the leading side, because a
    /// line break already satisfies the spacing requirement
    /// </summary>
    [TestMethod]
    public void DetermineLineBreakTolerantSpacingTreatsLeadingLineBreakAsSpaced()
    {
        var (token, sourceText) = GetColonToken("class C\n    : System.IDisposable { }");

        var (hasLeadingSpace, hasTrailingSpace) = AdjacentTokenSpacingUtilities.DetermineLineBreakTolerantSpacing(token, sourceText);

        Assert.IsTrue(hasLeadingSpace);
        Assert.IsTrue(hasTrailingSpace);
    }

    /// <summary>
    /// Verifies that a colon whose neighbour starts on the next line is treated as spaced on the trailing
    /// side, because a line break already satisfies the spacing requirement
    /// </summary>
    [TestMethod]
    public void DetermineLineBreakTolerantSpacingTreatsTrailingLineBreakAsSpaced()
    {
        var (token, sourceText) = GetColonToken("class C :\n    System.IDisposable { }");

        var (hasLeadingSpace, hasTrailingSpace) = AdjacentTokenSpacingUtilities.DetermineLineBreakTolerantSpacing(token, sourceText);

        Assert.IsTrue(hasLeadingSpace);
        Assert.IsTrue(hasTrailingSpace);
    }

    /// <summary>
    /// Verifies that an unspaced dot is reported as unspaced on both sides
    /// </summary>
    [TestMethod]
    public void DetermineSameLineAdjacentSpacingReturnsBothSidesUnspacedWhenNoSpaceIsPresent()
    {
        var (token, sourceText) = GetDotToken("class C { void M() { _ = string.Empty; } }");

        var (hasLeadingSpace, hasTrailingSpace) = AdjacentTokenSpacingUtilities.DetermineSameLineAdjacentSpacing(token, sourceText);

        Assert.IsFalse(hasLeadingSpace);
        Assert.IsFalse(hasTrailingSpace);
    }

    /// <summary>
    /// Verifies that a dot with an extraneous leading space is reported as spaced on the leading side only
    /// </summary>
    [TestMethod]
    public void DetermineSameLineAdjacentSpacingReturnsLeadingSideSpacedWhenLeadingSpaceIsPresent()
    {
        var (token, sourceText) = GetDotToken("class C { void M() { _ = string .Empty; } }");

        var (hasLeadingSpace, hasTrailingSpace) = AdjacentTokenSpacingUtilities.DetermineSameLineAdjacentSpacing(token, sourceText);

        Assert.IsTrue(hasLeadingSpace);
        Assert.IsFalse(hasTrailingSpace);
    }

    /// <summary>
    /// Verifies that a dot with an extraneous trailing space is reported as spaced on the trailing side only
    /// </summary>
    [TestMethod]
    public void DetermineSameLineAdjacentSpacingReturnsTrailingSideSpacedWhenTrailingSpaceIsPresent()
    {
        var (token, sourceText) = GetDotToken("class C { void M() { _ = string. Empty; } }");

        var (hasLeadingSpace, hasTrailingSpace) = AdjacentTokenSpacingUtilities.DetermineSameLineAdjacentSpacing(token, sourceText);

        Assert.IsFalse(hasLeadingSpace);
        Assert.IsTrue(hasTrailingSpace);
    }

    /// <summary>
    /// Verifies that a dot whose leading side spans a line break is never reported as spaced on that side,
    /// even though the dot itself is unspaced, because a line-broken side can never carry the offending
    /// whitespace
    /// </summary>
    [TestMethod]
    public void DetermineSameLineAdjacentSpacingIgnoresLeadingLineBreak()
    {
        var (token, sourceText) = GetDotToken("class C { void M() { _ = string\n    .Empty; } }");

        var (hasLeadingSpace, hasTrailingSpace) = AdjacentTokenSpacingUtilities.DetermineSameLineAdjacentSpacing(token, sourceText);

        Assert.IsFalse(hasLeadingSpace);
        Assert.IsFalse(hasTrailingSpace);
    }

    /// <summary>
    /// Verifies that a tab is recognized as adjacent spacing, matching the analyzer's tolerance for both
    /// spaces and tabs
    /// </summary>
    [TestMethod]
    public void DetermineSameLineAdjacentSpacingRecognizesTabs()
    {
        var (token, sourceText) = GetDotToken("class C { void M() { _ = string\t.Empty; } }");

        var (hasLeadingSpace, hasTrailingSpace) = AdjacentTokenSpacingUtilities.DetermineSameLineAdjacentSpacing(token, sourceText);

        Assert.IsTrue(hasLeadingSpace);
        Assert.IsFalse(hasTrailingSpace);
    }

    /// <summary>
    /// Verifies that a comment whose end is reached from the token over whitespace of any kind, or over none, touches the side
    /// in front of the token
    /// </summary>
    /// <param name="gap">Text between the operator and the token <c>b</c></param>
    [TestMethod]
    [DataRow("/* c */")]
    [DataRow(" /* c */ ")]
    [DataRow("/* c */\t ")]
    [DataRow("/* c */ \f ")]
    [DataRow("/** c */ ")]
    [DataRow(" /* x\n y */ ")]
    [DataRow("\n/* c */ ")]
    [DataRow(" // c\r\n /* c */ ")]
    [Requirement("SHARED-SPACING-001")]
    public void TouchesCommentInFrontReturnsTrueWhenTheWhitespaceEndsAtAComment(string gap)
    {
        var (token, sourceText) = GetLastIdentifier($"class C {{ int M(int a, int b) => a *{gap}b; }}", "b");

        Assert.IsTrue(AdjacentTokenSpacingUtilities.TouchesCommentInFront(token, sourceText));
    }

    /// <summary>
    /// Verifies that no comment touches the side in front of the token when the whitespace ends at another token, a division
    /// sign included, or at a line break, also when a comment stands on the line before
    /// </summary>
    /// <param name="gap">Text between the two operands, with the operator</param>
    [TestMethod]
    [DataRow("*")]
    [DataRow(" * ")]
    [DataRow("/")]
    [DataRow(" / ")]
    [DataRow(" /* c */ * ")]
    [DataRow(" * // c\n    ")]
    [DataRow(" * // c /\r\n    ")]
    [DataRow(" * /* c */\n    ")]
    [DataRow(" * /* c */\r\n")]
    [Requirement("SHARED-SPACING-001")]
    public void TouchesCommentInFrontReturnsFalseWhenTheWhitespaceEndsAtATokenOrALineBreak(string gap)
    {
        var (token, sourceText) = GetLastIdentifier($"class C {{ int M(int a, int b) => a{gap}b; }}", "b");

        Assert.IsFalse(AdjacentTokenSpacingUtilities.TouchesCommentInFront(token, sourceText));
    }

    /// <summary>
    /// Verifies that the side in front of the first token is decided at the start of the text
    /// </summary>
    /// <param name="gap">Text in front of the token</param>
    /// <param name="isTouched">Whether a comment touches the side</param>
    [TestMethod]
    [DataRow("", false)]
    [DataRow("  ", false)]
    [DataRow("/* c */ ", true)]
    [Requirement("SHARED-SPACING-001")]
    public void TouchesCommentInFrontDecidesTheFirstToken(string gap, bool isTouched)
    {
        var root = CoreSyntaxTestHelper.ParseCompilationUnit($"{gap}class C;");

        Assert.AreEqual(isTouched,
                        AdjacentTokenSpacingUtilities.TouchesCommentInFront(root.GetFirstToken(),
                                                                            root.SyntaxTree.GetText(TestContext.CancellationToken)));
    }

    /// <summary>
    /// Verifies that a comment whose start is reached from the token over whitespace of any kind, or over none, touches the side
    /// behind the token
    /// </summary>
    /// <param name="gap">Text between the token <c>a</c> and the operator</param>
    [TestMethod]
    [DataRow("/* c */")]
    [DataRow(" /* c */ ")]
    [DataRow("\t /* c */")]
    [DataRow(" \f /* c */")]
    [DataRow(" /** c */ ")]
    [DataRow(" /* x\n y */ ")]
    [DataRow("// c\n")]
    [DataRow(" // c\r\n")]
    [DataRow(" /// c\n")]
    [Requirement("SHARED-SPACING-001")]
    public void TouchesCommentBehindReturnsTrueWhenTheWhitespaceEndsAtAComment(string gap)
    {
        var (token, sourceText) = GetLastIdentifier($"class C {{ int M(int a, int b) => a{gap}* b; }}", "a");

        Assert.IsTrue(AdjacentTokenSpacingUtilities.TouchesCommentBehind(token, sourceText));
    }

    /// <summary>
    /// Verifies that no comment touches the side behind the token when the whitespace ends at another token, a division sign
    /// included, or at a line break, also when a comment stands on the next line
    /// </summary>
    /// <param name="gap">Text between the two operands, with the operator</param>
    [TestMethod]
    [DataRow("*")]
    [DataRow(" * ")]
    [DataRow("/")]
    [DataRow(" / ")]
    [DataRow(" * /* c */ ")]
    [DataRow("\n/* c */ * ")]
    [DataRow(" \r\n    // c\r\n    * ")]
    [Requirement("SHARED-SPACING-001")]
    public void TouchesCommentBehindReturnsFalseWhenTheWhitespaceEndsAtATokenOrALineBreak(string gap)
    {
        var (token, sourceText) = GetLastIdentifier($"class C {{ int M(int a, int b) => a{gap}b; }}", "a");

        Assert.IsFalse(AdjacentTokenSpacingUtilities.TouchesCommentBehind(token, sourceText));
    }

    /// <summary>
    /// Verifies that the side behind the last token is decided at the end of the text
    /// </summary>
    /// <param name="gap">Text behind the token</param>
    /// <param name="isTouched">Whether a comment touches the side</param>
    [TestMethod]
    [DataRow("", false)]
    [DataRow("  ", false)]
    [DataRow(" // c", true)]
    [Requirement("SHARED-SPACING-001")]
    public void TouchesCommentBehindDecidesTheLastToken(string gap, bool isTouched)
    {
        var root = CoreSyntaxTestHelper.ParseCompilationUnit($"class C;{gap}");

        Assert.AreEqual(isTouched,
                        AdjacentTokenSpacingUtilities.TouchesCommentBehind(root.GetLastToken(),
                                                                           root.SyntaxTree.GetText(TestContext.CancellationToken)));
    }

    /// <summary>
    /// Verifies that the spaces and tabs directly behind the token are returned when the whitespace ends at a token, a line
    /// break, or the end of the text
    /// </summary>
    /// <param name="textBehind">Text behind the token</param>
    /// <param name="length">Length of the returned span</param>
    [TestMethod]
    [DataRow(" class D;", 1)]
    [DataRow(" \t class D;", 3)]
    [DataRow(" \fclass D;", 1)]
    [DataRow("  \n/* c */ class D;", 2)]
    [DataRow("  \r\n// c", 2)]
    [DataRow(" class/* c */ D;", 1)]
    [DataRow("  ", 2)]
    [Requirement("SHARED-SPACING-001")]
    public void GetWhitespaceBehindReturnsTheSpacesAndTabsBehindTheToken(string textBehind, int length)
    {
        var (token, sourceText) = GetFirstSemicolon($"class C;{textBehind}");

        Assert.AreEqual(new TextSpan(token.Span.End, length), AdjacentTokenSpacingUtilities.GetWhitespaceBehind(token, sourceText));
    }

    /// <summary>
    /// Verifies that nothing is returned when no space or tab stands directly behind the token, or when the whitespace ends at a
    /// comment
    /// </summary>
    /// <param name="textBehind">Text behind the token</param>
    [TestMethod]
    [DataRow("")]
    [DataRow("class D;")]
    [DataRow("\n  class D;")]
    [DataRow("/* c */ class D;")]
    [DataRow(" /* c */class D;")]
    [DataRow("\t/** c */ class D;")]
    [DataRow(" \f/* c */ class D;")]
    [DataRow("  // c")]
    [DataRow("  /// c\r\nclass D;")]
    [Requirement("SHARED-SPACING-001")]
    public void GetWhitespaceBehindReturnsNullWithoutWhitespaceOrNextToAComment(string textBehind)
    {
        var (token, sourceText) = GetFirstSemicolon($"class C;{textBehind}");

        Assert.IsNull(AdjacentTokenSpacingUtilities.GetWhitespaceBehind(token, sourceText));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Parses the source and returns its base-list colon token together with the backing source text
    /// </summary>
    /// <param name="source">Source text</param>
    /// <returns>The colon token and its backing source text</returns>
    private static (SyntaxToken Token, SourceText SourceText) GetColonToken(string source)
    {
        var root = CoreSyntaxTestHelper.ParseCompilationUnit(source);
        var token = root.DescendantTokens().Single(currentToken => currentToken.IsKind(SyntaxKind.ColonToken));

        return (token, root.SyntaxTree.GetText());
    }

    /// <summary>
    /// Parses the source and returns its dot token together with the backing source text
    /// </summary>
    /// <param name="source">Source text</param>
    /// <returns>The dot token and its backing source text</returns>
    private static (SyntaxToken Token, SourceText SourceText) GetDotToken(string source)
    {
        var root = CoreSyntaxTestHelper.ParseCompilationUnit(source);
        var token = root.DescendantTokens().Single(currentToken => currentToken.IsKind(SyntaxKind.DotToken));

        return (token, root.SyntaxTree.GetText());
    }

    /// <summary>
    /// Parses the source and returns its first semicolon token together with the backing source text
    /// </summary>
    /// <param name="source">Source text</param>
    /// <returns>The semicolon token and its backing source text</returns>
    private static (SyntaxToken Token, SourceText SourceText) GetFirstSemicolon(string source)
    {
        var root = CoreSyntaxTestHelper.ParseCompilationUnit(source);
        var token = root.DescendantTokens().First(currentToken => currentToken.IsKind(SyntaxKind.SemicolonToken));

        return (token, root.SyntaxTree.GetText());
    }

    /// <summary>
    /// Parses the source and returns the last identifier with the given name together with the backing source text
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="name">Name of the identifier</param>
    /// <returns>The identifier token and its backing source text</returns>
    private static (SyntaxToken Token, SourceText SourceText) GetLastIdentifier(string source, string name)
    {
        var root = CoreSyntaxTestHelper.ParseCompilationUnit(source);
        var token = root.DescendantTokens().Last(currentToken => currentToken.IsKind(SyntaxKind.IdentifierToken) && currentToken.ValueText == name);

        return (token, root.SyntaxTree.GetText());
    }

    #endregion // Methods
}