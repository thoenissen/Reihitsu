using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Core.Utilities;
using Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;
using Reihitsu.Formatter.Pipeline.LineBreaks.Utilities;

namespace Reihitsu.Formatter.Pipeline.LineBreaks;

/// <summary>
/// Line breaks — determines where line breaks are placed.
/// Handles Allman brace placement, one member per line in member declaration lists and in enum member lists, extern alias directives, using directives, and file attribute lists each starting on their own line, argument wrapping, joining of an argument list, an element access, a conditional element access, and a null-forgiving operator onto the line in front of it, joining of the continuations behind a keyword, is, a modifier, a cast, an arm, a base list, a filter, a loop header, a lambda, and in front of with, joining of a declaration's type and its name and of the keywords of a delegate, an event, or an operator head, joining of a nullable type's ?, a pointer type's *, and a type argument list onto the token in front of them, joining of the line breaks inside a function-pointer type and between the brackets of an array type, joining of wraps inside list elements, chain link collapsing,
/// one clause per line of a query, with the into of a query continuation on the line of the clause in front of it,
/// the orderings of an orderby clause on one line or on one line each,
/// one arm per line of a switch expression, joining of the closing parenthesis of an argument list onto the line of its last argument,
/// the braces of a multi-line array initializer, operator position, ternary placement, constructor initializer placement,
/// the base list of a primary constructor on its own line behind a parameter list that spans several lines,
/// the header of a for statement on one line or one part per line, a tuple or a tuple type on one line or one element per line,
/// generic constraint placement, the layout of the arrow of every expression-bodied member, and accessor-list layout
/// (one accessor per line, or a single-line auto-accessor list).
/// Before C# 11, the phase leaves every interpolation of a non-verbatim interpolated string as written, because such an
/// interpolation cannot hold a line break there (CS8967)
/// </summary>
internal sealed class LineBreakPhase : IFormattingPhase
{
    #region Methods

    /// <summary>
    /// Creates the ordered line-break subphase rewriters
    /// </summary>
    /// <param name="context">The formatting context</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The ordered list of rewriters to execute</returns>
    private static IReadOnlyList<CSharpSyntaxRewriter> CreateRewriters(FormattingContext context,
                                                                       CancellationToken cancellationToken)
    {
        var gapNormalizer = new TokenGapNormalizer(context.EndOfLine);
        var bracePlacer = new BracePlacer(gapNormalizer, context.EndOfLine);
        var accessorListLayout = new AccessorListLayout(bracePlacer);

        return [
                   new JoinedConstructJoinRewriter(context, true, cancellationToken),
                   new JoinedConstructJoinRewriter(context, false, cancellationToken),
                   new QueryClauseLineBreakRewriter(context, cancellationToken),
                   new LineBreakBlockRewriter(gapNormalizer, bracePlacer, cancellationToken),
                   new TernaryLineBreakRewriter(context, true, cancellationToken),
                   new LineBreakInitializerRewriter(context, gapNormalizer, bracePlacer, cancellationToken),
                   new LineBreakContainedBlockRewriter(gapNormalizer, bracePlacer, cancellationToken),
                   new LineBreakAssignmentRewriter(cancellationToken),
                   new DeclarationSemicolonLineBreakRewriter(cancellationToken),
                   new AttachedPartLineStartRewriter(cancellationToken),
                   new ContinuationJoinRewriter(context, cancellationToken),
                   new ListElementInteriorJoinRewriter(context, cancellationToken),
                   new LineBreakListRewriter(context, cancellationToken),
                   new PropertyLayoutLineBreakRewriter(accessorListLayout, context.EndOfLine, cancellationToken),
                   new GenericConstraintLineBreakRewriter(context, cancellationToken),
                   new DeclarationBraceLineBreakRewriter(context, bracePlacer, accessorListLayout, cancellationToken),
                   new MemberLineStartRewriter(gapNormalizer, context.EndOfLine, cancellationToken),
                   new AttributeTargetFormattingRewriter(context, cancellationToken),
                   new BinaryOperatorLineBreakRewriter(context, cancellationToken),
                   new ChainLineBreakRewriter(context, cancellationToken),
                   new TernaryLineBreakRewriter(context, false, cancellationToken),
                   new SwitchCaseWhenLineBreakRewriter(context, cancellationToken),
                   new JoinedConstructLineBreakRewriter(context, true, cancellationToken),
                   new ArrayInitializerBraceLineBreakRewriter(context, gapNormalizer, bracePlacer, cancellationToken),
                   new AttributeTargetFormattingRewriter(context, accessorListLayout, cancellationToken),
                   new PrimaryConstructorBaseListRewriter(context, cancellationToken),
                   new JoinedConstructLineBreakRewriter(context, false, cancellationToken)
               ];
    }

    #endregion // Methods

    #region IFormattingPhase

    /// <inheritdoc/>
    public SyntaxNode Execute(SyntaxNode root,
                              FormattingContext context,
                              CancellationToken cancellationToken)
    {
        return SingleLineInterpolationUtilities.RunKeepingSingleLineInterpolations(root,
                                                                                   context.LanguageVersion,
                                                                                   CreateRewriters(context, cancellationToken),
                                                                                   cancellationToken,
                                                                                   context.KeptParts);
    }

    #endregion // IFormattingPhase
}