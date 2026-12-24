using System.Collections.Immutable;
using System.Threading;
using System.Xml;
using System.Xml.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// Expands and queries semantic XML documentation for declarations
/// </summary>
internal static class XmlDocumentationExpander
{
    #region Methods

    /// <summary>
    /// Parses the expanded documentation XML for the declaration. This is the one owner of which documentation a
    /// declaration is judged by: a part of a partial member by its own (SHARED-DOC-022), and every other declaration by
    /// the documentation of its symbol, which the compiler joins from all parts of a partial type
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The expanded XML documentation root, when available</returns>
    /// <remarks>
    /// The compiler gives the symbol of an implementing part that part's own documentation, and the symbol of a defining
    /// part the implementing part's whenever that part has a documentation comment. A defining part that has a comment too
    /// is therefore the one declaration whose documentation is expanded on its own, which costs a compilation of its
    /// comments. Every other declaration, and either part when only one of them has a comment, is read from its symbol; the
    /// symbol of a defining part without a comment then carries the implementing part's documentation
    /// </remarks>
    internal static XElement GetExpandedDocumentation(MemberDeclarationSyntax declaration,
                                                      SemanticModel semanticModel,
                                                      CancellationToken cancellationToken)
    {
        if (PartialMemberUtilities.TryGetParts(declaration, semanticModel, cancellationToken, out var definingPart, out var implementingPart)
            && PartialMemberUtilities.IsSameDeclaration(declaration, definingPart)
            && DirectDocumentationSyntaxChecker.GetDocumentationComment(definingPart) != null
            && DirectDocumentationSyntaxChecker.GetDocumentationComment(implementingPart) != null)
        {
            return GetExpandedDocumentationOfDefiningPart(declaration, semanticModel, cancellationToken);
        }

        var declaredSymbol = GetDeclaredSymbol(declaration, semanticModel, cancellationToken);

        return ParseExpandedDocumentation(declaredSymbol, cancellationToken);
    }

    /// <summary>
    /// Parses the expanded documentation XML for the enum member declaration
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The expanded XML documentation root, when available</returns>
    internal static XElement GetExpandedDocumentation(EnumMemberDeclarationSyntax declaration,
                                                      SemanticModel semanticModel,
                                                      CancellationToken cancellationToken)
    {
        var declaredSymbol = semanticModel.GetDeclaredSymbol(declaration, cancellationToken);

        return ParseExpandedDocumentation(declaredSymbol, cancellationToken);
    }

    /// <summary>
    /// Determines whether the compiler can expand the documentation of the declaration's symbol without failing
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="false"/> if the compiler's expansion of the documentation throws</returns>
    /// <remarks>
    /// Which documentation the compiler cannot expand is the compiler's decision, so it is observed here instead of
    /// predicted. Cancellation is not a failure of the expansion and is passed on
    /// </remarks>
    internal static bool CanExpandDocumentation(MemberDeclarationSyntax declaration, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        var declaredSymbol = GetDeclaredSymbol(declaration, semanticModel, cancellationToken);

        try
        {
            declaredSymbol?.GetDocumentationCommentXml(expandIncludes: true, cancellationToken: cancellationToken);

            return true;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return false;
        }
    }

    /// <summary>
    /// Determines whether the documentation contains a top-level tag, considering expanded include XML
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <param name="expandedDocumentation">Expanded documentation</param>
    /// <param name="tagName">Tag name</param>
    /// <returns><see langword="true"/> if the tag exists</returns>
    internal static bool HasTag(DocumentationCommentTriviaSyntax documentationComment, XElement expandedDocumentation, string tagName)
    {
        if (DirectDocumentationSyntaxChecker.HasDirectTag(documentationComment, tagName))
        {
            return true;
        }

        return expandedDocumentation?.Elements().Any(obj => string.Equals(obj.Name.LocalName, tagName, StringComparison.OrdinalIgnoreCase)) == true;
    }

    /// <summary>
    /// Determines whether an <c>&lt;inheritdoc/&gt;</c> tag is present
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <param name="expandedDocumentation">Expanded documentation</param>
    /// <returns><see langword="true"/> if an inheritdoc tag exists</returns>
    internal static bool HasInheritdoc(DocumentationCommentTriviaSyntax documentationComment, XElement expandedDocumentation)
    {
        return HasTag(documentationComment, expandedDocumentation, "inheritdoc");
    }

