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
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Clarity;

/// <summary>
/// Code fix provider for <see cref="RH3103UseShorthandForNullableTypesAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH3103UseShorthandForNullableTypesCodeFixProvider))]
public class RH3103UseShorthandForNullableTypesCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Applying the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="typeSyntax">Type syntax</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated <see cref="Document"/> with the code fix applied</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document, TypeSyntax typeSyntax, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var genericName = GetGenericName(typeSyntax);

        if (genericName == null)
        {
            return document;
        }

        var typeArgument = NormalizeTypeArgumentTrivia(typeSyntax, genericName);
        var replacementType = SyntaxFactory.NullableType(typeArgument, CreateQuestionToken(typeSyntax.GetTrailingTrivia()));

        var updatedRoot = root.ReplaceNode(typeSyntax, replacementType);

        return document.WithSyntaxRoot(updatedRoot);
    }

    /// <summary>
    /// Create the <c>?</c> of the shorthand with explicit trivia, so the code action's cleanup leaves the lines behind the
    /// type as written. When the type ends its line, the <c>?</c> takes over the type's trailing trivia unchanged, and the
    /// leading trivia of the next token, which can hold directives, comments, and whitespace-only lines, carries no elastic
    /// trivia that would hand that gap to the cleanup. When the next token stands on the same line, the gap between the two
    /// holds only whitespace, because a comment there withholds the fix, and an elastic marker behind the type's trailing
    /// trivia leaves its spacing to the cleanup, which separates the <c>?</c> from a name or from a <c>??</c> that would otherwise merge with it
    /// </summary>
    /// <param name="typeTrailingTrivia">Trailing trivia of the replaced type</param>
    /// <returns>The question token</returns>
    private static SyntaxToken CreateQuestionToken(SyntaxTriviaList typeTrailingTrivia)
    {
        var trailingTrivia = typeTrailingTrivia.Any(SyntaxTriviaUtilities.EndsLine)
                                 ? typeTrailingTrivia
                                 : typeTrailingTrivia.Add(SyntaxFactory.ElasticMarker);

        return SyntaxFactory.Token(default, SyntaxKind.QuestionToken, trailingTrivia);
    }

    /// <summary>
    /// Determine whether the code fix can preserve the complete type argument and every comment, directive, and disabled text
    /// around it. A directive or disabled text withholds the fix only inside the replaced name: in front of it, it stays as
    /// written
    /// </summary>
    /// <param name="typeSyntax">Type syntax</param>
    /// <returns><see langword="true"/> if the code fix can be applied safely</returns>
    private static bool CanApplyCodeFix(TypeSyntax typeSyntax)
    {
        var genericName = GetGenericName(typeSyntax);

        return genericName != null
               && GetTriviaInsideName(typeSyntax).Any(SyntaxTriviaUtilities.IsDirectiveOrDisabledTextTrivia) == false
               && ContainsUnsupportedComment(typeSyntax, genericName) == false;
    }

    /// <summary>
    /// Determine whether a comment prevents the code fix: inside the replaced name, a comment between the parts of the
    /// qualified name, a single-line comment, a documentation comment, or a block comment on a line of its own; behind the
    /// type on its line, any comment, which <c>T?</c> could place in front of the <c>?</c> or behind it; and in front of the
    /// name, a documentation comment that documents nothing. Any other comment in front of the name stays as written
    /// </summary>
    /// <param name="typeSyntax">Complete type syntax being replaced</param>
    /// <param name="genericName">Nullable generic name</param>
    /// <returns><see langword="true"/> if a comment prevents the code fix</returns>
    private static bool ContainsUnsupportedComment(TypeSyntax typeSyntax, GenericNameSyntax genericName)
    {
        if (ContainsCommentBehindType(typeSyntax)
            || typeSyntax.GetLeadingTrivia().Any(IsParsedDocumentationOfNothing))
        {
            return true;
        }

        var typeArgumentListSpan = genericName.TypeArgumentList.FullSpan;

        return GetTriviaInsideName(typeSyntax).Any(trivia => SyntaxTriviaUtilities.IsCommentTrivia(trivia)
                                                             && (trivia.SpanStart < typeArgumentListSpan.Start
                                                                 || trivia.Span.End > typeArgumentListSpan.End
                                                                 || trivia.IsKind(SyntaxKind.MultiLineCommentTrivia) == false
                                                                 || IsOwnLineComment(trivia)));
    }

    /// <summary>
    /// Get the trivia between the first and the last token of the replaced name. The trivia in front of the first token and
    /// behind the last one belongs to these tokens as well, but the fix leaves it where it is
    /// </summary>
    /// <param name="typeSyntax">Complete type syntax being replaced</param>
    /// <returns>The trivia inside the name</returns>
    private static IEnumerable<SyntaxTrivia> GetTriviaInsideName(TypeSyntax typeSyntax)
    {
        return typeSyntax.DescendantTrivia(descendIntoTrivia: true)
                         .Where(trivia => typeSyntax.Span.Contains(trivia.Span));
    }

    /// <summary>
    /// Determine whether a trivia is a documentation comment to the parser that documents no declaration. Where documentation
    /// is not parsed, such a comment is an ordinary comment to the parser, and this is <see langword="false"/>
    /// </summary>
    /// <param name="trivia">Trivia</param>
    /// <returns><see langword="true"/> if the trivia is a parsed documentation comment that documents nothing</returns>
    private static bool IsParsedDocumentationOfNothing(SyntaxTrivia trivia)
    {
        return SyntaxTriviaUtilities.IsDocumentationCommentTrivia(trivia)
               && DocumentingCommentUtilities.IsDocumentationOfNothing(trivia);
    }

    /// <summary>
    /// Determine whether a comment starts behind the type's closing <c>&gt;</c> and before the next token, on the line the
    /// type ends on. The trailing trivia of the <c>&gt;</c> holds an ordinary comment there. Trailing trivia ends in front of
    /// a documentation comment, so when that trailing trivia does not end the line, the leading trivia of the next token up
    /// to its first line break is the rest of the gap, and a documentation comment there counts as well. This keeps the
    /// result independent of the documentation mode, and leaves only whitespace in the same-line gap whose spacing the
    /// <c>?</c>'s elastic marker hands to the cleanup
    /// </summary>
    /// <param name="typeSyntax">Complete type syntax being replaced</param>
    /// <returns><see langword="true"/> if a comment starts behind the type on its line</returns>
    private static bool ContainsCommentBehindType(TypeSyntax typeSyntax)
    {
        var typeTrailingTrivia = typeSyntax.GetTrailingTrivia();

        if (typeTrailingTrivia.Any(SyntaxTriviaUtilities.IsCommentTrivia))
        {
            return true;
        }

        if (typeTrailingTrivia.Any(SyntaxTriviaUtilities.EndsLine))
        {
            return false;
        }

        foreach (var trivia in typeSyntax.GetLastToken().GetNextToken(includeZeroWidth: true).LeadingTrivia)
        {
            if (SyntaxTriviaUtilities.IsCommentTrivia(trivia))
            {
                return true;
            }

            if (SyntaxTriviaUtilities.EndsLine(trivia))
            {
                break;
            }
        }

        return false;
    }

    /// <summary>
    /// Get the nullable generic name represented by a target type syntax
    /// </summary>
    /// <param name="typeSyntax">Type syntax</param>
    /// <returns>The generic name, or <see langword="null"/> when the target is unsupported</returns>
    private static GenericNameSyntax GetGenericName(TypeSyntax typeSyntax)
    {
        return typeSyntax switch
               {
                   GenericNameSyntax matchingGenericName => matchingGenericName,
                   QualifiedNameSyntax { Right: GenericNameSyntax matchingGenericName } => matchingGenericName,
                   AliasQualifiedNameSyntax { Name: GenericNameSyntax matchingGenericName } => matchingGenericName,
                   _ => null
               };
    }

    /// <summary>
    /// Determine whether a comment occupies a line without sharing it with code
    /// </summary>
    /// <param name="trivia">Comment trivia</param>
    /// <returns><see langword="true"/> if the comment is on its own line</returns>
    private static bool IsOwnLineComment(SyntaxTrivia trivia)
    {
        if (trivia.SyntaxTree == null)
        {
            return true;
        }

        var sourceText = trivia.SyntaxTree.GetText();
        var lineSpan = trivia.GetLocation().GetLineSpan();
        var startLine = sourceText.Lines[lineSpan.StartLinePosition.Line];
        var endLine = sourceText.Lines[lineSpan.EndLinePosition.Line];
        var precedingText = sourceText.ToString(TextSpan.FromBounds(startLine.Start, trivia.SpanStart));
        var followingText = sourceText.ToString(TextSpan.FromBounds(trivia.Span.End, endLine.End));

        return string.IsNullOrWhiteSpace(precedingText)
               && string.IsNullOrWhiteSpace(followingText);
    }

    /// <summary>
    /// Normalize trivia that belonged to the removed nullable wrapper while retaining block comments
    /// </summary>
    /// <param name="typeSyntax">Complete type syntax being replaced</param>
    /// <param name="genericName">Nullable generic name</param>
    /// <returns>The type argument with normalized boundary trivia</returns>
    private static TypeSyntax NormalizeTypeArgumentTrivia(TypeSyntax typeSyntax, GenericNameSyntax genericName)
    {
        var typeArgumentList = genericName.TypeArgumentList;
        var typeArgument = typeArgumentList.Arguments[0];
        var leadingTrivia = typeSyntax.GetLeadingTrivia();

        foreach (var trivia in typeArgumentList.DescendantTrivia(descendIntoTrivia: true)
                                               .Where(trivia => trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
                                                                && trivia.Span.End <= typeArgument.SpanStart))
        {
            leadingTrivia = leadingTrivia.Add(trivia).Add(SyntaxFactory.Space);
        }

        var trailingTrivia = default(SyntaxTriviaList);

        foreach (var trivia in typeArgumentList.DescendantTrivia(descendIntoTrivia: true)
                                               .Where(trivia => trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)
                                                                && trivia.SpanStart >= typeArgument.Span.End))
        {
            trailingTrivia = trailingTrivia.Add(SyntaxFactory.Space).Add(trivia);
        }

        return typeArgument.WithLeadingTrivia(leadingTrivia)
                           .WithTrailingTrivia(trailingTrivia);
    }

    /// <summary>
    /// Try to get the target type syntax
    /// </summary>
    /// <param name="root">Root</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <returns>Target type syntax</returns>
    private static TypeSyntax TryGetTypeSyntax(SyntaxNode root, Diagnostic diagnostic)
    {
        var node = root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true);

        return node switch
               {
                   QualifiedNameSyntax qualifiedName => qualifiedName,
                   GenericNameSyntax { Parent: QualifiedNameSyntax qualifiedName } genericName when qualifiedName.Right
                                                                                                    == genericName => qualifiedName,
                   AliasQualifiedNameSyntax aliasQualifiedName => aliasQualifiedName,
                   GenericNameSyntax { Parent: AliasQualifiedNameSyntax aliasQualifiedName } genericName when aliasQualifiedName.Name
                                                                                                              == genericName => aliasQualifiedName,
                   GenericNameSyntax { Parent: MemberAccessExpressionSyntax memberAccess } genericName when memberAccess.Name == genericName => null,
                   GenericNameSyntax genericName => genericName,
                   _ => node.AncestorsAndSelf().OfType<TypeSyntax>().FirstOrDefault()
               };
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH3103UseShorthandForNullableTypesAnalyzer.DiagnosticId];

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
                var typeSyntax = TryGetTypeSyntax(root, diagnostic);

                if (typeSyntax != null && CanApplyCodeFix(typeSyntax))
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH3103Title,
                                                              token => ApplyCodeFixAsync(context.Document, typeSyntax, token),
                                                              nameof(RH3103UseShorthandForNullableTypesCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}