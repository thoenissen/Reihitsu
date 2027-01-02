using System.Composition;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.Rules.Spacing;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Spacing;

/// <summary>
/// Code fix provider for <see cref="RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyCodeFixProvider))]
public class RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyCodeFixProvider : CommentSafeSpanReplacementCodeFixProviderBase
{
    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyCodeFixProvider()
        : base(RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, CodeFixResources.RH6028Title)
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
        return TryGetAdjacentGapSpacing(root.FindToken(diagnosticSpan.Start), sourceText, out guardSpan, out replacementSpan, out replacementText);
    }

    #endregion // CommentSafeSpanReplacementCodeFixProviderBase
}