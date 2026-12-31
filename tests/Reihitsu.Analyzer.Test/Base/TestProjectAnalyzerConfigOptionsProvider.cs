using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Provides the analyzer options of a project that the build marks as a test project, the same for the project and for each of
/// its files
/// </summary>
internal sealed class TestProjectAnalyzerConfigOptionsProvider : AnalyzerConfigOptionsProvider
{
    #region AnalyzerConfigOptionsProvider

    /// <inheritdoc/>
    public override AnalyzerConfigOptions GlobalOptions { get; } = new TestProjectAnalyzerConfigOptions();

    /// <inheritdoc/>
    public override AnalyzerConfigOptions GetOptions(SyntaxTree tree)
    {
        return GlobalOptions;
    }

    /// <inheritdoc/>
    public override AnalyzerConfigOptions GetOptions(AdditionalText textFile)
    {
        return GlobalOptions;
    }

    #endregion // AnalyzerConfigOptionsProvider
}