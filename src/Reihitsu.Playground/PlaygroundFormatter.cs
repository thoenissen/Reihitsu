using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Formatter;
using Reihitsu.Formatter.Data.Enumerations;

namespace Reihitsu.Playground;

/// <summary>
/// Formats C# source text for the playground UI by parsing it in memory and delegating to <see cref="ReihitsuFormatter"/>,
/// without requiring a Workspace or file-system access
/// </summary>
public static class PlaygroundFormatter
{
    #region Methods

    /// <summary>
    /// Parses and formats the given C# source. Input that whole-document formatting leaves alone is named by the reason the
    /// formatter's <see cref="ReihitsuFormatter.GetDocumentSkipReason"/> gives (PLAY-006, PLAY-009); generated input is shown
    /// unchanged without a message, as the formatter returns it. Every reason is listed, so a reason added later throws here
    /// until the playground handles it, instead of being shown as formatted
    /// </summary>
    /// <param name="source">The C# source to format</param>
    /// <returns>The formatting result</returns>
    public static PlaygroundFormatResult Format(string source)
    {
        var syntaxTree = Parse(source);

        var reason = ReihitsuFormatter.GetDocumentSkipReason(syntaxTree);

        switch (reason)
        {
            case DocumentSkipReason.SyntaxErrors:
                {
                    return new PlaygroundFormatResult(source, false, Errors: GetSyntaxErrors(syntaxTree));
                }

            case DocumentSkipReason.HiddenCode:
                {
                    return new PlaygroundFormatResult(source, false, HoldsHiddenCode: true);
                }

            case DocumentSkipReason.None:
            case DocumentSkipReason.Generated:
                {
                    // Generated input goes through the formatter too, which returns it unchanged and reports nothing
                    var result = ReihitsuFormatter.FormatSyntaxTree(syntaxTree);

                    return result.Unsupported != null
                               ? new PlaygroundFormatResult(source, false, result.Unsupported)
                               : new PlaygroundFormatResult(result.Output.ToString(), true);
                }

            default:
                {
                    throw new UnreachableException($"The playground does not handle the document skip reason '{reason}'.");
                }
        }
    }

    /// <summary>
    /// Parses C# source with the options of PLAY-005; formatting, the error list, and the highlighting of the input and of the
    /// output all read the tree this returns
    /// </summary>
    /// <param name="source">The C# source to parse</param>
    /// <returns>The syntax tree</returns>
    internal static SyntaxTree Parse(string source)
    {
        return CSharpSyntaxTree.ParseText(source);
    }

    /// <summary>
    /// Parses C# source that differs from the text of an earlier tree of <see cref="Parse"/> by one change, reusing the parts
    /// of the earlier tree the change leaves intact; the tree is the one <see cref="Parse"/> returns for the new text, with
    /// the options of PLAY-005
    /// </summary>
    /// <param name="previous">The earlier tree</param>
    /// <param name="change">The change from the earlier tree's text to the new text</param>
    /// <returns>The syntax tree of the new text</returns>
    internal static SyntaxTree Reparse(SyntaxTree previous, TextChange change)
    {
        return previous.WithChangedText(previous.GetText().WithChanges(change));
    }

    /// <summary>
    /// Gets the syntax errors of the syntax tree by the formatter's definition (<see cref="ReihitsuFormatter.GetSyntaxErrors"/>),
    /// ordered by the start of their span; errors at one start keep the order the parser reports them in, because the sort is
    /// stable (PLAY-006)
    /// </summary>
    /// <param name="syntaxTree">The syntax tree to inspect</param>
    /// <returns>The errors; empty when the tree has none</returns>
    private static List<Diagnostic> GetSyntaxErrors(SyntaxTree syntaxTree)
    {
        return ReihitsuFormatter.GetSyntaxErrors(syntaxTree)
                                .OrderBy(diagnostic => diagnostic.Location.SourceSpan.Start)
                                .ToList();
    }

    #endregion // Methods
}