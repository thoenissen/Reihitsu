using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Reihitsu.Core.Test;

/// <summary>
/// Contains unit tests for <see cref="RegionDirectiveUtilities"/>
/// </summary>
[TestClass]
public class RegionDirectiveUtilitiesTests
{
    #region Constants

    /// <summary>
    /// Region-heavy source used by the region utility tests
    /// </summary>
    private const string RegionSource = """
                                        internal class Sample
                                        {
                                            #region Outer
                                            private void First()
                                            {
                                            }

                                            #region Inner
                                            private void Second()
                                            {
                                            }
                                            #endregion // Inner
                                            #endregion // Outer

                                            private void Body()
                                            {
                                                #region InBody
                                                var value = 0;
                                                #endregion // InBody
                                            }

                                            private class Nested
                                            {
                                                #region NestedType
                                                private void Third()
                                                {
                                                }
                                                #endregion // NestedType
                                            }
                                        }
                                        """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies that region descriptions are normalized consistently
    /// </summary>
    [TestMethod]
    public void DescriptionHelpersReturnTrimmedDescriptions()
    {
        var regionDirective = (RegionDirectiveTriviaSyntax)GetDirectiveTrivia(RegionSource, SyntaxKind.RegionDirectiveTrivia, "Outer").GetStructure();
        var endRegionDirective = (EndRegionDirectiveTriviaSyntax)GetDirectiveTrivia(RegionSource,
                                                                                    SyntaxKind.EndRegionDirectiveTrivia,
                                                                                    "Outer").GetStructure();

        Assert.AreEqual("Outer", RegionDirectiveUtilities.GetRegionDescription(regionDirective));
        Assert.AreEqual("Outer", RegionDirectiveUtilities.GetEndRegionDescription(endRegionDirective));
    }

    /// <summary>
    /// Verifies that a region between the members of a type is not inside an element and that a region in a method body is
    /// </summary>
    [TestMethod]
    public void IsInsideElementOrTopLevelStatementDistinguishesTypeAndMethodBodyRegions()
    {
        var typeRegion = GetDirectiveTrivia(RegionSource, SyntaxKind.RegionDirectiveTrivia, "Outer");
        var bodyRegion = GetDirectiveTrivia(RegionSource, SyntaxKind.RegionDirectiveTrivia, "InBody");

        Assert.IsFalse(RegionDirectiveUtilities.IsInsideElementOrTopLevelStatement(typeRegion));
        Assert.IsTrue(RegionDirectiveUtilities.IsInsideElementOrTopLevelStatement(bodyRegion));
    }

    /// <summary>
    /// Verifies that only top-level regions owned by the current type are returned
    /// </summary>
    [TestMethod]
    public void GetTopLevelRegionsReturnsOnlyOuterRegionsOwnedByTheType()
    {
        var syntaxRoot = CoreSyntaxTestHelper.ParseCompilationUnit(RegionSource);
        var typeDeclaration = syntaxRoot.DescendantNodes()
                                        .OfType<ClassDeclarationSyntax>()
                                        .Single(obj => obj.Identifier.ValueText == "Sample" && obj.Parent is CompilationUnitSyntax);

        var regions = RegionDirectiveUtilities.GetTopLevelRegions(typeDeclaration);

        Assert.HasCount(1, regions);
        Assert.AreEqual("Outer", RegionDirectiveUtilities.GetRegionDescription((RegionDirectiveTriviaSyntax)regions[0].Region.GetStructure()));
    }

    /// <summary>
    /// Verifies that the regions of a nested enum belong to the enum and are not top-level regions of the type that holds
    /// it
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public void GetTopLevelRegionsExcludesTheRegionsOfANestedEnum()
    {
        var syntaxRoot = CoreSyntaxTestHelper.ParseCompilationUnit("""
                                                                   internal class Sample
                                                                   {
                                                                       #region Values
                                                                       private int _a;
                                                                       #endregion // Values

                                                                       private enum Kind
                                                                       {
                                                                           #region Values
                                                                           A,
                                                                           #endregion // Values

                                                                           #region Others
                                                                           B,
                                                                           #endregion // Others
                                                                       }
                                                                   }
                                                                   """);
        var typeDeclaration = syntaxRoot.DescendantNodes()
                                        .OfType<ClassDeclarationSyntax>()
                                        .Single();

        var regions = RegionDirectiveUtilities.GetTopLevelRegions(typeDeclaration);

        Assert.HasCount(1, regions);
        Assert.IsLessThan(typeDeclaration.Members[0].SpanStart, regions[0].Region.SpanStart);
        Assert.AreEqual("Values", RegionDirectiveUtilities.GetRegionDescription((RegionDirectiveTriviaSyntax)regions[0].Region.GetStructure()));
    }

