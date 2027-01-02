using System.IO;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the cost-test selection of <c>scripts/test.sh</c>: the default run and the analyzer and formatter selections
/// leave the <c>Cost</c> test category out, the <c>cost</c> selection runs only that category, and a caller's
/// <c>--filter</c> is combined with either as one condition
/// </summary>
[TestClass]
public sealed class TestScriptCostSelectionTests
{
    #region Constants

    /// <summary>
    /// The script under test
    /// </summary>
    private const string Script = "test.sh";

    /// <summary>
    /// The filter that leaves the cost tests out
    /// </summary>
    private const string CostExclusion = "TestCategory!=Cost";

    /// <summary>
    /// The filter that selects only the cost tests
    /// </summary>
    private const string CostSelection = "TestCategory=Cost";

    /// <summary>
    /// A caller's filter with an alternative, so a combination without parentheses would change its meaning
    /// </summary>
    private const string CallerFilter = "FullyQualifiedName~First|FullyQualifiedName~Second";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The test projects of the default run, which runs two of them at the same time
    /// </summary>
    private static readonly string[] _defaultRunProjects = [
                                                               "Reihitsu.Analyzer.Test",
                                                               "Reihitsu.Formatter.Test",
                                                               "Reihitsu.Core.Test",
                                                               "Reihitsu.Cli.Test",
                                                               "Reihitsu.ArchitectureTests",
                                                               "Reihitsu.Tooling.Test",
                                                               "Reihitsu.Playground.Test"
                                                           ];

    /// <summary>
    /// The test projects that hold cost tests, in the order the cost selection runs them
    /// </summary>
    private static readonly string[] _costProjects = [
                                                         "Reihitsu.Analyzer.Test",
                                                         "Reihitsu.Formatter.Test"
                                                     ];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the default run passes every test project the filter that leaves the cost tests out, and runs the
    /// same projects as before
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task DefaultRunLeavesTheCostCategoryOutOfEveryProject()
    {
        // Act
        var invocations = await RunAsync([]);

        // Assert
        Assert.AreSequenceEqual(_defaultRunProjects, invocations.Select(ProjectOf).ToArray(), SequenceOrder.InAnyOrder);

        foreach (var invocation in invocations)
        {
            Assert.AreEqual(CostExclusion, FilterOf(invocation), ProjectOf(invocation));
        }
    }

    /// <summary>
    /// Verifies that the analyzer and formatter selections, the projects that hold cost tests, leave the cost tests out
    /// </summary>
    /// <param name="project">Value of <c>--project</c></param>
    /// <param name="expectedProject">The project the selection runs</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("analyzer", "Reihitsu.Analyzer.Test")]
    [DataRow("formatter", "Reihitsu.Formatter.Test")]
    public async Task ProjectSelectionHoldingCostTestsLeavesThemOut(string project, string expectedProject)
    {
        // Act
        var invocations = await RunAsync(["--project", project]);

        // Assert
        Assert.HasCount(1, invocations);
        Assert.AreEqual(expectedProject, ProjectOf(invocations[0]));
        Assert.AreEqual(CostExclusion, FilterOf(invocations[0]));
    }

    /// <summary>
    /// Verifies that a caller's filter on a selection that leaves the cost tests out is kept whole, in parentheses, and
    /// combined with the exclusion as one condition
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CallerFilterIsCombinedWithTheCostExclusion()
    {
        // Act
        var invocations = await RunAsync(["--project", "analyzer", "--filter", CallerFilter]);

        // Assert
        Assert.HasCount(1, invocations);
        Assert.AreEqual($"({CallerFilter})&{CostExclusion}", FilterOf(invocations[0]));
    }

    /// <summary>
    /// Verifies that the cost selection runs the analyzer and formatter test projects, in that order, with only the cost
    /// category selected
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CostSelectionRunsOnlyTheCostCategory()
    {
        // Act
        var invocations = await RunAsync(["--project", "cost"]);

        // Assert
        Assert.AreSequenceEqual(_costProjects, invocations.Select(ProjectOf).ToArray());

        foreach (var invocation in invocations)
        {
            Assert.AreEqual(CostSelection, FilterOf(invocation), ProjectOf(invocation));
        }
    }

    /// <summary>
    /// Verifies that a caller's filter on the cost selection is kept whole, in parentheses, and combined with the cost
    /// category as one condition
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CallerFilterIsCombinedWithTheCostSelection()
    {
        // Act
        var invocations = await RunAsync(["--project", "cost", "--filter", CallerFilter]);

        // Assert
        Assert.AreSequenceEqual(_costProjects, invocations.Select(ProjectOf).ToArray());

        foreach (var invocation in invocations)
        {
            Assert.AreEqual($"({CallerFilter})&{CostSelection}", FilterOf(invocation), ProjectOf(invocation));
        }
    }

