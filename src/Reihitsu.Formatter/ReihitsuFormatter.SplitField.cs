using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Core;
using Reihitsu.Formatter.Pipeline.StructuralTransforms.Rewriter;
using Reihitsu.Formatter.Utilities;

namespace Reihitsu.Formatter;

/// <summary>
/// Reihitsu code formatter: the split-field path of the context entry point, which formats a field declaration the
/// structural phase splits in the context of its declaring type without the members that do not share a line with it
/// </summary>
public static partial class ReihitsuFormatter
{
    #region Methods

    /// <summary>
    /// Determines whether the context entry point formats the target as a field declaration the structural phase splits
    /// (FMT-PIPE-029), whose context the phases receive without the members FMT-PIPE-039 leaves out
    /// </summary>
    /// <param name="targetNode">The target node, contained in the context</param>
    /// <param name="contextNode">The containing node</param>
    /// <returns><see langword="true"/> if the target is a field declaration the split splits; otherwise, <see langword="false"/></returns>
    private static bool IsSplitFieldInContext(SyntaxNode targetNode, SyntaxNode contextNode)
    {
        return targetNode != contextNode
               && targetNode is FieldDeclarationSyntax fieldDeclaration
               && FieldDeclarationSplitTransform.Splits(fieldDeclaration);
    }

    /// <summary>
    /// Creates the copy of the context the phases receive, with the target replaced by the given node. For a field declaration
    /// the split splits, the copy holds of the declaring type's members only the target and the members that share a line with
    /// it in the document, each left-out member whole, with its leading and trailing trivia; the type's own tokens stay, and a
    /// line break stands behind a delimited comment that spans several lines where the member behind it is left out
    /// (FMT-PIPE-039). For every other target the copy holds the whole context
    /// </summary>
    /// <param name="targetNode">The target node, contained in the context</param>
    /// <param name="replacementTarget">The node that stands in for the target in the copy</param>
    /// <param name="contextNode">The containing node</param>
    /// <param name="leftOutSpans">The full spans, in the caller's syntax tree and in ascending order, of the members left out of the copy, each without the characters a line break of the copy stands in for</param>
    /// <returns>The copy, as the root of a tree of its own</returns>
    private static SyntaxNode CreatePhaseInput(SyntaxNode targetNode,
                                               SyntaxNode replacementTarget,
                                               SyntaxNode contextNode,
                                               out IReadOnlyList<TextSpan> leftOutSpans)
    {
        if (IsSplitFieldInContext(targetNode, contextNode) == false)
        {
            leftOutSpans = [];

            return contextNode.ReplaceNode(targetNode, replacementTarget);
        }

        var targetField = (FieldDeclarationSyntax)targetNode;

        // SplitsFieldDeclaration admits only a member of a class, struct, record, interface, or union
        var declaringType = (TypeDeclarationSyntax)targetField.Parent;
        var members = declaringType.Members;
        var targetIndex = members.IndexOf(targetField);
        var firstKeptIndex = MayShareLineWithPrecedingMember(targetField, targetIndex) ? targetIndex - 1 : targetIndex;
        var lastKeptIndex = MayShareLineWithFollowingMember(targetField, targetIndex) ? targetIndex + 1 : targetIndex;
        var keptMembers = new List<MemberDeclarationSyntax>(lastKeptIndex - firstKeptIndex + 1);
        var leftOutMemberSpans = new List<TextSpan>();

        for (var memberIndex = 0; memberIndex < members.Count; memberIndex++)
        {
            if (memberIndex == targetIndex)
            {
                keptMembers.Add((MemberDeclarationSyntax)replacementTarget);
            }
            else if (memberIndex >= firstKeptIndex
                     && memberIndex <= lastKeptIndex)
            {
                keptMembers.Add(members[memberIndex]);
            }
            else
            {
                leftOutMemberSpans.Add(members[memberIndex].FullSpan);
            }
        }

        leftOutSpans = leftOutMemberSpans;

        var reducedType = declaringType.WithMembers(SyntaxFactory.List(keptMembers));

        // No kept token stands on the closing line of a comment in front of a left-out member (FMT-PIPE-039), so a line break
        // stands in for the members left out there. The type's braces take it, because neither of them is written back, and the
        // span of the first of those members starts behind it, so that the spans still measure the text the copy lacks
        if (firstKeptIndex > 0
            && SyntaxTriviaUtilities.EndsOnClosingLineOfComment(declaringType.OpenBraceToken.TrailingTrivia))
        {
            var openBrace = declaringType.OpenBraceToken;

            reducedType = reducedType.WithOpenBraceToken(openBrace.WithTrailingTrivia(openBrace.TrailingTrivia.Add(SyntaxFactory.LineFeed)));
            leftOutMemberSpans[0] = TextSpan.FromBounds(leftOutMemberSpans[0].Start + 1, leftOutMemberSpans[0].End);
        }

        if (lastKeptIndex < members.Count - 1
            && SyntaxTriviaUtilities.EndsOnClosingLineOfComment(members[lastKeptIndex].GetTrailingTrivia()))
        {
            var closeBrace = declaringType.CloseBraceToken;

            reducedType = reducedType.WithCloseBraceToken(closeBrace.WithLeadingTrivia(closeBrace.LeadingTrivia.Insert(0, SyntaxFactory.LineFeed)));
            leftOutMemberSpans[firstKeptIndex] = TextSpan.FromBounds(leftOutMemberSpans[firstKeptIndex].Start + 1,
                                                                     leftOutMemberSpans[firstKeptIndex].End);
        }

        return declaringType == contextNode
                   ? reducedType
                   : contextNode.ReplaceNode(declaringType, reducedType);
    }

