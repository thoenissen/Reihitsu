using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the duration <c>scripts/usage.sh</c> reports for every spawn: the time from its first to its last message,
/// over every model tier, as <c>duration_seconds</c> in <c>--json</c> and as a <c>Duration</c> column in the Markdown table
/// </summary>
[TestClass]
public sealed class UsageScriptDurationTests
{
    #region Constants

    /// <summary>
    /// The script under test
    /// </summary>
    private const string Script = "usage.sh";

    /// <summary>
    /// The session identifier of the fixture
    /// </summary>
    private const string Session = "fixture-session";

    /// <summary>
    /// The lead's transcript: a prompt, then responses whose first and last are 26 hours, 15 minutes, and 42 seconds apart
    /// </summary>
    private const string LeadTranscript = "{\"type\":\"user\",\"promptId\":\"p0\",\"timestamp\":\"2026-12-16T09:00:00.000Z\",\"message\":{\"role\":\"user\",\"content\":\"go\"}}\n"
                                          + "{\"type\":\"assistant\",\"timestamp\":\"2026-12-16T09:00:00.250Z\",\"message\":{\"id\":\"lead-1\",\"model\":\"claude-opus-fixture\",\"usage\":{\"input_tokens\":10,\"output_tokens\":5}}}\n"
                                          + "{\"type\":\"assistant\",\"timestamp\":\"2026-12-16T15:00:00.000Z\",\"message\":{\"id\":\"lead-2\",\"model\":\"claude-opus-fixture\",\"usage\":{\"input_tokens\":10,\"output_tokens\":5}}}\n"
                                          + "{\"type\":\"assistant\",\"timestamp\":\"2026-12-17T11:15:42.250Z\",\"message\":{\"id\":\"lead-3\",\"model\":\"claude-opus-fixture\",\"usage\":{\"input_tokens\":10,\"output_tokens\":5}}}\n";

    /// <summary>
    /// An implementer's transcript over two model tiers: its first response (large tier) and its last (large tier) are
    /// one hour, two minutes, and five seconds apart, with a medium-tier response between them
    /// </summary>
    private const string ImplementerTranscript = "{\"type\":\"user\",\"promptId\":\"p1\",\"timestamp\":\"2026-12-16T10:01:00.000Z\",\"message\":{\"role\":\"user\",\"content\":\"implement\"}}\n"
                                                 + "{\"type\":\"assistant\",\"timestamp\":\"2026-12-16T10:01:00.500Z\",\"message\":{\"id\":\"impl-1\",\"model\":\"claude-opus-fixture\",\"usage\":{\"input_tokens\":10,\"output_tokens\":5}}}\n"
                                                 + "{\"type\":\"assistant\",\"timestamp\":\"2026-12-16T10:30:00.000Z\",\"message\":{\"id\":\"impl-2\",\"model\":\"claude-sonnet-fixture\",\"usage\":{\"input_tokens\":10,\"output_tokens\":5}}}\n"
                                                 + "{\"type\":\"assistant\",\"timestamp\":\"2026-12-16T11:03:05.500Z\",\"message\":{\"id\":\"impl-3\",\"model\":\"claude-opus-fixture\",\"usage\":{\"input_tokens\":10,\"output_tokens\":5}}}\n";

    /// <summary>
    /// A validator's transcript whose last medium-tier response comes after every large-tier response: the two tiers are
    /// 20 minutes apart, each tier on its own spans nothing
    /// </summary>
    private const string ValidatorTranscript = "{\"type\":\"user\",\"promptId\":\"p2\",\"timestamp\":\"2026-12-16T12:00:00.000Z\",\"message\":{\"role\":\"user\",\"content\":\"validate\"}}\n"
                                               + "{\"type\":\"assistant\",\"timestamp\":\"2026-12-16T12:00:01.000Z\",\"message\":{\"id\":\"val-1\",\"model\":\"claude-opus-fixture\",\"usage\":{\"input_tokens\":10,\"output_tokens\":5}}}\n"
                                               + "{\"type\":\"assistant\",\"timestamp\":\"2026-12-16T12:20:01.000Z\",\"message\":{\"id\":\"val-2\",\"model\":\"claude-sonnet-fixture\",\"usage\":{\"input_tokens\":10,\"output_tokens\":5}}}\n";

