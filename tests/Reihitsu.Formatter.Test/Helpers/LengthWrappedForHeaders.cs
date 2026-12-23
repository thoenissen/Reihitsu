using System.Collections.Generic;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Formatter.Pipeline;
using Reihitsu.Formatter.Pipeline.HorizontalSpacing;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// The change the line-break phase may make to the header of a <c>for</c> statement when it runs alone on a final output
/// (FMT-PIPE-027): it joins the line breaks a header has only because of its length (FMT-BREAK-099), since a phase knows no length.
/// A line break whose joined line is within the maximum line length is not such a line break, so joining it stays a failure
/// </summary>
internal static class LengthWrappedForHeaders
{
    #region Methods

    /// <summary>
    /// Undoes the joins of such line breaks in the changed text, so that what still differs from the given text is any other change
    /// </summary>
    /// <param name="text">The final output a phase ran on</param>
    /// <param name="changedText">What the phase returned</param>
    /// <param name="parseOptions">The parse options, or <see langword="null"/> for the defaults</param>
    /// <param name="maximumLineLength">The maximum line length the output was formatted with</param>
    /// <returns>The changed text with these line breaks written again</returns>
    public static string RestoreIn(string text, string changedText, CSharpParseOptions parseOptions, int maximumLineLength)
    {
        var tokens = GetTokens(text, parseOptions);
        var changedTokens = GetTokens(changedText, parseOptions);

        if (tokens.Count != changedTokens.Count)
        {
            return changedText;
        }

        var restored = changedText;
        var spacedText = new Lazy<string>(() => WriteSpaces(changedText, parseOptions));
        var spacedTokens = new Lazy<List<SyntaxToken>>(() => GetTokens(spacedText.Value, parseOptions));

        for (var index = tokens.Count - 1; index > 0; index--)
        {
            var gap = TextSpan.FromBounds(tokens[index - 1].Span.End, tokens[index].SpanStart);
            var changedGap = TextSpan.FromBounds(changedTokens[index - 1].Span.End, changedTokens[index].SpanStart);

            if (IsJoined(text, gap, changedText, changedGap)
                && IsGapOfAHeader(tokens[index - 1], tokens[index])
                && GetLineLength(spacedText.Value, spacedTokens.Value, index) > maximumLineLength)
            {
                restored = $"{restored[..changedGap.Start]}{text.Substring(gap.Start, gap.Length)}{restored[changedGap.End..]}";
            }
        }

        return restored;
    }

    /// <summary>
    /// Writes the spaces of a text. The line-break phase leaves a joined gap without them (FMT-BREAK-031), but the length of the joined
    /// line includes them (FMT-BREAK-078)
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="parseOptions">The parse options, or <see langword="null"/> for the defaults</param>
    /// <returns>The text with the same tokens and the spaces of the spacing phase</returns>
    private static string WriteSpaces(string text, CSharpParseOptions parseOptions)
    {
        var endOfLine = ReihitsuFormatterHelpers.DetectEndOfLine(CSharpSyntaxTree.ParseText(text, parseOptions).GetRoot());
        var (root, context) = SecondPassInput.Create(text, endOfLine, parseOptions);

        return FormattingPipeline.ExecutePhases(root, context, [new HorizontalSpacingPhase()], null, CancellationToken.None).Output.ToFullString();
    }

    /// <summary>
    /// Gets the tokens of a text
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="parseOptions">The parse options, or <see langword="null"/> for the defaults</param>
    /// <returns>The tokens in the order of the text</returns>
    private static List<SyntaxToken> GetTokens(string text, CSharpParseOptions parseOptions)
    {
        return CSharpSyntaxTree.ParseText(text, parseOptions)
                               .GetRoot()
                               .DescendantTokens()
                               .ToList();
    }

    /// <summary>
    /// Determines whether a gap of nothing but whitespace lost its line break
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="gap">The gap in the text</param>
    /// <param name="changedText">The changed text</param>
    /// <param name="changedGap">The same gap in the changed text</param>
    /// <returns><see langword="true"/> when the line break is gone</returns>
    private static bool IsJoined(string text, TextSpan gap, string changedText, TextSpan changedGap)
    {
        var separator = text.AsSpan(gap.Start, gap.Length);
        var changedSeparator = changedText.AsSpan(changedGap.Start, changedGap.Length);

        return separator.IsWhiteSpace()
               && changedSeparator.IsWhiteSpace()
               && separator.IndexOfAny('\r', '\n') >= 0
               && changedSeparator.IndexOfAny('\r', '\n') < 0;
    }

    /// <summary>
    /// Determines whether two tokens stand inside the header of one <c>for</c> statement, with no code between braces around the gap
    /// between them, which is laid out as anywhere else
    /// </summary>
    /// <param name="front">The token in front of the gap</param>
    /// <param name="behind">The token behind the gap</param>
    /// <returns><see langword="true"/> when the gap is one of the header</returns>
    private static bool IsGapOfAHeader(SyntaxToken front, SyntaxToken behind)
    {
        foreach (var node in front.Parent.AncestorsAndSelf().Where(node => node.Span.Contains(behind.Span)))
        {
            if (node is ForStatementSyntax statement)
            {
                return front.SpanStart >= statement.OpenParenToken.SpanStart
                       && behind.SpanStart <= statement.CloseParenToken.SpanStart;
            }

            if (node is BlockSyntax or SwitchExpressionSyntax
                || node.IsKind(SyntaxKind.ObjectInitializerExpression)
                || node.IsKind(SyntaxKind.CollectionInitializerExpression)
                || node.IsKind(SyntaxKind.WithInitializerExpression)
                || node.IsKind(SyntaxKind.AnonymousObjectCreationExpression))
            {
                return false;
            }
        }

        return false;
    }

    /// <summary>
    /// Gets the length of the line that holds a token, up to the end of its last token (FMT-BREAK-078)
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="tokens">The tokens of the text</param>
    /// <param name="index">The index of the token</param>
    /// <returns>The length of the line</returns>
    private static int GetLineLength(string text, List<SyntaxToken> tokens, int index)
    {
        var line = SourceText.From(text).Lines.GetLineFromPosition(tokens[index].SpanStart);
        var end = tokens.Where(token => token.SpanStart >= line.Start && token.SpanStart < line.End)
                        .Max(token => Math.Min(token.Span.End, line.End));

        return end - line.Start;
    }

    #endregion // Methods
}