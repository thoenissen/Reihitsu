using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests that the node-level entry points remove the semicolon behind the closing brace of a type declaration they are given
/// as target, or of one nested in it, as whole-document formatting removes it, and keep the target's own semicolon where a
/// comment or a directive stands in front of it (FMT-STRUCT-018, FMT-STRUCT-031)
/// </summary>
[TestClass]
public class ReihitsuFormatterNodeClosingBraceSemicolonTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that a nested class given as target loses the semicolon on a line of its own behind its closing brace, through
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> and through <see cref="ReihitsuFormatter.FormatNode"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public async Task NestedClassTargetLosesItsSemicolon()
    {
        const string expectedDocument = "class O\n{\n    class I\n    {\n        int _x;\n    }\n}";

        await AssertFormatsTarget("class O\n{\n    class I\n    {\n        int _x;\n    }\n    ;\n}", "I", expectedDocument);
        await AssertFormatsNode("class O\n{\n    class I\n    {\n        int _x;\n    }\n    ;\n}",
                                "I",
                                "    class I\n    {\n        int _x;\n    }");
    }

    /// <summary>
    /// Verifies that a nested class given as target loses the semicolon on its brace's line, through both node-level entry
    /// points
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public async Task NestedClassTargetLosesTheSemicolonOnItsBraceLine()
    {
        const string expectedDocument = "class O\n{\n    class I\n    {\n        int _x;\n    }\n}";

        await AssertFormatsTarget("class O\n{\n    class I\n    {\n        int _x;\n    };\n}", "I", expectedDocument);
        await AssertFormatsNode("class O\n{\n    class I\n    {\n        int _x;\n    };\n}", "I", "    class I\n    {\n        int _x;\n    }");
    }

    /// <summary>
    /// Verifies that a line comment behind the closing brace of a nested class stays behind the brace when the semicolon on the
    /// next line goes, where the target is the enclosing class, so a token of the target follows the semicolon, through both
    /// node-level entry points
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public async Task LineCommentBehindTheBraceOfANestedClassInsideTheTargetStaysWhenTheSemicolonGoes()
    {
        const string input = "namespace N\n{\n    class O\n    {\n        class I\n        {\n            int _x;\n        } // c\n        ;\n    }\n}";

        await AssertFormatsTarget(input,
                                  "O",
                                  "namespace N\n{\n    class O\n    {\n        class I\n        {\n            int _x;\n        } // c\n    }\n}");
        await AssertFormatsNode(input, "O", "    class O\n    {\n        class I\n        {\n            int _x;\n        } // c\n    }");
    }

    /// <summary>
    /// Verifies that a comment on a line of its own between the closing brace of a nested class and its semicolon stays, with
    /// the blank line above it, when the semicolon goes, where the target is the enclosing class, so a token of the target
    /// follows the semicolon, through both node-level entry points
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public async Task OwnLineCommentInFrontOfTheSemicolonOfANestedClassInsideTheTargetStaysWhenTheSemicolonGoes()
    {
        const string input = "namespace N\n{\n    class O\n    {\n        class I\n        {\n            int _x;\n        }\n        // c\n        ;\n    }\n}";

        await AssertFormatsTarget(input,
                                  "O",
                                  "namespace N\n{\n    class O\n    {\n        class I\n        {\n            int _x;\n        }\n\n        // c\n    }\n}");
        await AssertFormatsNode(input, "O", "    class O\n    {\n        class I\n        {\n            int _x;\n        }\n\n        // c\n    }");
    }

    /// <summary>
    /// Verifies that a semicolon another build reads differently behind the closing brace of a nested class stays, in the
    /// column of that brace, where the target is the enclosing class, so a token of the target follows the semicolon, through
    /// both node-level entry points
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [Requirement("FMT-INDENT-040")]
    public async Task SemicolonAnotherBuildReadsDifferentlyBehindANestedClassInsideTheTargetStays()
    {
        const string input = "class O\n{\n    class A\n    {\n        int _x;\n    }\n#if X\n    class D\n#endif\n            ;\n}";
        const string expectedDocument = "class O\n{\n    class A\n    {\n        int _x;\n    }\n#if X\n    class D\n#endif\n    ;\n}";

        await AssertFormatsTarget(input, "O", expectedDocument);
        await AssertFormatsNode(input, "O", expectedDocument);
    }

    /// <summary>
    /// Verifies that a semicolon kept by a conditional directive inside a nested class stays, in the column of that class's
    /// closing brace, where the target is the enclosing class, through both node-level entry points
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public async Task SemicolonKeptByADirectiveInsideANestedClassInsideTheTargetStays()
    {
        const string input = "class O\n{\n    class A\n    {\n#if !X\n        int _x;\n#endif\n    }\n            ;\n}";
        const string expectedDocument = "class O\n{\n    class A\n    {\n#if !X\n        int _x;\n#endif\n    }\n    ;\n}";

        await AssertFormatsTarget(input, "O", expectedDocument);
        await AssertFormatsNode(input, "O", expectedDocument);
    }

    /// <summary>
    /// Verifies that a nested class given as target to
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/>
    /// keeps its own semicolon, the target's last token, where a conditional directive stands inside it and only a line break
    /// lies between the closing brace and the semicolon
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public async Task NestedClassTargetWithADirectiveInsideKeepsItsOwnSemicolon()
    {
        const string input = "class O\n{\n    class A\n    {\n#if !X\n        int _x;\n#endif\n    }\n    ;\n}";

        await AssertFormatsTarget(input, "A", input);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-018 for an empty class given as target to
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/>, parsed without a symbol <c>X</c>: the
    /// disabled text behind its closing brace lies outside the target and keeps the braces
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-PIPE-024")]
    public async Task EmptyClassTargetKeepsItsBracesWhereDisabledTextBehindItLiesOutsideTheTarget()
    {
        const string input = "class C<T> where T : class\n{\n}\n#if X\n;\n#endif";

        await AssertFormatsTarget(input, "C", "class C<T>\n    where T : class\n{\n}\n#if X\n;\n#endif");
    }

    /// <summary>
    /// Verifies the counter-example of FMT-STRUCT-018: <see cref="ReihitsuFormatter.FormatNode"/> on the same empty class,
    /// attached to the same document, reads nothing behind the node, so the disabled text behind its closing brace does not
    /// keep the braces and the class is converted as at the end of a file
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-PIPE-024")]
    public async Task FormatNodeConvertsAnEmptyClassWhereDisabledTextBehindItLiesOutsideTheNode()
    {
        const string input = "class C<T> where T : class\n{\n}\n#if X\n;\n#endif";

        await AssertFormatsNode(input, "C", "class C<T>\n    where T : class;");
    }

    /// <summary>
    /// Verifies that a nested empty class keeps its braces where disabled text behind its closing brace lies inside the target,
    /// the enclosing class, through both node-level entry points
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    public async Task NestedEmptyClassFollowedByDisabledTextInsideTheTargetKeepsItsBraces()
    {
        const string input = "class O\n{\n    class I { }\n#if X\n    ;\n#endif\n}";
        const string expectedDocument = "class O\n{\n    class I\n    {\n    }\n#if X\n    ;\n#endif\n}";

        await AssertFormatsTarget(input, "O", expectedDocument);
        await AssertFormatsNode(input, "O", expectedDocument);
    }

    /// <summary>
    /// Verifies the example of FMT-STRUCT-031 for the classes <c>A</c> to <c>F</c> given as target one after another, parsed without a
    /// symbol <c>X</c>: a comment or a directive in front of the target's own semicolon keeps both, and keeps the braces of an empty
    /// class, while a semicolon with only whitespace in front of it, or behind a class nested in the target, goes
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-INDENT-040")]
    [Requirement("FMT-BLANK-011")]
    public async Task SpecificationExampleOfTextInFrontOfTheTargetsOwnSemicolon()
    {
        const string input = """
                             class O
                             {
                                 class A { int _x; } /* c */; // d

                                 class B
                                 {
                                     int _x;
                                 }
                                     // c
                                     ;

                                 class C
                                 {
                                     int _x;
                                 }
                             #if !X
                                     ;
                             #endif

                                 class D { } /* c */;

                                 class E
                                 {
                                     int _x;
                                 }
                                 ; // c

                                 class F
                                 {
                                     class G
                                     {
                                         int _x;
                                     }
                                     // c
                                     ;
                                 }
                             }
                             """;
        const string expected = """
                                class O
                                {
                                    class A
                                    {
                                        int _x;
                                    } /* c */; // d

                                    class B
                                    {
                                        int _x;
                                    }

                                    // c
                                    ;

                                    class C
                                    {
                                        int _x;
                                    }
                                #if !X
                                    ;
                                #endif

                                    class D
                                    {
                                    } /* c */;

                                    class E
                                    {
                                        int _x;
                                    } // c

                                    class F
                                    {
                                        class G
                                        {
                                            int _x;
                                        }

                                        // c
                                    }
                                }
                                """;

        foreach (var endOfLine in _lineEndings)
        {
            var expectedDocument = NormalizeLineEndings(expected, endOfLine);
            var document = NormalizeLineEndings(input, endOfLine);

            foreach (var pass in new[] { "first", "second" })
            {
                foreach (var className in new[] { "A", "B", "C", "D", "E", "F" })
                {
                    document = await FormatInDocument(document, className);
                }

                Assert.AreEqual(expectedDocument, document, $"Unexpected {pass} pass under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Verifies that a class given as target keeps its own semicolon behind a comment on the line of the closing brace, on that line,
    /// through both node-level entry points
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    public async Task NestedClassTargetKeepsItsSemicolonBehindACommentOnItsBraceLine()
    {
        await AssertFormatsTarget("class O\n{\n    class I\n    {\n        int _x;\n    } /* c */;\n}",
                                  "I",
                                  "class O\n{\n    class I\n    {\n        int _x;\n    } /* c */;\n}");
        await AssertFormatsNode("class O\n{\n    class I\n    {\n        int _x;\n    } /* c */;\n}",
                                "I",
                                "    class I\n    {\n        int _x;\n    } /* c */;");
    }

    /// <summary>
    /// Verifies that a class given as target keeps its own semicolon behind a comment on a line of its own, that both get the column of
    /// the closing brace, and that the comment gets the blank line in front of it, through both node-level entry points
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [Requirement("FMT-INDENT-040")]
    [Requirement("FMT-BLANK-011")]
    public async Task NestedClassTargetKeepsItsSemicolonBelowACommentOnItsOwnLine()
    {
        await AssertFormatsTarget("class O\n{\n    class I\n    {\n        int _x;\n    }\n        // c\n;\n}",
                                  "I",
                                  "class O\n{\n    class I\n    {\n        int _x;\n    }\n\n    // c\n    ;\n}");
        await AssertFormatsNode("class O\n{\n    class I\n    {\n        int _x;\n    }\n        // c\n;\n}",
                                "I",
                                "    class I\n    {\n        int _x;\n    }\n\n    // c\n    ;");
    }

    /// <summary>
    /// Verifies that a class given as target keeps its own semicolon behind a comment that begins the semicolon's line, and that this line
    /// begins in the column of the closing brace, whether it was written deeper or shallower
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [Requirement("FMT-INDENT-040")]
    public async Task NestedClassTargetKeepsItsSemicolonBehindACommentThatBeginsItsLine()
    {
        await AssertFormatsTarget("class O\n{\n    class I\n    {\n        int _x;\n    }\n        /* c */ ;\n}",
                                  "I",
                                  "class O\n{\n    class I\n    {\n        int _x;\n    }\n    /* c */ ;\n}");
        await AssertFormatsTarget("class O\n{\n    class I\n    {\n        int _x;\n    }\n/* c */ ;\n}",
                                  "I",
                                  "class O\n{\n    class I\n    {\n        int _x;\n    }\n    /* c */ ;\n}");
    }

    /// <summary>
    /// Verifies that a class given as target keeps its own semicolon behind a directive, a conditional group without disabled text
    /// included, and that the semicolon gets the column of the closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-031")]
    [Requirement("FMT-INDENT-040")]
    public async Task NestedClassTargetKeepsItsSemicolonBelowADirective()
    {
        await AssertFormatsTarget("class O\n{\n    class I\n    {\n        int _x;\n    }\n#pragma warning disable CS0169\n        ;\n}",
                                  "I",
                                  "class O\n{\n    class I\n    {\n        int _x;\n    }\n#pragma warning disable CS0169\n    ;\n}");
        await AssertFormatsTarget("class O\n{\n    class I\n    {\n        int _x;\n    }\n#if X\n#endif\n        ;\n}",
                                  "I",
                                  "class O\n{\n    class I\n    {\n        int _x;\n    }\n#if X\n#endif\n    ;\n}");
    }

    /// <summary>
    /// Verifies that an empty class given as target keeps its braces and its own semicolon behind a comment, through both node-level entry
    /// points
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-STRUCT-031")]
    public async Task EmptyClassTargetKeepsItsBracesAndItsSemicolonBehindAComment()
    {
        await AssertFormatsTarget("class O\n{\n    class I\n    {\n    } /* c */;\n}",
                                  "I",
                                  "class O\n{\n    class I\n    {\n    } /* c */;\n}");
        await AssertFormatsNode("class O\n{\n    class I\n    {\n    } /* c */;\n}",
                                "I",
                                "    class I\n    {\n    } /* c */;");
    }

    /// <summary>
    /// Verifies the other side: an empty class given as target becomes a semicolon declaration, with one semicolon, where only whitespace
    /// and line breaks stand in front of its own semicolon, and a comment behind that semicolon stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-018")]
    [Requirement("FMT-STRUCT-031")]
    public async Task EmptyClassTargetBecomesASemicolonDeclarationWithOnlyWhitespaceInFrontOfItsSemicolon()
    {
        await AssertFormatsTarget("class O\n{\n    class I\n    {\n    }; // c\n}", "I", "class O\n{\n    class I; // c\n}");
        await AssertFormatsTarget("class O\n{\n    class I\n    {\n    }\n    ; // c\n}", "I", "class O\n{\n    class I; // c\n}");
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Selects the class with the given name in the document
    /// </summary>
    /// <param name="root">The document's root</param>
    /// <param name="name">Name of the class</param>
    /// <returns>The class</returns>
    private static ClassDeclarationSyntax SelectClass(SyntaxNode root, string name)
    {
        return root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single(declaration => declaration.Identifier.Text == name);
    }

    /// <summary>
    /// Creates a document with the given text in a new workspace
    /// </summary>
    /// <param name="text">Document text</param>
    /// <returns>The document</returns>
    private static Document CreateDocument(string text)
    {
        var workspace = new AdhocWorkspace();
        var project = workspace.AddProject("TestProject", LanguageNames.CSharp);

        return project.AddDocument("Test.cs", SourceText.From(text));
    }

    /// <summary>
    /// Formats the class with the given name under LF and CRLF line endings through
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/>, asserting the document's text after one pass and that a
    /// second pass leaves it unchanged
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="className">Name of the target class</param>
    /// <param name="expectedDocumentWithLf">Expected document with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertFormatsTarget(string inputWithLf, string className, string expectedDocumentWithLf)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var description = $"under {DescribeLineEnding(endOfLine)} line endings";
            var expected = NormalizeLineEndings(expectedDocumentWithLf, endOfLine);
            var firstPass = await FormatInDocument(NormalizeLineEndings(inputWithLf, endOfLine), className);

            Assert.AreEqual(expected, firstPass, $"Unexpected first pass of FormatNodeInDocumentAsync {description}.");

            var secondPass = await FormatInDocument(firstPass, className);

            Assert.AreEqual(expected, secondPass, $"The second pass of FormatNodeInDocumentAsync must not change the output {description}.");
        }
    }

    /// <summary>
    /// Formats the class with the given name under LF and CRLF line endings through <see cref="ReihitsuFormatter.FormatNode"/> on the
    /// attached target, asserting the node's text
    /// </summary>
    /// <param name="inputWithLf">Input with LF line endings</param>
    /// <param name="className">Name of the target class</param>
    /// <param name="expectedNodeWithLf">Expected text of the node, with LF line endings</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertFormatsNode(string inputWithLf, string className, string expectedNodeWithLf)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var root = await CreateDocument(NormalizeLineEndings(inputWithLf, endOfLine)).GetSyntaxRootAsync(TestContext.CancellationToken);
            var formattedNode = ReihitsuFormatter.FormatNode(SelectClass(root, className), cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(NormalizeLineEndings(expectedNodeWithLf, endOfLine),
                            formattedNode.ToFullString(),
                            $"Unexpected result of FormatNode on the attached target under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Formats the class with the given name in the given text through <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/>
    /// </summary>
    /// <param name="text">Document text</param>
    /// <param name="className">Name of the target class</param>
    /// <returns>The document's text after formatting</returns>
    private async Task<string> FormatInDocument(string text, string className)
    {
        var document = CreateDocument(text);
        var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
        var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                        SelectClass(root, className),
                                                                        cancellationToken: TestContext.CancellationToken)).Output;

        return (await result.GetTextAsync(TestContext.CancellationToken)).ToString();
    }

    #endregion // Methods
}