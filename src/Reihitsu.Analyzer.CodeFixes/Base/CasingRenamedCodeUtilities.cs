using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.CodeFixes.Base;

/// <summary>
/// Checks of the code a rename of the casing code fixes wrote: each compares the documents the renamer changed with the
/// ones before the rename, by their tokens and annotations, without asking what a symbol is or refers to
/// </summary>
internal static class CasingRenamedCodeUtilities
{
    #region Methods

    /// <summary>
    /// Determines whether a rename changed code other than the references of the rename cascade
    /// </summary>
    /// <param name="originalSolution">Solution before the rename</param>
    /// <param name="renamedSolution">Solution after the rename</param>
    /// <param name="oldNames">Old names of the rename, as <see cref="CasingRenameSafetyUtilities.GetOldNames"/> gives them</param>
    /// <param name="identifier">New name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> when a changed document holds a token that is no reference of the cascade and differs from the original; otherwise, <see langword="false"/></returns>
    /// <remarks>
    /// The renamer keeps the binding of a reference to another symbol that the new name would capture by rewriting
    /// that reference, such as qualifying it, turning an extension call into a static call, or casting an argument,
    /// without reporting a conflict. Renaming the cascade only replaces, or qualifies, identifiers that carry an old
    /// name, so the tokens of every changed document, structured trivia included, are walked side by side: a token
    /// that carries no old name has to stay as written, and an identifier that carries one may be renamed and may get a
    /// qualifier in front of it. Reading the two token sequences, instead of a text diff whose alignment is a heuristic,
    /// decides a qualified reference alike wherever an identifier spelled like the new name stands next to it.
    /// A name the cascade still carries after the rename is no old name, so a reference to another symbol spelled that
    /// way, such as a field spelled like the parameter of the other part of a partial method, does not count as a
    /// reference of the cascade
    /// </remarks>
    internal static async Task<bool> RewritesOtherCodeAsync(Solution originalSolution,
                                                            Solution renamedSolution,
                                                            ImmutableHashSet<string> oldNames,
                                                            string identifier,
                                                            CancellationToken cancellationToken)
    {
        foreach (var documentId in renamedSolution.GetChanges(originalSolution)
                                                  .GetProjectChanges()
                                                  .SelectMany(static changes => changes.GetChangedDocuments()))
        {
            var originalRoot = await originalSolution.GetDocument(documentId).GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var renamedRoot = await renamedSolution.GetDocument(documentId).GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

            if (OnlyRenamesOrQualifies(originalRoot.DescendantTokens(descendIntoTrivia: true).ToList(),
                                       renamedRoot.DescendantTokens(descendIntoTrivia: true).ToList(),
                                       oldNames,
                                       identifier) == false)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether the rename writes the new name where it is a keyword: with the verbatim prefix <c>@</c> at the
    /// declaration or at a reference, or without it where the written text would read it as a keyword
    /// </summary>
    /// <param name="originalSolution">Solution before the rename</param>
    /// <param name="renamedSolution">Solution after the rename</param>
    /// <param name="identifier">New name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> when a changed document holds more identifiers spelled <c>@</c> and the new name after the rename than before it, or its text reads such an identifier spelled as the new name as a keyword; otherwise, <see langword="false"/></returns>
    /// <remarks>
    /// The renamer escapes the new name wherever it is a keyword at that position: a reserved keyword everywhere, and a
    /// contextual keyword only where it is a keyword, such as <c>await</c> inside an async method or a name inside a query
    /// expression. Where it leaves such a name unescaped, as for <c>await</c> inside an async local function, the renamed
    /// tree holds an identifier that its own text reads as a keyword when it is parsed again.
    /// Reading the renamer's result instead of a keyword list decides every such position alike (SHARED-CASING-013)
    /// </remarks>
    internal static async Task<bool> WritesNameAsKeywordAsync(Solution originalSolution,
                                                              Solution renamedSolution,
                                                              string identifier,
                                                              CancellationToken cancellationToken)
    {
        var verbatimText = "@" + identifier;

        foreach (var documentId in renamedSolution.GetChanges(originalSolution)
                                                  .GetProjectChanges()
                                                  .SelectMany(static changes => changes.GetChangedDocuments()))
        {
            var originalRoot = await originalSolution.GetDocument(documentId).GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var renamedTree = await renamedSolution.GetDocument(documentId).GetSyntaxTreeAsync(cancellationToken).ConfigureAwait(false);
            var renamedRoot = await renamedTree.GetRootAsync(cancellationToken).ConfigureAwait(false);

            if (CountVerbatimIdentifiers(renamedRoot, verbatimText) > CountVerbatimIdentifiers(originalRoot, verbatimText))
            {
                return true;
            }

            var renamedText = await renamedTree.GetTextAsync(cancellationToken).ConfigureAwait(false);
            var reparsedRoot = await CSharpSyntaxTree.ParseText(renamedText,
                                                                renamedTree.Options as CSharpParseOptions,
                                                                renamedTree.FilePath,
                                                                cancellationToken)
                                                     .GetRootAsync(cancellationToken)
                                                     .ConfigureAwait(false);

            // An identifier the renamer wrote as the bare new name has to stay an identifier when its text is read again
            if (renamedRoot.DescendantTokens()
                           .Where(token => token.IsKind(SyntaxKind.IdentifierToken)
                                           && string.Equals(token.Text, identifier, StringComparison.Ordinal))
                           .Any(token => reparsedRoot.FindToken(token.SpanStart).IsKind(SyntaxKind.IdentifierToken) == false))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether Roslyn attached a conflict annotation to any changed document
    /// </summary>
    /// <param name="originalSolution">Solution before the rename</param>
    /// <param name="renamedSolution">Solution after the rename</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> when a changed document contains a conflict annotation; otherwise, <see langword="false"/></returns>
    internal static async Task<bool> HasConflictAnnotationsAsync(Solution originalSolution,
                                                                 Solution renamedSolution,
                                                                 CancellationToken cancellationToken)
    {
        foreach (var documentId in renamedSolution.GetChanges(originalSolution)
                                                  .GetProjectChanges()
                                                  .SelectMany(static changes => changes.GetChangedDocuments()))
        {
            var document = renamedSolution.GetDocument(documentId);
            var root = document == null
                           ? null
                           : await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

            if (root?.GetAnnotatedNodesAndTokens(ConflictAnnotation.Kind).Any() == true)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Determines whether the tokens of a renamed document differ from the original ones only by renamed or qualified
    /// identifiers that carry an old name
    /// </summary>
    /// <param name="originalTokens">Tokens of the document before the rename</param>
    /// <param name="renamedTokens">Tokens of the document after the rename</param>
    /// <param name="oldNames">Old names of the rename</param>
    /// <param name="identifier">New name</param>
    /// <returns><see langword="true"/> when every other token stays as written; otherwise, <see langword="false"/></returns>
    /// <remarks>
    /// An identifier that carries an old name matches an identifier spelled with the new name or with its own name,
    /// either in the same place or as the name of a qualifier the renamer may put in front of it, which
    /// <see cref="FindQualifiedName"/> reads from the syntax of the renamed tree
    /// </remarks>
    private static bool OnlyRenamesOrQualifies(List<SyntaxToken> originalTokens,
                                               List<SyntaxToken> renamedTokens,
                                               ImmutableHashSet<string> oldNames,
                                               string identifier)
    {
        var renamedIndex = 0;

        foreach (var originalToken in originalTokens)
        {
            if (renamedIndex >= renamedTokens.Count)
            {
                return false;
            }

            if (originalToken.IsKind(SyntaxKind.IdentifierToken)
                && oldNames.Contains(originalToken.ValueText))
            {
                var nameIndex = FindQualifiedName(renamedTokens, renamedIndex, originalToken.ValueText, identifier);

                if (nameIndex < 0)
                {
                    return false;
                }

                renamedIndex = nameIndex + 1;
            }
            else
            {
                var renamedToken = renamedTokens[renamedIndex];

                if (renamedToken.RawKind != originalToken.RawKind
                    || string.Equals(renamedToken.Text, originalToken.Text, StringComparison.Ordinal) == false)
                {
                    return false;
                }

                renamedIndex++;
            }
        }

        return renamedIndex == renamedTokens.Count;
    }

    /// <summary>
    /// Finds the renamed identifier of a reference that carries an old name, behind the qualifier the renamer may have
    /// put in front of it
    /// </summary>
    /// <param name="renamedTokens">Tokens of the document after the rename</param>
    /// <param name="startIndex">Index of the first renamed token of the reference</param>
    /// <param name="oldName">Old name the reference carries</param>
    /// <param name="identifier">New name</param>
    /// <returns>The index of the renamed identifier, or <c>-1</c> when the tokens are no such reference</returns>
    /// <remarks>
    /// The qualifier is read from the syntax of the renamed tree: the token at <paramref name="startIndex"/> has to be
    /// the identifier itself, or the first token of the left side of the innermost member access, qualified name,
    /// alias-qualified name, or qualified cref that starts with it and whose name is the identifier. That left side
    /// has to be <c>this</c>, <c>base</c>, or a name or type, whatever type arguments it holds
    /// </remarks>
    private static int FindQualifiedName(List<SyntaxToken> renamedTokens, int startIndex, string oldName, string identifier)
    {
        if (startIndex >= renamedTokens.Count)
        {
            return -1;
        }

        var firstToken = renamedTokens[startIndex];

        if (IsNameOf(firstToken, oldName, identifier))
        {
            return startIndex;
        }

        var nameToken = FindQualifiedNameToken(firstToken, oldName, identifier);

        if (nameToken == default)
        {
            return -1;
        }

        for (var nameIndex = startIndex + 1; nameIndex < renamedTokens.Count; nameIndex++)
        {
            if (renamedTokens[nameIndex] == nameToken)
            {
                return nameIndex;
            }
        }

        return -1;
    }

    /// <summary>
    /// Finds the identifier of the innermost qualified name that starts at a token
    /// </summary>
    /// <param name="firstToken">Token the qualified name starts at</param>
    /// <param name="oldName">Old name the reference carries</param>
    /// <param name="identifier">New name</param>
    /// <returns>The identifier token, or <c>default</c> when no accepted qualified name starts at the token</returns>
    private static SyntaxToken FindQualifiedNameToken(SyntaxToken firstToken, string oldName, string identifier)
    {
        foreach (var node in firstToken.Parent.AncestorsAndSelf())
        {
            if (node.GetFirstToken() != firstToken)
            {
                break;
            }

            var (qualifier, name) = GetQualifierAndName(node);

            if (name != null
                && IsNameOf(name.Identifier, oldName, identifier))
            {
                return qualifier is ThisExpressionSyntax or BaseExpressionSyntax or TypeSyntax
                           ? name.Identifier
                           : default;
            }
        }

        return default;
    }

    /// <summary>
    /// Gets the left side and the name of a member access, qualified name, alias-qualified name, or qualified cref
    /// </summary>
    /// <param name="node">Node</param>
    /// <returns>The left side and the name, or <see langword="null"/> for both when the node is none of these</returns>
    private static (SyntaxNode Qualifier, SimpleNameSyntax Name) GetQualifierAndName(SyntaxNode node)
    {
        return node switch
               {
                   MemberAccessExpressionSyntax memberAccess when memberAccess.IsKind(SyntaxKind.SimpleMemberAccessExpression) => (memberAccess.Expression, memberAccess.Name),
                   QualifiedNameSyntax qualifiedName => (qualifiedName.Left, qualifiedName.Right),
                   AliasQualifiedNameSyntax aliasQualifiedName => (aliasQualifiedName.Alias, aliasQualifiedName.Name),
                   QualifiedCrefSyntax { Member: NameMemberCrefSyntax { Name: SimpleNameSyntax name } } qualifiedCref => (qualifiedCref.Container, name),
                   _ => (null, null),
               };
    }

    /// <summary>
    /// Determines whether a token is an identifier spelled with the given old name or with the new name
    /// </summary>
    /// <param name="token">Token</param>
    /// <param name="oldName">Old name</param>
    /// <param name="identifier">New name</param>
    /// <returns><see langword="true"/> when the token is such an identifier; otherwise, <see langword="false"/></returns>
    private static bool IsNameOf(SyntaxToken token, string oldName, string identifier)
    {
        return token.IsKind(SyntaxKind.IdentifierToken)
               && (string.Equals(token.ValueText, identifier, StringComparison.Ordinal)
                   || string.Equals(token.ValueText, oldName, StringComparison.Ordinal));
    }

    /// <summary>
    /// Counts the identifier tokens of a syntax root that are spelled exactly as the given verbatim text
    /// </summary>
    /// <param name="root">Syntax root</param>
    /// <param name="verbatimText">Identifier text with the verbatim prefix</param>
    /// <returns>The number of such identifier tokens</returns>
    private static int CountVerbatimIdentifiers(SyntaxNode root, string verbatimText)
    {
        return root == null
                   ? 0
                   : root.DescendantTokens().Count(token => token.IsKind(SyntaxKind.IdentifierToken)
                                                            && string.Equals(token.Text, verbatimText, StringComparison.Ordinal));
    }

    #endregion // Methods
}