using System.Collections.Generic;
using System.Collections.Immutable;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Core;
using Reihitsu.Formatter;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Clarity;

/// <summary>
/// Code fix provider for <see cref="RH3005UseReadableConditionsAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH3005UseReadableConditionsCodeFixProvider))]
public class RH3005UseReadableConditionsCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Methods

    /// <summary>
    /// Get the kind of the mirrored comparison together with the kind of its operator token
    /// </summary>
    /// <param name="kind">Binary expression kind</param>
    /// <returns>Kind of the mirrored comparison and of its operator token</returns>
    private static (SyntaxKind ExpressionKind, SyntaxKind OperatorTokenKind) GetMirroredKinds(SyntaxKind kind)
    {
        return kind switch
               {
                   SyntaxKind.LessThanExpression => (SyntaxKind.GreaterThanExpression, SyntaxKind.GreaterThanToken),
                   SyntaxKind.GreaterThanExpression => (SyntaxKind.LessThanExpression, SyntaxKind.LessThanToken),
                   SyntaxKind.LessThanOrEqualExpression => (SyntaxKind.GreaterThanOrEqualExpression, SyntaxKind.GreaterThanEqualsToken),
                   SyntaxKind.GreaterThanOrEqualExpression => (SyntaxKind.LessThanOrEqualExpression, SyntaxKind.LessThanEqualsToken),
                   SyntaxKind.EqualsExpression => (SyntaxKind.EqualsExpression, SyntaxKind.EqualsEqualsToken),
                   SyntaxKind.NotEqualsExpression => (SyntaxKind.NotEqualsExpression, SyntaxKind.ExclamationEqualsToken),
                   _ => (SyntaxKind.None, SyntaxKind.None)
               };
    }

    /// <summary>
    /// Build the comparison expression with the operands swapped that the fix would produce. It is built as nodes, with
    /// each operand kept as one operand, so a swap whose text the parser would group differently is recognizable
    /// </summary>
    /// <param name="binaryExpression">Binary expression</param>
    /// <returns>The swapped comparison expression</returns>
    private static ExpressionSyntax BuildSwappedExpression(BinaryExpressionSyntax binaryExpression)
    {
        return BuildSwappedExpression(binaryExpression, binaryExpression.Right, binaryExpression.Left);
    }

    /// <summary>
    /// Build the comparison expression with the operands swapped from the code of its two operands: the operand that stood
    /// on the right first, then the mirrored operator with one space on each side, then the operand that stood on the left
    /// </summary>
    /// <param name="binaryExpression">Binary expression</param>
    /// <param name="rightOperand">The code of the operand that stood on the right</param>
    /// <param name="leftOperand">The code of the operand that stood on the left</param>
    /// <returns>The swapped comparison expression</returns>
    private static ExpressionSyntax BuildSwappedExpression(BinaryExpressionSyntax binaryExpression,
                                                           ExpressionSyntax rightOperand,
                                                           ExpressionSyntax leftOperand)
    {
        var (expressionKind, operatorTokenKind) = GetMirroredKinds(binaryExpression.Kind());

        return SyntaxFactory.BinaryExpression(expressionKind,
                                              rightOperand.WithoutTrivia().WithTrailingTrivia(SyntaxFactory.Space),
                                              SyntaxFactory.Token(operatorTokenKind).WithTrailingTrivia(SyntaxFactory.Space),
                                              leftOperand.WithoutTrivia());
    }

    /// <summary>
    /// Writes the code of an operand as it stands once its first token has moved by a number of columns: its first line as
    /// written, and its later lines moved with it as moved code moves (SHARED-FIX-007, <i>Moved code</i>), so that the
    /// operand's lines stand to each other as they are written, which the formatter's layout-only mode reads to move the
    /// operand as one piece (FMT-PIPE-035). A later line inside a string or a comment that spans lines keeps its column, and a
    /// line of a raw string literal moves with its opening quotes. The operand cannot keep its lines when a later line that
    /// moves with it would start left of the indentation of the line on which the comparison starts (RH3005-010): a line that
    /// keeps its column, an empty line, and a blank line of code, which is written empty, do not count, while a content line
    /// of a raw string literal that holds only whitespace starts where its whitespace ends after the move
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="operand">The operand</param>
    /// <param name="shift">Number of columns the operand's first token moves; negative to the left</param>
    /// <param name="indentation">Indentation of the line on which the comparison starts</param>
    /// <param name="movedOperand">The operand with its later lines moved; <see langword="null"/> when it cannot keep its lines</param>
    /// <returns><see langword="true"/> if the operand keeps its lines</returns>
    private static bool TryMoveOperand(SyntaxNode root,
                                       SourceText text,
                                       ExpressionSyntax operand,
                                       int shift,
                                       int indentation,
                                       out ExpressionSyntax movedOperand)
    {
        movedOperand = null;

        var firstLine = text.Lines.GetLineFromPosition(operand.SpanStart);

        if (operand.Span.End <= firstLine.End)
        {
            movedOperand = operand;

            return true;
        }

        for (var lineNumber = firstLine.LineNumber + 1;
             lineNumber < text.Lines.Count && text.Lines[lineNumber].Start < operand.Span.End;
             lineNumber++)
        {
            var line = text.Lines[lineNumber];

            if (SyntaxIndentationUtilities.MovesWithWrappedCode(root, text, line, operand.Span.End) != true)
            {
                continue;
            }

            var lineText = text.ToString(TextSpan.FromBounds(line.Start, System.Math.Min(line.End, operand.Span.End)));
            var whitespaceLength = FormattingTextAnalysisUtilities.GetLeadingWhitespace(lineText).Length;

            // An empty line and a blank line of code, which starts in trivia, are written empty, so they start nowhere
            if (whitespaceLength == lineText.Length
                && (lineText.Length == 0
                    || root.FindToken(line.Start).Span.Contains(line.Start) == false))
            {
                continue;
            }

            if (whitespaceLength + shift < indentation)
            {
                return false;
            }
        }

        if (SyntaxIndentationUtilities.TryShiftWrappedLines(root,
                                                            text,
                                                            TextSpan.FromBounds(firstLine.EndIncludingLineBreak, operand.Span.End),
                                                            shift,
                                                            out var laterLines) == false)
        {
            return false;
        }

        var operandText = text.ToString(TextSpan.FromBounds(operand.SpanStart, firstLine.EndIncludingLineBreak)) + laterLines;

        movedOperand = SyntaxFactory.ParseExpression(operandText, options: operand.SyntaxTree.Options);

        return true;
    }

    /// <summary>
    /// Writes the code of both operands of the comparison as they stand once the operands are swapped (RH3005-009): the right
    /// operand's first token moves to where the comparison starts, and the left operand's first token behind the mirrored
    /// operator, written with one space on each side, on the line on which the right operand ends. Each operand's later lines
    /// move with its first token (<see cref="TryMoveOperand"/>). The fix is offered only where at most one operand spans
    /// lines (RH3005-011), so a left operand that spans lines stands behind a right operand on one line, and the column of
    /// its first token follows from the right operand's length; behind a right operand that spans lines, the left operand
    /// is on one line and keeps its code as written
    /// </summary>
    /// <param name="root">Root of the document</param>
    /// <param name="text">Text of the document</param>
    /// <param name="binaryExpression">The comparison</param>
    /// <param name="rightOperand">The code of the operand that stood on the right, moved</param>
    /// <param name="leftOperand">The code of the operand that stood on the left, moved</param>
    /// <returns><see langword="true"/> if both operands keep their lines; <see langword="false"/> if one cannot, which withholds the fix (RH3005-010)</returns>
    private static bool TryMoveOperands(SyntaxNode root,
                                        SourceText text,
                                        BinaryExpressionSyntax binaryExpression,
                                        out ExpressionSyntax rightOperand,
                                        out ExpressionSyntax leftOperand)
    {
        leftOperand = null;

        var comparisonLine = text.Lines.GetLineFromPosition(binaryExpression.SpanStart);
        var indentation = FormattingTextAnalysisUtilities.GetLeadingWhitespace(comparisonLine.ToString()).Length;
        var comparisonColumn = binaryExpression.SpanStart - comparisonLine.Start;

        if (TryMoveOperand(root,
                           text,
                           binaryExpression.Right,
                           comparisonColumn - text.Lines.GetLinePosition(binaryExpression.Right.SpanStart).Character,
                           indentation,
                           out rightOperand) == false)
        {
            return false;
        }

        if (SyntaxNodeUtilities.IsSingleLine(binaryExpression.Right) == false)
        {
            leftOperand = binaryExpression.Left;

            return true;
        }

        var operatorText = SyntaxFacts.GetText(GetMirroredKinds(binaryExpression.Kind()).OperatorTokenKind);
        var leftColumn = comparisonColumn + binaryExpression.Right.Span.Length + operatorText.Length + 2;

        return TryMoveOperand(root,
                              text,
                              binaryExpression.Left,
                              leftColumn - text.Lines.GetLinePosition(binaryExpression.Left.SpanStart).Character,
                              indentation,
                              out leftOperand);
    }

    /// <summary>
    /// Determine whether swapping the operands preserves the semantics of the comparison. Only built-in comparison
    /// operators are offered, because they are guaranteed to have a commutative mirrored operator. User-defined
    /// operators are excluded: the swapped expression may fail to compile, bind to a different operator, or bind to a
    /// non-commutative operator that silently changes behavior
    /// </summary>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="binaryExpression">Binary expression</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the swap is semantics-preserving</returns>
    private static bool IsSwapSemanticsPreserving(SemanticModel semanticModel,
                                                  BinaryExpressionSyntax binaryExpression,
                                                  CancellationToken cancellationToken)
    {
        // Dynamic operands rebind at runtime, so a matching mirrored operator is not guaranteed to exist
        if (IsDynamic(semanticModel, binaryExpression.Left, cancellationToken)
            || IsDynamic(semanticModel, binaryExpression.Right, cancellationToken))
        {
            return false;
        }

        // Both the original comparison and the swapped comparison must resolve to a built-in operator
        return IsBuiltInComparison(semanticModel.GetSymbolInfo(binaryExpression, cancellationToken))
               && IsBuiltInComparison(semanticModel.GetSpeculativeSymbolInfo(binaryExpression.SpanStart,
                                                                             BuildSwappedExpression(binaryExpression),
                                                                             SpeculativeBindingOption.BindAsExpression));
    }

    /// <summary>
    /// Determine whether the symbol info represents a successfully bound built-in comparison operator
    /// </summary>
    /// <param name="symbolInfo">Symbol info</param>
    /// <returns><see langword="true"/> if the symbol info represents a built-in comparison operator</returns>
    private static bool IsBuiltInComparison(SymbolInfo symbolInfo)
    {
        if (symbolInfo.Symbol is IMethodSymbol method)
        {
            return method.MethodKind == MethodKind.BuiltinOperator;
        }

        // Some Roslyn versions surface a successfully bound built-in operator as a null symbol; distinguish that from
        // a binding failure by the absence of candidate symbols and a resolved candidate reason
        return symbolInfo.CandidateReason == CandidateReason.None
               && symbolInfo.CandidateSymbols.IsEmpty;
    }

    /// <summary>
    /// Determine whether the expression is of the dynamic type
    /// </summary>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="expression">Expression</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the expression is dynamic</returns>
    private static bool IsDynamic(SemanticModel semanticModel, ExpressionSyntax expression, CancellationToken cancellationToken)
    {
        return semanticModel.GetTypeInfo(expression, cancellationToken).Type?.TypeKind == TypeKind.Dynamic;
    }

    /// <summary>
    /// Gets the parts of the comparison the fix lays out, its two operands (RH3005-009, SHARED-FIX-013)
    /// </summary>
    /// <param name="binaryExpression">The comparison</param>
    /// <returns>The spans of the parts</returns>
    private static IEnumerable<TextSpan> GetParts(SyntaxNode binaryExpression)
    {
        var comparison = (BinaryExpressionSyntax)binaryExpression;

        return [comparison.Left.Span, comparison.Right.Span];
    }

    /// <summary>
    /// Applying the code fix. The comparison is replaced by the swapped comparison, in which each operand's later lines have
    /// moved with its first token (<see cref="TryMoveOperands"/>), and the swapped comparison is laid out in its document
    /// around its operands, so each operand keeps its own code and its later lines stand where the formatter lays them out
    /// (RH3005-009). The fix is registered only for a comparison whose operands both keep their lines (RH3005-010) and
    /// of which at most one operand spans lines (RH3005-011)
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="binaryExpression">Binary expression</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated <see cref="Document"/> with the code fix applied</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          BinaryExpressionSyntax binaryExpression,
                                                          CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        if (TryMoveOperands(root, text, binaryExpression, out var rightOperand, out var leftOperand) == false)
        {
            return document;
        }

        var annotation = new SyntaxAnnotation();
        var replacementExpression = BuildSwappedExpression(binaryExpression, rightOperand, leftOperand).WithTriviaFrom(binaryExpression)
                                                                                                       .WithAdditionalAnnotations(annotation);
        var updatedDocument = document.WithSyntaxRoot(root.ReplaceNode(binaryExpression, replacementExpression));
        var updatedRoot = await updatedDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (updatedRoot?.GetAnnotatedNodes(annotation).FirstOrDefault() is not BinaryExpressionSyntax swappedExpression)
        {
            return updatedDocument;
        }

        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(updatedDocument,
                                                                           swappedExpression,
                                                                           GetParts,
                                                                           keepsLinesAboveParts: true,
                                                                           cancellationToken)
                                                   .ConfigureAwait(false);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH3005UseReadableConditionsAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    /// <remarks>
    /// The fixes of a document are applied in document order, each decided on the code the fixes in front of it
    /// produced, so that two fixes that are safe alone cannot together write the code the guard withholds
    /// (SHARED-FIX-002)
    /// </remarks>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return DocumentOrderFixAllProvider.Create(new RH3005UseReadableConditionsAnalyzer());
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool FormatsThroughFormatter => true;

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var semanticModel = await context.Document.GetSemanticModelAsync(context.CancellationToken).ConfigureAwait(false);
        var text = await context.Document.GetTextAsync(context.CancellationToken).ConfigureAwait(false);

        if (root != null
            && semanticModel != null)
        {
            foreach (var diagnostic in context.Diagnostics)
            {
                var binaryExpression = root.FindToken(diagnostic.Location.SourceSpan.Start)
                                           .Parent
                                           ?.AncestorsAndSelf()
                                           .OfType<BinaryExpressionSyntax>()
                                           .FirstOrDefault();

                if (binaryExpression == null)
                {
                    continue;
                }

                var swappedExpression = BuildSwappedExpression(binaryExpression).WithTriviaFrom(binaryExpression);

                // The swapped comparison must also parse as it is built: an operand that is itself a comparison can
                // group differently on the other side, and a mirrored < or > can read as part of a type argument list.
                // The formatter lays the swapped comparison out around its operands, which keep the lines above them, so an
                // operand that spans lines with a tab in front of one of its lines, or a moving line above an operand with a
                // tab in front of it, withholds the fix (SHARED-FIX-013, FMT-PIPE-037), and so does a swapped comparison the
                // formatter refuses (SHARED-FIX-010), and so does an operand that cannot keep its lines (RH3005-010). The lines
                // above the comparison are its own leading trivia and stay as written, so a tab there withholds nothing (RH3005-009).
                // Where both operands span lines, the left operand's later lines would follow where the formatter ends
                // the right operand, which the fix cannot read before it formats, so that withholds the fix too (RH3005-011)
                if (SyntaxNodeUtilities.InteriorContainsCommentOrDirective(binaryExpression) == false
                    && (SyntaxNodeUtilities.IsSingleLine(binaryExpression.Left) || SyntaxNodeUtilities.IsSingleLine(binaryExpression.Right))
                    && ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart(root,
                                                                                    text,
                                                                                    binaryExpression,
                                                                                    GetParts,
                                                                                    keepsLinesAboveParts: true) == false
                    && TryMoveOperands(root, text, binaryExpression, out _, out _)
                    && ReihitsuFormatter.FindUnsupportedSyntax(swappedExpression) == null
                    && IsSwapSemanticsPreserving(semanticModel, binaryExpression, context.CancellationToken)
                    && RewriteParseUtilities.ParsesAsWritten(root, root.ReplaceNode(binaryExpression, swappedExpression), context.CancellationToken))
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH3005Title,
                                                              token => ApplyCodeFixAsync(context.Document, binaryExpression, token),
                                                              nameof(RH3005UseReadableConditionsCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}