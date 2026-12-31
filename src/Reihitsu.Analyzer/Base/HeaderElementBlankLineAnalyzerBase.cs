using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Base;

/// <summary>
/// Base class for the rules that ask for a blank line behind a part of the header of a file or a namespace (SHARED-HEADER):
/// the last directive or list of a block, or the head of a file-scoped namespace
/// </summary>
public abstract class HeaderElementBlankLineAnalyzerBase : DiagnosticAnalyzerBase
{
    #region Fields

    /// <summary>
    /// Kinds of the scopes that can hold the element of the rule
    /// </summary>
    private readonly SyntaxKind[] _scopeKinds;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="scopeKinds">Kinds of the scopes that can hold the element of the rule</param>
    private protected HeaderElementBlankLineAnalyzerBase(string diagnosticId, params SyntaxKind[] scopeKinds)
        : base(diagnosticId, DiagnosticCategory.Layout)
    {
        _scopeKinds = scopeKinds;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the last token of the rule's element: the <c>;</c> or <c>]</c> of the last directive or list of its block, or the
    /// <c>;</c> of the head of a file-scoped namespace
    /// </summary>
    /// <param name="scope">Compilation unit or namespace</param>
    /// <returns>The token, or <see langword="null"/> when the scope holds no such element</returns>
    private protected abstract SyntaxToken? GetLastTokenOfElement(SyntaxNode scope);

    /// <summary>
    /// Determines whether the compiler reports a syntax error inside the element or in the gap behind it (SHARED-HEADER-006).
    /// Only the diagnostics of the element and of the token behind the gap, which holds the gap's trivia, are read, so the cost
    /// does not depend on the size of the file. Of a file-scoped namespace, only the parts of its head are read: the namespace
    /// holds the errors of its members as well, and the compiler can place one of those directly behind the head. An error in the
    /// gap can be given behind one about a later place, so every error is read
    /// </summary>
    /// <param name="element">Element, or the file-scoped namespace whose head it is</param>
    /// <param name="elementStart">Start of the element</param>
    /// <param name="nextToken">First token of the element behind the gap</param>
    /// <returns><see langword="true"/> if there is such an error</returns>
    private static bool HasSyntaxError(SyntaxNode element, int elementStart, SyntaxToken nextToken)
    {
        var elementDiagnostics = element is FileScopedNamespaceDeclarationSyntax head
                                     ? head.NamespaceKeyword.GetDiagnostics()
                                                            .Concat(head.Name.GetDiagnostics())
                                                            .Concat(head.SemicolonToken.GetDiagnostics())
                                     : element.GetDiagnostics();

        return elementDiagnostics.Any(IsErrorInRange)
               || nextToken.GetDiagnostics().Any(IsErrorInRange);

        bool IsErrorInRange(Diagnostic diagnostic)
        {
            return diagnostic.Severity == DiagnosticSeverity.Error
                   && diagnostic.Location.SourceSpan.Start >= elementStart
                   && diagnostic.Location.SourceSpan.Start < nextToken.SpanStart;
        }
    }

    /// <summary>
    /// Reports the rule's element of a scope when a blank line is missing behind it
    /// </summary>
    /// <param name="context">Context</param>
    private void OnScope(SyntaxNodeAnalysisContext context)
    {
        if (GetLastTokenOfElement(context.Node) is not { IsMissing: false } lastToken)
        {
            return;
        }

        var nextToken = SyntaxTokenNavigationUtilities.GetNextToken(lastToken);

        // Only the end of the file or the closing brace of the namespace follows
        if (nextToken.IsKind(SyntaxKind.None)
            || (nextToken.IsKind(SyntaxKind.CloseBraceToken) && nextToken.Parent == context.Node))
        {
            return;
        }

        var element = lastToken.Parent;
        var elementStart = element is FileScopedNamespaceDeclarationSyntax fileScopedNamespace
                               ? fileScopedNamespace.NamespaceKeyword.SpanStart
                               : element.SpanStart;

        if (HeaderElementGapUtilities.IsBlankLineMissing(lastToken, nextToken, out _)
            && HasSyntaxError(element, elementStart, nextToken) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(Location.Create(context.Node.SyntaxTree,
                                                                      TextSpan.FromBounds(elementStart, lastToken.Span.End))));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public sealed override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnScope, _scopeKinds);
    }

    #endregion // DiagnosticAnalyzer
}