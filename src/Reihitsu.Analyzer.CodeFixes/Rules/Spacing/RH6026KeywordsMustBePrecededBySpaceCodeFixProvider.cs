using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Spacing;

/// <summary>
/// Code fix provider for <see cref="RH6026KeywordsMustBePrecededBySpaceAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH6026KeywordsMustBePrecededBySpaceCodeFixProvider))]
public class RH6026KeywordsMustBePrecededBySpaceCodeFixProvider : CommentSafeSpanReplacementCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6026KeywordsMustBePrecededBySpaceCodeFixProvider()
        : base(RH6026KeywordsMustBePrecededBySpaceAnalyzer.DiagnosticId, CodeFixResources.RH6026Title)
    {
    }

    #endregion // Constructor

    #region CommentSafeSpanReplacementCodeFixProviderBase

    /// <inheritdoc/>
    protected override bool TryGetReplacement(SyntaxNode root,
                                              SourceText sourceText,
                                              TextSpan diagnosticSpan,
                                              out TextSpan guardSpan,
                                              out TextSpan replacementSpan,
                                              out string replacementText)
    {
        // The analyzer reports the keyword only for a gap of nothing but whitespace, an empty one included, so the run in front
        // of it is the whole gap
        guardSpan = replacementSpan = AdjacentTokenSpacingUtilities.GetWhitespaceRunInFront(root.FindToken(diagnosticSpan.Start), sourceText);
        replacementText = " ";

        return true;
    }

    #endregion // CommentSafeSpanReplacementCodeFixProviderBase
}