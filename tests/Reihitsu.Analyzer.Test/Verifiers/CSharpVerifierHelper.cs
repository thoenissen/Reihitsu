using System;
using System.Collections.Immutable;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Analyzer.Test.Verifiers;

/// <summary>
/// Helper methods
/// </summary>
internal static class CSharpVerifierHelper
{
    #region Methods

    /// <summary>
    /// By default, the compiler reports diagnostics for nullable reference types at
    /// <see cref="DiagnosticSeverity.Warning"/>, and the analyzer test framework defaults to only validating
    /// diagnostics at <see cref="DiagnosticSeverity.Error"/>. This map contains all compiler diagnostic IDs
    /// related to nullability mapped to <see cref="ReportDiagnostic.Error"/>, which is then used to enable all
    /// of these warnings for default validation during analyzer and code fix tests
    /// </summary>
    /// <returns>Dictionary with nullable warnings</returns>
    internal static ImmutableDictionary<string, ReportDiagnostic> GetNullableWarnings()
    {
        var commandLineArguments = CSharpCommandLineParser.Default.Parse(["/warnaserror:nullable"],
                                                                         baseDirectory: Environment.CurrentDirectory,
                                                                         sdkDirectory: Environment.CurrentDirectory);
        var nullableWarnings = commandLineArguments.CompilationOptions.SpecificDiagnosticOptions;

        // Workaround for https://github.com/dotnet/roslyn/issues/41610
        nullableWarnings = nullableWarnings.SetItem("CS8632", ReportDiagnostic.Error)
                                           .SetItem("CS8669", ReportDiagnostic.Error);

        return nullableWarnings;
    }

    #endregion // Methods
}