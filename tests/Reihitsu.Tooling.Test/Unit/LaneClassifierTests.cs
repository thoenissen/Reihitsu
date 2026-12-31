using System.IO;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Enumerations;
using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for <see cref="LaneClassifier"/>
/// </summary>
[TestClass]
public sealed class LaneClassifierTests
{
    #region Constants

    /// <summary>
    /// The squad's deferred register folder; entry paths are composed from it so that this source does not name a
    /// register entry itself
    /// </summary>
    private const string RegisterFolder = "squad/deferred/";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the category of paths under <c>sdd/</c> when the diff is not proven text-only: next to the agent instructions,
    /// the rest of <c>sdd/</c> stays text or change doc, also a file named like one of them in another folder or with a name
    /// that only starts like one
    /// </summary>
    /// <param name="path">Changed path</param>
    /// <param name="expected">Expected category</param>
    [TestMethod]
    [DataRow("sdd/changes/2026-10/introduce-sdd.md", PathCategory.ChangeDoc)]
    [DataRow("sdd/specs/formatter/pipeline.md", PathCategory.Text)]
    [DataRow("sdd/work/run/01-spec-author.md", PathCategory.Text)]
    [DataRow("sdd/README.md", PathCategory.Text)]
    [DataRow("sdd/specs/policy.md", PathCategory.Text)]
    [DataRow("sdd/specs/formatter/formatter-architecture.md", PathCategory.Text)]
    [DataRow("sdd/work/run/asking-the-maintainer.md", PathCategory.Text)]
    [DataRow("sdd/policy-draft.md", PathCategory.Text)]
    [DataRow("sdd/formatter-architecture.txt", PathCategory.Text)]
    [DataRow("sdd/changes/2026-11/policy.md", PathCategory.ChangeDoc)]
    public void ClassifyPathAssignsTheCategoryOfPathsUnderSdd(string path, PathCategory expected)
    {
        AssertCategoryWithoutTextOnlyProof(path, expected);
    }

    /// <summary>
    /// Verifies that documentation outside <c>sdd/</c> is text when the diff is not proven text-only, also a file named like
    /// one of the agent instructions under <c>sdd/</c>
    /// </summary>
    /// <param name="path">Changed path</param>
    /// <param name="expected">Expected category</param>
    [TestMethod]
    [DataRow("policy.md", PathCategory.Text)]
    [DataRow("documentation/asking-the-maintainer.md", PathCategory.Text)]
    [DataRow("squad/notes/README.md", PathCategory.Text)]
    [DataRow("documentation/rules/RH3202.md", PathCategory.Text)]
    [DataRow("README.MD", PathCategory.Text)]
    [DataRow(".github/ISSUE_TEMPLATE/formatter_bug_report.yml", PathCategory.Text)]
    [DataRow(".github/PULL_REQUEST_TEMPLATE.md", PathCategory.Text)]
    [DataRow("src/Reihitsu.Analyzer.Package/README.MD", PathCategory.Text)]
    public void ClassifyPathAssignsTheCategoryOfDocumentationOutsideSdd(string path, PathCategory expected)
    {
        AssertCategoryWithoutTextOnlyProof(path, expected);
    }

    /// <summary>
    /// Verifies that workflows, scripts, and agent instructions are tooling when the diff is not proven text-only
    /// </summary>
    /// <param name="path">Changed path</param>
    /// <param name="expected">Expected category</param>
    [TestMethod]
    [DataRow(".github/workflows/build.yml", PathCategory.Tooling)]
    [DataRow("scripts/README.md", PathCategory.Tooling)]
    [DataRow(".claude/agents/auditor.md", PathCategory.Tooling)]
    [DataRow("squad/lead.md", PathCategory.Tooling)]
    [DataRow("AGENTS.md", PathCategory.Tooling)]
    [DataRow("CLAUDE.md", PathCategory.Tooling)]
    public void ClassifyPathAssignsTheCategoryOfWorkflowsScriptsAndAgentInstructions(string path, PathCategory expected)
    {
        AssertCategoryWithoutTextOnlyProof(path, expected);
    }

