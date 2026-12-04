using System.Text.Json;

namespace Reihitsu.Analyzer.Data;

/// <summary>
/// Finds unpaired surrogate escapes in the strings of a JSON document, which <see cref="Utf8JsonReader"/> accepts as
/// valid syntax but cannot decode
/// </summary>
internal static class JsonSurrogateEscapeScanner
{
    #region Methods

    /// <summary>
    /// Finds the first unpaired surrogate escape in the strings of the document. A surrogate escape is a <c>\u</c>
    /// escape from <c>D800</c> to <c>DFFF</c>; it is paired when it is a high-surrogate escape directly followed by a
    /// low-surrogate escape, or that low-surrogate escape itself. <see cref="Utf8JsonReader"/> accepts an unpaired one
    /// as valid syntax, but the string cannot be decoded, so the file is treated as not valid JSON syntax
    /// </summary>
    /// <param name="reader">Reader positioned on the root value of a document whose syntax is valid; it is copied, so the caller's position is kept</param>
    /// <returns>The UTF-8 byte offset of the <c>\</c> that starts the first unpaired surrogate escape, or <c>-1</c> when there is none</returns>
    internal static int FindUnpairedSurrogateEscape(Utf8JsonReader reader)
    {
        do
        {
            if (reader.TokenType is JsonTokenType.String or JsonTokenType.PropertyName
                && reader.ValueIsEscaped)
            {
                var escapeOffset = FindUnpairedSurrogateEscape(reader.ValueSpan);

                if (escapeOffset >= 0)
                {
                    return (int)reader.TokenStartIndex + 1 + escapeOffset;
                }
            }
        }
        while (reader.Read());

        return -1;
    }

    /// <summary>
    /// Finds the first unpaired surrogate escape in the raw, still escaped value of one string
    /// </summary>
    /// <param name="value">Raw value between the quotes, whose escapes the reader has already validated</param>
    /// <returns>The offset of the <c>\</c> that starts the first unpaired surrogate escape, or <c>-1</c> when there is none</returns>
    private static int FindUnpairedSurrogateEscape(ReadOnlySpan<byte> value)
    {
        var pendingHighSurrogateOffset = -1;
        var index = 0;

        while (index < value.Length)
        {
            var codeUnit = -1;
            var length = 1;

            if (value[index] == (byte)'\\')
            {
                length = 2;

                if (value[index + 1] == (byte)'u')
                {
                    codeUnit = ParseHexadecimalDigits(value.Slice(index + 2, 4));
                    length = 6;
                }
            }

            if (codeUnit is >= 0xDC00 and <= 0xDFFF)
            {
                if (pendingHighSurrogateOffset < 0)
                {
                    return index;
                }

                pendingHighSurrogateOffset = -1;
            }
            else if (pendingHighSurrogateOffset >= 0)
            {
                return pendingHighSurrogateOffset;
            }
            else if (codeUnit is >= 0xD800 and <= 0xDBFF)
            {
                pendingHighSurrogateOffset = index;
            }

            index += length;
        }

        return pendingHighSurrogateOffset;
    }

    /// <summary>
    /// Parses the four hexadecimal digits of a <c>\u</c> escape, each in upper or lower case
    /// </summary>
    /// <param name="digits">Digits</param>
    /// <returns>Value</returns>
    private static int ParseHexadecimalDigits(ReadOnlySpan<byte> digits)
    {
        var value = 0;

        foreach (var digit in digits)
        {
            var digitValue = digit switch
                             {
                                 >= (byte)'0' and <= (byte)'9' => digit - '0',
                                 >= (byte)'a' and <= (byte)'f' => digit - 'a' + 10,
                                 _ => digit - 'A' + 10
                             };

            value = (value * 16) + digitValue;
        }

        return value;
    }

    #endregion // Methods
}