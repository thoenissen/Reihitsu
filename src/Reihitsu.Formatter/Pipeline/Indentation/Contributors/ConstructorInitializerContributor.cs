using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Indentation.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Contributors;

/// <summary>
/// Indents constructor initializers (<c>: base()</c> / <c>: this()</c>)
/// +1 level from the constructor declaration
/// </summary>
internal sealed class ConstructorInitializerContributor : ILayoutContributor
{
    #region ILayoutContributor

    /// <inheritdoc/>
    public void Contribute(SyntaxNode node, LayoutModel model, FormattingContext context)
    {
        if (node is not ConstructorInitializerSyntax initializer)
        {
            return;
        }

        if (initializer.Parent is not ConstructorDeclarationSyntax constructor)
        {
            return;
        }

        var constructorFirstToken = constructor.GetFirstToken();
        var constructorLine = LayoutComputer.GetLine(constructorFirstToken);

        if (model.TryGetPlacedColumn(constructorLine, out var constructorColumn) == false)
        {
            return;
        }

        var colonColumn = constructorColumn + FormattingContext.IndentSize;

        LayoutComputer.SetIfFirstOnLine(initializer.ColonToken, colonColumn, "ConstructorInitializer", model, constructorFirstToken);
    }

    #endregion // ILayoutContributor
}