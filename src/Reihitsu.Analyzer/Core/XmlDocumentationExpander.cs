using System.Collections.Immutable;
using System.Globalization;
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
    /// Gets the expanded documentation a declaration is judged by. This is the one owner of which documentation that is: for
    /// a partial type, the documentation of its hand-written parts together (<see cref="PartialTypeDocumentation"/>), for an
    /// extension declaration, the one it shares with the declarations merged with it
    /// (<see cref="ExtensionDocumentation"/>), and for every other declaration, its own
    /// (<see cref="GetExpandedDocumentationOfAllParts"/>)
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// The expanded XML documentation root, or <see langword="null"/> when the declaration has no documentation or the
    /// compiler discards it because its XML is malformed (SHARED-DOC-024)
    /// </returns>
    internal static XElement GetExpandedDocumentation(MemberDeclarationSyntax declaration,
                                                      SemanticModel semanticModel,
                                                      CancellationToken cancellationToken)
    {
        if (declaration is ExtensionBlockDeclarationSyntax extensionDeclaration)
        {
            return ExtensionDocumentation.Get(extensionDeclaration, semanticModel, cancellationToken).Documentation;
        }

        return PartialTypeDocumentation.Get(declaration, semanticModel, cancellationToken) is { } partialType
                   ? partialType.Documentation
                   : GetExpandedDocumentationOfAllParts(declaration, semanticModel, cancellationToken);
    }

    /// <summary>
    /// Gets the expanded documentation of a declaration, for a partial type joined from all its parts, a part in generated
    /// code included. A part of a partial member is judged by its own documentation (SHARED-DOC-022)
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The expanded XML documentation root, or <see langword="null"/> as for <see cref="GetExpandedDocumentation"/></returns>
    /// <remarks>
    /// The compiler gives the symbol of an implementing part that part's own documentation, and the symbol of a defining
    /// part the implementing part's whenever that part has a documentation comment. A defining part that has a comment too
    /// is therefore expanded on its own, which costs a compilation of its comments. Every other declaration, and either part
    /// when only one of them has a comment, is read from its symbol; the symbol of a defining part without a comment then
    /// carries the implementing part's documentation, so a caller checks first that the part has a comment
    /// </remarks>
    internal static XElement GetExpandedDocumentationOfAllParts(MemberDeclarationSyntax declaration,
                                                                SemanticModel semanticModel,
                                                                CancellationToken cancellationToken)
    {
        if (PartialMemberUtilities.TryGetParts(declaration, semanticModel, cancellationToken, out var definingPart, out var implementingPart)
            && PartialMemberUtilities.IsSameDeclaration(declaration, definingPart)
            && DirectDocumentationSyntaxChecker.HasDocumentationComment(definingPart)
            && DirectDocumentationSyntaxChecker.HasDocumentationComment(implementingPart))
        {
            return GetOwnDocumentation([declaration], semanticModel, cancellationToken)[0];
        }

        return GetExpandedDocumentationOfSymbol(GetDeclaredSymbol(declaration, semanticModel, cancellationToken), cancellationToken);
    }

    /// <summary>
    /// Gets the expanded documentation of each given declaration by its own documentation comments and the content their
    /// <c>&lt;include&gt;</c> elements bring in, never by what the compiler joins from another declaration
    /// </summary>
    /// <param name="declarations">Declarations</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// The expanded XML documentation root of each declaration in the given order, <see langword="null"/> where the compiler
    /// discards the documentation because its XML is malformed
    /// </returns>
    /// <remarks>
    /// The documentation comments of each declaration are compiled in front of a placeholder type, with the path of the
    /// declaration's tree and the compilation's options, so the compiler resolves every <c>&lt;include&gt;</c> element and
    /// decides whether the XML is well-formed as it does for the declaration itself. One compilation serves all declarations
    /// </remarks>
    internal static ImmutableArray<XElement> GetOwnDocumentation(ImmutableArray<MemberDeclarationSyntax> declarations,
                                                                 SemanticModel semanticModel,
                                                                 CancellationToken cancellationToken)
    {
        if (declarations.IsEmpty)
        {
            return [];
        }

        var placeholderTrees = declarations.Select((declaration, index) => CreatePlaceholderTree(declaration,
                                                                                                 GetPlaceholderName(index),
                                                                                                 cancellationToken));
        var placeholderCompilation = CSharpCompilation.Create(semanticModel.Compilation.AssemblyName,
                                                              placeholderTrees,
                                                              options: (CSharpCompilationOptions)semanticModel.Compilation.Options);

        return declarations.Select((_,
                                    index) => GetExpandedDocumentationOfSymbol(placeholderCompilation.GetTypeByMetadataName(GetPlaceholderName(index)),
                                                                               cancellationToken))
                           .ToImmutableArray();
    }

    /// <summary>
    /// Gets the expanded documentation the compiler writes for a symbol
    /// </summary>
    /// <param name="symbol">Symbol</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The XML root, or <see langword="null"/> when the symbol has no documentation or its XML is malformed</returns>
    internal static XElement GetExpandedDocumentationOfSymbol(ISymbol symbol, CancellationToken cancellationToken)
    {
        var rawDocumentation = symbol?.GetDocumentationCommentXml(expandIncludes: true, cancellationToken: cancellationToken);

        if (string.IsNullOrWhiteSpace(rawDocumentation))
        {
            return null;
        }

        // For malformed documentation, the compiler writes an XML comment only, which has no root element
        try
        {
            return XElement.Parse(rawDocumentation);
        }
        catch (XmlException)
        {
            return null;
        }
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
    /// <param name="tagName">Tag name, compared exactly (SHARED-DOC-023)</param>
    /// <returns><see langword="true"/> if the tag exists</returns>
    internal static bool HasTag(DocumentationCommentTriviaSyntax documentationComment, XElement expandedDocumentation, string tagName)
    {
        return DirectDocumentationSyntaxChecker.GetDirectTags(documentationComment, tagName).Any()
               || HasTag(expandedDocumentation, tagName);
    }

    /// <summary>
    /// Determines whether the expanded documentation contains a top-level tag
    /// </summary>
    /// <param name="expandedDocumentation">Expanded documentation</param>
    /// <param name="tagName">Tag name, compared exactly and without an XML namespace (SHARED-DOC-023)</param>
    /// <returns><see langword="true"/> if the tag exists</returns>
    internal static bool HasTag(XElement expandedDocumentation, string tagName)
    {
        return expandedDocumentation?.Element(tagName) != null;
    }

    /// <summary>
    /// Determines whether the expanded documentation contains a top-level <c>&lt;inheritdoc/&gt;</c> tag
    /// </summary>
    /// <param name="expandedDocumentation">Expanded documentation</param>
    /// <returns><see langword="true"/> if an inheritdoc tag exists</returns>
    internal static bool HasInheritdoc(XElement expandedDocumentation)
    {
        return HasTag(expandedDocumentation, "inheritdoc");
    }

    /// <summary>
    /// Gets the parameters or type parameters the expanded documentation describes: the <c>name</c> of every top-level
    /// element with the given tag name (SHARED-DOC-012). The tag name counts in any letter case and in any XML namespace here
    /// </summary>
    /// <param name="expandedDocumentation">Expanded documentation</param>
    /// <param name="tagName">Tag name, <c>param</c> or <c>typeparam</c></param>
    /// <returns>The names</returns>
    internal static ImmutableHashSet<string> GetDescribedNames(XElement expandedDocumentation, string tagName)
    {
        return expandedDocumentation?.Elements()
                                    .Where(obj => string.Equals(obj.Name.LocalName, tagName, StringComparison.OrdinalIgnoreCase))
                                    .Select(obj => obj.Attribute("name")?.Value)
                                    .Where(obj => string.IsNullOrWhiteSpace(obj) == false)
                                    .ToImmutableHashSet(StringComparer.Ordinal)
                   ?? [];
    }

    /// <summary>
    /// Gets the name of the placeholder type that carries the documentation of one declaration
    /// </summary>
    /// <param name="index">Index of the declaration</param>
    /// <returns>The type name</returns>
    private static string GetPlaceholderName(int index)
    {
        return "P" + index.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Creates a syntax tree that holds the documentation comments of a declaration in front of a placeholder type
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="placeholderName">Name of the placeholder type</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The syntax tree</returns>
    private static SyntaxTree CreatePlaceholderTree(MemberDeclarationSyntax declaration, string placeholderName, CancellationToken cancellationToken)
    {
        var documentationText = string.Concat(DirectDocumentationSyntaxChecker.GetDocumentationComments(declaration)
                                                                              .Select(static comment => comment.ToFullString() + "\n"));

        return CSharpSyntaxTree.ParseText($"{documentationText}class {placeholderName}\n{{\n}}\n",
                                          (CSharpParseOptions)declaration.SyntaxTree.Options,
                                          declaration.SyntaxTree.FilePath,
                                          cancellationToken: cancellationToken);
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

    #endregion // Methods
}