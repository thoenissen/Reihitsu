using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.Indentation.Utilities;

/// <summary>
/// Decides which lines of a multi-line raw string literal (<see cref="RawStringLiteralUtilities.IsMultiLineRawStringLiteral"/>)
/// the move of the literal's lines writes. <see cref="MovesLine"/> is the one statement of that decision, which the
/// indentation phase and the code fix that aligns a raw string literal both follow: every empty line stays empty, and a
/// line that starts inside nested text (<see cref="RawStringLiteralUtilities.StartsInsideNestedText"/>) stays as written
/// </summary>
internal static class RawStringLineUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether moving the lines of a multi-line raw string literal writes the given line, a line after the
    /// literal's opening line. An empty line is not written, so it stays empty and no whitespace is left at its end; a
    /// line that starts inside nested text (<see cref="RawStringLiteralUtilities.StartsInsideNestedText"/>) is not
    /// written, so the nested literal's value and the comment's text stay as they are
    /// </summary>
    /// <param name="root">The syntax root</param>
    /// <param name="line">The line, from the text of the root's tree</param>
    /// <returns><see langword="true"/> if the move writes the line</returns>
    public static bool MovesLine(SyntaxNode root, TextLine line)
    {
        return line.Span.Length > 0
               && RawStringLiteralUtilities.StartsInsideNestedText(root, line.Start) == false;
    }

    #endregion // Methods
}