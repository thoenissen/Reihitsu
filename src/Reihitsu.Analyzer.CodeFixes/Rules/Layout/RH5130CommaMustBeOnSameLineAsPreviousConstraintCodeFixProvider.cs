using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Layout;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5130CommaMustBeOnSameLineAsPreviousConstraintCodeFixProvider))]
public class RH5130CommaMustBeOnSameLineAsPreviousConstraintCodeFixProvider : ConstraintClauseLayoutCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5130CommaMustBeOnSameLineAsPreviousConstraintCodeFixProvider()
        : base(new RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer(),
               RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer.DiagnosticId,
               CodeFixResources.RH5130Title)
    {
    }

    #endregion // Constructor
}