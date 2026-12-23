using System.Globalization;
using System.IO;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Tooling.Test.Helpers;

namespace Reihitsu.Tooling.Test.Unit;

/// <summary>
/// Tests for the <c>--diagnostics-only</c> mode of <see cref="CodeFixRunCommand"/>: it lists every diagnostic of the
/// requested rule that each fixture produces under both line endings, with its span and message, applies no code fix,
/// and runs for a rule with a code fix as well as for a rule without one
/// </summary>
[TestClass]
public sealed class CodeFixRunCommandDiagnosticsOnlyTests
{
    #region Constants

    /// <summary>
    /// The option that selects the mode
    /// </summary>
    private const string DiagnosticsOnlyOption = "--diagnostics-only";

    /// <summary>
    /// Diagnostic ID of a rule with a code fix, which reports the second declarator of a combined field declaration
    /// </summary>
    private const string CombinedFieldsDiagnosticId = "RH7101";

    /// <summary>
    /// Diagnostic ID of a rule that reports but ships no code fix, which reports the identifier of an undocumented
    /// non-private enum
    /// </summary>
    private const string DiagnosticIdWithoutCodeFix = "RH8011";

    /// <summary>
    /// Diagnostic ID of the rule for a function body whose braces share a line, which reports a lambda inside a non-verbatim
    /// interpolation only from C# 11 on
    /// </summary>
    private const string SharedLineBracesDiagnosticId = "RH5417";

    /// <summary>
    /// A type carrying one combined field declaration. RH7101 reports <c>_second</c> at line 3, columns 25 to 32
    /// </summary>
    private const string CombinedFieldSource = "internal class Sample\n{\n    private int _first, _second;\n}\n";

    /// <summary>
    /// A type carrying three combined field declarations. RH7101 reports <c>_b</c>, <c>_d</c>, and <c>_f</c> at lines 3, 5,
    /// and 7, columns 21 to 23
    /// </summary>
    private const string ThreeCombinedFieldsSource = "internal class Sample\n{\n    private int _a, _b;\n\n    private int _c, _d;\n\n    private int _e, _f;\n}\n";

    /// <summary>
    /// A type carrying a single declarator, which RH7101 never reports
    /// </summary>
    private const string SingleDeclaratorSource = "internal class Sample\n{\n    private int _first;\n}\n";

    /// <summary>
    /// An undocumented public enum. RH8011 reports <c>Direction</c> at line 1, columns 13 to 22
    /// </summary>
    private const string UndocumentedEnumSource = "public enum Direction\n{\n    North\n}\n";

    /// <summary>
    /// A lambda with a one-line block body inside a non-verbatim interpolation
    /// </summary>
    private const string LambdaInInterpolationSource = "using System;\n\nclass C\n{\n    string M() => $\"{((Func<int>)(() => { return 1; }))()}\";\n}\n";

    /// <summary>
    /// A file declaring a union, which parses only from C# 15 on
    /// </summary>
    private const string UnionSource = "public union Pet(Cat, Dog)\n{\n    public int Legs() => 4;\n}\n\npublic class Cat { }\n\npublic class Dog { }\n";

    /// <summary>
    /// Diagnostic ID of the only rule whose descriptor is disabled by default, which reports a type that mixes member kinds
    /// without regions
    /// </summary>
    private const string DisabledByDefaultDiagnosticId = "RH7305A";

    /// <summary>
    /// Diagnostic ID of the cognitive-complexity rule, which ships no code fix and whose message carries the measured
    /// complexity and the limit as arguments
    /// </summary>
    private const string ComplexityDiagnosticId = "RH2009";

    /// <summary>
    /// Diagnostic ID of the rule for expression-bodied finalizers, which reports the whole arrow clause
    /// </summary>
    private const string ExpressionFinalizerDiagnosticId = "RH3207";

    /// <summary>
    /// A class with a property and a method outside regions. RH7305A reports <c>Example</c> at line 1, columns 16 to 23
    /// </summary>
    private const string MixedMemberKindsSource = "internal class Example\n{\n    public string Name { get; set; }\n\n    internal void Save()\n    {\n    }\n}\n";

    /// <summary>
    /// A method with six nested <c>if</c> statements, a cognitive complexity of 1 + 2 + 3 + 4 + 5 + 6 = 21 over the default
    /// limit of 15. RH2009 reports <c>M</c> at line 3, columns 19 to 20
    /// </summary>
    private const string NestedConditionsSource = "internal class Complex\n{\n    internal void M(bool a)\n    {\n        if (a) { if (a) { if (a) { if (a) { if (a) { if (a) { } } } } } }\n    }\n}\n";

