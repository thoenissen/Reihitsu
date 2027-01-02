using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Analyzer;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.SelfHosting.Utilities;

namespace Reihitsu.Analyzer.Test.Analyzer;

/// <summary>
/// Tests for <see cref="RH0001ConfigurationFileMustBeValidAnalyzer"/>
/// </summary>
[TestClass]
public class RH0001ConfigurationFileMustBeValidAnalyzerTests : AnalyzerTestsBase<RH0001ConfigurationFileMustBeValidAnalyzer>
{
    #region Constants

    /// <summary>
    /// Test code
    /// </summary>
    private const string TestCode = """
                                    namespace TestNamespace
                                    {
                                    }
                                    """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Valid configuration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-001")]
    [Requirement("RH0001-005")]
    public async Task ValidConfiguration()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "naming":{
                                                            "allowedNamespaceDeclarations":[
                                                               "TestNamespace"
                                                            ]
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     });
    }

    /// <summary>
    /// Verifies that similarly named files are ignored and the exact configuration file is loaded
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-001")]
    public async Task SimilarFileNameIsIgnoredAndExactConfigurationFileIsLoaded()
    {
        await Verify(TestCode,
                     test =>
                     {
                         test.TestState.AdditionalFiles.Add(("myreihitsu.json", "{}"));
                         test.TestState.AdditionalFiles.Add(("reihitsu.json", string.Empty));
                     },
                     InvalidConfiguration("The configuration file must not be empty or whitespace-only.", 1, 1));
    }

    /// <summary>
    /// Verifies that configuration file matching is case-insensitive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-001")]
    public async Task UppercaseConfigurationFileNameIsLoaded()
    {
        const string configurationPath = "REIHITSU.JSON";

        await Verify(TestCode,
                     test => test.TestState.AdditionalFiles.Add((configurationPath, string.Empty)),
                     InvalidConfiguration(configurationPath, "The configuration file must not be empty or whitespace-only.", 1, 1));
    }

    /// <summary>
    /// Verifies that an exact configuration file in a subdirectory is loaded
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-001")]
    public async Task ConfigurationFileInSubdirectoryIsLoaded()
    {
        var configurationPath = Path.Combine("settings", "reihitsu.json");

        await Verify(TestCode,
                     test => test.TestState.AdditionalFiles.Add((configurationPath, string.Empty)),
                     InvalidConfiguration(configurationPath, "The configuration file must not be empty or whitespace-only.", 1, 1));
    }

    /// <summary>
    /// Verifies that a prefixed configuration lookalike is ignored when no exact file exists
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-001")]
    public async Task MyReihitsuConfigurationLookalikeIsIgnored()
    {
        await Verify(TestCode, test => test.TestState.AdditionalFiles.Add(("myreihitsu.json", string.Empty)));
    }

    /// <summary>
    /// Verifies that a hyphen-prefixed configuration lookalike is ignored when no exact file exists
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-001")]
    public async Task TeamReihitsuConfigurationLookalikeIsIgnored()
    {
        await Verify(TestCode, test => test.TestState.AdditionalFiles.Add(("team-reihitsu.json", string.Empty)));
    }

    /// <summary>
    /// Verifies that a backup file is ignored when no exact configuration file exists
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-001")]
    public async Task ConfigurationBackupFileIsIgnored()
    {
        await Verify(TestCode, test => test.TestState.AdditionalFiles.Add(("reihitsu.json.bak", string.Empty)));
    }

    /// <summary>
    /// Verifies that the first exact configuration file wins over a later lookalike
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-001")]
    public async Task ExactConfigurationFileBeforeLookalikeIsLoaded()
    {
        await Verify(TestCode,
                     test =>
                     {
                         test.TestState.AdditionalFiles.Add(("reihitsu.json", string.Empty));
                         test.TestState.AdditionalFiles.Add(("myreihitsu.json", "{}"));
                     },
                     InvalidConfiguration("The configuration file must not be empty or whitespace-only.", 1, 1));
    }

    /// <summary>
    /// Empty configuration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task EmptyConfiguration()
    {
        await Verify(TestCode,
                     test => test.TestState.AdditionalFiles.Add(("reihitsu.json", string.Empty)),
                     InvalidConfiguration("The configuration file must not be empty or whitespace-only.", 1, 1));
    }

    /// <summary>
    /// Whitespace configuration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task WhitespaceConfiguration()
    {
        await Verify(TestCode,
                     test => test.TestState.AdditionalFiles.Add(("reihitsu.json", "   ")),
                     InvalidConfiguration("The configuration file must not be empty or whitespace-only.", 1, 1));
    }

    /// <summary>
    /// Invalid JSON
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task InvalidJson()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "naming":{
                                                            "allowedNamespaceDeclarations":[
                                                               "TestNamespace"
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("The configuration file contains invalid JSON syntax.", 5, 4));
    }

    /// <summary>
    /// Verifies that a non-ASCII character before a JSON syntax error on the same line does not shift the reported
    /// location, because the byte position reported by the JSON reader is converted to a UTF-16 character position
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-002")]
    [Requirement("RH0001-003")]
    public async Task InvalidJsonWithNonAsciiCharacterBeforeErrorDoesNotShiftLocation()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "naming":{
                                                            "allowedNamespaceDeclarations":[
                                                               "Nämespace" "Other"
                                                            ]
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("The configuration file contains invalid JSON syntax.", 4, 22));
    }

    /// <summary>
    /// Unknown top level section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-002")]
    [Requirement("RH0001-004")]
    public async Task UnknownTopLevelSection()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "Unknown":{
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("Unknown configuration section 'Unknown'.", 2, 5));
    }

    /// <summary>
    /// Unknown naming property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-002")]
    [Requirement("RH0001-005")]
    public async Task UnknownNamingProperty()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "naming":{
                                                            "Unknown":[
                                                            ]
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("Unknown configuration setting 'naming.Unknown'.", 3, 8));
    }

    /// <summary>
    /// Naming section must be object
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    public async Task NamingSectionMustBeObject()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "naming":[
                                                         ]
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("The 'naming' section must be a JSON object.", 2, 13));
    }

    /// <summary>
    /// Allowed namespace declarations must be array
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-005")]
    public async Task AllowedNamespaceDeclarationsMustBeArray()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "naming":{
                                                            "allowedNamespaceDeclarations":"TestNamespace"
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("The 'naming.allowedNamespaceDeclarations' setting must be a JSON array.", 3, 39));
    }

    /// <summary>
    /// Allowed namespace declarations entries must be strings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-002")]
    [Requirement("RH0001-005")]
    public async Task AllowedNamespaceDeclarationsEntriesMustBeStrings()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "naming":{
                                                            "allowedNamespaceDeclarations":[
                                                               1
                                                            ]
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("Entries in 'naming.allowedNamespaceDeclarations' must be strings.", 4, 10));
    }

    /// <summary>
    /// Verifies that a non-ASCII character before a validation error does not shift the reported location, because
    /// the byte offsets produced by the JSON reader are converted to UTF-16 character positions
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-002")]
    public async Task NonAsciiCharacterBeforeErrorDoesNotShiftLocation()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "naming":{
                                                            "allowedNamespaceDeclarations":[
                                                               "Nämespace",
                                                               1
                                                            ]
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("Entries in 'naming.allowedNamespaceDeclarations' must be strings.", 5, 10));
    }

    /// <summary>
    /// Valid copyright configuration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    public async Task ValidCopyrightConfiguration()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "copyright":{
                                                            "copyrightText":"// <copyright file=\"{fileName}\" company=\"{companyName}\">\n// Copyright (c) {companyName}. All rights reserved.\n// </copyright>",
                                                            "companyName":"Example Software"
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     });
    }

    /// <summary>
    /// Copyright section must be object
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    public async Task CopyrightSectionMustBeObject()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "copyright":[
                                                         ]
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("The 'copyright' section must be a JSON object.", 2, 16));
    }

    /// <summary>
    /// Copyright text required
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    public async Task CopyrightTextRequired()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "copyright":{
                                                            "companyName":"Example Software"
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("The 'copyright.copyrightText' setting is required and must not be empty.", 2, 16));
    }

    /// <summary>
    /// Copyright text must be string
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    public async Task CopyrightTextMustBeString()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "copyright":{
                                                            "copyrightText":[
                                                            ]
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("The 'copyright.copyrightText' setting is required and must not be empty.", 2, 16),
                     InvalidConfiguration("The 'copyright.copyrightText' setting must be a string.", 3, 23));
    }

    /// <summary>
    /// Missing placeholder setting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    public async Task MissingPlaceholderSetting()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "copyright":{
                                                            "copyrightText":"// <copyright file=\"{fileName}\" company=\"{companyName}\">\n// Copyright (c) {companyName}. All rights reserved.\n// </copyright>"
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("The placeholder 'companyName' used in 'copyright.copyrightText' has no matching setting in 'copyright'.",
                                          2,
                                          16));
    }

    /// <summary>
    /// Placeholder setting must be string
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    public async Task PlaceholderSettingMustBeString()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "copyright":{
                                                            "copyrightText":"// <copyright file=\"{fileName}\" company=\"{companyName}\">\n// Copyright (c) {companyName}. All rights reserved.\n// </copyright>",
                                                            "companyName":[
                                                            ]
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("The placeholder 'companyName' used in 'copyright.copyrightText' has no matching setting in 'copyright'.",
                                          2,
                                          16),
                     InvalidConfiguration("The 'copyright.companyName' setting must be a string.", 4, 21));
    }

    /// <summary>
    /// File name placeholder must not be configured
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    public async Task FileNamePlaceholderMustNotBeConfigured()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "copyright":{
                                                            "copyrightText":"// <copyright file=\"{fileName}\" company=\"{companyName}\">\n// Copyright (c) {companyName}. All rights reserved.\n// </copyright>",
                                                            "companyName":"Example Software",
                                                            "fileName":"Example.cs"
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("The 'copyright.fileName' setting is reserved and must not be configured.", 5, 8));
    }

    /// <summary>
    /// Copyright text must be comment header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    public async Task CopyrightTextMustBeCommentHeader()
    {
        await Verify(TestCode,
                     test =>
                     {
                         const string configuration = """
                                                      {
                                                         "copyright":{
                                                            "copyrightText":"Copyright (c) {companyName}.",
                                                            "companyName":"Example Software"
                                                         }
                                                      }
                                                      """;

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                     },
                     InvalidConfiguration("The 'copyright.copyrightText' setting must be a comment header that uses either '//' line comments or '/* */' block comments.",
                                          2,
                                          16));
    }

    /// <summary>
    /// Verifies that a header is reported when a line behind any line terminator of C# does not start with <c>//</c>
    /// </summary>
    /// <param name="lineTerminator">Line terminator as a JSON escape</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow(@"\n")]
    [DataRow(@"\r")]
    [DataRow(@"\r\n")]
    [DataRow(@"\u0085")]
    [DataRow(@"\u2028")]
    [DataRow(@"\u2029")]
    public async Task HeaderLineWithoutCommentBehindALineTerminatorIsReported(string lineTerminator)
    {
        await VerifyConfiguration($$"""{ "copyright": { "copyrightText": "// a{{lineTerminator}}b" } }""",
                                  InvalidConfiguration("The 'copyright.copyrightText' setting must be a comment header that uses either '//' line comments or '/* */' block comments.",
                                                       1,
                                                       16));
    }

    /// <summary>
    /// Verifies that a header is valid when the line behind any line terminator of C# starts with <c>//</c>
    /// </summary>
    /// <param name="lineTerminator">Line terminator as a JSON escape</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow(@"\r")]
    [DataRow(@"\r\n")]
    [DataRow(@"\u0085")]
    [DataRow(@"\u2028")]
    [DataRow(@"\u2029")]
    public async Task HeaderLineWithCommentBehindALineTerminatorIsValid(string lineTerminator)
    {
        await VerifyConfiguration($$"""{ "copyright": { "copyrightText": "// a{{lineTerminator}}// b" } }""");
    }

    /// <summary>
    /// Verifies that a character that is no line terminator of C# does not start a new line of the header
    /// </summary>
    /// <param name="character">Character as a JSON escape</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow(@"\u000B")]
    [DataRow(@"\f")]
    public async Task CharacterThatIsNoLineTerminatorDoesNotStartAHeaderLine(string character)
    {
        await VerifyConfiguration($$"""{ "copyright": { "copyrightText": "// a{{character}}b" } }""");
    }

    /// <summary>
    /// Verifies that a header of line comments is reported when a value gives it a line that does not start with <c>//</c>:
    /// code, a directive, a comment of the other style, white space in front of the comment, or nothing
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <param name="company">Value of the placeholder <c>{company}</c>, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("""// {company}""", """A\nB""")]
    [DataRow("""// {company}""", """A\r\nB""")]
    [DataRow("""// {company}""", """A\u2028B""")]
    [DataRow("""// {company}""", """A\n#nullable enable""")]
    [DataRow("""// {company}""", """A\n/* B */""")]
    [DataRow("""// {company}""", """A\n  // B""")]
    [DataRow("""// {company}\n// c""", """A\n""")]
    public async Task HeaderLineOfAPlaceholderValueWithoutLineCommentIsReported(string copyrightText, string company)
    {
        await VerifyConfiguration(CopyrightSection(copyrightText, company), NoCommentHeader());
    }

    /// <summary>
    /// Verifies that a header is valid when it holds only comments in one of the two forms once its placeholder is filled in,
    /// also when it has neither form as written
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <param name="company">Value of the placeholder <c>{company}</c>, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("""// {company}""", """A\n// B""")]
    [DataRow("""// {company}""", """A\n""")]
    [DataRow("""// {company}\n""", """A\n\n""")]
    [DataRow("""/* {company} */""", """A\nB""")]
    [DataRow("""/* {company} */""", """A */ // c""")]
    [DataRow("""{company}""", """// A""")]
    [DataRow("""{company}""", """// {fileName}""")]
    [DataRow("""/* {company}""", """A */""")]
    public async Task HeaderThatIsACommentOnceItsPlaceholderIsFilledInIsValid(string copyrightText, string company)
    {
        await VerifyConfiguration(CopyrightSection(copyrightText, company));
    }

    /// <summary>
    /// Verifies that a delimited header is reported when a value ends its comment and puts code or a directive behind it
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <param name="company">Value of the placeholder <c>{company}</c>, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("""/* {company} */""", """A */ B /* C""")]
    [DataRow("""/* {company} */""", """A */\n#nullable enable\n/* B""")]
    public async Task DelimitedHeaderWithAPlaceholderValueThatEndsItsCommentIsReported(string copyrightText, string company)
    {
        await VerifyConfiguration(CopyrightSection(copyrightText, company), NoCommentHeader());
    }

    /// <summary>
    /// Verifies that a header that has neither form is reported when its text comes from a value, an empty one included
    /// </summary>
    /// <param name="company">Value of the placeholder <c>{company}</c>, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("""A""")]
    [DataRow("")]
    public async Task PlaceholderValueWithoutCommentAsTheHeaderIsReported(string company)
    {
        await VerifyConfiguration(CopyrightSection("{company}", company), NoCommentHeader());
    }

    /// <summary>
    /// Verifies that a header between <c>/*</c> and <c>*/</c> is reported when C# reads a directive in it, or the text
    /// a directive excludes
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("""/* a */\n#region x */""")]
    [DataRow("""/* a */\n#nullable enable\n/* c */""")]
    [DataRow("""/* a */\r\n#nullable enable\r\n/* c */""")]
    [DataRow("""/* a */\n#pragma warning disable CS1591\n/* c */""")]
    [DataRow("""/* a */\n#region x\n#endregion\n/* c */""")]
    [DataRow("""/* a */\n#if X\nb\n#endif\n/* c */""")]
    public async Task DelimitedHeaderHoldingADirectiveIsReported(string copyrightText)
    {
        await VerifyConfiguration(CopyrightSection(copyrightText), NoCommentHeader());
    }

    /// <summary>
    /// Verifies that a header between <c>/*</c> and <c>*/</c> is reported when C# reads code, a conflict marker, or a
    /// comment that is never closed in it
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("""/* a */ b /* c */""")]
    [DataRow("""/* a */ using System; /* c */""")]
    [DataRow("""/* a */\n<<<<<<< x\n/* c */""")]
    [DataRow("""/*/""")]
    [DataRow("""/* a */ /*/""")]
    public async Task DelimitedHeaderHoldingCodeAConflictMarkerOrAnUnclosedCommentIsReported(string copyrightText)
    {
        await VerifyConfiguration(CopyrightSection(copyrightText), NoCommentHeader());
    }

    /// <summary>
    /// Verifies that a header between <c>/*</c> and <c>*/</c> is valid when C# reads only comments, white space, and line breaks in it
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("""/* a */ /* c */""")]
    [DataRow("""/* a */\n\n/* c */""")]
    [DataRow("""/* a */\n// b\n/* c */""")]
    [DataRow("""/* a */\n// #nullable enable\n/* c */""")]
    [DataRow("""/* a */ // c */""")]
    [DataRow("""/**/""")]
    [DataRow("""/*/ a /*/""")]
    [DataRow("""/** <a */""")]
    [DataRow("""/* a */\uFEFF/* c */""")]
    [DataRow("""/* a */\u001A/* c */""")]
    public async Task DelimitedHeaderHoldingOnlyCommentsIsValid(string copyrightText)
    {
        await VerifyConfiguration(CopyrightSection(copyrightText));
    }

    /// <summary>
    /// Verifies that a header that holds only comments is reported when it has neither of the two forms: an empty or an indented
    /// line, a comment of the other style in a header of line comments, or a delimited header that ends in a line comment
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("""// a\n\n// c""")]
    [DataRow("""// a\n/* c */""")]
    [DataRow("""// a\n  // c""")]
    [DataRow("""/* a */ // c""")]
    public async Task HeaderOfCommentsInNeitherFormIsReported(string copyrightText)
    {
        await VerifyConfiguration(CopyrightSection(copyrightText), NoCommentHeader());
    }

    /// <summary>
    /// Verifies that white space and line breaks at the start of the header do not count, and that a documentation comment is a
    /// comment
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("""\u00A0// a""")]
    [DataRow("""  // a""")]
    [DataRow("""\n// a""")]
    [DataRow("""/// <a""")]
    public async Task HeaderOfLineCommentsBehindWhiteSpaceIsValid(string copyrightText)
    {
        await VerifyConfiguration(CopyrightSection(copyrightText));
    }

    /// <summary>
    /// Verifies that U+FEFF at the start of the header is no white space, so the header is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    public async Task HeaderBehindAByteOrderMarkIsReported()
    {
        await VerifyConfiguration(CopyrightSection("""\uFEFF// a"""), NoCommentHeader());
    }

    /// <summary>
    /// Verifies that a setting in front of <c>copyrightText</c> is filled in like one behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    public async Task PlaceholderValueInFrontOfTheCopyrightTextIsFilledIn()
    {
        await VerifyConfiguration("""{ "copyright": { "company": "A\nB", "copyrightText": "// {company}" } }""", NoCommentHeader());
        await VerifyConfiguration("""{ "copyright": { "company": "// A", "copyrightText": "{company}" } }""");
    }

    /// <summary>
    /// Verifies that a placeholder inside a value is filled in, whatever the order of the settings, so a header that its value
    /// breaks is reported
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <param name="settings">The other settings as <c>name=value</c>, with their JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("""// {a}""", """a={b}""", """b=X\nY""")]
    [DataRow("""/* {a} */""", """a={b}""", """b=X */ Y /* Z""")]
    [DataRow("""// {a}""", """a={b}""", """b={c}""", """c=X\nY""")]
    public async Task PlaceholderInsideAPlaceholderValueIsFilledInInAnyOrderOfTheSettings(string copyrightText, params string[] settings)
    {
        await VerifyConfigurationInAnyOrderOfTheSettings(copyrightText, settings, NoCommentHeader());
    }

    /// <summary>
    /// Verifies that a header is valid when the placeholders inside its values leave it a comment header, whatever the order of
    /// the settings: a value that is a comment on each line, or a placeholder inside its own value or without a setting
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <param name="settings">The other settings as <c>name=value</c>, with their JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("""// {a}""", """a={b}""", """b=X\n// Y""")]
    [DataRow("""{a}""", """a={b}""", """b=// X""")]
    [DataRow("""// {a}""", """a={c}""")]
    [DataRow("""// {a}""", """a={a}""")]
    public async Task HeaderThatIsACommentOnceThePlaceholdersInsideItsValuesAreFilledInIsValid(string copyrightText, params string[] settings)
    {
        await VerifyConfigurationInAnyOrderOfTheSettings(copyrightText, settings);
    }

    /// <summary>
    /// Verifies that a value that would break the header does not count when only text that looks like its placeholder once
    /// another one is filled in, or a setting whose name holds a brace, names it
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <param name="settings">The other settings as <c>name=value</c>, with their JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [Requirement("RH8402-010")]
    [DataRow("""// {{a}}""", """a=b""", """b=X\nY""")]
    [DataRow("""// {a}""", """a={{b}}""", """b=c""", """c=X\nY""")]
    [DataRow("""// {{a}}""", """a=Y""", """{a}=X\nZ""")]
    public async Task ValueThatNoWrittenOutPlaceholderNamesDoesNotCount(string copyrightText, params string[] settings)
    {
        await VerifyConfigurationInAnyOrderOfTheSettings(copyrightText, settings);
    }

    /// <summary>
    /// Verifies that a placeholder in the copyright text without a setting is reported when its name starts with an ASCII letter
    /// or <c>_</c> and holds only ASCII letters, ASCII digits, and <c>_</c>, also between two more braces
    /// </summary>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="name">Name of the placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("// {my_key}", "my_key", DisplayName = "Underscore inside the name")]
    [DataRow("// {_1}", "_1", DisplayName = "Underscore at the start, digit behind it")]
    [DataRow("// {Z9}", "Z9", DisplayName = "Upper-case letter at the start, digit behind it")]
    [DataRow("// {{my_key}}", "my_key", DisplayName = "Between two more braces")]
    public async Task PlaceholderWhoseNameNeedsASettingIsReportedWithoutOne(string copyrightText, string name)
    {
        await VerifyConfiguration(CopyrightSection(copyrightText),
                                  InvalidConfiguration($"The placeholder '{name}' used in 'copyright.copyrightText' has no matching setting in 'copyright'.",
                                                       1,
                                                       16));
    }

    /// <summary>
    /// Verifies that a placeholder in the copyright text with any other name is not reported when it has no setting
    /// </summary>
    /// <param name="name">Name of the placeholder, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [DataRow("my key", DisplayName = "Space")]
    [DataRow("company-name", DisplayName = "Hyphen")]
    [DataRow("2026", DisplayName = "Digit at the start")]
    [DataRow("""\u00E9""", DisplayName = "Letter outside ASCII at the start")]
    [DataRow("""a\u00E9""", DisplayName = "Letter outside ASCII behind the start")]
    [DataRow("""a\u0661""", DisplayName = "Digit outside ASCII behind the start")]
    [DataRow("", DisplayName = "Empty name")]
    public async Task PlaceholderWhoseNameNeedsNoSettingIsValidWithoutOne(string name)
    {
        await VerifyConfiguration(CopyrightSection($$"""// {{{name}}}"""));
    }

    /// <summary>
    /// Verifies that a placeholder whose name needs no setting is filled in for the check of the header when it has one
    /// </summary>
    /// <param name="name">Name of the placeholder, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    [Requirement("RH8402-010")]
    [DataRow("my key", DisplayName = "Space")]
    [DataRow("company-name", DisplayName = "Hyphen")]
    [DataRow("2026", DisplayName = "Digit at the start")]
    [DataRow("""\u00E9""", DisplayName = "Letter outside ASCII at the start")]
    [DataRow("", DisplayName = "Empty name")]
    public async Task PlaceholderWhoseNameNeedsNoSettingIsFilledInWithOne(string name)
    {
        await VerifyConfiguration(CopyrightSectionWithSettings($$"""// {{{name}}}""", [$"""{name}=X\nY"""]), NoCommentHeader());
    }

    /// <summary>
    /// Verifies that a placeholder without a setting that is a string stays as written in the checked header, so the header is
    /// reported next to the missing setting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-006")]
    public async Task PlaceholderWithoutAStringSettingIsNoCommentHeader()
    {
        const string missingSetting = "The placeholder 'header' used in 'copyright.copyrightText' has no matching setting in 'copyright'.";

        await VerifyConfiguration("""{ "copyright": { "copyrightText": "{header}" } }""",
                                  NoCommentHeader(),
                                  InvalidConfiguration(missingSetting, 1, 16));
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "{header}", "header": 1 } }""",
                                  InvalidConfiguration("The 'copyright.header' setting must be a string.", 1, 57),
                                  NoCommentHeader(),
                                  InvalidConfiguration(missingSetting, 1, 16));
    }

    /// <summary>
    /// Verifying that no code fix provider is registered for the rule
    /// </summary>
    [TestMethod]
    public void VerifyNoCodeFixIsOffered()
    {
        var codeFixProviders = AnalyzerMetadataDiscovery.DiscoverCodeFixProviders();

        Assert.DoesNotContain(codeFixProvider => codeFixProvider.DiagnosticId == RH0001ConfigurationFileMustBeValidAnalyzer.DiagnosticId,
                              codeFixProviders);
    }

    /// <summary>
    /// Verifies that a token after the root object is invalid JSON syntax, reported at its first character
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task TokenAfterRootObjectIsInvalidJson()
    {
        await VerifyConfiguration("{ } junk", InvalidConfiguration("The configuration file contains invalid JSON syntax.", 1, 5));
    }

    /// <summary>
    /// Verifies that a second value after the root object is invalid JSON syntax, reported at its first character
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task SecondValueAfterRootObjectIsInvalidJson()
    {
        await VerifyConfiguration("{ } { }", InvalidConfiguration("The configuration file contains invalid JSON syntax.", 1, 5));
    }

    /// <summary>
    /// Verifies that a line comment after the root object is invalid JSON syntax, reported at the slash that starts it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task LineCommentAfterRootObjectIsInvalidJson()
    {
        await VerifyConfiguration("{ } // c", InvalidConfiguration("The configuration file contains invalid JSON syntax.", 1, 5));
    }

    /// <summary>
    /// Verifies that a block comment after the root object is invalid JSON syntax, reported at the slash that starts it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task BlockCommentAfterRootObjectIsInvalidJson()
    {
        await VerifyConfiguration("{ } /* c */", InvalidConfiguration("The configuration file contains invalid JSON syntax.", 1, 5));
    }

    /// <summary>
    /// Verifies that a token on a later line after the root object is reported on that line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task TokenOnLaterLineAfterRootObjectIsInvalidJson()
    {
        await VerifyConfiguration("{\n}\n\n  junk\n", InvalidConfiguration("The configuration file contains invalid JSON syntax.", 4, 3));
    }

    /// <summary>
    /// Verifies that a token on a later line after the root object is reported on that line in a file with CRLF line
    /// endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task TokenOnLaterLineAfterRootObjectWithCarriageReturnLineFeedIsInvalidJson()
    {
        await VerifyConfiguration("{\r\n}\r\n\r\n  junk\r\n", InvalidConfiguration("The configuration file contains invalid JSON syntax.", 4, 3));
    }

    /// <summary>
    /// Verifies that white space that is not JSON white space after the root object is invalid JSON syntax, reported at
    /// its character position
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-002")]
    [Requirement("RH0001-003")]
    public async Task NonJsonWhiteSpaceAfterRootObjectIsInvalidJson()
    {
        await VerifyConfiguration("{ \"naming\": { \"allowedNamespaceDeclarations\": [ \"Nämespace\" ] } }\u00A0",
                                  InvalidConfiguration("The configuration file contains invalid JSON syntax.", 1, 66));
    }

    /// <summary>
    /// Verifies that spaces, tabs, and line breaks after the root object leave the file valid
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task JsonWhiteSpaceAfterRootObjectIsValid()
    {
        await VerifyConfiguration("{ }  \t\r\n\n\t  \r\n");
    }

    /// <summary>
    /// Verifies that a file with content after its root object is not validated further, so an unknown section of the
    /// root object is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task ContentAfterRootObjectReportsOnlyInvalidJson()
    {
        await VerifyConfiguration("{ \"layout\": 1 } junk", InvalidConfiguration("The configuration file contains invalid JSON syntax.", 1, 17));
    }

    /// <summary>
    /// Verifies that the root object's own problems are still reported when only white space follows it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    public async Task UnknownSectionIsReportedWhenOnlyWhiteSpaceFollowsRootObject()
    {
        await VerifyConfiguration("{ \"layout\": 1 }\n  \n", InvalidConfiguration("Unknown configuration section 'layout'.", 1, 4));
    }

    /// <summary>
    /// Verifies that content after a root array is invalid JSON syntax, and that the root is not validated further
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task ContentAfterRootArrayReportsOnlyInvalidJson()
    {
        await VerifyConfiguration("[ ] junk", InvalidConfiguration("The configuration file contains invalid JSON syntax.", 1, 5));
    }

    /// <summary>
    /// Verifies that content after a root string is invalid JSON syntax, and that the root is not validated further
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    public async Task ContentAfterRootStringReportsOnlyInvalidJson()
    {
        await VerifyConfiguration("\"a\" junk", InvalidConfiguration("The configuration file contains invalid JSON syntax.", 1, 5));
    }

    /// <summary>
    /// Verifies that a root array followed only by white space is reported as a root that is not an object
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    public async Task RootArrayFollowedOnlyByWhiteSpaceIsReportedAsNotAnObject()
    {
        await VerifyConfiguration("[ ]  \n", InvalidConfiguration("The configuration root must be a JSON object.", 1, 1));
    }

    /// <summary>
    /// Verifies the valid example of RH0001-007: the four line limits, the complexity limit, and the data row limit as
    /// whole numbers
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    [Requirement("RH0001-007")]
    public async Task DesignSectionWithEverySettingIsValid()
    {
        const string configuration = """
                                     {
                                       "design": {
                                         "maximumMethodLines": 50,
                                         "maximumTestMethodLines": 80,
                                         "maximumTypeLines": 400,
                                         "maximumTestTypeLines": 800,
                                         "maximumMethodComplexity": 20,
                                         "maximumTestMethodDataRows": 15
                                       }
                                     }
                                     """;

        await VerifyConfiguration(configuration);
    }

    /// <summary>
    /// Verifies that every setting of the <c>design</c> section is optional, so an empty section is valid
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    [Requirement("RH0001-007")]
    public async Task EmptyDesignSectionIsValid()
    {
        await VerifyConfiguration("""{ "design": { } }""");
    }

    /// <summary>
    /// Verifies the bounds of the valid range of a limit, 1 and 2147483647, for every setting
    /// </summary>
    /// <param name="settingName">Name of the setting</param>
    /// <param name="value">Valid value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-007")]
    [DataRow("maximumMethodLines", "1")]
    [DataRow("maximumMethodLines", "2147483647")]
    [DataRow("maximumTestMethodLines", "1")]
    [DataRow("maximumTestMethodLines", "2147483647")]
    [DataRow("maximumTypeLines", "1")]
    [DataRow("maximumTypeLines", "2147483647")]
    [DataRow("maximumTestTypeLines", "1")]
    [DataRow("maximumTestTypeLines", "2147483647")]
    [DataRow("maximumMethodComplexity", "1")]
    [DataRow("maximumMethodComplexity", "2147483647")]
    public async Task LimitAtTheBoundsOfTheRangeIsValid(string settingName, string value)
    {
        await VerifyConfiguration($$"""{ "design": { "{{settingName}}": {{value}} } }""");
    }

    /// <summary>
    /// Verifies the bounds of the valid range, 1 and 2147483647, for the data row limit
    /// </summary>
    /// <param name="value">Valid value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-007")]
    [DataRow("1")]
    [DataRow("2147483647")]
    public async Task DataRowLimitAtTheBoundsOfTheRangeIsValid(string value)
    {
        await VerifyConfiguration($$"""{ "design": { "maximumTestMethodDataRows": {{value}} } }""");
    }

    /// <summary>
    /// Verifies that the settings are checked one by one: a test limit below the production limit, or above it, is
    /// valid
    /// </summary>
    /// <param name="configuration">Text of <c>reihitsu.json</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-007")]
    [DataRow("""{ "design": { "maximumMethodLines": 80, "maximumTestMethodLines": 40 } }""")]
    [DataRow("""{ "design": { "maximumMethodLines": 40, "maximumTestMethodLines": 80 } }""")]
    [DataRow("""{ "design": { "maximumTypeLines": 800, "maximumTestTypeLines": 400 } }""")]
    [DataRow("""{ "design": { "maximumTypeLines": 400, "maximumTestTypeLines": 800 } }""")]
    public async Task TestLimitIsCheckedIndependentlyOfProductionLimit(string configuration)
    {
        await VerifyConfiguration(configuration);
    }

    /// <summary>
    /// Verifies the invalid example of RH0001-007: five invalid values, each reported on the value, and two unknown
    /// settings, each reported on its property name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-002")]
    [Requirement("RH0001-007")]
    public async Task InvalidDesignSettingsAreReported()
    {
        const string configuration = """{ "design": { "maximumMethodLines": 50.0, "maximumTypeLines": "500", "maximumTestTypeLines": 0, "maximumFileLines": 900, "maximumMethodComplexity": -1, "maximumTestMethodComplexity": 30, "maximumTestMethodDataRows": 2.5 } }""";

        await VerifyConfiguration(configuration,
                                  InvalidConfiguration("The 'design.maximumMethodLines' setting must be a whole number from 1 to 2147483647.", 1, 37),
                                  InvalidConfiguration("The 'design.maximumTypeLines' setting must be a whole number from 1 to 2147483647.", 1, 64),
                                  InvalidConfiguration("The 'design.maximumTestTypeLines' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       94),
                                  InvalidConfiguration("Unknown configuration setting 'design.maximumFileLines'.", 1, 98),
                                  InvalidConfiguration("The 'design.maximumMethodComplexity' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       149),
                                  InvalidConfiguration("Unknown configuration setting 'design.maximumTestMethodComplexity'.", 1, 154),
                                  InvalidConfiguration("The 'design.maximumTestMethodDataRows' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       217));
    }

    /// <summary>
    /// Verifies that every value of <c>maximumMethodComplexity</c> that is not a JSON number written as a whole number
    /// from 1 to 2147483647 is reported on the value
    /// </summary>
    /// <param name="value">Invalid value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-007")]
    [DataRow("0")]
    [DataRow("-1")]
    [DataRow("2.5")]
    [DataRow("15.0")]
    [DataRow("1e1")]
    [DataRow("2147483648")]
    [DataRow("null")]
    [DataRow("true")]
    [DataRow("[ 15 ]")]
    [DataRow("{ }")]
    public async Task NonWholeNumberComplexityLimitIsReported(string value)
    {
        await VerifyConfiguration($$"""{ "design": { "maximumMethodComplexity": {{value}} } }""",
                                  InvalidConfiguration("The 'design.maximumMethodComplexity' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       42));
    }

    /// <summary>
    /// Verifies that a string value of <c>maximumMethodComplexity</c> is reported, also one that holds a valid number,
    /// located on the text of the string
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-007")]
    public async Task StringComplexityLimitIsReported()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodComplexity": "15" } }""",
                                  InvalidConfiguration("The 'design.maximumMethodComplexity' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       43));
    }

    /// <summary>
    /// Verifies that a whole number below 1 or above 2147483647 is reported on the value
    /// </summary>
    /// <param name="value">Invalid value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-007")]
    [DataRow("0")]
    [DataRow("-1")]
    [DataRow("-60")]
    [DataRow("2147483648")]
    [DataRow("99999999999999999999")]
    public async Task NumberOutsideTheRangeIsReported(string value)
    {
        await VerifyInvalidMaximumMethodLines(value);
    }

    /// <summary>
    /// Verifies that a number written with a fraction or an exponent is reported on the value, also when it is a whole
    /// number
    /// </summary>
    /// <param name="value">Invalid value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-007")]
    [DataRow("2.5")]
    [DataRow("50.0")]
    [DataRow("1.0")]
    [DataRow("1e2")]
    [DataRow("5e1")]
    [DataRow("5E1")]
    [DataRow("1e+2")]
    public async Task NumberWithAFractionOrAnExponentIsReported(string value)
    {
        await VerifyInvalidMaximumMethodLines(value);
    }

    /// <summary>
    /// Verifies that a value that is not a JSON number is reported on the value
    /// </summary>
    /// <param name="value">Invalid value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-007")]
    [DataRow("null")]
    [DataRow("true")]
    [DataRow("false")]
    [DataRow("[ 50 ]")]
    [DataRow("{ }")]
    public async Task ValueOtherThanANumberIsReported(string value)
    {
        await VerifyInvalidMaximumMethodLines(value);
    }

    /// <summary>
    /// Verifies that a string value is reported, also one that holds a valid number, located on the text of the
    /// string as every other string value of the configuration is
    /// </summary>
    /// <param name="value">Text of the string value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-007")]
    [DataRow("50")]
    [DataRow("fifty")]
    public async Task StringValueIsReported(string value)
    {
        await VerifyConfiguration($$"""{ "design": { "maximumMethodLines": "{{value}}" } }""",
                                  InvalidConfiguration("The 'design.maximumMethodLines' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       38));
    }

    /// <summary>
    /// Verifies that an invalid value is reported for each of the six settings, with the setting's name in the
    /// message
    /// </summary>
    /// <param name="settingName">Name of the setting</param>
    /// <param name="column">Column of the value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-007")]
    [DataRow("maximumMethodLines", 37)]
    [DataRow("maximumTestMethodLines", 41)]
    [DataRow("maximumTypeLines", 35)]
    [DataRow("maximumTestTypeLines", 39)]
    [DataRow("maximumMethodComplexity", 42)]
    [DataRow("maximumTestMethodDataRows", 44)]
    public async Task InvalidValueIsReportedForEverySetting(string settingName, int column)
    {
        await VerifyConfiguration($$"""{ "design": { "{{settingName}}": 0 } }""",
                                  InvalidConfiguration($"The 'design.{settingName}' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       column));
    }

    /// <summary>
    /// Verifies that a setting the <c>design</c> section does not know is reported on its property name, also one that
    /// differs from a known setting only in letter case
    /// </summary>
    /// <param name="settingName">Name of the unknown setting</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-007")]
    [DataRow("maximumFileLines")]
    [DataRow("MaximumMethodLines")]
    [DataRow("allowedNamespaceDeclarations")]
    [DataRow("maximumTestMethodComplexity")]
    [DataRow("MaximumMethodComplexity")]
    [DataRow("maximumComplexity")]
    public async Task UnknownDesignSettingIsReported(string settingName)
    {
        await VerifyConfiguration($$"""{ "design": { "{{settingName}}": 900 } }""",
                                  InvalidConfiguration($"Unknown configuration setting 'design.{settingName}'.", 1, 16));
    }

    /// <summary>
    /// Verifies that a <c>design</c> section whose value is not an object is reported on the value
    /// </summary>
    /// <param name="value">Value of the section</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    [DataRow("1")]
    [DataRow("[ ]")]
    [DataRow("null")]
    public async Task DesignSectionMustBeObject(string value)
    {
        await VerifyConfiguration($$"""{ "design": {{value}} }""", InvalidConfiguration("The 'design' section must be a JSON object.", 1, 13));
    }

    /// <summary>
    /// Verifies that a <c>design</c> section next to the other sections is valid
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    [Requirement("RH0001-007")]
    public async Task DesignSectionNextToOtherSectionsIsValid()
    {
        const string configuration = """
                                     {
                                       "naming": { "allowedNamespaceDeclarations": [ "TestNamespace" ] },
                                       "copyright": { "copyrightText": "// Copyright (c) {company}.", "company": "Example" },
                                       "design": { "maximumMethodLines": 60, "maximumTypeLines": 500, "maximumMethodComplexity": 15 }
                                     }
                                     """;

        await VerifyConfiguration(configuration);
    }

    /// <summary>
    /// Verifies the first example of RH0001-008: a setting written twice in the <c>naming</c> section is reported on the
    /// property name of the second occurrence
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task NamingSettingWrittenTwiceIsReportedOnSecondName()
    {
        await VerifyConfiguration("""{ "naming": { "allowedNamespaceDeclarations": ["A"], "allowedNamespaceDeclarations": ["B"] } }""",
                                  InvalidConfiguration("The 'naming.allowedNamespaceDeclarations' setting appears more than once.", 1, 55, 83));
    }

    /// <summary>
    /// Verifies that a setting written three times is reported on the second and on the third occurrence, and not on
    /// the first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task NamingSettingWrittenThreeTimesIsReportedOnEveryLaterName()
    {
        await VerifyConfiguration("""{ "naming": { "allowedNamespaceDeclarations": ["A"], "allowedNamespaceDeclarations": ["B"], "allowedNamespaceDeclarations": ["C"] } }""",
                                  InvalidConfiguration("The 'naming.allowedNamespaceDeclarations' setting appears more than once.", 1, 55, 83),
                                  InvalidConfiguration("The 'naming.allowedNamespaceDeclarations' setting appears more than once.", 1, 94, 122));
    }

    /// <summary>
    /// Verifies that a second name written with a JSON escape that decodes to the same name is a repeated setting,
    /// reported over the name as it is written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task SettingNameWrittenWithJsonEscapeIsRepeatedSetting()
    {
        await VerifyConfiguration("""{ "naming": { "allowedNamespaceDeclarations": ["A"], "allowedNamespac\u0065Declarations": ["B"] } }""",
                                  InvalidConfiguration("The 'naming.allowedNamespaceDeclarations' setting appears more than once.", 1, 55, 88));
    }

    /// <summary>
    /// Verifies that each setting of the <c>design</c> section written twice is reported on its second property name
    /// </summary>
    /// <param name="settingName">Name of the setting</param>
    /// <param name="column">Column of the second property name</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    [DataRow("maximumMethodLines", 42)]
    [DataRow("maximumTestMethodLines", 46)]
    [DataRow("maximumTypeLines", 40)]
    [DataRow("maximumTestTypeLines", 44)]
    [DataRow("maximumMethodComplexity", 47)]
    [DataRow("maximumTestMethodDataRows", 49)]
    public async Task DesignSettingWrittenTwiceIsReportedOnSecondName(string settingName, int column)
    {
        await VerifyConfiguration($$"""{ "design": { "{{settingName}}": 40, "{{settingName}}": 80 } }""",
                                  InvalidConfiguration($"The 'design.{settingName}' setting appears more than once.",
                                                       1,
                                                       column,
                                                       column + settingName.Length));
    }

    /// <summary>
    /// Verifies the first example of RH0001-009: an invalid value in the second occurrence of a setting is not
    /// validated, so only the repeated setting is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    [Requirement("RH0001-009")]
    public async Task InvalidValueOfLaterSettingIsNotValidated()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodLines": 40, "maximumMethodLines": 0 } }""",
                                  InvalidConfiguration("The 'design.maximumMethodLines' setting appears more than once.", 1, 42, 60));
    }

    /// <summary>
    /// Verifies that an invalid value in the first occurrence of a setting is still validated when a later occurrence
    /// holds a valid value, and that the later occurrence is reported as repeated
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    [Requirement("RH0001-009")]
    public async Task InvalidValueOfFirstSettingIsValidatedNextToLaterValidValue()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodLines": 0, "maximumMethodLines": 40 } }""",
                                  InvalidConfiguration("The 'design.maximumMethodLines' setting must be a whole number from 1 to 2147483647.", 1, 37),
                                  InvalidConfiguration("The 'design.maximumMethodLines' setting appears more than once.", 1, 41, 59));
    }

    /// <summary>
    /// Verifies that a setting written three times with three different values is reported on the second and on the
    /// third occurrence
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task DesignSettingWrittenThreeTimesIsReportedOnEveryLaterName()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodLines": 40, "maximumMethodLines": 50, "maximumMethodLines": 80 } }""",
                                  InvalidConfiguration("The 'design.maximumMethodLines' setting appears more than once.", 1, 42, 60),
                                  InvalidConfiguration("The 'design.maximumMethodLines' setting appears more than once.", 1, 68, 86));
    }

    /// <summary>
    /// Verifies that <c>copyrightText</c> written twice is reported on its second property name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task CopyrightTextWrittenTwiceIsReportedOnSecondName()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// A", "copyrightText": "// B" } }""",
                                  InvalidConfiguration("The 'copyright.copyrightText' setting appears more than once.", 1, 44, 57));
    }

    /// <summary>
    /// Verifies the example of RH0001-008 with a placeholder setting written twice: it is reported on the second
    /// <c>"company"</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task PlaceholderSettingWrittenTwiceIsReportedOnSecondName()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// {company}", "company": "A", "company": "B" } }""",
                                  InvalidConfiguration("The 'copyright.company' setting appears more than once.", 1, 68, 75));
    }

    /// <summary>
    /// Verifies that a non-ASCII character before a repeated setting does not shift the location of its diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-002")]
    [Requirement("RH0001-008")]
    public async Task NonAsciiCharacterBeforeRepeatedSettingDoesNotShiftLocation()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// © {company}", "company": "A", "company": "B" } }""",
                                  InvalidConfiguration("The 'copyright.company' setting appears more than once.", 1, 70, 77));
    }

    /// <summary>
    /// Verifies the example of RH0001-009 with <c>copyrightText</c> first written as a number: the first occurrence is
    /// validated and leaves the setting without a value, and the later string is reported as repeated
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    [Requirement("RH0001-009")]
    public async Task InvalidFirstCopyrightTextLeavesSettingWithoutValue()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": 1, "copyrightText": "// A" } }""",
                                  InvalidConfiguration("The 'copyright.copyrightText' setting is required and must not be empty.", 1, 16),
                                  InvalidConfiguration("The 'copyright.copyrightText' setting must be a string.", 1, 35),
                                  InvalidConfiguration("The 'copyright.copyrightText' setting appears more than once.", 1, 39, 52));
    }

    /// <summary>
    /// Verifies the example of RH0001-009 with the <c>naming</c> setting first written as a string: the first
    /// occurrence is validated, and the later array is reported as repeated
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    [Requirement("RH0001-009")]
    public async Task InvalidFirstNamingSettingIsValidatedNextToLaterValidValue()
    {
        await VerifyConfiguration("""{ "naming": { "allowedNamespaceDeclarations": "B", "allowedNamespaceDeclarations": ["B"] } }""",
                                  InvalidConfiguration("The 'naming.allowedNamespaceDeclarations' setting must be a JSON array.", 1, 48),
                                  InvalidConfiguration("The 'naming.allowedNamespaceDeclarations' setting appears more than once.", 1, 53, 81));
    }

    /// <summary>
    /// Verifies the example of RH0001-008 with the <c>design</c> section written twice in the root object: it is
    /// reported on the second <c>"design"</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task DesignSectionWrittenTwiceIsReportedOnSecondName()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodLines": 40 }, "design": { "maximumTypeLines": 400 } }""",
                                  InvalidConfiguration("The 'design' section appears more than once.", 1, 44, 50));
    }

    /// <summary>
    /// Verifies that the <c>naming</c> section written twice in the root object is reported on the second
    /// <c>"naming"</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task NamingSectionWrittenTwiceIsReportedOnSecondName()
    {
        await VerifyConfiguration("""{ "naming": { "allowedNamespaceDeclarations": ["A"] }, "naming": { "allowedNamespaceDeclarations": ["B"] } }""",
                                  InvalidConfiguration("The 'naming' section appears more than once.", 1, 57, 63));
    }

    /// <summary>
    /// Verifies that the <c>copyright</c> section written twice with the same valid text is reported on the second
    /// <c>"copyright"</c>, and nothing else
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task CopyrightSectionWrittenTwiceIsReportedOnSecondName()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// X" }, "copyright": { "copyrightText": "// X" } }""",
                                  InvalidConfiguration("The 'copyright' section appears more than once.", 1, 46, 55));
    }

    /// <summary>
    /// Verifies the example of RH0001-009 with the <c>copyright</c> section: the second section is not merged into the
    /// first, so the first section's placeholder has no matching setting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    [Requirement("RH0001-009")]
    public async Task LaterCopyrightSectionIsNotMergedIntoFirst()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// {company}" }, "copyright": { "company": "A" } }""",
                                  InvalidConfiguration("The placeholder 'company' used in 'copyright.copyrightText' has no matching setting in 'copyright'.",
                                                       1,
                                                       16),
                                  InvalidConfiguration("The 'copyright' section appears more than once.", 1, 54, 63));
    }

    /// <summary>
    /// Verifies that a section written three times is reported on the second and on the third occurrence
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task DesignSectionWrittenThreeTimesIsReportedOnEveryLaterName()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodLines": 40 }, "design": { "maximumMethodLines": 50 }, "design": { "maximumMethodLines": 80 } }""",
                                  InvalidConfiguration("The 'design' section appears more than once.", 1, 44, 50),
                                  InvalidConfiguration("The 'design' section appears more than once.", 1, 84, 90));
    }

    /// <summary>
    /// Verifies the example of RH0001-009 that a later <c>design</c> section is not read: its unknown setting is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-009")]
    public async Task UnknownSettingInLaterDesignSectionIsNotReported()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodLines": 40 }, "design": { "maximumMethodLines": 80, "maximumTypeLines": 400, "maximumFileLines": 900 } }""",
                                  InvalidConfiguration("The 'design' section appears more than once.", 1, 44, 50));
    }

    /// <summary>
    /// Verifies the example of RH0001-009 that a later <c>design</c> section that is not an object is reported only as
    /// a repeated section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-009")]
    public async Task LaterDesignSectionThatIsNotObjectIsReportedOnlyAsRepeated()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodLines": 40 }, "design": 1 }""",
                                  InvalidConfiguration("The 'design' section appears more than once.", 1, 44, 50));
    }

    /// <summary>
    /// Verifies the example of RH0001-009 that a setting repeated inside a later section is not reported, because the
    /// later section is not read
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-009")]
    public async Task SettingRepeatedInsideLaterSectionIsNotReported()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodLines": 40 }, "design": { "maximumTypeLines": 1, "maximumTypeLines": 2 } }""",
                                  InvalidConfiguration("The 'design' section appears more than once.", 1, 44, 50));
    }

    /// <summary>
    /// Verifies that a later <c>naming</c> section is not read: its unknown setting and its value of the wrong type are
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-009")]
    public async Task ProblemsInLaterNamingSectionAreNotReported()
    {
        await VerifyConfiguration("""{ "naming": { "allowedNamespaceDeclarations": ["A"] }, "naming": { "x": 1, "allowedNamespaceDeclarations": "B" } }""",
                                  InvalidConfiguration("The 'naming' section appears more than once.", 1, 57, 63));
    }

    /// <summary>
    /// Verifies that a later <c>copyright</c> section is not read: its value of the wrong type and its reserved setting
    /// are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-009")]
    public async Task ProblemsInLaterCopyrightSectionAreNotReported()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// A" }, "copyright": { "copyrightText": 1, "fileName": "x" } }""",
                                  InvalidConfiguration("The 'copyright' section appears more than once.", 1, 46, 55));
    }

    /// <summary>
    /// Verifies the example of RH0001-009 with a first section that is not an object: it is still reported, and the
    /// later object is reported as repeated, for every known section
    /// </summary>
    /// <param name="sectionName">Name of the section</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    [Requirement("RH0001-009")]
    [DataRow("design")]
    [DataRow("naming")]
    [DataRow("copyright")]
    public async Task FirstSectionThatIsNotObjectIsReportedNextToLaterObject(string sectionName)
    {
        var length = sectionName.Length;

        await VerifyConfiguration($$"""{ "{{sectionName}}": 1, "{{sectionName}}": { } }""",
                                  InvalidConfiguration($"The '{sectionName}' section must be a JSON object.", 1, 7 + length),
                                  InvalidConfiguration($"The '{sectionName}' section appears more than once.", 1, 11 + length, 11 + length + length));
    }

    /// <summary>
    /// Verifies that a setting repeated on lines of its own is reported on the line and column of its second name, with
    /// LF and with CRLF line endings
    /// </summary>
    /// <param name="endOfLine">Line ending of the configuration file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SettingRepeatedOnLaterLineIsReportedOnThatLine(string endOfLine)
    {
        var configuration = string.Join(endOfLine,
                                        "{",
                                        "  \"design\": {",
                                        "    \"maximumMethodLines\": 40,",
                                        "    \"maximumMethodLines\": 80",
                                        "  }",
                                        "}",
                                        string.Empty);

        await VerifyConfiguration(configuration, InvalidConfiguration("The 'design.maximumMethodLines' setting appears more than once.", 4, 6, 24));
    }

    /// <summary>
    /// Verifies that the same name in two different objects is not a repeated name: <c>design</c> as a placeholder
    /// setting in <c>copyright</c> and as a section in the root object
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task SameNameInDifferentObjectsIsNotRepeated()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// {design}", "design": "A" }, "design": { "maximumMethodLines": 40 } }""");
    }

    /// <summary>
    /// Verifies the example of RH0001-008 with an unknown setting written twice: it is reported as unknown on each
    /// occurrence, and not as repeated, in the <c>naming</c> and in the <c>design</c> section
    /// </summary>
    /// <param name="sectionName">Name of the section</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    [DataRow("naming")]
    [DataRow("design")]
    public async Task UnknownSettingWrittenTwiceIsReportedOnlyAsUnknown(string sectionName)
    {
        var length = sectionName.Length;

        await VerifyConfiguration($$"""{ "{{sectionName}}": { "x": 1, "x": 2 } }""",
                                  InvalidConfiguration($"Unknown configuration setting '{sectionName}.x'.", 1, 10 + length),
                                  InvalidConfiguration($"Unknown configuration setting '{sectionName}.x'.", 1, 18 + length));
    }

    /// <summary>
    /// Verifies the example of RH0001-008 with an unknown section written twice: it is reported as unknown on each
    /// occurrence, and not as repeated
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task UnknownSectionWrittenTwiceIsReportedOnlyAsUnknown()
    {
        await VerifyConfiguration("""{ "Copyright": { }, "Copyright": { } }""",
                                  InvalidConfiguration("Unknown configuration section 'Copyright'.", 1, 4),
                                  InvalidConfiguration("Unknown configuration section 'Copyright'.", 1, 22));
    }

    /// <summary>
    /// Verifies the example of RH0001-008 that names are compared case-sensitively: a name that differs from a known
    /// setting only in case is reported only as unknown
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task SettingNameDifferingInCaseIsNotRepeated()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodLines": 40, "MaximumMethodLines": 80 } }""",
                                  InvalidConfiguration("Unknown configuration setting 'design.MaximumMethodLines'.", 1, 42));
    }

    /// <summary>
    /// Verifies the example of RH0001-008 that placeholder settings differing only in case are two settings, so the
    /// configuration is valid
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task PlaceholderSettingsDifferingInCaseAreValid()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// {company}", "company": "A", "Company": "B" } }""");
    }

    /// <summary>
    /// Verifies the example of RH0001-008 that an entry repeated inside an array is not a repeated name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task RepeatedArrayEntryIsValid()
    {
        await VerifyConfiguration("""{ "naming": { "allowedNamespaceDeclarations": ["A", "A"] } }""");
    }

    /// <summary>
    /// Verifies the example of RH0001-008 that the reserved <c>fileName</c> written twice is reported as reserved on
    /// each occurrence, and not as repeated
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task ReservedFileNameWrittenTwiceIsReportedOnlyAsReserved()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// {company} {fileName}", "company": "A", "fileName": "x", "fileName": "y" } }""",
                                  InvalidConfiguration("The 'copyright.fileName' setting is reserved and must not be configured.", 1, 79),
                                  InvalidConfiguration("The 'copyright.fileName' setting is reserved and must not be configured.", 1, 96));
    }

    /// <summary>
    /// Verifies the example of RH0001-008 that a name repeated inside an unknown section is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task NameRepeatedInsideUnknownSectionIsNotReported()
    {
        await VerifyConfiguration("""{ "Copyright": { "x": 1, "x": 2 } }""",
                                  InvalidConfiguration("Unknown configuration section 'Copyright'.", 1, 4));
    }

    /// <summary>
    /// Verifies the example of RH0001-008 that a name repeated inside a value of the wrong type is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task NameRepeatedInsideWrongTypedValueIsNotReported()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// {company}", "company": { "x": 1, "x": 2 } } }""",
                                  InvalidConfiguration("The placeholder 'company' used in 'copyright.copyrightText' has no matching setting in 'copyright'.",
                                                       1,
                                                       16),
                                  InvalidConfiguration("The 'copyright.company' setting must be a string.", 1, 62));
    }

    /// <summary>
    /// Verifies the example of RH0001-008 that a name repeated inside an array entry is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task NameRepeatedInsideArrayEntryIsNotReported()
    {
        await VerifyConfiguration("""{ "naming": { "allowedNamespaceDeclarations": ["A", { "x": 1, "x": 2 }] } }""",
                                  InvalidConfiguration("Entries in 'naming.allowedNamespaceDeclarations' must be strings.", 1, 53));
    }

    #endregion // Tests

    #region Tests — unpaired surrogate escapes (RH0001-010)

    /// <summary>
    /// Verifies the first example of RH0001-010: an unpaired high-surrogate escape in a namespace entry is invalid JSON
    /// syntax, reported once and zero-length at the backslash that starts the escape
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    [Requirement("RH0001-010")]
    public async Task UnpairedHighSurrogateEscapeInNamespaceEntryIsInvalidJson()
    {
        await VerifyConfiguration("""{ "naming": { "allowedNamespaceDeclarations": ["\uD800"] } }""", InvalidJsonAt(1, 49));
    }

    /// <summary>
    /// Verifies that a lone surrogate escape of every kind, at both edges of the surrogate range and in every case of
    /// its hexadecimal digits, is invalid JSON syntax at the backslash that starts it
    /// </summary>
    /// <param name="entry">Content of the only namespace entry, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    [DataRow("""\uDC00""")]
    [DataRow("""\ud800""")]
    [DataRow("""\uDbFf""")]
    [DataRow("""\uDBFF""")]
    [DataRow("""\uDFFF""")]
    public async Task LoneSurrogateEscapeIsInvalidJson(string entry)
    {
        await VerifyConfiguration(NamespaceEntry(entry), InvalidJsonAt(1, 49));
    }

    /// <summary>
    /// Verifies that the column of an unpaired surrogate escape counts the text before it in its string in UTF-16 code
    /// units: one for an ASCII or a non-ASCII character, two for a raw character outside the Basic Multilingual Plane,
    /// and one per character of a paired escape
    /// </summary>
    /// <param name="entry">Content of the only namespace entry, with its JSON escapes</param>
    /// <param name="column">Column of the backslash that starts the unpaired escape</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    [DataRow("""A\uD800B""", 50)]
    [DataRow("""Ä\uD800""", 50)]
    [DataRow("""😀\uD800""", 51)]
    [DataRow("""𐀀\uD800""", 51)]
    [DataRow("""\uD83D\uDE00\uD800""", 61)]
    public async Task TextBeforeUnpairedSurrogateEscapeShiftsLocationByCharacters(string entry, int column)
    {
        await VerifyConfiguration(NamespaceEntry(entry), InvalidJsonAt(1, column));
    }

    /// <summary>
    /// Verifies that only the first unpaired surrogate escape is reported when what directly follows a high-surrogate
    /// escape is not a low-surrogate escape: a low before a high, a high before another high, the escape of a
    /// character outside the surrogate range, an escaped backslash, or a low-surrogate escape in the next string
    /// </summary>
    /// <param name="entries">Content between the quotes of the namespace entries, with their JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    [DataRow("""\uDC00\uD800""")]
    [DataRow("""\uD800\uD800\uDC00""")]
    [DataRow("""\uD800\u0041""")]
    [DataRow("""\uD800\\uDC00""")]
    [DataRow("""\uD800\uE000""")]
    [DataRow("""\uD800", "\uDC00""")]
    public async Task FirstUnpairedSurrogateEscapeIsReportedOnce(string entries)
    {
        await VerifyConfiguration(NamespaceEntry(entries), InvalidJsonAt(1, 49));
    }

    /// <summary>
    /// Verifies the backslash-parity example of RH0001-010: after an escaped backslash, a further backslash starts an
    /// unpaired surrogate escape, reported at that third backslash
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task EscapeAfterEscapedBackslashIsUnpairedSurrogateEscape()
    {
        await VerifyConfiguration(NamespaceEntry("""\\\uD800"""), InvalidJsonAt(1, 51));
    }

    /// <summary>
    /// Verifies the valid side of every boundary of RH0001-010: paired escapes in every case, the pair of the last high
    /// and the last low surrogate, escapes just outside the surrogate range, a raw character outside the Basic
    /// Multilingual Plane, and escaped backslashes followed by the characters <c>uD800</c>
    /// </summary>
    /// <param name="entries">Content between the quotes of the namespace entries, with their JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    [DataRow("""\uD83D\uDE00""")]
    [DataRow("""\ud83d\ude00""")]
    [DataRow("""\uDbFf\uDc00""")]
    [DataRow("""\uDBFF\uDFFF""")]
    [DataRow("""\uD7FF", "\uE000""")]
    [DataRow("""😀""")]
    [DataRow("""\\uD800""")]
    [DataRow("""\\\\uD800""")]
    public async Task NamespaceEntryWithoutUnpairedSurrogateEscapeIsValid(string entries)
    {
        await VerifyConfiguration(NamespaceEntry(entries));
    }

    /// <summary>
    /// Verifies the example of RH0001-010 that an unpaired surrogate escape in a setting name is reported as invalid
    /// JSON syntax, not as an unknown setting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInSettingNameIsInvalidJson()
    {
        await VerifyConfiguration("""{ "naming": { "x\uD800": 1 } }""", InvalidJsonAt(1, 17));
    }

    /// <summary>
    /// Verifies that an unpaired surrogate escape in a section name is reported as invalid JSON syntax, not as an
    /// unknown section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInSectionNameIsInvalidJson()
    {
        await VerifyConfiguration("""{ "\uD800": 1 }""", InvalidJsonAt(1, 4));
    }

    /// <summary>
    /// Verifies the example of RH0001-010 that an unpaired surrogate escape in the copyright text is invalid JSON syntax
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInCopyrightTextIsInvalidJson()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// \uD800" } }""", InvalidJsonAt(1, 39));
    }

    /// <summary>
    /// Verifies that an unpaired surrogate escape in a placeholder value is invalid JSON syntax
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInPlaceholderValueIsInvalidJson()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// {company}", "company": "\uD800" } }""", InvalidJsonAt(1, 63));
    }

    /// <summary>
    /// Verifies the example of RH0001-010 that an unpaired surrogate escape in a name inside an unknown section is
    /// reported as invalid JSON syntax, and neither unknown section is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInsideUnknownSectionIsInvalidJson()
    {
        await VerifyConfiguration("""{ "layout": 1, "Copyright": { "\ud800": 1 } }""", InvalidJsonAt(1, 32));
    }

    /// <summary>
    /// Verifies the example of RH0001-010 that an unpaired surrogate escape in the value of an unknown section is
    /// reported as invalid JSON syntax, not as an unknown section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInUnknownSectionValueIsInvalidJson()
    {
        await VerifyConfiguration("""{ "Copyright": "\uD800" }""", InvalidJsonAt(1, 17));
    }

    /// <summary>
    /// Verifies the example of RH0001-010 that an unpaired surrogate escape in a value of the wrong type is reported as
    /// invalid JSON syntax, not as a setting that must be a whole number
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInWrongTypedLimitIsInvalidJson()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodLines": "\uD800" } }""", InvalidJsonAt(1, 38));
    }

    /// <summary>
    /// Verifies that an unpaired surrogate escape inside an object where a placeholder string is expected is reported
    /// as invalid JSON syntax, not as a placeholder without a setting or a setting of the wrong type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInsideWrongTypedPlaceholderIsInvalidJson()
    {
        await VerifyConfiguration("""{ "copyright": { "copyrightText": "// {company}", "company": { "x": "\uD800" } } }""", InvalidJsonAt(1, 70));
    }

    /// <summary>
    /// Verifies that an unpaired surrogate escape inside a namespace entry that is not a string is reported as invalid
    /// JSON syntax, not as an entry that must be a string
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInsideNonStringNamespaceEntryIsInvalidJson()
    {
        await VerifyConfiguration("""{ "naming": { "allowedNamespaceDeclarations": ["A", { "x": "\uD800" }] } }""", InvalidJsonAt(1, 61));
    }

    /// <summary>
    /// Verifies the example of RH0001-010 that an unpaired surrogate escape in an entry of a root array is reported as
    /// invalid JSON syntax, not as a root that must be an object
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInRootArrayIsInvalidJson()
    {
        await VerifyConfiguration("""[ "\uD800" ]""", InvalidJsonAt(1, 4));
    }

    /// <summary>
    /// Verifies the example of RH0001-010 that an unpaired surrogate escape in a root value that is a string is reported
    /// as invalid JSON syntax at the backslash, not as a root that must be an object
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInRootStringIsInvalidJson()
    {
        await VerifyConfiguration("""
                                  "\uD800"
                                  """,
                                  InvalidJsonAt(1, 2));
    }

    /// <summary>
    /// Verifies the example of RH0001-010 that an unpaired surrogate escape in an occurrence of a setting that
    /// RH0001-009 ignores is reported as invalid JSON syntax, not as a repeated setting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInRepeatedSettingIsInvalidJson()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodLines": 40, "maximumMethodLines": "\uD800" } }""", InvalidJsonAt(1, 64));
    }

    /// <summary>
    /// Verifies that an unpaired surrogate escape in an occurrence of a section that RH0001-009 ignores is reported as
    /// invalid JSON syntax, not as a repeated section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInRepeatedSectionIsInvalidJson()
    {
        await VerifyConfiguration("""{ "naming": { }, "naming": { "x": "\uD800" } }""", InvalidJsonAt(1, 36));
    }

    /// <summary>
    /// Verifies the example of RH0001-010 that an unpaired surrogate escape nested inside an unknown section after a
    /// valid section is reported as invalid JSON syntax, not as an unknown section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeNestedInUnknownSectionAfterValidSectionIsInvalidJson()
    {
        await VerifyConfiguration("""{ "design": { "maximumMethodLines": 40 }, "Copyright": [ { "a": "\uD800" } ] }""", InvalidJsonAt(1, 66));
    }

    /// <summary>
    /// Verifies the example of RH0001-010 that a syntax error after an unpaired surrogate escape is reported at the
    /// syntax error, not at the escape
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    [Requirement("RH0001-010")]
    public async Task SyntaxErrorAfterUnpairedSurrogateEscapeIsReportedAtSyntaxError()
    {
        await VerifyConfiguration("""{ "Copyright": "\uD800",, }""", InvalidJsonAt(1, 25));
    }

    /// <summary>
    /// Verifies the example of RH0001-010 that a syntax error before an unpaired surrogate escape is reported at the
    /// syntax error
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-003")]
    [Requirement("RH0001-010")]
    public async Task SyntaxErrorBeforeUnpairedSurrogateEscapeIsReportedAtSyntaxError()
    {
        await VerifyConfiguration("""{ "layout": 1,, "Copyright": "\uD800" }""", InvalidJsonAt(1, 15));
    }

    /// <summary>
    /// Verifies that an unpaired surrogate escape on a later line is reported on that line, at its character position
    /// after a non-ASCII character, with LF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeOnLaterLineIsReportedOnThatLine()
    {
        await VerifyConfiguration("{\n  \"naming\": {\n    \"allowedNamespaceDeclarations\": [ \"Ä\", \"\\uD800\" ]\n  }\n}\n", InvalidJsonAt(3, 45));
    }

    /// <summary>
    /// Verifies that an unpaired surrogate escape on a later line is reported on that line, at its character position
    /// after a non-ASCII character, with CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeOnLaterLineWithCarriageReturnLineFeedIsReportedOnThatLine()
    {
        await VerifyConfiguration("{\r\n  \"naming\": {\r\n    \"allowedNamespaceDeclarations\": [ \"Ä\", \"\\uD800\" ]\r\n  }\r\n}\r\n",
                                  InvalidJsonAt(3, 45));
    }

    /// <summary>
    /// Verifies the examples of RH0001-010 that a paired escape and an escaped backslash followed by <c>uD800</c> hold
    /// no unpaired surrogate escape, so the file is validated and the unknown section is reported
    /// </summary>
    /// <param name="configuration">Text of the configuration file, with its JSON escapes</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    [DataRow("""{ "Copyright": "\uD83D\uDE00" }""")]
    [DataRow("""{ "Copyright": "\\uD800" }""")]
    public async Task UnknownSectionWithoutUnpairedSurrogateEscapeIsReported(string configuration)
    {
        await VerifyConfiguration(configuration, InvalidConfiguration("Unknown configuration section 'Copyright'.", 1, 4));
    }

    #endregion // Tests — unpaired surrogate escapes (RH0001-010)

    #region Tests — formatting section (RH0001-011)

    /// <summary>
    /// Verifies the valid examples of RH0001-011: a <c>formatting</c> section with a maximum line length, at both ends of the
    /// range, and an empty <c>formatting</c> section
    /// </summary>
    /// <param name="configuration">Text of <c>reihitsu.json</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    [Requirement("RH0001-011")]
    [DataRow("""{ "formatting": { "maximumLineLength": 120 } }""")]
    [DataRow("""{ "formatting": { "maximumLineLength": 1 } }""")]
    [DataRow("""{ "formatting": { "maximumLineLength": 2147483647 } }""")]
    [DataRow("""{ "formatting": { } }""")]
    public async Task FormattingSectionWithValidMaximumLineLengthIsValid(string configuration)
    {
        await VerifyConfiguration(configuration);
    }

    /// <summary>
    /// Verifies that a <c>formatting</c> section next to every other section is valid
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    [Requirement("RH0001-011")]
    public async Task FormattingSectionNextToOtherSectionsIsValid()
    {
        const string configuration = """
                                     {
                                       "naming": { "allowedNamespaceDeclarations": [ "TestNamespace" ] },
                                       "formatting": { "maximumLineLength": 120 },
                                       "copyright": { "copyrightText": "// Copyright (c) {company}.", "company": "Example" },
                                       "design": { "maximumMethodLines": 60 }
                                     }
                                     """;

        await VerifyConfiguration(configuration);
    }

    /// <summary>
    /// Verifies the invalid example of RH0001-011: an invalid value reported on the value and an unknown setting reported on
    /// its property name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-002")]
    [Requirement("RH0001-011")]
    public async Task InvalidMaximumLineLengthAndUnknownFormattingSettingAreReported()
    {
        await VerifyConfiguration("""{ "formatting": { "maximumLineLength": 0, "maximumLineWidth": 120 } }""",
                                  InvalidConfiguration("The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       40),
                                  InvalidConfiguration("Unknown configuration setting 'formatting.maximumLineWidth'.", 1, 44));
    }

    /// <summary>
    /// Verifies that a <c>maximumLineLength</c> below 1 or above 2147483647 is reported on the value
    /// </summary>
    /// <param name="value">Invalid value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-011")]
    [DataRow("0")]
    [DataRow("-1")]
    [DataRow("2147483648")]
    public async Task MaximumLineLengthOutsideTheRangeIsReported(string value)
    {
        await VerifyInvalidMaximumLineLength(value);
    }

    /// <summary>
    /// Verifies that a <c>maximumLineLength</c> written with a fraction or an exponent is reported on the value, also
    /// when it is a whole number
    /// </summary>
    /// <param name="value">Invalid value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-011")]
    [DataRow("2.5")]
    [DataRow("120.0")]
    [DataRow("150.0")]
    [DataRow("1e2")]
    [DataRow("1E2")]
    [DataRow("1.2e2")]
    public async Task MaximumLineLengthWithAFractionOrAnExponentIsReported(string value)
    {
        await VerifyInvalidMaximumLineLength(value);
    }

    /// <summary>
    /// Verifies that a <c>maximumLineLength</c> that is not a JSON number is reported on the value
    /// </summary>
    /// <param name="value">Invalid value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-011")]
    [DataRow("null")]
    [DataRow("true")]
    [DataRow("[ 120 ]")]
    [DataRow("{ }")]
    public async Task MaximumLineLengthOtherThanANumberIsReported(string value)
    {
        await VerifyInvalidMaximumLineLength(value);
    }

    /// <summary>
    /// Verifies that a string value of <c>maximumLineLength</c> is reported, also one that holds a valid number, located on
    /// the text of the string
    /// </summary>
    /// <param name="value">Text of the string value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-011")]
    [DataRow("120")]
    [DataRow("wide")]
    public async Task StringMaximumLineLengthIsReported(string value)
    {
        await VerifyConfiguration($$"""{ "formatting": { "maximumLineLength": "{{value}}" } }""",
                                  InvalidConfiguration("The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       41));
    }

    /// <summary>
    /// Verifies that a setting the <c>formatting</c> section does not know is reported on its property name, also one that
    /// differs from <c>maximumLineLength</c> only in letter case and one that belongs to another section
    /// </summary>
    /// <param name="settingName">Name of the unknown setting</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-011")]
    [DataRow("maximumLineWidth")]
    [DataRow("MaximumLineLength")]
    [DataRow("maximumMethodLines")]
    public async Task UnknownFormattingSettingIsReported(string settingName)
    {
        await VerifyConfiguration($$"""{ "formatting": { "{{settingName}}": 120 } }""",
                                  InvalidConfiguration($"Unknown configuration setting 'formatting.{settingName}'.", 1, 20));
    }

    /// <summary>
    /// Verifies that a <c>formatting</c> section whose value is not an object is reported on the value
    /// </summary>
    /// <param name="value">Value of the section</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    [DataRow("150")]
    [DataRow("1")]
    [DataRow("[ ]")]
    [DataRow("null")]
    public async Task FormattingSectionMustBeObject(string value)
    {
        await VerifyConfiguration($$"""{ "formatting": {{value}} }""",
                                  InvalidConfiguration("The 'formatting' section must be a JSON object.", 1, 17));
    }

    /// <summary>
    /// Verifies that the root property <c>formatting</c>, now a known section, is reported as a section that is not an
    /// object rather than as an unknown section when its value is a number and only white space follows the root object
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    public async Task FormattingSectionThatIsNumberIsReportedAsNotObjectWhenOnlyWhiteSpaceFollowsRootObject()
    {
        await VerifyConfiguration("{ \"formatting\": 1 }\n  \n", InvalidConfiguration("The 'formatting' section must be a JSON object.", 1, 17));
    }

    /// <summary>
    /// Verifies that section names are case-sensitive: <c>Formatting</c> is an unknown section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-004")]
    public async Task FormattingSectionNameDifferingInCaseIsUnknownSection()
    {
        await VerifyConfiguration("""{ "Formatting": { "maximumLineLength": 120 } }""",
                                  InvalidConfiguration("Unknown configuration section 'Formatting'.", 1, 4));
    }

    /// <summary>
    /// Verifies the example of RH0001-011 and RH0001-009: <c>maximumLineLength</c> written twice is reported on the second
    /// property name, and the invalid value of the second occurrence is not validated
    /// </summary>
    /// <param name="secondValue">Value of the second occurrence</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    [Requirement("RH0001-009")]
    [DataRow("100")]
    [DataRow("0")]
    public async Task MaximumLineLengthWrittenTwiceIsReportedOnSecondName(string secondValue)
    {
        await VerifyConfiguration($$"""{ "formatting": { "maximumLineLength": 120, "maximumLineLength": {{secondValue}} } }""",
                                  InvalidConfiguration("The 'formatting.maximumLineLength' setting appears more than once.", 1, 46, 63));
    }

    /// <summary>
    /// Verifies that an invalid first occurrence of <c>maximumLineLength</c> is validated next to a later valid one, and
    /// the later one is reported as repeated
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    [Requirement("RH0001-009")]
    public async Task InvalidFirstMaximumLineLengthIsValidatedNextToLaterValidValue()
    {
        await VerifyConfiguration("""{ "formatting": { "maximumLineLength": 0, "maximumLineLength": 120 } }""",
                                  InvalidConfiguration("The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       40),
                                  InvalidConfiguration("The 'formatting.maximumLineLength' setting appears more than once.", 1, 44, 61));
    }

    /// <summary>
    /// Verifies that a second setting name written with a JSON escape that decodes to <c>maximumLineLength</c> is a repeated
    /// setting, reported over the name as it is written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task MaximumLineLengthWrittenWithJsonEscapeIsRepeatedSetting()
    {
        await VerifyConfiguration("""{ "formatting": { "maximumLineLength": 120, "maximumLineLengt\u0068": 100 } }""",
                                  InvalidConfiguration("The 'formatting.maximumLineLength' setting appears more than once.", 1, 46, 68));
    }

    /// <summary>
    /// Verifies that a section name written with a JSON escape that decodes to <c>formatting</c> is the <c>formatting</c>
    /// section, whose setting is validated
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-011")]
    public async Task FormattingSectionNameWrittenWithJsonEscapeIsFormattingSection()
    {
        await VerifyConfiguration("""{ "formattin\u0067": { "maximumLineLength": 0 } }""",
                                  InvalidConfiguration("The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       45));
    }

    /// <summary>
    /// Verifies that the <c>formatting</c> section written twice is reported on the second <c>"formatting"</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-008")]
    public async Task FormattingSectionWrittenTwiceIsReportedOnSecondName()
    {
        await VerifyConfiguration("""{ "formatting": { }, "formatting": { } }""",
                                  InvalidConfiguration("The 'formatting' section appears more than once.", 1, 23, 33));
    }

    /// <summary>
    /// Verifies that a later <c>formatting</c> section is not read: its unknown setting and its invalid value are not
    /// reported, only the repeated section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-009")]
    public async Task ProblemsInLaterFormattingSectionAreNotReported()
    {
        await VerifyConfiguration("""{ "formatting": { "maximumLineLength": 120 }, "formatting": { "maximumLineWidth": 1, "maximumLineLength": 0 } }""",
                                  InvalidConfiguration("The 'formatting' section appears more than once.", 1, 48, 58));
    }

    /// <summary>
    /// Verifies that an unpaired surrogate escape in the value of <c>maximumLineLength</c> is reported as invalid JSON syntax
    /// at the escape, not as an invalid value
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH0001-010")]
    public async Task UnpairedSurrogateEscapeInMaximumLineLengthIsInvalidJson()
    {
        await VerifyConfiguration("""{ "formatting": { "maximumLineLength": "\uD800" } }""", InvalidJsonAt(1, 41));
    }

    #endregion // Tests — formatting section (RH0001-011)

    #region Methods

    /// <summary>
    /// Zero-length invalid JSON syntax diagnostic
    /// </summary>
    /// <param name="line">Line</param>
    /// <param name="column">Column</param>
    /// <returns>Diagnostic</returns>
    private static DiagnosticResult InvalidJsonAt(int line, int column)
    {
        return Diagnostic(RH0001ConfigurationFileMustBeValidAnalyzer.DiagnosticId).WithSpan("reihitsu.json", line, column, line, column)
                                                                                  .WithMessage(string.Format(MessageFormat,
                                                                                                             "The configuration file contains invalid JSON syntax."));
    }

    /// <summary>
    /// Creates a configuration whose <c>naming.allowedNamespaceDeclarations</c> array holds the given text between one
    /// pair of quotes, so the namespace entries start at column 49
    /// </summary>
    /// <param name="entries">Text between the quotes, with its JSON escapes</param>
    /// <returns>Text of the configuration file</returns>
    private static string NamespaceEntry(string entries)
    {
        return $$"""{ "naming": { "allowedNamespaceDeclarations": ["{{entries}}"] } }""";
    }

    /// <summary>
    /// Creates a configuration that holds only a <c>copyright</c> section with the given text and, when it is given, the value
    /// of the placeholder <c>{company}</c>
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <param name="company">Value of the placeholder, with its JSON escapes, or <see langword="null"/> for no setting</param>
    /// <returns>Text of the configuration file</returns>
    private static string CopyrightSection(string copyrightText, string company = null)
    {
        return company == null
                   ? $$"""{ "copyright": { "copyrightText": "{{copyrightText}}" } }"""
                   : $$"""{ "copyright": { "copyrightText": "{{copyrightText}}", "company": "{{company}}" } }""";
    }

    /// <summary>
    /// Creates a configuration with a copyright section
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <param name="settings">The other settings as <c>name=value</c>, with their JSON escapes, in the order to write them in</param>
    /// <returns>Configuration</returns>
    private static string CopyrightSectionWithSettings(string copyrightText, IEnumerable<string> settings)
    {
        var properties = settings.Select(static setting => setting.Split('=', 2))
                                 .Select(static setting => $""", "{setting[0]}": "{setting[1]}" """);

        return $$"""{ "copyright": { "copyrightText": "{{copyrightText}}"{{string.Concat(properties)}} } }""";
    }

    /// <summary>
    /// Diagnostic of a header that is no comment header, on a <c>copyright</c> section that starts at column 16 of the first line
    /// </summary>
    /// <returns>Diagnostic</returns>
    private static DiagnosticResult NoCommentHeader()
    {
        return InvalidConfiguration("The 'copyright.copyrightText' setting must be a comment header that uses either '//' line comments or '/* */' block comments.",
                                    1,
                                    16);
    }

    /// <summary>
    /// Invalid configuration diagnostic
    /// </summary>
    /// <param name="message">Message</param>
    /// <param name="line">Line</param>
    /// <param name="column">Column</param>
    /// <returns>Diagnostic</returns>
    private static DiagnosticResult InvalidConfiguration(string message, int line, int column)
    {
        return InvalidConfiguration("reihitsu.json", message, line, column);
    }

    /// <summary>
    /// Invalid configuration diagnostic located over a span on one line
    /// </summary>
    /// <param name="message">Message</param>
    /// <param name="line">Line</param>
    /// <param name="column">Column of the first character</param>
    /// <param name="endColumn">Column after the last character</param>
    /// <returns>Diagnostic</returns>
    private static DiagnosticResult InvalidConfiguration(string message, int line, int column, int endColumn)
    {
        return Diagnostic(RH0001ConfigurationFileMustBeValidAnalyzer.DiagnosticId).WithSpan("reihitsu.json", line, column, line, endColumn)
                                                                                  .WithMessage(string.Format(MessageFormat, message));
    }

    /// <summary>
    /// Invalid configuration diagnostic
    /// </summary>
    /// <param name="configurationPath">Configuration path</param>
    /// <param name="message">Message</param>
    /// <param name="line">Line</param>
    /// <param name="column">Column</param>
    /// <returns>Diagnostic</returns>
    private static DiagnosticResult InvalidConfiguration(string configurationPath, string message, int line, int column)
    {
        return Diagnostic(RH0001ConfigurationFileMustBeValidAnalyzer.DiagnosticId).WithLocation(configurationPath, line, column)
                                                                                  .WithMessage(string.Format(MessageFormat, message));
    }

    /// <summary>
    /// Verifies a configuration with a copyright section, with its settings in the given and in the reversed order
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, with its JSON escapes</param>
    /// <param name="settings">The other settings as <c>name=value</c>, with their JSON escapes</param>
    /// <param name="expected">Expected diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyConfigurationInAnyOrderOfTheSettings(string copyrightText, string[] settings, params DiagnosticResult[] expected)
    {
        await VerifyConfiguration(CopyrightSectionWithSettings(copyrightText, settings), expected);
        await VerifyConfiguration(CopyrightSectionWithSettings(copyrightText, Enumerable.Reverse(settings)), expected);
    }

    /// <summary>
    /// Verifies the analyzer with the given text of <c>reihitsu.json</c>
    /// </summary>
    /// <param name="configuration">Text of the configuration file</param>
    /// <param name="expected">Expected diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyConfiguration(string configuration, params DiagnosticResult[] expected)
    {
        await Verify(TestCode, test => test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration)), expected);
    }

    /// <summary>
    /// Verifies that a value of <c>maximumMethodLines</c> is reported on the value
    /// </summary>
    /// <param name="value">Invalid value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyInvalidMaximumMethodLines(string value)
    {
        await VerifyConfiguration($$"""{ "design": { "maximumMethodLines": {{value}} } }""",
                                  InvalidConfiguration("The 'design.maximumMethodLines' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       37));
    }

    /// <summary>
    /// Verifies that a value of <c>maximumLineLength</c> is reported on the value
    /// </summary>
    /// <param name="value">Invalid value</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyInvalidMaximumLineLength(string value)
    {
        await VerifyConfiguration($$"""{ "formatting": { "maximumLineLength": {{value}} } }""",
                                  InvalidConfiguration("The 'formatting.maximumLineLength' setting must be a whole number from 1 to 2147483647.",
                                                       1,
                                                       40));
    }

    #endregion // Methods
}