    /// <summary>
    /// A cleaner's transcript with a single response
    /// </summary>
    private const string CleanerTranscript = "{\"type\":\"user\",\"promptId\":\"p3\",\"timestamp\":\"2026-12-16T13:00:00.000Z\",\"message\":{\"role\":\"user\",\"content\":\"clean\"}}\n"
                                             + "{\"type\":\"assistant\",\"timestamp\":\"2026-12-16T13:00:02.000Z\",\"message\":{\"id\":\"clean-1\",\"model\":\"claude-opus-fixture\",\"usage\":{\"input_tokens\":10,\"output_tokens\":5}}}\n";

    /// <summary>
    /// A skeptic's transcript without any response
    /// </summary>
    private const string SkepticTranscript = "{\"type\":\"user\",\"promptId\":\"p4\",\"timestamp\":\"2026-12-16T14:00:00.000Z\",\"message\":{\"role\":\"user\",\"content\":\"challenge\"}}\n";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that the JSON report gives every spawn the whole seconds from its first to its last message, over every
    /// model tier, and no duration to a spawn without a response
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task JsonReportsTheDurationOfEverySpawn()
    {
        // Arrange
        var bash = RequireBashAndJq();

        using (var fixture = new TemporaryDirectoryFixture())
        {
            WriteTranscripts(fixture);

            // Act
            var (exitCode, output, error) = await RunUsageAsync(bash, fixture, ["--json"]);

            // Assert
            Assert.AreEqual(0, exitCode, error);

            using (var report = JsonDocument.Parse(output))
            {
                var spawns = report.RootElement.GetProperty("spawns").EnumerateArray().ToArray();

                Assert.AreEqual(94542, DurationOf(spawns, "lead (main session)").GetInt64());
                Assert.AreEqual(3725, DurationOf(spawns, "implementer").GetInt64());
                Assert.AreEqual(1200, DurationOf(spawns, "validator").GetInt64());
                Assert.AreEqual(0, DurationOf(spawns, "cleaner").GetInt64());
                Assert.AreEqual(JsonValueKind.Null, DurationOf(spawns, "skeptic").ValueKind);
            }
        }
    }

    /// <summary>
    /// Verifies that the Markdown table has a <c>Duration</c> column that shows every spawn's duration as hours, minutes,
    /// and seconds, repeated on each model-tier row of the spawn, with hours beyond a day not wrapped
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task MarkdownShowsTheDurationOfEverySpawnOnEachTierRow()
    {
        // Arrange
        var bash = RequireBashAndJq();

        using (var fixture = new TemporaryDirectoryFixture())
        {
            WriteTranscripts(fixture);

            // Act
            var (exitCode, output, error) = await RunUsageAsync(bash, fixture, []);

            // Assert
            Assert.AreEqual(0, exitCode, error);

            var lines = output.Split('\n');
            var header = lines.Single(line => line.StartsWith("| Agent |", StringComparison.Ordinal));
            var columns = Cells(header);
            var agentColumn = Array.IndexOf(columns, "Agent");
            var tierColumn = Array.IndexOf(columns, "Tier");
            var durationColumn = Array.IndexOf(columns, "Duration");

            Assert.IsGreaterThanOrEqualTo(0, durationColumn, $"The spawn table has no Duration column: {header}");

            var headerIndex = Array.IndexOf(lines, header);
            var rows = lines.Skip(headerIndex + 2)
                            .TakeWhile(line => line.StartsWith('|'))
                            .Select(Cells)
                            .Select(cells => (Agent: cells[agentColumn], Tier: cells[tierColumn], Duration: cells[durationColumn]))
                            .ToArray();

            Assert.AreSequenceEqual(new[]
                                    {
                                        ("lead (main session)", "large", "26:15:42"),
                                        ("implementer", "large", "1:02:05"),
                                        ("implementer", "medium", "1:02:05"),
                                        ("validator", "large", "0:20:00"),
                                        ("validator", "medium", "0:20:00"),
                                        ("cleaner", "large", "0:00:00")
                                    },
                                    rows,
                                    SequenceOrder.InAnyOrder);
        }
    }