    /// <summary>
    /// An expression-bodied finalizer whose arrow clause crosses a line break. RH3207 reports the clause from line 3,
    /// column 15 to line 4, column 14
    /// </summary>
    private const string MultiLineFinalizerSource = "internal class Sample\n{\n    ~Sample() => System.GC.KeepAlive(\n        this);\n}\n";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The message of an RH7101 diagnostic, read from the analyzer's descriptor so the tests follow its resource text
    /// </summary>
    private static readonly string _combinedFieldsMessage = GetMessage(new RH7101DoNotCombineFieldsAnalyzer(), CombinedFieldsDiagnosticId);

    /// <summary>
    /// The message of an RH8011 diagnostic, read from the analyzer's descriptor so the tests follow its resource text
    /// </summary>
    private static readonly string _undocumentedEnumMessage = GetMessage(new RH8011NonPrivateEnumsMustBeDocumentedAnalyzer(),
                                                                         DiagnosticIdWithoutCodeFix);

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that a rule without a code fix, which the code-fix mode refuses, lists its diagnostic with span and message
    /// under both line endings, wherever the option stands among the arguments
    /// </summary>
    /// <param name="optionFirst">Whether the option stands in front of the diagnostic ID</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task ExecuteAsyncListsTheDiagnosticsOfARuleWithoutCodeFix(bool optionFirst)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("Direction.cs", UndocumentedEnumSource);

            string[] arguments = optionFirst
                                     ? [DiagnosticsOnlyOption, DiagnosticIdWithoutCodeFix, fixture.Path]
                                     : [DiagnosticIdWithoutCodeFix, fixture.Path, DiagnosticsOnlyOption];

            // Act
            var (exitCode, output, error) = await RunAsync(arguments);

