using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

using Microsoft.CodeAnalysis.Diagnostics;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Global analyzer options of a project that the build marks as a test project
/// </summary>
internal sealed class TestProjectAnalyzerConfigOptions : AnalyzerConfigOptions
{
    #region Constants

    /// <summary>
    /// The option of the MSBuild property <c>IsTestProject</c>
    /// </summary>
    private const string IsTestProjectKey = "build_property.IsTestProject";

    #endregion // Constants

    #region AnalyzerConfigOptions

    /// <inheritdoc/>
    public override IEnumerable<string> Keys => [IsTestProjectKey];

    /// <inheritdoc/>
    public override bool TryGetValue(string key, [NotNullWhen(true)] out string value)
    {
        value = string.Equals(key, IsTestProjectKey, StringComparison.OrdinalIgnoreCase) ? "true" : null;

        return value != null;
    }

    #endregion // AnalyzerConfigOptions
}