    /// <summary>
    /// Verifies the category of build and configuration files when the diff is not proven text-only: a <c>reihitsu.json</c> is
    /// tooling only in the repository root
    /// </summary>
    /// <param name="path">Changed path</param>
    /// <param name="expected">Expected category</param>
    [TestMethod]
    [DataRow("Directory.Build.props", PathCategory.Tooling)]
    [DataRow("Release.ruleset", PathCategory.Tooling)]
    [DataRow(".editorconfig", PathCategory.Tooling)]
    [DataRow("Reihitsu.sln", PathCategory.Tooling)]
    [DataRow("reihitsu.json", PathCategory.Tooling)]
    [DataRow("samples/reihitsu.json", PathCategory.Unknown)]
    [DataRow("tests/Reihitsu.Cli.Test/Fixtures/reihitsu.json", PathCategory.Test)]
    [DataRow("tests/Reihitsu.Analyzer.Test/Reihitsu.Analyzer.Test.csproj", PathCategory.Tooling)]
    public void ClassifyPathAssignsTheCategoryOfBuildAndConfigurationFiles(string path, PathCategory expected)
    {
        AssertCategoryWithoutTextOnlyProof(path, expected);
    }

    /// <summary>
    /// Verifies the category of source files by where they live, and that no rule classifies an unknown kind of file, when the
    /// diff is not proven text-only
    /// </summary>
    /// <param name="path">Changed path</param>
    /// <param name="expected">Expected category</param>
    [TestMethod]
    [DataRow("src/Reihitsu.Tooling/LaneClassifier.cs", PathCategory.Tooling)]
    [DataRow("tests/Reihitsu.Tooling.Test/Unit/LaneClassifierTests.cs", PathCategory.Test)]
    [DataRow("tests/Reihitsu.Formatter.Test/Unit/SampleTests.cs", PathCategory.Test)]
    [DataRow("tests/Reihitsu.ArchitectureTests/SampleTests.cs", PathCategory.Test)]
    [DataRow("src/Reihitsu.Formatter/Pipeline/FormattingPipeline.cs", PathCategory.Production)]
    [DataRow("notes.txt", PathCategory.Unknown)]
    public void ClassifyPathAssignsTheCategoryOfSourceFilesAndUnknownFiles(string path, PathCategory expected)
    {
        AssertCategoryWithoutTextOnlyProof(path, expected);
    }

    /// <summary>
    /// Verifies the category of resource files when the diff is not proven text-only: only the two that hold the diagnostic
    /// and code-fix texts are wording, and every other one keeps the category of where it lives
    /// </summary>
    /// <param name="path">Changed path</param>
    /// <param name="expected">Expected category</param>
    [TestMethod]
    [DataRow("src/Reihitsu.Analyzer/AnalyzerResources.resx", PathCategory.Wording)]
    [DataRow("src/Reihitsu.Cli/CliResources.resx", PathCategory.Production)]
    [DataRow("src/Reihitsu.Formatter/FormatterResources.resx", PathCategory.Production)]
    [DataRow("src/Reihitsu.Analyzer/Rules/AnalyzerResources.resx", PathCategory.Production)]
    [DataRow("src/Reihitsu.Analyzer/CodeFixResources.resx", PathCategory.Production)]
    [DataRow("src/Reihitsu.Analyzer.CodeFixes/AnalyzerResources.resx", PathCategory.Production)]
    [DataRow("src/Reihitsu.Analyzer/AnalyzerResources.de.resx", PathCategory.Production)]
    [DataRow("tests/Reihitsu.Analyzer.Test/AnalyzerResources.resx", PathCategory.Test)]
    [DataRow("src/Reihitsu.Tooling/ToolingResources.resx", PathCategory.Tooling)]
    public void ClassifyPathAssignsTheCategoryOfResourceFiles(string path, PathCategory expected)
    {
        AssertCategoryWithoutTextOnlyProof(path, expected);
    }

