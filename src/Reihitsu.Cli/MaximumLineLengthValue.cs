using System.Globalization;

namespace Reihitsu.Cli;

/// <summary>
/// Owns what a value of <c>--max-line-length</c> means, for <c>reihitsu-format</c> and the pipeline trace: which values are
/// accepted (CLI-025), and the sentence that reports an invalid one
/// </summary>
internal static class MaximumLineLengthValue
{
    #region Constants

    /// <summary>
    /// The option that sets the maximum line length of every file
    /// </summary>
    internal const string OptionName = "--max-line-length";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Parses a value given to the option
    /// </summary>
    /// <param name="value">The value as given</param>
    /// <param name="capitalizeError">Whether the error starts with a capital letter; <see langword="false"/> when the caller puts its command name in front</param>
    /// <param name="length">The length, when the value is accepted</param>
    /// <param name="error">The sentence that reports an invalid value; otherwise, <see langword="null"/></param>
    /// <returns><see langword="true"/> when the value is accepted; otherwise, <see langword="false"/></returns>
    internal static bool TryParse(string value, bool capitalizeError, out int length, out string error)
    {
        if (TryParseWholeNumber(value, out length))
        {
            error = null;

            return true;
        }

        var invalid = capitalizeError ? "Invalid" : "invalid";

        error = $"{invalid} value for {OptionName}: '{value}'. Expected a whole number of 1 or more.";

        return false;
    }

    /// <summary>
    /// Parses a <c>--max-parallelism</c> count or a <c>--max-line-length</c> length: decimal digits <c>0</c>-<c>9</c> only,
    /// with a value from 1 to <see cref="int.MaxValue"/>; a sign, white space, any other character, and a larger value are
    /// rejected (CLI-023, CLI-025)
    /// </summary>
    /// <param name="value">The value given to the option</param>
    /// <param name="number">The parsed number, when the value is accepted</param>
    /// <returns><see langword="true"/> when the value is accepted; otherwise, <see langword="false"/></returns>
    internal static bool TryParseWholeNumber(string value, out int number)
    {
        // NumberStyles.None accepts the ASCII digits 0-9 only: no sign, white space, separator, or exponent
        return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out number)
               && number >= 1;
    }

    #endregion // Methods
}