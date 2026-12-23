using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Rules.Layout;

/// <summary>
/// RH5408: Simple auto-properties should be single lined
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH5408";

    #endregion // Constants

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Layout)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Determines whether the given property is a simple auto-property that can be collapsed to a single line without
    /// losing readability: an auto-property accessor list with no comment or directive inside it, no accessor that carries an
    /// attribute list, a signature that joins onto the opening brace, and an initializer and semicolon that join too. An
    /// attribute on an accessor makes the property no longer simple: RH5530 and RH5531 own the accessor's attribute layout
    /// instead, and forcing the declaration onto one line would fight whichever layout those rules already produce for it.
    /// This is the one statement of the rule's eligibility; the code fix asks it again for the diagnostic it fixes
    /// </summary>
    /// <param name="propertyDeclaration">The property declaration to inspect</param>
    /// <returns><see langword="true"/> if the declaration can be collapsed to a single line; otherwise, <see langword="false"/></returns>
    internal static bool IsEligibleSimpleAutoProperty(PropertyDeclarationSyntax propertyDeclaration)
    {
        return propertyDeclaration.AccessorList != null
               && SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective(propertyDeclaration.AccessorList)
               && SyntaxNodeUtilities.HasAttributedAccessor(propertyDeclaration.AccessorList) == false
               && SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(propertyDeclaration)
               && IsInitializerCollapsible(propertyDeclaration);
    }

    /// <summary>
    /// Gets the portion of the property declaration that is expected to fit on a single line
    /// </summary>
    /// <param name="propertyDeclaration">The property declaration to inspect</param>
    /// <returns>The relevant property span</returns>
    private static TextSpan GetRelevantPropertySpan(PropertyDeclarationSyntax propertyDeclaration)
    {
        var signatureStartToken = SyntaxNodeUtilities.GetSignatureStartToken(propertyDeclaration);

        return TextSpan.FromBounds(signatureStartToken.SpanStart, propertyDeclaration.Span.End);
    }

    /// <summary>
    /// Determines whether the optional initializer and semicolon can be joined safely
    /// </summary>
    /// <param name="propertyDeclaration">The property declaration to inspect</param>
    /// <returns><see langword="true"/> when the initializer can be collapsed; otherwise, <see langword="false"/></returns>
    private static bool IsInitializerCollapsible(PropertyDeclarationSyntax propertyDeclaration)
    {
        var initializer = propertyDeclaration.Initializer;

        if (initializer == null)
        {
            return true;
        }

        var accessorList = propertyDeclaration.AccessorList;
        var initializerGapSpan = TextSpan.FromBounds(accessorList.CloseBraceToken.Span.End, initializer.EqualsToken.SpanStart);

        return SyntaxNodeUtilities.InteriorContainsCommentOrDirective(initializer) == false
               && (SyntaxNodeUtilities.IsSingleLineSpan(propertyDeclaration.SyntaxTree, initializerGapSpan)
                   || SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(accessorList.CloseBraceToken, initializer.EqualsToken) == false)
               && SyntaxNodeUtilities.IsSingleLineSpan(propertyDeclaration.SyntaxTree, initializer.Value.Span)
               && IsSemicolonGapCollapsible(propertyDeclaration);
    }

    /// <summary>
    /// Determines whether a line break before the terminating semicolon can be joined safely
    /// </summary>
    /// <param name="propertyDeclaration">The property declaration to inspect</param>
    /// <returns><see langword="true"/> when the semicolon gap can be collapsed; otherwise, <see langword="false"/></returns>
    private static bool IsSemicolonGapCollapsible(PropertyDeclarationSyntax propertyDeclaration)
    {
        var semicolon = propertyDeclaration.SemicolonToken;
        var tokenBeforeSemicolon = semicolon.GetPreviousToken();

        return semicolon.IsMissing
               || tokenBeforeSemicolon.IsKind(SyntaxKind.None)
               || SyntaxNodeUtilities.IsSingleLineSpan(propertyDeclaration.SyntaxTree,
                                                       TextSpan.FromBounds(tokenBeforeSemicolon.Span.End, semicolon.SpanStart))
               || SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(tokenBeforeSemicolon, semicolon) == false;
    }

    /// <summary>
    /// Analyzing all <see cref="SyntaxKind.PropertyDeclaration"/> occurrences
    /// </summary>
    /// <param name="context">Context</param>
    private void OnPropertyDeclaration(SyntaxNodeAnalysisContext context)
    {
        if (context.Node is not PropertyDeclarationSyntax propertyDeclaration)
        {
            return;
        }

        if (propertyDeclaration.AccessorList is null)
        {
            return;
        }

        if (propertyDeclaration.ExpressionBody is not null)
        {
            return;
        }

        if (IsEligibleSimpleAutoProperty(propertyDeclaration) == false)
        {
            return;
        }

        var relevantSpan = GetRelevantPropertySpan(propertyDeclaration);

        if (SyntaxNodeUtilities.IsSingleLineSpan(propertyDeclaration.SyntaxTree, relevantSpan) == false)
        {
            context.ReportDiagnostic(CreateDiagnostic(Location.Create(propertyDeclaration.SyntaxTree, relevantSpan)));
        }
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterSyntaxNodeAction(OnPropertyDeclaration, SyntaxKind.PropertyDeclaration);
    }

    #endregion // DiagnosticAnalyzer
}