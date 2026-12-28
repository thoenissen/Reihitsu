using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.Data;

/// <summary>
/// Resolves configured copyright header templates and states whether a resolved header is a comment header and where in a file
/// it stands
/// </summary>
internal static class CopyrightHeaderTemplateResolver
{
    #region Fields

    /// <summary>
    /// Pattern of a placeholder that is reported when it has no setting: its name starts with an ASCII letter or <c>_</c>
    /// and holds only ASCII letters, ASCII digits, and <c>_</c> (RH0001-006). This pattern
    /// carries no nested quantifier and cannot backtrack pathologically, and it only ever matches a
    /// repository-configured header template, so it uses
    /// <see cref="Regex.InfiniteMatchTimeout"/> rather than a wall-clock budget: a timeout is wall-clock rather than
    /// CPU time, so it would surface as AD0001 and silently disable the analyzer for the whole compilation
    /// </summary>
    private static readonly Regex _placeholderPattern = new(@"\{(?<name>[A-Za-z_][A-Za-z0-9_]*)\}",
                                                            RegexOptions.CultureInvariant | RegexOptions.Compiled,
                                                            Regex.InfiniteMatchTimeout);

    /// <summary>
    /// Pattern of a placeholder that can be filled in: its name is any text without a brace, so the inner braces of
    /// <c>{{a}}</c> are the placeholder (RH8402-010). It cannot backtrack pathologically either and matches repository-configured
    /// text only, so it has no timeout for the same reason
    /// </summary>
    private static readonly Regex _fillablePlaceholderPattern = new(@"\{(?<name>[^{}]*)\}",
                                                                    RegexOptions.CultureInvariant | RegexOptions.Compiled,
                                                                    Regex.InfiniteMatchTimeout);

    /// <summary>
    /// Parse options that read documentation comments as ordinary comments, so malformed XML in one is no error
    /// </summary>
    private static readonly CSharpParseOptions _headerParseOptions = new(documentationMode: DocumentationMode.None);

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
    /// Resolves the configured template for a given file, the placeholders inside the settings' values included (RH8402-010). The
    /// whitespace at the end of the header's lines is removed behind the placeholders, because a setting's value can end a line
    /// with it (RH8402-002)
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

        var fileName = Path.GetFileName(filePath) ?? string.Empty;

        return LineEndingUtilities.TrimLineEnds(FillInPlaceholders(configuration.CopyrightText, configuration.Placeholders, fileName, []));
    }

    /// <summary>
    /// Resolves the configured template without a file, for the check of the configuration: <c>{fileName}</c> and every
    /// placeholder without a setting stay as written (RH0001-006)
    /// </summary>
    /// <param name="configuration">Copyright configuration</param>
    /// <returns>Resolved header text</returns>
    public static string ResolveHeader(ConfigurationCategoryCopyright configuration)
    {
        return ResolveHeader(configuration, $"{{{ConfigurationCategoryCopyright.FileNamePlaceholderName}}}");
    }

    /// <summary>
    /// Determines whether a resolved header is a comment header, for the check of the configuration and the code fix that writes
    /// the header. Without the white space and line breaks at its start and end, either every line, split at every line terminator
    /// C# knows, starts with <c>//</c>, or the text starts with <c>/*</c>, ends with <c>*/</c>, and holds nothing but comments,
    /// white space, and line breaks as C# reads it (RH0001-006)
    /// </summary>
    /// <param name="header">Resolved header text</param>
    /// <returns><see langword="true"/> when the header is a comment header; otherwise, <see langword="false"/></returns>
    public static bool IsCommentHeader(string header)
    {
        var trimmedHeader = header.Trim();

        // A line that starts with // is a comment to its end, so a header of such lines holds nothing else
        if (trimmedHeader.StartsWith("//", StringComparison.Ordinal))
        {
            return LineEndingUtilities.SplitLines(trimmedHeader)
                                      .TrueForAll(static line => line.StartsWith("//", StringComparison.Ordinal));
        }

        return trimmedHeader.StartsWith("/*", StringComparison.Ordinal)
               && trimmedHeader.EndsWith("*/", StringComparison.Ordinal)
               && HoldsOnlyComments(trimmedHeader);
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

    /// <summary>
    /// Fills in the placeholders written out in a text. A setting's value is filled in on its own before it is inserted, and the
    /// result is not searched again, so the order of the settings does not matter and neither text that only then looks like a
    /// placeholder nor the file's name is filled in. A placeholder without a setting, or inside the value of its own setting,
    /// stays as written (RH8402-010)
    /// </summary>
    /// <param name="text">Text of the template or of a setting's value</param>
    /// <param name="settings">Values of the settings by name</param>
    /// <param name="fileName">Name of the file</param>
    /// <param name="openSettings">Names of the settings whose values the text stands in</param>
    /// <returns>Text with its placeholders filled in</returns>
    private static string FillInPlaceholders(string text, Dictionary<string, string> settings, string fileName, HashSet<string> openSettings)
    {
        return _fillablePlaceholderPattern.Replace(text,
                                                   match =>
                                                   {
                                                       var name = match.Groups["name"].Value;

                                                       if (name == ConfigurationCategoryCopyright.FileNamePlaceholderName)
                                                       {
                                                           return fileName;
                                                       }

                                                       if (settings.TryGetValue(name, out var value) == false
                                                           || openSettings.Add(name) == false)
                                                       {
                                                           return match.Value;
                                                       }

                                                       var filledInValue = FillInPlaceholders(value, settings, fileName, openSettings);

                                                       openSettings.Remove(name);

                                                       return filledInValue;
                                                   });
    }

    /// <summary>
    /// Determines whether C# reads a text as comments, white space, and line breaks, and nothing else. A comment that is never
    /// closed is a parse error, so it does not count as a comment
    /// </summary>
    /// <param name="text">Text</param>
    /// <returns><see langword="true"/> when the text holds nothing else; otherwise, <see langword="false"/></returns>
    private static bool HoldsOnlyComments(string text)
    {
        var root = CSharpSyntaxTree.ParseText(text, _headerParseOptions).GetRoot();
        var firstToken = root.GetFirstToken(includeZeroWidth: true);

        return root.ContainsDiagnostics == false
               && firstToken.IsKind(SyntaxKind.EndOfFileToken)
               && firstToken.LeadingTrivia.All(static trivia => trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
                                                                || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
                                                                || trivia.IsKind(SyntaxKind.WhitespaceTrivia)
                                                                || trivia.IsKind(SyntaxKind.EndOfLineTrivia));
    }

    #endregion // Methods
}