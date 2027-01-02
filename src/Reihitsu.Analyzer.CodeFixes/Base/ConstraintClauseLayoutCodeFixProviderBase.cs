using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Base;

/// <summary>
/// Base class for the code fixes that lay out the constraint clause that holds the reported code (RH5128, RH5129, RH5130).
/// The clause is the construct and its constraints are the parts that keep their own code (RH5129-004, SHARED-FIX-013); the
/// formatter lays out the comment and directive lines above a constraint (RH5129-005). The fix is withheld when the clause
/// holds syntax the formatter does not support (SHARED-FIX-010); the other reasons to withhold it hold for every code fix
/// (<see cref="ReihitsuCodeFixProviderBase"/>)
/// </summary>
public abstract class ConstraintClauseLayoutCodeFixProviderBase : ReihitsuCodeFixProviderBase
{
    #region Fields

    /// <summary>
    /// Whether the fix may be offered for a clause, decided once per clause: every reported comma of a clause shares the
    /// clause's verdict, and Fix All registers the fix once per reported comma
    /// </summary>
    private static readonly ConditionalWeakTable<TypeParameterConstraintClauseSyntax, StrongBox<bool>> _offerVerdicts = new();

    /// <summary>
    /// Analyzer that reports the diagnostics the code fix corrects
    /// </summary>
    private readonly DiagnosticAnalyzer _analyzer;

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    private readonly string _diagnosticId;

    /// <summary>
    /// Code fix title
    /// </summary>
    private readonly string _title;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="analyzer">Analyzer that reports the diagnostics the code fix corrects</param>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="title">Code fix title</param>
    protected ConstraintClauseLayoutCodeFixProviderBase(DiagnosticAnalyzer analyzer, string diagnosticId, string title)
    {
        _analyzer = analyzer;
        _diagnosticId = diagnosticId;
        _title = title;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Applies the code fix by delegating the layout of the clause to the shared formatter
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="clause">Constraint clause that holds the reported code</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static Task<Document> ApplyCodeFixAsync(Document document,
                                                    TypeParameterConstraintClauseSyntax clause,
                                                    CancellationToken cancellationToken)
    {
        return ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(document,
                                                                     clause,
                                                                     GetParts,
                                                                     keepsLinesAboveParts: false,
                                                                     cancellationToken);
    }

    /// <summary>
    /// Gets the parts of a constraint clause, its constraints
    /// </summary>
    /// <param name="clause">Constraint clause</param>
    /// <returns>The spans of the parts</returns>
    private static IEnumerable<TextSpan> GetParts(SyntaxNode clause)
    {
        return ((TypeParameterConstraintClauseSyntax)clause).Constraints.Select(static constraint => constraint.Span);
    }

    /// <summary>
    /// Determines whether the formatter supports the syntax of a clause, so that the fix may be offered for it
    /// (SHARED-FIX-010), once per clause
    /// </summary>
    /// <param name="clause">Constraint clause that holds the reported code</param>
    /// <returns><see langword="true"/> if the fix may be offered; otherwise, <see langword="false"/></returns>
    private static bool MayOfferFix(TypeParameterConstraintClauseSyntax clause)
    {
        return _offerVerdicts.GetValue(clause,
                                       static node => new StrongBox<bool>(ReihitsuFormatter.FindUnsupportedSyntax(node) == null))
                             .Value;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [_diagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(_analyzer);
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool FormatsThroughFormatter => true;

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return;
        }

        foreach (var diagnostic in context.Diagnostics)
        {
            var clause = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent?.FirstAncestorOrSelf<TypeParameterConstraintClauseSyntax>();

            if (clause == null
                || MayOfferFix(clause) == false)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(_title,
                                                      cancellationToken => ApplyCodeFixAsync(context.Document, clause, cancellationToken),
                                                      GetType().Name),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}