namespace Reihitsu.Analyzer.Test.Shared;

/// <summary>
/// Uncompiled code whose directive lines the formatter and the code fixes keep as written
/// </summary>
internal static class KeptDirectiveLines
{
    #region Constants

    /// <summary>
    /// An uncompiled branch with a string that spans lines. The lines of the region stand far to the right, so a fix that moved
    /// them would not reach column 0, and the line of the <c>#pragma</c> ends with whitespace, which a fix that laid it out would remove
    /// </summary>
    internal const string InsideAString = """
                                          #if NEVER
                                              string s = @"
                                                                                                  →#region→A···
                                          ··#pragma→warning disable X···
                                                                                                  #endregion···
                                          ";
                                          #endif
                                          """;

    #endregion // Constants
}