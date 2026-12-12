using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Core;

/// <summary>
/// Helper methods that read the conditional directives of a span of a declaration, for
/// <see cref="OrderingDeclarationUtilities"/>, <see cref="OrderingMoveSafety"/>, and
/// <see cref="EmptyTypeDeclarationSemicolonAnalysisUtilities"/>
/// </summary>
internal static class ConditionalGroupUnitUtilities
{
    #region Methods

    /// <summary>
    /// Gets the conditional directives (<see cref="SyntaxTriviaUtilities.IsConditionalDirective"/>) that start inside a
    /// span of the tree
    /// </summary>
    /// <param name="root">Root of the tree</param>
    /// <param name="span">Span</param>
    /// <returns>The conditional directives</returns>
    internal static List<DirectiveTriviaSyntax> GetConditionalDirectives(SyntaxNode root, TextSpan span)
    {
        return root.DescendantTrivia(span)
                   .Where(trivia => span.Contains(trivia.SpanStart)
                                    && SyntaxTriviaUtilities.IsConditionalDirective(trivia))
                   .Select(trivia => trivia.GetStructure())
                   .OfType<DirectiveTriviaSyntax>()
                   .ToList();
    }

    #endregion // Methods
}