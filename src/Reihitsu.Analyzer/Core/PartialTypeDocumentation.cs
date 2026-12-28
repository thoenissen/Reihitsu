using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// The one documentation of a type declared in several parts with the <c>partial</c> modifier, and the part each of its
/// diagnostics stands on (SHARED-DOC-026)
/// </summary>
/// <remarks>
/// Every part of a type asks for the same answer, once per rule, so it is computed once per type and kept as long as the
/// symbol of the type lives
/// </remarks>
internal sealed class PartialTypeDocumentation
{
    #region Fields

    /// <summary>
    /// The computed answers by the symbol of the type
    /// </summary>
    private static readonly ConditionalWeakTable<INamedTypeSymbol, PartialTypeDocumentation> _cache = new();

    /// <summary>
    /// The parts in generated code that have a documentation comment
    /// </summary>
    private readonly ImmutableArray<MemberDeclarationSyntax> _documentedGeneratedParts;

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="isPrivate">Whether the type belongs to the private documentation group</param>
    /// <param name="documentation">Documentation of the hand-written parts</param>
    /// <param name="partWithoutSummary">The part that carries the diagnostic of a missing summary</param>
    /// <param name="partWithoutTypeParameters">The part that carries the diagnostics of undescribed type parameters</param>
    /// <param name="documentedGeneratedParts">The parts in generated code that have a documentation comment</param>
    private PartialTypeDocumentation(bool isPrivate,
                                     XElement documentation,
                                     MemberDeclarationSyntax partWithoutSummary,
                                     MemberDeclarationSyntax partWithoutTypeParameters,
                                     ImmutableArray<MemberDeclarationSyntax> documentedGeneratedParts)
    {
        IsPrivate = isPrivate;
        Documentation = documentation;
        PartWithoutSummary = partWithoutSummary;
        PartWithoutTypeParameters = partWithoutTypeParameters;
        _documentedGeneratedParts = documentedGeneratedParts;
    }

    #endregion // Constructor

    #region Properties

    /// <summary>
    /// Whether the type belongs to the private documentation group, which the modifiers of all its parts decide together, the
    /// parts in generated code included (SHARED-DOC-002)
    /// </summary>
    internal bool IsPrivate { get; }

    /// <summary>
    /// Expanded documentation of the hand-written parts together, or <see langword="null"/> when none has a documentation
    /// comment or the XML of one is malformed
    /// </summary>
    internal XElement Documentation { get; }

    /// <summary>
    /// The part that carries the diagnostic when the type has no summary: the first hand-written part whose XML is malformed,
    /// or else the first hand-written part
    /// </summary>
    internal MemberDeclarationSyntax PartWithoutSummary { get; }

    /// <summary>
    /// The part that carries the diagnostic of each type parameter without a description: the first hand-written part whose
    /// XML is malformed, or else the first hand-written part with a documentation comment
    /// </summary>
    internal MemberDeclarationSyntax PartWithoutTypeParameters { get; }

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Gets the documentation of a type declared in several parts
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The documentation, or <see langword="null"/> when the declaration is not one of several parts of a type</returns>
    internal static PartialTypeDocumentation Get(MemberDeclarationSyntax declaration,
                                                 SemanticModel semanticModel,
                                                 CancellationToken cancellationToken)
    {
        if (declaration is not TypeDeclarationSyntax typeDeclaration
            || typeDeclaration.Modifiers.Any(SyntaxKind.PartialKeyword) == false
            || semanticModel.GetDeclaredSymbol(typeDeclaration, cancellationToken) is not { DeclaringSyntaxReferences.Length: > 1 } typeSymbol)
        {
            return null;
        }

        return _cache.GetValue(typeSymbol, symbol => Create(symbol, semanticModel, cancellationToken));
    }