            // Assert
            var lines = CapturedOutput.SplitLines(output);

            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.AreEqual(string.Empty, error);
            Assert.Contains("RH8011 -> RH8011NonPrivateEnumsMustBeDocumentedAnalyzer", lines);
            Assert.Contains("== Direction.cs [LF] == 1 diagnostic(s)", lines);
            Assert.Contains("== Direction.cs [CRLF] == 1 diagnostic(s)", lines);
            Assert.AreEqual(2, lines.Count(line => line == $"Direction.cs(1,13)-(1,22): RH8011: {_undocumentedEnumMessage}"));
            Assert.DoesNotContain("no code fix provider", error);
        }
    }

    /// <summary>
    /// Verifies that a rule with a code fix lists its diagnostic and applies no fix: no fix status, no diff, and no
    /// compiler diagnostic of the fixture (CS0169 for the unused fields) in the listing
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncListsTheDiagnosticsOfARuleWithCodeFixWithoutFixing()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("combined.cs", CombinedFieldSource);

            // Act
            var (exitCode, output, error) = await RunAsync([CombinedFieldsDiagnosticId, fixture.Path, DiagnosticsOnlyOption]);

            // Assert
            var lines = CapturedOutput.SplitLines(output);

            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.AreEqual(string.Empty, error);
            Assert.Contains("RH7101 -> RH7101DoNotCombineFieldsAnalyzer", lines);
            Assert.Contains("== combined.cs [LF] == 1 diagnostic(s)", lines);
            Assert.Contains("== combined.cs [CRLF] == 1 diagnostic(s)", lines);
            Assert.AreEqual(2, lines.Count(line => line == $"combined.cs(3,25)-(3,32): RH7101: {_combinedFieldsMessage}"));
            Assert.DoesNotContain("CodeFixProvider", output);
            Assert.DoesNotContain("fixed", output);
            Assert.DoesNotContain("--- a/combined.cs", output);
            Assert.DoesNotContain("+    private int _second;", output);
            Assert.DoesNotContain("CS0169", output);
            Assert.AreEqual(CombinedFieldSource,
                            await File.ReadAllTextAsync(Path.Combine(fixture.Path, "combined.cs"), TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies that every diagnostic of a fixture is listed, in source order, and not only the first one the code-fix mode
    /// would fix
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncListsEveryDiagnosticOfAFixtureInSourceOrder()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("three.cs", ThreeCombinedFieldsSource);

            // Act
            var (exitCode, output, error) = await RunAsync([CombinedFieldsDiagnosticId, fixture.Path, DiagnosticsOnlyOption]);

            // Assert
            var lines = CapturedOutput.SplitLines(output).ToList();
            var lineFeedHeader = lines.IndexOf("== three.cs [LF] == 3 diagnostic(s)");
            var carriageReturnHeader = lines.IndexOf("== three.cs [CRLF] == 3 diagnostic(s)");

            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.IsGreaterThanOrEqualTo(0, lineFeedHeader);
            Assert.IsGreaterThan(lineFeedHeader, carriageReturnHeader);

            foreach (var header in new[] { lineFeedHeader, carriageReturnHeader })
            {
                Assert.AreEqual($"three.cs(3,21)-(3,23): RH7101: {_combinedFieldsMessage}", lines[header + 1]);
                Assert.AreEqual($"three.cs(5,21)-(5,23): RH7101: {_combinedFieldsMessage}", lines[header + 2]);
                Assert.AreEqual($"three.cs(7,21)-(7,23): RH7101: {_combinedFieldsMessage}", lines[header + 3]);
            }
        }
    }

    /// <summary>
    /// Verifies that a fixture without a diagnostic of the rule reads as no-diagnostic, lists nothing, and still exits with
    /// success, next to a reporting fixture in nested directory, and that the summary counts both
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncReportsNoDiagnosticNextToAReportingFixtureAndSummarizes()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("clean.cs", SingleDeclaratorSource);
            fixture.CreateFile("nested/combined.cs", CombinedFieldSource);

            // Act
            var (exitCode, output, error) = await RunAsync([CombinedFieldsDiagnosticId, fixture.Path, DiagnosticsOnlyOption]);

            // Assert
            var lines = CapturedOutput.SplitLines(output).ToList();
            var cleanHeader = lines.IndexOf("== clean.cs [LF] == no-diagnostic");

            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.IsGreaterThanOrEqualTo(0, cleanHeader);
            Assert.AreEqual("== clean.cs [CRLF] == no-diagnostic", lines[cleanHeader + 1]);
            Assert.Contains("== nested/combined.cs [LF] == 1 diagnostic(s)", lines);
            Assert.Contains("== nested/combined.cs [CRLF] == 1 diagnostic(s)", lines);
            Assert.AreEqual(2, lines.Count(line => line == $"nested/combined.cs(3,25)-(3,32): RH7101: {_combinedFieldsMessage}"));
            Assert.Contains("DIAGNOSTICS RUN: 2 fixture(s) x 2 endings — 2 diagnostic(s), 2 no-diagnostic, 0 analyzer-failure, 0 parse-error", lines);
            Assert.DoesNotContain("CODE-FIX RUN", output);
        }
    }

    /// <summary>
    /// Verifies that a fixture that does not parse is reported as a parse error and fails the run, so it never reads as a
    /// fixture without a diagnostic. The union parses under the newest version, so the parse check also proves that the
    /// mode honors <c>--lang-version</c>
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncReportsAParseErrorAsAToolFailure()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("Pet.cs", UnionSource);

            // Act
            var (exitCode, output, _) = await RunAsync([CombinedFieldsDiagnosticId, fixture.Path, DiagnosticsOnlyOption, "--lang-version", "14"]);
            var (defaultExitCode, defaultOutput, defaultError) = await RunAsync([CombinedFieldsDiagnosticId, fixture.Path, DiagnosticsOnlyOption]);

            // Assert
            var lines = CapturedOutput.SplitLines(output);
            var defaultLines = CapturedOutput.SplitLines(defaultOutput);

            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains("== Pet.cs [LF] == parse-error", lines);
            Assert.Contains("== Pet.cs [CRLF] == parse-error", lines);
            Assert.Contains("DIAGNOSTICS RUN: 1 fixture(s) x 2 endings — 0 diagnostic(s), 0 no-diagnostic, 0 analyzer-failure, 2 parse-error", lines);

            Assert.AreEqual(ExitCodes.Success, defaultExitCode, defaultError);
            Assert.Contains("== Pet.cs [LF] == no-diagnostic", defaultLines);
            Assert.Contains("== Pet.cs [CRLF] == no-diagnostic", defaultLines);
        }
    }

    /// <summary>
    /// Verifies that the analyzer runs in a project parsed with the version the option names: a lambda inside a non-verbatim
    /// interpolation is not reported under C# 10, and is reported from C# 11 on and without the option
    /// </summary>
    /// <param name="value">The language version value, or <see langword="null"/> for none</param>
    /// <param name="expectedStatus">The expected status of both line-ending arms</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [DataRow("10", "no-diagnostic")]
    [DataRow("11", "1 diagnostic(s)")]
    [DataRow(null, "1 diagnostic(s)")]
    public async Task ExecuteAsyncAnalyzesForTheRequestedLanguageVersion(string value, string expectedStatus)
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("L.cs", LambdaInInterpolationSource);

            string[] arguments = value == null
                                     ? [SharedLineBracesDiagnosticId, fixture.Path, DiagnosticsOnlyOption]
                                     : [SharedLineBracesDiagnosticId, fixture.Path, DiagnosticsOnlyOption, "--lang-version", value];

            // Act
            var (exitCode, output, error) = await RunAsync(arguments);

            // Assert
            var lines = CapturedOutput.SplitLines(output);

            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.Contains($"== L.cs [LF] == {expectedStatus}", lines);
            Assert.Contains($"== L.cs [CRLF] == {expectedStatus}", lines);
            Assert.AreEqual(string.Empty, error);
        }
    }

    /// <summary>
    /// Verifies that a diagnostic ID no analyzer reports fails before any fixture is listed
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncUnknownDiagnosticIdReturnsError()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("combined.cs", CombinedFieldSource);

            // Act
            var (exitCode, output, error) = await RunAsync(["RH9998", fixture.Path, DiagnosticsOnlyOption]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains("apply-fix: no analyzer reports 'RH9998'.", CapturedOutput.SplitLines(error));
            Assert.DoesNotContain("== combined.cs", output);
        }
    }

    /// <summary>
    /// Verifies that a rule whose descriptor is disabled by default is listed like any other rule, because the requested
    /// ID is turned on for the run, instead of reading as no-diagnostic. The rule enabled by default that reports the same
    /// type is not listed
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncListsTheDiagnosticsOfARuleDisabledByDefault()
    {
        // Arrange
        var analyzer = new RH7305ATypesShouldBeOrganizedWithRegionsForMultipleKindsAnalyzer();
        var message = GetMessage(analyzer, DisabledByDefaultDiagnosticId);

        Assert.IsFalse(analyzer.SupportedDiagnostics.Single(descriptor => descriptor.Id == DisabledByDefaultDiagnosticId).IsEnabledByDefault);

        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("Example.cs", MixedMemberKindsSource);

            // Act
            var (exitCode, output, error) = await RunAsync([DiagnosticsOnlyOption, DisabledByDefaultDiagnosticId, fixture.Path]);

            // Assert
            var lines = CapturedOutput.SplitLines(output);

            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.AreEqual(string.Empty, error);
            Assert.Contains("RH7305A -> RH7305ATypesShouldBeOrganizedWithRegionsForMultipleKindsAnalyzer", lines);
            Assert.Contains("== Example.cs [LF] == 1 diagnostic(s)", lines);
            Assert.Contains("== Example.cs [CRLF] == 1 diagnostic(s)", lines);
            Assert.AreEqual(2, lines.Count(line => line == $"Example.cs(1,16)-(1,23): RH7305A: {message}"));
            Assert.DoesNotContain("RH7305:", output);
            Assert.Contains("DIAGNOSTICS RUN: 1 fixture(s) x 2 endings — 2 diagnostic(s), 0 no-diagnostic, 0 analyzer-failure, 0 parse-error", lines);
        }
    }

    /// <summary>
    /// Verifies that the listed message is the descriptor's message format with the diagnostic's arguments filled in, not
    /// the unformatted format and not the title, for a rule without a code fix whose message carries arguments
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncListsTheFormattedMessageOfARuleWithMessageArguments()
    {
        // Arrange
        var descriptor = new RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer().SupportedDiagnostics.Single(obj => obj.Id
                                                                                                                         == ComplexityDiagnosticId);
        var messageFormat = descriptor.MessageFormat.ToString(CultureInfo.InvariantCulture);
        var message = string.Format(CultureInfo.InvariantCulture, messageFormat, 21, 15);

        Assert.Contains("{0}", messageFormat);
        Assert.Contains("{1}", messageFormat);

        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("Complex.cs", NestedConditionsSource);

            // Act
            var (exitCode, output, error) = await RunAsync([ComplexityDiagnosticId, fixture.Path, DiagnosticsOnlyOption]);

            // Assert
            var lines = CapturedOutput.SplitLines(output);

            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.AreEqual(string.Empty, error);
            Assert.Contains("== Complex.cs [LF] == 1 diagnostic(s)", lines);
            Assert.Contains("== Complex.cs [CRLF] == 1 diagnostic(s)", lines);
            Assert.AreEqual(2, lines.Count(line => line == $"Complex.cs(3,19)-(3,20): RH2009: {message}"));
            Assert.DoesNotContain("{0}", output);
            Assert.DoesNotContain("{1}", output);
        }
    }

    /// <summary>
    /// Verifies that a span crossing a line break is listed with its own end line and the end column on that line, under
    /// both line endings
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncListsASpanThatCrossesALineWithItsEndLine()
    {
        // Arrange
        var message = GetMessage(new RH3207ExpressionStyleFinalizersShouldNotBeUsedAnalyzer(), ExpressionFinalizerDiagnosticId);

        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("Sample.cs", MultiLineFinalizerSource);

            // Act
            var (exitCode, output, error) = await RunAsync([ExpressionFinalizerDiagnosticId, fixture.Path, DiagnosticsOnlyOption]);

            // Assert
            var lines = CapturedOutput.SplitLines(output);

            Assert.AreEqual(ExitCodes.Success, exitCode, error);
            Assert.AreEqual(string.Empty, error);
            Assert.Contains("== Sample.cs [LF] == 1 diagnostic(s)", lines);
            Assert.Contains("== Sample.cs [CRLF] == 1 diagnostic(s)", lines);
            Assert.AreEqual(2, lines.Count(line => line == $"Sample.cs(3,15)-(4,14): RH3207: {message}"));
            Assert.AreEqual(MultiLineFinalizerSource,
                            await File.ReadAllTextAsync(Path.Combine(fixture.Path, "Sample.cs"), TestContext.CancellationToken));
        }
    }

    /// <summary>
    /// Verifies that the iteration limit, which only the code-fix mode uses, is refused in the mode instead of being ignored
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRefusesMaximumIterations()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("combined.cs", CombinedFieldSource);

            // Act
            var (exitCode, output, error) = await RunAsync([
                                                               CombinedFieldsDiagnosticId,
                                                               fixture.Path,
                                                               DiagnosticsOnlyOption,
                                                               "--max-iterations",
                                                               "3"
                                                           ]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains("apply-fix: --max-iterations does not apply to --diagnostics-only.", CapturedOutput.SplitLines(error));
            Assert.AreEqual(string.Empty, output);
        }
    }

    /// <summary>
    /// Verifies that the option is accepted once only, as every other option of the command is
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncRefusesTheOptionTwice()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("combined.cs", CombinedFieldSource);

            // Act
            var (exitCode, output, error) = await RunAsync([DiagnosticsOnlyOption, CombinedFieldsDiagnosticId, fixture.Path, DiagnosticsOnlyOption]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains("apply-fix: --diagnostics-only may only be specified once.", CapturedOutput.SplitLines(error));
            Assert.AreEqual(string.Empty, output);
        }
    }

    /// <summary>
    /// Verifies that without the option a rule without a code fix is still refused, so the mode is the only path that runs it
    /// </summary>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    public async Task ExecuteAsyncWithoutTheOptionStillRefusesARuleWithoutCodeFix()
    {
        // Arrange
        using (var fixture = new TemporaryDirectoryFixture())
        {
            fixture.CreateFile("Direction.cs", UndocumentedEnumSource);

            // Act
            var (exitCode, output, error) = await RunAsync([DiagnosticIdWithoutCodeFix, fixture.Path]);

            // Assert
            Assert.AreEqual(ExitCodes.Error, exitCode);
            Assert.Contains("apply-fix: no code fix provider declares 'RH8011' as fixable.", CapturedOutput.SplitLines(error));
            Assert.DoesNotContain("== Direction.cs", output);
        }
    }

    /// <summary>
    /// Reads the message an analyzer reports for a diagnostic ID from its descriptor, in the invariant culture the
    /// command renders messages in. The message must carry no placeholder, so the format is the reported text
    /// </summary>
    /// <param name="analyzer">The analyzer reporting the diagnostic</param>
    /// <param name="diagnosticId">The diagnostic ID</param>
    /// <returns>The message</returns>
    private static string GetMessage(DiagnosticAnalyzer analyzer, string diagnosticId)
    {
        var message = analyzer.SupportedDiagnostics.Single(descriptor => descriptor.Id == diagnosticId)
                                                   .MessageFormat
                                                   .ToString(CultureInfo.InvariantCulture);

        Assert.DoesNotContain("{0}", message);

        return message;
    }

    /// <summary>
    /// Runs the command and captures its streams
    /// </summary>
    /// <param name="arguments">The command arguments</param>
    /// <returns>The exit code and the captured output and error text</returns>
    private async Task<(int ExitCode, string Output, string Error)> RunAsync(string[] arguments)
    {
        var output = new StringWriter();
        var error = new StringWriter();
        var exitCode = await CodeFixRunCommand.ExecuteAsync(arguments, output, error, TestContext.CancellationToken);

        return (exitCode, output.ToString(), error.ToString());
    }

    #endregion // Methods
}