using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// End-to-end test verifying that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> — the public entry
/// point — keeps a trailing <c>#pragma</c> directive at end of file on its own line, as opposed to
/// unit-level <c>CleanupPhase</c> access
/// </summary>
[TestClass]
public class ReihitsuFormatterTrailingDirectiveAtEndOfFileTests
{
    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> keeps a trailing <c>#pragma</c>
    /// directive at end of file on its own line, separate from the preceding closing brace, and removes the line break behind it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-CLEAN-007")]
    public void FormatSyntaxTreeKeepsTrailingPragmaOnOwnLineAtEndOfFile()
    {
        // Arrange — the issue's own reported scenario
        const string input = "namespace Test\r\n{\r\n    public class Foo\r\n    {\r\n        public void Bar()\r\n        {\r\n        }\r\n    }\r\n}\r\n#pragma warning restore CS1591\r\n";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.GetRoot(TestContext.CancellationToken).ToFullString();

        // Assert
        Assert.AreEqual("namespace Test\r\n{\r\n    public class Foo\r\n    {\r\n        public void Bar()\r\n        {\r\n        }\r\n    }\r\n}\r\n#pragma warning restore CS1591",
                        actual,
                        "The trailing #pragma directive must stay on its own line and lose only the line break behind it.");
    }

    /// <summary>
    /// Verifies that a syntax-invalid file (a <c>#undef</c> directive appearing after the first real
    /// token, which is a compile error) is returned untouched by
    /// <see cref="ReihitsuFormatter.FormatSyntaxTree"/> — the pre-existing syntax-error guard must keep
    /// behaving the same way once <see cref="Reihitsu.Formatter.Pipeline.Cleanup.CleanupPhase"/> stops
    /// unconditionally stripping the end-of-file newline
    /// </summary>
    [TestMethod]
    public void FormatSyntaxTreeLeavesSyntaxInvalidTrailingDirectiveFileUntouched()
    {
        // Arrange — #undef after the first real token is CS1032, a syntax error
        const string input = "class Foo\r\n{\r\n}\r\n#undef X\r\n";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.GetRoot(TestContext.CancellationToken).ToFullString();

        // Assert
        Assert.AreEqual(input, actual, "Syntax-invalid source must be returned untouched.");
    }

    #endregion // Methods
}