    /// <summary>
    /// Gets the first expanded XML element for a tag name
    /// </summary>
    /// <param name="expandedDocumentation">Expanded documentation</param>
    /// <param name="tagName">Tag name</param>
    /// <returns>The first matching element, when present</returns>
    internal static XElement GetFirstExpandedElement(XElement expandedDocumentation, string tagName)
    {
        return expandedDocumentation?.Elements()
                                    .FirstOrDefault(obj => string.Equals(obj.Name.LocalName, tagName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Gets the expanded XML elements for a tag name
    /// </summary>
    /// <param name="expandedDocumentation">Expanded documentation</param>
    /// <param name="tagName">Tag name</param>
    /// <returns>The matching elements</returns>
    internal static ImmutableArray<XElement> GetExpandedElements(XElement expandedDocumentation, string tagName)
    {
        return expandedDocumentation?.Elements()
                                    .Where(obj => string.Equals(obj.Name.LocalName, tagName, StringComparison.OrdinalIgnoreCase))
                                    .ToImmutableArray()
                   ?? [];
    }

    /// <summary>
    /// Parses the expanded documentation XML of the defining part of a partial member: the part's own documentation
    /// comments and the content their <c>&lt;include&gt;</c> elements bring in, never the implementing part's
    /// </summary>
    /// <param name="definingPart">Declaration of the defining part</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The expanded XML documentation root, when available</returns>
    /// <remarks>
    /// The compiler gives the symbol of a defining part the implementing part's documentation whenever that part has any,
    /// so the documentation is not read from the part's symbol. The part's documentation comments are compiled instead in
    /// front of a placeholder type, with the tree's path and the compilation's options, so the compiler resolves every
    /// <c>&lt;include&gt;</c> element as it does for the part itself. An empty ordinary comment stands in for every other
    /// trivia of the part except white space and line breaks, so the compiler also chooses the comments that count as it
    /// does for a declaration in one part with the same leading trivia (SHARED-DOC-022)
    /// </remarks>
    private static XElement GetExpandedDocumentationOfDefiningPart(MemberDeclarationSyntax definingPart,
                                                                   SemanticModel semanticModel,
                                                                   CancellationToken cancellationToken)
    {
        if (semanticModel.Compilation.Options is not CSharpCompilationOptions compilationOptions
            || definingPart.SyntaxTree.Options is not CSharpParseOptions parseOptions)
        {
            return null;
        }

        var documentationText = string.Concat(definingPart.GetLeadingTrivia()
                                                          .Where(obj => obj.IsKind(SyntaxKind.WhitespaceTrivia) == false
                                                                        && obj.IsKind(SyntaxKind.EndOfLineTrivia) == false)
                                                          .Select(obj => obj.GetStructure() is DocumentationCommentTriviaSyntax documentationComment
                                                                             ? documentationComment.ToFullString() + "\n"
                                                                             : "//\n"));
        var placeholderTree = CSharpSyntaxTree.ParseText(documentationText + "class P\n{\n}\n",
                                                         parseOptions,
                                                         definingPart.SyntaxTree.FilePath,
                                                         cancellationToken: cancellationToken);
        var placeholderCompilation = CSharpCompilation.Create(semanticModel.Compilation.AssemblyName, [placeholderTree], options: compilationOptions);

        return ParseExpandedDocumentation(placeholderCompilation.GetTypeByMetadataName("P"), cancellationToken);
    }

    /// <summary>
    /// Gets the declared symbol for the member
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The declared symbol, when available</returns>
    private static ISymbol GetDeclaredSymbol(MemberDeclarationSyntax declaration, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        var symbol = semanticModel.GetDeclaredSymbol(declaration, cancellationToken);

        if (symbol != null)
        {
            return symbol;
        }

        if (declaration is FieldDeclarationSyntax fieldDeclaration)
        {
            return semanticModel.GetDeclaredSymbol(fieldDeclaration.Declaration.Variables[0], cancellationToken);
        }

        if (declaration is EventFieldDeclarationSyntax eventFieldDeclaration)
        {
            return semanticModel.GetDeclaredSymbol(eventFieldDeclaration.Declaration.Variables[0], cancellationToken);
        }

        return null;
    }

    /// <summary>
    /// Parses expanded documentation for a declared symbol
    /// </summary>
    /// <param name="declaredSymbol">Declared symbol</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The parsed XML root when available</returns>
    private static XElement ParseExpandedDocumentation(ISymbol declaredSymbol, CancellationToken cancellationToken)
    {
        var rawDocumentation = declaredSymbol?.GetDocumentationCommentXml(expandIncludes: true, cancellationToken: cancellationToken);

        if (string.IsNullOrWhiteSpace(rawDocumentation))
        {
            return null;
        }

        try
        {
            return XElement.Parse(rawDocumentation);
        }
        catch (XmlException)
        {
            return null;
        }
    }

    #endregion // Methods
}