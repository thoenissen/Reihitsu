namespace Reihitsu.Core.Enumerations;

/// <summary>
/// Placement policy for target attribute rules
/// </summary>
public enum TargetAttributePlacementMode
{
    /// <summary>
    /// Attribute list must stand on its own line: apart from the following token and, for a list of the
    /// compilation unit, from the using directive or extern alias directive in front of it
    /// </summary>
    SeparateLine,

    /// <summary>
    /// Attribute list and following token must be on the same line
    /// </summary>
    SingleLine
}