using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;

namespace Reihitsu.Formatter.Pipeline.Precheck;

/// <summary>
/// The region-directive shape of the precheck (FMT-UNSUP-023)
/// </summary>
internal sealed partial class PrecheckPhase
{
    #region Methods

    /// <summary>
    /// Finds the first active <c>#region</c> or <c>#endregion</c> directive of a node that stands in the leading trivia of a
    /// token other than the excepted ones (FMT-UNSUP-023): the node's first token and a token in front of which a directive
    /// stands between declarations (<see cref="RegionDirectiveUtilities.StandsBetweenDeclarations"/>). A whole file that holds
    /// a top-level statement excepts none of them. A region directive in an inactive branch is no directive of the build being formatted and is not found. A node
    /// without a directive is left at once, and a token's position is only decided when its leading trivia holds a region
    /// directive
    /// </summary>
    /// <param name="node">The node the precheck decides on</param>
    /// <returns>The first such directive, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindRegionDirectiveInsideMember(SyntaxNode node)
    {
        if (node.ContainsDirectives == false)
        {
            return null;
        }

        var exceptsMemberPositions = node is not CompilationUnitSyntax compilationUnit
                                     || compilationUnit.Members.Any(static member => member is GlobalStatementSyntax) == false;
        var firstToken = node.GetFirstToken();

        foreach (var token in node.DescendantTokens())
        {
            if (token.HasLeadingTrivia == false)
            {
                continue;
            }

            var directive = token.LeadingTrivia.Where(static trivia => SyntaxTriviaUtilities.IsRegionDirective(trivia)
                                                                       && SyntaxTriviaUtilities.IsInactiveDirective(trivia) == false)
                                               .Cast<SyntaxTrivia?>()
                                               .FirstOrDefault();

            if (directive != null
                && (exceptsMemberPositions == false || (token != firstToken && RegionDirectiveUtilities.StandsBetweenDeclarations(token) == false)))
            {
                return directive;
            }
        }

        return null;
    }

    #endregion // Methods
}