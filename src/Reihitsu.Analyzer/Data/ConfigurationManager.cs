using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Text;
using System.Text.Json;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;

namespace Reihitsu.Analyzer.Data;

/// <summary>
/// Management of the configuration
/// </summary>
internal static class ConfigurationManager
{
    #region Constants

    /// <summary>
    /// Configuration file name; <c>reihitsu-format</c> looks for a file of exactly this name (CLI-026)
    /// </summary>
    internal const string ConfigurationFileName = "reihitsu.json";

    /// <summary>
    /// Configuration section name: copyright
    /// </summary>
    private const string CopyrightSectionName = "copyright";

    /// <summary>
    /// Configuration section name: design
    /// </summary>
    private const string DesignSectionName = "design";

    /// <summary>
    /// Configuration section name: formatting
    /// </summary>
    private const string FormattingSectionName = "formatting";

    /// <summary>
    /// Configuration section name: naming
    /// </summary>
    private const string NamingSectionName = "naming";

    /// <summary>
    /// Configuration property name: allowedNamespaceDeclarations
    /// </summary>
    private const string AllowedNamespaceDeclarationsPropertyName = "allowedNamespaceDeclarations";

    /// <summary>
    /// Message of the error reported for a file that is not valid JSON syntax
    /// </summary>
    private const string InvalidJsonSyntaxMessage = "The configuration file contains invalid JSON syntax.";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Gets the configuration
    /// </summary>
    /// <param name="additionalFiles">Additional files</param>
    /// <returns>Configuration load result</returns>
    /// <remarks>
    /// The first additional file whose final path segment equals <c>reihitsu.json</c>, case-insensitively, is loaded
    /// </remarks>
    public static ConfigurationLoadResult GetConfiguration(ImmutableArray<AdditionalText> additionalFiles)
    {
        var file = additionalFiles.FirstOrDefault(currentFile => string.Equals(Path.GetFileName(currentFile.Path),
                                                                               ConfigurationFileName,
                                                                               StringComparison.OrdinalIgnoreCase));

        if (file == null)
        {
            return new ConfigurationLoadResult();
        }

        var text = file.GetText();

        if (text == null)
        {
            return new ConfigurationLoadResult
                   {
                       File = file,
                       Errors = [CreateValidationError("The configuration file could not be read.")]
                   };
        }

        var result = LoadConfiguration(text);

        result.File = file;

        return result;
    }

    /// <summary>
    /// Loads the configuration from the text of a configuration file and validates it, as <see cref="GetConfiguration"/> does
    /// for the file it finds; <c>reihitsu-format</c> loads the files it finds itself through it (CLI-026, CLI-027)
    /// </summary>
    /// <param name="text">The text of the configuration file</param>
    /// <returns>Configuration load result, without a file</returns>
    public static ConfigurationLoadResult LoadConfiguration(SourceText text)
    {
        var result = new ConfigurationLoadResult
                     {
                         Text = text
                     };

        if (string.IsNullOrWhiteSpace(text.ToString()))
        {
            result.Errors = [CreateValidationError("The configuration file must not be empty or whitespace-only.")];

            return result;
        }

        try
        {
            result.Configuration = ParseConfiguration(text, out var errors);
            result.Errors = [.. errors];
        }
        catch (JsonException exception)
        {
            result.Errors = [CreateValidationError(InvalidJsonSyntaxMessage, ConfigurationSpanUtilities.GetExceptionSpan(text, exception))];
        }

        return result;
    }

