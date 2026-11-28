using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.ArchitectureTests.Helpers;

namespace Reihitsu.ArchitectureTests.General;

/// <summary>
/// Guards that every relative link in the repository's Markdown files resolves: its path names an existing file
/// or directory, and an anchor into a Markdown file names a heading of that file. Text moved from one document to
/// another keeps every link to it working only when each link is updated, and this scan finds the ones that were
/// not. External links, links inside code, and the files that are temporary — the squad's dated notes and the
/// runs' working docs under <c>sdd/work/</c> — are not checked; the notes folder's permanent <c>README.md</c> is
/// </summary>
[TestClass]
public sealed class MarkdownLinkTests
{
    #region Constants

    /// <summary>
    /// The folder of the squad runs' temporary working docs relative to the repository root, which the scan skips
    /// because it is deleted before a run's pull request is merged
    /// </summary>
    private const string RunWorkFolder = "sdd/work/";

    /// <summary>
    /// The squad's notes folder relative to the repository root, whose dated notes the scan skips because they are
    /// temporary input that is deleted once folded into a rule
    /// </summary>
    private const string NotesFolder = "squad/notes/";

    /// <summary>
    /// The permanent description and template of the notes folder relative to the repository root, which the scan
    /// checks like any other permanent file
    /// </summary>
    private const string NotesReadme = NotesFolder + "README.md";

    /// <summary>
    /// Version-control directory the scan never enters, next to the build output that
    /// <see cref="BuildOutputDirectories"/> decides
    /// </summary>
    private const string VersionControlDirectory = ".git";

    /// <summary>
    /// Matches an inline link or image and captures its target; a target with a title or with whitespace is not
    /// matched
    /// </summary>
    private static readonly Regex _linkPattern = new(@"\[[^\]]*\]\((?<target>[^)\s]+)\)", RegexOptions.None, Regex.InfiniteMatchTimeout);

    /// <summary>
    /// Matches a target that starts with a URI scheme, such as <c>https:</c> or <c>mailto:</c>
    /// </summary>
    private static readonly Regex _schemePattern = new("^[A-Za-z][A-Za-z0-9+.-]*:", RegexOptions.None, Regex.InfiniteMatchTimeout);

    /// <summary>
    /// Matches one inline code span
    /// </summary>
    private static readonly Regex _codeSpanPattern = new("`[^`]*`", RegexOptions.None, Regex.InfiniteMatchTimeout);

    /// <summary>
    /// Matches an ATX heading and captures its text without the trailing closing hashes
    /// </summary>
    private static readonly Regex _headingPattern = new(@"^#{1,6}\s+(?<text>.*?)\s*#*\s*$", RegexOptions.None, Regex.InfiniteMatchTimeout);

    /// <summary>
    /// Matches every character GitHub drops when it derives an anchor from a heading
    /// </summary>
    private static readonly Regex _anchorDroppedCharacterPattern = new(@"[^\p{L}\p{Mn}\p{Nd}\p{Pc} -]", RegexOptions.None, Regex.InfiniteMatchTimeout);

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies that every relative link in the repository's Markdown files resolves to an existing file, and that
    /// every anchor into a Markdown file names one of its headings
    /// </summary>
    [TestMethod]
    public void EveryRelativeMarkdownLinkResolves()
    {
        // Arrange
        var repositoryRoot = RepositoryRoot.Find();

        // Act
        var findings = ScanForBrokenLinks(repositoryRoot);

        // Assert
        Assert.IsEmpty(findings, $"Markdown links that do not resolve:{Environment.NewLine}{string.Join(Environment.NewLine, findings)}");
    }

    /// <summary>
    /// Verifies that the scan reports a link to a file that does not exist, by its file and line
    /// </summary>
    [TestMethod]
    public void ScanReportsLinkToMissingFile()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile("AGENTS.md", "# Instructions\n\nRead [the policy](sdd/policy.md).\n");

            // Act
            var findings = ScanForBrokenLinks(fixture.Path);

