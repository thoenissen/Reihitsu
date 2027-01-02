using System;
using System.IO;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.ArchitectureTests.Helpers;

namespace Reihitsu.ArchitectureTests.General;

/// <summary>
/// Guards that no file outside the squad's deferred register names an entry in it. An entry is deleted once it is
/// promoted to an issue, so a reference to one would point at a file that is going away; like a note, an entry is
/// named by no spec, source, or role file. The register's own <c>README.md</c> describes the register and is
/// permanent, so it may be referenced; entries may name each other; and the temporary documents — a run's working
/// folder under <c>sdd/work/</c> and the squad's notes — may name the entries their run wrote. Entry paths in this
/// source are composed from <see cref="DeferredRegister.Folder"/> so that it does not name an entry itself
/// </summary>
[TestClass]
public sealed class SquadDeferredReferenceTests
{
    #region Tests

    /// <summary>
    /// Verifies that no file of the repository outside the register names a register entry
    /// </summary>
    [TestMethod]
    public void RepositoryFilesReferenceNoDeferredEntry()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var findings = DeferredRegister.FindEntryReferences(repositoryRoot);

        // Assert
        Assert.IsEmpty(findings,
                       $"Files outside {DeferredRegister.Folder} name a register entry, which is deleted on promotion:{Environment.NewLine}{string.Join(Environment.NewLine, findings)}");
    }

    /// <summary>
    /// Verifies that the scan reports an entry named by its repository path in the agent instructions, by a relative
    /// link in a role file, in a spec, and in a source comment, each with its path and line
    /// </summary>
    [TestMethod]
    public void ScanDetectsEntryReferencesInInstructionsRolesSpecsAndSource()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile("AGENTS.md", $"See `{DeferredRegister.Folder}rare-shape.md` for details.\n");
            fixture.WriteFile(Path.Combine("squad", "roles", "role.md"),
                              $"# Role\n\nRead [the entry](../{DeferredRegister.FolderName}/rare-shape.md).\n");
            fixture.WriteFile(Path.Combine("sdd", "specs", "formatter", "sample.md"), $"Deferred as `{DeferredRegister.Folder}sample-cleanup.md`.\n");
            fixture.WriteFile(Path.Combine("src", "Sample", "Sample.cs"), $"// Left as written, see {DeferredRegister.Folder}rare-shape.md\n");

            // Act
            var findings = DeferredRegister.FindEntryReferences(fixture.Path);

            // Assert
            Assert.HasCount(4, findings);
            Assert.Contains(finding => finding.StartsWith("AGENTS.md:1:", StringComparison.Ordinal), findings);
            Assert.Contains(finding => finding.StartsWith("squad/roles/role.md:3:", StringComparison.Ordinal), findings);
            Assert.Contains(finding => finding.StartsWith("sdd/specs/formatter/sample.md:1:", StringComparison.Ordinal), findings);
            Assert.Contains(finding => finding.StartsWith("src/Sample/Sample.cs:1:", StringComparison.Ordinal), findings);
        }
    }

    /// <summary>
    /// Verifies that the scan accepts a reference to the register's README, a placeholder file name, a reference
    /// between two entries, a reference in the register's README, version control, and build output
    /// </summary>
    [TestMethod]
    public void ScanIgnoresReadmePlaceholdersEntriesAndBuildOutput()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("squad", "lead.md"),
                              $"Write `{DeferredRegister.Folder}<slug>.md` in the form [{DeferredRegister.FolderName}/README.md]({DeferredRegister.FolderName}/README.md).\n");
            fixture.WriteFile(Path.Combine("squad", DeferredRegister.FolderName, "rare-shape.md"),
                              $"Related to {DeferredRegister.FolderName}/other-shape.md.\n");
            fixture.WriteFile(DeferredRegister.Readme, $"# Deferred register\n\nSee `{DeferredRegister.Folder}rare-shape.md`.\n");
            fixture.WriteFile(Path.Combine(".git", "description.md"), $"`{DeferredRegister.Folder}rare-shape.md`\n");
            fixture.WriteFile(Path.Combine("src", "Sample", "obj", "Sample.md"), $"`{DeferredRegister.Folder}rare-shape.md`\n");
            fixture.WriteFile(Path.Combine("src", "Sample", "bin", "Sample.md"), $"`{DeferredRegister.Folder}rare-shape.md`\n");

            // Act
            var findings = DeferredRegister.FindEntryReferences(fixture.Path);

            // Assert
            Assert.IsEmpty(findings);
        }
    }

    /// <summary>
    /// Verifies that the scan accepts the temporary documents naming the entries their run wrote: a handover under
    /// <c>sdd/work/</c>, a file one level deeper there, and the run's note
    /// </summary>
    [TestMethod]
    public void ScanIgnoresEntryReferencesInRunHandoversAndNotes()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("sdd", "work", "sample-run", "00-lead.md"), $"Wrote `{DeferredRegister.Folder}rare-shape.md`.\n");
            fixture.WriteFile(Path.Combine("sdd", "work", "sample-run", "scratch", "Probe.cs"),
                              $"// ../../../../{DeferredRegister.Folder}rare-shape.md\n");
            fixture.WriteFile(Path.Combine("squad", TemporaryDocuments.NotesFolderName, "2026-01-01-sample-run.md"),
                              $"Added a sighting to `{DeferredRegister.Folder}rare-shape.md`.\n");

            // Act
            var findings = DeferredRegister.FindEntryReferences(fixture.Path);

            // Assert
            Assert.IsEmpty(findings);
        }
    }

    /// <summary>
    /// Verifies that an entry reference in a permanent file still fails the scan while a run handover and a note name
    /// the same entry, and that only the permanent file is reported
    /// </summary>
    [TestMethod]
    public void ScanDetectsEntryReferenceInPermanentFileBesideTemporaryDocuments()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("sdd", "work", "sample-run", "00-lead.md"), $"`{DeferredRegister.Folder}rare-shape.md`\n");
            fixture.WriteFile(Path.Combine("squad", TemporaryDocuments.NotesFolderName, "2026-01-01-sample-run.md"),
                              $"`{DeferredRegister.Folder}rare-shape.md`\n");
            fixture.WriteFile(Path.Combine("sdd", "policy.md"), $"See `{DeferredRegister.Folder}rare-shape.md`.\n");

            // Act
            var findings = DeferredRegister.FindEntryReferences(fixture.Path);

            // Assert
            Assert.HasCount(1, findings);
            Assert.Contains(finding => finding.StartsWith("sdd/policy.md:1:", StringComparison.Ordinal), findings);
        }
    }

    /// <summary>
    /// Verifies that the scan reports entry references in files beside the register: a file named like the folder, a
    /// folder whose name only starts like it, and a folder of that name below another folder
    /// </summary>
    [TestMethod]
    public void ScanDetectsEntryReferenceInFoldersBesideTheRegister()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile(Path.Combine("squad", DeferredRegister.FolderName + ".md"), $"`{DeferredRegister.Folder}rare-shape.md`\n");
            fixture.WriteFile(Path.Combine("squad", DeferredRegister.FolderName + "-archive", "page.md"),
                              $"`{DeferredRegister.Folder}rare-shape.md`\n");
            fixture.WriteFile(Path.Combine("documentation", "squad", DeferredRegister.FolderName, "page.md"),
                              $"`{DeferredRegister.Folder}rare-shape.md`\n");

            // Act
            var findings = DeferredRegister.FindEntryReferences(fixture.Path);

            // Assert
            Assert.HasCount(3, findings);
            Assert.Contains(finding => finding.StartsWith($"squad/{DeferredRegister.FolderName}.md:1:", StringComparison.Ordinal), findings);
            Assert.Contains(finding => finding.StartsWith($"squad/{DeferredRegister.FolderName}-archive/page.md:1:", StringComparison.Ordinal),
                            findings);
            Assert.Contains(finding => finding.StartsWith($"documentation/squad/{DeferredRegister.FolderName}/page.md:1:", StringComparison.Ordinal),
                            findings);
        }
    }

    #endregion // Tests
}