    /// <summary>
    /// Writes the lead's transcript and the subagent transcripts with their metadata
    /// </summary>
    /// <param name="fixture">Directory that stands for the project's transcript directory</param>
    private static void WriteTranscripts(TemporaryDirectoryFixture fixture)
    {
        fixture.CreateFile($"{Session}.jsonl", LeadTranscript);

        WriteSubagent(fixture, "a1", "implementer", ImplementerTranscript);
        WriteSubagent(fixture, "a2", "validator", ValidatorTranscript);
        WriteSubagent(fixture, "a3", "cleaner", CleanerTranscript);
        WriteSubagent(fixture, "a4", "skeptic", SkepticTranscript);
    }

    /// <summary>
    /// Writes one subagent transcript and its metadata
    /// </summary>
    /// <param name="fixture">Directory that stands for the project's transcript directory</param>
    /// <param name="agentId">Agent identifier</param>
    /// <param name="agentType">Agent type the metadata names</param>
    /// <param name="transcript">Transcript lines</param>
    private static void WriteSubagent(TemporaryDirectoryFixture fixture, string agentId, string agentType, string transcript)
    {
        fixture.CreateFile(Path.Combine(Session, "subagents", $"agent-{agentId}.jsonl"), transcript);
        fixture.CreateFile(Path.Combine(Session, "subagents", $"agent-{agentId}.meta.json"), $"{{\"agentType\":\"{agentType}\",\"description\":\"{agentType} spawn\"}}");
    }

    /// <summary>
    /// Gets the <c>duration_seconds</c> of the one spawn of an agent type
    /// </summary>
    /// <param name="spawns">Spawns of the report</param>
    /// <param name="agent">Agent type</param>
    /// <returns>The duration element</returns>
    private static JsonElement DurationOf(JsonElement[] spawns, string agent)
    {
        var spawn = spawns.Single(element => element.GetProperty("agent").GetString() == agent);

        Assert.IsTrue(spawn.TryGetProperty("duration_seconds", out var duration), $"The spawn of '{agent}' has no duration_seconds.");

        return duration;
    }

    /// <summary>
    /// Splits a Markdown table row into its trimmed cells
    /// </summary>
    /// <param name="row">Table row</param>
    /// <returns>The cells without the outer pipes</returns>
    private static string[] Cells(string row)
    {
        return row.Trim()
                  .Trim('|')
                  .Split('|')
                  .Select(cell => cell.Trim())
                  .ToArray();
    }

    /// <summary>
    /// Returns the Bash executable, or ends the test as inconclusive where Bash or jq is not available
    /// </summary>
    /// <returns>The full path of Bash</returns>
    private static string RequireBashAndJq()
    {
        var bash = RepositoryScriptRunner.RequireBash();

        if (RepositoryScriptRunner.FindExecutable("jq") == null)
        {
            Assert.Inconclusive("jq is not available in this environment.");
        }

        return bash;
    }

    /// <summary>
    /// Runs <c>usage.sh</c> on the fixture's session
    /// </summary>
    /// <param name="bash">Full path of Bash</param>
    /// <param name="fixture">Directory that stands for the project's transcript directory</param>
    /// <param name="arguments">Further arguments</param>
    /// <returns>The exit code and the captured output and error text</returns>
    private Task<(int ExitCode, string Output, string Error)> RunUsageAsync(string bash, TemporaryDirectoryFixture fixture, string[] arguments)
    {
        string[] allArguments = ["--projects-dir", fixture.Path, "--session", Session, .. arguments];

        return RepositoryScriptRunner.RunAsync(bash, Script, allArguments, fixture.Path, new Dictionary<string, string>(), TestContext.CancellationToken);
    }

    #endregion // Methods
}