using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.ArchitectureTests.Helpers;

namespace Reihitsu.ArchitectureTests.General;

/// <summary>
/// Guards the test-project selection shared by the repository test scripts
/// </summary>
[TestClass]
public sealed class TestScriptProjectSelectionTests
{
    #region Constants

    /// <summary>
    /// The self-hosting test project, which scans the repository's own source; CI runs it, the default local run leaves it out
    /// </summary>
    private const string SelfHostingTestProject = "tests/Reihitsu.SelfHosting.Test/Reihitsu.SelfHosting.Test.csproj";

    /// <summary>
    /// The architecture test project, which the build workflow runs on its own instead of the SonarCloud test loop
    /// </summary>
    private const string ArchitectureTestProject = "tests/Reihitsu.ArchitectureTests/Reihitsu.ArchitectureTests.csproj";

    /// <summary>
    /// The tooling test project, which the tooling workflow runs on its own instead of the SonarCloud test loop
    /// </summary>
    private const string ToolingTestProject = "tests/Reihitsu.Tooling.Test/Reihitsu.Tooling.Test.csproj";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Test projects in the order of the default run's selection, which decides the order of the failure report and the
    /// exit code when several projects fail
    /// </summary>
    private static readonly string[] _expectedTestProjects = [
                                                                 "tests/Reihitsu.Analyzer.Test/Reihitsu.Analyzer.Test.csproj",
                                                                 "tests/Reihitsu.Formatter.Test/Reihitsu.Formatter.Test.csproj",
                                                                 "tests/Reihitsu.Core.Test/Reihitsu.Core.Test.csproj",
                                                                 "tests/Reihitsu.Cli.Test/Reihitsu.Cli.Test.csproj",
                                                                 "tests/Reihitsu.ArchitectureTests/Reihitsu.ArchitectureTests.csproj",
                                                                 "tests/Reihitsu.Tooling.Test/Reihitsu.Tooling.Test.csproj",
                                                                 "tests/Reihitsu.Playground.Test/Reihitsu.Playground.Test.csproj"
                                                             ];

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies that the shell all branch selects every test project in the solution except the self-hosting project
    /// </summary>
    [TestMethod]
    public void ShellAllIncludesEverySolutionTestProjectExceptSelfHosting()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var script = File.ReadAllText(Path.Combine(repositoryRoot, "scripts", "test.sh"));

