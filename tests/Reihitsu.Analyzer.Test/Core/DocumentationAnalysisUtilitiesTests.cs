using System.Linq;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Core;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Core;

/// <summary>
/// Unit tests for <see cref="DocumentationAnalysisUtilities"/>
/// </summary>
[TestClass]
public class DocumentationAnalysisUtilitiesTests
{
    #region Tests

    /// <summary>
    /// Verifies that a summary at the top level documents a member
    /// </summary>
    [TestMethod]
    public void HasRequiredDocumentationReturnsTrueForMemberWithDirectSummary()
    {
        const string source = """
                              class Sample
                              {
                                  /// <summary>Summary</summary>
                                  public void Execute()
                                  {
                                  }
                              }
                              """;

        var (declaration, semanticModel) = GetSingleMethodDeclaration(source);
        var hasRequiredDocumentation = DocumentationAnalysisUtilities.HasRequiredDocumentation(declaration,
                                                                                               semanticModel,
                                                                                               CancellationToken.None);

        Assert.IsTrue(hasRequiredDocumentation);
    }

    /// <summary>
    /// Verifies that a summary nested inside another documentation element does not document the member
    /// </summary>
    [TestMethod]
    public void HasRequiredDocumentationReturnsFalseForMemberWithNestedSummary()
    {
        const string source = """
                              class Sample
                              {
                                  /// <remarks><summary>Nested summary</summary></remarks>
                                  public void Execute()
                                  {
                                  }
                              }
                              """;

        var (declaration, semanticModel) = GetSingleMethodDeclaration(source);
        var hasRequiredDocumentation = DocumentationAnalysisUtilities.HasRequiredDocumentation(declaration,
                                                                                               semanticModel,
                                                                                               CancellationToken.None);

        Assert.IsFalse(hasRequiredDocumentation);
    }

    /// <summary>
    /// Verifies that inheritdoc nested inside another documentation element does not document a member
    /// </summary>
    [TestMethod]
    public void HasRequiredDocumentationReturnsFalseForMemberWithNestedInheritdoc()
    {
        const string source = """
                              class Sample
                              {
                                  /// <remarks><inheritdoc/></remarks>
                                  public void Execute()
                                  {
                                  }
                              }
                              """;

        var (declaration, semanticModel) = GetSingleMethodDeclaration(source);
        var hasRequiredDocumentation = DocumentationAnalysisUtilities.HasRequiredDocumentation(declaration,
                                                                                               semanticModel,
                                                                                               CancellationToken.None);

        Assert.IsFalse(hasRequiredDocumentation);
    }

    /// <summary>
    /// Verifies that inheritdoc at the top level documents a member
    /// </summary>
    [TestMethod]
    public void HasRequiredDocumentationReturnsTrueForMemberWithDirectInheritdoc()
    {
        const string source = """
                              class Sample
                              {
                                  /// <inheritdoc/>
                                  public void Execute()
                                  {
                                  }
                              }
                              """;

        var (declaration, semanticModel) = GetSingleMethodDeclaration(source);
        var hasRequiredDocumentation = DocumentationAnalysisUtilities.HasRequiredDocumentation(declaration,
                                                                                               semanticModel,
                                                                                               CancellationToken.None);

        Assert.IsTrue(hasRequiredDocumentation);
    }

    /// <summary>
    /// Verifies that a summary at the top level documents an enum member
    /// </summary>
    [TestMethod]
    public void HasRequiredDocumentationReturnsTrueForEnumMemberWithDirectSummary()
    {
        const string source = """
                              enum Sample
                              {
                                  /// <summary>Summary</summary>
                                  FirstValue
                              }
                              """;

        var (declaration, semanticModel) = GetSingleEnumMemberDeclaration(source);
        var hasRequiredDocumentation = DocumentationAnalysisUtilities.HasRequiredDocumentation(declaration,
                                                                                               semanticModel,
                                                                                               CancellationToken.None);

        Assert.IsTrue(hasRequiredDocumentation);
    }

