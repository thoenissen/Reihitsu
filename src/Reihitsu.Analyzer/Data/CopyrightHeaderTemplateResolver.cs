using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.Data;

/// <summary>
/// Resolves configured copyright header templates and states where in a file the resolved header stands
/// </summary>
internal static class CopyrightHeaderTemplateResolver
{
    #region Fields

    /// <summary>
    /// Placeholder pattern. This pattern carries no nested quantifier and cannot backtrack pathologically, and it
    /// only ever matches a repository-configured header template, so it uses
    /// <see cref="Regex.InfiniteMatchTimeout"/> rather than a wall-clock budget: a timeout is wall-clock rather than
    /// CPU time, so it would surface as AD0001 and silently disable the analyzer for the whole compilation
    /// </summary>
    private static readonly Regex _placeholderPattern = new(@"\{(?<name>[A-Za-z_][A-Za-z0-9_]*)\}",
                                                            RegexOptions.CultureInvariant | RegexOptions.Compiled,
                                                            Regex.InfiniteMatchTimeout);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Gets all placeholders used in a template
    /// </summary>
    /// <param name="template">Template text</param>
    /// <returns>Placeholder names without curly braces</returns>
    public static IEnumerable<string> GetPlaceholders(string template)
    {
        if (string.IsNullOrWhiteSpace(template))
        {
            return [];
        }

        return _placeholderPattern.Matches(template)
                                  .Cast<Match>()
                                  .Select(match => match.Groups["name"].Value)
                                  .Distinct(StringComparer.Ordinal);
    }

    /// <summary>
    /// Resolves the configured template for a given file. The whitespace at the end of the header's lines is removed behind the
    /// placeholders, because a setting's value can end a line with it (RH8402-002)
    /// </summary>
    /// <param name="configuration">Copyright configuration</param>
    /// <param name="filePath">File path</param>
    /// <returns>Resolved header text</returns>
    public static string ResolveHeader(ConfigurationCategoryCopyright configuration, string filePath)
    {
        if (configuration == null
            || string.IsNullOrWhiteSpace(configuration.CopyrightText))
        {
            return string.Empty;
        }

        var resolvedHeader = configuration.CopyrightText;

        foreach (var placeholder in configuration.Placeholders)
        {
            resolvedHeader = resolvedHeader.Replace($"{{{placeholder.Key}}}", placeholder.Value ?? string.Empty);
        }

        var fileName = Path.GetFileName(filePath) ?? string.Empty;

        return LineEndingUtilities.TrimLineEnds(resolvedHeader.Replace($"{{{ConfigurationCategoryCopyright.FileNamePlaceholderName}}}", fileName));
    }

    /// <summary>
    /// Gets the position in a file at which the header stands, for the analyzer that compares it and the code fix that writes it:
    /// the start of the line behind a <c>#!</c> line that starts the file, because the compiler accepts nothing in front of
    /// <c>#!</c>, and the start of any other file. When the file ends on its <c>#!</c> line, the position is the end of the file.
    /// The characters decide, whether the project is a file-based program or not (RH8402-008)
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <returns>Start position of the header</returns>
    public static int GetHeaderStart(SourceText sourceText)
    {
        return sourceText.Length >= 2
               && sourceText[0] == '#'
               && sourceText[1] == '!'
                   ? sourceText.Lines[0].EndIncludingLineBreak
                   : 0;
    }

    /// <summary>
    /// Normalizes header line endings to the first line break of a source text, or to <c>\n</c> when the text has none, which
    /// is the line ending the analyzer compares the header in
    /// </summary>
    /// <param name="header">Header text</param>
    /// <param name="sourceText">Source text</param>
    /// <returns>Header with normalized line endings</returns>
    public static string NormalizeLineEndings(string header, SourceText sourceText)
    {
        if (string.IsNullOrEmpty(header))
        {
            return string.Empty;
        }

        var preferredLineEnding = "\n";

        if (sourceText?.Lines.Count > 0)
        {
            foreach (var line in sourceText.Lines)
            {
                var lineBreakLength = line.SpanIncludingLineBreak.Length - line.Span.Length;

                if (lineBreakLength > 0)
                {
                    preferredLineEnding = sourceText.GetSubText(new TextSpan(line.End, lineBreakLength)).ToString();

                    break;
                }
            }
        }

        return NormalizeLineEndings(header, preferredLineEnding);
    }

    /// <summary>
    /// Writes every line break of a header, whichever line terminator it is, as the given line ending
    /// </summary>
    /// <param name="header">Header text</param>
    /// <param name="lineEnding">Line ending</param>
    /// <returns>Header with normalized line endings</returns>
    public static string NormalizeLineEndings(string header, string lineEnding)
    {
        if (string.IsNullOrEmpty(header))
        {
            return string.Empty;
        }

        return LineEndingUtilities.WriteLineBreaks(header, lineEnding);
    }

    #endregion // Methods
}