        // Act and assert
        AssertAllSelection(script,
                           @"(?ms)^\s*all\)\s*\r?\n(?<body>.*?)^\s*;;\s*$",
                           repositoryRoot);
    }

    /// <summary>
    /// Verifies that the architecture and tooling aliases remain single-project selections
    /// </summary>
    [TestMethod]
    public void NamedArchitectureAndToolingSelectionsRemainNarrow()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var shell = File.ReadAllText(Path.Combine(repositoryRoot, "scripts", "test.sh"));

        // Act and assert
        AssertNamedShellSelection(shell,
                                  "architecture",
                                  "tests/Reihitsu.ArchitectureTests/Reihitsu.ArchitectureTests.csproj");
        AssertNamedShellSelection(shell,
                                  "tooling",
                                  "tests/Reihitsu.Tooling.Test/Reihitsu.Tooling.Test.csproj");
    }

    /// <summary>
    /// Verifies that the default run leaves the self-hosting project out
    /// </summary>
    [TestMethod]
    public void ShellAllLeavesOutTheSelfHostingProject()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var shell = File.ReadAllText(Path.Combine(repositoryRoot, "scripts", "test.sh"));

        // Act
        var selected = ProjectPaths(AllBranchBody(shell));

        // Assert
        Assert.DoesNotContain(SelfHostingTestProject, selected);
    }

    /// <summary>
    /// Verifies that the selfhosting alias selects the self-hosting project and nothing else
    /// </summary>
    [TestMethod]
    public void NamedSelfHostingSelectionSelectsOnlyTheSelfHostingProject()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var shell = File.ReadAllText(Path.Combine(repositoryRoot, "scripts", "test.sh"));

        // Act and assert
        AssertNamedShellSelection(shell, "selfhosting", SelfHostingTestProject);
    }

    /// <summary>
    /// Verifies that the solution lists the self-hosting project as a test project, so a whole-solution build compiles it
    /// and a whole-solution test run executes it
    /// </summary>
    [TestMethod]
    public void SolutionListsTheSelfHostingTestProject()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var solutionProjects = SolutionTestProjects(repositoryRoot);

        // Assert
        Assert.Contains(SelfHostingTestProject, solutionProjects);
    }

    /// <summary>
    /// Verifies that the SonarCloud test loop runs every test project of the solution except the three that a workflow
    /// of their own runs: the architecture tests, the self-hosting scans, and the tooling tests
    /// </summary>
    [TestMethod]
    public void SonarCloudTestLoopRunsEverySolutionTestProjectWithoutAWorkflowOfItsOwn()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var expected = SolutionTestProjects(repositoryRoot).Where(path => path is not
                                                                               (
                                                                                   ArchitectureTestProject
                                                                                   or SelfHostingTestProject
                                                                                   or ToolingTestProject
                                                                               ))
                                                           .ToArray();

        // Act
        var looped = SonarCloudLoopProjects(repositoryRoot);

        // Assert
        Assert.AreSequenceEqual(expected, looped, SequenceOrder.InAnyOrder, "The SonarCloud test loop does not match the solution's test projects.");
    }

    /// <summary>
    /// Verifies that the SonarCloud test loop leaves out the self-hosting project
    /// </summary>
    [TestMethod]
    public void SonarCloudTestLoopLeavesOutTheSelfHostingProject()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var looped = SonarCloudLoopProjects(repositoryRoot);

        // Assert
        Assert.DoesNotContain(SelfHostingTestProject, looped);
    }

    /// <summary>
    /// Verifies that every <c>dotnet test</c> call of the SonarCloud test loop leaves out the cost test category, which the
    /// cost workflow runs on its own
    /// </summary>
    [TestMethod]
    public void SonarCloudTestLoopLeavesOutTheCostCategory()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var workflow = File.ReadAllText(Path.Combine(repositoryRoot, ".github", "workflows", "SonarCloud.yml"));
        var loop = Regex.Match(workflow, @"(?ms)^\s*for\s+project\s+in\s+[^;\r\n]+;\s*do\s*$(?<body>.*?)^\s*done\s*$");

        Assert.IsTrue(loop.Success, "Could not locate the SonarCloud test loop.");

        // Act
        var testCalls = Regex.Matches(loop.Groups["body"].Value, @"(?m)^.*\bdotnet\s+test\b.*$")
                             .Select(match => match.Value)
                             .ToArray();

        // Assert
        Assert.IsNotEmpty(testCalls, "The SonarCloud test loop runs no dotnet test.");

        foreach (var testCall in testCalls)
        {
            Assert.IsTrue(Regex.IsMatch(testCall, @"--filter\s+(?:\\?[""'])?TestCategory!=Cost(?:\\?[""'])?(?=\s|$)"),
                          $"The SonarCloud test loop runs the cost tests: {testCall.Trim()}");
        }
    }

    /// <summary>
    /// Verifies that exactly one workflow of its own runs a selection the SonarCloud test loop leaves out, on every pull
    /// request, and builds before it when the test call skips the build
    /// </summary>
    /// <param name="selection">Selection of the test script</param>
    [TestMethod]
    [DataRow("cost")]
    [DataRow("tooling")]
    public void WorkflowOfItsOwnRunsTheSelectionOnEveryPullRequest(string selection)
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();
        var workflowDirectory = Path.Combine(repositoryRoot, ".github", "workflows");

        // Act
        var running = Directory.GetFiles(workflowDirectory, "*.yml")
                               .Concat(Directory.GetFiles(workflowDirectory, "*.yaml"))
                               .Select(path => (Name: Path.GetFileName(path), Text: File.ReadAllText(path)))
                               .Select(workflow => (workflow.Name, workflow.Text, Call: Regex.Match(workflow.Text, $@"(?m)^.*\bscripts/test\.sh\b[^\r\n]*--project\s+{selection}\b.*$")))
                               .Where(workflow => workflow.Call.Success)
                               .ToArray();

        // Assert
        Assert.HasCount(1, running, $"Workflows running the {selection} selection: {string.Join(", ", running.Select(workflow => workflow.Name))}");

        var (name, text, call) = running[0];

        Assert.AreNotEqual("SonarCloud.yml", name, $"The {selection} tests run in a workflow of their own.");
        Assert.AreNotEqual("SelfHosting.yml", name, $"The {selection} tests run in a workflow of their own.");
        Assert.IsTrue(RunsOnPullRequests(text), $"{name} does not run on pull requests.");

        if (Regex.IsMatch(call.Value, @"--no-build\b"))
        {
            Assert.IsTrue(Regex.IsMatch(text[..call.Index], @"\bscripts/build\.sh\b|\bdotnet\s+build\b"),
                          $"{name} skips the build in its test call but builds nothing before it.");
        }
    }

    /// <summary>
    /// Determines whether a workflow triggers on pull requests: through a <c>pull_request</c> key at the top level of the
    /// indented block below <c>on:</c>, or through an inline <c>on:</c> value that is <c>pull_request</c> or a flow
    /// sequence holding it. A commented-out line, a key nested deeper, and an inline value that only contains the word
    /// in another name do not count
    /// </summary>
    /// <param name="workflow">Workflow text</param>
    /// <returns><see langword="true"/> when the workflow triggers on pull requests</returns>
    private static bool RunsOnPullRequests(string workflow)
    {
        var trigger = Regex.Match(workflow, @"(?m)^[""']?on[""']?\s*:(?<inline>[^\r\n]*)\r?\n(?<block>(?:(?:[ \t]+[^\r\n]*|[ \t]*)\r?\n)*)");

        Assert.IsTrue(trigger.Success, "Could not locate the workflow trigger.");

        var inline = trigger.Groups["inline"].Value;

        if (string.IsNullOrWhiteSpace(Regex.Replace(inline, @"#.*$", string.Empty)) == false)
        {
            return Regex.IsMatch(inline, @"^\s*(?:[""']?pull_request[""']?|\[(?:[^\]]*,)?\s*[""']?pull_request[""']?\s*(?:,[^\]]*)?\])\s*(?:#.*)?$");
        }

        var block = trigger.Groups["block"].Value;
        var topLevel = Regex.Match(block, @"(?m)^(?<indent>[ \t]+)[^\s#]");

        return topLevel.Success
               && Regex.IsMatch(block, $@"(?m)^{Regex.Escape(topLevel.Groups["indent"].Value)}[""']?pull_request[""']?\s*:");
    }

    /// <summary>
    /// Verifies an all branch against the expected ordered set and the solution's current test projects
    /// </summary>
    /// <param name="script">Script text</param>
    /// <param name="allPattern">Pattern selecting the all branch</param>
    /// <param name="repositoryRoot">Repository root</param>
    private static void AssertAllSelection(string script, string allPattern, string repositoryRoot)
    {
        var branch = Regex.Match(script, allPattern);

        Assert.IsTrue(branch.Success, "Could not locate the all-project branch.");

        var selected = ProjectPaths(branch.Groups["body"].Value);
        var solutionProjects = SolutionTestProjects(repositoryRoot);

        Assert.AreSequenceEqual(_expectedTestProjects, selected, "The all-project order changed.");
        Assert.AreSequenceEqual(_expectedTestProjects.Append(SelfHostingTestProject).ToArray(),
                                solutionProjects,
                                SequenceOrder.InAnyOrder,
                                "The all branch and the self-hosting project do not match the solution's test projects.");
    }

    /// <summary>
    /// Verifies one named shell selection
    /// </summary>
    /// <param name="script">Script text</param>
    /// <param name="name">Selection name</param>
    /// <param name="expectedProject">Expected project path</param>
    private static void AssertNamedShellSelection(string script, string name, string expectedProject)
    {
        var match = Regex.Match(script,
                                $@"(?m)^\s*{Regex.Escape(name)}\)\s*projects=\(""(?<path>[^""]+\.csproj)""\)\s*;;");

        Assert.IsTrue(match.Success, $"Could not locate the shell '{name}' selection.");
        Assert.AreEqual(expectedProject, match.Groups["path"].Value);
    }

    /// <summary>
    /// Extracts the body of the shell all branch
    /// </summary>
    /// <param name="script">Script text</param>
    /// <returns>The branch body</returns>
    private static string AllBranchBody(string script)
    {
        var branch = Regex.Match(script, @"(?ms)^\s*all\)\s*\r?\n(?<body>.*?)^\s*;;\s*$");

        Assert.IsTrue(branch.Success, "Could not locate the all-project branch.");

        return branch.Groups["body"].Value;
    }

    /// <summary>
    /// Extracts the projects of the SonarCloud workflow's test loop as solution-relative project paths
    /// </summary>
    /// <param name="repositoryRoot">Repository root</param>
    /// <returns>Project paths in loop order</returns>
    private static string[] SonarCloudLoopProjects(string repositoryRoot)
    {
        var workflow = File.ReadAllText(Path.Combine(repositoryRoot, ".github", "workflows", "SonarCloud.yml"));
        var loop = Regex.Match(workflow, @"(?m)^\s*for\s+project\s+in\s+(?<names>[^;\r\n]+);\s*do\s*$");

        Assert.IsTrue(loop.Success, "Could not locate the SonarCloud test loop.");

        var names = loop.Groups["names"].Value;

        return names.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(name => $"tests/{name}/{name}.csproj")
                    .ToArray();
    }

    /// <summary>
    /// Extracts project paths from a script branch
    /// </summary>
    /// <param name="text">Script branch text</param>
    /// <returns>Project paths in source order</returns>
    private static string[] ProjectPaths(string text)
    {
        return text.Split(['\'', '"'], StringSplitOptions.RemoveEmptyEntries)
                   .Where(segment => segment.StartsWith("tests/Reihitsu.", StringComparison.Ordinal)
                                     && segment.EndsWith(".csproj", StringComparison.Ordinal))
                   .ToArray();
    }

    /// <summary>
    /// Finds every test project listed in the solution by its test SDK reference
    /// </summary>
    /// <param name="repositoryRoot">Repository root</param>
    /// <returns>Solution-relative test-project paths</returns>
    private static string[] SolutionTestProjects(string repositoryRoot)
    {
        var solution = File.ReadAllText(Path.Combine(repositoryRoot, "Reihitsu.sln"));

        return solution.Split('"')
                       .Where(segment => segment.EndsWith(".csproj", StringComparison.Ordinal))
                       .Select(path => path.Replace('\\', '/'))
                       .Where(path => File.ReadAllText(Path.Combine(repositoryRoot, path.Replace('/', Path.DirectorySeparatorChar)))
                                          .Contains("Microsoft.NET.Test.Sdk", StringComparison.Ordinal))
                       .ToArray();
    }

    #endregion // Methods
}