    /// <summary>
    /// Verifies that the regions among the members of a nested extension block belong to the block and are not top-level
    /// regions of the type that holds it, while a region of the type around the whole block is one
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public void GetTopLevelRegionsExcludesTheRegionsOfANestedExtensionBlock()
    {
        var syntaxRoot = CoreSyntaxTestHelper.ParseCompilationUnit("""
                                                                   internal static class Sample
                                                                   {
                                                                       #region Methods
                                                                       public static int Zero() => 0;
                                                                       #endregion // Methods

                                                                       #region Extensions
                                                                       extension(int value)
                                                                       {
                                                                           #region Methods
                                                                           public int Twice() => value * 2;
                                                                           #endregion // Methods
                                                                       }
                                                                       #endregion // Extensions
                                                                   }
                                                                   """);
        var typeDeclaration = syntaxRoot.DescendantNodes()
                                        .OfType<ClassDeclarationSyntax>()
                                        .Single();
        var extensionBlock = syntaxRoot.DescendantNodes()
                                       .OfType<ExtensionBlockDeclarationSyntax>()
                                       .Single();

        var regions = RegionDirectiveUtilities.GetTopLevelRegions(typeDeclaration);
        var descriptions = regions.Select(obj => RegionDirectiveUtilities.GetRegionDescription((RegionDirectiveTriviaSyntax)obj.Region.GetStructure()))
                                  .OrderBy(obj => obj, System.StringComparer.Ordinal)
                                  .ToList();

        Assert.IsEmpty(syntaxRoot.GetDiagnostics());
        Assert.HasCount(2, regions);
        Assert.AreEqual("Extensions", descriptions[0]);
        Assert.AreEqual("Methods", descriptions[1]);
        Assert.DoesNotContain(obj => extensionBlock.Span.Contains(obj.Region.SpanStart), regions);
    }

    /// <summary>
    /// Verifies that a region directive among the members of a nested extension block belongs to the block, and a region
    /// directive in the leading trivia of the block's <c>extension</c> keyword belongs to the type that holds the block
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public void GetOwningTypeDeclarationReturnsTheExtensionBlockForARegionAmongItsMembers()
    {
        var syntaxRoot = CoreSyntaxTestHelper.ParseCompilationUnit("""
                                                                   internal static class Sample
                                                                   {
                                                                       #region Extensions
                                                                       extension(int value)
                                                                       {
                                                                           #region Methods
                                                                           public int Twice() => value * 2;
                                                                           #endregion // Methods
                                                                       }
                                                                       #endregion // Extensions
                                                                   }
                                                                   """);
        var typeDeclaration = syntaxRoot.DescendantNodes()
                                        .OfType<ClassDeclarationSyntax>()
                                        .Single();
        var extensionBlock = syntaxRoot.DescendantNodes()
                                       .OfType<ExtensionBlockDeclarationSyntax>()
                                       .Single();
        var regionDirectives = syntaxRoot.DescendantTrivia()
                                         .Where(obj => obj.IsKind(SyntaxKind.RegionDirectiveTrivia))
                                         .ToList();

        Assert.HasCount(2, regionDirectives);
        Assert.AreSame(typeDeclaration, RegionDirectiveUtilities.GetOwningTypeDeclaration(regionDirectives[0]));
        Assert.AreSame(extensionBlock, RegionDirectiveUtilities.GetOwningTypeDeclaration(regionDirectives[1]));
    }

    /// <summary>
    /// Verifies that a matched inner pair is not promoted to a top-level pair when its outer opening is unmatched
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-006")]
    public void GetTopLevelRegionsDoesNotPromoteInnerPairWithinUnmatchedOuterRegion()
    {
        var syntaxRoot = CoreSyntaxTestHelper.ParseCompilationUnit("""
                                                                   internal class Sample
                                                                   {
                                                                       #region Outer
                                                                       #region Inner
                                                                       #endregion // Inner
                                                                   }
                                                                   """);
        var typeDeclaration = syntaxRoot.DescendantNodes()
                                        .OfType<ClassDeclarationSyntax>()
                                        .Single();

        var allPairs = RegionDirectiveUtilities.GetRegionPairs(typeDeclaration, includeDirective: null);
        var topLevelPairs = RegionDirectiveUtilities.GetTopLevelRegions(typeDeclaration);

        Assert.HasCount(1, allPairs);
        Assert.AreEqual("Inner", RegionDirectiveUtilities.GetRegionDescription((RegionDirectiveTriviaSyntax)allPairs[0].Region.GetStructure()));
        Assert.IsEmpty(topLevelPairs);
    }

