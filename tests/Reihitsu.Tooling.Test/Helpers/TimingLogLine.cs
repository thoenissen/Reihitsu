using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// One line of the timing log that <c>scripts/test.sh</c> and <c>scripts/build.sh</c> append: tab-separated
/// <c>key=value</c> fields in a fixed order
/// </summary>
internal sealed class TimingLogLine
{
    #region Fields

    /// <summary>
    /// The keys of every line, in the order they appear
    /// </summary>
    internal static readonly string[] Keys = [
                                                 "start",
                                                 "seconds",
                                                 "script",
                                                 "project",
                                                 "configuration",
                                                 "scope",
                                                 "result",
                                                 "passed",
                                                 "failed",
                                                 "skipped",
                                                 "role"
                                             ];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="TimingLogLine"/> class
    /// </summary>
    /// <param name="fieldKeys">The keys of the line, in order</param>
    /// <param name="values">The value of every key</param>
    private TimingLogLine(string[] fieldKeys, Dictionary<string, string> values)
    {
        FieldKeys = fieldKeys;
        Values = values;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// The keys of the line, in the order they appear
    /// </summary>
    internal string[] FieldKeys { get; }

    /// <summary>
    /// The value of every key
    /// </summary>
    internal Dictionary<string, string> Values { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Reads every line of the timing log at a path, which must exist
    /// </summary>
    /// <param name="path">Path of the log file</param>
    /// <param name="cancellationToken">Token that cancels reading</param>
    /// <returns>The parsed lines</returns>
    internal static async Task<TimingLogLine[]> ReadAllAsync(string path, CancellationToken cancellationToken)
    {
        Assert.IsTrue(File.Exists(path), $"No timing log was written to '{path}'.");

        return ParseAll(await File.ReadAllTextAsync(path, cancellationToken));
    }

    /// <summary>
    /// Reads every line of a timing log
    /// </summary>
    /// <param name="content">Content of the log file</param>
    /// <returns>The parsed lines</returns>
    internal static TimingLogLine[] ParseAll(string content)
    {
        Assert.EndsWith("\n", content, "Every timing line ends with a line feed.");

        return content.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                      .Select(Parse)
                      .ToArray();
    }

    /// <summary>
    /// Parses one line
    /// </summary>
    /// <param name="line">Line without its line feed</param>
    /// <returns>The parsed line</returns>
    internal static TimingLogLine Parse(string line)
    {
        var keys = new List<string>();
        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var field in line.Split('\t'))
        {
            var separator = field.IndexOf('=', StringComparison.Ordinal);

            Assert.IsGreaterThan(0, separator, $"The field '{field}' of the line '{line}' is not key=value.");

            var key = field[..separator];

            keys.Add(key);
            values[key] = field[(separator + 1)..];
        }

        return new TimingLogLine(keys.ToArray(), values);
    }

    /// <summary>
    /// Asserts the fields every line carries: the fixed keys in order, a UTC start time inside the window the script ran
    /// in, and a whole number of seconds that the window can hold
    /// </summary>
    /// <param name="before">UTC time just before the script started</param>
    /// <param name="after">UTC time just after the script ended</param>
    internal void AssertTiming(DateTimeOffset before, DateTimeOffset after)
    {
        Assert.AreSequenceEqual(Keys, FieldKeys, $"The keys of the line are not the fixed ones: {string.Join(", ", FieldKeys)}");

        Assert.IsTrue(DateTimeOffset.TryParseExact(Values["start"],
                                                   "yyyy-MM-dd'T'HH:mm:ss'Z'",
                                                   CultureInfo.InvariantCulture,
                                                   DateTimeStyles.AssumeUniversal,
                                                   out var start),
                      $"The start '{Values["start"]}' is not a UTC time of the form yyyy-MM-ddTHH:mm:ssZ.");

        var windowStart = before.AddTicks(-(before.Ticks % TimeSpan.TicksPerSecond));

        Assert.IsGreaterThanOrEqualTo(windowStart, start, "The start lies before the script ran.");
        Assert.IsLessThanOrEqualTo(after, start, "The start lies after the script ended.");

        Assert.IsTrue(int.TryParse(Values["seconds"], NumberStyles.None, CultureInfo.InvariantCulture, out var seconds),
                      $"The duration '{Values["seconds"]}' is not a whole number of seconds.");
        Assert.IsLessThanOrEqualTo((int)Math.Ceiling((after - before).TotalSeconds) + 1, seconds, "The duration is longer than the script ran.");
    }

    #endregion // Methods
}