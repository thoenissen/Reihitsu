using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using System.Xml.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Enumerations;
using Reihitsu.Core;

namespace Reihitsu.Analyzer.Core;

/// <summary>
/// Shared helpers for XML documentation analyzers
/// </summary>
internal static class DocumentationAnalysisUtilities
{
    #region Fields

    /// <summary>
    /// Syntax kinds which can carry element-level XML documentation
    /// </summary>
    internal static readonly SyntaxKind[] DocumentableDeclarationKinds = [
                                                                             SyntaxKind.ClassDeclaration,
                                                                             SyntaxKind.StructDeclaration,
                                                                             SyntaxKind.InterfaceDeclaration,
                                                                             SyntaxKind.RecordDeclaration,
                                                                             SyntaxKind.RecordStructDeclaration,
                                                                             SyntaxKind.UnionDeclaration,
                                                                             SyntaxKind.EnumDeclaration,
                                                                             SyntaxKind.DelegateDeclaration,
                                                                             SyntaxKind.ConstructorDeclaration,
                                                                             SyntaxKind.DestructorDeclaration,
                                                                             SyntaxKind.MethodDeclaration,
                                                                             SyntaxKind.PropertyDeclaration,
                                                                             SyntaxKind.IndexerDeclaration,
                                                                             SyntaxKind.FieldDeclaration,
                                                                             SyntaxKind.EventDeclaration,
                                                                             SyntaxKind.EventFieldDeclaration,
                                                                             SyntaxKind.OperatorDeclaration,
                                                                             SyntaxKind.ConversionOperatorDeclaration
                                                                         ];

    /// <summary>
    /// Syntax kinds whose parameters must be documented and whose parameter descriptions must have text. A union is not
    /// one of them: its case types have no names a <c>&lt;param&gt;</c> element could document
    /// </summary>
    internal static readonly SyntaxKind[] ParameterOwnerKinds = [
                                                                    SyntaxKind.MethodDeclaration,
                                                                    SyntaxKind.ConstructorDeclaration,
                                                                    SyntaxKind.DelegateDeclaration,
                                                                    SyntaxKind.IndexerDeclaration,
                                                                    SyntaxKind.OperatorDeclaration,
                                                                    SyntaxKind.ConversionOperatorDeclaration,
                                                                    SyntaxKind.ClassDeclaration,
                                                                    SyntaxKind.StructDeclaration,
                                                                    SyntaxKind.RecordDeclaration,
                                                                    SyntaxKind.RecordStructDeclaration
                                                                ];

    /// <summary>
    /// Syntax kinds whose type parameters must be documented and whose type parameter descriptions must have text
    /// </summary>
    internal static readonly SyntaxKind[] TypeParameterOwnerKinds = [
                                                                        SyntaxKind.ClassDeclaration,
                                                                        SyntaxKind.StructDeclaration,
                                                                        SyntaxKind.InterfaceDeclaration,
                                                                        SyntaxKind.RecordDeclaration,
                                                                        SyntaxKind.RecordStructDeclaration,
                                                                        SyntaxKind.UnionDeclaration,
                                                                        SyntaxKind.DelegateDeclaration,
                                                                        SyntaxKind.MethodDeclaration
                                                                    ];

    /// <summary>
    /// Syntax kinds which can declare return values
    /// </summary>
    internal static readonly SyntaxKind[] ReturnValueOwnerKinds = [
                                                                      SyntaxKind.MethodDeclaration,
                                                                      SyntaxKind.DelegateDeclaration,
                                                                      SyntaxKind.OperatorDeclaration,
                                                                      SyntaxKind.ConversionOperatorDeclaration
                                                                  ];

    /// <summary>
    /// Syntax kinds whose documentation summary text should be validated
    /// </summary>
    internal static readonly SyntaxKind[] SummaryDocumentationKinds = [
                                                                          .. DocumentableDeclarationKinds,
                                                                          SyntaxKind.EnumMemberDeclaration
                                                                      ];

    /// <summary>
    /// Syntax kinds for which the compiler generates a documentation entry, so that the elements of their documentation
    /// are checked (SHARED-DOC-020)
    /// </summary>
    internal static readonly SyntaxKind[] DocumentationEntryKinds = [
                                                                        .. SummaryDocumentationKinds,
                                                                        SyntaxKind.ExtensionBlockDeclaration
                                                                    ];