    /// <summary>
    /// Determines whether the member in front of a field declaration may share the declaration's first line: nothing in the
    /// gap between the two starts a line in the document (FMT-PIPE-029, FMT-PIPE-039)
    /// </summary>
    /// <param name="targetField">The field declaration</param>
    /// <param name="targetIndex">The index of the declaration among the members of its type</param>
    /// <returns><see langword="true"/> if a member stands in front of the declaration and nothing in the gap starts a line; otherwise, <see langword="false"/></returns>
    private static bool MayShareLineWithPrecedingMember(FieldDeclarationSyntax targetField, int targetIndex)
    {
        var firstToken = targetField.GetFirstToken();

        return targetIndex > 0
               && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(SyntaxTokenNavigationUtilities.GetPreviousToken(firstToken), firstToken) == false;
    }

    /// <summary>
    /// Determines whether the member behind a field declaration may share the declaration's last line: nothing in the gap
    /// between the two starts a line in the document (FMT-PIPE-029, FMT-PIPE-039)
    /// </summary>
    /// <param name="targetField">The field declaration</param>
    /// <param name="targetIndex">The index of the declaration among the members of its type</param>
    /// <returns><see langword="true"/> if a member stands behind the declaration and nothing in the gap starts a line; otherwise, <see langword="false"/></returns>
    private static bool MayShareLineWithFollowingMember(FieldDeclarationSyntax targetField, int targetIndex)
    {
        var lastToken = targetField.GetLastToken();

        return targetIndex < ((TypeDeclarationSyntax)targetField.Parent).Members.Count - 1
               && SyntaxTriviaUtilities.AreSeparatedByEndOfLine(lastToken, SyntaxTokenNavigationUtilities.GetNextToken(lastToken)) == false;
    }

    /// <summary>
    /// Gets the token behind the last of the split fields in the layout of their context
    /// </summary>
    /// <param name="formattedFields">The fields as the phases lay them out in their context, in their order</param>
    /// <returns>The token behind the last field</returns>
    private static SyntaxToken GetTokenBehind(List<FieldDeclarationSyntax> formattedFields)
    {
        var lastField = formattedFields[formattedFields.Count - 1];

        return SyntaxTokenNavigationUtilities.GetNextToken(lastField.GetLastToken());
    }

    /// <summary>
    /// Writes the split fields back into the document in place of the field declaration they were split from
    /// </summary>
    /// <param name="document">The Roslyn Document containing the field declaration</param>
    /// <param name="root">The document's root</param>
    /// <param name="targetField">The field declaration the split splits</param>
    /// <param name="formattedFields">The fields as the phases lay them out in their context, in their order</param>
    /// <param name="sharesLine">Whether the target shares its first line with the member in front, and its last line with the member behind</param>
    /// <param name="annotations">The annotation that marks the target\'s first token, and the one that marks every field the split makes of the target</param>
    /// <returns>A new document with the split fields</returns>
    private static Document ReplaceTargetField(Document document,
                                               SyntaxNode root,
                                               FieldDeclarationSyntax targetField,
                                               List<FieldDeclarationSyntax> formattedFields,
                                               (bool WithPrecedingMember, bool WithFollowingMember) sharesLine,
                                               (SyntaxAnnotation Token, SyntaxAnnotation Field) annotations)
    {
        var declaringType = (TypeDeclarationSyntax)targetField.Parent;
        var updatedMembers = TargetWriteBackUtilities.ReplaceTargetBySplitFields(declaringType.Members,
                                                                                 declaringType.Members.IndexOf(targetField),
                                                                                 formattedFields,
                                                                                 sharesLine,
                                                                                 ReihitsuFormatterHelpers.DetectEndOfLine(root),
                                                                                 annotations);

        return document.WithSyntaxRoot(root.ReplaceNode(declaringType, declaringType.WithMembers(SyntaxFactory.List(updatedMembers))));
    }

