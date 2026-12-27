using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Gives a Fix All the diagnostics a test created for one document, so that no analyzer runs
/// </summary>
internal sealed class FixedDiagnosticProvider : FixAllContext.DiagnosticProvider
{
    #region Fields

    /// <summary>
    /// The document the diagnostics belong to
    /// </summary>
    private readonly Document _document;

    /// <summary>
    /// The diagnostics of the document
    /// </summary>
    private readonly ImmutableArray<Diagnostic> _diagnostics;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="document">The document the diagnostics belong to</param>
    /// <param name="diagnostics">The diagnostics of the document</param>
    public FixedDiagnosticProvider(Document document, ImmutableArray<Diagnostic> diagnostics)
    {
        _document = document;
        _diagnostics = diagnostics;
    }

    #endregion // Constructor

    #region DiagnosticProvider

    /// <inheritdoc/>
    public override Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(Document document, CancellationToken cancellationToken)
    {
        return Task.FromResult(document.Id == _document.Id ? _diagnostics.AsEnumerable() : []);
    }

    /// <inheritdoc/>
    public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(Project project, CancellationToken cancellationToken)
    {
        return Task.FromResult(Enumerable.Empty<Diagnostic>());
    }

    /// <inheritdoc/>
    public override Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(Project project, CancellationToken cancellationToken)
    {
        return Task.FromResult(project.Id == _document.Project.Id ? _diagnostics.AsEnumerable() : []);
    }

    #endregion // DiagnosticProvider
}