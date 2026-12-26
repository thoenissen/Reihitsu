using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Data;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Documentation;

/// <summary>
/// RH8402: Files must start with the configured copyright header
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer : DiagnosticAnalyzerBase
{
    #region Fields

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH8402";

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Documentation)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the source text starts with the expected header without materializing the whole file. The whitespace
    /// at the end of a line of the source text is left out of the comparison (RH8402-003)
    /// </summary>
    /// <param name="sourceText">Source text</param>
    /// <param name="expectedHeader">Expected header, without whitespace at the end of its lines</param>
    /// <returns><see langword="true"/> if the source text starts with the expected header</returns>
    private static bool StartsWith(SourceText sourceText, string expectedHeader)
    {
        var position = 0;

        for (var index = 0; index < expectedHeader.Length; index++)
        {
            var isInsideLineBreak = index > 0
                                    && expectedHeader[index - 1] == '\r'
                                    && expectedHeader[index] == '\n';

            if (isInsideLineBreak == false
                && LineEndingUtilities.IsLineTerminator(expectedHeader[index]))
            {
                while (position < sourceText.Length
                       && SyntaxFacts.IsWhitespace(sourceText[position]))
                {
                    position++;
                }
            }

            if (position == sourceText.Length
                || sourceText[position] != expectedHeader[index])
            {
                return false;
            }

            position++;
        }

        return true;
    }

    /// <summary>
    /// Analyze compilation start
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        var configurationLoadResult = ConfigurationManager.GetConfiguration(context.Options.AdditionalFiles);
        var configuration = configurationLoadResult.Configuration?.Copyright;

        if (configurationLoadResult.Errors.IsDefaultOrEmpty == false
            || configuration == null
            || string.IsNullOrWhiteSpace(configuration.CopyrightText))
        {
            return;
        }

        context.RegisterSyntaxTreeAction(analysisContext => OnSyntaxTree(configuration, analysisContext));
    }

    /// <summary>
    /// Analyze syntax tree
    /// </summary>
    /// <param name="configuration">Configuration</param>
    /// <param name="context">Context</param>
    private void OnSyntaxTree(ConfigurationCategoryCopyright configuration, SyntaxTreeAnalysisContext context)
    {
        var sourceText = context.Tree.GetText(context.CancellationToken);
        var expectedHeader = CopyrightHeaderTemplateResolver.ResolveHeader(configuration, context.Tree.FilePath);

        if (string.IsNullOrEmpty(expectedHeader))
        {
            return;
        }

        expectedHeader = CopyrightHeaderTemplateResolver.NormalizeLineEndings(expectedHeader, sourceText);

        if (StartsWith(sourceText, expectedHeader) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Tree, new TextSpan(0, 0))));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterCompilationStartAction(OnCompilationStart);
    }

    #endregion // DiagnosticAnalyzer
}