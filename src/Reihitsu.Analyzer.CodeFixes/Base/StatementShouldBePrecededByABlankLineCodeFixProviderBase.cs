using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Base;

/// <summary>
/// Code fix provider base class for rules based on <see cref="StatementShouldBePrecededByABlankLineAnalyzerBase{TStatement}"/>
/// </summary>
public abstract class StatementShouldBePrecededByABlankLineCodeFixProviderBase : ReihitsuCodeFixProviderBase
{
    #region Fields

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    private readonly string _diagnosticId;

    /// <summary>
    /// Title
    /// </summary>
    private readonly string _title;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="title">Title</param>
    private protected StatementShouldBePrecededByABlankLineCodeFixProviderBase(string diagnosticId, string title)
    {
        _diagnosticId = diagnosticId;
        _title = title;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Applying code fix by inserting a blank line before the statement. The blank line goes in front of the statement's
    /// first token - for an <c>await using</c> or <c>await foreach</c> statement, in front of <c>await</c> - wherever the
    /// rule puts its diagnostic, which is the token whose gap the analyzer measures (SHARED-STMT-004). When a preprocessor
    /// directive opens the gap - it is the first trivia in that token's leading trivia that is neither whitespace nor a line
    /// break - the blank line goes behind the last directive in that leading trivia, above the comments below it; otherwise
    /// it goes at the start of the gap, above a comment that opens it (SHARED-STMT-006)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="token">Token at the diagnostic location</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, SyntaxToken token, CancellationToken cancellationToken)
    {
        var syntaxRoot = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var statement = token.Parent?.FirstAncestorOrSelf<StatementSyntax>();

        if (syntaxRoot == null
            || statement == null)
        {
            return document;
        }

        var firstToken = statement.GetFirstToken();
        var behindLeadingDirectives = SyntaxTriviaUtilities.IsFollowedByDirective(firstToken.LeadingTrivia);

        return BlankLineCodeFixUtilities.TryInsertBlankLineBefore(syntaxRoot, firstToken, behindLeadingDirectives, out var updatedRoot)
                   ? document.WithSyntaxRoot(updatedRoot)
                   : document;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [_diagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return WellKnownFixAllProviders.BatchFixer;
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root != null)
        {
            foreach (var diagnostic in context.Diagnostics)
            {
                var token = root.FindToken(diagnostic.Location.SourceSpan.Start);
                var statement = token.Parent?.FirstAncestorOrSelf<StatementSyntax>();

                if (statement == null
                    || BlankLineCodeFixUtilities.CanInsertBlankLineBefore(root, statement.GetFirstToken()) == false)
                {
                    continue;
                }

                context.RegisterCodeFix(CodeAction.Create(_title,
                                                          cancellationToken => ApplyCodeFixAsync(context.Document, token, cancellationToken),
                                                          GetType().Name),
                                        diagnostic);
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}