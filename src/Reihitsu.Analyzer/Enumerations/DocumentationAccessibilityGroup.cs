namespace Reihitsu.Analyzer.Enumerations;

/// <summary>
/// Groups declarations by the accessibility split used by the documentation analyzers
/// </summary>
public enum DocumentationAccessibilityGroup
{
    #region Values

    /// <summary>
    /// Match declarations regardless of accessibility
    /// </summary>
    Any,

    /// <summary>
    /// Match declarations that do not belong to the <see cref="Private"/> group
    /// </summary>
    NonPrivate,

    /// <summary>
    /// Match static constructors and declarations whose accessibility, declared or by default, is purely <c>private</c>
    /// </summary>
    Private

    #endregion // Values
}