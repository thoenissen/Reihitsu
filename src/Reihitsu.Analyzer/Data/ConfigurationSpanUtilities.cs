using System.Collections.Generic;
using System.Text;
using System.Text.Json;

using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Analyzer.Data;

/// <summary>
/// Spans of the validation errors of a configuration file: reads them from the byte positions the JSON reader reports and
/// converts them to the character positions a diagnostic location needs
/// </summary>
internal static class ConfigurationSpanUtilities
{
    #region Methods

    /// <summary>
    /// Converts validation-error spans expressed in UTF-8 byte offsets to UTF-16 character offsets
    /// </summary>
    /// <param name="errors">Errors whose spans should be converted in place</param>
    /// <param name="bytes">The UTF-8 byte buffer the spans were computed against</param>
    /// <remarks>
    /// The spans produced while reading the configuration are derived from <see cref="Utf8JsonReader"/> byte offsets,
    /// but diagnostic locations are interpreted against the <see cref="SourceText"/> as UTF-16 character positions.
    /// Without this conversion, any non-ASCII character before an error shifts every subsequent squiggle
    /// </remarks>
    internal static void ConvertErrorSpansToCharacterPositions(List<ConfigurationValidationError> errors, byte[] bytes)
    {
        if (Array.Exists(bytes, value => value >= 0x80) == false)
        {
            return;
        }

        for (var index = 0; index < errors.Count; index++)
        {
            var span = errors[index].Span;
            var start = ByteOffsetToCharacterOffset(bytes, span.Start);
            var end = ByteOffsetToCharacterOffset(bytes, span.End);

            errors[index].Span = TextSpan.FromBounds(start, end);
        }
    }

    /// <summary>
    /// Gets the current property name span
    /// </summary>
    /// <param name="reader">Reader</param>
    /// <returns>Text span</returns>
    internal static TextSpan GetPropertyNameSpan(ref Utf8JsonReader reader)
    {
        var start = (int)reader.TokenStartIndex + 1;
        var length = reader.ValueSpan.Length;

        return new TextSpan(start, length);
    }

    /// <summary>
    /// Gets the current value span
    /// </summary>
    /// <param name="reader">Reader</param>
    /// <returns>Text span</returns>
    internal static TextSpan GetCurrentValueSpan(ref Utf8JsonReader reader)
    {
        var start = (int)reader.TokenStartIndex;

        if (reader.TokenType is JsonTokenType.StartArray or JsonTokenType.StartObject)
        {
            var clonedReader = reader;

            JsonDocument.ParseValue(ref clonedReader).Dispose();

            return TextSpan.FromBounds(start, (int)clonedReader.BytesConsumed);
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            var valueStart = start + 1;
            var valueLength = reader.ValueSpan.Length;

            return new TextSpan(valueStart, valueLength);
        }

        var length = reader.ValueSpan.Length;

        if (length == 0)
        {
            length = 1;
        }

        return new TextSpan(start, length);
    }

    /// <summary>
    /// Gets the exception span
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="exception">Exception</param>
    /// <returns>Span</returns>
    internal static TextSpan GetExceptionSpan(SourceText text, JsonException exception)
    {
        var line = exception.LineNumber.GetValueOrDefault();
        var byteColumn = exception.BytePositionInLine.GetValueOrDefault();
        var lineIndex = (int)Math.Min(line, text.Lines.Count - 1);
        var textLine = text.Lines[lineIndex];

        // BytePositionInLine is a UTF-8 byte offset within the line, but the span is interpreted as UTF-16 character
        // positions. Convert the byte column to a character column so non-ASCII characters before the error column
        // do not shift the reported location.
        var lineBytes = Encoding.UTF8.GetBytes(text.ToString(textLine.Span));
        var characterColumn = ByteOffsetToCharacterOffset(lineBytes, (int)byteColumn);
        var position = textLine.Start + characterColumn;

        return new TextSpan(Math.Min(position, text.Length), 0);
    }

    /// <summary>
    /// Converts a UTF-8 byte offset to the equivalent UTF-16 character offset
    /// </summary>
    /// <param name="bytes">The UTF-8 byte buffer</param>
    /// <param name="byteOffset">The byte offset to convert</param>
    /// <returns>The UTF-16 character offset</returns>
    private static int ByteOffsetToCharacterOffset(byte[] bytes, int byteOffset)
    {
        if (byteOffset <= 0)
        {
            return 0;
        }

        var clampedByteOffset = Math.Min(byteOffset, bytes.Length);

        return Encoding.UTF8.GetCharCount(bytes, 0, clampedByteOffset);
    }

    #endregion // Methods
}