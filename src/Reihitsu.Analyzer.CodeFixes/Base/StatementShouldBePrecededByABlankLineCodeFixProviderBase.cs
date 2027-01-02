using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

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
    /// Analyzer that reports the diagnostics the code fix corrects
    /// </summary>
    private readonly DiagnosticAnalyzer _analyzer;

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
    /// <param name="analyzer">Analyzer that reports the diagnostics the code fix corrects</param>
    private protected StatementShouldBePrecededByABlankLineCodeFixProviderBase(string diagnosticId, string title, DiagnosticAnalyzer analyzer)
    {
        _analyzer = analyzer;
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
    /// break nor a comment on the line of the code in front - the blank line goes behind the last directive in that leading
    /// trivia, above the comments below it; otherwise it goes below the line of the code in front, above a comment that opens
    /// the gap (SHARED-STMT-006). A statement that shares its line
    /// with the code in front of it is moved to a line of its own, indented as SHARED-STMT-007 states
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
        var behindLeadingDirectives = SyntaxTriviaUtilities.IsFollowedByDirective(firstToken.LeadingTrivia.Skip(CommentLineUtilities.CountLeadingTriviaOnPreviousLine(firstToken)));

        return document.WithSyntaxRoot(BlankLineCodeFixUtilities.InsertBlankLineBefore(syntaxRoot, firstToken, behindLeadingDirectives));
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [_diagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // A moved statement is indented from the line on which its list opens, which an earlier fix can move, so the fixes
        // run one after another (SHARED-FIX-002, SHARED-STMT-007)
        return DocumentOrderFixAllProvider.Create(_analyzer);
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

                if (statement == null)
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