    /// <summary>
    /// Verifies that every file of the squad's deferred register is text, like the squad's notes, so a run of any lane
    /// can add, extend, or delete an entry — its README, an entry, and a file one level deeper, whether or not the diff
    /// was proven text-only — while a path beside the register stays tooling like the rest of <c>squad/</c>: a file
    /// named like the folder, a folder whose name only starts like it, and a role file
    /// </summary>
    /// <param name="path">Changed path</param>
    /// <param name="isTextOnlyProven">Whether the whole diff was proven text-only</param>
    /// <param name="expected">Expected category</param>
    [TestMethod]
    [DataRow(RegisterFolder + "README.md", false, PathCategory.Text)]
    [DataRow(RegisterFolder + "README.md", true, PathCategory.Text)]
    [DataRow(RegisterFolder + "rare-shape.md", false, PathCategory.Text)]
    [DataRow(RegisterFolder + "rare-shape.md", true, PathCategory.Text)]
    [DataRow(RegisterFolder + "archive/rare-shape.md", false, PathCategory.Text)]
    [DataRow("squad/deferred.md", false, PathCategory.Tooling)]
    [DataRow("squad/deferred-archive/rare-shape.md", false, PathCategory.Tooling)]
    [DataRow("squad/roles/skeptic.md", false, PathCategory.Tooling)]
    public void ClassifyPathTreatsTheDeferredRegisterAsText(string path, bool isTextOnlyProven, PathCategory expected)
    {
        // Act
        var category = LaneClassifier.ClassifyPath(path, isTextOnlyProven);

        // Assert
        Assert.AreEqual(expected, category);
    }

    /// <summary>
    /// Verifies that the repository's root contributing guide is text, whether or not the diff was proven text-only
    /// </summary>
    /// <param name="isTextOnlyProven">Whether the whole diff was proven text-only</param>
    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void ClassifyPathTreatsTheRootContributingGuideAsText(bool isTextOnlyProven)
    {
        // Act
        var category = LaneClassifier.ClassifyPath("CONTRIBUTING.md", isTextOnlyProven);

        // Assert
        Assert.AreEqual(PathCategory.Text, category);
    }

    /// <summary>
    /// Verifies that the root code of conduct and security policy are text, whether or not the diff was proven text-only
    /// </summary>
    /// <param name="path">Root Markdown file</param>
    /// <param name="isTextOnlyProven">Whether the whole diff was proven text-only</param>
    [TestMethod]
    [DataRow("CODE_OF_CONDUCT.md", false)]
    [DataRow("CODE_OF_CONDUCT.md", true)]
    [DataRow("SECURITY.md", false)]
    [DataRow("SECURITY.md", true)]
    public void ClassifyPathTreatsTheRootCommunityFilesAsText(string path, bool isTextOnlyProven)
    {
        // Act
        var category = LaneClassifier.ClassifyPath(path, isTextOnlyProven);

        // Assert
        Assert.AreEqual(PathCategory.Text, category);
    }

    /// <summary>
    /// Verifies that every Markdown file at the repository root is classified by some lane rule
    /// </summary>
    [TestMethod]
    public void ClassifyPathClassifiesEveryRootMarkdownFile()
    {
        // Arrange
        var rootMarkdownFiles = Directory.GetFiles(RepositoryPaths.FindRepositoryRoot())
                                         .Select(Path.GetFileName)
                                         .Where(name => name.EndsWith(".md", StringComparison.OrdinalIgnoreCase))
                                         .ToList();

        // Act
        var unknown = rootMarkdownFiles.Where(name => LaneClassifier.ClassifyPath(name, false) == PathCategory.Unknown)
                                       .ToList();

        // Assert
        Assert.IsNotEmpty(rootMarkdownFiles);
        Assert.IsEmpty(unknown, $"Root Markdown files no lane rule classifies: {string.Join(", ", unknown)}");
    }

    /// <summary>
    /// Verifies that a proven text-only diff turns production and test C# files into text, but leaves tooling and
    /// non-C# production files where they were
    /// </summary>
    /// <param name="path">Changed path</param>
    /// <param name="expected">Expected category</param>
    [TestMethod]
    [DataRow("src/Reihitsu.Formatter/Pipeline/FormattingPipeline.cs", PathCategory.Text)]
    [DataRow("tests/Reihitsu.Formatter.Test/Unit/SampleTests.cs", PathCategory.Text)]
    [DataRow("src/Reihitsu.Tooling/LaneClassifier.cs", PathCategory.Tooling)]
    [DataRow("src/Reihitsu.Analyzer/AnalyzerResources.resx", PathCategory.Wording)]
    [DataRow("src/Reihitsu.Cli/CliResources.resx", PathCategory.Production)]
    public void ClassifyPathTreatsCSharpAsTextOnlyWhenProven(string path, PathCategory expected)
    {
        // Act
        var category = LaneClassifier.ClassifyPath(path, true);

        // Assert
        Assert.AreEqual(expected, category);
    }

