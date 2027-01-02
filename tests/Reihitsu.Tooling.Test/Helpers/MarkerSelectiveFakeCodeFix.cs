using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Tooling.Test.Helpers;

/// <summary>
/// A code fix provider for <see cref="MarkerReportingFakeAnalyzer"/> that withholds its action for a reported identifier
/// containing <see cref="WithheldMarker"/> and, for every other reported identifier, offers one action that replaces the
/// identifier's <see cref="MarkerReportingFakeAnalyzer.Marker"/> prefix with <see cref="FixedPrefix"/>, so the fixed
/// identifier is no longer reported and the other identifiers stay as they are
/// </summary>
internal sealed class MarkerSelectiveFakeCodeFix : CodeFixProvider
{
    #region Constants

    /// <summary>
    /// Text in a reported identifier for which the provider registers no action
    /// </summary>
    public const string WithheldMarker = "Withheld";

    /// <summary>
    /// Prefix the action writes in place of <see cref="MarkerReportingFakeAnalyzer.Marker"/>
    /// </summary>
    public const string FixedPrefix = "Fixed";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Replaces the marker prefix of the identifier at the diagnostic's span
    /// </summary>
    /// <param name="document">Fixture document</param>
    /// <param name="span">Span of the reported identifier</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The changed document</returns>
    private static async Task<Document> ReplaceMarkerAsync(Document document, TextSpan span, CancellationToken cancellationToken)
    {
        var text = await document.GetTextAsync(cancellationToken);

        return document.WithText(text.Replace(new TextSpan(span.Start, MarkerReportingFakeAnalyzer.Marker.Length), FixedPrefix));
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public override ImmutableArray<string> FixableDiagnosticIds => [FakeDiagnostic.Id];

    /// <inheritdoc/>
    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var text = await context.Document.GetTextAsync(context.CancellationToken);

        foreach (var diagnostic in context.Diagnostics)
        {
            var span = diagnostic.Location.SourceSpan;

            if (text.ToString(span).Contains(WithheldMarker, StringComparison.Ordinal))
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create("Replace marker",
                                                      cancellationToken => ReplaceMarkerAsync(context.Document, span, cancellationToken),
                                                      nameof(MarkerSelectiveFakeCodeFix)),
                                    diagnostic);
        }
    }

    #endregion // CodeFixProvider
}