    /// <summary>
    /// Gets the documentation the parameters of a declaration are judged by: for a partial type joined from all its parts,
    /// a part in generated code included, unless the XML of that part is malformed; for every other declaration, its own
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// The expanded XML documentation root, or <see langword="null"/> when there is no documentation or the XML of the
    /// declaration, for a partial type that of a hand-written part, is malformed
    /// </returns>
    /// <remarks>
    /// The compiler discards the documentation of all parts when the XML of one is malformed. Only then are the parts in
    /// generated code expanded on their own, so a type without malformed XML costs no further compilation
    /// </remarks>
    internal static XElement GetParameterDocumentation(MemberDeclarationSyntax declaration,
                                                       SemanticModel semanticModel,
                                                       CancellationToken cancellationToken)
    {
        var documentation = XmlDocumentationExpander.GetExpandedDocumentationOfAllParts(declaration, semanticModel, cancellationToken);

        if (documentation != null
            || Get(declaration, semanticModel, cancellationToken) is not { Documentation: { } handWrittenDocumentation } partialType)
        {
            return documentation;
        }

        var generatedDocumentation = XmlDocumentationExpander.GetOwnDocumentation(partialType._documentedGeneratedParts,
                                                                                  semanticModel,
                                                                                  cancellationToken);

        return new XElement("member",
                            handWrittenDocumentation.Elements(),
                            generatedDocumentation.Where(static part => part != null)
                                                  .Select(static part => part.Elements()));
    }

    /// <summary>
    /// Determines whether a declaration is, or lies in, a part of a type that is marked with the <c>[GeneratedCode]</c> attribute.
    /// The compiler lets a rule report there when the type has several parts, although it is generated code (SHARED-DIAG-001)
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the declaration or a type around it is such a part</returns>
    internal static bool IsInMarkedPart(MemberDeclarationSyntax declaration, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        return declaration.AncestorsAndSelf()
                          .OfType<TypeDeclarationSyntax>()
                          .Any(part => part.AttributeLists.Count > 0
                                       && semanticModel.GetDeclaredSymbol(part, cancellationToken) is { } typeSymbol
                                       && IsMarkedPart(part, GetGeneratedCodeAttribute(typeSymbol, semanticModel.Compilation)));
    }

    /// <summary>
    /// Computes the documentation of a type declared in several parts
    /// </summary>
    /// <param name="typeSymbol">Symbol of the type</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The documentation</returns>
    /// <remarks>
    /// The compiler joins the comments of all parts. That result is used when no part in generated code has a comment and
    /// the compiler discards nothing; otherwise the hand-written parts are expanded on their own, which tells what each of
    /// them says and which of them is malformed
    /// </remarks>
    private static PartialTypeDocumentation Create(INamedTypeSymbol typeSymbol, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        var parts = GetParts(typeSymbol, semanticModel.Compilation, cancellationToken);
        var isGenerated = GetGeneratedPartPredicate(typeSymbol, semanticModel.Compilation, cancellationToken);
        var partsByOrigin = parts.ToLookup(part => isGenerated(part));
        var firstPart = partsByOrigin[false].FirstOrDefault();
        var documentedParts = partsByOrigin[false].Where(DirectDocumentationSyntaxChecker.HasDocumentationComment)
                                                  .ToImmutableArray();
        var documentedGeneratedParts = partsByOrigin[true].Where(DirectDocumentationSyntaxChecker.HasDocumentationComment)
                                                          .ToImmutableArray();
        var documentation = documentedGeneratedParts.IsEmpty
                                ? XmlDocumentationExpander.GetExpandedDocumentationOfSymbol(typeSymbol, cancellationToken)
                                : null;
        MemberDeclarationSyntax malformedPart = null;

        if (documentation == null
            && documentedParts.IsEmpty == false)
        {
            var ownDocumentation = XmlDocumentationExpander.GetOwnDocumentation(documentedParts, semanticModel, cancellationToken);
            var malformedIndex = ownDocumentation.IndexOf(null);

            if (malformedIndex < 0)
            {
                documentation = new XElement("member", ownDocumentation.Select(static part => part.Elements()));
            }
            else
            {
                malformedPart = documentedParts[malformedIndex];
            }
        }

        // Every part has the same container, so the first one stands for the accessibility the type has by default
        var isPrivate = DocumentationAnalysisUtilities.IsPurePrivateDeclaration(parts[0],
                                                                                SyntaxFactory.TokenList(parts.SelectMany(static part => part.Modifiers)));

        return new PartialTypeDocumentation(isPrivate,
                                            documentation,
                                            malformedPart ?? firstPart,
                                            malformedPart ?? documentedParts.FirstOrDefault(),
                                            documentedGeneratedParts);
    }

