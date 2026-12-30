using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Core;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Base;

/// <summary>
/// Base class for code-fix providers that convert empty type declarations to semicolon declarations
/// </summary>
public abstract class EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase : ReihitsuCodeFixProviderBase
{
    #region Properties

    /// <summary>
    /// Diagnostic ID handled by this provider
    /// </summary>
    protected abstract string DiagnosticId { get; }

    /// <summary>
    /// Analyzer that reports the diagnostics the code fix corrects
    /// </summary>
    protected abstract DiagnosticAnalyzer Analyzer { get; }

    /// <summary>
    /// Title shown for the registered code action
    /// </summary>
    protected abstract string CodeFixTitle { get; }

    /// <summary>
    /// Expected declaration kind
    /// </summary>
    protected abstract SyntaxKind DeclarationKind { get; }

    /// <summary>
    /// Minimum required language version
    /// </summary>
    protected abstract LanguageVersion MinimumLanguageVersion { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Applies the code fix. A semicolon behind the closing brace is removed first, with what lies between the brace and the
    /// semicolon kept behind the declaration as written, and what the removal puts at the start of a line in the column of the
    /// line where the declaration's chain starts (SHARED-EMPTY-005, SHARED-EMPTY-006, <see cref="RemoveSemicolonBehindClosingBrace"/>,
    /// <see cref="BlankLineCodeFixUtilities.TryGetMemberColumn"/>). A type declaration that then shares its line with another member is
    /// separated from it, so that both stand on lines of their own (SHARED-FIX-007); then the declaration is formatted
    /// through the formatter
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          TypeDeclarationSyntax typeDeclaration,
                                                          CancellationToken cancellationToken)
    {
        if (EmptyTypeDeclarationSemicolonAnalysisUtilities.IsSemicolonBehindClosingBrace(typeDeclaration.SemicolonToken))
        {
            var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
            var originalRoot = await typeDeclaration.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
            var annotation = new SyntaxAnnotation();

            BlankLineCodeFixUtilities.TryGetMemberColumn(sourceText, originalRoot, typeDeclaration, out var memberColumn);

            document = RemoveSemicolonBehindClosingBrace(document, typeDeclaration, memberColumn ?? string.Empty, annotation);

            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

            typeDeclaration = root?.GetAnnotatedNodes(annotation).OfType<TypeDeclarationSyntax>().FirstOrDefault();

            if (typeDeclaration == null)
            {
                return document;
            }
        }

        return await BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync(document, typeDeclaration, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Determines whether the gap between the closing brace and a semicolon behind it — the brace's trailing trivia and the
    /// semicolon's leading trivia — holds a trivia the predicate accepts
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <param name="predicate">Decides whether a trivia of the gap is the one looked for</param>
    /// <returns><see langword="true"/> if the declaration owns a semicolon behind its closing brace and the gap holds such a trivia; otherwise, <see langword="false"/></returns>
    private static bool GapInFrontOfSemicolonContains(TypeDeclarationSyntax typeDeclaration, Func<SyntaxTrivia, bool> predicate)
    {
        return EmptyTypeDeclarationSemicolonAnalysisUtilities.IsSemicolonBehindClosingBrace(typeDeclaration.SemicolonToken)
               && typeDeclaration.CloseBraceToken.TrailingTrivia
                                                 .Concat(typeDeclaration.SemicolonToken.LeadingTrivia)
                                                 .Any(predicate);
    }

    /// <summary>
    /// Determines whether a comment, a directive, or disabled text lies between the closing brace and a semicolon behind it
    /// (<see cref="EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon"/>) and a comment
    /// written as a documentation comment stands behind that semicolon on its line, read by its text as the gap's
    /// documentation comments are (SHARED-EMPTY-012). The semicolon's trailing trivia and the next token's leading trivia,
    /// the end-of-file token's included, are read together up to the first end-of-line trivia, a line break that stands
    /// between two trivia, outside a comment, so the comment is found wherever the documentation mode puts it; a line break
    /// inside a delimited comment does not end the semicolon's line, and a documentation comment behind such a comment, on
    /// the line where it ends, is found too
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <returns><see langword="true"/> if a documentation comment stands behind the declaration's own semicolon on its line; otherwise, <see langword="false"/></returns>
    private static bool HasDocumentationCommentBehindSemicolon(TypeDeclarationSyntax typeDeclaration)
    {
        if (EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon(typeDeclaration) == false)
        {
            return false;
        }

        var semicolon = typeDeclaration.SemicolonToken;

        return semicolon.TrailingTrivia
                        .Concat(semicolon.GetNextToken(includeZeroWidth: true).LeadingTrivia)
                        .TakeWhile(static trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia) == false)
                        .Any(DocumentingCommentUtilities.IsDocumentationComment);
    }

    /// <summary>
    /// Determines whether the gap between the closing brace and a semicolon behind it holds a comment written as a
    /// documentation comment, read by its text in every documentation mode (SHARED-EMPTY-008)
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <returns><see langword="true"/> if a documentation comment lies in front of the declaration's own semicolon; otherwise, <see langword="false"/></returns>
    private static bool HasDocumentationCommentInFrontOfSemicolon(TypeDeclarationSyntax typeDeclaration)
    {
        return GapInFrontOfSemicolonContains(typeDeclaration, DocumentingCommentUtilities.IsDocumentationComment);
    }

    /// <summary>
    /// Determines whether the gap between the closing brace and a semicolon behind it holds a <c>#region</c> or
    /// <c>#endregion</c> directive, decided from the directives' kind wherever their partners stand (SHARED-EMPTY-010)
    /// </summary>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <returns><see langword="true"/> if a region directive lies in front of the declaration's own semicolon; otherwise, <see langword="false"/></returns>
    private static bool HasRegionDirectiveInFrontOfSemicolon(TypeDeclarationSyntax typeDeclaration)
    {
        return GapInFrontOfSemicolonContains(typeDeclaration, SyntaxTriviaUtilities.IsRegionDirective);
    }

    /// <summary>
    /// Determines whether the semicolon's text removal puts what stood behind the semicolon on its line at the start of a
    /// line (<see cref="EmptyTypeDeclarationSemicolonAnalysisUtilities.PutsWhatFollowsSemicolonAtLineStart"/>) while the line
    /// where the declaration's chain starts does not begin with a member (<see cref="BlankLineCodeFixUtilities.TryGetMemberColumn"/>),
    /// so that the text holds no member column to start that line with (SHARED-EMPTY-011)
    /// </summary>
    /// <param name="sourceText">Text of the document</param>
    /// <param name="root">Syntax root of the document</param>
    /// <param name="typeDeclaration">Type declaration</param>
    /// <returns><see langword="true"/> if the removal would start a line in a column that is not a member column; otherwise, <see langword="false"/></returns>
    private static bool PutsWhatFollowsSemicolonAtLineStartOutsideMemberColumn(SourceText sourceText,
                                                                               SyntaxNode root,
                                                                               TypeDeclarationSyntax typeDeclaration)
    {
        return EmptyTypeDeclarationSemicolonAnalysisUtilities.PutsWhatFollowsSemicolonAtLineStart(typeDeclaration)
               && BlankLineCodeFixUtilities.TryGetMemberColumn(sourceText, root, typeDeclaration, out _) == false;
    }

    /// <summary>
    /// Removes the semicolon behind the declaration's closing brace as FMT-STRUCT-031 removes its text, and leaves the braces
    /// for the formatter to convert: the brace and the token behind the semicolon get the trivia a parse of the text without
    /// the semicolon gives them, so every comment, directive, and disabled text of the gap keeps its order, line, and column.
    /// What the removal puts at the start of a line starts with the given member column (SHARED-EMPTY-006)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="typeDeclaration">Type declaration that owns a semicolon behind its closing brace</param>
    /// <param name="memberColumn">
    /// Whitespace of the line where the declaration's chain starts, or an empty string when that line does not begin with a
    /// member. The column is never <see langword="null"/>, so the whitespace behind the semicolon always goes where the
    /// removal puts what stood behind it at the start of a line. Without a member column, the fix is withheld wherever that
    /// start of a line holds a comment or a token (SHARED-EMPTY-011); what is left is whitespace at the end of the file,
    /// which goes, and nothing is written in its place
    /// </param>
    /// <param name="annotation">Annotation the declaration carries in the result</param>
    /// <returns>The updated document</returns>
    private static Document RemoveSemicolonBehindClosingBrace(Document document,
                                                              TypeDeclarationSyntax typeDeclaration,
                                                              string memberColumn,
                                                              SyntaxAnnotation annotation)
    {
        var root = typeDeclaration.SyntaxTree.GetRoot();
        var semicolon = typeDeclaration.SemicolonToken;
        var nextToken = semicolon.GetNextToken(includeZeroWidth: true);
        var (closeBraceTrailingTrivia, nextTokenLeadingTrivia) = EmptyTypeDeclarationSemicolonAnalysisUtilities.SplitTriviaAroundRemovedSemicolon(typeDeclaration.CloseBraceToken,
                                                                                                                                                  semicolon,
                                                                                                                                                  memberColumn);

        var newDeclaration = typeDeclaration.WithCloseBraceToken(typeDeclaration.CloseBraceToken.WithTrailingTrivia(closeBraceTrailingTrivia))
                                            .WithSemicolonToken(default)
                                            .WithAdditionalAnnotations(annotation);

        return document.WithSyntaxRoot(root.ReplaceSyntax([typeDeclaration],
                                                          (_, _) => newDeclaration,
                                                          [nextToken],
                                                          (_,
                                                           rewritten) => rewritten.WithLeadingTrivia(nextTokenLeadingTrivia.AddRange(rewritten.LeadingTrivia)),
                                                          [],
                                                          (_, rewritten) => rewritten));
    }

    /// <summary>
    /// Tries to resolve the diagnostic target type declaration
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <param name="declarationKind">Expected declaration kind</param>
    /// <param name="typeDeclaration">Resolved type declaration</param>
    /// <returns><see langword="true"/> if the type declaration was found; otherwise, <see langword="false"/></returns>
    private static bool TryGetTypeDeclaration(SyntaxNode root,
                                              Diagnostic diagnostic,
                                              SyntaxKind declarationKind,
                                              out TypeDeclarationSyntax typeDeclaration)
    {
        var diagnosticNode = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent;
        typeDeclaration = diagnosticNode?.AncestorsAndSelf()
                                        .OfType<TypeDeclarationSyntax>()
                                        .FirstOrDefault(candidate => candidate.IsKind(declarationKind));

        return typeDeclaration != null;
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // Two members on one line are separated by the fixes of both, so the fixes run one after another (SHARED-FIX-002)
        return DocumentOrderFixAllProvider.Create(Analyzer);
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

        var sourceText = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        foreach (var diagnostic in context.Diagnostics)
        {
            // The unsupported-syntax check is asked about the declaration with its gap; the formatter later receives it
            // without the gap, and the region directives, the only declared shape the gap can hold, are withheld by kind first
            if (TryGetTypeDeclaration(root, diagnostic, DeclarationKind, out var typeDeclaration)
                && EmptyTypeDeclarationSemicolonAnalysisUtilities.CanConvertSafely(typeDeclaration, DeclarationKind, MinimumLanguageVersion)
                && EmptyTypeDeclarationSemicolonAnalysisUtilities.HasConditionalBoundaryInFrontOfSemicolon(typeDeclaration) == false
                && HasDocumentationCommentInFrontOfSemicolon(typeDeclaration) == false
                && HasDocumentationCommentBehindSemicolon(typeDeclaration) == false
                && HasRegionDirectiveInFrontOfSemicolon(typeDeclaration) == false
                && EmptyTypeDeclarationSemicolonAnalysisUtilities.PutsContainingClosingBraceAtLineStart(typeDeclaration) == false
                && PutsWhatFollowsSemicolonAtLineStartOutsideMemberColumn(sourceText, root, typeDeclaration) == false
                && BlankLineCodeFixUtilities.SharesLineWithSiblingMemberAcrossMultiLineComment(typeDeclaration) == false
                && ReihitsuFormatter.FindUnsupportedSyntax(typeDeclaration) == null)
            {
                context.RegisterCodeFix(CodeAction.Create(CodeFixTitle,
                                                          token => ApplyCodeFixAsync(context.Document, typeDeclaration, token),
                                                          GetType().Name),
                                        diagnostic);
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}