using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.ArchitectureTests.Helpers;

namespace Reihitsu.ArchitectureTests.Sdd;

/// <summary>
/// Guards that no change doc or spec points into a squad run's working folder. The folder
/// <c>sdd/work/&lt;slug&gt;/</c> is deleted before the run's pull request is ready, so a path to one of its files,
/// or a reference to one of its handovers by number, points at nothing once merged; a change doc keeps the facts
/// instead of the path. Sentences that describe the working folder in general, with placeholders instead of a
/// concrete run, stay legitimate
/// </summary>
[TestClass]
public sealed class WorkFolderPointerTests
{
    #region Constants

    /// <summary>
    /// The folders, relative to the repository root, whose Markdown files the scan reads: the change docs and the
    /// specs
    /// </summary>
    private static readonly string[] _scannedFolders = [Path.Combine("sdd", "changes"), Path.Combine("sdd", "specs")];

    /// <summary>
    /// Matches a path into a concrete run's working folder: <see cref="TemporaryDocuments.RunWorkFolder"/> or a
    /// relative <c>../</c> link target ending in <see cref="TemporaryDocuments.RunWorkFolderName"/>, followed by a
    /// slug that starts with a letter or digit, and optionally by the path of a file in it. Both alternatives are
    /// built from <see cref="TemporaryDocuments"/>, which owns the folder's location. A placeholder slug such as
    /// <c>&lt;slug&gt;</c>, the folder <c>sdd/work/</c> alone, and paths that only share the text prefix, such as
    /// <c>sdd/workflow.md</c>, do not match. Trailing sentence punctuation is not part of the match
    /// </summary>
    private static readonly Regex _workFolderPathPattern = new($@"(?:(?<![A-Za-z0-9_-]){Regex.Escape(TemporaryDocuments.RunWorkFolder)}|(?<![A-Za-z0-9_./-])(?:\.\./)+{Regex.Escape(TemporaryDocuments.RunWorkFolderName)}/)[A-Za-z0-9](?:[A-Za-z0-9._-]*[A-Za-z0-9_-])?(?:/(?:[A-Za-z0-9._-]*[A-Za-z0-9_-])?)*",
                                                               RegexOptions.None,
                                                               Regex.InfiniteMatchTimeout);

    /// <summary>
    /// Matches a handover named by its number, such as <c>handover 05</c> or <c>Handovers 04</c>; the word without a
    /// number directly after it does not match
    /// </summary>
    private static readonly Regex _handoverNumberPattern = new(@"(?<![A-Za-z0-9_-])handovers?[ \t]+[0-9]+(?![A-Za-z0-9_])",
                                                               RegexOptions.IgnoreCase,
                                                               Regex.InfiniteMatchTimeout);

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies that no change doc or spec of the repository points at a run's working folder or at a handover by
    /// number
    /// </summary>
    [TestMethod]
    public void RepositoryChangeDocsAndSpecsHoldNoWorkFolderPointers()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var findings = ScanForWorkFolderPointers(repositoryRoot);