    /// <summary>
    /// Verifies that the two resource files holding the diagnostic and code-fix texts are wording, in any letter case
    /// and whether or not the diff was proven text-only
    /// </summary>
    /// <param name="path">Changed path</param>
    /// <param name="isTextOnlyProven">Whether the whole diff was proven text-only</param>
    [TestMethod]
    [DataRow("src/Reihitsu.Analyzer/AnalyzerResources.resx", false)]
    [DataRow("src/Reihitsu.Analyzer/AnalyzerResources.resx", true)]
    [DataRow("src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.resx", false)]
    [DataRow("src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.resx", true)]
    [DataRow("SRC/reihitsu.analyzer/analyzerresources.RESX", false)]
    [DataRow("src/reihitsu.analyzer.codefixes/CODEFIXRESOURCES.resx", true)]
    public void ClassifyPathTreatsTheDiagnosticAndCodeFixResourcesAsWording(string path, bool isTextOnlyProven)
    {
        // Act
        var category = LaneClassifier.ClassifyPath(path, isTextOnlyProven);

        // Assert
        Assert.AreEqual(PathCategory.Wording, category);
    }

    /// <summary>
    /// Verifies that the three files under <c>sdd/</c> that hold agent instructions moved out of <c>AGENTS.md</c> —
    /// the policy, the guide for asking the maintainer, and the formatter architecture — are tooling like
    /// <c>AGENTS.md</c> itself, in any letter case and whether or not the diff was proven text-only
    /// </summary>
    /// <param name="path">Changed path</param>
    /// <param name="isTextOnlyProven">Whether the whole diff was proven text-only</param>
    [TestMethod]
    [DataRow("sdd/policy.md", false)]
    [DataRow("sdd/policy.md", true)]
    [DataRow("sdd/asking-the-maintainer.md", false)]
    [DataRow("sdd/asking-the-maintainer.md", true)]
    [DataRow("sdd/formatter-architecture.md", false)]
    [DataRow("sdd/formatter-architecture.md", true)]
    [DataRow("SDD/Policy.md", false)]
    [DataRow("sdd/ASKING-THE-MAINTAINER.md", true)]
    [DataRow("Sdd/Formatter-Architecture.MD", false)]
    public void ClassifyPathTreatsTheAgentInstructionsUnderSddAsTooling(string path, bool isTextOnlyProven)
    {
        // Act
        var category = LaneClassifier.ClassifyPath(path, isTextOnlyProven);

        // Assert
        Assert.AreEqual(PathCategory.Tooling, category);
    }

    /// <summary>
    /// Verifies the narrowest lane each combination of categories needs under the ordered lane rules without production and
    /// wording paths: tooling decides first, then change doc, test, and text
    /// </summary>
    /// <param name="categories">Categories of the changed paths</param>
    /// <param name="expected">Expected lane</param>
    [TestMethod]
    [DataRow(new PathCategory[0], Lane.Docs)]
    [DataRow(new[] { PathCategory.Text }, Lane.Docs)]
    [DataRow(new[] { PathCategory.Text, PathCategory.Test }, Lane.Tests)]
    [DataRow(new[] { PathCategory.Text, PathCategory.ChangeDoc }, Lane.BehaviorChange)]
    [DataRow(new[] { PathCategory.Tooling, PathCategory.Test }, Lane.Tooling)]
    [DataRow(new[] { PathCategory.Tooling, PathCategory.ChangeDoc }, Lane.Tooling)]
    [DataRow(new[] { PathCategory.Tooling, PathCategory.Text, PathCategory.ChangeDoc }, Lane.Tooling)]
    public void TryGetRequiredLaneReturnsTheNarrowestAdmittingLaneWithoutProductionAndWording(PathCategory[] categories, Lane expected)
    {
        AssertRequiredLane(categories, expected);
    }

