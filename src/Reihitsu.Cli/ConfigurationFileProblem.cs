namespace Reihitsu.Cli;

/// <summary>
/// A problem of a configuration file that stops the run (CLI-027, CLI-029)
/// </summary>
/// <param name="FilePath">The full path of the configuration file</param>
/// <param name="Description">The description of the problem, with its closing period</param>
internal readonly record struct ConfigurationFileProblem(string FilePath, string Description)
{
    #region Properties

    /// <summary>
    /// The line that reports the problem on standard error
    /// </summary>
    internal string ErrorLine => $"Error: {FilePath}: {Description}";

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Creates the problem of a file that cannot be read
    /// </summary>
    /// <param name="filePath">The full path of the configuration file</param>
    /// <param name="exception">The failure of the read</param>
    /// <returns>The problem</returns>
    internal static ConfigurationFileProblem CreateUnreadable(string filePath, Exception exception)
    {
        return new ConfigurationFileProblem(filePath, $"the file could not be read ({exception.Message}).");
    }

    #endregion // Methods
}