    /// <summary>
    /// Verifies that the filter stays a <c>dotnet test</c> option when the caller passes run settings after <c>--</c>:
    /// everything after the separator is a run setting, so a filter there would not filter
    /// </summary>
    /// <param name="project">Value of <c>--project</c></param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("analyzer")]
    [DataRow("cost")]
    public async Task FilterPrecedesTheRunSettingsSeparator(string project)
    {
        // Act
        var invocations = await RunAsync(["--project", project, "--", "RunConfiguration.MaxCpuCount=1"]);

        // Assert
        Assert.IsNotEmpty(invocations);

        foreach (var invocation in invocations)
        {
            var separator = Array.IndexOf(invocation, "--");

            Assert.IsGreaterThanOrEqualTo(0, separator, string.Join(" ", invocation));
            Assert.IsNotNull(FilterOf(invocation));
            Assert.IsLessThan(separator, Array.IndexOf(invocation, "--filter"), string.Join(" ", invocation));
            Assert.Contains("RunConfiguration.MaxCpuCount=1", invocation.Skip(separator + 1).ToArray());
        }
    }

    /// <summary>
    /// Verifies that the cost selection writes one timing line per project it runs, recorded as a full run because the
    /// caller gave no filter
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task CostSelectionIsRecordedAsAFullRunPerProject()
    {
        // Arrange
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var log = fixture.EnableLog();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);

            // Act
            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, ["--project", "cost"], TestContext.CancellationToken);

            // Assert
            Assert.AreEqual(0, exitCode, error);

            var lines = await TimingLogLine.ReadAllAsync(log, TestContext.CancellationToken);

            Assert.AreSequenceEqual(_costProjects, lines.Select(line => line.Values["project"]).ToArray());
            Assert.IsTrue(Array.TrueForAll(lines, line => line.Values["scope"] == "full" && line.Values["result"] == "success"));
        }
    }

    /// <summary>
    /// Returns the test project an invocation runs, by its file name
    /// </summary>
    /// <param name="invocation">Arguments of one invocation</param>
    /// <returns>The project name without its extension</returns>
    private static string ProjectOf(string[] invocation)
    {
        var projects = invocation.Where(argument => argument.EndsWith(".csproj", StringComparison.Ordinal))
                                 .ToArray();

        Assert.HasCount(1, projects, string.Join(" ", invocation));

        return Path.GetFileNameWithoutExtension(projects[0]);
    }

    /// <summary>
    /// Returns the value of the one <c>--filter</c> option of an invocation
    /// </summary>
    /// <param name="invocation">Arguments of one invocation</param>
    /// <returns>The filter, or <see langword="null"/> when the invocation has none</returns>
    private static string FilterOf(string[] invocation)
    {
        var positions = invocation.Select((argument, index) => (argument, index))
                                  .Where(entry => entry.argument == "--filter")
                                  .Select(entry => entry.index)
                                  .ToArray();

        Assert.IsLessThanOrEqualTo(1, positions.Length, $"More than one --filter: {string.Join(" ", invocation)}");

        if (positions.Length == 0)
        {
            return null;
        }

        Assert.IsLessThan(invocation.Length, positions[0] + 1, string.Join(" ", invocation));

        return invocation[positions[0] + 1];
    }

    /// <summary>
    /// Runs the script against the stand-in <c>dotnet</c> and returns the test invocations it made
    /// </summary>
    /// <param name="arguments">Arguments passed to the script</param>
    /// <returns>The arguments of every <c>dotnet test</c> invocation, in order</returns>
    private async Task<string[][]> RunAsync(string[] arguments)
    {
        var bash = RepositoryScriptRunner.RequireBash();

        using (var fixture = new TimingLogFixture())
        {
            var recorded = fixture.RecordDotnetArguments();

            fixture.SetDotnetResult(TimingLogFixture.PassedSummary, 0);

            var (exitCode, _, error) = await fixture.RunAsync(bash, Script, arguments, TestContext.CancellationToken);

            Assert.AreEqual(0, exitCode, error);

            var invocations = await TimingLogFixture.ReadDotnetInvocationsAsync(recorded, TestContext.CancellationToken);

            Assert.IsTrue(Array.TrueForAll(invocations, invocation => invocation.Length > 0 && invocation[0] is "build" or "test"),
                          "The script made a call other than dotnet build and dotnet test.");

            return invocations.Where(invocation => invocation[0] == "test")
                              .ToArray();
        }
    }

    #endregion // Methods
}