    /// <summary>
    /// Verifies the narrowest lane each combination of categories needs under the ordered lane rules with production and
    /// without wording paths: production decides, with or without tooling next to it, and a change doc widens the lane
    /// </summary>
    /// <param name="categories">Categories of the changed paths</param>
    /// <param name="expected">Expected lane</param>
    [TestMethod]
    [DataRow(new[] { PathCategory.Test, PathCategory.Production }, Lane.BugFix)]
    [DataRow(new[] { PathCategory.Production, PathCategory.Tooling }, Lane.BugFix)]
    [DataRow(new[] { PathCategory.Production, PathCategory.Tooling, PathCategory.Text }, Lane.BugFix)]
    [DataRow(new[] { PathCategory.Production, PathCategory.Tooling, PathCategory.Test }, Lane.BugFix)]
    [DataRow(new[] { PathCategory.Production, PathCategory.ChangeDoc }, Lane.BehaviorChange)]
    [DataRow(new[] { PathCategory.Production, PathCategory.Tooling, PathCategory.ChangeDoc }, Lane.BehaviorChange)]
    public void TryGetRequiredLaneReturnsTheNarrowestAdmittingLaneWithProduction(PathCategory[] categories, Lane expected)
    {
        AssertRequiredLane(categories, expected);
    }