    /// <summary>
    /// Parse configuration. Only the first occurrence of a known section is read; every later occurrence is reported as
    /// appearing more than once and skipped as a whole. A file whose syntax is valid but which holds an unpaired
    /// surrogate escape in any string is reported as invalid JSON syntax at that escape and not validated further
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="errors">Errors</param>
    /// <returns>Configuration, or <see langword="null"/> when the file holds an unpaired surrogate escape</returns>
    /// <exception cref="JsonException">The text is not valid JSON, including content after the root value</exception>
    private static Configuration ParseConfiguration(SourceText text, out List<ConfigurationValidationError> errors)
    {
        var configuration = new Configuration();

        errors = [];

        var bytes = Encoding.UTF8.GetBytes(text.ToString());
        var reader = new Utf8JsonReader(bytes);

        if (reader.Read() == false)
        {
            errors.Add(CreateValidationError("The configuration file must not be empty or whitespace-only."));

            ConfigurationSpanUtilities.ConvertErrorSpansToCharacterPositions(errors, bytes);

            return configuration;
        }

        ReadToEndOfDocument(reader);

        var unpairedSurrogateEscapeOffset = JsonSurrogateEscapeScanner.FindUnpairedSurrogateEscape(reader);

        if (unpairedSurrogateEscapeOffset >= 0)
        {
            errors.Add(CreateValidationError(InvalidJsonSyntaxMessage, new TextSpan(unpairedSurrogateEscapeOffset, 0)));

            ConfigurationSpanUtilities.ConvertErrorSpansToCharacterPositions(errors, bytes);

            return null;
        }

        if (reader.TokenType != JsonTokenType.StartObject)
        {
            errors.Add(CreateValidationError("The configuration root must be a JSON object.",
                                             ConfigurationSpanUtilities.GetCurrentValueSpan(ref reader)));

            ConfigurationSpanUtilities.ConvertErrorSpansToCharacterPositions(errors, bytes);

            return configuration;
        }

        var readSectionNames = new HashSet<string>(StringComparer.Ordinal);

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                break;
            }

            if (reader.TokenType != JsonTokenType.PropertyName)
            {
                continue;
            }

            var propertyName = reader.GetString();
            var propertySpan = ConfigurationSpanUtilities.GetPropertyNameSpan(ref reader);

            reader.Read();

            if (readSectionNames.Contains(propertyName))
            {
                SkipRepeatedOccurrence(ref reader, $"The '{propertyName}' section appears more than once.", propertySpan, errors);

                continue;
            }

