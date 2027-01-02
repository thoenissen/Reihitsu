using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5129ConstraintsShouldBeOnSingleOrSeparateLinesCodeFixProvider))]
public class RH5129ConstraintsShouldBeOnSingleOrSeparateLinesCodeFixProvider : ConstraintClauseLayoutCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5129ConstraintsShouldBeOnSingleOrSeparateLinesCodeFixProvider()
        : base(new RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer(),
               RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer.DiagnosticId,
               CodeFixResources.RH5129Title)
    {
    }

    #endregion // Constructor
}