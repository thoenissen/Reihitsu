using System.Globalization;
using System.IO;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// One event the stand-in <c>dotnet</c> of <see cref="TestLaneFixture"/> recorded: the start or the end of the build or the
/// test run of one project
/// </summary>
/// <param name="Kind">One of the constants of this type</param>
/// <param name="Project">File name of the project without its extension</param>
/// <param name="Time">Time of the event in whole seconds since the epoch, as the timing log measures it</param>
internal sealed record TestRunEvent(string Kind, string Project, long Time)
{
    #region Constants

    /// <summary>
    /// Kind of the start of a build
    /// </summary>
    internal const string BuildStart = "build-start";

    /// <summary>
    /// Kind of the end of a build
    /// </summary>
    internal const string BuildEnd = "build-end";

    /// <summary>
    /// Kind of the start of a test run
    /// </summary>
    internal const string TestStart = "test-start";

    /// <summary>
    /// Kind of the end of a test run
    /// </summary>
    internal const string TestEnd = "test-end";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Reads every complete event of a file, in the order they happened
    /// </summary>
    /// <param name="path">Path of the file, which does not exist before the first event</param>
    /// <returns>The events</returns>
    internal static TestRunEvent[] ReadAll(string path)
    {
        if (File.Exists(path) == false)
        {
            return [];
        }

        var content = File.ReadAllText(path);

        return content[..(content.LastIndexOf('\n') + 1)].Split('\n', StringSplitOptions.RemoveEmptyEntries)
                                                         .Select(line => line.Split(' '))
                                                         .Select(fields => new TestRunEvent(fields[0],
                                                                                            fields[1],
                                                                                            long.Parse(fields[2], CultureInfo.InvariantCulture)))
                                                         .ToArray();
    }

    #endregion // Methods
}