    /// <summary>
    /// Verifies that inheritdoc at the top level documents an enum member
    /// </summary>
    [TestMethod]
    public void HasRequiredDocumentationReturnsTrueForEnumMemberWithDirectInheritdoc()
    {
        const string source = """
                              enum Sample
                              {
                                  /// <inheritdoc/>
                                  FirstValue
                              }
                              """;

        var (declaration, semanticModel) = GetSingleEnumMemberDeclaration(source);
        var hasRequiredDocumentation = DocumentationAnalysisUtilities.HasRequiredDocumentation(declaration,
                                                                                               semanticModel,
                                                                                               CancellationToken.None);

        Assert.IsTrue(hasRequiredDocumentation);
    }

    /// <summary>
    /// Verifies that a summary nested inside another documentation element does not document an enum member
    /// </summary>
    [TestMethod]
    public void HasRequiredDocumentationReturnsFalseForEnumMemberWithNestedSummary()
    {
        const string source = """
                              enum Sample
                              {
                                  /// <remarks><summary>Nested summary</summary></remarks>
                                  FirstValue
                              }
                              """;

        var (declaration, semanticModel) = GetSingleEnumMemberDeclaration(source);
        var hasRequiredDocumentation = DocumentationAnalysisUtilities.HasRequiredDocumentation(declaration,
                                                                                               semanticModel,
                                                                                               CancellationToken.None);

        Assert.IsFalse(hasRequiredDocumentation);
    }

    /// <summary>
    /// Verifies that inheritdoc nested inside another documentation element does not document an enum member
    /// </summary>
    [TestMethod]
    public void HasRequiredDocumentationReturnsFalseForEnumMemberWithNestedInheritdoc()
    {
        const string source = """
                              enum Sample
                              {
                                  /// <remarks><inheritdoc/></remarks>
                                  FirstValue
                              }
                              """;

        var (declaration, semanticModel) = GetSingleEnumMemberDeclaration(source);
        var hasRequiredDocumentation = DocumentationAnalysisUtilities.HasRequiredDocumentation(declaration,
                                                                                               semanticModel,
                                                                                               CancellationToken.None);

        Assert.IsFalse(hasRequiredDocumentation);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the single method declaration from the provided source
    /// </summary>
    /// <param name="source">Source text</param>
    /// <returns>The method declaration and the semantic model of its tree</returns>
    private static (MethodDeclarationSyntax Declaration, SemanticModel SemanticModel) GetSingleMethodDeclaration(string source)
    {
        return GetSingleDeclaration<MethodDeclarationSyntax>(source);
    }

    /// <summary>
    /// Gets the single enum member declaration from the provided source
    /// </summary>
    /// <param name="source">Source text</param>
    /// <returns>The enum member declaration and the semantic model of its tree</returns>
    private static (EnumMemberDeclarationSyntax Declaration, SemanticModel SemanticModel) GetSingleEnumMemberDeclaration(string source)
    {
        return GetSingleDeclaration<EnumMemberDeclarationSyntax>(source);
    }

    /// <summary>
    /// Compiles the provided source and gets its single declaration of a kind
    /// </summary>
    /// <typeparam name="TDeclaration">Type of the declaration</typeparam>
    /// <param name="source">Source text</param>
    /// <returns>The declaration and the semantic model of its tree</returns>
    private static (TDeclaration Declaration, SemanticModel SemanticModel) GetSingleDeclaration<TDeclaration>(string source)
        where TDeclaration : MemberDeclarationSyntax
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(source);
        var compilation = CSharpCompilation.Create("TestAssembly", [syntaxTree], HostMetadataReferences.Create());
        var declaration = syntaxTree.GetRoot()
                                    .DescendantNodes()
                                    .OfType<TDeclaration>()
                                    .Single();

        return (declaration, compilation.GetSemanticModel(syntaxTree));
    }

    #endregion // Methods
}