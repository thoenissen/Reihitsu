using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Core;
using Reihitsu.Core.Enumerations;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Analyzer.CodeFixes.Base;

/// <summary>
/// Base code-fix provider for target-based attribute placement rules
/// </summary>
public abstract class TargetAttributePlacementCodeFixProviderBase : ReihitsuCodeFixProviderBase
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
    /// Target handled by this provider
    /// </summary>
    protected abstract AttributeTargets Target { get; }

    /// <summary>
    /// Default placement mode
    /// </summary>
    protected abstract TargetAttributePlacementMode DefaultPlacementMode { get; }

    /// <summary>
    /// Code-fix title
    /// </summary>
    protected abstract string CodeFixTitle { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Resolves the placement mode for a specific attribute list
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns>Placement mode</returns>
    protected virtual TargetAttributePlacementMode ResolvePlacementMode(AttributeListSyntax attributeList)
    {
        return DefaultPlacementMode;
    }

    /// <summary>
    /// Determines whether the attribute list is in scope for this code-fix provider
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="target">Resolved layout target (see <see cref="AttributeTargetUtilities.TryResolveLayoutTarget"/>)</param>
    /// <returns><see langword="true"/> when the attribute list should be processed</returns>
    protected virtual bool IsAttributeListInScope(AttributeListSyntax attributeList, AttributeTargets target)
    {
        return target == Target;
    }

    /// <summary>
    /// Applies the placement fix. A member whose list is placed on a line of its own and that shares its line with another
    /// member of its list, in front of it or behind it, is then separated from that member on each side, and each line the
    /// fix starts there gets the indentation of the declaration (SHARED-ATTR-026, SHARED-FIX-007)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="placementMode">Placement mode</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          AttributeListSyntax attributeList,
                                                          TargetAttributePlacementMode placementMode,
                                                          CancellationToken cancellationToken)
    {
        var listAnnotation = new SyntaxAnnotation();
        var placedDocument = await PlaceAttributeListAsync(document,
                                                           attributeList,
                                                           placementMode,
                                                           listAnnotation,
                                                           cancellationToken).ConfigureAwait(false);

        if (placementMode != TargetAttributePlacementMode.SeparateLine
            || attributeList.Parent is not MemberDeclarationSyntax)
        {
            return placedDocument;
        }

        var placedRoot = await placedDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        return placedRoot?.GetAnnotatedTokens(listAnnotation).FirstOrDefault().Parent?.Parent is MemberDeclarationSyntax placedMember
                   ? await BlankLineCodeFixUtilities.SeparateMemberAsync(placedDocument,
                                                                         placedMember,
                                                                         GetDeclarationIndentation(attributeList),
                                                                         cancellationToken)
                                                    .ConfigureAwait(false)
                   : placedDocument;
    }

    /// <summary>
    /// Places the attribute list on a line of its own or on the line of the token behind it
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="placementMode">Placement mode</param>
    /// <param name="listAnnotation">The annotation the closing bracket of the placed list carries in the result</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated document</returns>
    private static async Task<Document> PlaceAttributeListAsync(Document document,
                                                                AttributeListSyntax attributeList,
                                                                TargetAttributePlacementMode placementMode,
                                                                SyntaxAnnotation listAnnotation,
                                                                CancellationToken cancellationToken)
    {
        if (AttributeTargetUtilities.TryGetTokenAfterAttributeList(attributeList, out var tokenAfter) == false)
        {
            return document;
        }

        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var closeBracket = attributeList.CloseBracketToken;
        var updatedCloseBracket = closeBracket.WithTrailingTrivia(CreateCloseBracketTrailingTrivia(root, attributeList, placementMode))
                                              .WithAdditionalAnnotations(listAnnotation);
        var updatedTokenAfter = tokenAfter.WithLeadingTrivia(SyntaxFactory.TriviaList());
        var updatedRoot = root.ReplaceTokens([closeBracket, tokenAfter],
                                             (original, _) => original == closeBracket
                                                                  ? updatedCloseBracket
                                                                  : updatedTokenAfter);

        return document.WithSyntaxRoot(updatedRoot);
    }

    /// <summary>
    /// Creates the trailing trivia of the placed list's closing bracket: a line break and the indentation of the
    /// declaration for a separate line, or one space for the line of the token behind the list
    /// </summary>
    /// <param name="root">Syntax root of the document</param>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="placementMode">Placement mode</param>
    /// <returns>The trailing trivia of the closing bracket</returns>
    private static SyntaxTriviaList CreateCloseBracketTrailingTrivia(SyntaxNode root,
                                                                     AttributeListSyntax attributeList,
                                                                     TargetAttributePlacementMode placementMode)
    {
        if (placementMode != TargetAttributePlacementMode.SeparateLine)
        {
            return SyntaxFactory.TriviaList(SyntaxFactory.Space);
        }

        var endOfLine = ReihitsuFormatterHelpers.DetectEndOfLine(root);
        var trailingTrivia = SyntaxFactory.TriviaList(SyntaxFactory.EndOfLine(endOfLine));
        var indentation = GetDeclarationIndentation(attributeList);

        if (indentation.Length > 0)
        {
            trailingTrivia = trailingTrivia.Add(SyntaxFactory.Whitespace(indentation));
        }

        return trailingTrivia;
    }

    /// <summary>
    /// Gets the indentation of the declaration that carries the attribute list (SHARED-ATTR-008), which every line the
    /// separate-line fix starts gets (SHARED-ATTR-026)
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns>The indentation, in spaces</returns>
    private static string GetDeclarationIndentation(AttributeListSyntax attributeList)
    {
        // The indentation is normally the declaration's nesting depth, which is canonical: it self-corrects a stray
        // extra space or tab on the attribute list's own line instead of propagating it. That canonical value does not
        // exist when an object initializer or anonymous object sits between the declaration and its nearest brace
        // scope, because neither is a level - SyntaxIndentationUtilities' nesting-depth model has no way to turn "one
        // more initializer" into the anchor-derived column the formatter's own alignment contributors would place it
        // at. In that situation there is nothing to compute from, so the declaration's own first token - the earliest
        // attribute list already on it, or this list itself when it is the first one - is read directly from the
        // current source text instead, which also keeps a Fix All pass over several attribute lists sharing one line
        // correct, since every split member still aligns to the same first token regardless of which list is being split
        var indentColumn = SyntaxIndentationUtilities.HasAnchorScopeAncestor(attributeList)
                               ? SyntaxTokenPositionUtilities.GetColumn(attributeList.Parent.GetFirstToken())
                               : SyntaxIndentationUtilities.ComputeBaseIndentLevel(attributeList) * SyntaxIndentationUtilities.IndentSize;

        return new string(' ', indentColumn);
    }

    /// <summary>
    /// Determines whether a brace scope whose braces enclose the attribute list owns a brace the parser could not find
    /// (SHARED-ATTR-012). Such a scope silently drops out of <see cref="SyntaxIndentationUtilities.ComputeBaseIndentLevel"/>'s
    /// count instead of raising an error, which would understate the level-fallback indentation on exactly the transient,
    /// mid-edit documents where an IDE offers "Fix all in document" most often. This is unrelated to whether the level
    /// fallback is actually taken for a given attribute list, so the guard stays unconditional rather than trying to
    /// predict it. The scopes and their braces come from <see cref="ConstructDelimiterUtilities.TryGetEnclosingBraces"/>,
    /// the list the count itself uses, so a missing brace of the list's own declaration, whose braces follow the list,
    /// and a type declared with a semicolon, which has no braces, withhold nothing. Outside every initializer and anonymous
    /// object, the guard is also true when the line of the innermost enclosing opening brace is not indented four spaces
    /// per enclosing scope, a tab counted as four spaces: the nesting depth matches the formatter's column only where that
    /// brace sits at its own depth (SHARED-ATTR-021)
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns><see langword="true"/> when an enclosing scope has a missing brace or its innermost brace is off its column</returns>
    private static bool HasUnusableEnclosingScope(AttributeListSyntax attributeList)
    {
        var checksColumn = SyntaxIndentationUtilities.HasAnchorScopeAncestor(attributeList) == false;

        for (var ancestor = attributeList.Parent; ancestor != null; ancestor = ancestor.Parent)
        {
            if (ConstructDelimiterUtilities.TryGetEnclosingBraces(ancestor, attributeList.SpanStart, out var openBrace, out var closeBrace) == false)
            {
                continue;
            }

            if (openBrace.IsMissing
                || closeBrace.IsMissing)
            {
                return true;
            }

            if (checksColumn)
            {
                checksColumn = false;

                if (IsOffItsDepthColumn(openBrace, ancestor))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether the line of a scope's opening brace is not indented four spaces per enclosing scope, a tab
    /// counted as four spaces
    /// </summary>
    /// <param name="openBrace">Opening brace of the scope</param>
    /// <param name="scope">The scope</param>
    /// <returns><see langword="true"/> when the brace's line is not indented by the scope's nesting depth</returns>
    private static bool IsOffItsDepthColumn(SyntaxToken openBrace, SyntaxNode scope)
    {
        var line = openBrace.SyntaxTree.GetText().Lines.GetLineFromPosition(openBrace.SpanStart).ToString();

        return FormattingTextAnalysisUtilities.GetLeadingWhitespace(line).Sum(obj => obj == '\t' ? SyntaxIndentationUtilities.IndentSize : 1)
               != SyntaxIndentationUtilities.ComputeBaseIndentLevel(scope) * SyntaxIndentationUtilities.IndentSize;
    }

    /// <summary>
    /// Tries to get a fixable attribute list from a diagnostic
    /// </summary>
    /// <param name="root">Root</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <param name="attributeList">Resolved attribute list</param>
    /// <param name="placementMode">Resolved placement mode</param>
    /// <returns><see langword="true"/> when fix can be offered</returns>
    private bool TryGetFixableAttributeList(SyntaxNode root,
                                            Diagnostic diagnostic,
                                            out AttributeListSyntax attributeList,
                                            out TargetAttributePlacementMode placementMode)
    {
        var diagnosticNode = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent;

        placementMode = default;
        attributeList = diagnosticNode?.AncestorsAndSelf()
                                      .OfType<AttributeListSyntax>()
                                      .FirstOrDefault();

        if (attributeList == null
            || AttributeTargetUtilities.TryResolveLayoutTarget(attributeList, out var target) == false
            || IsAttributeListInScope(attributeList, target) == false
            || AttributeTargetUtilities.TryGetTokenAfterAttributeList(attributeList, out var tokenAfter) == false)
        {
            return false;
        }

        // Both placements rewrite the gap between the closing bracket and the member token: the fix overwrites the
        // bracket's trailing trivia and clears the member token's leading trivia, so trivia in that gap is destroyed
        // whichever placement is resolved. Trivia between the list's brackets is outside that gap and stays where it is,
        // so it does not withhold the fix. The formatter preserves a comment in the gap, so the fix stays unregistered
        // rather than reshaping the source destructively
        if (SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(attributeList.CloseBracketToken, tokenAfter))
        {
            return false;
        }

        placementMode = ResolvePlacementMode(attributeList);

        // The analyzer base never enforces a separate line on an inline auto-property accessor, because the formatter
        // keeps every attribute list there on the property's line. Such a list already sits where a single-line
        // placement would put it, so there is nothing to offer
        if (placementMode == TargetAttributePlacementMode.SeparateLine
            && (AttributeTargetUtilities.IsAttributeListOnInlineAutoPropertyAccessor(attributeList)
                || HasUnusableEnclosingScope(attributeList)))
        {
            return false;
        }

        return true;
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
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return;
        }

        foreach (var diagnostic in context.Diagnostics)
        {
            if (TryGetFixableAttributeList(root, diagnostic, out var attributeList, out var placementMode))
            {
                context.RegisterCodeFix(CodeAction.Create(CodeFixTitle,
                                                          token => ApplyCodeFixAsync(context.Document, attributeList, placementMode, token),
                                                          GetType().Name),
                                        diagnostic);
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}