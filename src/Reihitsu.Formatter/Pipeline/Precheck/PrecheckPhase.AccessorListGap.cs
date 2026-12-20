using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.Precheck;

/// <summary>
/// The shape of the precheck for a comment, a directive, or disabled text in front of the opening brace of an accessor list
/// (FMT-UNSUP-025)
/// </summary>
internal sealed partial class PrecheckPhase
{
    #region Methods

    /// <summary>
    /// Finds the first comment, directive, or disabled text between the <c>{</c> of a property's or an indexer's accessor list
    /// and the token in front of it — the property's name or the <c>]</c> of the indexer's parameter list — in the trailing
    /// trivia of that token or in the leading trivia of the <c>{</c> (FMT-UNSUP-025). Only a list the line-break phase joins
    /// onto its declaration's line counts: every accessor without a body and the list without a comment or directive between
    /// its braces (<see cref="SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective"/>), and no
    /// accessor with an attribute (<see cref="SyntaxNodeUtilities.HasAttributedAccessor"/>). The node is the declaration, which
    /// holds both tokens of the gap, so an input that holds only the accessor list or one of its accessors is not looked at
    /// (FMT-UNSUP-003); an event's accessor list is not this shape's
    /// </summary>
    /// <param name="declaration">The property or indexer declaration</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaInFrontOfAccessorList(BasePropertyDeclarationSyntax declaration)
    {
        var accessorList = declaration.AccessorList;

        if (accessorList == null
            || accessorList.OpenBraceToken.IsMissing
            || SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(accessorList) == false
            || SyntaxNodeUtilities.HasAttributedAccessor(accessorList))
        {
            return null;
        }

        return FindFirstUnsupportedOperatorTrivia(SyntaxTokenNavigationUtilities.GetPreviousToken(accessorList.OpenBraceToken).TrailingTrivia)
                   ?? FindFirstUnsupportedOperatorTrivia(accessorList.OpenBraceToken.LeadingTrivia);
    }

    #endregion // Methods
}