    /// <summary>
    /// Verifies that a member inside a top-level region is recognized as lying within a region
    /// </summary>
    [TestMethod]
    public void IsWithinRegionRecognizesAMemberInsideATopLevelRegion()
    {
        var syntaxRoot = CoreSyntaxTestHelper.ParseCompilationUnit(RegionSource);
        var typeDeclaration = syntaxRoot.DescendantNodes()
                                        .OfType<ClassDeclarationSyntax>()
                                        .Single(obj => obj.Identifier.ValueText == "Sample" && obj.Parent is CompilationUnitSyntax);
        var secondMethod = typeDeclaration.Members.OfType<MethodDeclarationSyntax>().Single(obj => obj.Identifier.ValueText == "Second");
        var regions = RegionDirectiveUtilities.GetTopLevelRegions(typeDeclaration);

        Assert.IsTrue(RegionDirectiveUtilities.IsWithinRegion(secondMethod, regions));
    }

    /// <summary>
    /// Verifies that matching region directives can be located in nested region structures
    /// </summary>
    [TestMethod]
    public void TryFindMatchingDirectiveFindsMatchingNestedRegion()
    {
        var syntaxRoot = CoreSyntaxTestHelper.ParseCompilationUnit(RegionSource);
        var endRegionDirective = GetDirectiveTrivia(syntaxRoot, SyntaxKind.EndRegionDirectiveTrivia, "Inner");

        var result = RegionDirectiveUtilities.TryFindMatchingDirective(syntaxRoot, endRegionDirective, out var matchingDirective);

        Assert.IsTrue(result);
        Assert.AreEqual("Inner", RegionDirectiveUtilities.GetRegionDescription((RegionDirectiveTriviaSyntax)matchingDirective.GetStructure()));
    }

    /// <summary>
    /// Verifies that sequential lookups resolve independently, guarding against shared search state
    /// </summary>
    [TestMethod]
    public void TryFindMatchingDirectiveResolvesSequentialLookupsIndependently()
    {
        var syntaxRoot = CoreSyntaxTestHelper.ParseCompilationUnit(RegionSource);
        var innerEndRegion = GetDirectiveTrivia(syntaxRoot, SyntaxKind.EndRegionDirectiveTrivia, "Inner");
        var outerEndRegion = GetDirectiveTrivia(syntaxRoot, SyntaxKind.EndRegionDirectiveTrivia, "Outer");

        var innerResult = RegionDirectiveUtilities.TryFindMatchingDirective(syntaxRoot, innerEndRegion, out var innerMatch);
        var outerResult = RegionDirectiveUtilities.TryFindMatchingDirective(syntaxRoot, outerEndRegion, out var outerMatch);

        Assert.IsTrue(innerResult);
        Assert.IsTrue(outerResult);
        Assert.AreEqual("Inner", RegionDirectiveUtilities.GetRegionDescription((RegionDirectiveTriviaSyntax)innerMatch.GetStructure()));
        Assert.AreEqual("Outer", RegionDirectiveUtilities.GetRegionDescription((RegionDirectiveTriviaSyntax)outerMatch.GetStructure()));
    }

    /// <summary>
    /// Verifies that the shared pair enumerator uses LIFO matching, returns pairs in closing traversal order,
    /// includes inactive directives, and omits unmatched directives
    /// </summary>
    [TestMethod]
    public void GetRegionPairsReturnsMatchedPairsInClosingTraversalOrder()
    {
        var syntaxRoot = CoreSyntaxTestHelper.ParseCompilationUnit("""
                                                                   #endregion // OrphanEnd

                                                                   #region First
                                                                   #endregion // First

                                                                   #region Outer
                                                                   #region Inner
                                                                   #endregion // Inner
                                                                   #endregion // Outer

                                                                   #if false
                                                                   #region Inactive
                                                                   #endregion // Inactive
                                                                   #endif

                                                                   #region OrphanStart
                                                                   """);

        var pairs = RegionDirectiveUtilities.GetRegionPairs(syntaxRoot, includeDirective: null);
        var descriptions = pairs.Select(pair => $"{GetDescription(pair.Region)}->{GetDescription(pair.EndRegion)}")
                                .ToArray();

        Assert.AreSequenceEqual([
                                    "First->First",
                                    "Inner->Inner",
                                    "Outer->Outer",
                                    "Inactive->Inactive"
                                ],
                                descriptions);
    }

