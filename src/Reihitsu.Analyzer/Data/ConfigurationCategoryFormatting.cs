namespace Reihitsu.Analyzer.Data;

/// <summary>
/// Category: Formatting
/// </summary>
internal class ConfigurationCategoryFormatting
{
    #region Constants

    /// <summary>
    /// Configuration property name: maximumLineLength
    /// </summary>
    public const string MaximumLineLengthPropertyName = "maximumLineLength";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// The maximum line length (SHARED-LIMIT-003), or <see langword="null"/> when the setting is absent or not valid
    /// </summary>
    public int? MaximumLineLength { get; set; }

    #endregion // Properties
}