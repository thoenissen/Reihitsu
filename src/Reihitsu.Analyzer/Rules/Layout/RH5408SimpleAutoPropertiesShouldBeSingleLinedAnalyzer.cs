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
    /// Determines whether the given property is a simple auto-property whose code around its initializer's value can be put on
    /// one line: an accessor list the formatter joins, and no comment or directive that blocks the join in front of it, in
    /// front of the initializer's value, or in front of the semicolon. The head and the inside of the value do not count, so
    /// a comment there does not silence the rule; the code fix asks the formatter whether it accepts the property. An
    /// attribute on an accessor makes the property no longer simple: RH5530 and RH5531 own the accessor's attribute layout
    /// instead, and forcing the declaration onto one line would fight whichever layout those rules already produce for it.
    /// This is the one statement of the rule's eligibility; the code fix asks it again for the diagnostic it fixes
    /// </summary>
    /// <param name="propertyDeclaration">The property declaration to inspect</param>
    /// <returns><see langword="true"/> if the declaration around the initializer's value can be put on one line; otherwise, <see langword="false"/></returns>
    internal static bool IsEligibleSimpleAutoProperty(PropertyDeclarationSyntax propertyDeclaration)
    {
        return propertyDeclaration.AccessorList != null
               && SyntaxNodeUtilities.IsJoinedAccessorList(propertyDeclaration.AccessorList)
               && SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList(propertyDeclaration)
               && IsInitializerCollapsible(propertyDeclaration);
    }

    /// <summary>
    /// Gets the portion of the property declaration without its attribute lists
    /// </summary>
    /// <param name="propertyDeclaration">The property declaration to inspect</param>
    /// <returns>The relevant property span</returns>
    private static TextSpan GetRelevantPropertySpan(PropertyDeclarationSyntax propertyDeclaration)
    {
        var signatureStartToken = SyntaxNodeUtilities.GetSignatureStartToken(propertyDeclaration);

        return TextSpan.FromBounds(signatureStartToken.SpanStart, propertyDeclaration.Span.End);
    }

    /// <summary>
    /// Determines whether the property holds a line break outside its initializer's value (RH5408-001, RH5408-002)
    /// </summary>
    /// <param name="propertyDeclaration">The property declaration to inspect</param>
    /// <param name="relevantSpan">The property without its attribute lists</param>
    /// <returns><see langword="true"/> if the code in front of the value or behind it spans several lines; otherwise, <see langword="false"/></returns>
    private static bool IsWrappedAroundValue(PropertyDeclarationSyntax propertyDeclaration, TextSpan relevantSpan)
    {
        var valueSpan = propertyDeclaration.Initializer?.Value.Span ?? new TextSpan(relevantSpan.End, 0);

        return SyntaxNodeUtilities.IsSingleLineSpan(propertyDeclaration.SyntaxTree, TextSpan.FromBounds(relevantSpan.Start, valueSpan.Start)) == false
               || SyntaxNodeUtilities.IsSingleLineSpan(propertyDeclaration.SyntaxTree, TextSpan.FromBounds(valueSpan.End, relevantSpan.End)) == false;
    }

    /// <summary>
    /// Determines whether the optional initializer and semicolon can be joined safely. What stands inside the initializer's value
    /// does not count (RH5408-002, RH5408-003)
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

        return SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(initializer.EqualsToken, initializer.Value.GetFirstToken()) == false
               && (SyntaxNodeUtilities.IsSingleLineSpan(propertyDeclaration.SyntaxTree, initializerGapSpan)
                   || SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(accessorList.CloseBraceToken, initializer.EqualsToken) == false)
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

        if (IsWrappedAroundValue(propertyDeclaration, relevantSpan))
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