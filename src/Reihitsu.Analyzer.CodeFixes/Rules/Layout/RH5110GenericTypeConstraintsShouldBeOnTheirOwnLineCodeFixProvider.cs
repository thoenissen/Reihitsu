using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Core;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider))]
public class RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Finds the declaration the fix formats: the declaration that owns the reported constraint clause
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="diagnosticSpan">The diagnostic's span</param>
    /// <returns>The declaration, or <see langword="null"/> when there is none</returns>
    private static SyntaxNode FindDeclaration(SyntaxNode root, TextSpan diagnosticSpan)
    {
        return root.FindToken(diagnosticSpan.Start).Parent?.FirstAncestorOrSelf<TypeParameterConstraintClauseSyntax>()?.Parent;
    }

    /// <summary>
    /// Applies the code fix. A member that shares its line with another member is first separated from it, so that both stand
    /// on lines of their own (SHARED-FIX-007); then the declaration is laid out around the code in front of its first
    /// constraint clause and the code behind its last one, which keep their code and every line break inside them (RH5110-003,
    /// FMT-PIPE-038)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="diagnosticSpan">Diagnostic span</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, TextSpan diagnosticSpan, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        return FindDeclaration(root, diagnosticSpan) switch
               {
                   null => document,
                   MemberDeclarationSyntax member => await BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync(document,
                                                                                                                      member,
                                                                                                                      static (separatedDocument,
                                                                                                                              separatedMember,
                                                                                                                              token) => ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(separatedDocument,
                                                                                                                                                                                              separatedMember,
                                                                                                                                                                                              GetParts,
                                                                                                                                                                                              keepsLinesAboveParts: false,
                                                                                                                                                                                              keepsLineBreaksInParts: true,
                                                                                                                                                                                              token),
                                                                                                                      cancellationToken)
                                                                                    .ConfigureAwait(false),
                   var declaration => await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(document,
                                                                                                  declaration,
                                                                                                  GetParts,
                                                                                                  keepsLinesAboveParts: false,
                                                                                                  keepsLineBreaksInParts: true,
                                                                                                  cancellationToken)
                                                                          .ConfigureAwait(false)
               };
    }

    /// <summary>
    /// Gets the parts of the declaration (RH5110-003): the code in front of its first constraint clause, and the code behind
    /// its last one — a body, the expression of an expression body, or the declaration's semicolon, a semicolon behind its
    /// closing brace included. The construct's own tokens are the tokens of its constraint clauses and the <c>=&gt;</c> of
    /// an expression body, so the formatter lays out the arrow and the gaps on both sides of it (FMT-BREAK-026)
    /// </summary>
    /// <param name="declaration">The construct</param>
    /// <returns>The spans of the parts</returns>
    private static IEnumerable<TextSpan> GetParts(SyntaxNode declaration)
    {
        var clauses = GetConstraintClauses(declaration);

        if (clauses.Count == 0)
        {
            return [];
        }

        var expressionBody = declaration switch
                             {
                                 MethodDeclarationSyntax method => method.ExpressionBody,
                                 LocalFunctionStatementSyntax localFunction => localFunction.ExpressionBody,
                                 _ => null
                             };
        var lastOwnToken = expressionBody?.ArrowToken ?? clauses[clauses.Count - 1].GetLastToken();

        return ConstructPartsCodeFixUtilities.GetTokenRunPart(declaration, default, clauses[0].WhereKeyword)
                                             .Concat(ConstructPartsCodeFixUtilities.GetTokenRunPart(declaration, lastOwnToken, default));
    }

    /// <summary>
    /// Gets the constraint clauses of a declaration
    /// </summary>
    /// <param name="declaration">The declaration</param>
    /// <returns>The constraint clauses, in their order</returns>
    private static SyntaxList<TypeParameterConstraintClauseSyntax> GetConstraintClauses(SyntaxNode declaration)
    {
        return declaration switch
               {
                   TypeDeclarationSyntax typeDeclaration => typeDeclaration.ConstraintClauses,
                   MethodDeclarationSyntax method => method.ConstraintClauses,
                   LocalFunctionStatementSyntax localFunction => localFunction.ConstraintClauses,
                   DelegateDeclarationSyntax delegateDeclaration => delegateDeclaration.ConstraintClauses,
                   _ => default
               };
    }

    /// <summary>
    /// Determines whether the body's opening brace stands on the line on which the last constraint clause ends, also behind a
    /// comment, where the fix is withheld (RH5110-003): the formatter starts a line with that brace, so it cannot stay
    /// behind the clause the fix moves
    /// </summary>
    /// <param name="declaration">The declaration</param>
    /// <returns><see langword="true"/> if the opening brace stands on the last clause's line</returns>
    private static bool HasOpeningBraceOnLastClauseLine(SyntaxNode declaration)
    {
        var clauses = GetConstraintClauses(declaration);

        if (clauses.Count == 0)
        {
            return false;
        }

        var openBrace = declaration switch
                        {
                            TypeDeclarationSyntax typeDeclaration => typeDeclaration.OpenBraceToken,
                            BaseMethodDeclarationSyntax { Body: { } body } => body.OpenBraceToken,
                            LocalFunctionStatementSyntax { Body: { } body } => body.OpenBraceToken,
                            _ => default
                        };
        var lastClauseToken = clauses[clauses.Count - 1].GetLastToken();

        return openBrace.IsKind(SyntaxKind.OpenBraceToken)
               && lastClauseToken.GetNextToken() == openBrace
               && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(lastClauseToken, openBrace) == false;
    }

    /// <summary>
    /// Determines whether a part that spans lines holds a tab on the line of its first token, in front of that token, where
    /// the fix is withheld (RH5110-003): the later lines keep their offset to the first token, and a tab in front of it on
    /// its line, whatever starts that line and also inside a comment or a literal, makes that offset depend on how many
    /// columns the tab counts. A part on one line has no later line, so no tab withholds its fix. A tab in front of a later
    /// line is decided by <see cref="ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart"/>
    /// </summary>
    /// <param name="text">Text of the document</param>
    /// <param name="declaration">The declaration</param>
    /// <returns><see langword="true"/> if such a part has a tab in front of its first token on that token's line</returns>
    private static bool HoldsTabOnFirstLineOfAPartThatSpansLines(SourceText text, SyntaxNode declaration)
    {
        foreach (var part in GetParts(declaration))
        {
            if (part.IsEmpty)
            {
                continue;
            }

            var firstLine = text.Lines.GetLineFromPosition(part.Start);

            if (text.Lines.GetLineFromPosition(part.End).LineNumber > firstLine.LineNumber
                && text.ToString(TextSpan.FromBounds(firstLine.Start, part.Start)).IndexOf('\t') >= 0)
            {
                return true;
            }
        }

        return false;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer());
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

        var text = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        foreach (var diagnostic in context.Diagnostics)
        {
            if (FindDeclaration(root, diagnostic.Location.SourceSpan) is { } declaration
                && (HasOpeningBraceOnLastClauseLine(declaration)
                    || ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart(root, text, declaration, GetParts, keepsLinesAboveParts: false)
                    || HoldsTabOnFirstLineOfAPartThatSpansLines(text, declaration)
                    || ReihitsuFormatter.FindUnsupportedSyntax(declaration) != null))
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5110Title,
                                                      token => ApplyCodeFixAsync(context.Document, diagnostic.Location.SourceSpan, token),
                                                      nameof(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider)),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}