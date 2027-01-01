using System.Collections.Immutable;
using System.Composition;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.CodeFixes.Base;
using Reihitsu.Analyzer.CodeFixes.Core;
using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.CodeFixes.Rules.Design;

/// <summary>
/// Code fix provider for <see cref="RH2005FieldsMustBePrivateAnalyzer"/>
/// </summary>
[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(RH2005FieldsMustBePrivateCodeFixProvider))]
public class RH2005FieldsMustBePrivateCodeFixProvider : ReihitsuCodeFixProviderBase
{
    #region Constants

    /// <summary>
    /// Text of the <see langword="required"/> modifier
    /// </summary>
    private const string RequiredText = "required";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// Finds the whole word <c>required</c>
    /// </summary>
    private static readonly Regex _requiredWord = new($@"\b{RequiredText}\b", RegexOptions.CultureInvariant, Regex.InfiniteMatchTimeout);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Applying the code fix
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="fieldDeclaration">Field declaration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated <see cref="Document"/> with the code fix applied</returns>
    private static async Task<Document> ApplyCodeFixAsync(Document document,
                                                          FieldDeclarationSyntax fieldDeclaration,
                                                          CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);

        if (root == null)
        {
            return document;
        }

        var updatedFieldDeclaration = DeclarationModifierUtilities.AddAccessibilityModifier(fieldDeclaration, SyntaxKind.PrivateKeyword);
        var updatedRoot = root.ReplaceNode(fieldDeclaration, updatedFieldDeclaration);

