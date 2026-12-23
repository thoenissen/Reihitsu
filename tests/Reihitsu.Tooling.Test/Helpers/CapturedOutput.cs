namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// Reads the captured output of a command or a script
/// </summary>
internal static class CapturedOutput
{
    #region Methods

    /// <summary>
    /// Splits captured output into its lines, whichever line terminator the writer used
    /// </summary>
    /// <param name="text">The captured output</param>
    /// <returns>The lines</returns>
    internal static string[] SplitLines(string text)
    {
        return text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
    }

    /// <summary>
    /// Returns the captured output from the first fixture header (<c>== … ==</c>) on, the summary line included, without
    /// whatever a script printed before it
    /// </summary>
    /// <param name="output">The captured output</param>
    /// <returns>The remaining lines, joined with a line feed</returns>
    internal static string FromFirstHeader(string output)
    {
        return string.Join("\n", SplitLines(output).SkipWhile(line => line.StartsWith("== ", StringComparison.Ordinal) == false));
    }

    #endregion // Methods
}