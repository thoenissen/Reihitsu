using System.Linq;
using System.Threading;
using System.Xml.Linq;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Core;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Core;

/// <summary>
/// Unit tests for <see cref="XmlDocumentationExpander"/>
/// </summary>
[TestClass]
public class XmlDocumentationExpanderTests
{
    #region Tests

    /// <summary>
    /// Verifies that a direct full element in another letter case is not matched
    /// </summary>
    [TestMethod]
    public void HasTagReturnsFalseForDirectFullElementInAnotherLetterCase()
    {
        var expandedDocumentation = GetExpandedDocumentation("<SuMmArY>Summary.</SuMmArY>");

        Assert.IsFalse(XmlDocumentationExpander.HasTag(expandedDocumentation, "summary"));
    }

    /// <summary>
    /// Verifies that direct empty elements are matched
    /// </summary>
    [TestMethod]
    public void HasTagReturnsTrueForDirectEmptyElement()
    {
        var expandedDocumentation = GetExpandedDocumentation("<inheritdoc/>");

        Assert.IsTrue(XmlDocumentationExpander.HasTag(expandedDocumentation, "inheritdoc"));
    }

    /// <summary>
    /// Verifies that nested full elements do not satisfy declaration-level tag queries
    /// </summary>
    [TestMethod]
    public void HasTagReturnsFalseForNestedFullElement()
    {
        var expandedDocumentation = GetExpandedDocumentation("<remarks><summary>Nested.</summary></remarks>");

        Assert.IsFalse(XmlDocumentationExpander.HasTag(expandedDocumentation, "summary"));
    }

    /// <summary>
    /// Verifies that nested empty elements do not satisfy declaration-level tag queries
    /// </summary>
    [TestMethod]
    public void HasTagReturnsFalseForNestedEmptyElement()
    {
        var expandedDocumentation = GetExpandedDocumentation("<remarks><inheritdoc/></remarks>");

        Assert.IsFalse(XmlDocumentationExpander.HasTag(expandedDocumentation, "inheritdoc"));
    }

    /// <summary>
    /// Verifies that expanded top-level elements remain eligible
    /// </summary>
    [TestMethod]
    public void HasTagReturnsTrueForExpandedTopLevelElement()
    {
        var expandedDocumentation = XElement.Parse("<member><summary>Expanded summary.</summary></member>");

        Assert.IsTrue(XmlDocumentationExpander.HasTag(expandedDocumentation, "summary"));
    }

    /// <summary>
    /// Verifies that expanded nested elements remain ineligible
    /// </summary>
    [TestMethod]
    public void HasTagReturnsFalseForExpandedNestedElement()
    {
        var expandedDocumentation = XElement.Parse("<member><remarks><summary>Nested.</summary></remarks></member>");

        Assert.IsFalse(XmlDocumentationExpander.HasTag(expandedDocumentation, "summary"));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the documentation the compiler writes for a class whose documentation comment contains the provided XML
    /// </summary>
    /// <param name="xml">XML content</param>
    /// <returns>The expanded documentation</returns>
    private static XElement GetExpandedDocumentation(string xml)
    {
        var source = $$"""
                       /// {{xml}}
                       class Sample
                       {
                       }
                       """;
        var syntaxTree = CSharpSyntaxTree.ParseText(source);
        var compilation = CSharpCompilation.Create("TestAssembly", [syntaxTree], HostMetadataReferences.Create());
        var declaration = syntaxTree.GetRoot()
                                    .DescendantNodes()
                                    .OfType<ClassDeclarationSyntax>()
                                    .Single();
        var expandedDocumentation = XmlDocumentationExpander.GetExpandedDocumentation(declaration,
                                                                                      compilation.GetSemanticModel(syntaxTree),
                                                                                      CancellationToken.None);

        Assert.IsNotNull(expandedDocumentation);

        return expandedDocumentation;
    }

    #endregion // Methods
}