    /// <summary>
    /// Gets the parts of a type in the order in which the compiler is given the source files, and within one file in source
    /// order
    /// </summary>
    /// <param name="typeSymbol">Symbol of the type</param>
    /// <param name="compilation">Compilation</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The parts</returns>
    private static List<MemberDeclarationSyntax> GetParts(INamedTypeSymbol typeSymbol, Compilation compilation, CancellationToken cancellationToken)
    {
        var referencesByTree = typeSymbol.DeclaringSyntaxReferences.ToLookup(static reference => reference.SyntaxTree);
        var trees = referencesByTree.Count == 1
                        ? referencesByTree.Select(static references => references.Key)
                        : compilation.SyntaxTrees.Where(referencesByTree.Contains);

        return trees.SelectMany(tree => referencesByTree[tree].OrderBy(static reference => reference.Span.Start))
                    .Select(reference => reference.GetSyntax(cancellationToken))
                    .OfType<MemberDeclarationSyntax>()
                    .ToList();
    }

    /// <summary>
    /// Gets a check whether a part of a type is generated code (SHARED-DIAG-001): it lies in a generated file, or it is
    /// marked with the <c>[GeneratedCode]</c> attribute itself
    /// </summary>
    /// <param name="typeSymbol">Symbol of the type</param>
    /// <param name="compilation">Compilation</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The check</returns>
    private static Predicate<MemberDeclarationSyntax> GetGeneratedPartPredicate(INamedTypeSymbol typeSymbol,
                                                                                Compilation compilation,
                                                                                CancellationToken cancellationToken)
    {
        var generatedTrees = typeSymbol.DeclaringSyntaxReferences
                                       .Select(static reference => reference.SyntaxTree)
                                       .Distinct()
                                       .Where(tree => PartialMemberUtilities.IsGeneratedCode(tree, compilation, cancellationToken))
                                       .ToImmutableHashSet();

        var attribute = GetGeneratedCodeAttribute(typeSymbol, compilation);

        return part => generatedTrees.Contains(part.SyntaxTree) || IsMarkedPart(part, attribute);
    }

    /// <summary>
    /// Gets the <c>[GeneratedCode]</c> attribute of a type. The attribute can be applied once per type, so at most one part
    /// carries it in code that compiles
    /// </summary>
    /// <param name="typeSymbol">Symbol of the type</param>
    /// <param name="compilation">Compilation</param>
    /// <returns>The attribute, or <see langword="null"/> when no part carries it</returns>
    private static SyntaxReference GetGeneratedCodeAttribute(INamedTypeSymbol typeSymbol, Compilation compilation)
    {
        var generatedCodeAttribute = compilation.GetTypeByMetadataName("System.CodeDom.Compiler.GeneratedCodeAttribute");

        return typeSymbol.GetAttributes()
                         .FirstOrDefault(data => data.AttributeClass != null
                                                 && SymbolEqualityComparer.Default.Equals(data.AttributeClass, generatedCodeAttribute))
                         ?.ApplicationSyntaxReference;
    }

    /// <summary>
    /// Determines whether a part of a type carries the <c>[GeneratedCode]</c> attribute of the type
    /// </summary>
    /// <param name="part">Part</param>
    /// <param name="attribute">The attribute, or <see langword="null"/> when no part carries it</param>
    /// <returns><see langword="true"/> if the attribute is written on the part</returns>
    private static bool IsMarkedPart(MemberDeclarationSyntax part, SyntaxReference attribute)
    {
        return attribute != null
               && attribute.SyntaxTree == part.SyntaxTree
               && part.Span.Contains(attribute.Span);
    }

    #endregion // Methods
}