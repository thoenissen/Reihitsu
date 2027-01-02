using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CodeFixes;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Passes every registration on to another code fix provider and records the text of the document it is made for, so that a
/// test can tell on which documents a Fix All registers its fixes
/// </summary>
internal sealed class RecordingCodeFixProvider : CodeFixProvider
{
    #region Fields

    /// <summary>
    /// The provider under test
    /// </summary>
    private readonly CodeFixProvider _codeFixProvider;

    /// <summary>
    /// The text of the document of each registration; a Fix All may register in parallel
    /// </summary>
    private readonly ConcurrentQueue<string> _registeredTexts = new();

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="codeFixProvider">The provider under test</param>
    public RecordingCodeFixProvider(CodeFixProvider codeFixProvider)
    {
        _codeFixProvider = codeFixProvider;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// The text of the document of each registration
    /// </summary>
    public IReadOnlyCollection<string> RegisteredTexts => _registeredTexts;

    #endregion // Properties

    #region CodeFixProvider

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => _codeFixProvider.FixableDiagnosticIds;

    /// <inheritdoc/>
    public override FixAllProvider GetFixAllProvider()
    {
        return _codeFixProvider.GetFixAllProvider();
    }

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        _registeredTexts.Enqueue((await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false)).ToString());

        await _codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);
    }

    #endregion // CodeFixProvider
}