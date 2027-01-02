using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Analyzer.Base;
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
    /// Analyzer that reports the diagnostics the code fix corrects, and the owner of which lists the rule checks and of the
    /// placement it requires
    /// </summary>
    protected abstract TargetAttributePlacementAnalyzerBase Analyzer { get; }

    /// <summary>
    /// Code-fix title
    /// </summary>
    protected abstract string CodeFixTitle { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Places the attribute list on a line of its own or on the line of the token behind it. Only a gap that breaks the rule
    /// is rewritten: the one behind the list (SHARED-ATTR-008, SHARED-ATTR-010), the one in front of the declaration's first
    /// list (SHARED-ATTR-032), or both. The separate-line fix also breaks the line behind a member that shares its last line
    /// with the next member of its list (SHARED-ATTR-026)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="analyzer">Analyzer that decides which gaps break the rule</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated document</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          AttributeListSyntax attributeList,
                                                          TargetAttributePlacementAnalyzerBase analyzer,
                                                          CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var updatedTokens = new Dictionary<SyntaxToken, SyntaxToken>();

        if (analyzer.HasViolationBehindList(attributeList, out var tokenAfter))
        {
            var closeBracket = attributeList.CloseBracketToken;

            updatedTokens[closeBracket] = closeBracket.WithTrailingTrivia(CreateCloseBracketTrailingTrivia(root,
                                                                                                           attributeList,
                                                                                                           analyzer.PlacementMode));
            updatedTokens[tokenAfter] = tokenAfter.WithLeadingTrivia(SyntaxFactory.TriviaList());
        }

        if (analyzer.PlacementMode == TargetAttributePlacementMode.SeparateLine)
        {
            var endOfLine = SyntaxFactory.EndOfLine(ReihitsuFormatterHelpers.DetectEndOfLine(root));
            var indentation = GetDeclarationIndentation(attributeList);

            if (TryGetGapInFrontToBreak(attributeList, analyzer, out var tokenBefore, out var firstToken))
            {
                BlankLineCodeFixUtilities.BreakGap(updatedTokens, tokenBefore, firstToken, indentation, endOfLine);
            }

            if (attributeList.Parent is MemberDeclarationSyntax member)
            {
                var lastToken = member.GetLastToken();
                var nextToken = lastToken.GetNextToken();

                if (BlankLineCodeFixUtilities.SharesLineWithSiblingMember(member, lastToken, nextToken))
                {
                    BlankLineCodeFixUtilities.BreakGap(updatedTokens, lastToken, nextToken, indentation, endOfLine);
                }
            }
        }

        return document.WithSyntaxRoot(root.ReplaceTokens(updatedTokens.Keys, (original, _) => updatedTokens[original]));
    }

    /// <summary>
    /// Tries to get the gap in front of the declaration's first list in which the separate-line fix breaks the line
    /// (SHARED-ATTR-032): the gap in front of the given list when the rule reports the list for it, or, for a later list of a
    /// member, the gap between the member and another member of the same list on its first line
    /// </summary>
    /// <param name="attributeList">Attribute list the fix places</param>
    /// <param name="analyzer">Analyzer that decides which gaps break the rule</param>
    /// <param name="tokenBefore">Token in front of the gap</param>
    /// <param name="firstToken">Token behind the gap</param>
    /// <returns><see langword="true"/> when the fix breaks the line there</returns>
    private static bool TryGetGapInFrontToBreak(AttributeListSyntax attributeList,
                                                TargetAttributePlacementAnalyzerBase analyzer,
                                                out SyntaxToken tokenBefore,
                                                out SyntaxToken firstToken)
    {
        firstToken = attributeList.OpenBracketToken;

        if (analyzer.HasViolationInFrontOfList(attributeList, out tokenBefore))
        {
            return true;
        }

        if (attributeList.Parent is not MemberDeclarationSyntax member)
        {
            return false;
        }

        firstToken = member.GetFirstToken();
        tokenBefore = firstToken.GetPreviousToken();

        return BlankLineCodeFixUtilities.SharesLineWithSiblingMember(member, tokenBefore, firstToken);
    }

    /// <summary>
    /// Determines whether only a multi-line comment separates the member that carries the attribute list from another member
    /// in a gap in which the separate-line fix would break the line (SHARED-FIX-020). For the first list of an enum member,
    /// that includes the gap behind the comma in front of the member (SHARED-ATTR-032); the fix never separates an enum
    /// member from the one behind it. A declaration that is no member, such as a local function or an accessor, has no such gap
    /// </summary>
    /// <param name="attributeList">Attribute list the fix places</param>
    /// <returns><see langword="true"/> when the fix could not separate the member from the other one</returns>
    private static bool SharesLineAcrossMultiLineComment(AttributeListSyntax attributeList)
    {
        if (attributeList.Parent is not MemberDeclarationSyntax member)
        {
            return false;
        }

        if (BlankLineCodeFixUtilities.SharesLineWithSiblingMemberAcrossMultiLineComment(member))
        {
            return true;
        }

        var tokenBefore = attributeList.OpenBracketToken.GetPreviousToken();

        return member is EnumMemberDeclarationSyntax
               && attributeList.SpanStart == member.SpanStart
               && tokenBefore.IsKind(SyntaxKind.CommaToken)
               && BlankLineCodeFixUtilities.IsMultiLineCommentGap(tokenBefore, attributeList.OpenBracketToken);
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
    /// separate-line fix starts gets (SHARED-ATTR-026, SHARED-ATTR-032)
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns>The indentation, in spaces</returns>
    private static string GetDeclarationIndentation(AttributeListSyntax attributeList)
    {
        // The indentation is normally the declaration's nesting depth, which is canonical: it self-corrects a stray
        // extra space on the attribute list's own line instead of propagating it. That canonical value does not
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
    /// per enclosing scope, every whitespace character counted as one column: the nesting depth matches the formatter's column only where that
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
    /// Determines whether the line of a scope's opening brace is not indented four spaces per enclosing scope, every
    /// whitespace character counted as one column
    /// </summary>
    /// <param name="openBrace">Opening brace of the scope</param>
    /// <param name="scope">The scope</param>
    /// <returns><see langword="true"/> when the brace's line is not indented by the scope's nesting depth</returns>
    private static bool IsOffItsDepthColumn(SyntaxToken openBrace, SyntaxNode scope)
    {
        var line = openBrace.SyntaxTree.GetText().Lines.GetLineFromPosition(openBrace.SpanStart).ToString();

        return FormattingTextAnalysisUtilities.GetLeadingWhitespace(line).Length
               != SyntaxIndentationUtilities.ComputeBaseIndentLevel(scope) * SyntaxIndentationUtilities.IndentSize;
    }

    /// <summary>
    /// Determines whether the gap between two neighboring tokens holds nothing but whitespace on one line
    /// </summary>
    /// <param name="tokenBefore">Token in front of the gap</param>
    /// <param name="tokenAfter">Token behind the gap</param>
    /// <returns><see langword="true"/> when the gap holds only whitespace</returns>
    private static bool HoldsOnlyWhitespace(SyntaxToken tokenBefore, SyntaxToken tokenAfter)
    {
        return tokenBefore.TrailingTrivia.Concat(tokenAfter.LeadingTrivia)
                                         .All(trivia => trivia.IsKind(SyntaxKind.WhitespaceTrivia));
    }

    /// <summary>
    /// Determines whether the gap between two neighboring tokens holds text the parser skipped because of a syntax error
    /// </summary>
    /// <param name="tokenBefore">Token in front of the gap</param>
    /// <param name="tokenAfter">Token behind the gap</param>
    /// <returns><see langword="true"/> when the gap holds skipped text</returns>
    private static bool HoldsSkippedText(SyntaxToken tokenBefore, SyntaxToken tokenAfter)
    {
        return tokenBefore.TrailingTrivia.Concat(tokenAfter.LeadingTrivia)
                                         .Any(trivia => trivia.IsKind(SyntaxKind.SkippedTokensTrivia));
    }

    /// <summary>
    /// Determines whether the attribute list belongs to a declaration inside an initializer or anonymous object that stands
    /// behind other code on its line, so that neither its nesting depth nor the column of its first token gives the column
    /// of the lines the fix starts (SHARED-ATTR-033)
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <returns><see langword="true"/> when the column of the declaration is not known</returns>
    private static bool HasUnknownDeclarationColumn(AttributeListSyntax attributeList)
    {
        return SyntaxIndentationUtilities.HasAnchorScopeAncestor(attributeList)
               && TargetAttributePlacementAnalyzerBase.SharesLineWithTokenInFront(attributeList.Parent.GetFirstToken(), out _);
    }

    /// <summary>
    /// Tries to get a fixable attribute list from a diagnostic
    /// </summary>
    /// <param name="root">Root</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <param name="attributeList">Resolved attribute list</param>
    /// <returns><see langword="true"/> when fix can be offered</returns>
    private bool TryGetFixableAttributeList(SyntaxNode root,
                                            Diagnostic diagnostic,
                                            out AttributeListSyntax attributeList)
    {
        var analyzer = Analyzer;
        var diagnosticNode = root.FindToken(diagnostic.Location.SourceSpan.Start).Parent;

        attributeList = diagnosticNode?.AncestorsAndSelf()
                                      .OfType<AttributeListSyntax>()
                                      .FirstOrDefault();

        if (attributeList == null
            || analyzer.IsAttributeListInScope(attributeList) == false)
        {
            return false;
        }

        var isBehind = analyzer.HasViolationBehindList(attributeList, out var tokenAfter);

        if (isBehind == false
            && analyzer.HasViolationInFrontOfList(attributeList, out _) == false)
        {
            return false;
        }

        if (analyzer.PlacementMode != TargetAttributePlacementMode.SeparateLine)
        {
            return true;
        }

        // The gap behind the list is replaced as a whole, so nothing but whitespace may stand in it (SHARED-ATTR-008). In the
        // gap in front, each comment stays with its token, but nothing tells on which side of the line break text the parser
        // skipped belongs (SHARED-ATTR-032)
        return (isBehind == false || HoldsOnlyWhitespace(attributeList.CloseBracketToken, tokenAfter))
               && (TryGetGapInFrontToBreak(attributeList, analyzer, out var tokenBefore, out var firstToken) == false
                   || HoldsSkippedText(tokenBefore, firstToken) == false)
               && SharesLineAcrossMultiLineComment(attributeList) == false
               && HasUnknownDeclarationColumn(attributeList) == false
               && HasUnusableEnclosingScope(attributeList) == false;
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
            if (TryGetFixableAttributeList(root, diagnostic, out var attributeList))
            {
                context.RegisterCodeFix(CodeAction.Create(CodeFixTitle,
                                                          token => ApplyCodeFixAsync(context.Document, attributeList, Analyzer, token),
                                                          GetType().Name),
                                        diagnostic);
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}