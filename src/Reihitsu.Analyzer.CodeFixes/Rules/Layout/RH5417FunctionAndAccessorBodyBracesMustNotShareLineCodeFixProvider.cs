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
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider))]
public class RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Constants

    /// <summary>
    /// Stable equivalence key retained from the original public provider name
    /// </summary>
    private const string CodeActionEquivalenceKey = "RH5417MemberDeclarationBracesMustNotShareLineCodeFixProvider";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Applies the code fix to a member declaration whose body can be formatted safely as a unit. A member that shares its
    /// line with another member is first separated from it, so that both stand on lines of their own (SHARED-FIX-007)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="member">Member declaration whose braces share a line</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static Task<Document> ApplyCodeFixAsync(Document document, MemberDeclarationSyntax member, CancellationToken cancellationToken)
    {
        return BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync(document,
                                                                          member,
                                                                          static (separatedDocument,
                                                                                  separatedMember,
                                                                                  token) => ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(separatedDocument,
                                                                                                                                                  separatedMember,
                                                                                                                                                  GetParts,
                                                                                                                                                  keepsLinesAboveParts: true,
                                                                                                                                                  token),
                                                                          cancellationToken);
    }

    /// <summary>
    /// Resolves the directly covered member or accessor owner for a reported body brace
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="diagnosticSpan">Diagnostic span</param>
    /// <returns>The member that can be formatted safely, or <see langword="null"/> for local functions, lambdas, and anonymous methods</returns>
    private static MemberDeclarationSyntax GetFormattingMember(SyntaxNode root, TextSpan diagnosticSpan)
    {
        var block = root.FindToken(diagnosticSpan.Start).Parent?.FirstAncestorOrSelf<BlockSyntax>();

        return block?.Parent switch
               {
                   MemberDeclarationSyntax member => member,
                   AccessorDeclarationSyntax accessor => accessor.FirstAncestorOrSelf<MemberDeclarationSyntax>(),
                   _ => null
               };
    }

    /// <summary>
    /// Gets the parts of the member (RH5417-003, SHARED-FIX-013): the statements that stand directly in one of its own bodies
    /// — the body of a method, a constructor, a finalizer, an operator, or a conversion operator, and the bodies of the
    /// accessors of its accessor list —, its signature, the code in front of the opening brace of its body or of its accessor
    /// list, the code of each accessor other than its body, or the whole accessor where it has no block body, and the code
    /// behind the accessor list's closing brace — a property's initializer. The construct's own tokens are only the braces of
    /// its own bodies and of its accessor list
    /// </summary>
    /// <param name="member">The construct</param>
    /// <returns>The spans of the parts</returns>
    private static IEnumerable<TextSpan> GetParts(SyntaxNode member)
    {
        switch (member)
        {
            case BaseMethodDeclarationSyntax { Body: { } body }:
                {
                    return ConstructPartsCodeFixUtilities.GetTokenRunPart(member, default, body.OpenBraceToken)
                                                         .Concat(ConstructPartsCodeFixUtilities.GetStatementParts([body]));
                }

            case BasePropertyDeclarationSyntax { AccessorList: { } accessorList }:
                {
                    var parts = ConstructPartsCodeFixUtilities.GetTokenRunPart(member, default, accessorList.OpenBraceToken).ToList();

                    foreach (var accessor in accessorList.Accessors)
                    {
                        if (accessor.Body is { } accessorBody)
                        {
                            parts.AddRange(ConstructPartsCodeFixUtilities.GetTokenRunPart(accessor, default, accessorBody.OpenBraceToken));
                            parts.AddRange(ConstructPartsCodeFixUtilities.GetStatementParts([accessorBody]));
                        }
                        else
                        {
                            parts.Add(accessor.Span);
                        }
                    }

                    parts.AddRange(ConstructPartsCodeFixUtilities.GetTokenRunPart(member, accessorList.CloseBraceToken, default));

                    return parts;
                }

            default:
                {
                    return [];
                }
        }
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        // Two members on one line are separated by the fixes of both, so the fixes run one after another
        return DocumentOrderFixAllProvider.Create(new RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer());
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool FormatsThroughFormatter => true;

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var text = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return;
        }

        foreach (var diagnostic in context.Diagnostics)
        {
            if (GetFormattingMember(root, diagnostic.Location.SourceSpan) is not { } member
                || ReihitsuFormatter.FindUnsupportedSyntax(member) != null
                || ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart(root, text, member, GetParts, keepsLinesAboveParts: true))
            {
                continue;
            }

            context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH5417Title,
                                                      token => ApplyCodeFixAsync(context.Document, member, token),
                                                      CodeActionEquivalenceKey),
                                    diagnostic);
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}