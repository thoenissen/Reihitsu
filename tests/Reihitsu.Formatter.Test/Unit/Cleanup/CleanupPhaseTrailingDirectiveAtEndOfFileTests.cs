using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Cleanup;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Cleanup;

/// <summary>
/// Tests verifying that a trailing <c>#pragma</c> directive (or trailing single-line comment) at end
/// of file is kept on its own line by <see cref="CleanupPhase"/>, instead of being merged onto the
/// preceding closing brace line, and loses the line break behind it
/// </summary>
[TestClass]
public class CleanupPhaseTrailingDirectiveAtEndOfFileTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the line break between a closing brace and a trailing <c>#pragma</c> directive at
    /// end of file is preserved (CRLF), using a minimal repro of the reported scenario verbatim
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void TrailingPragmaAtEndOfFileKeepsSeparateLineCrLf()
    {
        // Arrange — verbatim from the reported minimal repro
        const string input = "class Foo\r\n{\r\n}\r\n#pragma warning restore CS1591\r\n";
        const string expected = "class Foo\r\n{\r\n}\r\n#pragma warning restore CS1591";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "The closing brace and the trailing #pragma directive must stay on separate lines.");
    }

    /// <summary>
    /// Verifies the same scenario under LF line endings.
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void TrailingPragmaAtEndOfFileKeepsSeparateLineLf()
    {
        // Arrange
        const string input = "class Foo\n{\n}\n#pragma warning restore CS1591\n";
        const string expected = "class Foo\n{\n}\n#pragma warning restore CS1591";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "The closing brace and the trailing #pragma directive must stay on separate lines.");
    }

    /// <summary>
    /// Verifies that the line break between a closing brace and a trailing single-line comment at end
    /// of file is preserved (CRLF) — the same-shape, lower-severity variant the issue also reports,
    /// since the merged result is still syntactically valid C#.
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-006")]
    public void TrailingCommentAtEndOfFileKeepsSeparateLineCrLf()
    {
        // Arrange
        const string input = "class Foo\r\n{\r\n}\r\n// trailing comment\r\n";
        const string expected = "class Foo\r\n{\r\n}\r\n// trailing comment";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "The closing brace and the trailing comment must stay on separate lines.");
    }

    /// <summary>
    /// Verifies the same trailing-comment scenario under LF line endings.
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-006")]
    public void TrailingCommentAtEndOfFileKeepsSeparateLineLf()
    {
        // Arrange
        const string input = "class Foo\n{\n}\n// trailing comment\n";
        const string expected = "class Foo\n{\n}\n// trailing comment";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "The closing brace and the trailing comment must stay on separate lines.");
    }

    /// <summary>
    /// Verifies that a blank line separating a closing brace from a trailing <c>#pragma</c> directive
    /// at end of file is preserved rather than collapsed (CRLF) — an additional scenario beyond the
    /// minimal repro
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void BlankLineBeforeTrailingPragmaAtEndOfFileIsPreservedCrLf()
    {
        // Arrange
        const string input = "class Foo\r\n{\r\n}\r\n\r\n#pragma warning restore CS1591\r\n";
        const string expected = "class Foo\r\n{\r\n}\r\n\r\n#pragma warning restore CS1591";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "The blank line before the trailing #pragma directive must be preserved.");
    }

    /// <summary>
    /// Verifies the same blank-line scenario under LF line endings — an additional scenario beyond
    /// the minimal repro
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void BlankLineBeforeTrailingPragmaAtEndOfFileIsPreservedLf()
    {
        // Arrange
        const string input = "class Foo\n{\n}\n\n#pragma warning restore CS1591\n";
        const string expected = "class Foo\n{\n}\n\n#pragma warning restore CS1591";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "The blank line before the trailing #pragma directive must be preserved.");
    }

    /// <summary>
    /// Verifies that a non-<c>#pragma</c> directive family at end of file stays on its own line (CRLF),
    /// proving the fix is trivia-kind agnostic rather than <c>#pragma</c>-specific
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void NonPragmaDirectiveAtEndOfFileKeepsSeparateLineCrLf()
    {
        // Arrange
        const string input = "class Foo\r\n{\r\n}\r\n#nullable restore\r\n";
        const string expected = "class Foo\r\n{\r\n}\r\n#nullable restore";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "The closing brace and the trailing #nullable directive must stay on separate lines.");
    }

    /// <summary>
    /// Verifies the same non-<c>#pragma</c> directive scenario under LF line endings
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void NonPragmaDirectiveAtEndOfFileKeepsSeparateLineLf()
    {
        // Arrange
        const string input = "class Foo\n{\n}\n#nullable restore\n";
        const string expected = "class Foo\n{\n}\n#nullable restore";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "The closing brace and the trailing #nullable directive must stay on separate lines.");
    }

    /// <summary>
    /// Verifies that disabled text (an inactive <c>#if false</c> body) at end of file stays on its own
    /// line, separate from the preceding closing brace (CRLF)
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void DisabledTextAtEndOfFileKeepsSeparateLineCrLf()
    {
        // Arrange
        const string input = "class Foo\r\n{\r\n}\r\n#if false\r\nint ignored;\r\n#endif\r\n";
        const string expected = "class Foo\r\n{\r\n}\r\n#if false\r\nint ignored;\r\n#endif";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "The closing brace and the trailing disabled text must stay on separate lines.");
    }

    /// <summary>
    /// Verifies the same disabled-text scenario under LF line endings
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void DisabledTextAtEndOfFileKeepsSeparateLineLf()
    {
        // Arrange
        const string input = "class Foo\n{\n}\n#if false\nint ignored;\n#endif\n";
        const string expected = "class Foo\n{\n}\n#if false\nint ignored;\n#endif";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "The closing brace and the trailing disabled text must stay on separate lines.");
    }

    /// <summary>
    /// Verifies that a trailing block comment (rather than a single-line comment) at end of file stays
    /// on its own line — the predicate must treat every non-whitespace, non-end-of-line trivia kind as
    /// content, not only <c>#pragma</c> or single-line comments (CRLF)
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-006")]
    public void TrailingBlockCommentAtEndOfFileKeepsSeparateLineCrLf()
    {
        // Arrange
        const string input = "class Foo\r\n{\r\n}\r\n/* trailing comment */";
        const string expected = "class Foo\r\n{\r\n}\r\n/* trailing comment */";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "The closing brace and the trailing block comment must stay on separate lines.");
    }

    /// <summary>
    /// Verifies the same trailing block-comment scenario under LF line endings
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-006")]
    public void TrailingBlockCommentAtEndOfFileKeepsSeparateLineLf()
    {
        // Arrange
        const string input = "class Foo\n{\n}\n/* trailing comment */";
        const string expected = "class Foo\n{\n}\n/* trailing comment */";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "The closing brace and the trailing block comment must stay on separate lines.");
    }

    /// <summary>
    /// Verifies that a detached node (not part of any syntax tree, so its last token's
    /// <c>GetNextToken()</c> is <see cref="SyntaxKind.None"/>) still has its trailing end-of-file
    /// newline removed — the widened predicate must not affect the pre-existing detached-node
    /// stripping behaviour used when formatting a freshly generated node before insertion
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-008")]
    public void DetachedNodeTrailingEndOfLineIsStillRemoved()
    {
        // Arrange — a standalone member declaration parsed without an enclosing tree; its last token's
        // GetNextToken() is SyntaxKind.None both with and without includeZeroWidth
        var node = SyntaxFactory.ParseMemberDeclaration("void M()\r\n{\r\n}\r\n");

        // Act
        var result = new CleanupPhase().Execute(node, new FormattingContext("\n"), TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual("void M()\r\n{\r\n}", actual, "A detached node's trailing end-of-file newline should still be removed.");
    }

    /// <summary>
    /// Verifies that a file containing nothing but a directive (no real syntax token before
    /// <see cref="SyntaxKind.EndOfFileToken"/>) loses its final line break like a file with tokens
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void DirectiveOnlyFileLosesItsFinalLineBreak()
    {
        // Arrange
        const string input = "#pragma warning restore CS1591\r\n";
        const string expected = "#pragma warning restore CS1591";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = new CleanupPhase().Execute(tree.GetRoot(TestContext.CancellationToken),
                                                new FormattingContext("\n"),
                                                TestContext.CancellationToken);
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "A directive-only file with no real syntax token must lose its final line break.");
    }

    #endregion // Methods
}