    /// <summary>
    /// Verifies the narrowest lane each combination of categories needs under the ordered lane rules with wording and without
    /// production paths: tooling decides first, then wording with or without test paths
    /// </summary>
    /// <param name="categories">Categories of the changed paths</param>
    /// <param name="expected">Expected lane</param>
    [TestMethod]
    [DataRow(new[] { PathCategory.Wording }, Lane.Wording)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Text }, Lane.Wording)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.ChangeDoc }, Lane.Wording)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Text, PathCategory.ChangeDoc }, Lane.Wording)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Test }, Lane.Tests)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Text, PathCategory.Test }, Lane.Tests)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Test, PathCategory.ChangeDoc }, Lane.BehaviorChange)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Tooling, PathCategory.ChangeDoc }, Lane.BehaviorChange)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Tooling, PathCategory.Test, PathCategory.ChangeDoc }, Lane.BehaviorChange)]
    public void TryGetRequiredLaneReturnsTheNarrowestAdmittingLaneWithWording(PathCategory[] categories, Lane expected)
    {
        AssertRequiredLane(categories, expected);
    }

    /// <summary>
    /// Verifies the narrowest lane each combination of categories needs under the ordered lane rules with wording and
    /// production paths: production decides, with or without tooling next to it, and a change doc widens the lane
    /// </summary>
    /// <param name="categories">Categories of the changed paths</param>
    /// <param name="expected">Expected lane</param>
    [TestMethod]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Production, PathCategory.Tooling }, Lane.BugFix)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Production, PathCategory.Tooling, PathCategory.Text, PathCategory.Test }, Lane.BugFix)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Production }, Lane.BugFix)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Production, PathCategory.Test }, Lane.BugFix)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Production, PathCategory.ChangeDoc }, Lane.BehaviorChange)]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Production, PathCategory.Tooling, PathCategory.ChangeDoc }, Lane.BehaviorChange)]
    public void TryGetRequiredLaneReturnsTheNarrowestAdmittingLaneWithWordingAndProduction(PathCategory[] categories, Lane expected)
    {
        AssertRequiredLane(categories, expected);
    }

    /// <summary>
    /// Verifies that wording next to tooling without a change doc leaves no lane, because the tooling lane runs no
    /// spec author to write the texts and the behavior-change lane requires a change doc
    /// </summary>
    /// <param name="categories">Categories of the changed paths</param>
    [TestMethod]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Tooling })]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Tooling, PathCategory.Text })]
    [DataRow(new[] { PathCategory.Wording, PathCategory.Tooling, PathCategory.Test })]
    public void TryGetRequiredLaneFindsNoLaneForWordingAndToolingWithoutChangeDoc(PathCategory[] categories)
    {
        // Act
        var found = LaneClassifier.TryGetRequiredLane(categories, out _, out var reason);

        // Assert
        Assert.IsFalse(found);
        Assert.Contains("wording", reason);
        Assert.Contains("tooling", reason);
        Assert.Contains("without a change doc", reason);
    }

    /// <summary>
    /// Verifies that an unclassified path next to a wording path leaves no lane, because the unknown-path rule decides
    /// first
    /// </summary>
    [TestMethod]
    public void TryGetRequiredLaneFindsNoLaneForAnUnknownPathNextToWording()
    {
        // Act
        var found = LaneClassifier.TryGetRequiredLane([PathCategory.Wording, PathCategory.Unknown], out _, out var reason);

        // Assert
        Assert.IsFalse(found);
        Assert.Contains("no lane rule classifies", reason);
    }

    /// <summary>
    /// Verifies that an unclassified path leaves no lane
    /// </summary>
    [TestMethod]
    public void TryGetRequiredLaneFindsNoLaneForAnUnknownPath()
    {
        // Act
        var found = LaneClassifier.TryGetRequiredLane([PathCategory.Text, PathCategory.Unknown], out _, out var reason);

        // Assert
        Assert.IsFalse(found);
        Assert.Contains("no lane rule classifies", reason);
    }

    /// <summary>
    /// Verifies that an unclassified path next to production and tooling paths leaves no lane, because the unknown-path
    /// rule decides before the production rule
    /// </summary>
    [TestMethod]
    public void TryGetRequiredLaneFindsNoLaneForAnUnknownPathNextToProductionAndTooling()
    {
        // Act
        var found = LaneClassifier.TryGetRequiredLane([PathCategory.Production, PathCategory.Tooling, PathCategory.Unknown], out _, out var reason);

        // Assert
        Assert.IsFalse(found);
        Assert.Contains("no lane rule classifies", reason);
    }

    /// <summary>
    /// Verifies which required lanes a claim of docs or tests covers along the two widening orders, docs, wording, tests, bug
    /// fix, behavior change and docs, tests, tooling, bug fix, behavior change
    /// </summary>
    /// <param name="claimed">Claimed lane</param>
    /// <param name="required">Required lane</param>
    /// <param name="expected">Whether the claim covers the requirement</param>
    [TestMethod]
    [DataRow(Lane.Docs, Lane.Docs, true)]
    [DataRow(Lane.Docs, Lane.Tests, false)]
    [DataRow(Lane.Docs, Lane.Tooling, false)]
    [DataRow(Lane.Tests, Lane.Docs, true)]
    [DataRow(Lane.Tests, Lane.BugFix, false)]
    [DataRow(Lane.Tests, Lane.BehaviorChange, false)]
    [DataRow(Lane.Tests, Lane.Tooling, false)]
    [DataRow(Lane.Docs, Lane.Wording, false)]
    [DataRow(Lane.Tests, Lane.Wording, true)]
    public void CoversFollowsTheWideningOrdersForClaimedDocsAndTests(Lane claimed, Lane required, bool expected)
    {
        AssertCovers(claimed, required, expected);
    }

    /// <summary>
    /// Verifies which required lanes a claim of bug fix or behavior change covers along the two widening orders, docs,
    /// wording, tests, bug fix, behavior change and docs, tests, tooling, bug fix, behavior change; so bug fix covers tooling
    /// </summary>
    /// <param name="claimed">Claimed lane</param>
    /// <param name="required">Required lane</param>
    /// <param name="expected">Whether the claim covers the requirement</param>
    [TestMethod]
    [DataRow(Lane.BugFix, Lane.Docs, true)]
    [DataRow(Lane.BehaviorChange, Lane.Docs, true)]
    [DataRow(Lane.BugFix, Lane.Tests, true)]
    [DataRow(Lane.BehaviorChange, Lane.Tests, true)]
    [DataRow(Lane.BugFix, Lane.Tooling, true)]
    [DataRow(Lane.BugFix, Lane.BehaviorChange, false)]
    [DataRow(Lane.BehaviorChange, Lane.Tooling, true)]
    [DataRow(Lane.BehaviorChange, Lane.BugFix, true)]
    [DataRow(Lane.BugFix, Lane.Wording, true)]
    [DataRow(Lane.BehaviorChange, Lane.Wording, true)]
    public void CoversFollowsTheWideningOrdersForClaimedBugFixAndBehaviorChange(Lane claimed, Lane required, bool expected)
    {
        AssertCovers(claimed, required, expected);
    }

    /// <summary>
    /// Verifies which required lanes a claim of tooling covers along the two widening orders, docs, wording, tests, bug fix,
    /// behavior change and docs, tests, tooling, bug fix, behavior change; so tooling covers neither bug fix nor wording
    /// </summary>
    /// <param name="claimed">Claimed lane</param>
    /// <param name="required">Required lane</param>
    /// <param name="expected">Whether the claim covers the requirement</param>
    [TestMethod]
    [DataRow(Lane.Tooling, Lane.Docs, true)]
    [DataRow(Lane.Tooling, Lane.Tests, true)]
    [DataRow(Lane.Tooling, Lane.BugFix, false)]
    [DataRow(Lane.Tooling, Lane.BehaviorChange, false)]
    [DataRow(Lane.Tooling, Lane.Wording, false)]
    public void CoversFollowsTheWideningOrdersForClaimedTooling(Lane claimed, Lane required, bool expected)
    {
        AssertCovers(claimed, required, expected);
    }

    /// <summary>
    /// Verifies which required lanes a claim of wording covers along the two widening orders, docs, wording, tests, bug fix,
    /// behavior change and docs, tests, tooling, bug fix, behavior change; so wording covers only docs and itself
    /// </summary>
    /// <param name="claimed">Claimed lane</param>
    /// <param name="required">Required lane</param>
    /// <param name="expected">Whether the claim covers the requirement</param>
    [TestMethod]
    [DataRow(Lane.Wording, Lane.Wording, true)]
    [DataRow(Lane.Wording, Lane.Docs, true)]
    [DataRow(Lane.Wording, Lane.Tests, false)]
    [DataRow(Lane.Wording, Lane.BugFix, false)]
    [DataRow(Lane.Wording, Lane.BehaviorChange, false)]
    [DataRow(Lane.Wording, Lane.Tooling, false)]
    public void CoversFollowsTheWideningOrdersForClaimedWording(Lane claimed, Lane required, bool expected)
    {
        AssertCovers(claimed, required, expected);
    }

    /// <summary>
    /// Verifies that the wording lane is spelled <c>wording</c> as the scripts take it
    /// </summary>
    [TestMethod]
    public void WordingLaneIsNamedWording()
    {
        // Act
        var parsed = LaneClassifier.TryParseLane("wording", out var lane);
        var name = LaneClassifier.GetName(Lane.Wording);

        // Assert
        Assert.IsTrue(parsed);
        Assert.AreEqual(Lane.Wording, lane);
        Assert.AreEqual("wording", name);
    }

    /// <summary>
    /// Verifies that every lane name parses back to the lane it names
    /// </summary>
    /// <param name="lane">Lane to round-trip</param>
    [TestMethod]
    [DataRow(Lane.Docs)]
    [DataRow(Lane.Tests)]
    [DataRow(Lane.BugFix)]
    [DataRow(Lane.BehaviorChange)]
    [DataRow(Lane.Tooling)]
    [DataRow(Lane.Wording)]
    public void LaneNamesRoundTrip(Lane lane)
    {
        // Act
        var parsed = LaneClassifier.TryParseLane(LaneClassifier.GetName(lane), out var result);

        // Assert
        Assert.IsTrue(parsed);
        Assert.AreEqual(lane, result);
    }

    /// <summary>
    /// Asserts the category of a path when the diff is not proven text-only
    /// </summary>
    /// <param name="path">Changed path</param>
    /// <param name="expected">Expected category</param>
    private static void AssertCategoryWithoutTextOnlyProof(string path, PathCategory expected)
    {
        // Act
        var category = LaneClassifier.ClassifyPath(path, false);

        // Assert
        Assert.AreEqual(expected, category);
    }

    /// <summary>
    /// Asserts the narrowest lane a combination of categories needs
    /// </summary>
    /// <param name="categories">Categories of the changed paths</param>
    /// <param name="expected">Expected lane</param>
    private static void AssertRequiredLane(PathCategory[] categories, Lane expected)
    {
        // Act
        var found = LaneClassifier.TryGetRequiredLane(categories, out var lane, out _);

        // Assert
        Assert.IsTrue(found);
        Assert.AreEqual(expected, lane);
    }

    /// <summary>
    /// Asserts whether a claimed lane covers a required lane
    /// </summary>
    /// <param name="claimed">Claimed lane</param>
    /// <param name="required">Required lane</param>
    /// <param name="expected">Whether the claim covers the requirement</param>
    private static void AssertCovers(Lane claimed, Lane required, bool expected)
    {
        // Act
        var covers = LaneClassifier.Covers(claimed, required);

        // Assert
        Assert.AreEqual(expected, covers);
    }

    #endregion // Methods
}