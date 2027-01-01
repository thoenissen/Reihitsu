using System.Collections.Generic;
using System.Composition;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Layout;

/// <summary>
/// Code fix provider for <see cref="RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer"/>. Outside a chain, the
/// fix moves the reported parenthesis and lays out its argument list or attribute argument list through the shared formatter
/// (RH5124-004), and is withheld when a comment or a preprocessor directive stands between the arguments (RH5124-007)
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH5124OpeningParenthesisOfArgumentListMustNotStartLineCodeFixProvider))]
public class RH5124OpeningParenthesisOfArgumentListMustNotStartLineCodeFixProvider : AttachedPartLineBreakCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5124OpeningParenthesisOfArgumentListMustNotStartLineCodeFixProvider()
        : base(new RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer(),
               RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer.DiagnosticId,
               CodeFixResources.RH5124Title)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Moves an opening parenthesis onto the line of the token in front of it and leaves the last line break of the gap, with
    /// the indentation behind it, behind the parenthesis, so that the code behind the parenthesis keeps its line and its column
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="openingToken">The opening parenthesis, which starts its line</param>
    /// <param name="gap">The gap in front of the parenthesis</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    private static async Task<Document> SwapWithGapAsync(Document document,
                                                         SyntaxToken openingToken,
                                                         TextSpan gap,
                                                         CancellationToken cancellationToken)
    {
        var sourceText = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var lineAbove = sourceText.Lines[sourceText.Lines.IndexOf(openingToken.SpanStart) - 1];
        var lastLineBreak = sourceText.ToString(TextSpan.FromBounds(lineAbove.End, openingToken.SpanStart));

        // The space stands for the parenthesis, so the code behind it keeps its column
        return document.WithText(sourceText.WithChanges(new TextChange(TextSpan.FromBounds(gap.Start, openingToken.Span.End),
                                                                       $"{openingToken.Text}{lastLineBreak} ")));
    }

    #endregion // Methods

    #region AttachedPartLineBreakCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool MayJoinOutsideChain(SyntaxToken firstToken)
    {
        return ConstructPartsCodeFixUtilities.MayLayOutAroundArguments(firstToken.Parent);
    }

    /// <summary>
    /// Moves the opening parenthesis and delegates the layout of the list to the shared formatter, with its arguments as the
    /// parts that keep their own code (RH5124-004, SHARED-FIX-013). The formatter moves the later lines of an argument with its
    /// first token only when it moves that token itself, so the code on the parenthesis's line first keeps its line and column
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="firstToken">The reported parenthesis</param>
    /// <param name="gaps">The gap in front of the parenthesis</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated document</returns>
    protected override async Task<Document> JoinOutsideChainAsync(Document document,
                                                                  SyntaxToken firstToken,
                                                                  IReadOnlyList<TextSpan> gaps,
                                                                  CancellationToken cancellationToken)
    {
        var gap = gaps[0];
        var startsListOnItsLine = SyntaxTriviaUtilities.AreSeparatedByEndOfLine(firstToken,
                                                                                SyntaxTokenNavigationUtilities.GetNextToken(firstToken)) == false;
        var joinedDocument = startsListOnItsLine
                                 ? await SwapWithGapAsync(document, firstToken, gap, cancellationToken).ConfigureAwait(false)
                                 : await JoinAsync(document, gaps, cancellationToken).ConfigureAwait(false);
        var root = await joinedDocument.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        return await ConstructPartsCodeFixUtilities.FormatAroundPartsAsync(joinedDocument,
                                                                           root.FindToken(gap.Start).Parent,
                                                                           ConstructPartsCodeFixUtilities.GetArgumentParts,
                                                                           keepsLinesAboveParts: true,
                                                                           cancellationToken)
                                                   .ConfigureAwait(false);
    }

    #endregion // AttachedPartLineBreakCodeFixProviderBase
}