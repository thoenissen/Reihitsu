using System.Collections.Concurrent;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Cli.Abstractions;
using Reihitsu.Cli.Test.Helpers;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline;

namespace Reihitsu.Cli.Test.Unit;

/// <summary>
/// Tests for the <see cref="DefaultSourceFormatter"/> class: it hands the maximum line length the CLI passes for a file to the
/// formatter, and the formatter's default when the CLI passes none (CLI-025, CLI-026, FMT-PIPE-040)
/// </summary>
[TestClass]
public class DefaultSourceFormatterTests
{
    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that every phase of the run receives the maximum line length passed for the file
    /// </summary>
    [TestMethod]
    [Requirement("CLI-025")]
    public void FormatSyntaxTreePassesTheLengthToEveryPhase()
    {
        var contexts = Format(120);

        Assert.IsNotEmpty(contexts);
        Assert.IsTrue(contexts.All(context => context.MaximumLineLength == 120), "A phase received another maximum line length.");
    }

    /// <summary>
    /// Verifies that every phase of the run receives 150 when no maximum line length is passed for the file
    /// </summary>
    [TestMethod]
    [Requirement("CLI-026")]
    public void FormatSyntaxTreeWithoutLengthPassesTheDefaultToEveryPhase()
    {
        var contexts = Format(null);

        Assert.IsNotEmpty(contexts);
        Assert.IsTrue(contexts.All(context => context.MaximumLineLength == 150), "A phase received another maximum line length.");
    }

    /// <summary>
    /// Formats a small file and collects the contexts its phases receive
    /// </summary>
    /// <param name="maximumLineLength">The maximum line length, or <see langword="null"/> for none</param>
    /// <returns>The contexts</returns>
    private ConcurrentQueue<FormattingContext> Format(int? maximumLineLength)
    {
        var contexts = new ConcurrentQueue<FormattingContext>();
        var tree = CSharpSyntaxTree.ParseText("class A{int  x;}", cancellationToken: TestContext.CancellationToken);

        using (FormattingPipeline.ObserveContexts(contexts.Enqueue))
        {
            new DefaultSourceFormatter().FormatSyntaxTree(tree, maximumLineLength, TestContext.CancellationToken);
        }

        return contexts;
    }

    #endregion // Methods
}