using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Cli.Diagnostics;

/// <summary>
/// Owns how the repository tools <c>trace</c>, <c>apply-fix</c>, and <c>compile-fixture</c> read <c>--lang-version</c>: the
/// option may be given once and needs a value, whose meaning <see cref="LanguageVersionValue"/> decides
/// </summary>
internal static class ToolLanguageVersionOption
{
    #region Methods

    /// <summary>
    /// Parses the value of the option, which is always the argument behind it. Each caller prefixes the error with its own
    /// command name
    /// </summary>
    /// <param name="args">Complete argument array</param>
    /// <param name="argumentIndex">Index of the option value</param>
    /// <param name="specified">Whether the option was already given; set once it is parsed</param>
    /// <param name="languageVersion">The resolved language version, and the value as given when it names a version newer than the newest supported one</param>
    /// <param name="error">Argument error when parsing fails</param>
    /// <returns><see langword="true"/> when the option is valid; otherwise, <see langword="false"/></returns>
    internal static bool TryParse(string[] args,
                                  ref int argumentIndex,
                                  ref bool specified,
                                  out (LanguageVersion Resolved, string ExceedingValue) languageVersion,
                                  out string error)
    {
        languageVersion = (LanguageVersionResolver.MaxSupportedLanguageVersion, null);

        if (specified)
        {
            error = $"{LanguageVersionValue.OptionName} may only be specified once.";

            return false;
        }

        if (argumentIndex >= args.Length)
        {
            error = $"missing value for {LanguageVersionValue.OptionName}.";

            return false;
        }

        specified = LanguageVersionValue.TryParse(args[argumentIndex++], capitalizeError: false, out languageVersion, out error);

        return specified;
    }

    #endregion // Methods
}