using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

using Reihitsu.Formatter.Data;
using Reihitsu.Formatter.Pipeline.Indentation.Utilities;

namespace Reihitsu.Formatter.Pipeline.Indentation.Contributors;

/// <summary>
/// Aligns the elements of a wrapped parenthesized or bracketed list - arguments, parameters, attribute arguments, tuple
/// elements, tuple type elements, unmanaged calling conventions, and the attributes of an attribute list - when the
/// list spans multiple lines: element starts, the closer, and every separator that starts a line go to the list's
/// element column, and a line that starts inside an element at a token other than the element's first token is aligned
/// with that first token
/// </summary>
internal sealed class ArgumentAlignmentContributor : ILayoutContributor
{
    #region Methods

    /// <summary>
    /// Aligns a wrapped list to the column after the open token - its element starts, its closing token, and every
    /// separator that starts a line - then aligns every line that starts inside an element at a token other than the
    /// element's first token with that first token. An empty list whose closing token starts a line, such as one that
    /// holds only a comment, has its closing token aligned the same way (FMT-INDENT-012)
    /// </summary>
    /// <typeparam name="T">The syntax node type of the list items</typeparam>
    /// <param name="openToken">The opening token (parenthesis or bracket)</param>
    /// <param name="closeToken">The closing token</param>
    /// <param name="items">The items in the list</param>
    /// <param name="model">The layout model to write to</param>
    /// <remarks>
    /// Separators are aligned before the element continuations, so an element whose first token follows a leading
    /// separator reads the separator's final column in the same sweep
    /// </remarks>
    private static void AlignToOpenToken<T>(SyntaxToken openToken, SyntaxToken closeToken, SeparatedSyntaxList<T> items, LayoutModel model)
        where T : SyntaxNode
    {
        var firstLine = LayoutComputer.GetLine(openToken);
        var lastLine = LayoutComputer.GetLine(closeToken);

        if (firstLine == lastLine)
        {
            return;
        }

        var alignColumn = LayoutComputer.GetAdjustedColumn(openToken, model) + 1;
        var anchor = GetElementColumnAnchor(openToken, items);

        foreach (var item in items)
        {
            var firstToken = item.GetFirstToken();

            LayoutComputer.SetIfFirstOnLine(firstToken, alignColumn, "ArgumentAlignment", model, anchor);
        }

        LayoutComputer.SetIfFirstOnLine(closeToken, alignColumn, "ArgumentAlignment", model, anchor);

        ListElementAligner.AlignSeparators(items, alignColumn, "ArgumentAlignment", model, anchor);
        ListElementAligner.AlignContinuations(items, model);
    }

    /// <summary>
    /// Aligns a multi-line dictionary indexer key as a block: the key body and every separator that starts a line are
    /// indented one level deeper than the opening bracket, the closing bracket is aligned with the opening bracket, and a
    /// line that starts inside an argument at a token other than its first token is aligned with that first token
    /// </summary>
    /// <param name="openBracket">The opening bracket token</param>
    /// <param name="closeBracket">The closing bracket token</param>
    /// <param name="arguments">The bracketed arguments representing the indexer key</param>
    /// <param name="model">The layout model to write to</param>
    private static void AlignDictionaryKey(SyntaxToken openBracket,
                                           SyntaxToken closeBracket,
                                           SeparatedSyntaxList<ArgumentSyntax> arguments,
                                           LayoutModel model)
    {
        if (arguments.Count == 0)
        {
            return;
        }

        var firstLine = LayoutComputer.GetLine(openBracket);
        var lastLine = LayoutComputer.GetLine(closeBracket);

        if (firstLine == lastLine)
        {
            return;
        }

        var openColumn = LayoutComputer.GetAdjustedColumn(openBracket, model);
        var bodyColumn = openColumn + FormattingContext.IndentSize;

        foreach (var argument in arguments)
        {
            var firstToken = argument.GetFirstToken();

            LayoutComputer.SetIfFirstOnLine(firstToken, bodyColumn, "DictionaryIndexerKey", model, openBracket);
        }

        LayoutComputer.SetIfFirstOnLine(closeBracket, openColumn, "DictionaryIndexerKey", model, openBracket);

        ListElementAligner.AlignSeparators(arguments, bodyColumn, "DictionaryIndexerKey", model, openBracket);
        ListElementAligner.AlignContinuations(arguments, model);
    }

