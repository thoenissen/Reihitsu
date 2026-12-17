using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Pipeline.Core.Utilities;

namespace Reihitsu.Formatter.Pipeline.Precheck;

/// <summary>
/// The shape of the precheck for a comment, a directive, or disabled text inside a declaration's type or a <c>ref</c> or
/// <c>scoped</c> type (FMT-UNSUP-024)
/// </summary>
internal sealed partial class PrecheckPhase
{
    #region Methods

    /// <summary>
    /// Finds the first comment, directive, or disabled text between two tokens of a type that a node owns (FMT-UNSUP-024): the
    /// type of a declaration whose type stands in front of what it declares (FMT-BREAK-056,
    /// <see cref="JoinedGapUtilities.GetDeclaredType"/>), the type of a parameter, the explicit return type of a parenthesized
    /// lambda, the type of a conversion operator, the name of the explicit interface specifier of a member, and a <c>ref</c> or
    /// <c>scoped</c> type, which owns itself wherever it stands. The node is the owner of the type, so an input that holds only
    /// the type of a declaration, or a part of it, holds no owner and is not looked at, and neither is one that holds only a part
    /// of a <c>ref</c> or <c>scoped</c> type (FMT-UNSUP-003). A <c>ref</c> or <c>scoped</c> type that is a declaration's type, or
    /// lies inside one, is looked at by both owners; the caller keeps the first trivia, so both give the same answer
    /// </summary>
    /// <param name="node">The node that may own such a type</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaInsideDeclarationType(SyntaxNode node)
    {
        var type = node switch
                   {
                       ParameterSyntax parameter => parameter.Type,
                       ParenthesizedLambdaExpressionSyntax lambda => lambda.ReturnType,
                       ConversionOperatorDeclarationSyntax conversionOperator => conversionOperator.Type,
                       _ => JoinedGapUtilities.GetDeclaredType(node)
                   };

        var interfaceName = node switch
                            {
                                BasePropertyDeclarationSyntax property => property.ExplicitInterfaceSpecifier?.Name,
                                MethodDeclarationSyntax method => method.ExplicitInterfaceSpecifier?.Name,
                                OperatorDeclarationSyntax operatorDeclaration => operatorDeclaration.ExplicitInterfaceSpecifier?.Name,
                                ConversionOperatorDeclarationSyntax conversionOperator => conversionOperator.ExplicitInterfaceSpecifier?.Name,
                                _ => null
                            };

        var refType = node is RefTypeSyntax or ScopedTypeSyntax ? (TypeSyntax)node : null;

        return SelectFirst(SelectFirst(FindTriviaBetweenTokensOfType(type), FindTriviaBetweenTokensOfType(interfaceName)),
                           FindTriviaBetweenTokensOfType(refType));
    }

    /// <summary>
    /// Finds the first comment, directive, or disabled text between two tokens of a type, nested types included (FMT-UNSUP-024):
    /// in the trailing trivia of a token other than the type's last token, or in the leading trivia of a token other than its
    /// first token. The trivia in front of the type and behind it is not looked at
    /// </summary>
    /// <param name="type">The type or the name, or <see langword="null"/> when the owner has none</param>
    /// <returns>The first such trivia, or <see langword="null"/></returns>
    private static SyntaxTrivia? FindTriviaBetweenTokensOfType(TypeSyntax type)
    {
        if (type == null)
        {
            return null;
        }

        var firstToken = type.GetFirstToken();
        var lastToken = type.GetLastToken();

        if (firstToken == lastToken)
        {
            return null;
        }

        foreach (var token in type.DescendantTokens())
        {
            var trivia = (token == firstToken ? null : FindFirstUnsupportedOperatorTrivia(token.LeadingTrivia))
                             ?? (token == lastToken ? null : FindFirstUnsupportedOperatorTrivia(token.TrailingTrivia));

            if (trivia != null)
            {
                return trivia;
            }
        }

        return null;
    }

    #endregion // Methods
}