        // Assert
        Assert.IsEmpty(findings,
                       $"Change docs or specs point into a run's working folder, which is deleted before the pull request is ready; state the facts instead:{Environment.NewLine}{string.Join(Environment.NewLine, findings.Select(finding => $"{finding.FilePath}:{finding.Line}: {finding.MatchedText}"))}");
    }

    /// <summary>
    /// Verifies that the scan reports the path of a concrete file in a run's working folder in a change doc, with
    /// the file and the line it stands on
    /// </summary>
    [TestMethod]
    public void ScanDetectsWorkFolderFilePathInChangeDoc()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("sdd", "changes", "2026-01", "sample.md"),
                              "# Sample\n\nThe skeptic's finding is in `sdd/work/sample-run/04-skeptic.md`.\n");

            // Act
            var findings = ScanForWorkFolderPointers(fixture.Path);

            // Assert
            Assert.HasCount(1, findings);
            Assert.AreEqual("sdd/changes/2026-01/sample.md", findings[0].FilePath);
            Assert.AreEqual(3, findings[0].Line);
            Assert.AreEqual("sdd/work/sample-run/04-skeptic.md", findings[0].MatchedText);
        }
    }

    /// <summary>
    /// Verifies that the scan reports a pointer at a concrete run's working folder in a spec, both in a spec at the
    /// top of <c>sdd/specs</c> and in a spec of a subfolder, with and without the trailing slash
    /// </summary>
    [TestMethod]
    public void ScanDetectsWorkFolderPathInSpecs()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("sdd", "specs", "README.md"), "See `sdd/work/sample-run/` for the examples.\n");
            fixture.WriteFile(Path.Combine("sdd", "specs", "cli", "sample.md"), "# Sample\nThe run kept its notes in `sdd/work/sample-run`.\n");

            // Act
            var findings = ScanForWorkFolderPointers(fixture.Path);

            // Assert
            Assert.HasCount(2, findings);
            Assert.Contains(finding => finding.FilePath == "sdd/specs/README.md"
                                       && finding.Line == 1
                                       && finding.MatchedText == "sdd/work/sample-run/",
                            findings);
            Assert.Contains(finding => finding.FilePath == "sdd/specs/cli/sample.md" && finding.Line == 2, findings);
        }
    }

    /// <summary>
    /// Verifies that the scan reports a relative Markdown link from a change doc to a file in a run's working
    /// folder
    /// </summary>
    [TestMethod]
    public void ScanDetectsRelativeLinkIntoWorkFolder()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("sdd", "changes", "2026-01", "sample.md"),
                              "# Sample\n\nAs [the skeptic found](../../work/sample-run/04-skeptic.md), the input breaks.\n");

            // Act
            var findings = ScanForWorkFolderPointers(fixture.Path);

            // Assert
            Assert.HasCount(1, findings);
            Assert.AreEqual("sdd/changes/2026-01/sample.md", findings[0].FilePath);
            Assert.AreEqual(3, findings[0].Line);
            Assert.AreEqual("../../work/sample-run/04-skeptic.md", findings[0].MatchedText);
        }
    }

    /// <summary>
    /// Verifies that the scan reports a reference to a handover by number, with a two-digit and a one-digit number,
    /// in lower and upper case, and in the plural form, each at its own line
    /// </summary>
    [TestMethod]
    public void ScanDetectsHandoverByNumber()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("sdd", "changes", "2026-01", "sample.md"),
                              "# Sample\n\nThe maintainer chose the first option (handover 05, output question 1).\nHandover 3 records the input.\nAs handovers 04 and 06 show, it holds.\n");

            // Act
            var findings = ScanForWorkFolderPointers(fixture.Path);

            // Assert
            Assert.HasCount(3, findings);
            Assert.Contains(finding => finding.FilePath == "sdd/changes/2026-01/sample.md"
                                       && finding.Line == 3
                                       && finding.MatchedText == "handover 05",
                            findings);
            Assert.Contains(finding => finding.FilePath == "sdd/changes/2026-01/sample.md"
                                       && finding.Line == 4
                                       && finding.MatchedText == "Handover 3",
                            findings);
            Assert.Contains(finding => finding.FilePath == "sdd/changes/2026-01/sample.md" && finding.Line == 5, findings);
        }
    }

    /// <summary>
    /// Verifies that the scan reports a handover by number in a spec as well as in a change doc
    /// </summary>
    [TestMethod]
    public void ScanDetectsHandoverByNumberInSpec()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("sdd", "specs", "shared", "sample.md"), "# Sample\n\nDecided in handover 02.\n");

            // Act
            var findings = ScanForWorkFolderPointers(fixture.Path);

            // Assert
            Assert.HasCount(1, findings);
            Assert.AreEqual("sdd/specs/shared/sample.md", findings[0].FilePath);
            Assert.AreEqual(3, findings[0].Line);
            Assert.AreEqual("handover 02", findings[0].MatchedText);
        }
    }

    /// <summary>
    /// Verifies that the scan reports every pointer of a file: one per line, and two that stand on one line
    /// </summary>
    [TestMethod]
    public void ScanReportsEveryPointerOfAFile()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("sdd", "changes", "2026-01", "sample.md"),
                              "See `sdd/work/sample-run/00-lead.md`.\n\nThe test in `sdd/work/sample-run/03-test-implementer.md` (handover 03) fails.\n");

            // Act
            var findings = ScanForWorkFolderPointers(fixture.Path);

            // Assert
            Assert.HasCount(3, findings);
            Assert.Contains(finding => finding.Line == 1 && finding.MatchedText == "sdd/work/sample-run/00-lead.md", findings);
            Assert.Contains(finding => finding.Line == 3 && finding.MatchedText == "sdd/work/sample-run/03-test-implementer.md", findings);
            Assert.Contains(finding => finding.Line == 3 && finding.MatchedText == "handover 03", findings);
        }
    }

    /// <summary>
    /// Verifies that the scan reports the line of a pointer in a file with CRLF line endings, and that the matched
    /// text does not carry the carriage return
    /// </summary>
    [TestMethod]
    public void ScanReportsLineOfPointerInCrlfFile()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("sdd", "changes", "2026-01", "sample.md"),
                              "# Sample\r\n\r\nSee sdd/work/sample-run/04-skeptic.md\r\nDecided in handover 05\r\n");

            // Act
            var findings = ScanForWorkFolderPointers(fixture.Path);

            // Assert
            Assert.HasCount(2, findings);
            Assert.Contains(finding => finding.Line == 3 && finding.MatchedText == "sdd/work/sample-run/04-skeptic.md", findings);
            Assert.Contains(finding => finding.Line == 4 && finding.MatchedText == "handover 05", findings);
        }
    }

    /// <summary>
    /// Verifies that the scan accepts the sentences that describe the working folder in general: the folder itself,
    /// placeholder paths, and the folder layout, as the change doc that introduced the folder writes them
    /// </summary>
    [TestMethod]
    public void ScanAcceptsGeneralDescriptionsOfWorkFolder()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("sdd", "changes", "2026-01", "sample.md"),
                              "Plans and handovers of a run are temporary working docs under `sdd/work/`, never merged.\n"
                              + "\n"
                              + "```\n"
                              + "sdd/\n"
                              + "  work/\n"
                              + "    <slug>/…             temporary working docs; never merged\n"
                              + "```\n"
                              + "\n"
                              + "Working notes of a run live under `sdd/work/<slug>/` on the PR branch; a PR that still contains `sdd/work/` is not mergeable.\n"
                              + "Every role writes its result to `sdd/work/<slug>/<nn>-<role>.md`, starting with `Role`, `Commit`, and `Verdict`.\n");
            fixture.WriteFile(Path.Combine("sdd", "specs", "shared", "sample.md"), "Temporary documents below sdd/work/ are skipped.\n");

            // Act
            var findings = ScanForWorkFolderPointers(fixture.Path);

            // Assert
            Assert.IsEmpty(findings);
        }
    }

    /// <summary>
    /// Verifies that the scan accepts the word handover without a number: singular, plural, possessive, and at the
    /// start of a sentence
    /// </summary>
    [TestMethod]
    public void ScanAcceptsHandoverWithoutNumber()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("sdd", "changes", "2026-01", "sample.md"),
                              "Each role writes its handover. The next role reads the skeptic's handover and the specs.\n"
                              + "Handovers carry facts; a handover's verdict comes first.\n"
                              + "The handover of 2 roles is read in order.\n");

            // Act
            var findings = ScanForWorkFolderPointers(fixture.Path);

            // Assert
            Assert.IsEmpty(findings);
        }
    }

    /// <summary>
    /// Verifies that the scan accepts paths that contain a <c>work</c> segment without pointing into the runs'
    /// working folder: full paths and diff headers of a sample directory, and paths that only share the text prefix
    /// <c>sdd/work</c>
    /// </summary>
    [TestMethod]
    public void ScanAcceptsWorkPathsOutsideRunWorkFolder()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("sdd", "changes", "2026-01", "sample.md"),
                              "Run in `/work/src`, with `/work/other/B.cs` unformatted:\n"
                              + "--- a//work/src/A.cs\n"
                              + "+++ b//work/src/A.cs\n"
                              + "- **Drop only the doubled slash** (`--- a/work/src/A.cs`) — rejected.\n"
                              + "See `sdd/workflow.md` and `sdd/work-archive/run.md`.\n");

            // Act
            var findings = ScanForWorkFolderPointers(fixture.Path);

            // Assert
            Assert.IsEmpty(findings);
        }
    }

    /// <summary>
    /// Verifies that the scan reads only change docs and specs: the same pointers in the SDD rulebook, a squad file,
    /// the agent instructions, and a run's own working folder are not reported
    /// </summary>
    [TestMethod]
    public void ScanIgnoresFilesOutsideChangeDocsAndSpecs()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            const string pointers = "See `sdd/work/sample-run/04-skeptic.md` (handover 05).\n";

            fixture.WriteFile(Path.Combine("sdd", "README.md"), pointers);
            fixture.WriteFile(Path.Combine("sdd", "work", "sample-run", "00-lead.md"), pointers);
            fixture.WriteFile(Path.Combine("squad", "lead.md"), pointers);
            fixture.WriteFile("AGENTS.md", pointers);

            // Act
            var findings = ScanForWorkFolderPointers(fixture.Path);

            // Assert
            Assert.IsEmpty(findings);
        }
    }

    /// <summary>
    /// Verifies that a pointer in a change doc is reported while the same pointer stands in files the scan does not
    /// read, and that only the change doc is reported
    /// </summary>
    [TestMethod]
    public void ScanDetectsChangeDocPointerBesideIgnoredFiles()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            const string pointer = "See `sdd/work/sample-run/04-skeptic.md`.\n";

            fixture.WriteFile(Path.Combine("sdd", "work", "sample-run", "00-lead.md"), pointer);
            fixture.WriteFile(Path.Combine("sdd", "README.md"), pointer);
            fixture.WriteFile(Path.Combine("sdd", "changes", "2026-01", "sample.md"), pointer);

            // Act
            var findings = ScanForWorkFolderPointers(fixture.Path);

            // Assert
            Assert.HasCount(1, findings);
            Assert.AreEqual("sdd/changes/2026-01/sample.md", findings[0].FilePath);
            Assert.AreEqual(1, findings[0].Line);
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Scans the Markdown files below <c>sdd/changes</c> and <c>sdd/specs</c> of <paramref name="rootDirectory"/>
    /// for paths into a concrete run's working folder and for handovers named by number
    /// </summary>
    /// <param name="rootDirectory">Repository root to scan</param>
    /// <returns>One finding per pointer, in file, line, and column order</returns>
    internal static IReadOnlyList<WorkFolderPointer> ScanForWorkFolderPointers(string rootDirectory)
    {
        var findings = new List<WorkFolderPointer>();

        foreach (var scannedFolder in _scannedFolders)
        {
            var folderPath = Path.Combine(rootDirectory, scannedFolder);

            if (Directory.Exists(folderPath) == false)
            {
                continue;
            }

            foreach (var filePath in Directory.EnumerateFiles(folderPath, "*.md", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
            {
                var relativePath = Path.GetRelativePath(rootDirectory, filePath).Replace('\\', '/');
                var lines = File.ReadAllLines(filePath);

                for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
                {
                    var matches = _workFolderPathPattern.Matches(lines[lineIndex])
                                                        .Concat(_handoverNumberPattern.Matches(lines[lineIndex]))
                                                        .OrderBy(match => match.Index);

                    foreach (var match in matches)
                    {
                        findings.Add(new WorkFolderPointer(relativePath, lineIndex + 1, match.Value));
                    }
                }
            }
        }

        return findings;
    }

    #endregion // Methods
}