namespace Reihitsu.Analyzer.CodeFixes.Core;

/// <summary>
/// The maximum line length every code fix passes the formatter (SHARED-FIX-014)
/// </summary>
internal static class CodeFixLineLength
{
    #region Constants

    /// <summary>
    /// The largest maximum line length the formatting entry points accept. A code fix passes it whatever the configuration file
    /// of its project holds, so a fix never adds a line break because a line is long (SHARED-FIX-014, FMT-PIPE-040)
    /// </summary>
    public const int NoLimit = int.MaxValue;

    #endregion // Constants
}