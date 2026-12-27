using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Test methods for <see cref="RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer"/> and <see cref="RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests : BatchCodeFixTestsBase<RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer, RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider>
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

    /// <summary>
    /// Copyright text of the configuration that the specification examples use
    /// </summary>
    private const string SpecificationCopyrightText = "// <copyright file=\"{fileName}\" company=\"{company}\">\n// Copyright (c) {company}.\n// </copyright>";

    /// <summary>
    /// Copyright text of the specification examples whose configured header ends with a line break
    /// </summary>
    private const string SpecificationCopyrightTextEndingInLineBreak = SpecificationCopyrightText + "\n";

    /// <summary>
    /// Path of the file that the specification examples check
    /// </summary>
    private const string SpecificationFilePath = "/0/C.cs";

    /// <summary>
    /// The header that <see cref="SpecificationCopyrightText"/> gives for the file that the specification examples check
    /// </summary>
    private const string SpecificationHeader = "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>";

    /// <summary>
    /// Delimited header of the specification examples, which is also its configured copyright text
    /// </summary>
    private const string DelimitedHeader = "/* Copyright (c) Example. */";

    /// <summary>
    /// The <c>#!</c> line of the specification examples, without its line break
    /// </summary>
    private const string ShebangLine = "#!/usr/bin/env dotnet";

    /// <summary>
    /// The statement behind the <c>#!</c> line of the specification examples, without its line break
    /// </summary>
    private const string Statement = "System.Console.WriteLine();";

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Valid configured line comment header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    public async Task ValidConfiguredHeader()
    {
        const string testData = """
                                // <copyright file="Test0.cs" company="Example Software">
                                // Copyright (c) Example Software. All rights reserved.
                                // </copyright>
                                namespace TestNamespace
                                {
                                }
                                """;

        await Verify(testData,
                     test => test.TestState.AdditionalFiles.Add(("reihitsu.json", CreateCopyrightConfiguration("// <copyright file=\"{fileName}\" company=\"{companyName}\">\n// Copyright (c) {companyName}. All rights reserved.\n// </copyright>", ("companyName", "Example Software")))));
    }

    /// <summary>
    /// Valid configured header with additional placeholders
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    public async Task ValidConfiguredHeaderWithAdditionalPlaceholders()
    {
        const string testData = """
                                // <copyright file="Test0.cs" company="Example Software">
                                // Copyright (c) Example Software. All rights reserved.
                                // Licensed under the MIT license. See the LICENSE file in the project root for full license information.
                                // </copyright>
                                namespace TestNamespace
                                {
                                }
                                """;

        await Verify(testData,
                     test => test.TestState.AdditionalFiles.Add(("reihitsu.json", CreateCopyrightConfiguration("// <copyright file=\"{fileName}\" company=\"{companyName}\">\n// Copyright (c) {companyName}. All rights reserved.\n// Licensed under the {licenseName} license. See the {licenseFile} file in the project root for full license information.\n// </copyright>", ("companyName", "Example Software"), ("licenseName", "MIT"), ("licenseFile", "LICENSE")))));
    }

    /// <summary>
    /// Valid configured header with separator lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    public async Task ValidConfiguredHeaderWithSeparatorLines()
    {
        const string testData = """
                                // ----------------------------------------------------------------------
                                // <copyright file="Test0.cs" company="Example Software">
                                // Copyright (c) Example Software. All rights reserved.
                                // </copyright>
                                // ----------------------------------------------------------------------
                                namespace TestNamespace
                                {
                                }
                                """;

        await Verify(testData,
                     test => test.TestState.AdditionalFiles.Add(("reihitsu.json", CreateCopyrightConfiguration("// ----------------------------------------------------------------------\n// <copyright file=\"{fileName}\" company=\"{companyName}\">\n// Copyright (c) {companyName}. All rights reserved.\n// </copyright>\n// ----------------------------------------------------------------------", ("companyName", "Example Software")))));
    }

    /// <summary>
    /// Valid configured single line comment header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    public async Task ValidConfiguredHeaderWithSingleLineComment()
    {
        const string testData = """
                                // Copyright (c) Example Software. All rights reserved.
                                namespace TestNamespace
                                {
                                }
                                """;

        await Verify(testData,
                     test => test.TestState.AdditionalFiles.Add(("reihitsu.json", CreateCopyrightConfiguration("// Copyright (c) {companyName}. All rights reserved.", ("companyName", "Example Software")))));
    }

    /// <summary>
    /// Valid configured single line block comment header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    public async Task ValidConfiguredHeaderWithSingleLineBlockComment()
    {
        const string testData = """
                                /* Copyright (c) Example Software. All rights reserved. */
                                namespace TestNamespace
                                {
                                }
                                """;

        await Verify(testData,
                     test => test.TestState.AdditionalFiles.Add(("reihitsu.json", CreateCopyrightConfiguration("/* Copyright (c) {companyName}. All rights reserved. */", ("companyName", "Example Software")))));
    }

    /// <summary>
    /// Valid configured block comment header with asterisk lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    public async Task ValidConfiguredHeaderWithAsteriskBlockComment()
    {
        const string testData = """
                                /* <copyright file="Test0.cs" company="Example Software">
                                 * Copyright (c) Example Software. All rights reserved.
                                 * </copyright>
                                 */
                                namespace TestNamespace
                                {
                                }
                                """;

        await Verify(testData,
                     test => test.TestState.AdditionalFiles.Add(("reihitsu.json", CreateCopyrightConfiguration("/* <copyright file=\"{fileName}\" company=\"{companyName}\">\n * Copyright (c) {companyName}. All rights reserved.\n * </copyright>\n */", ("companyName", "Example Software")))));
    }

    /// <summary>
    /// Valid configured indented block comment header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    public async Task ValidConfiguredHeaderWithIndentedBlockComment()
    {
        const string testData = """
                                /*
                                  Copyright (c) Example Software. All rights reserved.
                                */
                                namespace TestNamespace
                                {
                                }
                                """;

        await Verify(testData,
                     test => test.TestState.AdditionalFiles.Add(("reihitsu.json", CreateCopyrightConfiguration("/*\n  Copyright (c) {companyName}. All rights reserved.\n*/", ("companyName", "Example Software")))));
    }

    /// <summary>
    /// Missing configured header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [Requirement("RH8402-004")]
    [Requirement("RH8402-005")]
    public async Task MissingConfiguredHeader()
    {
        const string fixedCode = """
                                 // Copyright (c) Example Software. All rights reserved.
                                 namespace TestNamespace
                                 {
                                 }
                                 """;

        await Verify(TestCode,
                     fixedCode,
                     test =>
                     {
                         var configuration = CreateCopyrightConfiguration("// Copyright (c) {companyName}. All rights reserved.",
                                                                          ("companyName", "Example Software"));

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.FixedState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.TestBehaviors |= TestBehaviors.SkipSuppressionCheck;
                     },
                     Diagnostic(RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.DiagnosticId).WithSpan(1, 1, 1, 1)
                                                                                                              .WithMessage(MessageFormat));
    }

    /// <summary>
    /// Mismatched configured header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task MismatchedConfiguredHeader()
    {
        const string testData = """
                                // <copyright file="Test0.cs" company="Other Company">
                                // Copyright (c) Other Company. All rights reserved.
                                // </copyright>
                                namespace TestNamespace
                                {
                                }
                                """;
        const string fixedCode = """
                                 // <copyright file="Test0.cs" company="Example Software">
                                 // Copyright (c) Example Software. All rights reserved.
                                 // </copyright>
                                 namespace TestNamespace
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedCode,
                     test =>
                     {
                         var configuration = CreateCopyrightConfiguration("// <copyright file=\"{fileName}\" company=\"{companyName}\">\n// Copyright (c) {companyName}. All rights reserved.\n// </copyright>",
                                                                          ("companyName", "Example Software"));

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.FixedState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.TestBehaviors |= TestBehaviors.SkipSuppressionCheck;
                     },
                     Diagnostic(RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.DiagnosticId).WithSpan(1, 1, 1, 1)
                                                                                                              .WithMessage(MessageFormat));
    }

    /// <summary>
    /// Mismatched block comment header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task MismatchedBlockCommentHeader()
    {
        const string testData = """
                                /* <copyright file="Test0.cs" company="Other Company">
                                 * Copyright (c) Other Company. All rights reserved.
                                 * </copyright>
                                 */
                                namespace TestNamespace
                                {
                                }
                                """;
        const string fixedCode = """
                                 /* <copyright file="Test0.cs" company="Example Software">
                                  * Copyright (c) Example Software. All rights reserved.
                                  * </copyright>
                                  */
                                 namespace TestNamespace
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedCode,
                     test =>
                     {
                         var configuration = CreateCopyrightConfiguration("/* <copyright file=\"{fileName}\" company=\"{companyName}\">\n * Copyright (c) {companyName}. All rights reserved.\n * </copyright>\n */",
                                                                          ("companyName", "Example Software"));

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.FixedState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.TestBehaviors |= TestBehaviors.SkipSuppressionCheck;
                     },
                     Diagnostic(RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.DiagnosticId).WithSpan(1, 1, 1, 1)
                                                                                                              .WithMessage(MessageFormat));
    }

    /// <summary>
    /// A leading comment that is not a copyright header is preserved when the header is inserted
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [Requirement("RH8402-004")]
    [Requirement("RH8402-005")]
    public async Task NonCopyrightLeadingCommentIsPreserved()
    {
        const string testData = """
                                // TODO: refactor this namespace
                                namespace TestNamespace
                                {
                                }
                                """;
        const string fixedCode = """
                                 // Copyright (c) Example Software. All rights reserved.
                                 // TODO: refactor this namespace
                                 namespace TestNamespace
                                 {
                                 }
                                 """;

        await Verify(testData,
                     fixedCode,
                     test =>
                     {
                         var configuration = CreateCopyrightConfiguration("// Copyright (c) {companyName}. All rights reserved.",
                                                                          ("companyName", "Example Software"));

                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.FixedState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.TestBehaviors |= TestBehaviors.SkipSuppressionCheck;
                     },
                     Diagnostic(RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.DiagnosticId).WithSpan(1, 1, 1, 1)
                                                                                                              .WithMessage(MessageFormat));
    }

    /// <summary>
    /// No configuration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-001")]
    public async Task NoConfiguration()
    {
        await Verify(TestCode);
    }

    /// <summary>
    /// Verifies that nothing is reported when the configuration has no copyright section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-001")]
    public async Task NoCopyrightSection()
    {
        await VerifySpecificationFile("namespace N;\n", "{}");
    }

    /// <summary>
    /// Verifies that nothing is reported when the configured copyright text is only white space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-001")]
    public async Task WhitespaceCopyrightText()
    {
        await VerifySpecificationFile("namespace N;\n", CreateCopyrightConfiguration("   ", ("company", "Example")));
    }

    /// <summary>
    /// Verifies that nothing is reported when the configuration has a problem, here a placeholder without a setting
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-001")]
    public async Task ConfigurationWithProblem()
    {
        await VerifySpecificationFile("namespace N;\n", CreateCopyrightConfiguration("// Copyright (c) {owner}."));
    }

    /// <summary>
    /// Verifies that nothing is reported when the configuration file holds content after its root object, which makes
    /// it invalid JSON
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-001")]
    public async Task ConfigurationWithContentAfterItsRootObject()
    {
        await VerifySpecificationFile("namespace N;\n", CreateSpecificationConfiguration() + " junk");
    }

    /// <summary>
    /// Verifies the example of RH0001-010 that nothing is reported when the copyright text holds an unpaired surrogate
    /// escape, which makes the configuration file invalid JSON
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-001")]
    [Requirement("RH0001-010")]
    public async Task ConfigurationWithUnpairedSurrogateEscapeInCopyrightText()
    {
        await VerifySpecificationFile("namespace N;\n", """{ "copyright": { "copyrightText": "// \uD800" } }""");
    }

    /// <summary>
    /// Verifies that nothing is reported when the <c>naming</c> section next to a valid <c>copyright</c> section holds an
    /// unpaired surrogate escape, which makes the configuration file invalid JSON (RH0001-010)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-001")]
    [Requirement("RH0001-010")]
    public async Task ConfigurationWithUnpairedSurrogateEscapeInNamingSection()
    {
        var configuration = CreateSpecificationConfiguration().TrimEnd()[..^1] + ",\"naming\":{\"allowedNamespaceDeclarations\":[\"\\uD800\"]}}";

        await VerifySpecificationFile("namespace N;\n", configuration);
    }

    /// <summary>
    /// Verifies that a valid <c>design</c> section next to the <c>copyright</c> section is no problem of the
    /// configuration, so a file without the header is still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-001")]
    public async Task ConfigurationWithValidDesignSection()
    {
        var configuration = CreateSpecificationConfiguration().TrimEnd()[..^1] + ",\"design\":{\"maximumMethodLines\":60,\"maximumTypeLines\":500}}";

        await VerifySpecificationFile("namespace N;\n", configuration, CreateSpecificationFileDiagnostic());
    }

    /// <summary>
    /// Verifies that nothing is reported when the <c>design</c> section next to the <c>copyright</c> section holds an
    /// invalid setting, which is a problem of the configuration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-001")]
    public async Task ConfigurationWithInvalidDesignSetting()
    {
        var configuration = CreateSpecificationConfiguration().TrimEnd()[..^1] + ",\"design\":{\"maximumMethodLines\":0}}";

        await VerifySpecificationFile("namespace N;\n", configuration);
    }

    /// <summary>
    /// Verifies that a file starting with the configured header, its placeholders and the file name filled in, is
    /// not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    public async Task SpecificationHeaderWithPlaceholders()
    {
        const string source = """
                              // <copyright file="C.cs" company="Example">
                              // Copyright (c) Example.
                              // </copyright>
                              namespace N;

                              class C
                              {
                              }
                              """;

        await VerifySpecificationFile(source, CreateSpecificationConfiguration());
    }

    /// <summary>
    /// Verifies that the header is compared in the line ending of a CRLF file, although the configuration writes
    /// its line breaks as <c>\n</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    public async Task SpecificationHeaderWithCarriageReturnLineFeed()
    {
        const string source = "// <copyright file=\"C.cs\" company=\"Example\">\r\n// Copyright (c) Example.\r\n// </copyright>\r\nnamespace N;\r\n";

        await VerifySpecificationFile(source, CreateSpecificationConfiguration());
    }

    /// <summary>
    /// Verifies that a file without the header, with a header naming another file, and with a blank line in front of
    /// the header is reported at the start of the file
    /// </summary>
    /// <param name="source">Checked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("namespace N;\n\nclass C\n{\n}\n")]
    [DataRow("// <copyright file=\"Other.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;\n")]
    [DataRow("\n// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;\n")]
    [Requirement("RH8402-003")]
    [Requirement("RH8402-004")]
    public async Task FileNotStartingWithHeader(string source)
    {
        await VerifySpecificationFile(source, CreateSpecificationConfiguration(), CreateSpecificationFileDiagnostic());
    }

    /// <summary>
    /// Verifies that a file not starting with the header is reported in a syntax tree whose documentation mode is parse,
    /// as in the default mode diagnose
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    public async Task FileNotStartingWithHeaderWhenDocumentationModeIsParse()
    {
        const string source = "namespace N;\n\nclass C\n{\n}\n";

        await VerifySpecificationFile(source,
                                      CreateSpecificationConfiguration(),
                                      test => test.SolutionTransforms.Add(ApplyDocumentationModeParseToTestProject),
                                      CreateSpecificationFileDiagnostic());
    }

    /// <summary>
    /// Verifies that a header that differs only in casing is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    public async Task HeaderWithDifferentCasing()
    {
        const string source = "// <copyright file=\"C.cs\" company=\"example\">\n// Copyright (c) example.\n// </copyright>\nnamespace N;\n";

        await VerifySpecificationFile(source, CreateSpecificationConfiguration(), CreateSpecificationFileDiagnostic());
    }

    /// <summary>
    /// Verifies that an empty file is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [Requirement("RH8402-004")]
    public async Task EmptyFile()
    {
        await VerifySpecificationFile(string.Empty, CreateSpecificationConfiguration(), CreateSpecificationFileDiagnostic());
    }

    /// <summary>
    /// Verifies the specification example: whitespace at the end of a line of the header is not compared, neither in the file nor in the
    /// configured text
    /// </summary>
    /// <param name="header">The header of the file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    [Requirement("RH8402-003")]
    [DataRow("// Copyright (c) Example.\n//\n// Licensed under MIT.", DisplayName = "No whitespace")]
    [DataRow("// Copyright (c) Example.\n// \n// Licensed under MIT.", DisplayName = "One space on the second line")]
    [DataRow("// Copyright (c) Example.   \n//\n// Licensed under MIT.", DisplayName = "Three spaces on the first line")]
    [DataRow("// Copyright (c) Example.\n//\n// Licensed under MIT.   ", DisplayName = "Three spaces on the third line")]
    [DataRow("// Copyright (c) Example.\t\n//\u00A0\n// Licensed under MIT.", DisplayName = "Tab and no-break space")]
    public async Task WhitespaceAtTheEndOfAHeaderLineIsNotReported(string header)
    {
        foreach (var configuredLine in new[] { "//", "// " })
        {
            var configuration = CreateCopyrightConfiguration($"// Copyright (c) Example.\n{configuredLine}\n// Licensed under MIT.");

            await VerifySpecificationFile($"{header}\nnamespace N;", configuration);
            await VerifySpecificationFile($"{header}\nnamespace N;".Replace("\n", "\r\n", StringComparison.Ordinal), configuration);
            await VerifySpecificationFile(header, configuration);
        }
    }

    /// <summary>
    /// Verifies that a <c>U+FEFF</c> or a <c>U+001A</c> at the end of a line of the header is text like a letter, so it is compared and
    /// the file is reported
    /// </summary>
    /// <param name="character">The character at the end of the first line</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    public async Task InvisibleCharacterAtTheEndOfAHeaderLineIsReported(string character)
    {
        await VerifySpecificationFile($"// Copyright (c) Example.{character}\n// Licensed under MIT.\nnamespace N;",
                                      CreateCopyrightConfiguration("// Copyright (c) Example.\n// Licensed under MIT."),
                                      CreateSpecificationFileDiagnostic());
    }

    /// <summary>
    /// Verifies the specification example: other text on a line of the header is reported, and the fix writes the configured line without
    /// whitespace at its end
    /// </summary>
    /// <param name="configuredLine">The second line of the configured header</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [Requirement("RH8402-005")]
    [DataRow("//", DisplayName = "Bare slashes")]
    [DataRow("// ", DisplayName = "One space")]
    public async Task OtherTextOnAHeaderLineIsReportedAndReplacedByALineWithoutWhitespace(string configuredLine)
    {
        await VerifySpecificationFileFix("// Copyright (c) Example.\n// x\n// Licensed under MIT.\nnamespace N;",
                                         "// Copyright (c) Example.\n//\n// Licensed under MIT.\nnamespace N;",
                                         $"// Copyright (c) Example.\n{configuredLine}\n// Licensed under MIT.");
    }

    /// <summary>
    /// Verifies the specification example: the fix writes a header whose configured second line ends in a space without that space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    [Requirement("RH8402-005")]
    public async Task FixWritesAConfiguredHeaderWithoutWhitespaceAtTheEndOfItsLines()
    {
        await VerifySpecificationFileFix("namespace N;\n",
                                         "// Copyright (c) Example.\n//\n// Licensed under MIT.\nnamespace N;\n",
                                         "// Copyright (c) Example.   \n// \n// Licensed under MIT. ");
    }

    /// <summary>
    /// Verifies that whitespace the value of a placeholder puts at the end of a line of the header is not compared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    public async Task WhitespaceOfAPlaceholderValueAtTheEndOfAHeaderLineIsNotCompared()
    {
        var configuration = CreateCopyrightConfiguration("// Copyright (c) {owner}\n// Licensed under MIT.", ("owner", "Example  "));

        await VerifySpecificationFile("// Copyright (c) Example\n// Licensed under MIT.\nnamespace N;", configuration);
        await VerifySpecificationFile("// Copyright (c) Example \n// Licensed under MIT.\nnamespace N;", configuration);
    }

    /// <summary>
    /// Verifies that whitespace inside a line of the header is still compared
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    public async Task WhitespaceInsideAHeaderLineIsReported()
    {
        await VerifySpecificationFile("// Copyright  (c) Example.\n//\nnamespace N;",
                                      CreateCopyrightConfiguration("// Copyright (c) Example.\n//"),
                                      CreateSpecificationFileDiagnostic());
    }

    /// <summary>
    /// Verifies the specification example: the fix writes the header and a line break in front of the code of a one-line file,
    /// in the line ending of the machine the fix runs on
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    public async Task FixInsertsHeaderInFrontOfCode()
    {
        var newLine = Environment.NewLine;

        await VerifySpecificationFileFix("namespace N;",
                                         $"// <copyright file=\"C.cs\" company=\"Example\">{newLine}// Copyright (c) Example.{newLine}// </copyright>{newLine}namespace N;");
    }

    /// <summary>
    /// Verifies that the fix replaces a leading blank line with the header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    public async Task FixReplacesLeadingBlankLine()
    {
        await VerifySpecificationFileFix("\nnamespace N;",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;");
    }

    /// <summary>
    /// Verifies that the fix inserts the header in front of a leading comment, which stays below it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    public async Task FixKeepsLeadingCommentBelowHeader()
    {
        await VerifySpecificationFileFix("// Orders and invoices\nnamespace N;",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n// Orders and invoices\nnamespace N;");
    }

    /// <summary>
    /// Verifies that the fix writes the header in front of a preprocessor directive that starts the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    public async Task FixInsertsHeaderInFrontOfDirective()
    {
        await VerifySpecificationFileFix("#nullable enable\nnamespace N;\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n#nullable enable\nnamespace N;\n");
    }

    /// <summary>
    /// Verifies that the fix writes the header in front of a documentation comment that starts the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    public async Task FixInsertsHeaderInFrontOfDocumentationComment()
    {
        await VerifySpecificationFileFix("/// <summary>Type</summary>\nclass C\n{\n}\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n/// <summary>Type</summary>\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that the fix writes the header's line breaks and the separating line break in the line ending of a
    /// CRLF file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    [Requirement("RH8402-005")]
    public async Task FixWritesHeaderWithCarriageReturnLineFeed()
    {
        await VerifySpecificationFileFix("namespace N;\r\n\r\nclass C\r\n{\r\n}\r\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\r\n// Copyright (c) Example.\r\n// </copyright>\r\nnamespace N;\r\n\r\nclass C\r\n{\r\n}\r\n");
    }

    /// <summary>
    /// Verifies the specification example: in a file whose first line ends in LF and whose other line breaks are CRLF, the fix
    /// writes the header's line breaks and the separating line break as CRLF, and the first line keeps its LF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    public async Task FixWritesTheDetectedLineEndingWhenTheFirstLineEndsInTheMinorityLineEnding()
    {
        await VerifySpecificationFileFix("namespace N;\nclass C\r\n{\r\n}\r\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\r\n// Copyright (c) Example.\r\n// </copyright>\r\nnamespace N;\nclass C\r\n{\r\n}\r\n");
    }

    /// <summary>
    /// Verifies that a configured header that ends in a line break is written in the detected line ending, also behind its last
    /// line, in a file whose first line ends in LF and whose other line breaks are CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    public async Task FixWithHeaderEndingInLineBreakWritesTheDetectedLineEndingWhenTheFirstLineEndsInTheMinorityLineEnding()
    {
        await VerifySpecificationFileFix("namespace N;\nclass C\r\n{\r\n}\r\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\r\n// Copyright (c) Example.\r\n// </copyright>\r\nnamespace N;\nclass C\r\n{\r\n}\r\n",
                                         SpecificationCopyrightTextEndingInLineBreak);
    }

    /// <summary>
    /// Verifies that in a file whose first line ends in CRLF and whose other line breaks are LF, the fix writes the header's line
    /// breaks and the separating line break as LF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    public async Task FixWritesLineFeedWhenTheFirstLineEndsInCarriageReturnLineFeedAndTheOthersInLineFeed()
    {
        await VerifySpecificationFileFix("namespace N;\r\nclass C\n{\n}\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;\r\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that in a file with mixed line breaks whose first line ends in the line ending of most lines, the fix writes the
    /// header in that line ending
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    public async Task FixWritesTheDetectedLineEndingWhenTheFirstLineEndsInTheMajorityLineEnding()
    {
        await VerifySpecificationFileFix("namespace N;\r\nclass C\r\n{\n}\r\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\r\n// Copyright (c) Example.\r\n// </copyright>\r\nnamespace N;\r\nclass C\r\n{\n}\r\n");
    }

    /// <summary>
    /// Verifies the specification example's prose: in a file whose line breaks are all a lone carriage return, the fix writes
    /// the header's line breaks and the separating line break as LF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    public async Task FixWritesLineFeedInAFileOfLoneCarriageReturns()
    {
        await VerifySpecificationFileFix("namespace N;\rclass C\r{\r}\r",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;\rclass C\r{\r}\r");
    }

    /// <summary>
    /// Verifies that a configured header that ends in a line break is written with LF line breaks in a file whose line breaks
    /// are all a lone carriage return
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    public async Task FixWithHeaderEndingInLineBreakWritesLineFeedInAFileOfLoneCarriageReturns()
    {
        await VerifySpecificationFileFix("namespace N;\rclass C\r{\r}\r",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;\rclass C\r{\r}\r",
                                         SpecificationCopyrightTextEndingInLineBreak);
    }

    /// <summary>
    /// Verifies the specification example's prose with a configured header that ends in a line break: in a one-line file, the
    /// header's line breaks are the line ending of the machine the fix runs on
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    public async Task FixWithHeaderEndingInLineBreakWritesTheMachineLineEndingInAOneLineFile()
    {
        var newLine = Environment.NewLine;

        await VerifySpecificationFileFix("namespace N;",
                                         $"// <copyright file=\"C.cs\" company=\"Example\">{newLine}// Copyright (c) Example.{newLine}// </copyright>{newLine}namespace N;",
                                         SpecificationCopyrightTextEndingInLineBreak);
    }

    /// <summary>
    /// Verifies that the fix writes the header that replaces an old header in the detected line ending, and keeps the line
    /// break that ends the old header's line as it is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    [Requirement("RH8402-006")]
    public async Task FixReplacingAnOldHeaderWritesTheDetectedLineEndingAndKeepsTheLineBreakBehindIt()
    {
        await VerifySpecificationFileFix("// Copyright (c) Old Corp.\nnamespace N;\r\nclass C\r\n{\r\n}\r\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\r\n// Copyright (c) Example.\r\n// </copyright>\nnamespace N;\r\nclass C\r\n{\r\n}\r\n");
    }

    /// <summary>
    /// Verifies that the analyzer compares the header in the line ending of the file's first line, also where the file's other
    /// line breaks are a different line ending
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    public async Task HeaderInTheFirstLineEndingOfAFileWithMixedLineBreaksIsNotReported()
    {
        await VerifySpecificationFile("// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;\r\nclass C\r\n{\r\n}\r\n\r\n",
                                      CreateSpecificationConfiguration());
    }

    /// <summary>
    /// Verifies the specification example: the fix replaces an old header and keeps the blank line behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    public async Task FixReplacesOldHeaderAndKeepsBlankLineBehindIt()
    {
        await VerifySpecificationFileFix("// Copyright (c) Old Corp.\n\nnamespace N;\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n\nnamespace N;\n");
    }

    /// <summary>
    /// Verifies the specification example: the fix replaces an old header directly in front of the code and writes no
    /// blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    public async Task FixReplacesOldHeaderDirectlyInFrontOfCode()
    {
        await VerifySpecificationFileFix("// <copyright file=\"Other.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;\n");
    }

    /// <summary>
    /// Verifies that the fix keeps two blank lines behind a replaced old header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    public async Task FixReplacesOldHeaderAndKeepsTwoBlankLinesBehindIt()
    {
        await VerifySpecificationFileFix("// Copyright (c) Old Corp.\n\n\nnamespace N;\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n\n\nnamespace N;\n");
    }

    /// <summary>
    /// Verifies that the fix keeps the blank line between a replaced old header and a preprocessor directive
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    public async Task FixReplacesOldHeaderAndKeepsBlankLineInFrontOfDirective()
    {
        await VerifySpecificationFileFix("// Copyright (c) Old Corp.\n\n#nullable enable\nnamespace N;\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n\n#nullable enable\nnamespace N;\n");
    }

    /// <summary>
    /// Verifies that the fix keeps the blank line between a replaced old header and a documentation comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    public async Task FixReplacesOldHeaderAndKeepsBlankLineInFrontOfDocumentationComment()
    {
        await VerifySpecificationFileFix("// Copyright (c) Old Corp.\n\n/// <summary>Type</summary>\nclass C\n{\n}\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n\n/// <summary>Type</summary>\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that an old delimited header that shares its line with code withholds the fix: Fix All writes the header of the
    /// other file only, and leaves the file with the shared line as written and reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task FixIsWithheldForAnOldDelimitedHeaderFollowedByCodeOnItsLine()
    {
        await VerifyFixIsWithheld("/* Copyright (c) Old Corp. */ namespace N;\n",
                                  SpecificationCopyrightText,
                                  "// <copyright file=\"D.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>");
    }

    /// <summary>
    /// Verifies the specification example of an old header followed by a blank line in a CRLF file: the blank line and
    /// every line break stay CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    public async Task FixReplacesOldHeaderAndKeepsBlankLineBehindItWithCarriageReturnLineFeed()
    {
        await VerifySpecificationFileFix("// Copyright (c) Old Corp.\r\n\r\nnamespace N;\r\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\r\n// Copyright (c) Example.\r\n// </copyright>\r\n\r\nnamespace N;\r\n");
    }

    /// <summary>
    /// Verifies the specification example of a configured header that ends with a line break: the header replaces an
    /// old header directly in front of the code and writes no blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    public async Task FixWithHeaderEndingInLineBreakReplacesOldHeaderDirectlyInFrontOfCode()
    {
        await VerifySpecificationFileFix("// Copyright (c) Old Corp.\nnamespace N;\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;\n",
                                         SpecificationCopyrightTextEndingInLineBreak);
    }

    /// <summary>
    /// Verifies the specification example of a configured header that ends with a line break in a CRLF file: no blank
    /// line is written and every line break stays CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    public async Task FixWithHeaderEndingInLineBreakReplacesOldHeaderDirectlyInFrontOfCodeWithCarriageReturnLineFeed()
    {
        await VerifySpecificationFileFix("// Copyright (c) Old Corp.\r\nnamespace N;\r\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\r\n// Copyright (c) Example.\r\n// </copyright>\r\nnamespace N;\r\n",
                                         SpecificationCopyrightTextEndingInLineBreak);
    }

    /// <summary>
    /// Verifies the specification example of a configured header that ends with a line break: the header replaces an
    /// old header followed by a blank line and exactly one blank line stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    public async Task FixWithHeaderEndingInLineBreakReplacesOldHeaderAndKeepsBlankLineBehindIt()
    {
        await VerifySpecificationFileFix("// Copyright (c) Old Corp.\n\nnamespace N;\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n\nnamespace N;\n",
                                         SpecificationCopyrightTextEndingInLineBreak);
    }

    /// <summary>
    /// Verifies the specification example of a configured header that ends with a line break in a CRLF file: exactly
    /// one blank line stays and every line break stays CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    public async Task FixWithHeaderEndingInLineBreakReplacesOldHeaderAndKeepsBlankLineBehindItWithCarriageReturnLineFeed()
    {
        await VerifySpecificationFileFix("// Copyright (c) Old Corp.\r\n\r\nnamespace N;\r\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\r\n// Copyright (c) Example.\r\n// </copyright>\r\n\r\nnamespace N;\r\n",
                                         SpecificationCopyrightTextEndingInLineBreak);
    }

    /// <summary>
    /// Verifies that a configured header that ends with a line break keeps two blank lines behind a replaced old header
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    public async Task FixWithHeaderEndingInLineBreakReplacesOldHeaderAndKeepsTwoBlankLinesBehindIt()
    {
        await VerifySpecificationFileFix("// Copyright (c) Old Corp.\n\n\nnamespace N;\n",
                                         "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n\n\nnamespace N;\n",
                                         SpecificationCopyrightTextEndingInLineBreak);
    }

    /// <summary>
    /// Verifies the specification example that text behind the header on its last line is reported, and that the fix replaces
    /// the leading comments and keeps everything behind them
    /// </summary>
    /// <param name="behind">Text behind the header</param>
    /// <param name="fixedBehind">Text behind the header after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [Requirement("RH8402-006")]
    [DataRow(" extra\nnamespace N;", "\nnamespace N;", DisplayName = "Text behind a space")]
    [DataRow("x\nnamespace N;", "\nnamespace N;", DisplayName = "Text without a space")]
    [DataRow(" extra", "", DisplayName = "Text at the end of the file")]
    [DataRow(" extra\n\nnamespace N;", "\n\nnamespace N;", DisplayName = "Blank line below")]
    [DataRow(" extra\n/// <summary>Type</summary>\nclass X\n{\n}\n", "\n/// <summary>Type</summary>\nclass X\n{\n}\n", DisplayName = "Documentation comment below")]
    [DataRow(" extra\n#pragma warning disable CS0168\nnamespace N;", "\n#pragma warning disable CS0168\nnamespace N;", DisplayName = "Directive below")]
    [DataRow(" extra\n\n/* Module: orders */\n// see docs\nusing System;", "\nusing System;", DisplayName = "Other comments below")]
    public async Task TextBehindTheHeaderOnItsLastLineIsReportedAndReplaced(string behind, string fixedBehind)
    {
        await VerifySpecificationFileFixInBothLineEndings(SpecificationHeader + behind,
                                                          SpecificationHeader + fixedBehind,
                                                          SpecificationCopyrightText);
    }

    /// <summary>
    /// Verifies that a line terminator of a single character behind the replaced comments stays as it is, and that the fix writes no
    /// line break in front of it, so no blank line appears
    /// </summary>
    /// <param name="terminator">The line terminator</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    [DataRow("\r", DisplayName = "Lone CR")]
    [DataRow("\u0085", DisplayName = "U+0085")]
    [DataRow("\u2028", DisplayName = "U+2028")]
    [DataRow("\u2029", DisplayName = "U+2029")]
    public async Task FixKeepsTheLineTerminatorBehindAContinuedHeader(string terminator)
    {
        await VerifySpecificationFileFixInBothLineEndings($"{SpecificationHeader} extra{terminator}namespace N;",
                                                          $"{SpecificationHeader}{terminator}namespace N;",
                                                          SpecificationCopyrightText);
    }

    /// <summary>
    /// Verifies that the Unicode line terminator behind an old header stays as it is, and that the fix writes no line break in front
    /// of it
    /// </summary>
    /// <param name="terminator">The line terminator</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    [DataRow("\u0085", DisplayName = "U+0085")]
    [DataRow("\u2028", DisplayName = "U+2028")]
    [DataRow("\u2029", DisplayName = "U+2029")]
    public async Task FixKeepsTheUnicodeLineTerminatorBehindAnOldHeader(string terminator)
    {
        await VerifySpecificationFileFixInBothLineEndings($"// Copyright (c) Old Corp.{terminator}namespace N;\n",
                                                          $"{SpecificationHeader}{terminator}namespace N;\n",
                                                          SpecificationCopyrightText);
    }

    /// <summary>
    /// Verifies that a blank line made of Unicode line terminators behind the replaced comments stays exactly one blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    public async Task FixKeepsOneBlankLineOfUnicodeLineTerminatorsBehindAContinuedHeader()
    {
        await VerifySpecificationFileFixInBothLineEndings($"{SpecificationHeader} extra\u2028\u2028namespace N;",
                                                          $"{SpecificationHeader}\u2028\u2028namespace N;",
                                                          SpecificationCopyrightText);
    }

    /// <summary>
    /// Verifies that the Unicode line terminator behind a comment on the line of a delimited header stays as it is when the fix removes
    /// the comment
    /// </summary>
    /// <param name="comment">Comment behind the header</param>
    /// <param name="terminator">The line terminator</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    [DataRow("// note", "\u2028", DisplayName = "Line comment, U+2028")]
    [DataRow("/* n */", "\u0085", DisplayName = "Delimited comment, U+0085")]
    public async Task FixKeepsTheUnicodeLineTerminatorBehindACommentOnTheLineOfADelimitedHeader(string comment, string terminator)
    {
        await VerifySpecificationFileFix($"{DelimitedHeader} {comment}{terminator}namespace N;",
                                         $"{DelimitedHeader}{terminator}namespace N;",
                                         DelimitedHeader);
    }

    /// <summary>
    /// Verifies that a Unicode line terminator that starts the file in front of a comment without the word copyright is the line break
    /// behind the inserted header, so the fix writes none of its own
    /// </summary>
    /// <param name="terminator">The line terminator</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    [DataRow("\u0085", DisplayName = "U+0085")]
    [DataRow("\u2028", DisplayName = "U+2028")]
    [DataRow("\u2029", DisplayName = "U+2029")]
    public async Task FixInsertsHeaderInFrontOfAUnicodeLineTerminatorAndAComment(string terminator)
    {
        await VerifySpecificationFileFixInBothLineEndings($"{terminator}// File note\nnamespace N;\n",
                                                          $"{SpecificationHeader}{terminator}// File note\nnamespace N;\n",
                                                          SpecificationCopyrightText);
    }

    /// <summary>
    /// Verifies the specification example that a comment on the line behind the header is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    public async Task CommentOnTheLineBehindTheHeaderIsNotReported()
    {
        const string source = $"{SpecificationHeader}\n// extra\nnamespace N;";

        foreach (var copyrightText in new[] { SpecificationCopyrightText, SpecificationCopyrightTextEndingInLineBreak })
        {
            await VerifySpecificationFileIsNotReported(source, copyrightText);
            await VerifySpecificationFileIsNotReported(source.Replace("\n", "\r\n", StringComparison.Ordinal), copyrightText);
        }
    }

    /// <summary>
    /// Verifies that every line terminator of C# ends the header's last line, also behind white space, and also when all line breaks
    /// of the file are that terminator, where a configured line break at the end of the header is written as it too
    /// </summary>
    /// <param name="terminator">The line terminator</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [DataRow("\r", DisplayName = "Lone CR")]
    [DataRow("\u0085", DisplayName = "U+0085")]
    [DataRow("\u2028", DisplayName = "U+2028")]
    [DataRow("\u2029", DisplayName = "U+2029")]
    public async Task LineTerminatorBehindTheHeaderIsNotReported(string terminator)
    {
        await VerifySpecificationFileIsNotReported($"{SpecificationHeader}{terminator}namespace N;", SpecificationCopyrightText);
        await VerifySpecificationFileIsNotReported($"{SpecificationHeader} \t{terminator}namespace N;", SpecificationCopyrightText);

        var header = SpecificationHeader.Replace("\n", terminator, StringComparison.Ordinal);

        await VerifySpecificationFileIsNotReported($"{header}{terminator}namespace N;", SpecificationCopyrightText);
        await VerifySpecificationFileIsNotReported($"{header}{terminator}namespace N;", SpecificationCopyrightTextEndingInLineBreak);
    }

    /// <summary>
    /// Verifies that a <c>U+FEFF</c> or a <c>U+001A</c> behind the header on its last line is text like a letter, so the file is
    /// reported, with a line break or the end of the file behind the character
    /// </summary>
    /// <param name="character">The character behind the header</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [DataRow("\uFEFF", DisplayName = "U+FEFF")]
    [DataRow("\u001A", DisplayName = "U+001A")]
    public async Task InvisibleCharacterBehindTheHeaderOnItsLastLineIsReported(string character)
    {
        await VerifySpecificationFile($"{SpecificationHeader}{character}\nnamespace N;",
                                      CreateSpecificationConfiguration(),
                                      CreateSpecificationFileDiagnostic());
        await VerifySpecificationFile($"{SpecificationHeader}{character}", CreateSpecificationConfiguration(), CreateSpecificationFileDiagnostic());
    }

    /// <summary>
    /// Verifies the specification example of a configured header that ends with a line break: text on the header's last line and a
    /// missing line break behind it are reported, and the fix writes one line break behind the header
    /// </summary>
    /// <param name="behind">Text behind the header</param>
    /// <param name="fixedBehind">Text behind the header after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [Requirement("RH8402-006")]
    [DataRow(" extra\nnamespace N;", "\nnamespace N;", DisplayName = "Text")]
    [DataRow(" extra", "\n", DisplayName = "Text at the end of the file")]
    [DataRow("", "\n", DisplayName = "End of the file")]
    public async Task FixWithHeaderEndingInLineBreakReplacesAHeaderWithoutALineBreakDirectlyBehindIt(string behind, string fixedBehind)
    {
        await VerifySpecificationFileFixInBothLineEndings(SpecificationHeader + behind,
                                                          SpecificationHeader + fixedBehind,
                                                          SpecificationCopyrightTextEndingInLineBreak);
    }

    /// <summary>
    /// Verifies that a Unicode line terminator at the end of the configured header is a line break of the header: the fix writes it in
    /// the detected line ending, and it is the only line break between the header and the code
    /// </summary>
    /// <param name="source">Text of the checked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-005")]
    [Requirement("RH8402-006")]
    [DataRow("namespace N;\n", DisplayName = "Missing header")]
    [DataRow("// Copyright (c) Old Corp.\nnamespace N;\n", DisplayName = "Old header")]
    [DataRow(SpecificationHeader + " extra\nnamespace N;\n", DisplayName = "Continued header")]
    [DataRow(SpecificationHeader + " extra\u2028namespace N;\n", DisplayName = "Continued header in front of U+2028")]
    public async Task FixWritesOneDetectedLineBreakForAHeaderEndingInAUnicodeLineTerminator(string source)
    {
        await VerifySpecificationFileFixInBothLineEndings(source,
                                                          $"{SpecificationHeader}\nnamespace N;\n",
                                                          SpecificationCopyrightText + "\u2028");
    }

    /// <summary>
    /// Verifies that a Unicode line terminator between two lines of the configured header is a line break of the header: a file whose
    /// header has the file's own line break there is not reported, also when that line break is the Unicode line terminator itself
    /// </summary>
    /// <param name="lineEnd">Text between the two lines of the configured header</param>
    /// <param name="terminator">The line terminator in that text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    [DataRow("\u0085", "\u0085", DisplayName = "U+0085")]
    [DataRow("\u2028", "\u2028", DisplayName = "U+2028")]
    [DataRow("\u2029", "\u2029", DisplayName = "U+2029")]
    [DataRow(" \u2028", "\u2028", DisplayName = "White space in front of U+2028")]
    public async Task ConfiguredUnicodeLineTerminatorBetweenHeaderLinesIsComparedAsTheFirstLineBreakOfTheFile(string lineEnd, string terminator)
    {
        var copyrightText = $"// Copyright (c) Example.{lineEnd}// Licensed under MIT.";

        foreach (var lineBreak in new[] { "\n", "\r\n", terminator })
        {
            await VerifySpecificationFileIsNotReported($"// Copyright (c) Example.{lineBreak}// Licensed under MIT.{lineBreak}namespace N;{lineBreak}",
                                                       copyrightText);
        }
    }

    /// <summary>
    /// Verifies that the fix writes a Unicode line terminator between two lines of the configured header in the detected line ending
    /// </summary>
    /// <param name="lineEnd">Text between the two lines of the configured header</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    [Requirement("RH8402-005")]
    [DataRow("\u0085", DisplayName = "U+0085")]
    [DataRow("\u2028", DisplayName = "U+2028")]
    [DataRow("\u2029", DisplayName = "U+2029")]
    [DataRow(" \u2028", DisplayName = "White space in front of U+2028")]
    public async Task FixWritesAUnicodeLineTerminatorBetweenHeaderLinesInTheDetectedLineEnding(string lineEnd)
    {
        await VerifySpecificationFileFixInBothLineEndings("namespace N;\n",
                                                          "// Copyright (c) Example.\n// Licensed under MIT.\nnamespace N;\n",
                                                          $"// Copyright (c) Example.{lineEnd}// Licensed under MIT.");
    }

    /// <summary>
    /// Verifies that a header that repeats the configured Unicode line terminator is reported when the first line break of the file is
    /// another one, and that the fix writes every line break of the header in the detected line ending
    /// </summary>
    /// <param name="terminator">The line terminator</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    [Requirement("RH8402-006")]
    [DataRow("\u0085", DisplayName = "U+0085")]
    [DataRow("\u2028", DisplayName = "U+2028")]
    [DataRow("\u2029", DisplayName = "U+2029")]
    public async Task HeaderRepeatingAConfiguredUnicodeLineTerminatorIsReportedWhenTheFirstLineBreakIsAnotherOne(string terminator)
    {
        var header = $"// Copyright (c) Example.\n// Licensed{terminator}// under MIT.";

        await VerifySpecificationFileFixInBothLineEndings($"{header}\nnamespace N;\n",
                                                          "// Copyright (c) Example.\n// Licensed\n// under MIT.\nnamespace N;\n",
                                                          header);
    }

    /// <summary>
    /// Verifies that a file that starts with a configured header that ends with a line break, that line break included, is not
    /// reported, whatever stands behind it
    /// </summary>
    /// <param name="behind">Text behind the header</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [DataRow("\n", DisplayName = "End of the file")]
    [DataRow("  \nnamespace N;", DisplayName = "White space on the last line")]
    [DataRow("\n\nnamespace N;", DisplayName = "Blank line")]
    public async Task HeaderEndingInLineBreakIsNotReported(string behind)
    {
        await VerifySpecificationFileIsNotReported(SpecificationHeader + behind, SpecificationCopyrightTextEndingInLineBreak);
    }

    /// <summary>
    /// Verifies that a configured header that ends with two line breaks is compared with both of them, so it needs the blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    public async Task HeaderEndingInTwoLineBreaksNeedsTheBlankLine()
    {
        const string copyrightText = SpecificationCopyrightTextEndingInLineBreak + "\n";

        await VerifySpecificationFileIsNotReported($"{SpecificationHeader}\n\nnamespace N;", copyrightText);
        await VerifySpecificationFile($"{SpecificationHeader}\nnamespace N;",
                                      CreateCopyrightConfiguration(copyrightText, ("company", "Example")),
                                      CreateSpecificationFileDiagnostic());
    }

    /// <summary>
    /// Verifies the specification example that code behind a delimited header on its line is reported without a fix
    /// </summary>
    /// <param name="behind">Text behind the header</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [Requirement("SHARED-FIX-017")]
    [DataRow(" namespace N;", DisplayName = "Code behind a space")]
    [DataRow("namespace N;", DisplayName = "Code without a space")]
    [DataRow("\uFEFFnamespace N;", DisplayName = "U+FEFF and code")]
    [DataRow(" /* note */ namespace N;", DisplayName = "Comment and code")]
    [DataRow(" /* a\n b */ namespace N;", DisplayName = "Comment that spans lines and code")]
    [DataRow(" /** <summary>Type</summary> */ class X\n{\n}", DisplayName = "Documentation comment and code")]
    public async Task CodeBehindADelimitedHeaderOnItsLineIsReportedWithoutAFix(string behind)
    {
        await VerifyFixIsWithheld($"{DelimitedHeader}{behind}\n", DelimitedHeader, DelimitedHeader);
        await VerifyFixIsWithheld($"{DelimitedHeader}{behind}\n".Replace("\n", "\r\n", StringComparison.Ordinal), DelimitedHeader, DelimitedHeader);
    }

    /// <summary>
    /// Verifies that code behind the last line of a delimited header that spans lines is reported without a fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [Requirement("SHARED-FIX-017")]
    public async Task CodeBehindADelimitedHeaderThatSpansLinesIsReportedWithoutAFix()
    {
        const string header = "/*\n * Copyright (c) Example.\n */";

        await VerifyFixIsWithheld($"{header} namespace N;\n", header, header);
    }

    /// <summary>
    /// Verifies the specification example that a comment behind a delimited header on its line is reported, and that the fix removes an
    /// ordinary comment and keeps a documentation comment on a line of its own
    /// </summary>
    /// <param name="behind">Text behind the header</param>
    /// <param name="fixedBehind">Text behind the header after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [Requirement("RH8402-006")]
    [DataRow(" // note\nnamespace N;", "\nnamespace N;", DisplayName = "Line comment")]
    [DataRow(" /* note */\nnamespace N;", "\nnamespace N;", DisplayName = "Delimited comment")]
    [DataRow(" /* a\n b */\nnamespace N;", "\nnamespace N;", DisplayName = "Delimited comment that spans lines")]
    [DataRow(" /// <summary>Type</summary>\nclass X\n{\n}\n", "\n/// <summary>Type</summary>\nclass X\n{\n}\n", DisplayName = "Documentation comment")]
    [DataRow(" /** <summary>Type</summary> */\nclass X\n{\n}\n", "\n/** <summary>Type</summary> */\nclass X\n{\n}\n", DisplayName = "Delimited documentation comment")]
    public async Task CommentBehindADelimitedHeaderOnItsLineIsReportedAndReplaced(string behind, string fixedBehind)
    {
        await VerifySpecificationFileFixInBothLineEndings(DelimitedHeader + behind, DelimitedHeader + fixedBehind, DelimitedHeader);
    }

    /// <summary>
    /// Verifies that a delimited header with only white space behind it on its line, or at the end of the file, is not reported
    /// </summary>
    /// <param name="behind">Text behind the header</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [DataRow("", DisplayName = "End of the file")]
    [DataRow("  ", DisplayName = "White space at the end of the file")]
    [DataRow(" \f\nnamespace N;", DisplayName = "White space and a form feed")]
    public async Task DelimitedHeaderAtTheEndOfItsLineIsNotReported(string behind)
    {
        await VerifySpecificationFileIsNotReported(DelimitedHeader + behind, DelimitedHeader);
    }

    /// <summary>
    /// Verifies the specification examples that the fix keeps a leading comment that starts with the words of a header without the word
    /// <c>copyright</c> below the new header
    /// </summary>
    /// <param name="header">The configured header</param>
    /// <param name="source">Checked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [Requirement("RH8402-005")]
    [DataRow("// Licensed under MIT.", "// Licensed under MIT. extra\nnamespace N;", DisplayName = "Text")]
    [DataRow("// Licensed under MIT.", "// Licensed under MIT. extra\n// File note\nnamespace N;", DisplayName = "Text and a comment below")]
    [DataRow("/* Licensed under MIT. */", "/* Licensed under MIT. */ namespace N;\n", DisplayName = "Code")]
    [DataRow("/* Licensed under MIT. */", "/* Licensed under MIT. */ // note\nnamespace N;", DisplayName = "Line comment")]
    public async Task FixKeepsAHeaderLineWithoutTheWordCopyrightBelowTheHeader(string header, string source)
    {
        await VerifySpecificationFileFixInBothLineEndings(source, $"{header}\n{source}", header);
    }

    /// <summary>
    /// Verifies that a header without the word <c>copyright</c> and with text behind it is replaced when another comment of the
    /// run contains the word
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [Requirement("RH8402-006")]
    public async Task FixReplacesAHeaderLineWithoutTheWordCopyrightTogetherWithAnOldHeader()
    {
        await VerifySpecificationFileFixInBothLineEndings("// Licensed under MIT. extra\n// Copyright (c) Old Corp.\nnamespace N;",
                                                          "// Licensed under MIT.\nnamespace N;",
                                                          "// Licensed under MIT.");
    }

    /// <summary>
    /// Verifies the specification examples that the fix replaces a comment without the word <c>copyright</c> together with the old
    /// header of the same run
    /// </summary>
    /// <param name="source">Checked file</param>
    /// <param name="fixedBehind">Text behind the header after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-006")]
    [DataRow("// Copyright (c) Old Corp.\n// File note\n\nnamespace N;", "\n\nnamespace N;", DisplayName = "Note below the old header")]
    [DataRow("// File note\n\n// Copyright (c) Old Corp.\nnamespace N;", "\nnamespace N;", DisplayName = "Note and a blank line above the old header")]
    public async Task FixReplacesANoteTogetherWithTheOldHeader(string source, string fixedBehind)
    {
        await VerifySpecificationFileFixInBothLineEndings(source, SpecificationHeader + fixedBehind, SpecificationCopyrightText);
    }

    /// <summary>
    /// Verifies that with the documentation mode none, text behind the header on its last line is reported and replaced
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-003")]
    [Requirement("RH8402-007")]
    public async Task TextBehindTheHeaderOnItsLastLineIsReportedWhenDocumentationModeIsNone()
    {
        await VerifySpecificationFileFixWhenDocumentationModeIsNone($"{SpecificationHeader} extra\nnamespace N;",
                                                                    $"{SpecificationHeader}\nnamespace N;");
    }

    /// <summary>
    /// Verifies the specification example with the documentation mode none: a file without the header is reported, and
    /// the fix writes the header in front of the code
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-007")]
    public async Task SpecificationExampleMissingHeaderWhenDocumentationModeIsNone()
    {
        await VerifySpecificationFileFixWhenDocumentationModeIsNone("namespace N;",
                                                                    "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;");
    }

    /// <summary>
    /// Verifies the specification example with the documentation mode none: the fix replaces an old header and keeps the
    /// documentation comment directly behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-007")]
    public async Task SpecificationExampleDocumentationCommentBehindOldHeaderIsKeptWhenDocumentationModeIsNone()
    {
        await VerifySpecificationFileFixWhenDocumentationModeIsNone("// Copyright (c) Old Corp.\n/// <summary>\n/// Type\n/// </summary>\nclass C\n{\n}\n",
                                                                    "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n/// <summary>\n/// Type\n/// </summary>\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that with the documentation mode none, the fix replaces an old header and keeps the delimited
    /// documentation comment directly behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-007")]
    public async Task DelimitedDocumentationCommentBehindOldHeaderIsKeptWhenDocumentationModeIsNone()
    {
        await VerifySpecificationFileFixWhenDocumentationModeIsNone("// Copyright (c) Old Corp.\n/** <summary>Type</summary> */\nclass C\n{\n}\n",
                                                                    "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n/** <summary>Type</summary> */\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that with the documentation mode none, the fix writes the header in front of a documentation comment
    /// that starts the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-007")]
    public async Task FixInsertsHeaderInFrontOfDocumentationCommentWhenDocumentationModeIsNone()
    {
        await VerifySpecificationFileFixWhenDocumentationModeIsNone("/// <summary>Type</summary>\nclass C\n{\n}\n",
                                                                    "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n/// <summary>Type</summary>\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that with the documentation mode none, the fix replaces an old header and keeps the blank line and the
    /// documentation comment behind it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-007")]
    public async Task FixReplacesOldHeaderAndKeepsBlankLineInFrontOfDocumentationCommentWhenDocumentationModeIsNone()
    {
        await VerifySpecificationFileFixWhenDocumentationModeIsNone("// Copyright (c) Old Corp.\n\n/// <summary>Type</summary>\nclass C\n{\n}\n",
                                                                    "// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n\n/// <summary>Type</summary>\nclass C\n{\n}\n");
    }

    /// <summary>
    /// Verifies that with the documentation mode none, the fix replaces an old header in a CRLF file and keeps the
    /// documentation comment behind it and every line break CRLF
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-007")]
    public async Task DocumentationCommentBehindOldHeaderIsKeptWithCarriageReturnLineFeedWhenDocumentationModeIsNone()
    {
        await VerifySpecificationFileFixWhenDocumentationModeIsNone("// Copyright (c) Old Corp.\r\n/// <summary>Type</summary>\r\nclass C\r\n{\r\n}\r\n",
                                                                    "// <copyright file=\"C.cs\" company=\"Example\">\r\n// Copyright (c) Example.\r\n// </copyright>\r\n/// <summary>Type</summary>\r\nclass C\r\n{\r\n}\r\n");
    }

    /// <summary>
    /// Verifies that with the documentation mode none, a file without the header, with a header naming another file, and
    /// with a blank line in front of the header is reported at the start of the file
    /// </summary>
    /// <param name="source">Checked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("namespace N;\n\nclass C\n{\n}\n")]
    [DataRow("// <copyright file=\"Other.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;\n")]
    [DataRow("\n// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;\n")]
    [Requirement("RH8402-007")]
    public async Task FileNotStartingWithHeaderWhenDocumentationModeIsNone(string source)
    {
        await VerifySpecificationFile(source,
                                      CreateSpecificationConfiguration(),
                                      test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject),
                                      CreateSpecificationFileDiagnostic());
    }

    /// <summary>
    /// Verifies that with the documentation mode none, a file that starts with the header, also when a documentation
    /// comment follows it, is not reported
    /// </summary>
    /// <param name="source">Checked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\nnamespace N;\n")]
    [DataRow("// <copyright file=\"C.cs\" company=\"Example\">\n// Copyright (c) Example.\n// </copyright>\n/// <summary>Type</summary>\nclass C\n{\n}\n")]
    [Requirement("RH8402-007")]
    public async Task FileStartingWithHeaderIsNotReportedWhenDocumentationModeIsNone(string source)
    {
        await VerifySpecificationFile(source,
                                      CreateSpecificationConfiguration(),
                                      test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies the specification examples of a file that starts with <c>#!</c>: the file is reported at its start, the fix writes the
    /// header behind that line and leaves the line as it is, and the result is not reported
    /// </summary>
    /// <param name="behind">Text behind the <c>#!</c> line</param>
    /// <param name="fixedBehind">Text behind the <c>#!</c> line after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-008")]
    [DataRow("\n" + Statement + "\n", "\n" + SpecificationHeader + "\n" + Statement + "\n", DisplayName = "Code")]
    [DataRow("  \n" + Statement + "\n", "  \n" + SpecificationHeader + "\n" + Statement + "\n", DisplayName = "White space at the end of the line")]
    [DataRow("\n\n" + Statement + "\n", "\n" + SpecificationHeader + "\n" + Statement + "\n", DisplayName = "Blank line and code")]
    [DataRow("\n\n" + SpecificationHeader + "\n" + Statement + "\n", "\n" + SpecificationHeader + "\n" + Statement + "\n", DisplayName = "Blank line and the header")]
    [DataRow("\n// Copyright (c) Old Corp.\n" + Statement + "\n", "\n" + SpecificationHeader + "\n" + Statement + "\n", DisplayName = "Old header")]
    [DataRow("\n// Copyright (c) Old Corp.\n\n" + Statement + "\n", "\n" + SpecificationHeader + "\n\n" + Statement + "\n", DisplayName = "Old header and a blank line")]
    [DataRow("\n" + SpecificationHeader + "x\n" + Statement + "\n", "\n" + SpecificationHeader + "\n" + Statement + "\n", DisplayName = "Header with a further character")]
    [DataRow("\n// Prints a line\n#:property X=1\n" + Statement + "\n", "\n" + SpecificationHeader + "\n// Prints a line\n#:property X=1\n" + Statement + "\n", DisplayName = "Another comment and a directive")]
    [DataRow("\n#:property X=1\n" + SpecificationHeader + "\n" + Statement + "\n", "\n" + SpecificationHeader + "\n#:property X=1\n" + SpecificationHeader + "\n" + Statement + "\n", DisplayName = "Directive in front of the header")]
    public async Task FixWritesHeaderBehindTheShebangLine(string behind, string fixedBehind)
    {
        await VerifyFileBasedProgramFixInBothLineEndings(ShebangLine + behind, ShebangLine + fixedBehind, SpecificationCopyrightText);
    }

    /// <summary>
    /// Verifies that a configured header that ends with a line break is written behind the <c>#!</c> line with one line break behind it
    /// </summary>
    /// <param name="behind">Text behind the <c>#!</c> line</param>
    /// <param name="fixedBehind">Text behind the <c>#!</c> line after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-008")]
    [DataRow(Statement + "\n", Statement + "\n", DisplayName = "Code")]
    [DataRow("// Copyright (c) Old Corp.\n" + Statement + "\n", Statement + "\n", DisplayName = "Old header")]
    [DataRow("// Copyright (c) Old Corp.\n\n" + Statement + "\n", "\n" + Statement + "\n", DisplayName = "Old header and a blank line")]
    public async Task FixWithHeaderEndingInLineBreakWritesOneLineBreakBehindTheHeaderBehindTheShebangLine(string behind, string fixedBehind)
    {
        await VerifyFileBasedProgramFixInBothLineEndings($"{ShebangLine}\n{behind}",
                                                         $"{ShebangLine}\n{SpecificationHeader}\n{fixedBehind}",
                                                         SpecificationCopyrightTextEndingInLineBreak);
    }

    /// <summary>
    /// Verifies the specification example that a file with the header on the line behind the <c>#!</c> line is not reported
    /// </summary>
    /// <param name="behind">Text behind the header</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-008")]
    [DataRow("\n" + Statement + "\n", DisplayName = "Code")]
    [DataRow("  \n" + Statement + "\n", DisplayName = "White space at the end of the header")]
    public async Task HeaderBehindTheShebangLineIsNotReported(string behind)
    {
        var source = $"{ShebangLine}\n{SpecificationHeader}{behind}";

        await VerifyFileBasedProgramIsNotReported(source);
        await VerifyFileBasedProgramIsNotReported(source.Replace("\n", "\r\n", StringComparison.Ordinal));
    }

    /// <summary>
    /// Verifies the specification example that an old header on the line of the code behind the <c>#!</c> line is reported without a fix
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-008")]
    [Requirement("SHARED-FIX-017")]
    public async Task FixIsWithheldForAnOldHeaderOnTheLineOfTheCodeBehindTheShebangLine()
    {
        const string source = $"{ShebangLine}\n/* Copyright (c) Old Corp. */ {Statement}\n";

        await VerifyFixIsWithheld(source, DelimitedHeader, DelimitedHeader, ApplyFileBasedProgramToTestProject);
        await VerifyFixIsWithheld(source.Replace("\n", "\r\n", StringComparison.Ordinal),
                                  DelimitedHeader,
                                  DelimitedHeader,
                                  ApplyFileBasedProgramToTestProject);
    }

    /// <summary>
    /// Verifies the specification example with mixed line endings: the header is written in the line ending detected for the file, the line
    /// break of the <c>#!</c> line counted, the <c>#!</c> line keeps its own line break, and the result is not reported
    /// </summary>
    /// <param name="shebangLineBreak">Line break of the <c>#!</c> line</param>
    /// <param name="code">Text behind the <c>#!</c> line</param>
    /// <param name="endOfLine">Expected line break of the header</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-008")]
    [DataRow("\n", Statement + "\r\n" + Statement + "\r\n", "\r\n", DisplayName = "LF in a CRLF file")]
    [DataRow("\r\n", Statement + "\n" + Statement + "\n", "\n", DisplayName = "CRLF in an LF file")]
    [DataRow("\r\n", Statement + "\n", "\r\n", DisplayName = "CRLF that decides a tie")]
    public async Task FixKeepsTheLineBreakOfTheShebangLineInAFileWithMixedLineEndings(string shebangLineBreak, string code, string endOfLine)
    {
        var header = SpecificationHeader.Replace("\n", endOfLine, StringComparison.Ordinal);

        await VerifySpecificationFileFix($"{ShebangLine}{shebangLineBreak}{code}",
                                         $"{ShebangLine}{shebangLineBreak}{header}{endOfLine}{code}",
                                         SpecificationCopyrightText,
                                         ApplyFileBasedProgramToTestProject);
    }

    /// <summary>
    /// Verifies that every line terminator of a single character ends the <c>#!</c> line, and that the fix keeps it
    /// </summary>
    /// <param name="terminator">The line terminator</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-008")]
    [DataRow("\r", DisplayName = "Lone CR")]
    [DataRow("\u0085", DisplayName = "U+0085")]
    [DataRow("\u2028", DisplayName = "U+2028")]
    [DataRow("\u2029", DisplayName = "U+2029")]
    public async Task FixWritesHeaderBehindTheLineTerminatorOfTheShebangLine(string terminator)
    {
        await VerifyFileBasedProgramFixInBothLineEndings($"{ShebangLine}{terminator}{Statement}\n{Statement}\n",
                                                         $"{ShebangLine}{terminator}{SpecificationHeader}\n{Statement}\n{Statement}\n",
                                                         SpecificationCopyrightText);
    }

    /// <summary>
    /// Verifies the specification example that in a file that ends on its <c>#!</c> line, the fix writes a line break and the header in the
    /// line ending of the machine
    /// </summary>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="headerEnd">Expected text behind the last line of the header, with LF line breaks</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-008")]
    [DataRow(SpecificationCopyrightText, "", DisplayName = "Header without a line break at its end")]
    [DataRow(SpecificationCopyrightTextEndingInLineBreak, "\n", DisplayName = "Header with a line break at its end")]
    public async Task FixPutsALineBreakBehindAShebangLineThatEndsTheFile(string copyrightText, string headerEnd)
    {
        var fixedSource = $"{ShebangLine}\n{SpecificationHeader}{headerEnd}".Replace("\n", Environment.NewLine, StringComparison.Ordinal);

        await VerifySpecificationFileFix(ShebangLine, fixedSource, copyrightText, ApplyFileBasedProgramFeatureToTestProject);
    }

    /// <summary>
    /// Verifies that in a file that holds only a <c>#!</c> line and its line break, the fix writes the header behind it and no further line
    /// break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-008")]
    public async Task FixWritesHeaderAtTheEndOfAFileThatHoldsOnlyAShebangLine()
    {
        await VerifySpecificationFileFix($"{ShebangLine}\n",
                                         $"{ShebangLine}\n{SpecificationHeader}",
                                         SpecificationCopyrightText,
                                         ApplyFileBasedProgramFeatureToTestProject);
        await VerifySpecificationFileFix($"{ShebangLine}\r\n",
                                         $"{ShebangLine}\n{SpecificationHeader}".Replace("\n", "\r\n", StringComparison.Ordinal),
                                         SpecificationCopyrightText,
                                         ApplyFileBasedProgramFeatureToTestProject);
    }

    /// <summary>
    /// Verifies that a documentation comment behind an old header behind the <c>#!</c> line is kept in every documentation mode
    /// </summary>
    /// <param name="documentationMode">Documentation mode</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-008")]
    [DataRow(DocumentationMode.Parse, DisplayName = "Parse")]
    [DataRow(DocumentationMode.None, DisplayName = "None")]
    public async Task DocumentationCommentBehindOldHeaderBehindTheShebangLineIsKept(DocumentationMode documentationMode)
    {
        const string documentedClass = "/// <summary>Type</summary>\nclass C\n{\n}\n";

        await VerifySpecificationFileFix($"{ShebangLine}\n// Copyright (c) Old Corp.\n{documentedClass}",
                                         $"{ShebangLine}\n{SpecificationHeader}\n{documentedClass}",
                                         SpecificationCopyrightText,
                                         (solution, projectId) =>
                                         {
                                             var fileBasedProgram = ApplyFileBasedProgramFeatureToTestProject(solution, projectId);

                                             return ApplyDocumentationModeToTestProject(fileBasedProgram, projectId, documentationMode);
                                         });
    }

    /// <summary>
    /// Verifies that the characters of the file decide and not whether the project is a file-based program: without that support, where the
    /// file does not compile, the fix writes the header behind the <c>#!</c> line too
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-008")]
    public async Task FixWritesHeaderBehindTheShebangLineInAProjectThatIsNoFileBasedProgram()
    {
        await VerifySpecificationFileFixIgnoringCompilerErrors($"{ShebangLine}\n{Statement}\n",
                                                               $"{ShebangLine}\n{SpecificationHeader}\n{Statement}\n",
                                                               null);
    }

    /// <summary>
    /// Verifies that <c>#!</c> with a blank line or white space in front of it, which does not compile, is not at the start of the file, so
    /// the header replaces that white space
    /// </summary>
    /// <param name="leading">Text in front of <c>#!</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-008")]
    [DataRow("\n", DisplayName = "Blank line")]
    [DataRow(" ", DisplayName = "White space")]
    public async Task FixInsertsHeaderInFrontOfAShebangLineThatDoesNotStartTheFile(string leading)
    {
        await VerifySpecificationFileFixIgnoringCompilerErrors($"{leading}{ShebangLine}\n{Statement}\n",
                                                               $"{SpecificationHeader}\n{ShebangLine}\n{Statement}\n",
                                                               ApplyFileBasedProgramToTestProject);
    }

    /// <summary>
    /// Verifies the specification example that the header stands in front of a <c>#:</c> line that starts the file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-008")]
    public async Task FixInsertsHeaderInFrontOfAFileBasedProgramDirective()
    {
        await VerifyFileBasedProgramFixInBothLineEndings($"#:property X=1\n{Statement}\n",
                                                         $"{SpecificationHeader}\n#:property X=1\n{Statement}\n",
                                                         SpecificationCopyrightText);
    }

    /// <summary>
    /// Verifies that no fix is offered for a file whose name holds a line terminator, which ends the line comment of the header, so
    /// the rest of the name would become code or a directive
    /// </summary>
    /// <param name="fileName">Name of the checked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-009")]
    [DataRow("A\u2028B.cs", DisplayName = "U+2028")]
    [DataRow("A\u2029B.cs", DisplayName = "U+2029")]
    [DataRow("A\u0085B.cs", DisplayName = "U+0085")]
    [DataRow("A\rB.cs", DisplayName = "CR")]
    [DataRow("A\u2028#pragma x.cs", DisplayName = "Directive that compiles")]
    public async Task FixIsWithheldForAFileNameThatEndsALineCommentOfTheHeader(string fileName)
    {
        await VerifyFixIsWithheldForFileName(fileName, "namespace N;\n", "// {fileName}", "// D.cs");
    }

    /// <summary>
    /// Verifies that no fix is offered for a file whose name gives the header an empty line, although the result would compile
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-009")]
    public async Task FixIsWithheldForAFileNameThatGivesTheHeaderAnEmptyLine()
    {
        await VerifyFixIsWithheldForFileName("A.cs\u2028", "namespace N;\n", "// {fileName}\n// c", "// D.cs\n// c");
    }

    /// <summary>
    /// Verifies that no fix is offered for such a file name when the placeholder for it stands in the value of another one
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-009")]
    [Requirement("RH8402-010")]
    public async Task FixIsWithheldForAFileNameInsideAPlaceholderValue()
    {
        await VerifyFixIsWithheldForFileName("A\u2028B.cs",
                                             "namespace N;\n",
                                             "// {company}",
                                             "// D.cs",
                                             company: "{fileName}");
    }

    /// <summary>
    /// Verifies that no fix is offered for such a file name when the file has an old header the fix would replace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-009")]
    public async Task FixIsWithheldForAFileNameThatBreaksTheHeaderInFrontOfAnOldHeader()
    {
        await VerifyFixIsWithheldForFileName("A\u2028B.cs", "// Copyright Old\nnamespace N;\n", "// {fileName}", "// D.cs");
    }

    /// <summary>
    /// Verifies that no fix is offered for such a file name when the file starts with a <c>#!</c> line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-009")]
    [Requirement("RH8402-008")]
    public async Task FixIsWithheldForAFileNameThatBreaksTheHeaderBehindTheShebangLine()
    {
        await VerifyFixIsWithheldForFileName("A\u2028B.cs",
                                             $"{ShebangLine}\n{Statement}\n",
                                             "// {fileName}",
                                             "// D.cs",
                                             ApplyFileBasedProgramToTestProject);
    }

    /// <summary>
    /// Verifies that the fix is offered for a file name with U+2028 when the header is a delimited comment, which the line
    /// terminator does not end: the header is one comment on two lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-009")]
    public async Task FixWritesADelimitedHeaderForAFileNameWithALineTerminator()
    {
        await VerifySpecificationFileFix("namespace N;\n", "/* A\nB.cs */\nnamespace N;\n", "/* {fileName} */", filePath: "/0/A\u2028B.cs");
        await VerifySpecificationFileFix("namespace N;\r\n", "/* A\r\nB.cs */\r\nnamespace N;\r\n", "/* {fileName} */", filePath: "/0/A\u2028B.cs");
    }

    /// <summary>
    /// Verifies that the fix is offered for a file whose name holds text in braces, which is no placeholder
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    [Requirement("RH8402-005")]
    [Requirement("RH8402-010")]
    public async Task FixWritesTheHeaderForAFileNameWithBraces()
    {
        await VerifySpecificationFileFix("namespace N;\n", "// Plain {x}.cs\nnamespace N;\n", "// {fileName}", filePath: "/0/Plain {x}.cs");
        await VerifySpecificationFileFix("namespace N;\r\n", "// Plain {x}.cs\r\nnamespace N;\r\n", "// {fileName}", filePath: "/0/Plain {x}.cs");
    }

    /// <summary>
    /// Verifies that a header that is a comment only once its placeholder is filled in is expected and written by the fix
    /// </summary>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="company">Value of the placeholder <c>{company}</c></param>
    /// <param name="header">Expected header</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    [Requirement("RH8402-005")]
    [DataRow("{company}", "// A", "// A", DisplayName = "Whole header")]
    [DataRow("/* {company}", "A */", "/* A */", DisplayName = "End of the comment")]
    public async Task FixWritesAHeaderThatIsACommentOnlyOnceItsPlaceholderIsFilledIn(string copyrightText, string company, string header)
    {
        await VerifySpecificationFileFix("namespace N;\n", $"{header}\nnamespace N;\n", copyrightText, company: company);
        await VerifySpecificationFileFix("namespace N;\r\n", $"{header}\r\nnamespace N;\r\n", copyrightText, company: company);
    }

    /// <summary>
    /// Verifies that a placeholder inside a value is filled in, however many values lead to it and wherever else it is written,
    /// with the same header in either order of the settings
    /// </summary>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="header">Expected header</param>
    /// <param name="settings">The other settings as <c>name=value</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-002")]
    [Requirement("RH8402-010")]
    [DataRow("// {a}", "// X", "a={b}", "b=X", DisplayName = "Setting inside a value")]
    [DataRow("// {a}", "// X", "a={b}", "b={c}", "c=X", DisplayName = "Setting inside the value of a value")]
    [DataRow("// {a} {b}", "// X X", "a={b}", "b=X", DisplayName = "Setting inside a value and in the text")]
    [DataRow("// {a}", "// X", "a={my key}", "my key=X", DisplayName = "Name with a space inside a value")]
    [DataRow("// {a}", "// C.cs", "a={fileName}", DisplayName = "File name inside a value")]
    [DataRow("// {a}", "// C.cs", "a={b}", "b={fileName}", DisplayName = "File name inside the value of a value")]
    [DataRow("{a}", "// X", "a={b}", "b=// X", DisplayName = "Comment inside a value")]
    public async Task PlaceholderInsideAPlaceholderValueIsFilledIn(string copyrightText, string header, params string[] settings)
    {
        await VerifyHeaderInAnyOrderOfTheSettings(copyrightText, header, settings);
    }

    /// <summary>
    /// Verifies that a placeholder inside its own value, directly or through other values, and a placeholder without a setting
    /// stay as written, with the same header in either order of the settings
    /// </summary>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="header">Expected header</param>
    /// <param name="settings">The other settings as <c>name=value</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-010")]
    [DataRow("// {a}", "// {c}", "a={c}", DisplayName = "No setting")]
    [DataRow("// {a}", "// {a}", "a={a}", DisplayName = "Own value")]
    [DataRow("// {a}", "// {a} X", "a={a} {b}", "b=X", DisplayName = "Own value next to another placeholder")]
    [DataRow("// {a}", "// {a}", "a={b}", "b={a}", DisplayName = "Own value through one value")]
    [DataRow("// {a}", "// {a}", "a={b}", "b={c}", "c={a}", DisplayName = "Own value through two values")]
    [DataRow("// {a}", "// {b}", "a={b}", "b={c}", "c={b}", DisplayName = "Own value behind another value")]
    [DataRow("// {a}", "// 12{a}", "a=1{b}", "b=2{a}", DisplayName = "Text around the placeholders")]
    [DataRow("// {a} {b}", "// 12{a} 21{b}", "a=1{b}", "b=2{a}", DisplayName = "Both in the text")]
    public async Task PlaceholderInsideItsOwnValueOrWithoutASettingStaysAsWritten(string copyrightText, string header, params string[] settings)
    {
        await VerifyHeaderInAnyOrderOfTheSettings(copyrightText, header, settings);
    }

    /// <summary>
    /// Verifies that a placeholder in the copyright text whose name needs no setting is written to the header as it stands when it
    /// has none, and that a file with this header is not reported
    /// </summary>
    /// <param name="copyrightText">Configured copyright text, which is also the expected header</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-010")]
    [Requirement("RH0001-006")]
    [DataRow("// {my key}", DisplayName = "Space")]
    [DataRow("// {company-name}", DisplayName = "Hyphen")]
    [DataRow("// {2026}", DisplayName = "Digit at the start")]
    [DataRow("// {\u00E9}", DisplayName = "Letter outside ASCII")]
    [DataRow("// {}", DisplayName = "Empty name")]
    public async Task PlaceholderWhoseNameNeedsNoSettingStaysAsWrittenWithoutOne(string copyrightText)
    {
        await VerifyHeaderInAnyOrderOfTheSettings(copyrightText, copyrightText, []);
    }

    /// <summary>
    /// Verifies that text that has the form of a placeholder only once another placeholder is filled in stays as it is, with the
    /// same header in either order of the settings
    /// </summary>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="header">Expected header</param>
    /// <param name="settings">The other settings as <c>name=value</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-010")]
    [DataRow("// {{a}}", "// {b}", "a=b", "b=X", DisplayName = "Braces around a placeholder")]
    [DataRow("// {{a}}", "// {b}", "a=b", DisplayName = "Braces around a placeholder, no setting")]
    [DataRow("// {{a}}", "// {fileName}", "a=fileName", DisplayName = "Braces around a placeholder, file name")]
    [DataRow("// {a{b}}", "// {a1}", "b=1", "a1=X", DisplayName = "Placeholder inside a name")]
    [DataRow("// {a{b}}", "// {a}", "b=", "a=X", DisplayName = "Empty value inside a name")]
    [DataRow("// {a}", "// {c}", "a={{b}}", "b=c", "c=X", DisplayName = "Braces inside a value")]
    [DataRow("// {a}c}", "// {c}", "a={", "c=X", DisplayName = "Opening brace from a value")]
    public async Task TextThatOnlyBecomesAPlaceholderOnceAnotherOneIsFilledInStaysAsItIs(string copyrightText,
                                                                                         string header,
                                                                                         params string[] settings)
    {
        await VerifyHeaderInAnyOrderOfTheSettings(copyrightText, header, settings);
    }

    /// <summary>
    /// Verifies that the name of a placeholder holds no brace, also when a setting has such a name, while any other name can be
    /// one, with the same header in either order of the settings
    /// </summary>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="header">Expected header</param>
    /// <param name="settings">The other settings as <c>name=value</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-010")]
    [DataRow("// {{a}}", "// {Y}", "a=Y", "{a}=X", DisplayName = "Setting named {a}")]
    [DataRow("// {a}}", "// Y}", "a=Y", "a}=X", DisplayName = "Setting named a}")]
    [DataRow("// {{my key}}", "// {{my key}}", "{my key}=X", DisplayName = "Setting named {my key} alone")]
    [DataRow("// {my key}", "// X", "my key=X", DisplayName = "Setting named my key")]
    public async Task NameOfAPlaceholderHoldsNoBrace(string copyrightText, string header, params string[] settings)
    {
        await VerifyHeaderInAnyOrderOfTheSettings(copyrightText, header, settings);
    }

    /// <summary>
    /// Verifies that a file that starts with a header whose placeholder is not filled in, or is filled in although it is not
    /// written out, is reported in either order of the settings
    /// </summary>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="oldHeader">Header the file starts with</param>
    /// <param name="settings">The other settings as <c>name=value</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-010")]
    [DataRow("// {a}", "// {b}", "a={b}", "b=X", DisplayName = "Placeholder inside a value")]
    [DataRow("// {{a}}", "// X", "a=b", "b=X", DisplayName = "Braces around a placeholder")]
    public async Task FileWithTheHeaderOfTheOtherReadingIsReported(string copyrightText, string oldHeader, params string[] settings)
    {
        foreach (var orderedSettings in new[] { settings, Enumerable.Reverse(settings).ToArray() })
        {
            await VerifySpecificationFile($"{oldHeader}\nnamespace N;\n",
                                          CreateCopyrightConfiguration(copyrightText, ParseSettings(orderedSettings)),
                                          CreateSpecificationFileDiagnostic());
        }
    }

    /// <summary>
    /// Verifies that text in the file's name that looks like a placeholder stays as it is, also when a setting has that name and
    /// when <c>{fileName}</c> stands inside a value
    /// </summary>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="company">Value of the placeholder <c>{company}</c></param>
    /// <param name="fileName">Name of the checked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH8402-010")]
    [DataRow("// {fileName}", "Example", "{company}.cs", DisplayName = "File name in the text")]
    [DataRow("// {company}", "{fileName}", "{company}.cs", DisplayName = "File name inside a value")]
    [DataRow("// {fileName}", "Example", "{fileName}.cs", DisplayName = "File name that names itself")]
    public async Task PlaceholderInTheNameOfTheFileStaysAsItIs(string copyrightText, string company, string fileName)
    {
        await VerifySpecificationFileFix("namespace N;\n",
                                         $"// {fileName}\nnamespace N;\n",
                                         copyrightText,
                                         filePath: $"/0/{fileName}",
                                         company: company);
        await VerifySpecificationFileFix("namespace N;\r\n",
                                         $"// {fileName}\r\nnamespace N;\r\n",
                                         copyrightText,
                                         filePath: $"/0/{fileName}",
                                         company: company);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates a copyright configuration
    /// </summary>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="placeholders">Placeholder values</param>
    /// <returns>Serialized configuration</returns>
    private static string CreateCopyrightConfiguration(string copyrightText, params (string Name, string Value)[] placeholders)
    {
        var copyrightConfiguration = new Dictionary<string, string>
                                     {
                                         ["copyrightText"] = copyrightText
                                     };

        foreach (var (name, value) in placeholders)
        {
            copyrightConfiguration[name] = value;
        }

        return JsonSerializer.Serialize(new Dictionary<string, Dictionary<string, string>>
                                        {
                                            ["copyright"] = copyrightConfiguration
                                        });
    }

    /// <summary>
    /// Parses the settings of a test case
    /// </summary>
    /// <param name="settings">Settings as <c>name=value</c></param>
    /// <returns>Names and values</returns>
    private static (string Name, string Value)[] ParseSettings(string[] settings)
    {
        return settings.Select(static setting => setting.Split('=', 2))
                       .Select(static setting => (setting[0], setting[1]))
                       .ToArray();
    }

    /// <summary>
    /// Verifies that the fix writes the expected header, which the analyzer then accepts, with the settings in the given and in
    /// the reversed order, with LF and with CRLF line breaks
    /// </summary>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="header">Expected header</param>
    /// <param name="settings">The other settings as <c>name=value</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyHeaderInAnyOrderOfTheSettings(string copyrightText, string header, string[] settings)
    {
        foreach (var orderedSettings in new[] { settings, Enumerable.Reverse(settings).ToArray() })
        {
            var configuration = CreateCopyrightConfiguration(copyrightText, ParseSettings(orderedSettings));

            await VerifySpecificationFileFixForConfiguration("namespace N;\n", $"{header}\nnamespace N;\n", configuration);
            await VerifySpecificationFileFixForConfiguration("namespace N;\r\n", $"{header}\r\nnamespace N;\r\n", configuration);
        }
    }

    /// <summary>
    /// Creates the configuration that the specification examples use
    /// </summary>
    /// <returns>Serialized configuration</returns>
    private static string CreateSpecificationConfiguration()
    {
        return CreateCopyrightConfiguration(SpecificationCopyrightText, ("company", "Example"));
    }

    /// <summary>
    /// Creates the diagnostic expected at the start of the checked file
    /// </summary>
    /// <param name="filePath">Path of the checked file</param>
    /// <returns>Expected diagnostic</returns>
    private static DiagnosticResult CreateSpecificationFileDiagnostic(string filePath = SpecificationFilePath)
    {
        return Diagnostic(RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.DiagnosticId).WithSpan(filePath, 1, 1, 1, 1)
                                                                                                        .WithMessage(MessageFormat);
    }

    /// <summary>
    /// Verifies the analyzer on the file that the specification examples check
    /// </summary>
    /// <param name="source">Text of the checked file</param>
    /// <param name="configuration">Serialized configuration</param>
    /// <param name="expected">Expected diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySpecificationFile(string source, string configuration, params DiagnosticResult[] expected)
    {
        await VerifySpecificationFile(source, configuration, null, expected);
    }

    /// <summary>
    /// Verifies the analyzer on the file that the specification examples check, with additional configuration of the
    /// test
    /// </summary>
    /// <param name="source">Text of the checked file</param>
    /// <param name="configuration">Serialized configuration</param>
    /// <param name="onConfigure">Additional configuration of the test, applied after the checked file and the configuration are set</param>
    /// <param name="expected">Expected diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySpecificationFile(string source,
                                                      string configuration,
                                                      Action<CSharpAnalyzerVerifierTest<RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer>> onConfigure,
                                                      params DiagnosticResult[] expected)
    {
        await Verify(source,
                     test =>
                     {
                         test.TestState.Sources.Clear();
                         test.TestState.Sources.Add((SpecificationFilePath, source));
                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.TestBehaviors |= TestBehaviors.SkipSuppressionCheck;

                         onConfigure?.Invoke(test);
                     },
                     expected);
    }

    /// <summary>
    /// Verifies the diagnostic and the code fix on the file that the specification examples check
    /// </summary>
    /// <param name="source">Text of the checked file</param>
    /// <param name="fixedSource">Expected text after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySpecificationFileFix(string source, string fixedSource)
    {
        await VerifySpecificationFileFix(source, fixedSource, SpecificationCopyrightText);
    }

    /// <summary>
    /// Verifies the diagnostic and the code fix on the file that the specification examples check, with the given
    /// configured copyright text
    /// </summary>
    /// <param name="source">Text of the checked file</param>
    /// <param name="fixedSource">Expected text after the fix</param>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="solutionTransform">Transform of the test project, or <see langword="null"/> for none</param>
    /// <param name="compilerDiagnostics">Compiler diagnostics the test checks</param>
    /// <param name="filePath">Path of the checked file</param>
    /// <param name="company">Value of the placeholder <c>{company}</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySpecificationFileFix(string source,
                                                         string fixedSource,
                                                         string copyrightText,
                                                         Func<Solution, ProjectId, Solution> solutionTransform = null,
                                                         CompilerDiagnostics compilerDiagnostics = CompilerDiagnostics.Errors,
                                                         string filePath = SpecificationFilePath,
                                                         string company = "Example")
    {
        await VerifySpecificationFileFixForConfiguration(source,
                                                         fixedSource,
                                                         CreateCopyrightConfiguration(copyrightText, ("company", company)),
                                                         solutionTransform,
                                                         compilerDiagnostics,
                                                         filePath);
    }

    /// <summary>
    /// Verifies the diagnostic and the code fix on the file that the specification examples check, with the given configuration
    /// </summary>
    /// <param name="source">Text of the checked file</param>
    /// <param name="fixedSource">Expected text after the fix</param>
    /// <param name="configuration">Serialized configuration</param>
    /// <param name="solutionTransform">Transform of the test project, or <see langword="null"/> for none</param>
    /// <param name="compilerDiagnostics">Compiler diagnostics the test checks</param>
    /// <param name="filePath">Path of the checked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySpecificationFileFixForConfiguration(string source,
                                                                         string fixedSource,
                                                                         string configuration,
                                                                         Func<Solution, ProjectId, Solution> solutionTransform = null,
                                                                         CompilerDiagnostics compilerDiagnostics = CompilerDiagnostics.Errors,
                                                                         string filePath = SpecificationFilePath)
    {
        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Clear();
                         test.TestState.Sources.Add((filePath, source));
                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.FixedState.Sources.Clear();
                         test.FixedState.Sources.Add((filePath, fixedSource));
                         test.FixedState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.TestBehaviors |= TestBehaviors.SkipSuppressionCheck;
                         test.CompilerDiagnostics = compilerDiagnostics;

                         if (solutionTransform != null)
                         {
                             test.SolutionTransforms.Add(solutionTransform);
                         }
                     },
                     CreateSpecificationFileDiagnostic(filePath));
    }

    /// <summary>
    /// Verifies the diagnostic and the code fix on the file that the specification examples check, with the given
    /// configured copyright text, with LF and with CRLF line breaks
    /// </summary>
    /// <param name="source">Text of the checked file, with LF line breaks</param>
    /// <param name="fixedSource">Expected text after the fix, with LF line breaks</param>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySpecificationFileFixInBothLineEndings(string source, string fixedSource, string copyrightText)
    {
        await VerifySpecificationFileFix(source, fixedSource, copyrightText);
        await VerifySpecificationFileFix(source.Replace("\n", "\r\n", StringComparison.Ordinal),
                                         fixedSource.Replace("\n", "\r\n", StringComparison.Ordinal),
                                         copyrightText);
    }

    /// <summary>
    /// Verifies that the file that the specification examples check is not reported with the given configured copyright text
    /// </summary>
    /// <param name="source">Text of the checked file</param>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySpecificationFileIsNotReported(string source, string copyrightText)
    {
        await VerifySpecificationFile(source, CreateCopyrightConfiguration(copyrightText, ("company", "Example")));
    }

    /// <summary>
    /// Verifies that the file that the specification examples check is reported without a fix: Fix All writes the header of
    /// another file only, and leaves the checked file as written and reported
    /// </summary>
    /// <param name="source">Text of the checked file</param>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="otherHeader">The header the fix writes to the other file, <c>D.cs</c></param>
    /// <param name="solutionTransform">Transform of the test project, or <see langword="null"/> for none</param>
    /// <param name="filePath">Path of the checked file</param>
    /// <param name="company">Value of the placeholder <c>{company}</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixIsWithheld(string source,
                                                  string copyrightText,
                                                  string otherHeader,
                                                  Func<Solution, ProjectId, Solution> solutionTransform = null,
                                                  string filePath = SpecificationFilePath,
                                                  string company = "Example")
    {
        const string otherSource = "namespace M;\n";
        const string otherPath = "/0/D.cs";

        var otherFixedSource = $"{otherHeader}\n{otherSource}";
        var configuration = CreateCopyrightConfiguration(copyrightText, ("company", company));

        await Verify(source,
                     source,
                     test =>
                     {
                         test.TestState.Sources.Clear();
                         test.TestState.Sources.Add((filePath, source));
                         test.TestState.Sources.Add((otherPath, otherSource));
                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.FixedState.Sources.Clear();
                         test.FixedState.Sources.Add((filePath, source));
                         test.FixedState.Sources.Add((otherPath, otherFixedSource));
                         test.FixedState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.FixedState.ExpectedDiagnostics.Add(CreateSpecificationFileDiagnostic(filePath));
                         test.BatchFixedState.ExpectedDiagnostics.Add(CreateSpecificationFileDiagnostic(filePath));
                         test.TestBehaviors |= TestBehaviors.SkipSuppressionCheck;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;

                         if (solutionTransform != null)
                         {
                             test.SolutionTransforms.Add(solutionTransform);
                         }
                     },
                     CreateSpecificationFileDiagnostic(filePath),
                     Diagnostic(RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.DiagnosticId).WithSpan(otherPath, 1, 1, 1, 1)
                                                                                                              .WithMessage(MessageFormat));
    }

    /// <summary>
    /// Verifies that the checked file is reported without a fix because of its name, with LF and with CRLF line breaks: no code
    /// action is registered for it, and Fix All writes the header of another file only
    /// </summary>
    /// <param name="fileName">Name of the checked file</param>
    /// <param name="source">Text of the checked file, with LF line breaks</param>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="otherHeader">The header the fix writes to the other file, <c>D.cs</c></param>
    /// <param name="solutionTransform">Transform of the test project, or <see langword="null"/> for none</param>
    /// <param name="company">Value of the placeholder <c>{company}</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixIsWithheldForFileName(string fileName,
                                                             string source,
                                                             string copyrightText,
                                                             string otherHeader,
                                                             Func<Solution, ProjectId, Solution> solutionTransform = null,
                                                             string company = "Example")
    {
        var filePath = $"/0/{fileName}";

        foreach (var checkedSource in new[] { source, source.Replace("\n", "\r\n", StringComparison.Ordinal) })
        {
            Assert.AreEqual(0,
                            await CountRegisteredFixesAsync(filePath, checkedSource, copyrightText, company),
                            "No code action must be registered.");

            await VerifyFixIsWithheld(checkedSource,
                                      copyrightText,
                                      otherHeader,
                                      solutionTransform,
                                      filePath,
                                      company);
        }
    }

    /// <summary>
    /// Counts the code actions the code fix registers for a file that does not start with the configured header
    /// </summary>
    /// <param name="filePath">Path of the checked file</param>
    /// <param name="source">Text of the checked file</param>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <param name="company">Value of the placeholder <c>{company}</c></param>
    /// <returns>Number of registered code actions</returns>
    private static async Task<int> CountRegisteredFixesAsync(string filePath, string source, string copyrightText, string company)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var projectId = ProjectId.CreateNewId();
            var documentId = DocumentId.CreateNewId(projectId);
            var configuration = CreateCopyrightConfiguration(copyrightText, ("company", company));
            var document = workspace.CurrentSolution
                                    .AddProject(projectId, "TestProject", "TestProject", LanguageNames.CSharp)
                                    .AddDocument(documentId, Path.GetFileName(filePath), SourceText.From(source), filePath: filePath)
                                    .AddAdditionalDocument(DocumentId.CreateNewId(projectId),
                                                           "reihitsu.json",
                                                           SourceText.From(configuration),
                                                           filePath: "/0/reihitsu.json")
                                    .GetDocument(documentId);
            var syntaxTree = await document.GetSyntaxTreeAsync(CancellationToken.None);
            var descriptor = new RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer().SupportedDiagnostics[0];
            var registeredFixes = 0;

            await new RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider().RegisterCodeFixesAsync(new CodeFixContext(document,
                                                                                                                                          Microsoft.CodeAnalysis.Diagnostic.Create(descriptor,
                                                                                                                                                                                   Location.Create(syntaxTree,
                                                                                                                                                                                                   default)),
                                                                                                                                          (_,
                                                                                                                                           _) => registeredFixes++,
                                                                                                                                          CancellationToken.None));

            return registeredFixes;
        }
    }

    /// <summary>
    /// Verifies the diagnostic and the code fix on the file that the specification examples check, in a syntax tree
    /// whose documentation mode is none
    /// </summary>
    /// <param name="source">Text of the checked file</param>
    /// <param name="fixedSource">Expected text after the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySpecificationFileFixWhenDocumentationModeIsNone(string source, string fixedSource)
    {
        var configuration = CreateSpecificationConfiguration();

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Clear();
                         test.TestState.Sources.Add((SpecificationFilePath, source));
                         test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.FixedState.Sources.Clear();
                         test.FixedState.Sources.Add((SpecificationFilePath, fixedSource));
                         test.FixedState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         test.TestBehaviors |= TestBehaviors.SkipSuppressionCheck;
                         test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject);
                     },
                     CreateSpecificationFileDiagnostic());
    }

    /// <summary>
    /// Applies the compiler's support for file-based programs to the test project, without which a <c>#!</c> or a <c>#:</c> line is
    /// a compile error of its own
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <returns>Solution</returns>
    private static Solution ApplyFileBasedProgramFeatureToTestProject(Solution solution, ProjectId projectId)
    {
        var parseOptions = (CSharpParseOptions)solution.GetProject(projectId).ParseOptions;

        return solution.WithProjectParseOptions(projectId, parseOptions.WithFeatures([new KeyValuePair<string, string>("FileBasedProgram", "true")]));
    }

    /// <summary>
    /// Makes the test project a file-based program, so its file can hold a <c>#!</c> line, <c>#:</c> lines, and top-level statements
    /// </summary>
    /// <param name="solution">Solution</param>
    /// <param name="projectId">Project ID</param>
    /// <returns>Solution</returns>
    private static Solution ApplyFileBasedProgramToTestProject(Solution solution, ProjectId projectId)
    {
        var compilationOptions = solution.GetProject(projectId).CompilationOptions;

        return ApplyFileBasedProgramFeatureToTestProject(solution, projectId).WithProjectCompilationOptions(projectId,
                                                                                                            compilationOptions.WithOutputKind(OutputKind.ConsoleApplication));
    }

    /// <summary>
    /// Verifies the diagnostic and the code fix on a file-based program, with LF and with CRLF line breaks
    /// </summary>
    /// <param name="source">Text of the checked file, with LF line breaks</param>
    /// <param name="fixedSource">Expected text after the fix, with LF line breaks</param>
    /// <param name="copyrightText">Configured copyright text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFileBasedProgramFixInBothLineEndings(string source, string fixedSource, string copyrightText)
    {
        await VerifySpecificationFileFix(source, fixedSource, copyrightText, ApplyFileBasedProgramToTestProject);
        await VerifySpecificationFileFix(source.Replace("\n", "\r\n", StringComparison.Ordinal),
                                         fixedSource.Replace("\n", "\r\n", StringComparison.Ordinal),
                                         copyrightText,
                                         ApplyFileBasedProgramToTestProject);
    }

    /// <summary>
    /// Verifies the diagnostic and the code fix on a file that does not compile, before and after the fix
    /// </summary>
    /// <param name="source">Text of the checked file</param>
    /// <param name="fixedSource">Expected text after the fix</param>
    /// <param name="solutionTransform">Transform of the test project, or <see langword="null"/> for none</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifySpecificationFileFixIgnoringCompilerErrors(string source,
                                                                               string fixedSource,
                                                                               Func<Solution, ProjectId, Solution> solutionTransform)
    {
        await VerifySpecificationFileFix(source, fixedSource, SpecificationCopyrightText, solutionTransform, CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that a file-based program is not reported
    /// </summary>
    /// <param name="source">Text of the checked file</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFileBasedProgramIsNotReported(string source)
    {
        await VerifySpecificationFile(source,
                                      CreateSpecificationConfiguration(),
                                      test => test.SolutionTransforms.Add(ApplyFileBasedProgramToTestProject));
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string template = "// <copyright file=\"{fileName}\" company=\"{companyName}\">\n// Copyright (c) {companyName}. All rights reserved.\n// </copyright>";

        const string secondSource = """
                                    namespace TestNamespace
                                    {
                                    }
                                    """;
        const string secondFixedSource = """
                                         // <copyright file="Test1.cs" company="Example Software">
                                         // Copyright (c) Example Software. All rights reserved.
                                         // </copyright>
                                         namespace TestNamespace
                                         {
                                         }
                                         """;
        const string fixedCode = """
                                 // <copyright file="Test0.cs" company="Example Software">
                                 // Copyright (c) Example Software. All rights reserved.
                                 // </copyright>
                                 namespace TestNamespace
                                 {
                                 }
                                 """;

        // This rule reports at most one diagnostic per file, so the Fix All scenario needs two documents to
        // report two diagnostics at all. The {fileName} placeholder in the template makes the scenario prove
        // the header is resolved per document rather than reusing the first document's resolved header
        return new FixAllScenario(TestCode,
                                  fixedCode,
                                  [
                                      Diagnostic(RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.DiagnosticId).WithSpan("/0/Test0.cs",
                                                                                                                                         1,
                                                                                                                                         1,
                                                                                                                                         1,
                                                                                                                                         1)
                                                                                                                               .WithMessage(MessageFormat),
                                      Diagnostic(RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.DiagnosticId).WithSpan("/0/Test1.cs",
                                                                                                                                         1,
                                                                                                                                         1,
                                                                                                                                         1,
                                                                                                                                         1)
                                                                                                                               .WithMessage(MessageFormat)
                                  ],
                                  config =>
                                  {
                                      var configuration = CreateCopyrightConfiguration(template, ("companyName", "Example Software"));

                                      config.TestState.Sources.Add(("/0/Test1.cs", secondSource));
                                      config.FixedState.Sources.Add(("/0/Test1.cs", secondFixedSource));
                                      config.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                                      config.FixedState.AdditionalFiles.Add(("reihitsu.json", configuration));
                                      config.TestBehaviors |= TestBehaviors.SkipSuppressionCheck;

                                      // Fix All in document scope corrects one document per iteration, and this rule reports at most one
                                      // diagnostic per file, so two documents need at most two iterations
                                      config.NumberOfFixAllIterations = -2;
                                  });
    }

    #endregion // BatchCodeFixTestsBase
}