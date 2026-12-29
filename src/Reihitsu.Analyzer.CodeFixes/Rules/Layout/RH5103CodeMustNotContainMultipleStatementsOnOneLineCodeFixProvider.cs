using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Core;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider))]
public class RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applies the code fix: the whitespace in front of the statement is replaced with a line break and the indentation
    /// SHARED-STMT-007 states, or with a line break alone in front of a top-level statement (RH5103-003)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="statement">Statement to move</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, StatementSyntax statement, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var previousToken = statement.GetFirstToken().GetPreviousToken();
        var replacementText = ReihitsuFormatterHelpers.DetectEndOfLine(root)
                              + BlankLineCodeFixUtilities.GetMovedStatementIndentation(sourceText, statement);
        var replacementSpan = TextSpan.FromBounds(previousToken.Span.End, statement.Span.Start);

        return document.WithText(sourceText.Replace(replacementSpan, replacementText));
    }

    /// <summary>
    /// Gets the predecessor of a statement: the closest preceding statement of the same block, of the same switch section,
    /// or among the top-level statements of the file, where empty statements are skipped (RH5103-001)
    /// </summary>
    /// <param name="statement">Current statement</param>
    /// <returns>The previous statement or <see langword="null"/></returns>
    private static StatementSyntax GetPreviousStatement(StatementSyntax statement)
    {
        IEnumerable<StatementSyntax> statements = statement.Parent switch
                                                  {
                                                      BlockSyntax block => block.Statements,
                                                      SwitchSectionSyntax switchSection => switchSection.Statements,
                                                      GlobalStatementSyntax { Parent: CompilationUnitSyntax unit } => unit.Members.OfType<GlobalStatementSyntax>()
                                                                                                                                  .Select(static globalStatement => globalStatement.Statement),
                                                      _ => []
                                                  };

        return statements.TakeWhile(currentStatement => currentStatement != statement)
                         .LastOrDefault(static currentStatement => currentStatement is not EmptyStatementSyntax);
    }

    /// <summary>
    /// Determines whether the selected statement has a directly editable leading gap: the token in front of it ends the
    /// preceding statement of its list, whatever statement that is, and only spaces and tabs separate the two. In a block
    /// whose opening brace stands on the line on which the preceding statement starts, the gap is not edited, because one
    /// level below that line is not where the block's statements go once it is laid out on lines of its own (RH5103-005)
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="statement">Selected statement</param>
    /// <returns><see langword="true"/> if only formatting trivia separates the statements; otherwise, <see langword="false"/></returns>
    private static bool HasEditableLeadingGap(SyntaxNode root, StatementSyntax statement)
    {
        var previousStatement = GetPreviousStatement(statement);

        if (previousStatement == null)
        {
            return false;
        }

        var previousToken = statement.GetFirstToken().GetPreviousToken(includeZeroWidth: true, includeSkipped: true);

        if (previousToken != previousStatement.GetLastToken(includeZeroWidth: true, includeSkipped: true))
        {
            return false;
        }

        if (statement.Parent is BlockSyntax block
            && SyntaxTokenPositionUtilities.GetLine(block.OpenBraceToken) == SyntaxTokenPositionUtilities.GetLine(previousStatement.GetFirstToken()))
        {
            return false;
        }

        var gap = TextSpan.FromBounds(previousStatement.Span.End, statement.Span.Start);

        return root.SyntaxTree.GetDiagnostics().Any(diagnostic => diagnostic.Location.SourceSpan.IntersectsWith(gap)) == false
               && root.SyntaxTree.GetText()
                                 .ToString(gap)
                                 .All(static character => character is ' ' or '\t');
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // A moved statement is indented from the line on which its list opens, which an earlier fix can move, so the fixes
        // run one after another (SHARED-FIX-002, SHARED-STMT-007)
        return DocumentOrderFixAllProvider.Create(new RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer());
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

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
            // A top-level statement has the same span as the global statement that holds it, so the innermost node is taken
            var statement = root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true).FirstAncestorOrSelf<StatementSyntax>();

            if (statement == null)
            {
                continue;
            }

            if (HasEditableLeadingGap(root, statement) == false)
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5103Title,
                                                      token => ApplyCodeFixAsync(context.Document, statement, token),
                                                      nameof(RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}