namespace Reihitsu.Core.Enumerations;

/// <summary>
/// Accessibility groups used for ordering comparisons
/// </summary>
public enum OrderingAccessibilityGroup
{
    /// <summary>
    /// No accessibility modifier, or a declaration that is in no accessibility group
    /// </summary>
    None,

    /// <summary>
    /// Explicit interface implementations, which form a group of their own
    /// </summary>
    ExplicitInterfaceImplementation,

    /// <summary>
    /// File-local accessibility
    /// </summary>
    File,

    /// <summary>
    /// Public accessibility
    /// </summary>
    Public,

    /// <summary>
    /// Internal accessibility
    /// </summary>
    Internal,

    /// <summary>
    /// Protected internal accessibility
    /// </summary>
    ProtectedInternal,

    /// <summary>
    /// Protected accessibility
    /// </summary>
    Protected,

    /// <summary>
    /// Private protected accessibility
    /// </summary>
    PrivateProtected,

    /// <summary>
    /// Private accessibility
    /// </summary>
    Private
}