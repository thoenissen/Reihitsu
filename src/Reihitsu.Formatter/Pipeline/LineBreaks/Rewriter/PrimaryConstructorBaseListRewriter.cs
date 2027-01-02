using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Core;
using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;

/// <summary>
/// Places the base list behind the parameter list of a primary constructor: its colon starts its own line when the parameter
/// list spans several lines (FMT-BREAK-087), and joins the line of the closing parenthesis otherwise (FMT-BREAK-041). It is the
/// one owner of that gap, and it runs last in the phase, so it decides on the parameter list as the phase leaves it. The gap
/// holds no comment, directive, or disabled text, because the precheck refuses an input that holds one there (FMT-UNSUP-017)
/// </summary>
internal sealed class PrimaryConstructorBaseListRewriter : CSharpSyntaxRewriter
{
    #region Fields

    /// <summary>
    /// The formatting context
    /// </summary>
    private readonly FormattingContext _context;

    /// <summary>
    /// The cancellation token
    /// </summary>
    private readonly CancellationToken _cancellationToken;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    public PrimaryConstructorBaseListRewriter(FormattingContext context, CancellationToken cancellationToken)
    {
        _context = context;
        _cancellationToken = cancellationToken;
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether a type has a base list behind the parameter list of a primary constructor. A union's case types are
    /// no such parameter list
    /// </summary>
    /// <param name="node">The node</param>
    /// <returns><see langword="true"/> if this rewriter places the type's base list</returns>
    public static bool PlacesBaseListOf(SyntaxNode node)
    {
        return node is TypeDeclarationSyntax { ParameterList: not null, BaseList: not null }
                    and (ClassDeclarationSyntax or StructDeclarationSyntax or RecordDeclarationSyntax);
    }

    /// <summary>
    /// Places the base list of a type
    /// </summary>
    /// <param name="node">The type as it entered the visit</param>
    /// <param name="visited">The type after its members were visited</param>
    /// <returns>The type with its base list placed</returns>
    private SyntaxNode PlaceBaseList(TypeDeclarationSyntax node, SyntaxNode visited)
    {
        if (PlacesBaseListOf(node) == false)
        {
            return visited;
        }

        var type = (TypeDeclarationSyntax)visited;
        var closeParenToken = type.ParameterList.CloseParenToken;
        var colonToken = type.BaseList.ColonToken;
        var startsLine = SyntaxTriviaUtilities.AreSeparatedByEndOfLine(closeParenToken, colonToken);

        if (LineBreakDetection.IsMultiLine(node.ParameterList) == startsLine)
        {
            return visited;
        }

        return startsLine
                   ? LineBreakTriviaUtilities.JoinGaps(type, [(closeParenToken, colonToken)])
                   : type.ReplaceToken(closeParenToken,
                                       closeParenToken.WithTrailingTrivia(LineBreakTriviaUtilities.AppendEndOfLine(closeParenToken.TrailingTrivia,
                                                                                                                   _context.EndOfLine)));
    }

    #endregion // Methods

    #region CSharpSyntaxVisitor

    /// <inheritdoc/>
    public override SyntaxNode VisitClassDeclaration(ClassDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        return PlaceBaseList(node, base.VisitClassDeclaration(node));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitStructDeclaration(StructDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        return PlaceBaseList(node, base.VisitStructDeclaration(node));
    }

    /// <inheritdoc/>
    public override SyntaxNode VisitRecordDeclaration(RecordDeclarationSyntax node)
    {
        _cancellationToken.ThrowIfCancellationRequested();

        return PlaceBaseList(node, base.VisitRecordDeclaration(node));
    }

    #endregion // CSharpSyntaxVisitor
}