    /// <summary>
    /// Formats the type that declares a field declaration the structural phase splits, and writes back in place of the
    /// declaration every field the split makes of it, and nothing else of the context (FMT-PIPE-029)
    /// </summary>
    /// <param name="document">The Roslyn Document containing both nodes</param>
    /// <param name="root">The document's root</param>
    /// <param name="targetField">The field declaration the split splits</param>
    /// <param name="contextNode">A containing syntax node used while formatting the target</param>
    /// <param name="maximumLineLength">The maximum line length the caller passes (FMT-PIPE-040)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// A result whose output is a new Document with the split fields written back, or the unchanged document when the fields
    /// cannot be found or the formatter refuses the input of its phases as unsupported, which the result reports
    /// (FMT-UNSUP-002)
    /// </returns>
    /// <remarks>
    /// The phases receive the context without the members of the type that do not share a line with the target, so the fields
    /// written back do not depend on what those members hold (FMT-PIPE-039). The first field keeps the target's leading
    /// trivia, and its first token the line and column the target's first token has in the document (FMT-PIPE-017,
    /// FMT-PIPE-018); the last keeps the target's trailing trivia, with the line it ends ended as the phases end every
    /// other line (FMT-PIPE-010); every other line of the fields is the phases' layout. When another member of the type
    /// shares the target's first or last line, which is read from the context as the phases lay it out and asked only where
    /// nothing in the gap starts a line in the document, the whitespace in that gap is replaced by one line
    /// break and the indentation the phases give a later field, so no field shares a line with another
    /// member; a comment in the trailing trivia in front of the gap stays behind its token, and the leading trivia behind the
    /// gap, a documentation comment included, goes with its member onto the next line
    /// </remarks>
    private static FormattingResult<Document> FormatSplitFieldInContext(Document document,
                                                                        SyntaxNode root,
                                                                        FieldDeclarationSyntax targetField,
                                                                        SyntaxNode contextNode,
                                                                        int maximumLineLength,
                                                                        CancellationToken cancellationToken)
    {
        // SplitsFieldDeclaration admits only a member of a class, struct, record, interface, or union
        var targetIndex = ((TypeDeclarationSyntax)targetField.Parent).Members.IndexOf(targetField);
        var originalFirstToken = targetField.GetFirstToken();

        var annotations = (Token: new SyntaxAnnotation(), Field: new SyntaxAnnotation());

        // Whether another member shares the target's first or last line is a question only where nothing in the gap starts a
        // line in the document; where something does, the gap's trivia stays as it stands (FMT-PIPE-010, FMT-PIPE-018). Only
        // such a member reaches the phases with the target (FMT-PIPE-039)
        var mayShareLineWithPrecedingMember = MayShareLineWithPrecedingMember(targetField, targetIndex);
        var mayShareLineWithFollowingMember = MayShareLineWithFollowingMember(targetField, targetIndex);

        // A first field that keeps the target's line keeps its first token's document column, and the indentation phase lays
        // out its other lines from that column (FMT-PIPE-017). A first field that starts the next line, behind another member,
        // stands where the phases place a member, so its lines are laid out as the phases place them. Which of the two applies
        // is the phases' result, so a context laid out for the one the result does not confirm is laid out again for the
        // other; the column is read only by the indentation phase, so the second layout starts the same lines
        var documentColumn = ReihitsuFormatterHelpers.ComputeDocumentColumn(originalFirstToken);

        // The split builds every field from the target, so each field it makes carries the target's annotation, and the
        // first of them the annotated first token, which the target-position fact marks (FMT-PIPE-024)
        var contextResult = FormatContext(document,
                                          targetField,
                                          contextNode,
                                          mayShareLineWithPrecedingMember ? null : documentColumn,
                                          annotations,
                                          maximumLineLength,
                                          cancellationToken);

        if (contextResult.Unsupported != null)
        {
            return new FormattingResult<Document>(document, contextResult.Unsupported);
        }

        if (TargetWriteBackUtilities.TryGetSplitFields(contextResult.Output, targetField, annotations.Field, out var formattedFields) == false)
        {
            return new FormattingResult<Document>(document, null);
        }

        var sharesLineWithPrecedingMember = mayShareLineWithPrecedingMember
                                            && TargetWriteBackUtilities.StartsLineInLayout(formattedFields[0].GetFirstToken());

        if (mayShareLineWithPrecedingMember
            && sharesLineWithPrecedingMember == false)
        {
            // The context is the same as in the first layout, which the formatter did not refuse
            var secondContextResult = FormatContext(document,
                                                    targetField,
                                                    contextNode,
                                                    documentColumn,
                                                    annotations,
                                                    maximumLineLength,
                                                    cancellationToken);

            if (TargetWriteBackUtilities.TryGetSplitFields(secondContextResult.Output,
                                                           targetField,
                                                           annotations.Field,
                                                           out formattedFields) == false)
            {
                return new FormattingResult<Document>(document, null);
            }
        }

        var sharesLineWithFollowingMember = mayShareLineWithFollowingMember
                                            && TargetWriteBackUtilities.StartsLineInLayout(GetTokenBehind(formattedFields));

        return new FormattingResult<Document>(ReplaceTargetField(document,
                                                                 root,
                                                                 targetField,
                                                                 formattedFields,
                                                                 (sharesLineWithPrecedingMember, sharesLineWithFollowingMember),
                                                                 annotations),
                                              null);
    }

    #endregion // Methods
}