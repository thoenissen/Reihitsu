using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Cli;

/// <summary>
/// Owns what a value of <c>--lang-version</c> means, for <c>reihitsu-format</c> and the repository tools: whether it is a
/// C# language version (CLI-002), the version it resolves to (CLI-004), and the sentence that reports an invalid value
/// </summary>
internal static class LanguageVersionValue
{
    #region Constants

    /// <summary>
    /// The option that selects the C# language version
    /// </summary>
    internal const string OptionName = "--lang-version";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Parses a value given to the option. The caller reports a missing value itself, because Roslyn's parser accepts
    /// <see langword="null"/> as the default version
    /// </summary>
    /// <param name="value">The value as given, never <see langword="null"/></param>
    /// <param name="capitalizeError">Whether the error starts with a capital letter; <see langword="false"/> when the caller puts its command name in front</param>
    /// <param name="languageVersion">The resolved language version, and the value as given when it names a version newer than the newest supported one</param>
    /// <param name="error">The sentence that reports an invalid value; otherwise, <see langword="null"/></param>
    /// <returns><see langword="true"/> when the value is a C# language version; otherwise, <see langword="false"/></returns>
    internal static bool TryParse(string value,
                                  bool capitalizeError,
                                  out (LanguageVersion Resolved, string ExceedingValue) languageVersion,
                                  out string error)
    {
        if (LanguageVersionFacts.TryParse(value, out var requestedVersion) == false)
        {
            languageVersion = (LanguageVersionResolver.MaxSupportedLanguageVersion, null);
            error = $"{(capitalizeError ? "Invalid" : "invalid")} value for {OptionName}: '{value}'. Expected a C# language version such as 12, 12.0, latest, or preview.";

            return false;
        }

        languageVersion = (LanguageVersionResolver.Resolve(requestedVersion), LanguageVersionResolver.ExceedsMaximum(requestedVersion) ? value : null);
        error = null;

        return true;
    }

    #endregion // Methods
}