    /// <summary>
    /// Verifies that directive inclusion is evaluated before LIFO pairing rather than filtering completed pairs
    /// </summary>
    [TestMethod]
    public void GetRegionPairsAppliesInclusionBeforePairing()
    {
        var syntaxRoot = CoreSyntaxTestHelper.ParseCompilationUnit("""
                                                                   #region Outer
                                                                   #region Excluded
                                                                   #endregion // FirstIncludedEnd
                                                                   #endregion // Outer
                                                                   """);

        var pairs = RegionDirectiveUtilities.GetRegionPairs(syntaxRoot,
                                                            directive => directive.GetStructure() is not RegionDirectiveTriviaSyntax regionDirective
                                                                         || RegionDirectiveUtilities.GetRegionDescription(regionDirective)
                                                                            != "Excluded");

        Assert.HasCount(1, pairs);
        Assert.AreEqual("Outer", GetDescription(pairs[0].Region));
        Assert.AreEqual("FirstIncludedEnd", GetDescription(pairs[0].EndRegion));
    }

    /// <summary>
    /// Verifies that the canonical endregion rewrite preserves exterior trivia and line endings and is idempotent
    /// under LF and CRLF
    /// </summary>
    [TestMethod]
    public void CreateCanonicalEndRegionTriviaPreservesExteriorTriviaAndLineEndings()
    {
        const string source = """
                              internal class Sample
                              {
                                  #region Name
                                  #endregion Wrong
                              }
                              """;
        const string expected = """
                                internal class Sample
                                {
                                    #region Name
                                    #endregion // Name
                                }
                                """;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var normalizedSource = NormalizeLineEndings(source, endOfLine);
            var normalizedExpected = NormalizeLineEndings(expected, endOfLine);
            var syntaxRoot = CoreSyntaxTestHelper.ParseCompilationUnit(normalizedSource);
            var endRegion = syntaxRoot.DescendantTrivia(descendIntoTrivia: true)
                                      .Single(trivia => trivia.IsKind(SyntaxKind.EndRegionDirectiveTrivia));
            var replacement = RegionDirectiveUtilities.CreateCanonicalEndRegionTrivia((EndRegionDirectiveTriviaSyntax)endRegion.GetStructure(),
                                                                                      "Name");
            var rewritten = syntaxRoot.ReplaceTrivia(endRegion, replacement).ToFullString();

            Assert.AreEqual(normalizedExpected, rewritten);

            var rewrittenRoot = CoreSyntaxTestHelper.ParseCompilationUnit(rewritten);
            var rewrittenEndRegion = rewrittenRoot.DescendantTrivia(descendIntoTrivia: true)
                                                  .Single(trivia => trivia.IsKind(SyntaxKind.EndRegionDirectiveTrivia));
            var secondReplacement = RegionDirectiveUtilities.CreateCanonicalEndRegionTrivia((EndRegionDirectiveTriviaSyntax)rewrittenEndRegion.GetStructure(),
                                                                                            "Name");

            Assert.AreEqual(rewritten, rewrittenRoot.ReplaceTrivia(rewrittenEndRegion, secondReplacement).ToFullString());
        }
    }

    /// <summary>
    /// Verifies that the description of a region directive is the trimmed text behind the keyword, also when it starts with
    /// slashes or is a block comment
    /// </summary>
    /// <param name="text">Text behind the <c>region</c> keyword</param>
    /// <param name="expected">Expected description</param>
    [TestMethod]
    [Requirement("SHARED-REGDESC-001")]
    [DataRow(" // Fields", "// Fields", DisplayName = "Slashes in front of the text")]
    [DataRow("//Fields  ", "//Fields", DisplayName = "Slashes directly behind the keyword")]
    [DataRow(" /// Fields", "/// Fields", DisplayName = "Three slashes")]
    [DataRow(" //", "//", DisplayName = "Slashes alone")]
    [DataRow(" Fields // more", "Fields // more", DisplayName = "Slashes behind the first word")]
    [DataRow(" /* Fields */", "/* Fields */", DisplayName = "Block comment")]
    [DataRow("   ", "", DisplayName = "Whitespace only")]
    public void GetRegionDescriptionReturnsTheTrimmedTextBehindTheKeyword(string text, string expected)
    {
        Assert.AreEqual(expected, GetFirstRegionDescription(text));
    }

    /// <summary>
    /// Verifies that a character the compiler reads as whitespace, but trimming a string does not remove, is no part of the
    /// description when it stands in front of the text
    /// </summary>
    [TestMethod]
    public void GetRegionDescriptionLeavesOutAByteOrderMarkInFrontOfTheText()
    {
        Assert.AreEqual("Name", GetFirstRegionDescription(" \uFEFFName"));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the directive trivia with the requested kind and description
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="syntaxKind">Directive kind</param>
    /// <param name="description">Directive description</param>
    /// <returns>The matching directive trivia</returns>
    private static SyntaxTrivia GetDirectiveTrivia(string source, SyntaxKind syntaxKind, string description)
    {
        return GetDirectiveTrivia(CoreSyntaxTestHelper.ParseCompilationUnit(source), syntaxKind, description);
    }

    /// <summary>
    /// Gets the directive trivia with the requested kind and description from the provided syntax root
    /// </summary>
    /// <param name="syntaxRoot">Syntax root</param>
    /// <param name="syntaxKind">Directive kind</param>
    /// <param name="description">Directive description</param>
    /// <returns>The matching directive trivia</returns>
    private static SyntaxTrivia GetDirectiveTrivia(SyntaxNode syntaxRoot, SyntaxKind syntaxKind, string description)
    {
        return syntaxRoot.DescendantTrivia(descendIntoTrivia: true)
                         .Where(obj => obj.IsKind(syntaxKind))
                         .Single(obj => MatchesDirectiveDescription(obj, description));
    }

    /// <summary>
    /// Gets the normalized description of a region or endregion trivia
    /// </summary>
    /// <param name="directiveTrivia">Region directive trivia</param>
    /// <returns>Normalized description</returns>
    private static string GetDescription(SyntaxTrivia directiveTrivia)
    {
        return directiveTrivia.GetStructure() switch
               {
                   RegionDirectiveTriviaSyntax regionDirective => RegionDirectiveUtilities.GetRegionDescription(regionDirective),
                   EndRegionDirectiveTriviaSyntax endRegionDirective => RegionDirectiveUtilities.GetEndRegionDescription(endRegionDirective),
                   _ => string.Empty,
               };
    }

    /// <summary>
    /// Normalizes source text to the requested line ending
    /// </summary>
    /// <param name="text">Source text</param>
    /// <param name="endOfLine">Requested line ending</param>
    /// <returns>Normalized source text</returns>
    private static string NormalizeLineEndings(string text, string endOfLine)
    {
        var lineFeedOnly = text.Replace("\r\n", "\n");

        return endOfLine == "\n" ? lineFeedOnly : lineFeedOnly.Replace("\n", endOfLine);
    }

    /// <summary>
    /// Determines whether the directive matches the requested description
    /// </summary>
    /// <param name="directiveTrivia">Directive trivia</param>
    /// <param name="description">Requested description</param>
    /// <returns><see langword="true"/> if the description matches</returns>
    private static bool MatchesDirectiveDescription(SyntaxTrivia directiveTrivia, string description)
    {
        return directiveTrivia.GetStructure() switch
               {
                   RegionDirectiveTriviaSyntax regionDirective => RegionDirectiveUtilities.GetRegionDescription(regionDirective) == description,
                   EndRegionDirectiveTriviaSyntax endRegionDirective => RegionDirectiveUtilities.GetEndRegionDescription(endRegionDirective)
                                                                        == description,
                   _ => false,
               };
    }

    /// <summary>
    /// Gets the description of a region directive with the given text behind its keyword
    /// </summary>
    /// <param name="text">Text behind the <c>region</c> keyword</param>
    /// <returns>The description</returns>
    private static string GetFirstRegionDescription(string text)
    {
        var directive = CoreSyntaxTestHelper.ParseCompilationUnit($"#region{text}\n#endregion\n")
                                            .DescendantNodes(descendIntoTrivia: true)
                                            .OfType<RegionDirectiveTriviaSyntax>()
                                            .Single();

        return RegionDirectiveUtilities.GetRegionDescription(directive);
    }

    #endregion // Methods
}