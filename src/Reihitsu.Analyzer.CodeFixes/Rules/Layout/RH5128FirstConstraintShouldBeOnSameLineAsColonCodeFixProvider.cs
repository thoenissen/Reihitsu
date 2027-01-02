using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5128FirstConstraintShouldBeOnSameLineAsColonCodeFixProvider))]
public class RH5128FirstConstraintShouldBeOnSameLineAsColonCodeFixProvider : ConstraintClauseLayoutCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5128FirstConstraintShouldBeOnSameLineAsColonCodeFixProvider()
        : base(new RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer(),
               RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer.DiagnosticId,
               CodeFixResources.RH5128Title)
    {
    }

    #endregion // Constructor
}