    /// <summary>
    /// Gets the token the element column of a wrapped list is laid out from (FMT-INDENT-030): the first element's first
    /// token when it stands directly behind the opening token on its line, so the element column is that element's column
    /// and the other elements align with it (FMT-INDENT-012); otherwise the opening token, whose column the element column
    /// is measured from
    /// </summary>
    /// <typeparam name="T">The syntax node type of the list items</typeparam>
    /// <param name="openToken">The opening token (parenthesis or bracket)</param>
    /// <param name="items">The items in the list</param>
    /// <returns>The anchor of the list's element column</returns>
    private static SyntaxToken GetElementColumnAnchor<T>(SyntaxToken openToken, SeparatedSyntaxList<T> items)
        where T : SyntaxNode
    {
        if (items.Count > 0
            && items[0].GetFirstToken() is { RawKind: not 0 } firstToken
            && firstToken.GetPreviousToken() == openToken
            && LayoutComputer.IsFirstOnLine(firstToken) == false)
        {
            return firstToken;
        }

        return openToken;
    }

    /// <summary>
    /// Aligns the elements of a list between brackets: the key of a dictionary initializer, the arguments and the parameters of
    /// an indexer, the calling conventions of a function pointer, and the attributes of an attribute list
    /// </summary>
    /// <param name="node">The node; one that is no such list is left alone</param>
    /// <param name="model">The layout model</param>
    private static void AlignBracketedList(SyntaxNode node, LayoutModel model)
    {
        switch (node)
        {
            case BracketedArgumentListSyntax { Parent: ImplicitElementAccessSyntax } dictionaryKey:
                {
                    AlignDictionaryKey(dictionaryKey.OpenBracketToken, dictionaryKey.CloseBracketToken, dictionaryKey.Arguments, model);
                }
                break;

            case BracketedArgumentListSyntax bracketedArgumentList:
                {
                    AlignToOpenToken(bracketedArgumentList.OpenBracketToken,
                                     bracketedArgumentList.CloseBracketToken,
                                     bracketedArgumentList.Arguments,
                                     model);
                }
                break;

            case BracketedParameterListSyntax bracketedParameterList:
                {
                    AlignToOpenToken(bracketedParameterList.OpenBracketToken,
                                     bracketedParameterList.CloseBracketToken,
                                     bracketedParameterList.Parameters,
                                     model);
                }
                break;

            case FunctionPointerUnmanagedCallingConventionListSyntax callingConventionList:
                {
                    AlignToOpenToken(callingConventionList.OpenBracketToken,
                                     callingConventionList.CloseBracketToken,
                                     callingConventionList.CallingConventions,
                                     model);
                }
                break;

            case AttributeListSyntax attributeList:
                {
                    ListElementAligner.AlignToFirstElement(attributeList.Attributes, attributeList.CloseBracketToken, "AttributeList", model);
                    ListElementAligner.AlignContinuations(attributeList.Attributes, model);
                }
                break;
        }
    }

    #endregion // Methods

    #region ILayoutContributor

    /// <inheritdoc/>
    public void Contribute(SyntaxNode node, LayoutModel model, FormattingContext context)
    {
        switch (node)
        {
            case ArgumentListSyntax argumentList:
                {
                    AlignToOpenToken(argumentList.OpenParenToken, argumentList.CloseParenToken, argumentList.Arguments, model);
                }
                break;

            case ParameterListSyntax parameterList:
                {
                    AlignToOpenToken(parameterList.OpenParenToken, parameterList.CloseParenToken, parameterList.Parameters, model);
                }
                break;

            case AttributeArgumentListSyntax attributeArgumentList:
                {
                    AlignToOpenToken(attributeArgumentList.OpenParenToken,
                                     attributeArgumentList.CloseParenToken,
                                     attributeArgumentList.Arguments,
                                     model);
                }
                break;

            case TupleExpressionSyntax tuple:
                {
                    AlignToOpenToken(tuple.OpenParenToken, tuple.CloseParenToken, tuple.Arguments, model);
                }
                break;

            case TupleTypeSyntax tupleType:
                {
                    AlignToOpenToken(tupleType.OpenParenToken, tupleType.CloseParenToken, tupleType.Elements, model);
                }
                break;

            default:
                {
                    AlignBracketedList(node, model);
                }
                break;
        }
    }

    #endregion // ILayoutContributor
}