        return document.WithSyntaxRoot(updatedRoot);
    }

    /// <summary>
    /// Checks whether another build of the file could make a field of it <see langword="required"/> (RH2005-006): the
    /// file holds a conditional directive, and the word <c>required</c> in the code such a directive excludes, comments
    /// and literals included, or as a modifier or a name in active code
    /// </summary>
    /// <param name="root">Root of the file</param>
    /// <returns><see langword="true"/> if another build could make a field of the file <see langword="required"/></returns>
    private static bool CanAnotherBuildRequireField(SyntaxNode root)
    {
        if (HasConditionalDirective(root) == false)
        {
            return false;
        }

        // The text of an interpolated string is a token of its own and is neither a modifier nor a name
        return root.DescendantTrivia(static node => node.ContainsDirectives)
                   .Any(static trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia)
                                         && _requiredWord.IsMatch(trivia.ToString()))
               || root.DescendantTokens()
                      .Any(static token => token.Text == RequiredText
                                           && token.IsKind(SyntaxKind.InterpolatedStringTextToken) == false);
    }

    /// <summary>
    /// Checks whether a file holds a conditional directive
    /// </summary>
    /// <param name="root">Root of the file</param>
    /// <returns><see langword="true"/> if the file holds a conditional directive</returns>
    private static bool HasConditionalDirective(SyntaxNode root)
    {
        return root.DescendantTrivia(static node => node.ContainsDirectives)
                   .Any(SyntaxTriviaUtilities.IsConditionalDirective);
    }

    /// <summary>
    /// Checks whether another build of the file could declare other fields with the modifiers of a field declaration
    /// (RH2005-008): a conditional directive stands inside the declaration, behind its first modifier and in front of its
    /// semicolon
    /// </summary>
    /// <param name="fieldDeclaration">Field declaration, which carries a modifier</param>
    /// <returns><see langword="true"/> if another build could declare other fields with the modifiers of the declaration</returns>
    private static bool CanAnotherBuildDeclareOtherFields(FieldDeclarationSyntax fieldDeclaration)
    {
        return SyntaxTriviaUtilities.ContainsConditionalCompilationBoundary(fieldDeclaration,
                                                                            TextSpan.FromBounds(fieldDeclaration.Modifiers[0].Span.End,
                                                                                                fieldDeclaration.SemicolonToken.SpanStart));
    }

    /// <summary>
    /// Checks whether a reference to a field is the name of a named attribute argument, such as <c>Value</c> in
    /// <c>[My(Value = 1)]</c>
    /// </summary>
    /// <param name="location">Location of the reference</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the reference is the name of a named attribute argument</returns>
    private static bool IsNamedAttributeArgument(Location location, CancellationToken cancellationToken)
    {
        return location.SourceTree
                       ?.GetRoot(cancellationToken)
                       .FindToken(location.SourceSpan.Start)
                       .Parent
                       ?.Parent is NameEqualsSyntax { Parent: AttributeArgumentSyntax };
    }

    /// <summary>
    /// Checks whether active code in a type's body could name one of the fields in a named attribute argument of another
    /// build (RH2005-007): the file holds a conditional directive, and in the argument list of an attribute, an equals
    /// sign follows the name, or a conditional directive hides the token that follows it in another build
    /// </summary>
    /// <param name="body">The text between the braces of a declaration of the type, with its syntax tree</param>
    /// <param name="names">Names of the fields</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if a named attribute argument of another build could name one of the fields</returns>
    private static bool CanAnotherBuildSetFieldInAttribute((SyntaxTree SyntaxTree, TextSpan Span) body,
                                                           ImmutableHashSet<string> names,
                                                           CancellationToken cancellationToken)
    {
        var root = body.SyntaxTree.GetRoot(cancellationToken);

        return HasConditionalDirective(root)
               && root.DescendantNodes(body.Span)
                      .OfType<AttributeArgumentListSyntax>()
                      .SelectMany(static argumentList => argumentList.DescendantTokens())
                      .Where(token => token.IsKind(SyntaxKind.IdentifierToken)
                                      && names.Contains(token.ValueText))
                      .Select(static token => token.GetNextToken())
                      .Any(static nextToken => nextToken.IsKind(SyntaxKind.EqualsToken)
                                               || nextToken.LeadingTrivia.Any(SyntaxTriviaUtilities.IsConditionalDirective));
    }

    /// <summary>
    /// Checks whether a position lies in one of the bodies of a type's declarations
    /// </summary>
    /// <param name="bodies">The text between the braces of each declaration of the type, with its syntax tree</param>
    /// <param name="syntaxTree">Syntax tree of the position</param>
    /// <param name="position">Position</param>
    /// <returns><see langword="true"/> if the position lies in one of the bodies</returns>
    private static bool IsInsideBody(ImmutableArray<(SyntaxTree SyntaxTree, TextSpan Span)> bodies, SyntaxTree syntaxTree, int position)
    {
        return bodies.Any(body => body.SyntaxTree == syntaxTree
                                  && body.Span.Contains(position));
    }

    /// <summary>
    /// Checks whether code needs any field the declaration declares to be <see langword="public"/>, in the analyzed build
    /// or another one (SHARED-FIX-003): code outside the containing type refers to the field (RH2005-004), or a named
    /// attribute argument inside the type sets it (RH2005-007). The fields are those the analyzed build declares; a
    /// declaration that can declare others in another build is refused beforehand (RH2005-008)
    /// </summary>
    /// <param name="document">Document holding the declaration</param>
    /// <param name="fieldDeclaration">Field declaration</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if code needs one of the fields to be <see langword="public"/>, or may need it in another build</returns>
    /// <remarks>
    /// Code inside the containing type is code in the body of one of its declarations, between its braces, where the
    /// types nested in it belong to the body. Every other position is outside, such as an attribute of the type itself,
    /// a derived type, or a <c>cref</c> in another type's documentation comment. Excluded code is not bound, so an
    /// occurrence of a field's name there cannot be told apart from an unrelated name. Outside the containing type, every
    /// occurrence counts. Inside it, only a named attribute argument needs the field to be <see langword="public"/>, and
    /// an equals sign always follows its name, so an occurrence counts when an equals sign or the end of the excluded
    /// text follows it
    /// </remarks>
    private static async Task<bool> IsPublicAccessNeededAsync(Document document,
                                                              FieldDeclarationSyntax fieldDeclaration,
                                                              CancellationToken cancellationToken)
    {
        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);

        if (semanticModel == null)
        {
            return true;
        }

        var fields = fieldDeclaration.Declaration
                                     .Variables
                                     .Select(variable => semanticModel.GetDeclaredSymbol(variable, cancellationToken))
                                     .ToImmutableArray();

        if (fields.Any(static field => field == null))
        {
            return true;
        }

        var containingType = fields[0].ContainingType;
        var bodies = containingType.DeclaringSyntaxReferences
                                   .Select(reference => reference.GetSyntax(cancellationToken))
                                   .OfType<TypeDeclarationSyntax>()
                                   .Where(static declaration => declaration.OpenBraceToken.IsMissing == false)
                                   .Select(static declaration => (declaration.SyntaxTree, Span: TextSpan.FromBounds(declaration.OpenBraceToken.Span.End, declaration.CloseBraceToken.SpanStart)))
                                   .ToImmutableArray();

        var solution = document.Project.Solution;

        foreach (var field in fields)
        {
            var references = await SymbolFinder.FindReferencesAsync(field, solution, cancellationToken).ConfigureAwait(false);

            if (references.SelectMany(static reference => reference.Locations)
                          .Any(location => IsInsideBody(bodies, location.Location.SourceTree, location.Location.SourceSpan.Start) == false
                                           || IsNamedAttributeArgument(location.Location, cancellationToken)))
            {
                return true;
            }
        }

        var names = fields.Select(static field => field.Name).ToImmutableHashSet(StringComparer.Ordinal);

        if (bodies.Any(body => CanAnotherBuildSetFieldInAttribute(body, names, cancellationToken)))
        {
            return true;
        }

        return await ExcludedCodeUtilities.HasExcludedCodeOccurrenceAsync(solution,
                                                                          fields,
                                                                          names,
                                                                          (trivia, nextToken) => nextToken.IsKind(SyntaxKind.EqualsToken)
                                                                                                 || nextToken.IsKind(SyntaxKind.EndOfFileToken)
                                                                                                 || IsInsideBody(bodies,
                                                                                                                 trivia.SyntaxTree,
                                                                                                                 trivia.SpanStart) == false,
                                                                          cancellationToken)
                                          .ConfigureAwait(false);
    }

    #endregion // Methods

    #region CodeFixProvider

    /// <inheritdoc/>
    public sealed override ImmutableArray<string> FixableDiagnosticIds => [RH2005FieldsMustBePrivateAnalyzer.DiagnosticId];

    /// <inheritdoc/>
    public sealed override FixAllProvider GetFixAllProvider()
    {
        return WellKnownFixAllProviders.BatchFixer;
    }

    #endregion // CodeFixProvider

    #region ReihitsuCodeFixProviderBase

    /// <inheritdoc/>
    protected sealed override async Task RegisterCodeFixesCoreAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        // A private field cannot be required in any build (RH2005-006)
        if (root != null
            && CanAnotherBuildRequireField(root) == false)
        {
            foreach (var diagnostic in context.Diagnostics)
            {
                var fieldDeclaration = root.FindToken(diagnostic.Location.SourceSpan.Start)
                                           .Parent
                                           ?.AncestorsAndSelf()
                                           .OfType<FieldDeclarationSyntax>()
                                           .FirstOrDefault();

                // A comment or directive next to an accessibility modifier behind another modifier withholds the fix (RH2005-005)
                if (fieldDeclaration != null
                    && fieldDeclaration.Modifiers.Any(SyntaxKind.RequiredKeyword) == false
                    && DeclarationModifierUtilities.HasCommentOrDirectiveNextToLaterAccessibilityModifier(fieldDeclaration.Modifiers) == false
                    && CanAnotherBuildDeclareOtherFields(fieldDeclaration) == false
                    && await IsPublicAccessNeededAsync(context.Document,
                                                       fieldDeclaration,
                                                       context.CancellationToken).ConfigureAwait(false) == false)
                {
                    context.RegisterCodeFix(CodeAction.Create(CodeFixResources.RH2005Title,
                                                              token => ApplyCodeFixAsync(context.Document, fieldDeclaration, token),
                                                              nameof(RH2005FieldsMustBePrivateCodeFixProvider)),
                                            diagnostic);
                }
            }
        }
    }

    #endregion // ReihitsuCodeFixProviderBase
}