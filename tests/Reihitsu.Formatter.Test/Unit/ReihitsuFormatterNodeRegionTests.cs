using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests that the node-level entry points of <see cref="ReihitsuFormatter"/> apply no region requirement (FMT-PIPE-028), while
/// the document and syntax-tree entry points apply them
/// </summary>
[TestClass]
public class ReihitsuFormatterNodeRegionTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The spec example input: a class with a lower-case region description behind several spaces, a bare
    /// <c>#endregion</c>, and a property whose accessor the node-level entry points expand
    /// </summary>
    private const string SpecExampleInput = """
                                            class C
                                            {
                                                #region    fields

                                                int P { get { return 1; } }

                                                #endregion
                                            }
                                            """;

    /// <summary>
    /// The spec example output
    /// </summary>
    private const string SpecExampleExpected = """
                                               class C
                                               {
                                                   #region    fields

                                                   int P
                                                   {
                                                       get
                                                       {
                                                           return 1;
                                                       }
                                                   }

                                                   #endregion
                                               }
                                               """;

    /// <summary>
    /// The tab example input of the spec, with <c>→</c> standing for a tab: a class with a lower-case region description behind
    /// a tab, an <c>#endregion</c> whose comment stands behind a tab, and a property whose accessor the node-level entry points
    /// expand
    /// </summary>
    private const string TabExampleInput = """
                                           class C
                                           {
                                               #region→bar

                                               int P { get { return 1; } }

                                               #endregion→// Stale
                                           }
                                           """;

    /// <summary>
    /// The tab example output of the spec for the node-level entry points: every tab between directive tokens became four
    /// spaces, and the rest of both directives is kept
    /// </summary>
    private const string TabExampleExpected = """
                                              class C
                                              {
                                                  #region    bar

                                                  int P
                                                  {
                                                      get
                                                      {
                                                          return 1;
                                                      }
                                                  }

                                                  #endregion    // Stale
                                              }
                                              """;

    /// <summary>
    /// A class whose <c>#region</c> and <c>#endregion</c> lines, marked with <c>¶</c>, end in the line ending that is not the
    /// predominant one, and whose property the node-level entry points expand
    /// </summary>
    private const string ForeignLineBreakInput = """
                                                 class C
                                                 {
                                                     #region bar¶

                                                     int P { get { return 1; } }

                                                     #endregion // Stale¶
                                                 }
                                                 """;

    /// <summary>
    /// The node-level output of <see cref="ForeignLineBreakInput"/>: every line break is the predominant line ending, and the
    /// rest of both directives is kept
    /// </summary>
    private const string ForeignLineBreakExpected = """
                                                    class C
                                                    {
                                                        #region bar

                                                        int P
                                                        {
                                                            get
                                                            {
                                                                return 1;
                                                            }
                                                        }

                                                        #endregion // Stale
                                                    }
                                                    """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the spec example: <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> with the class as target formats
    /// the property and keeps the text of both region directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatNodeInDocumentAsyncKeepsRegionDirectivesOfTheSpecExample()
    {
        await AssertNodeInDocument(SpecExampleInput, SpecExampleExpected, root => FindType(root, "C"), contextSelector: null);
    }

    /// <summary>
    /// Verifies the spec example through <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/>, with the class
    /// as target and its namespace as context
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatNodeInDocumentWithContextAsyncKeepsRegionDirectives()
    {
        const string input = """
                             namespace N
                             {
                                 class C
                                 {
                                     #region    fields

                                     int P { get { return 1; } }

                                     #endregion
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class C
                                    {
                                        #region    fields

                                        int P
                                        {
                                            get
                                            {
                                                return 1;
                                            }
                                        }

                                        #endregion
                                    }
                                }
                                """;

        await AssertNodeInDocument(input,
                                   expected,
                                   root => FindType(root, "C"),
                                   root => root.DescendantNodes().OfType<BaseNamespaceDeclarationSyntax>().First());
    }

    /// <summary>
    /// Verifies the spec example through <see cref="ReihitsuFormatter.FormatNode"/> on the detached class
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public void FormatNodeKeepsRegionDirectives()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var expected = NormalizeLineEndings(SpecExampleExpected, endOfLine);
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(SpecExampleInput, endOfLine),
                                                  cancellationToken: TestContext.CancellationToken);
            var target = FindType(tree.GetRoot(TestContext.CancellationToken), "C");

            var firstPass = ReihitsuFormatter.FormatNode(target, cancellationToken: TestContext.CancellationToken).Output.ToFullString();

            Assert.AreEqual(expected, firstPass, $"First pass mismatch under {DescribeLineEnding(endOfLine)} line endings.");

            var secondTree = CSharpSyntaxTree.ParseText(firstPass, cancellationToken: TestContext.CancellationToken);
            var secondPass = ReihitsuFormatter.FormatNode(FindType(secondTree.GetRoot(TestContext.CancellationToken), "C"),
                                                          cancellationToken: TestContext.CancellationToken)
                                              .Output
                                              .ToFullString();

            Assert.AreEqual(expected, secondPass, $"Second pass mismatch under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that several spaces in front of an upper-case description and the <c>#endregion</c> comment behind it are kept
    /// by a node-level entry point
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatNodeInDocumentAsyncKeepsSeveralSpacesBeforeUpperCaseDescription()
    {
        const string input = """
                             class C
                             {
                                 #region    Bar

                                 int a;

                                 #endregion    Bar
                             }
                             """;

        await AssertNodeInDocument(input, input, root => FindType(root, "C"), contextSelector: null);
    }

    /// <summary>
    /// Verifies that whitespace behind a region description is kept by a node-level entry point
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatNodeInDocumentAsyncKeepsWhitespaceBehindRegionDescription()
    {
        const string input = "class C\n{\n    #region Baz   \n\n    int b;\n\n    #endregion // Baz\n}";

        await AssertNodeInDocument(input, input, root => FindType(root, "C"), contextSelector: null);
    }

    /// <summary>
    /// Verifies that the whitespace around the text of an <c>#endregion</c> of an undescribed region is kept by a node-level
    /// entry point
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatNodeInDocumentAsyncKeepsWhitespaceAroundTextOfEndRegionOfUndescribedRegion()
    {
        const string input = "class C\n{\n    #region\n\n    int a;\n\n    #endregion    // Stale   \n}";

        await AssertNodeInDocument(input, input, root => FindType(root, "C"), contextSelector: null);
    }

    /// <summary>
    /// Verifies that the whitespace behind a <c>#region</c> without a description and behind a bare <c>#endregion</c> is kept
    /// by a node-level entry point
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatNodeInDocumentAsyncKeepsWhitespaceBehindBareRegionAndEndRegion()
    {
        const string input = "class C\n{\n    #region   \n\n    int a;\n\n    #endregion   \n}";

        await AssertNodeInDocument(input, input, root => FindType(root, "C"), contextSelector: null);
    }

    /// <summary>
    /// Verifies that a region opened in front of a top-level type and closed inside it is kept as a whole by a node-level entry
    /// point that formats the type
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatNodeInDocumentAsyncKeepsBothHalvesOfRegionOpenedInFrontOfTopLevelType()
    {
        const string input = """
                             #region    bar
                             partial class C
                             {
                                 int a;

                                 #endregion
                             }
                             """;

        await AssertNodeInDocument(input, input, root => FindType(root, "C"), contextSelector: null);
    }

    /// <summary>
    /// Verifies that a region whose <c>#region</c> stands in the leading trivia of the formatted member and whose
    /// <c>#endregion</c> lies outside it is kept by a node-level entry point
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatNodeInDocumentAsyncKeepsRegionWhoseEndRegionLiesOutsideTheTarget()
    {
        const string input = """
                             class C
                             {
                                 #region    bar

                                 int M()
                                 {
                                     return 1;
                                 }

                                 #endregion
                             }
                             """;

        await AssertNodeInDocument(input, input, root => root.DescendantNodes().OfType<MethodDeclarationSyntax>().First(), contextSelector: null);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> applies the region requirements that the node-level
    /// entry points skip
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatDocumentAsyncAppliesRegionRequirements()
    {
        const string input = "class C\n{\n    #region    fields   \n\n    int a;\n\n    #endregion\n}";
        const string expected = "class C\n{\n    #region fields\n\n    int a;\n\n    #endregion // fields\n}";

        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(NormalizeLineEndings(input, endOfLine)));

                var result = (await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken)).Output;
                var text = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(NormalizeLineEndings(expected, endOfLine),
                                text,
                                $"Document output mismatch under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> applies the region requirements that the node-level entry
    /// points skip
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public void FormatSyntaxTreeAppliesRegionRequirements()
    {
        const string input = "class C\n{\n    #region    Bar   \n\n    int a;\n\n    #endregion\n}";
        const string expected = "class C\n{\n    #region Bar\n\n    int a;\n\n    #endregion // Bar\n}";

        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(input, endOfLine), cancellationToken: TestContext.CancellationToken);

            var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(NormalizeLineEndings(expected, endOfLine),
                            result.GetText(TestContext.CancellationToken).ToString(),
                            $"Tree output mismatch under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies the tab example of the spec: <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> with the class as target
    /// formats the property, turns the tab behind each region keyword into four spaces, and keeps the rest of both directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    [Requirement("FMT-TAB-002")]
    public async Task FormatNodeInDocumentAsyncReplacesTabsBehindRegionKeywordsOfTheTabExample()
    {
        await AssertNodeInDocument(WithTabs(TabExampleInput), TabExampleExpected, root => FindType(root, "C"), contextSelector: null);
    }

    /// <summary>
    /// Verifies the tab example of the spec through <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/>, with
    /// the class as target and its namespace as context
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    [Requirement("FMT-TAB-002")]
    public async Task FormatNodeInDocumentWithContextAsyncReplacesTabsBehindRegionKeywords()
    {
        const string input = """
                             namespace N
                             {
                                 class C
                                 {
                                     #region→bar

                                     int P { get { return 1; } }

                                     #endregion→// Stale
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class C
                                    {
                                        #region    bar

                                        int P
                                        {
                                            get
                                            {
                                                return 1;
                                            }
                                        }

                                        #endregion    // Stale
                                    }
                                }
                                """;

        await AssertNodeInDocument(WithTabs(input),
                                   expected,
                                   root => FindType(root, "C"),
                                   root => root.DescendantNodes().OfType<BaseNamespaceDeclarationSyntax>().First());
    }

    /// <summary>
    /// Verifies the tab example of the spec through <see cref="ReihitsuFormatter.FormatNode"/> on the detached class
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    [Requirement("FMT-TAB-002")]
    public void FormatNodeReplacesTabsBehindRegionKeywords()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var expected = NormalizeLineEndings(TabExampleExpected, endOfLine);
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(WithTabs(TabExampleInput), endOfLine),
                                                  cancellationToken: TestContext.CancellationToken);
            var target = FindType(tree.GetRoot(TestContext.CancellationToken), "C");

            var firstPass = ReihitsuFormatter.FormatNode(target, cancellationToken: TestContext.CancellationToken).Output.ToFullString();

            Assert.AreEqual(expected, firstPass, $"First pass mismatch under {DescribeLineEnding(endOfLine)} line endings.");

            var secondTree = CSharpSyntaxTree.ParseText(firstPass, cancellationToken: TestContext.CancellationToken);
            var secondPass = ReihitsuFormatter.FormatNode(FindType(secondTree.GetRoot(TestContext.CancellationToken), "C"),
                                                          cancellationToken: TestContext.CancellationToken)
                                              .Output
                                              .ToFullString();

            Assert.AreEqual(expected, secondPass, $"Second pass mismatch under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that a node-level entry point turns a tab between <c>#</c> and the region keyword into four spaces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    [Requirement("FMT-TAB-002")]
    public async Task FormatNodeInDocumentAsyncReplacesTabBetweenHashAndRegionKeyword()
    {
        const string input = """
                             class C
                             {
                                 #→region bar

                                 int a;

                                 #→endregion
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #    region bar

                                    int a;

                                    #    endregion
                                }
                                """;

        await AssertNodeInDocument(WithTabs(input), expected, root => FindType(root, "C"), contextSelector: null);
    }

    /// <summary>
    /// Verifies that a node-level entry point turns a tab behind a bare <c>#region</c> and a bare <c>#endregion</c> into four
    /// spaces and keeps them at the end of the line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    [Requirement("FMT-TAB-002")]
    public async Task FormatNodeInDocumentAsyncReplacesTabBehindBareRegionKeywords()
    {
        const string input = "class C\n{\n    #region\t\n\n    int a;\n\n    #endregion\t\n}";
        const string expected = "class C\n{\n    #region    \n\n    int a;\n\n    #endregion    \n}";

        await AssertNodeInDocument(input, expected, root => FindType(root, "C"), contextSelector: null);
    }

    /// <summary>
    /// Verifies that a node-level entry point turns the tab behind the <c>#region</c> keyword, inside a region description, and
    /// inside the text behind <c>#endregion</c> into four spaces each, and changes nothing else on these lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    [Requirement("FMT-TAB-002")]
    public async Task FormatNodeInDocumentAsyncReplacesTabsInsideRegionDescriptionAndEndRegionText()
    {
        const string input = """
                             class C
                             {
                                 #region→bar→baz

                                 int a;

                                 #endregion // bar→baz
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    #region    bar    baz

                                    int a;

                                    #endregion // bar    baz
                                }
                                """;

        await AssertNodeInDocument(WithTabs(input), expected, root => FindType(root, "C"), contextSelector: null);
    }

    /// <summary>
    /// Verifies the other side of the tab example of the spec: <see cref="ReihitsuFormatter.FormatDocumentAsync"/> applies the
    /// region requirements to the same input. The property line is the output of the structural transforms that whole-document
    /// formatting applies and the node-level entry points skip
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatDocumentAsyncAppliesRegionRequirementsToTheTabExample()
    {
        const string expected = """
                                class C
                                {
                                    #region bar

                                    int P => 1;

                                    #endregion // bar
                                }
                                """;

        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(NormalizeLineEndings(WithTabs(TabExampleInput), endOfLine)));

                var result = (await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken)).Output;
                var text = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(NormalizeLineEndings(expected, endOfLine),
                                text,
                                $"Document output mismatch under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> with the class as target rewrites the line break
    /// that ends a region directive to the predominant line ending, and keeps the rest of both directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    [Requirement("FMT-EOL-002")]
    public async Task FormatNodeInDocumentAsyncRewritesForeignLineBreaksEndingRegionDirectives()
    {
        await AssertNodeInDocumentWithForeignLineBreaks(ForeignLineBreakInput,
                                                        ForeignLineBreakExpected,
                                                        root => FindType(root, "C"),
                                                        contextSelector: null);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/>, with the class as target and its
    /// namespace as context, rewrites the line break that ends a region directive to the predominant line ending, and keeps the
    /// rest of both directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    [Requirement("FMT-EOL-002")]
    public async Task FormatNodeInDocumentWithContextAsyncRewritesForeignLineBreaksEndingRegionDirectives()
    {
        const string input = """
                             namespace N
                             {
                                 class C
                                 {
                                     #region bar¶

                                     int P { get { return 1; } }

                                     #endregion // Stale¶
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    class C
                                    {
                                        #region bar

                                        int P
                                        {
                                            get
                                            {
                                                return 1;
                                            }
                                        }

                                        #endregion // Stale
                                    }
                                }
                                """;

        await AssertNodeInDocumentWithForeignLineBreaks(input,
                                                        expected,
                                                        root => FindType(root, "C"),
                                                        root => root.DescendantNodes().OfType<BaseNamespaceDeclarationSyntax>().First());
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> on the detached class rewrites the line break that ends a region
    /// directive to the predominant line ending, and keeps the rest of both directives
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    [Requirement("FMT-EOL-002")]
    public void FormatNodeRewritesForeignLineBreaksEndingRegionDirectives()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var expected = NormalizeLineEndings(ForeignLineBreakExpected, endOfLine);
            var tree = CSharpSyntaxTree.ParseText(WithForeignLineBreaks(ForeignLineBreakInput, endOfLine),
                                                  cancellationToken: TestContext.CancellationToken);
            var target = FindType(tree.GetRoot(TestContext.CancellationToken), "C");

            var firstPass = ReihitsuFormatter.FormatNode(target, cancellationToken: TestContext.CancellationToken).Output.ToFullString();

            Assert.AreEqual(expected, firstPass, $"First pass mismatch with predominant {DescribeLineEnding(endOfLine)} line endings.");

            var secondTree = CSharpSyntaxTree.ParseText(firstPass, cancellationToken: TestContext.CancellationToken);
            var secondPass = ReihitsuFormatter.FormatNode(FindType(secondTree.GetRoot(TestContext.CancellationToken), "C"),
                                                          cancellationToken: TestContext.CancellationToken)
                                              .Output
                                              .ToFullString();

            Assert.AreEqual(expected, secondPass, $"Second pass mismatch with predominant {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Replaces every <c>→</c> marker of a test source with a tab
    /// </summary>
    /// <param name="source">The source with tab markers</param>
    /// <returns>The source with tabs</returns>
    private static string WithTabs(string source)
    {
        return source.Replace("→", "\t");
    }

    /// <summary>
    /// Gives every line of a test source the predominant line ending, except the lines marked with a trailing <c>¶</c>, which
    /// get the other one
    /// </summary>
    /// <param name="source">The source with LF line endings and <c>¶</c> markers</param>
    /// <param name="endOfLine">The predominant line ending</param>
    /// <returns>The source with mixed line endings</returns>
    private static string WithForeignLineBreaks(string source, string endOfLine)
    {
        var foreignEndOfLine = endOfLine == "\n" ? "\r\n" : "\n";

        return NormalizeLineEndings(source, endOfLine).Replace("¶" + endOfLine, foreignEndOfLine);
    }

    /// <summary>
    /// Finds the type declaration with the given name
    /// </summary>
    /// <param name="root">The root to search</param>
    /// <param name="name">The declared name</param>
    /// <returns>The type declaration</returns>
    private static BaseTypeDeclarationSyntax FindType(SyntaxNode root, string name)
    {
        return root.DescendantNodes()
                   .OfType<BaseTypeDeclarationSyntax>()
                   .First(type => type.Identifier.Text == name);
    }

    /// <summary>
    /// Formats the selected target through <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/>, or through
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> when a context selector is given, under every line
    /// ending, and verifies the document text after a first and a second pass
    /// </summary>
    /// <param name="input">The document source</param>
    /// <param name="expected">The expected document text with LF line endings</param>
    /// <param name="targetSelector">Selects the target node in a document root</param>
    /// <param name="contextSelector">Selects the context node in a document root, or <see langword="null"/> for no context</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertNodeInDocument(string input,
                                            string expected,
                                            Func<SyntaxNode, SyntaxNode> targetSelector,
                                            Func<SyntaxNode, SyntaxNode> contextSelector)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var normalizedExpected = NormalizeLineEndings(expected, endOfLine);
            var endingName = DescribeLineEnding(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(NormalizeLineEndings(input, endOfLine)));

                var firstPass = await FormatOnce(document, targetSelector, contextSelector);
                var firstText = (await firstPass.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(normalizedExpected, firstText, $"First pass mismatch under {endingName} line endings.");

                var secondPass = await FormatOnce(firstPass, targetSelector, contextSelector);
                var secondText = (await secondPass.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(normalizedExpected, secondText, $"Second pass mismatch under {endingName} line endings.");
            }
        }
    }

    /// <summary>
    /// Formats the selected target like <see cref="AssertNodeInDocument"/>, on a document whose lines marked with <c>¶</c> end in
    /// the line ending that is not the predominant one, for each predominant line ending, and verifies the document text after a
    /// first and a second pass
    /// </summary>
    /// <param name="input">The document source with LF line endings and <c>¶</c> markers</param>
    /// <param name="expected">The expected document text with LF line endings</param>
    /// <param name="targetSelector">Selects the target node in a document root</param>
    /// <param name="contextSelector">Selects the context node in a document root, or <see langword="null"/> for no context</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertNodeInDocumentWithForeignLineBreaks(string input,
                                                                 string expected,
                                                                 Func<SyntaxNode, SyntaxNode> targetSelector,
                                                                 Func<SyntaxNode, SyntaxNode> contextSelector)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var normalizedExpected = NormalizeLineEndings(expected, endOfLine);
            var endingName = DescribeLineEnding(endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(WithForeignLineBreaks(input, endOfLine)));

                var firstPass = await FormatOnce(document, targetSelector, contextSelector);
                var firstText = (await firstPass.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(normalizedExpected, firstText, $"First pass mismatch with predominant {endingName} line endings.");

                var secondPass = await FormatOnce(firstPass, targetSelector, contextSelector);
                var secondText = (await secondPass.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(normalizedExpected, secondText, $"Second pass mismatch with predominant {endingName} line endings.");
            }
        }
    }

    /// <summary>
    /// Formats the selected target of the document once
    /// </summary>
    /// <param name="document">The document</param>
    /// <param name="targetSelector">Selects the target node in a document root</param>
    /// <param name="contextSelector">Selects the context node in a document root, or <see langword="null"/> for no context</param>
    /// <returns>The formatted document</returns>
    private async Task<Document> FormatOnce(Document document,
                                            Func<SyntaxNode, SyntaxNode> targetSelector,
                                            Func<SyntaxNode, SyntaxNode> contextSelector)
    {
        var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

        Assert.IsNotNull(root);

        var target = targetSelector(root);

        var result = contextSelector == null
                         ? await ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, cancellationToken: TestContext.CancellationToken)
                         : await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                        target,
                                                                                        contextSelector(root),
                                                                                        cancellationToken: TestContext.CancellationToken);

        Assert.IsNull(result.Unsupported, $"The formatter must not refuse the target as unsupported: {result.Unsupported?.Reason}");

        return result.Output;
    }

    #endregion // Methods
}