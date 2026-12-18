using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Pipeline.Core.Rewriter;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.StructuralTransforms.Utilities;

namespace Reihitsu.Formatter.Pipeline.StructuralTransforms.Rewriter;

/// <summary>
/// Splits each attribute list that holds several attributes into one list per attribute, on every owner except an
/// accessor, whose list shape follows the layout the line-break phase gives its accessor list. A list with the merged-list
/// shape (<see cref="AttributeListShapeUtilities.UsesMergedListShape"/>) is never split: every list of a parameter, a type
/// parameter, or a lambda itself, and a <c>param:</c> or <c>typevar:</c> list on any owner
/// </summary>
internal sealed class AttributeListSplitTransform : KeptPartSkippingRewriter
{
    #region Fields

    /// <summary>
    /// Cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    public AttributeListSplitTransform(CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode Visit(SyntaxNode node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        var updated = base.Visit(node);

        // A part that keeps its code in the layout-only mode keeps its attribute lists as written (FMT-PIPE-035)
        if (updated == null
            || updated is AccessorDeclarationSyntax
            || KeptParts.IsKeptNode(updated))
        {
            return updated;
        }

        return AttributeListShapeUtilities.SplitAttributeLists(updated, AttributeListShapeUtilities.UsesMergedListShape);
    }

    #endregion // CSharpSyntaxVisitor
}