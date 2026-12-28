using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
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
    /// compiler discards it because its XML is malformed (SHARED-DOC-025)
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
        if (IsHiddenDefiningPart(declaration, semanticModel, cancellationToken))
        {
            return GetOwnDocumentation([declaration], semanticModel, cancellationToken)[0];
        }

        return GetExpandedDocumentationOfSymbol(GetDeclaredSymbol(declaration, semanticModel, cancellationToken), cancellationToken);
    }

    /// <summary>
    /// Gets the expanded documentation the compiler keeps for the symbol of a declaration, or for an extension declaration the
    /// one it shares, so that asking for it again reads no included file again. It holds the documentation of the declaration and
    /// of everything the compiler joins with it, such as that of every other part of a partial type, generated or not
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// The expanded XML documentation root, or <see langword="null"/> when there is none, when the symbol does not carry it, when
    /// the compiler discards it because XML in it is malformed, and for a union whose documentation the compiler may fail to
    /// expand (<see cref="DocumentationAnalysisUtilities.IsUnjudgedUnion"/>)
    /// </returns>
    internal static XElement GetKeptDocumentation(MemberDeclarationSyntax declaration,
                                                  SemanticModel semanticModel,
                                                  CancellationToken cancellationToken)
    {
        if (IsHiddenDefiningPart(declaration, semanticModel, cancellationToken)
            || DocumentationAnalysisUtilities.IsUnjudgedUnion(declaration, semanticModel, cancellationToken))
        {
            return null;
        }

        return declaration is ExtensionBlockDeclarationSyntax extensionDeclaration
                   ? ExtensionDocumentation.Get(extensionDeclaration, semanticModel, cancellationToken).Documentation
                   : GetExpandedDocumentationOfSymbol(GetDeclaredSymbol(declaration, semanticModel, cancellationToken), cancellationToken);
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
    /// decides whether the XML is well-formed as it does for the declaration itself
    /// </remarks>
    internal static ImmutableArray<XElement> GetOwnDocumentation(ImmutableArray<MemberDeclarationSyntax> declarations,
                                                                 SemanticModel semanticModel,
                                                                 CancellationToken cancellationToken)
    {
        return ExpandDocumentation(declarations.Select(static declaration => (GetDocumentationText(declaration), declaration.SyntaxTree))
                                               .ToImmutableArray(),
                                   semanticModel,
                                   cancellationToken);
    }

    /// <summary>
    /// Gets what the compiler writes in the place of each given <c>&lt;include&gt;</c> element, whatever stands around it. The
    /// compiler's output does not tell which element brought which content in, so each element is expanded on its own
    /// </summary>
    /// <param name="includes"><c>&lt;include&gt;</c> elements</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// By <c>&lt;include&gt;</c> element, an element whose content is what the compiler writes, or <see langword="null"/> when
    /// the XML of the <c>&lt;include&gt;</c> element itself is malformed
    /// </returns>
    internal static IReadOnlyDictionary<XmlNodeSyntax, XElement> GetIncludedContents(ImmutableArray<XmlNodeSyntax> includes,
                                                                                     SemanticModel semanticModel,
                                                                                     CancellationToken cancellationToken)
    {
        var contents = ExpandDocumentation(includes.Select(static include => (GetDocumentationText(include), include.SyntaxTree))
                                                   .ToImmutableArray(),
                                           semanticModel,
                                           cancellationToken);

        return includes.Select((include, index) => (Include: include, Content: contents[index]))
                       .ToDictionary(static entry => entry.Include, static entry => entry.Content);
    }

    /// <summary>
    /// Gets the expanded documentation the compiler writes for a symbol, with its white space, which decides whether a
    /// <c>&lt;see&gt;</c> element stands for text (SHARED-DOC-010)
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
            return ParseDocumentation(rawDocumentation);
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
    /// Determines whether the expanded documentation contains a top-level tag
    /// </summary>
    /// <param name="expandedDocumentation">Expanded documentation</param>
    /// <param name="tagName">Tag name, compared exactly and without an XML namespace (SHARED-DOC-024)</param>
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
    /// element with the given tag name (SHARED-DOC-012)
    /// </summary>
    /// <param name="expandedDocumentation">Expanded documentation</param>
    /// <param name="tagName">Tag name, <c>param</c> or <c>typeparam</c>, compared exactly and without an XML namespace (SHARED-DOC-024)</param>
    /// <returns>The names</returns>
    internal static ImmutableHashSet<string> GetDescribedNames(XElement expandedDocumentation, string tagName)
    {
        return expandedDocumentation?.Elements(tagName)
                                    .Select(obj => obj.Attribute("name")?.Value)
                                    .Where(obj => string.IsNullOrWhiteSpace(obj) == false)
                                    .ToImmutableHashSet(StringComparer.Ordinal)
                   ?? [];
    }

    /// <summary>
    /// Determines whether the declaration is the defining part of a partial member with a documentation comment on both parts.
    /// The compiler gives its symbol the documentation of the implementing part, so its own is kept nowhere
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the symbol of the declaration does not carry its documentation</returns>
    private static bool IsHiddenDefiningPart(MemberDeclarationSyntax declaration, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        return PartialMemberUtilities.TryGetParts(declaration, semanticModel, cancellationToken, out var definingPart, out var implementingPart)
               && PartialMemberUtilities.IsSameDeclaration(declaration, definingPart)
               && DirectDocumentationSyntaxChecker.HasDocumentationComment(definingPart)
               && DirectDocumentationSyntaxChecker.HasDocumentationComment(implementingPart);
    }

    /// <summary>
    /// Expands each given documentation by a compilation in which it stands in front of a placeholder type, with the path and
    /// the options of its tree and the options of the compilation. One compilation serves all of them
    /// </summary>
    /// <param name="documentations">Text of the documentation comments, each with the tree they are written in</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// The expanded XML documentation roots in the given order, <see langword="null"/> where the compiler discards the
    /// documentation because its XML is malformed
    /// </returns>
    private static ImmutableArray<XElement> ExpandDocumentation(ImmutableArray<(string Text, SyntaxTree Tree)> documentations,
                                                                SemanticModel semanticModel,
                                                                CancellationToken cancellationToken)
    {
        if (documentations.IsEmpty)
        {
            return [];
        }

        var placeholderTrees = documentations.Select((documentation,
                                                      index) => CSharpSyntaxTree.ParseText($"{documentation.Text}class {GetPlaceholderName(index)}\n{{\n}}\n",
                                                                                           (CSharpParseOptions)documentation.Tree.Options,
                                                                                           documentation.Tree.FilePath,
                                                                                           cancellationToken: cancellationToken));
        var placeholderCompilation = CSharpCompilation.Create(semanticModel.Compilation.AssemblyName,
                                                              placeholderTrees,
                                                              options: (CSharpCompilationOptions)semanticModel.Compilation.Options);

        return documentations.Select((_,
                                      index) => GetExpandedDocumentationOfSymbol(placeholderCompilation.GetTypeByMetadataName(GetPlaceholderName(index)),
                                                                                 cancellationToken))
                             .ToImmutableArray();
    }

    /// <summary>
    /// Reads documentation into an element tree with its white space. An element is added to the one around it only when its end
    /// is read: adding a node walks from the parent to the root, so <see cref="XElement.Parse(string, LoadOptions)"/>, which adds
    /// each element when it starts, takes time with the square of the nesting depth
    /// </summary>
    /// <param name="documentation">XML with one root element</param>
    /// <returns>The root element</returns>
    /// <exception cref="XmlException">The XML is malformed</exception>
    private static XElement ParseDocumentation(string documentation)
    {
        // Holds the content outside the root element as well, which the reader limits to white space, comments, and instructions
        var document = new XElement("document");
        var openElements = new Stack<XElement>();

        openElements.Push(document);

        using (var reader = XmlReader.Create(new StringReader(documentation)))
        {
            while (reader.Read())
            {
                ReadNode(reader, openElements);
            }
        }

        var root = document.Elements().Single();

        root.Remove();

        return root;
    }

    /// <summary>
    /// Adds the node the reader stands on to the innermost open element, or opens or closes an element
    /// </summary>
    /// <param name="reader">Reader</param>
    /// <param name="openElements">Open elements</param>
    private static void ReadNode(XmlReader reader, Stack<XElement> openElements)
    {
        switch (reader.NodeType)
        {
            case XmlNodeType.Element:
                {
                    var isClosed = reader.IsEmptyElement;

                    openElements.Push(ReadStartTag(reader));

                    if (isClosed)
                    {
                        CloseElement(openElements);
                    }
                }
                break;

            case XmlNodeType.EndElement:
                {
                    CloseElement(openElements);
                }
                break;

            case XmlNodeType.Text:
            case XmlNodeType.Whitespace:
            case XmlNodeType.SignificantWhitespace:
                {
                    openElements.Peek().Add(reader.Value);
                }
                break;

            case XmlNodeType.CDATA:
                {
                    openElements.Peek().Add(new XCData(reader.Value));
                }
                break;

            case XmlNodeType.Comment:
                {
                    openElements.Peek().Add(new XComment(reader.Value));
                }
                break;

            case XmlNodeType.ProcessingInstruction:
                {
                    openElements.Peek().Add(new XProcessingInstruction(reader.Name, reader.Value));
                }
                break;
        }
    }

    /// <summary>
    /// Reads the name and the attributes of the element the reader stands on
    /// </summary>
    /// <param name="reader">Reader</param>
    /// <returns>The element without content</returns>
    private static XElement ReadStartTag(XmlReader reader)
    {
        var element = new XElement(XName.Get(reader.LocalName, reader.NamespaceURI));

        while (reader.MoveToNextAttribute())
        {
            // The reader gives a declaration of the default namespace a namespace of its own, which the element tree leaves out
            element.Add(new XAttribute(XName.Get(reader.LocalName, reader.Prefix.Length == 0 ? string.Empty : reader.NamespaceURI),
                                       reader.Value));
        }

        return element;
    }

    /// <summary>
    /// Adds the innermost open element, whose content is complete, to the element around it
    /// </summary>
    /// <param name="openElements">Open elements</param>
    private static void CloseElement(Stack<XElement> openElements)
    {
        var element = openElements.Pop();

        openElements.Peek().Add(element);
    }

    /// <summary>
    /// Gets the name of the placeholder type that carries one documentation
    /// </summary>
    /// <param name="index">Index of the documentation</param>
    /// <returns>The type name</returns>
    private static string GetPlaceholderName(int index)
    {
        return "P" + index.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Gets the text of the documentation comments of a declaration
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns>The comments, each followed by a line break</returns>
    private static string GetDocumentationText(MemberDeclarationSyntax declaration)
    {
        return string.Concat(DirectDocumentationSyntaxChecker.GetDocumentationComments(declaration)
                                                             .Select(static comment => comment.ToFullString() + "\n"));
    }

    /// <summary>
    /// Gets the text of a documentation comment that holds only the given element, in the form of the comment it is written in,
    /// so the start of each further line is read as it is there
    /// </summary>
    /// <param name="element">Element</param>
    /// <returns>The comment, followed by a line break</returns>
    private static string GetDocumentationText(XmlNodeSyntax element)
    {
        return element.FirstAncestorOrSelf<DocumentationCommentTriviaSyntax>().IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia)
                   ? $"/** {element} */\n"
                   : $"/// {element}\n";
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