    /// <summary>
    /// Tag name for XML documentation summaries
    /// </summary>
    private const string SummaryTagName = "summary";

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Determines whether a line begins with an XML documentation comment marker
    /// (<see cref="DocumentationCommentUtilities.IsDocumentationLine"/>)
    /// </summary>
    /// <param name="lineText">Line text</param>
    /// <returns><see langword="true"/> if the line begins with exactly three slashes</returns>
    internal static bool IsDocumentationLine(string lineText)
    {
        return DocumentationCommentUtilities.IsDocumentationLine(lineText);
    }

    /// <summary>
    /// Gets the root of a syntax tree whose documentation comments are parsed. A tree whose documentation mode is
    /// <see cref="DocumentationMode.None"/> is parsed again from the same text with the mode
    /// <see cref="DocumentationMode.Parse"/>, so every span of the returned root is the span of the same text in the
    /// original tree. A rule whose subject is not a documentation comment uses it to decide in mode
    /// <see cref="DocumentationMode.None"/> exactly what it decides in mode <see cref="DocumentationMode.Parse"/>
    /// </summary>
    /// <param name="syntaxTree">Syntax tree</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The root of the tree, or of the tree parsed again with documentation comments</returns>
    internal static SyntaxNode GetRootWithParsedDocumentation(SyntaxTree syntaxTree, CancellationToken cancellationToken)
    {
        if (syntaxTree.Options is CSharpParseOptions parseOptions
            && parseOptions.DocumentationMode == DocumentationMode.None)
        {
            var sourceText = syntaxTree.GetText(cancellationToken);

            return CSharpSyntaxTree.ParseText(sourceText,
                                              parseOptions.WithDocumentationMode(DocumentationMode.Parse),
                                              syntaxTree.FilePath,
                                              cancellationToken)
                                   .GetRoot(cancellationToken);
        }

        return syntaxTree.GetRoot(cancellationToken);
    }

    /// <summary>
    /// Determines whether a documentation comment holds XML: any XML node other than text, such as an element, an empty
    /// element, an XML comment, a CDATA section, or a processing instruction. Character references are text
    /// </summary>
    /// <param name="documentationComment">Documentation comment</param>
    /// <returns><see langword="true"/> if the comment holds XML</returns>
    internal static bool HoldsXml(DocumentationCommentTriviaSyntax documentationComment)
    {
        return documentationComment.Content.Any(static node => node.IsKind(SyntaxKind.XmlText) == false);
    }