            if (ParseSection(ref reader, propertyName, propertySpan, configuration, errors))
            {
                readSectionNames.Add(propertyName);
            }
        }

        ConfigurationSpanUtilities.ConvertErrorSpansToCharacterPositions(errors, bytes);

        return configuration;
    }

    /// <summary>
    /// Parse one section of the root object
    /// </summary>
    /// <param name="reader">Reader positioned on the section value</param>
    /// <param name="sectionName">Section name</param>
    /// <param name="propertySpan">Span of the section name</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="errors">Errors</param>
    /// <returns><see langword="true"/> when the section is a known section; an unknown section is reported and skipped</returns>
    private static bool ParseSection(ref Utf8JsonReader reader,
                                     string sectionName,
                                     TextSpan propertySpan,
                                     Configuration configuration,
                                     List<ConfigurationValidationError> errors)
    {
        switch (sectionName)
        {
            case CopyrightSectionName:
                {
                    ParseCopyright(ref reader, configuration, errors);
                }

                return true;

            case DesignSectionName:
            case FormattingSectionName:
            case NamingSectionName:
                {
                    ParseSettingsSection(ref reader, sectionName, configuration, errors);
                }

                return true;

            default:
                {
                    errors.Add(CreateValidationError($"Unknown configuration section '{sectionName}'.", propertySpan));

                    SkipValue(ref reader);
                }

                return false;
        }
    }

    /// <summary>
    /// Reads a copy of the reader to the end of the document, so that any content after the root value other than
    /// JSON white space throws a <see cref="JsonException"/> before the root value is validated
    /// </summary>
    /// <param name="reader">Reader positioned on the root value; it is copied, so the caller's position is kept</param>
    private static void ReadToEndOfDocument(Utf8JsonReader reader)
    {
        reader.Skip();
        reader.Read();
    }

    /// <summary>
    /// Parse copyright category. Only the first occurrence of a setting is read; every later occurrence is reported as
    /// appearing more than once and skipped. The reserved <c>fileName</c> is reported as reserved at each occurrence
    /// </summary>
    /// <param name="reader">Reader</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="errors">Errors</param>
    private static void ParseCopyright(ref Utf8JsonReader reader, Configuration configuration, List<ConfigurationValidationError> errors)
    {
        var copyrightSectionSpan = ConfigurationSpanUtilities.GetCurrentValueSpan(ref reader);

        if (reader.TokenType != JsonTokenType.StartObject)
        {
            errors.Add(CreateValidationError($"The '{CopyrightSectionName}' section must be a JSON object.", copyrightSectionSpan));

            SkipValue(ref reader);

            return;
        }

        configuration.Copyright = new ConfigurationCategoryCopyright();

        var readSettingNames = new HashSet<string>(StringComparer.Ordinal);

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                break;
            }

            if (reader.TokenType != JsonTokenType.PropertyName)
            {
                continue;
            }

            var propertyName = reader.GetString();
            var propertySpan = ConfigurationSpanUtilities.GetPropertyNameSpan(ref reader);

            reader.Read();

            if (propertyName == ConfigurationCategoryCopyright.FileNamePlaceholderName)
            {
                errors.Add(CreateValidationError($"The '{CopyrightSectionName}.{ConfigurationCategoryCopyright.FileNamePlaceholderName}' setting is reserved and must not be configured.",
                                                 propertySpan));

                SkipValue(ref reader);

                continue;
            }

            if (readSettingNames.Add(propertyName) == false)
            {
                SkipRepeatedOccurrence(ref reader,
                                       $"The '{CopyrightSectionName}.{propertyName}' setting appears more than once.",
                                       propertySpan,
                                       errors);

                continue;
            }

            if (propertyName == ConfigurationCategoryCopyright.CopyrightTextPropertyName)
            {
                ParseCopyrightText(ref reader, configuration.Copyright, errors);

                continue;
            }

            ParseCopyrightPlaceholderValue(ref reader, configuration.Copyright, propertyName, errors);
        }

        ValidateCopyrightConfiguration(configuration.Copyright, errors, copyrightSectionSpan);
    }

    /// <summary>
    /// Parse copyright text
    /// </summary>
    /// <param name="reader">Reader</param>
    /// <param name="copyrightConfiguration">Copyright configuration</param>
    /// <param name="errors">Errors</param>
    private static void ParseCopyrightText(ref Utf8JsonReader reader,
                                           ConfigurationCategoryCopyright copyrightConfiguration,
                                           List<ConfigurationValidationError> errors)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            errors.Add(CreateValidationError($"The '{CopyrightSectionName}.{ConfigurationCategoryCopyright.CopyrightTextPropertyName}' setting must be a string.",
                                             ConfigurationSpanUtilities.GetCurrentValueSpan(ref reader)));

            SkipValue(ref reader);

            return;
        }

        copyrightConfiguration.CopyrightText = reader.GetString();
    }

    /// <summary>
    /// Parse copyright placeholder value
    /// </summary>
    /// <param name="reader">Reader</param>
    /// <param name="copyrightConfiguration">Copyright configuration</param>
    /// <param name="propertyName">Property name</param>
    /// <param name="errors">Errors</param>
    private static void ParseCopyrightPlaceholderValue(ref Utf8JsonReader reader,
                                                       ConfigurationCategoryCopyright copyrightConfiguration,
                                                       string propertyName,
                                                       List<ConfigurationValidationError> errors)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            errors.Add(CreateValidationError($"The '{CopyrightSectionName}.{propertyName}' setting must be a string.",
                                             ConfigurationSpanUtilities.GetCurrentValueSpan(ref reader)));

            SkipValue(ref reader);

            return;
        }

        copyrightConfiguration.Placeholders[propertyName] = reader.GetString();
    }

    /// <summary>
    /// Validate copyright configuration
    /// </summary>
    /// <param name="copyrightConfiguration">Copyright configuration</param>
    /// <param name="errors">Errors</param>
    /// <param name="copyrightSectionSpan">Copyright section span</param>
    private static void ValidateCopyrightConfiguration(ConfigurationCategoryCopyright copyrightConfiguration,
                                                       List<ConfigurationValidationError> errors,
                                                       TextSpan copyrightSectionSpan)
    {
        if (string.IsNullOrWhiteSpace(copyrightConfiguration.CopyrightText))
        {
            errors.Add(CreateValidationError($"The '{CopyrightSectionName}.{ConfigurationCategoryCopyright.CopyrightTextPropertyName}' setting is required and must not be empty.",
                                             copyrightSectionSpan));

            return;
        }

        if (IsSupportedCopyrightHeader(copyrightConfiguration.CopyrightText) == false)
        {
            errors.Add(CreateValidationError($"The '{CopyrightSectionName}.{ConfigurationCategoryCopyright.CopyrightTextPropertyName}' setting must be a comment header that uses either '//' line comments or '/* */' block comments.",
                                             copyrightSectionSpan));
        }

        foreach (var placeholder in CopyrightHeaderTemplateResolver.GetPlaceholders(copyrightConfiguration.CopyrightText))
        {
            if (placeholder == ConfigurationCategoryCopyright.FileNamePlaceholderName)
            {
                continue;
            }

            if (copyrightConfiguration.Placeholders.ContainsKey(placeholder) == false)
            {
                errors.Add(CreateValidationError($"The placeholder '{placeholder}' used in '{CopyrightSectionName}.{ConfigurationCategoryCopyright.CopyrightTextPropertyName}' has no matching setting in '{CopyrightSectionName}'.",
                                                 copyrightSectionSpan));
            }
        }
    }

    /// <summary>
    /// Determines whether a copyright header uses a supported comment style: either every line, split at every line
    /// terminator C# knows, starts with <c>//</c>, or the trimmed text is enclosed in <c>/*</c> and <c>*/</c>
    /// </summary>
    /// <param name="copyrightText">Copyright text</param>
    /// <returns><see langword="true"/> when the header uses line or block comments; otherwise <see langword="false"/></returns>
    private static bool IsSupportedCopyrightHeader(string copyrightText)
    {
        if (string.IsNullOrWhiteSpace(copyrightText))
        {
            return false;
        }

        var trimmedText = copyrightText.Trim();

        if (trimmedText.StartsWith("//", StringComparison.Ordinal))
        {
            return LineEndingUtilities.SplitLines(trimmedText)
                                      .TrueForAll(currentLine => currentLine.StartsWith("//", StringComparison.Ordinal));
        }

        return trimmedText.StartsWith("/*", StringComparison.Ordinal)
               && trimmedText.EndsWith("*/", StringComparison.Ordinal);
    }

    /// <summary>
    /// Parse a section of settings — the design, formatting, or naming category. Only the first occurrence of a known setting
    /// is read; every later occurrence is reported as appearing more than once and skipped, while an unknown setting is
    /// reported as unknown at each occurrence
    /// </summary>
    /// <param name="reader">Reader positioned on the section value</param>
    /// <param name="sectionName">Section name</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="errors">Errors</param>
    private static void ParseSettingsSection(ref Utf8JsonReader reader,
                                             string sectionName,
                                             Configuration configuration,
                                             List<ConfigurationValidationError> errors)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            errors.Add(CreateValidationError($"The '{sectionName}' section must be a JSON object.",
                                             ConfigurationSpanUtilities.GetCurrentValueSpan(ref reader)));

            SkipValue(ref reader);

            return;
        }

        switch (sectionName)
        {
            case DesignSectionName:
                {
                    configuration.Design = new ConfigurationCategoryDesign();
                }
                break;

            case FormattingSectionName:
                {
                    configuration.Formatting = new ConfigurationCategoryFormatting();
                }
                break;

            default:
                {
                    configuration.Naming = new ConfigurationCategoryNaming();
                }
                break;
        }

        var readSettingNames = new HashSet<string>(StringComparer.Ordinal);

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                break;
            }

            if (reader.TokenType != JsonTokenType.PropertyName)
            {
                continue;
            }

            var propertyName = reader.GetString();
            var propertySpan = ConfigurationSpanUtilities.GetPropertyNameSpan(ref reader);

            reader.Read();

            if (readSettingNames.Contains(propertyName))
            {
                SkipRepeatedOccurrence(ref reader, $"The '{sectionName}.{propertyName}' setting appears more than once.", propertySpan, errors);

                continue;
            }

            if (ParseSetting(ref reader, sectionName, propertyName, configuration, errors))
            {
                readSettingNames.Add(propertyName);

                continue;
            }

            errors.Add(CreateValidationError($"Unknown configuration setting '{sectionName}.{propertyName}'.", propertySpan));
            SkipValue(ref reader);
        }
    }

    /// <summary>
    /// Parse one setting of the design, formatting, or naming category
    /// </summary>
    /// <param name="reader">Reader positioned on the setting value</param>
    /// <param name="sectionName">Section name</param>
    /// <param name="propertyName">Setting name</param>
    /// <param name="configuration">Configuration</param>
    /// <param name="errors">Errors</param>
    /// <returns><see langword="true"/> when the setting is known; an unknown setting is left to the caller, which reports and skips it</returns>
    private static bool ParseSetting(ref Utf8JsonReader reader,
                                     string sectionName,
                                     string propertyName,
                                     Configuration configuration,
                                     List<ConfigurationValidationError> errors)
    {
        switch (sectionName)
        {
            case DesignSectionName:
                {
                    return ParseDesignSetting(ref reader, configuration.Design, propertyName, errors);
                }

            case FormattingSectionName when propertyName == ConfigurationCategoryFormatting.MaximumLineLengthPropertyName:
                {
                    configuration.Formatting.MaximumLineLength = ParseLimit(ref reader, FormattingSectionName, propertyName, errors);

                    return true;
                }

            case NamingSectionName when propertyName == AllowedNamespaceDeclarationsPropertyName:
                {
                    ParseAllowedNamespaceDeclarations(ref reader, configuration.Naming, errors);

                    return true;
                }

            default:
                {
                    return false;
                }
        }
    }

    /// <summary>
    /// Parse one setting of the design category
    /// </summary>
    /// <param name="reader">Reader positioned on the setting value</param>
    /// <param name="design">Design category</param>
    /// <param name="propertyName">Setting name</param>
    /// <param name="errors">Errors</param>
    /// <returns><see langword="true"/> when the setting is known; an unknown setting is left to the caller</returns>
    private static bool ParseDesignSetting(ref Utf8JsonReader reader,
                                           ConfigurationCategoryDesign design,
                                           string propertyName,
                                           List<ConfigurationValidationError> errors)
    {
        switch (propertyName)
        {
            case ConfigurationCategoryDesign.MaximumMethodLinesPropertyName:
                {
                    design.MaximumMethodLines = ParseLimit(ref reader, DesignSectionName, propertyName, errors);

                    return true;
                }

            case ConfigurationCategoryDesign.MaximumTestMethodLinesPropertyName:
                {
                    design.MaximumTestMethodLines = ParseLimit(ref reader, DesignSectionName, propertyName, errors);

                    return true;
                }

            case ConfigurationCategoryDesign.MaximumTypeLinesPropertyName:
                {
                    design.MaximumTypeLines = ParseLimit(ref reader, DesignSectionName, propertyName, errors);

                    return true;
                }

            case ConfigurationCategoryDesign.MaximumTestTypeLinesPropertyName:
                {
                    design.MaximumTestTypeLines = ParseLimit(ref reader, DesignSectionName, propertyName, errors);

                    return true;
                }

            case ConfigurationCategoryDesign.MaximumMethodComplexityPropertyName:
                {
                    design.MaximumMethodComplexity = ParseLimit(ref reader, DesignSectionName, propertyName, errors);

                    return true;
                }

            default:
                {
                    return false;
                }
        }
    }

    /// <summary>
    /// Parse a limit of the design category or the maximum line length of the formatting category: a JSON number written as a
    /// whole number without a sign, a fraction, or an exponent, from 1 to <see cref="int.MaxValue"/>
    /// </summary>
    /// <param name="reader">Reader positioned on the value</param>
    /// <param name="sectionName">Name of the section that holds the setting</param>
    /// <param name="propertyName">Property name</param>
    /// <param name="errors">Errors</param>
    /// <returns>The limit, or <see langword="null"/> when the value is not such a number</returns>
    private static int? ParseLimit(ref Utf8JsonReader reader, string sectionName, string propertyName, List<ConfigurationValidationError> errors)
    {
        if (reader.TokenType == JsonTokenType.Number
            && IsWrittenAsDigits(reader.ValueSpan)
            && reader.TryGetInt32(out var limit)
            && limit >= 1)
        {
            return limit;
        }

        errors.Add(CreateValidationError($"The '{sectionName}.{propertyName}' setting must be a whole number from 1 to 2147483647.",
                                         ConfigurationSpanUtilities.GetCurrentValueSpan(ref reader)));

        SkipValue(ref reader);

        return null;
    }

    /// <summary>
    /// Determines whether a JSON number is written with ASCII digits only
    /// </summary>
    /// <param name="value">UTF-8 text of the number</param>
    /// <returns><see langword="true"/> when every character is a digit; otherwise <see langword="false"/></returns>
    private static bool IsWrittenAsDigits(ReadOnlySpan<byte> value)
    {
        foreach (var character in value)
        {
            if (character is < (byte)'0' or > (byte)'9')
            {
                return false;
            }
        }

        return value.IsEmpty == false;
    }

    /// <summary>
    /// Parse allowed namespace declarations
    /// </summary>
    /// <param name="reader">Reader</param>
    /// <param name="namingConfiguration">Naming configuration</param>
    /// <param name="errors">Errors</param>
    private static void ParseAllowedNamespaceDeclarations(ref Utf8JsonReader reader,
                                                          ConfigurationCategoryNaming namingConfiguration,
                                                          List<ConfigurationValidationError> errors)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            errors.Add(CreateValidationError($"The '{NamingSectionName}.{AllowedNamespaceDeclarationsPropertyName}' setting must be a JSON array.",
                                             ConfigurationSpanUtilities.GetCurrentValueSpan(ref reader)));

            SkipValue(ref reader);

            return;
        }

        var allowedNamespaceDeclarations = new List<string>();

        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndArray)
            {
                break;
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                allowedNamespaceDeclarations.Add(reader.GetString());
            }
            else
            {
                errors.Add(CreateValidationError($"Entries in '{NamingSectionName}.{AllowedNamespaceDeclarationsPropertyName}' must be strings.",
                                                 ConfigurationSpanUtilities.GetCurrentValueSpan(ref reader)));

                SkipValue(ref reader);
            }
        }

        namingConfiguration.AllowedNamespaceDeclarations = allowedNamespaceDeclarations;
    }

    /// <summary>
    /// Reports an occurrence of a known section or setting after its first and skips its value, so the occurrence is
    /// neither validated nor takes effect
    /// </summary>
    /// <param name="reader">Reader positioned on the value of the occurrence</param>
    /// <param name="message">Problem description</param>
    /// <param name="propertySpan">Span of the occurrence's property name</param>
    /// <param name="errors">Errors</param>
    private static void SkipRepeatedOccurrence(ref Utf8JsonReader reader,
                                               string message,
                                               TextSpan propertySpan,
                                               List<ConfigurationValidationError> errors)
    {
        errors.Add(CreateValidationError(message, propertySpan));

        SkipValue(ref reader);
    }

    /// <summary>
    /// Skip current value
    /// </summary>
    /// <param name="reader">Reader</param>
    private static void SkipValue(ref Utf8JsonReader reader)
    {
        if (reader.TokenType != JsonTokenType.StartArray
            && reader.TokenType != JsonTokenType.StartObject)
        {
            return;
        }

        JsonDocument.ParseValue(ref reader).Dispose();
    }

    /// <summary>
    /// Create validation error
    /// </summary>
    /// <param name="message">Message</param>
    /// <returns>Validation error</returns>
    private static ConfigurationValidationError CreateValidationError(string message)
    {
        return CreateValidationError(message, new TextSpan(0, 0));
    }

    /// <summary>
    /// Create validation error
    /// </summary>
    /// <param name="message">Message</param>
    /// <param name="span">Span</param>
    /// <returns>Validation error</returns>
    private static ConfigurationValidationError CreateValidationError(string message, TextSpan span)
    {
        return new ConfigurationValidationError
               {
                   Message = message,
                   Span = span
               };
    }

    #endregion // Methods
}