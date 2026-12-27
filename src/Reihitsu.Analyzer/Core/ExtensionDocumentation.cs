using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// The documentation an extension declaration shares with the declarations that the compiler merges with it (SHARED-DOC-013)
/// </summary>
/// <remarks>
/// Each merged declaration depends on all the others, so the answers of all extension declarations of a static class are
/// computed once and kept as long as the symbol of the class lives
/// </remarks>
internal sealed class ExtensionDocumentation
{
    #region Fields

    /// <summary>
    /// The answer for a declaration without documentation
    /// </summary>
    private static readonly ExtensionDocumentation _undocumented = new(null, false);

    /// <summary>
    /// The computed answers by the symbol of the static class and the symbol of the extension declaration
    /// </summary>
    private static readonly ConditionalWeakTable<INamedTypeSymbol, ImmutableDictionary<ISymbol, ExtensionDocumentation>> _cache = new();

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="documentation">Shared documentation</param>
    /// <param name="isDocumented">Whether a summary or an inheritdoc element documents the declaration</param>
    private ExtensionDocumentation(XElement documentation, bool isDocumented)
    {
        Documentation = documentation;
        IsDocumented = isDocumented;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Expanded documentation of the merged declarations whose XML is well-formed, or <see langword="null"/> when there is
    /// none or when the XML of the declaration's own documentation is malformed
    /// </summary>
    internal XElement Documentation { get; }

    /// <summary>
    /// Whether the documentation has an <c>&lt;inheritdoc&gt;</c> element, a <c>&lt;summary&gt;</c> element written on one
    /// of the declarations, or an included one with text (RH8031-001)
    /// </summary>
    internal bool IsDocumented { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Gets the documentation of an extension declaration
    /// </summary>
    /// <param name="declaration">Extension declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The documentation</returns>
    internal static ExtensionDocumentation Get(ExtensionBlockDeclarationSyntax declaration,
                                               SemanticModel semanticModel,
                                               CancellationToken cancellationToken)
    {
        var symbol = semanticModel.GetDeclaredSymbol(declaration, cancellationToken);

        return symbol?.ContainingType is { } containingType
               && _cache.GetValue(containingType, type => Create(type, semanticModel, cancellationToken))
                        .TryGetValue(symbol, out var documentation)
                   ? documentation
                   : _undocumented;
    }

    /// <summary>
    /// Computes the documentation of every extension declaration of a static class. The compiler gives merged declarations
    /// one documentation ID
    /// </summary>
    /// <param name="containingType">Symbol of the static class</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The documentation by the symbol of the extension declaration</returns>
    private static ImmutableDictionary<ISymbol, ExtensionDocumentation> Create(INamedTypeSymbol containingType,
                                                                               SemanticModel semanticModel,
                                                                               CancellationToken cancellationToken)
    {
        var documentations = ImmutableDictionary.CreateBuilder<ISymbol, ExtensionDocumentation>(SymbolEqualityComparer.Default);

        foreach (var mergedSymbols in containingType.GetTypeMembers()
                                                    .Where(static type => type.IsExtension)
                                                    .GroupBy(static type => type.GetDocumentationCommentId()))
        {
            AddMergedDeclarations(documentations, mergedSymbols.ToImmutableArray(), semanticModel, cancellationToken);
        }

        return documentations.ToImmutable();
    }

    /// <summary>
    /// Adds the documentation of merged extension declarations. The documentation the compiler joins is used unless it
    /// discards it; then the declarations are expanded on their own, and those with well-formed XML share what is written on
    /// them as if the malformed ones were not there
    /// </summary>
    /// <param name="documentations">Receives the documentation by the symbol of the extension declaration</param>
    /// <param name="mergedSymbols">Symbols of the merged declarations</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    private static void AddMergedDeclarations(ImmutableDictionary<ISymbol, ExtensionDocumentation>.Builder documentations,
                                              ImmutableArray<INamedTypeSymbol> mergedSymbols,
                                              SemanticModel semanticModel,
                                              CancellationToken cancellationToken)
    {
        var documentation = XmlDocumentationExpander.GetExpandedDocumentationOfSymbol(mergedSymbols[0], cancellationToken);
        var documented = mergedSymbols.Select(symbol => (Symbol: symbol, Declaration: (MemberDeclarationSyntax)symbol.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken)))
                                      .Where(static entry => DirectDocumentationSyntaxChecker.HasDocumentationComment(entry.Declaration))
                                      .ToImmutableArray();

        if (documentation == null
            && documented.IsEmpty == false)
        {
            var ownDocumentation = XmlDocumentationExpander.GetOwnDocumentation(documented.Select(static entry => entry.Declaration)
                                                                                          .ToImmutableArray(),
                                                                                semanticModel,
                                                                                cancellationToken);

            foreach (var (malformed, _) in documented.Where((_, index) => ownDocumentation[index] == null))
            {
                documentations.Add(malformed, _undocumented);
            }

            documented = documented.Where((_, index) => ownDocumentation[index] != null)
                                   .ToImmutableArray();

            if (documented.IsEmpty == false)
            {
                documentation = new XElement("member", ownDocumentation.Select(static own => own?.Elements()));
            }
        }

        var isDocumented = XmlDocumentationExpander.HasInheritdoc(documentation)
                           || documentation?.Elements("summary").Any(HasContent) == true
                           || documented.Any(static entry => DirectDocumentationSyntaxChecker.GetDirectTags(entry.Declaration,
                                                                                                            "summary").IsEmpty == false);
        var sharedDocumentation = new ExtensionDocumentation(documentation, isDocumented);

        foreach (var symbol in mergedSymbols.Where(symbol => documentations.ContainsKey(symbol) == false))
        {
            documentations.Add(symbol, sharedDocumentation);
        }
    }

    /// <summary>
    /// Determines whether an expanded element has text or another element, as <see cref="DocumentationAnalysisUtilities.IsEmpty"/>
    /// decides it for a written one
    /// </summary>
    /// <param name="element">Element</param>
    /// <returns><see langword="true"/> if the element has content</returns>
    private static bool HasContent(XElement element)
    {
        return element.Nodes().Any(static node => node is not XText text
                                                  || text is XCData
                                                  || string.IsNullOrWhiteSpace(text.Value) == false);
    }

    #endregion // Methods
}