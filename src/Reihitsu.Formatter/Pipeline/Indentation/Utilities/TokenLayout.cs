using Microsoft.CodeAnalysis;

namespace Reihitsu.Formatter.Pipeline.Indentation.Utilities;

/// <summary>
/// Describes the desired indentation for a first-on-line token
/// </summary>
/// <param name="Column">The desired column (0-based) for the token's first character</param>
/// <param name="Source">Optional debug label identifying which contributor set this layout</param>
/// <param name="Anchor">The token the line is laid out from (FMT-INDENT-030), or <see langword="default"/> when the line is placed by its depth alone</param>
internal readonly record struct TokenLayout(int Column, string Source = null, SyntaxToken Anchor = default)
{
    #region Properties

    /// <summary>
    /// The desired column (0-based) for the token's first character
    /// </summary>
    public int Column { get; } = Column;

    /// <summary>
    /// Optional debug label identifying which contributor set this layout
    /// </summary>
    public string Source { get; } = Source;

    /// <summary>
    /// The token the line is laid out from: the line takes that token's column, or a column measured from it
    /// (FMT-INDENT-030). It is <see langword="default"/> for a line placed by its depth alone, such as by block indentation
    /// </summary>
    public SyntaxToken Anchor { get; } = Anchor;

    #endregion // Properties
}