    /// <summary>
    /// Gets the <c>///</c> documentation comments that start behind code on their line and document a declaration
    /// (SHARED-DOC-004). A comment behind code that documents nothing stays there (FMT-DOC-003) and is not returned
    /// </summary>
    /// <param name="root">Syntax root whose documentation comments are parsed</param>
    /// <param name="sourceText">Source text of the root</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The documentation comment trivia in source order</returns>
    internal static ImmutableArray<SyntaxTrivia> GetDocumentationCommentsBehindCode(SyntaxNode root,
                                                                                    SourceText sourceText,
                                                                                    CancellationToken cancellationToken)
    {
        var builder = ImmutableArray.CreateBuilder<SyntaxTrivia>();

        foreach (var trivia in root.DescendantTrivia())
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia)
                && DocumentationCommentUtilities.IsWrittenBehindSource(trivia, sourceText)
                && DocumentingCommentUtilities.IsDocumentingComment(trivia, SyntaxTriviaUtilities.IsDocumentationCommentTrivia))
            {
                builder.Add(trivia);
            }
        }

        return builder.ToImmutable();
    }

    /// <summary>
    /// Determines whether the declaration requires documentation for this repository's fixed StyleCop settings
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns><see langword="true"/> if documentation is required</returns>
    internal static bool NeedsDocumentation(MemberDeclarationSyntax declaration)
    {
        return DeclarationModifierUtilities.IsExplicitInterfaceImplementation(declaration) == false;
    }

    /// <summary>
    /// Gets the preferred diagnostic location for the declaration
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns>Diagnostic location</returns>
    internal static Location GetDiagnosticLocation(MemberDeclarationSyntax declaration)
    {
        return declaration switch
               {
                   TypeDeclarationSyntax typeDeclaration => typeDeclaration.Identifier.GetLocation(),
                   EnumDeclarationSyntax enumDeclaration => enumDeclaration.Identifier.GetLocation(),
                   DelegateDeclarationSyntax delegateDeclaration => delegateDeclaration.Identifier.GetLocation(),
                   MethodDeclarationSyntax methodDeclaration => methodDeclaration.Identifier.GetLocation(),
                   ConstructorDeclarationSyntax constructorDeclaration => constructorDeclaration.Identifier.GetLocation(),
                   DestructorDeclarationSyntax destructorDeclaration => destructorDeclaration.Identifier.GetLocation(),
                   PropertyDeclarationSyntax propertyDeclaration => propertyDeclaration.Identifier.GetLocation(),
                   IndexerDeclarationSyntax indexerDeclaration => indexerDeclaration.ThisKeyword.GetLocation(),
                   FieldDeclarationSyntax fieldDeclaration => fieldDeclaration.Declaration.Variables[0].Identifier.GetLocation(),
                   EventDeclarationSyntax eventDeclaration => eventDeclaration.Identifier.GetLocation(),
                   EventFieldDeclarationSyntax eventFieldDeclaration => eventFieldDeclaration.Declaration.Variables[0].Identifier.GetLocation(),
                   OperatorDeclarationSyntax operatorDeclaration => operatorDeclaration.OperatorToken.GetLocation(),
                   ConversionOperatorDeclarationSyntax conversionOperatorDeclaration => conversionOperatorDeclaration.OperatorKeyword.GetLocation(),
                   _ => declaration.GetLocation()
               };
    }

    /// <summary>
    /// Gets the preferred diagnostic location for the enum member declaration
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns>Diagnostic location</returns>
    internal static Location GetDiagnosticLocation(EnumMemberDeclarationSyntax declaration)
    {
        return declaration.Identifier.GetLocation();
    }

    /// <summary>
    /// Determines whether the content of an XML element starts on the line on which its start tag starts, while its end tag
    /// starts on a later line. RH8307 judges the elements at the top level of a comment by it, and RH8310 the nested ones
    /// </summary>
    /// <param name="element">XML element</param>
    /// <param name="sourceText">Source text</param>
    /// <returns><see langword="true"/> if the element has this shape; an element that holds only white space never has it</returns>
    internal static bool IsContentHalfWrapped(XmlElementSyntax element, SourceText sourceText)
    {
        var startTagLine = sourceText.Lines.GetLineFromPosition(element.StartTag.Span.Start).LineNumber;

        return sourceText.Lines.GetLineFromPosition(element.EndTag.Span.Start).LineNumber != startTagLine
               && DocumentationCommentUtilities.GetContentSpan(element) is { } contentSpan
               && sourceText.Lines.GetLineFromPosition(contentSpan.Start).LineNumber == startTagLine;
    }

    /// <summary>
    /// Determines whether the XML node is empty
    /// </summary>
    /// <param name="node">XML node</param>
    /// <returns><see langword="true"/> if the node has no meaningful content</returns>
    internal static bool IsEmpty(XmlNodeSyntax node)
    {
        return node switch
               {
                   XmlEmptyElementSyntax => true,
                   XmlElementSyntax element => element.Content.Any(HasMeaningfulContent) == false,
                   _ => true
               };
    }

    /// <summary>
    /// Gets the declared parameters for a declaration
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns>Parameters</returns>
    internal static ImmutableArray<ParameterSyntax> GetParameters(MemberDeclarationSyntax declaration)
    {
        return declaration switch
               {
                   MethodDeclarationSyntax methodDeclaration => methodDeclaration.ParameterList.Parameters.ToImmutableArray(),
                   ConstructorDeclarationSyntax constructorDeclaration => constructorDeclaration.ParameterList.Parameters.ToImmutableArray(),
                   DelegateDeclarationSyntax delegateDeclaration => delegateDeclaration.ParameterList.Parameters.ToImmutableArray(),
                   IndexerDeclarationSyntax indexerDeclaration => indexerDeclaration.ParameterList.Parameters.ToImmutableArray(),
                   OperatorDeclarationSyntax operatorDeclaration => operatorDeclaration.ParameterList.Parameters.ToImmutableArray(),
                   ConversionOperatorDeclarationSyntax conversionOperatorDeclaration => conversionOperatorDeclaration.ParameterList.Parameters.ToImmutableArray(),
                   TypeDeclarationSyntax { ParameterList: not null } typeDeclaration => typeDeclaration.ParameterList.Parameters.ToImmutableArray(),
                   _ => []
               };
    }

    /// <summary>
    /// Gets the declared generic type parameters for a declaration
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns>Type parameters</returns>
    internal static ImmutableArray<TypeParameterSyntax> GetTypeParameters(MemberDeclarationSyntax declaration)
    {
        return declaration switch
               {
                   TypeDeclarationSyntax { TypeParameterList: not null } typeDeclaration => typeDeclaration.TypeParameterList.Parameters.ToImmutableArray(),
                   MethodDeclarationSyntax { TypeParameterList: not null } methodDeclaration => methodDeclaration.TypeParameterList.Parameters.ToImmutableArray(),
                   DelegateDeclarationSyntax { TypeParameterList: not null } delegateDeclaration => delegateDeclaration.TypeParameterList.Parameters.ToImmutableArray(),
                   _ => []
               };
    }

    /// <summary>
    /// Gets the names the <c>&lt;param&gt;</c> elements of a declaration are paired with, in order. The <c>value</c> of a
    /// <c>set</c> or <c>init</c> accessor is the last one (SHARED-DOC-021). A parameter without a name, such as
    /// <c>__arglist</c>, keeps its position and has no name an element could match
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns>Parameter names</returns>
    internal static ImmutableArray<string> GetDescribableParameterNames(MemberDeclarationSyntax declaration)
    {
        var names = GetParameters(declaration).Select(obj => obj.Identifier.IsKind(SyntaxKind.IdentifierToken) ? obj.Identifier.ValueText : null)
                                              .ToImmutableArray();

        var hasSetter = declaration is BasePropertyDeclarationSyntax { AccessorList: { } accessorList }
                        && accessorList.Accessors.Any(obj => obj.Kind() is SyntaxKind.SetAccessorDeclaration or SyntaxKind.InitAccessorDeclaration);

        return hasSetter ? names.Add("value") : names;
    }

    /// <summary>
    /// Gets the elements whose <c>name</c> attribute differs from the declared name in the same position, or whose
    /// position is after the last declared name (SHARED-DOC-015). An element without a name takes its position, but is
    /// not returned
    /// </summary>
    /// <param name="elements">Elements in source order</param>
    /// <param name="declaredNames">Declared names in source order</param>
    /// <returns>The elements that do not match</returns>
    internal static IEnumerable<XmlNodeSyntax> GetMismatchedElements(ImmutableArray<XmlNodeSyntax> elements, ImmutableArray<string> declaredNames)
    {
        for (var elementIndex = 0; elementIndex < elements.Length; elementIndex++)
        {
            var documentedName = GetNameAttributeValue(elements[elementIndex]);

            if (string.IsNullOrWhiteSpace(documentedName))
            {
                continue;
            }

            if (elementIndex >= declaredNames.Length
                || string.Equals(declaredNames[elementIndex], documentedName, StringComparison.Ordinal) == false)
            {
                yield return elements[elementIndex];
            }
        }
    }

    /// <summary>
    /// Gets the elements which have no <c>name</c> attribute or whose <c>name</c> attribute is empty or only white space
    /// (SHARED-DOC-016)
    /// </summary>
    /// <param name="elements">Elements in source order</param>
    /// <returns>The elements without a name</returns>
    internal static IEnumerable<XmlNodeSyntax> GetUnnamedElements(ImmutableArray<XmlNodeSyntax> elements)
    {
        return elements.Where(obj => string.IsNullOrWhiteSpace(GetNameAttributeValue(obj)));
    }

    /// <summary>
    /// Determines whether the declaration returns <see langword="void"/>
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns><see langword="true"/> if the return type is void</returns>
    internal static bool IsVoidReturnType(MemberDeclarationSyntax declaration)
    {
        var returnType = declaration switch
                         {
                             MethodDeclarationSyntax methodDeclaration => methodDeclaration.ReturnType,
                             DelegateDeclarationSyntax delegateDeclaration => delegateDeclaration.ReturnType,
                             OperatorDeclarationSyntax operatorDeclaration => operatorDeclaration.ReturnType,
                             ConversionOperatorDeclarationSyntax conversionOperatorDeclaration => conversionOperatorDeclaration.Type,
                             _ => null
                         };

        return returnType is PredefinedTypeSyntax predefinedType
               && predefinedType.Keyword.IsKind(SyntaxKind.VoidKeyword);
    }

    /// <summary>
    /// Determines whether the declaration returns a non-void value
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="returnType">Return type</param>
    /// <returns><see langword="true"/> if the declaration has a non-void return type</returns>
    internal static bool TryGetNonVoidReturnType(MemberDeclarationSyntax declaration, out TypeSyntax returnType)
    {
        returnType = declaration switch
                     {
                         MethodDeclarationSyntax methodDeclaration => methodDeclaration.ReturnType,
                         DelegateDeclarationSyntax delegateDeclaration => delegateDeclaration.ReturnType,
                         OperatorDeclarationSyntax operatorDeclaration => operatorDeclaration.ReturnType,
                         ConversionOperatorDeclarationSyntax conversionOperatorDeclaration => conversionOperatorDeclaration.Type,
                         _ => null
                     };

        return returnType != null
               && (returnType is not PredefinedTypeSyntax predefinedType || predefinedType.Keyword.IsKind(SyntaxKind.VoidKeyword) == false);
    }

    /// <summary>
    /// Determines whether an <c>&lt;inheritdoc/&gt;</c> tag has a cref attribute
    /// </summary>
    /// <param name="node">XML node</param>
    /// <returns><see langword="true"/> if a cref attribute exists</returns>
    internal static bool HasCrefAttribute(XmlNodeSyntax node)
    {
        return node switch
               {
                   XmlElementSyntax element => element.StartTag.Attributes.Any(SyntaxKind.XmlCrefAttribute),
                   XmlEmptyElementSyntax element => element.Attributes.Any(SyntaxKind.XmlCrefAttribute),
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether an <c>&lt;inheritdoc/&gt;</c> element has a cref attribute
    /// </summary>
    /// <param name="element">Expanded XML element</param>
    /// <returns><see langword="true"/> if a cref attribute exists</returns>
    internal static bool HasCrefAttribute(XElement element)
    {
        return element?.Attribute("cref") != null;
    }

    /// <summary>
    /// Gets the <c>name</c> attribute value from an XML node
    /// </summary>
    /// <param name="node">XML node</param>
    /// <returns>The attribute value, when present</returns>
    internal static string GetNameAttributeValue(XmlNodeSyntax node)
    {
        return node switch
               {
                   XmlElementSyntax element => GetNameAttributeValue(element.StartTag.Attributes),
                   XmlEmptyElementSyntax element => GetNameAttributeValue(element.Attributes),
                   _ => null
               };
    }

    /// <summary>
    /// Determines whether the declaration can inherit documentation. A field-like event that declares several events
    /// inherits only when every one of its events does, because one comment documents them all
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the declaration inherits or implements another declaration</returns>
    internal static bool CanInheritDocumentation(MemberDeclarationSyntax declaration,
                                                 SemanticModel semanticModel,
                                                 CancellationToken cancellationToken)
    {
        if (declaration is TypeDeclarationSyntax typeDeclaration)
        {
            return typeDeclaration.BaseList?.Types.Any() == true;
        }

        if (HasSyntaxLevelInheritance(declaration))
        {
            return true;
        }

        if (declaration is EventFieldDeclarationSyntax eventFieldDeclaration)
        {
            return eventFieldDeclaration.Declaration.Variables.All(variable => OverridesOrImplementsMember(semanticModel.GetDeclaredSymbol(variable,
                                                                                                                                           cancellationToken)));
        }

        var declaredSymbol = GetDeclaredSymbol(declaration, semanticModel, cancellationToken);

        return declaredSymbol switch
               {
                   IMethodSymbol { MethodKind: MethodKind.Constructor } constructorSymbol => HasMatchingBaseConstructor(constructorSymbol,
                                                                                                                        semanticModel.Compilation),
                   _ => OverridesOrImplementsMember(declaredSymbol)
               };
    }

    /// <summary>
    /// Determines whether the member symbol overrides a base member or implements an interface member. A partial member is
    /// judged as a whole: it implements an interface member when either of its parts does, because the compiler maps the
    /// interface member to one part only
    /// </summary>
    /// <param name="memberSymbol">Member symbol</param>
    /// <returns><see langword="true"/> if the method, property, or event overrides a base member or implements an interface member</returns>
    internal static bool OverridesOrImplementsMember(ISymbol memberSymbol)
    {
        return memberSymbol switch
               {
                   IMethodSymbol methodSymbol => methodSymbol.OverriddenMethod != null
                                                 || ImplementsInterfaceMember(methodSymbol,
                                                                              methodSymbol.PartialDefinitionPart
                                                                                  ?? methodSymbol.PartialImplementationPart),
                   IPropertySymbol propertySymbol => propertySymbol.OverriddenProperty != null
                                                     || ImplementsInterfaceMember(propertySymbol,
                                                                                  propertySymbol.PartialDefinitionPart
                                                                                      ?? propertySymbol.PartialImplementationPart),
                   IEventSymbol eventSymbol => eventSymbol.OverriddenEvent != null
                                               || ImplementsInterfaceMember(eventSymbol,
                                                                            eventSymbol.PartialDefinitionPart
                                                                                ?? eventSymbol.PartialImplementationPart),
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether the declaration already has the required documentation contract: a top-level summary or
    /// inheritdoc tag in the documentation it is judged by (SHARED-DOC-005)
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the declaration is documented sufficiently</returns>
    internal static bool HasRequiredDocumentation(MemberDeclarationSyntax declaration,
                                                  SemanticModel semanticModel,
                                                  CancellationToken cancellationToken)
    {
        // A partial type is documented by any of its parts, a part of a partial member by its own comment only
        if (DirectDocumentationSyntaxChecker.HasDocumentationComment(declaration) == false
            && PartialTypeDocumentation.Get(declaration, semanticModel, cancellationToken) == null)
        {
            return false;
        }

        var expandedDocumentation = XmlDocumentationExpander.GetExpandedDocumentation(declaration, semanticModel, cancellationToken);

        return XmlDocumentationExpander.HasInheritdoc(expandedDocumentation)
               || XmlDocumentationExpander.HasTag(expandedDocumentation, SummaryTagName);
    }

    /// <summary>
    /// Determines whether the compiler discards the documentation of a declaration with a documentation comment, because
    /// its XML is malformed (SHARED-DOC-025)
    /// </summary>
    /// <param name="declaration">Declaration with a documentation comment</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the documentation is discarded</returns>
    /// <remarks>
    /// The compiler may fail on the documentation of a union that <see cref="IsUnjudgedUnion"/> names, so the comments of
    /// such a union are expanded apart from the union
    /// </remarks>
    internal static bool IsDocumentationDiscarded(MemberDeclarationSyntax declaration,
                                                  SemanticModel semanticModel,
                                                  CancellationToken cancellationToken)
    {
        var expandedDocumentation = IsUnjudgedUnion(declaration, semanticModel, cancellationToken)
                                        ? XmlDocumentationExpander.GetOwnDocumentation([declaration], semanticModel, cancellationToken)[0]
                                        : XmlDocumentationExpander.GetExpandedDocumentation(declaration, semanticModel, cancellationToken);

        return expandedDocumentation == null;
    }

    /// <summary>
    /// Determines whether the declaration is a union whose documentation is not judged (SHARED-DOC-019): one of its
    /// documentation comments holds a <c>param</c> or <c>paramref</c> element at any depth, in any letter case, or the
    /// compiler's expansion of its documentation fails. A union declared more than once is judged as a whole: every
    /// declaration is refused when the documentation of any one declaration holds such an element, whatever modifiers the
    /// declarations carry, because the compiler joins the documentation of every declaration of the union's symbol, and
    /// the expansion is the joined one of that symbol. A union's case types have no names such an element could refer
    /// to, so the rules that use the requirement leave the union to be corrected by hand; a failed expansion leaves the
    /// union unjudged instead of failing the rule
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the declaration is a union whose documentation is not judged</returns>
    internal static bool IsUnjudgedUnion(MemberDeclarationSyntax declaration, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        if (declaration.IsKind(SyntaxKind.UnionDeclaration) == false)
        {
            return false;
        }

        if (HasParameterElement(declaration))
        {
            return true;
        }

        if (semanticModel.GetDeclaredSymbol(declaration, cancellationToken) is { } unionSymbol
            && unionSymbol.DeclaringSyntaxReferences
                          .Select(obj => obj.GetSyntax(cancellationToken))
                          .Any(obj => obj != declaration && HasParameterElement(obj)))
        {
            return true;
        }

        return XmlDocumentationExpander.CanExpandDocumentation(declaration, semanticModel, cancellationToken) == false;
    }

    /// <summary>
    /// Determines whether the declaration belongs to the requested accessibility group. A partial type belongs to the group
    /// that the modifiers of all its parts decide together (SHARED-DOC-002)
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="accessibilityGroup">Accessibility group</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the declaration matches the requested group</returns>
    internal static bool MatchesAccessibilityGroup(MemberDeclarationSyntax declaration,
                                                   DocumentationAccessibilityGroup accessibilityGroup,
                                                   SemanticModel semanticModel,
                                                   CancellationToken cancellationToken)
    {
        if (accessibilityGroup == DocumentationAccessibilityGroup.Any)
        {
            return true;
        }

        var isPrivate = PartialTypeDocumentation.Get(declaration, semanticModel, cancellationToken)?.IsPrivate
                            ?? IsPurePrivateDeclaration(declaration, declaration.Modifiers);

        return isPrivate == (accessibilityGroup == DocumentationAccessibilityGroup.Private);
    }

    /// <summary>
    /// Determines whether the enum member belongs to the requested accessibility group
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="accessibilityGroup">Accessibility group</param>
    /// <param name="semanticModel">Semantic model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns><see langword="true"/> if the declaration matches the requested group</returns>
    internal static bool MatchesAccessibilityGroup(EnumMemberDeclarationSyntax declaration,
                                                   DocumentationAccessibilityGroup accessibilityGroup,
                                                   SemanticModel semanticModel,
                                                   CancellationToken cancellationToken)
    {
        return declaration.Parent is EnumDeclarationSyntax enumDeclaration
               && MatchesAccessibilityGroup(enumDeclaration, accessibilityGroup, semanticModel, cancellationToken);
    }

    /// <summary>
    /// Determines whether the declaration belongs to the private documentation group: a static constructor always does, every
    /// other declaration when its accessibility, declared or by default, is purely <c>private</c>
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <param name="modifiers">Modifiers of the declaration, for a partial type those of all its parts</param>
    /// <returns><see langword="true"/> if the declaration belongs to the private documentation group</returns>
    internal static bool IsPurePrivateDeclaration(MemberDeclarationSyntax declaration, SyntaxTokenList modifiers)
    {
        // No code can call a static constructor, so neither its container nor a modifier C# rejects gives it an accessibility
        if (declaration is ConstructorDeclarationSyntax
            && modifiers.Any(SyntaxKind.StaticKeyword))
        {
            return true;
        }

        var hasPrivateModifier = modifiers.Any(SyntaxKind.PrivateKeyword);
        var hasNonPrivateModifier = modifiers.Any(SyntaxKind.PublicKeyword)
                                    || modifiers.Any(SyntaxKind.InternalKeyword)
                                    || modifiers.Any(SyntaxKind.ProtectedKeyword)
                                    || modifiers.Any(SyntaxKind.FileKeyword);

        if (hasPrivateModifier || hasNonPrivateModifier)
        {
            return hasPrivateModifier
                   && hasNonPrivateModifier == false;
        }

        return DeclarationModifierUtilities.GetDefaultAccessibility(declaration) == Accessibility.Private;
    }

    /// <summary>
    /// Determines whether inheritance can be identified from syntax only
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns><see langword="true"/> if syntax indicates an inheriting member</returns>
    private static bool HasSyntaxLevelInheritance(MemberDeclarationSyntax declaration)
    {
        return declaration switch
               {
                   MethodDeclarationSyntax methodDeclaration => methodDeclaration.Modifiers.Any(SyntaxKind.OverrideKeyword)
                                                                || methodDeclaration.ExplicitInterfaceSpecifier != null,
                   PropertyDeclarationSyntax propertyDeclaration => propertyDeclaration.Modifiers.Any(SyntaxKind.OverrideKeyword)
                                                                    || propertyDeclaration.ExplicitInterfaceSpecifier != null,
                   IndexerDeclarationSyntax indexerDeclaration => indexerDeclaration.Modifiers.Any(SyntaxKind.OverrideKeyword)
                                                                  || indexerDeclaration.ExplicitInterfaceSpecifier != null,
                   EventDeclarationSyntax eventDeclaration => eventDeclaration.Modifiers.Any(SyntaxKind.OverrideKeyword)
                                                              || eventDeclaration.ExplicitInterfaceSpecifier != null,
                   _ => false
               };
    }

    /// <summary>
    /// Determines whether a member, or the other part of a partial member, implements an interface member
    /// </summary>
    /// <param name="memberSymbol">Member symbol</param>
    /// <param name="otherPartSymbol">Symbol of the other part of a partial member, or <see langword="null"/></param>
    /// <returns><see langword="true"/> if the member or its other part implements an interface member</returns>
    private static bool ImplementsInterfaceMember(ISymbol memberSymbol, ISymbol otherPartSymbol)
    {
        return InterfaceImplementationUtilities.GetImplementedInterfaceName(memberSymbol).Length != 0
               || (otherPartSymbol != null
                   && InterfaceImplementationUtilities.GetImplementedInterfaceName(otherPartSymbol).Length != 0);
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
    /// Determines whether the XML node contributes meaningful documentation content
    /// </summary>
    /// <param name="node">XML node</param>
    /// <returns><see langword="true"/> if the node contains meaningful content</returns>
    private static bool HasMeaningfulContent(XmlNodeSyntax node)
    {
        return node switch
               {
                   XmlTextSyntax textSyntax => textSyntax.TextTokens.Any(obj => string.IsNullOrWhiteSpace(obj.ValueText) == false),
                   XmlElementSyntax or XmlEmptyElementSyntax or XmlCDataSectionSyntax => true,
                   _ => string.IsNullOrWhiteSpace(node.ToString()) == false
               };
    }

    /// <summary>
    /// Determines whether a documentation comment of the declaration holds a <c>param</c> or <c>paramref</c> element at
    /// any depth, with the tag name in any letter case and without a namespace prefix it may carry
    /// </summary>
    /// <param name="declaration">Declaration</param>
    /// <returns><see langword="true"/> if a parameter element is written in the declaration's documentation</returns>
    /// <remarks>
    /// <see cref="DirectDocumentationSyntaxChecker.GetTagsIncludingNested"/> returns a match whenever the comment holds
    /// the tag at any depth, so it is the tag lookup used here
    /// </remarks>
    private static bool HasParameterElement(SyntaxNode declaration)
    {
        return DirectDocumentationSyntaxChecker.GetDocumentationComments(declaration)
                                               .Any(obj => DirectDocumentationSyntaxChecker.GetTagsIncludingNested(obj, "param").Length > 0
                                                           || DirectDocumentationSyntaxChecker.GetTagsIncludingNested(obj, "paramref").Length > 0);
    }

    /// <summary>
    /// Gets the <c>name</c> attribute value from an attribute list
    /// </summary>
    /// <param name="attributes">Attributes</param>
    /// <returns>The attribute value, when present</returns>
    private static string GetNameAttributeValue(SyntaxList<XmlAttributeSyntax> attributes)
    {
        return attributes.OfType<XmlNameAttributeSyntax>()
                         .FirstOrDefault(obj => string.Equals(obj.Name.LocalName.ValueText, "name", StringComparison.OrdinalIgnoreCase))
                         ?.Identifier
                         .Identifier
                         .ValueText;
    }

    /// <summary>
    /// Determines whether the base type has an instance constructor that is accessible within the constructor's type and has
    /// the constructor's signature
    /// </summary>
    /// <param name="constructorSymbol">Constructor symbol</param>
    /// <param name="compilation">Compilation, which decides the accessibility</param>
    /// <returns><see langword="true"/> if a matching base constructor exists</returns>
    private static bool HasMatchingBaseConstructor(IMethodSymbol constructorSymbol, Compilation compilation)
    {
        var declaringType = constructorSymbol.ContainingType;

        return declaringType?.BaseType?.InstanceConstructors.Any(baseConstructor => ConstructorSignatureUtilities.HaveSameSignature(constructorSymbol,
                                                                                                                                    baseConstructor)
                                                                                    && compilation.IsSymbolAccessibleWithin(baseConstructor,
                                                                                                                            declaringType)) == true;
    }

    #endregion // Methods
}