            // Assert
            Assert.HasCount(1, findings);
            Assert.StartsWith("AGENTS.md:3:", findings[0]);
            Assert.Contains("sdd/policy.md", findings[0]);
        }
    }

    /// <summary>
    /// Verifies that the scan accepts links to an existing file and an existing directory, relative to the
    /// linking file's directory
    /// </summary>
    [TestMethod]
    public void ScanAcceptsLinksToExistingFileAndDirectory()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile("squad/README.md", "# The squad\n");
            fixture.WriteFile("squad/roles/auditor.md", "# Auditor\n\nRead [the core](../README.md) and [the roles](../roles/).\n");

            // Act
            var findings = ScanForBrokenLinks(fixture.Path);

            // Assert
            Assert.IsEmpty(findings);
        }
    }

    /// <summary>
    /// Verifies that the scan reports a link whose anchor names no heading of the Markdown file it points to
    /// </summary>
    [TestMethod]
    public void ScanReportsAnchorWithoutHeading()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile("AGENTS.md", "# Instructions\n\n## Build\n");
            fixture.WriteFile("squad/README.md", "# The squad\n\nSee [inputs](../AGENTS.md#supported-inputs).\n");

            // Act
            var findings = ScanForBrokenLinks(fixture.Path);

            // Assert
            Assert.HasCount(1, findings);
            Assert.StartsWith("squad/README.md:3:", findings[0]);
            Assert.Contains("#supported-inputs", findings[0]);
        }
    }

    /// <summary>
    /// Verifies that the scan derives an anchor from a heading as GitHub does: lower case, punctuation and code
    /// marks dropped, spaces turned into hyphens, and hyphens kept
    /// </summary>
    [TestMethod]
    public void ScanAcceptsAnchorsDerivedFromHeadings()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile("sdd/README.md", "# Spec Driven Development\n\n## The formatter may do more than the analyzers (P11)\n\n### Code-fix coverage\n\n## `Output` questions, *briefly* ##\n");
            fixture.WriteFile("AGENTS.md",
                              "# Instructions\n\n"
                              + "See [P11](sdd/README.md#the-formatter-may-do-more-than-the-analyzers-p11), "
                              + "[coverage](sdd/README.md#code-fix-coverage), "
                              + "and [questions](sdd/README.md#output-questions-briefly).\n");

            // Act
            var findings = ScanForBrokenLinks(fixture.Path);

            // Assert
            Assert.IsEmpty(findings);
        }
    }

    /// <summary>
    /// Verifies that the scan accepts the numbered anchor of a repeated heading and reports a number no heading has
    /// </summary>
    [TestMethod]
    public void ScanNumbersAnchorsOfRepeatedHeadings()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile("doc.md", "# Doc\n\n## Inputs\n\n## Inputs\n\nSee [first](#inputs), [second](#inputs-1), and [third](#inputs-2).\n");

            // Act
            var findings = ScanForBrokenLinks(fixture.Path);

            // Assert
            Assert.HasCount(1, findings);
            Assert.Contains("#inputs-2", findings[0]);
        }
    }

    /// <summary>
    /// Verifies that the scan checks an anchor into the linking file itself, accepting a heading it has and
    /// reporting one it lacks
    /// </summary>
    [TestMethod]
    public void ScanChecksAnchorsIntoTheSameFile()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile("squad/README.md", "# The squad\n\n## Coverage first\n\nSee [coverage](#coverage-first) and [scope](#scope).\n");

            // Act
            var findings = ScanForBrokenLinks(fixture.Path);

            // Assert
            Assert.HasCount(1, findings);
            Assert.Contains("#scope", findings[0]);
        }
    }

    /// <summary>
    /// Verifies that the scan skips external links, links inside a code span or a fenced block, headings inside a
    /// fenced block, and the anchor of a link into a file that is not Markdown
    /// </summary>
    [TestMethod]
    public void ScanSkipsExternalLinksCodeAndAnchorsIntoOtherFiles()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile("scripts/test.sh", "#!/bin/sh\n");
            fixture.WriteFile("README.md",
                              "# Readme\n\n"
                              + "See [site](https://example.com/missing.md#nowhere) and [mail](mailto:someone@example.com).\n"
                              + "Write `[x](missing.md)` in a span.\n"
                              + "Run [the script](scripts/test.sh#L1).\n"
                              + "```markdown\n## Fenced heading\n[x](missing.md)\n```\n"
                              + "~~~\n[y](missing.md)\n~~~\n");

            // Act
            var findings = ScanForBrokenLinks(fixture.Path);

            // Assert
            Assert.IsEmpty(findings);
        }
    }

    /// <summary>
    /// Verifies that a heading inside a fenced block gives no anchor
    /// </summary>
    [TestMethod]
    public void ScanTakesNoAnchorFromFencedHeading()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile("doc.md", "# Doc\n\n```markdown\n## Fenced heading\n```\n\nSee [fenced](#fenced-heading).\n");

            // Act
            var findings = ScanForBrokenLinks(fixture.Path);

            // Assert
            Assert.HasCount(1, findings);
            Assert.Contains("#fenced-heading", findings[0]);
        }
    }

    /// <summary>
    /// Verifies that the scan skips the runs' working docs, the squad's dated notes, and build output, and still checks a
    /// file beside them
    /// </summary>
    [TestMethod]
    public void ScanSkipsTemporaryFoldersAndBuildOutput()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile("sdd/work/run/01-test-implementer.md", "[x](missing.md)\n");
            fixture.WriteFile($"{NotesFolder}2026-01-01-run.md", "[x](missing.md)\n");
            fixture.WriteFile("src/Sample/bin/Sample.md", "[x](missing.md)\n");
            fixture.WriteFile("src/Sample/obj/Sample.md", "[x](missing.md)\n");
            fixture.WriteFile("sdd/workflow.md", "[x](missing.md)\n");

            // Act
            var findings = ScanForBrokenLinks(fixture.Path);

            // Assert
            Assert.HasCount(1, findings);
            Assert.StartsWith("sdd/workflow.md:1:", findings[0]);
        }
    }

    /// <summary>
    /// Verifies that the scan checks the notes folder's permanent README, and reports a broken link in it, while it
    /// still skips a dated note beside it
    /// </summary>
    [TestMethod]
    public void ScanChecksNotesReadmeButSkipsDatedNotes()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile("squad/README.md", "# The squad\n");
            fixture.WriteFile(NotesReadme, "# Notes\n\nSee [escalations](../README.md#escalations).\n");
            fixture.WriteFile($"{NotesFolder}2026-01-01-run.md", "See [escalations](../README.md#escalations).\n");

            // Act
            var findings = ScanForBrokenLinks(fixture.Path);

            // Assert
            Assert.HasCount(1, findings);
            Assert.AreEqual($"{NotesReadme}:3: ../README.md#escalations", findings[0]);
        }
    }

    /// <summary>
    /// Verifies that the scan accepts the notes folder's permanent README when its links resolve
    /// </summary>
    [TestMethod]
    public void ScanAcceptsNotesReadmeWithResolvingLinks()
    {
        // Arrange
        using (var fixture = new FixtureDirectory())
        {
            fixture.WriteFile("squad/maintainer.md", "# Maintainer\n\n## Escalations\n");
            fixture.WriteFile(NotesReadme, "# Notes\n\nSee [escalations](../maintainer.md#escalations).\n");

            // Act
            var findings = ScanForBrokenLinks(fixture.Path);

            // Assert
            Assert.IsEmpty(findings);
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Scans every Markdown file below <paramref name="root"/>, outside the temporary folders and build output, for
    /// relative links that do not resolve
    /// </summary>
    /// <param name="root">Directory to scan</param>
    /// <returns>One <c>path:line: target</c> entry per broken link, with the path relative to <paramref name="root"/></returns>
    private static List<string> ScanForBrokenLinks(string root)
    {
        var findings = new List<string>();
        var anchorCache = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);

        foreach (var filePath in EnumerateMarkdownFiles(root))
        {
            var relativePath = Path.GetRelativePath(root, filePath).Replace('\\', '/');

            if (relativePath.StartsWith(RunWorkFolder, StringComparison.Ordinal)
                || (relativePath.StartsWith(NotesFolder, StringComparison.Ordinal)
                    && string.Equals(relativePath, NotesReadme, StringComparison.Ordinal) == false))
            {
                continue;
            }

            ScanFile(filePath, relativePath, anchorCache, findings);
        }

        return findings;
    }

    /// <summary>
    /// Scans one Markdown file for relative links that do not resolve, outside its fenced blocks and code spans
    /// </summary>
    /// <param name="filePath">Full path of the file</param>
    /// <param name="relativePath">Path of the file as it is reported</param>
    /// <param name="anchorCache">Anchors already read, by full file path</param>
    /// <param name="findings">Receives one <c>path:line: target</c> entry per broken link</param>
    private static void ScanFile(string filePath, string relativePath, Dictionary<string, HashSet<string>> anchorCache, List<string> findings)
    {
        var lines = File.ReadAllLines(filePath);
        var inFence = false;

        for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            if (IsFence(lines[lineIndex]))
            {
                inFence = inFence == false;

                continue;
            }

            if (inFence)
            {
                continue;
            }

            var text = _codeSpanPattern.Replace(lines[lineIndex], string.Empty);

            foreach (Match match in _linkPattern.Matches(text))
            {
                var target = match.Groups["target"].Value;

                if (_schemePattern.IsMatch(target) == false
                    && Resolves(filePath, target, anchorCache) == false)
                {
                    findings.Add($"{relativePath}:{lineIndex + 1}: {target}");
                }
            }
        }
    }

    /// <summary>
    /// Decides whether a relative link target resolves from the file that holds it
    /// </summary>
    /// <param name="filePath">Full path of the linking file</param>
    /// <param name="target">Link target, with an optional anchor</param>
    /// <param name="anchorCache">Anchors already read, by full file path</param>
    /// <returns><see langword="true"/> when the path exists and the anchor, if any, names a heading of a Markdown target</returns>
    private static bool Resolves(string filePath, string target, Dictionary<string, HashSet<string>> anchorCache)
    {
        var anchorStart = target.IndexOf('#', StringComparison.Ordinal);
        var path = anchorStart >= 0 ? target[..anchorStart] : target;
        var anchor = anchorStart >= 0 ? target[(anchorStart + 1)..] : string.Empty;
        var targetPath = path.Length == 0
                             ? filePath
                             : Path.GetFullPath(Path.Combine(Path.GetDirectoryName(filePath), Uri.UnescapeDataString(path).Replace('/', Path.DirectorySeparatorChar)));

        if (File.Exists(targetPath) == false
            && Directory.Exists(targetPath) == false)
        {
            return false;
        }

        if (anchor.Length == 0
            || string.Equals(Path.GetExtension(targetPath), ".md", StringComparison.OrdinalIgnoreCase) == false)
        {
            return true;
        }

        if (anchorCache.TryGetValue(targetPath, out var anchors) == false)
        {
            anchors = ReadAnchors(targetPath);
            anchorCache[targetPath] = anchors;
        }

        return anchors.Contains(anchor);
    }

    /// <summary>
    /// Reads the anchors GitHub derives from the headings of a Markdown file outside its fenced blocks; a repeated
    /// heading gets the suffix <c>-1</c>, <c>-2</c>, and so on
    /// </summary>
    /// <param name="path">Markdown file</param>
    /// <returns>The anchors of the file</returns>
    private static HashSet<string> ReadAnchors(string path)
    {
        var anchors = new HashSet<string>(StringComparer.Ordinal);
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var inFence = false;

        foreach (var line in File.ReadLines(path))
        {
            if (IsFence(line))
            {
                inFence = inFence == false;

                continue;
            }

            var match = inFence ? Match.Empty : _headingPattern.Match(line);

            if (match.Success == false)
            {
                continue;
            }

            var anchor = _anchorDroppedCharacterPattern.Replace(match.Groups["text"].Value.ToLowerInvariant(), string.Empty)
                                                       .Replace(' ', '-');

            counts.TryGetValue(anchor, out var count);
            counts[anchor] = count + 1;
            anchors.Add(count == 0 ? anchor : $"{anchor}-{count}");
        }

        return anchors;
    }

    /// <summary>
    /// Decides whether a line opens or closes a fenced block
    /// </summary>
    /// <param name="line">Line of a Markdown file</param>
    /// <returns><see langword="true"/> when the line starts with a backtick or tilde fence</returns>
    private static bool IsFence(string line)
    {
        var trimmed = line.TrimStart();

        return trimmed.StartsWith("```", StringComparison.Ordinal)
               || trimmed.StartsWith("~~~", StringComparison.Ordinal);
    }

    /// <summary>
    /// Enumerates the Markdown files below <paramref name="directory"/>, skipping version control and build output
    /// </summary>
    /// <param name="directory">Directory to enumerate</param>
    /// <returns>The full paths of the files to scan</returns>
    private static IEnumerable<string> EnumerateMarkdownFiles(string directory)
    {
        foreach (var filePath in Directory.EnumerateFiles(directory)
                                          .Where(path => string.Equals(Path.GetExtension(path), ".md", StringComparison.OrdinalIgnoreCase)))
        {
            yield return filePath;
        }

        foreach (var subdirectory in Directory.EnumerateDirectories(directory))
        {
            var directoryName = Path.GetFileName(subdirectory);

            if (string.Equals(directoryName, VersionControlDirectory, StringComparison.OrdinalIgnoreCase)
                || BuildOutputDirectories.IsBuildOutputDirectoryName(directoryName))
            {
                continue;
            }

            foreach (var filePath in EnumerateMarkdownFiles(subdirectory))
            {
                yield return filePath;
            }
        }
    }

    #endregion // Methods
}