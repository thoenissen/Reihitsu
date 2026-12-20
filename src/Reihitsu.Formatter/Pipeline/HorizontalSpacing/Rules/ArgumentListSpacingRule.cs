using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Formatter.Pipeline.HorizontalSpacing.Rules;

/// <summary>
/// Removes the whitespace between the <c>(</c> of an argument list and the token in front of it — the argument list of an
/// invocation, of an object creation, of a constructor initializer, or of a primary-constructor base type — and between the
/// <c>[</c> of an element access's bracketed argument list and the token in front of it (FMT-SPACE-034). The token in front
/// is the last token of the invoked expression, the created type, the accessed expression, or the <c>this</c> or
/// <c>base</c> of a constructor initializer, whichever token that is. An attribute's argument list is not decided by this
/// rule
/// </summary>
internal sealed class ArgumentListSpacingRule : ISpacingRule
{
    #region ISpacingRule

    /// <inheritdoc/>
    public int? DesiredSpacesAfter(SyntaxToken left, SyntaxToken right)
    {
        if (right.IsKind(SyntaxKind.OpenParenToken)
            && right.Parent is ArgumentListSyntax { Parent: InvocationExpressionSyntax or BaseObjectCreationExpressionSyntax or ConstructorInitializerSyntax or PrimaryConstructorBaseTypeSyntax })
        {
            return 0;
        }

        if (right.IsKind(SyntaxKind.OpenBracketToken)
            && right.Parent is BracketedArgumentListSyntax { Parent: ElementAccessExpressionSyntax })
        {
            return 0;
        }

        return null;
    }

    #endregion // ISpacingRule
}