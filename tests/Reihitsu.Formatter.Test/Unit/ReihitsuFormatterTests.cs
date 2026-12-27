using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests for <see cref="ReihitsuFormatter"/>
/// </summary>
[TestClass]
public class ReihitsuFormatterTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// Formatted source whose property getter and setter each consist of a single statement in a block body
    /// </summary>
    private const string BlockBodiedAccessorSource = """
                                                     class C
                                                     {
                                                         private int _x;

                                                         public int X
                                                         {
                                                             get
                                                             {
                                                                 return _x;
                                                             }
                                                             set
                                                             {
                                                                 _x = value;
                                                             }
                                                         }
                                                     }
                                                     """;

    /// <summary>
    /// Document-level formatting result for <see cref="BlockBodiedAccessorSource"/>
    /// </summary>
    private const string ExpressionBodiedAccessorSource = """
                                                          class C
                                                          {
                                                              private int _x;

                                                              public int X
                                                              {
                                                                  get => _x;
                                                                  set => _x = value;
                                                              }
                                                          }
                                                          """;

    /// <summary>
    /// Formatted source whose get-only property keeps an accessor list with an expression-bodied getter
    /// </summary>
    private const string GetOnlyAccessorListSource = """
                                                     class C
                                                     {
                                                         private int _x;

                                                         public int X
                                                         {
                                                             get => _x;
                                                         }
                                                     }
                                                     """;

    /// <summary>
    /// Document-level formatting result for <see cref="GetOnlyAccessorListSource"/>
    /// </summary>
    private const string ExpressionBodiedPropertySource = """
                                                          class C
                                                          {
                                                              private int _x;

                                                              public int X => _x;
                                                          }
                                                          """;

    /// <summary>
    /// Formatted source with an expression-bodied indexer
    /// </summary>
    private const string ExpressionBodiedIndexerSource = """
                                                         class C
                                                         {
                                                             public int this[int index] => _items[index];

                                                             private int[] _items;
                                                         }
                                                         """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> returns the original tree when the input contains syntax errors
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-005")]
    public void FormatSyntaxTreeWithSyntaxErrorsReturnsOriginalTree()
    {
        // Arrange
        const string input = """
                             namespace Test;

                             public class Foo
                             {
                                 public void Bar(
                                 {
                                 }
                             }
                             """;

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;

        // Assert
        Assert.AreSame(tree, result, "Tree with syntax errors should be returned unchanged.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> preserves an unmatched opening region directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-005")]
    public void FormatSyntaxTreeWithUnmatchedRegionReturnsOriginalTree()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 #region Members

                                 void M()
                                 {
                                 }
                             }
                             """;
        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;

        // Assert
        Assert.AreSame(tree, result, "Syntax-invalid source with an unmatched region should remain unchanged.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> preserves an unmatched closing region directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-005")]
    public void FormatSyntaxTreeWithUnmatchedEndregionReturnsOriginalTree()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                 }

                                 #endregion
                             }
                             """;
        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;

        // Assert
        Assert.AreSame(tree, result, "Syntax-invalid source with an unmatched endregion should remain unchanged.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> returns the original tree when the source contains a single-line auto-generated marker
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-006")]
    public void FormatSyntaxTreeWithSingleLineAutoGeneratedMarkerReturnsOriginalTree()
    {
        // Arrange
        const string input = """
                             // <auto-generated />
                             namespace Test;
                             
                             public class Foo
                             {
                                 public int Bar()
                                 {
                                     var value = 1;
                                     return value;
                                 }
                             }
                             """;

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;

        // Assert
        Assert.AreSame(tree, result, "Tree with single-line auto-generated marker should be returned unchanged.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> returns the original tree when the source contains a multi-line auto-generated marker
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-006")]
    public void FormatSyntaxTreeWithMultiLineAutoGeneratedMarkerReturnsOriginalTree()
    {
        // Arrange
        const string input = """
                             /*
                              * <auto-generated>
                              *     This code was generated by a tool.
                              * </auto-generated>
                              */
                             namespace Test;
                             
                             public class Foo
                             {
                                 public int Bar()
                                 {
                                     var value = 1;
                                     return value;
                                 }
                             }
                             """;

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;

        // Assert
        Assert.AreSame(tree, result, "Tree with multi-line auto-generated marker should be returned unchanged.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> applies formatting to valid input
    /// </summary>
    [TestMethod]
    public void FormatSyntaxTreeValidInputReturnsFormattedTree()
    {
        // Arrange — missing blank line before `return`
        const string input = """
                             namespace Test;

                             public class Foo
                             {
                                 public int Bar()
                                 {
                                     var x = 1;
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace Test;

                                public class Foo
                                {
                                    public int Bar()
                                    {
                                        var x = 1;

                                        return x;
                                    }
                                }
                                """;

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.GetRoot(TestContext.CancellationToken).ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "Formatter output should match the fully formatted code.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> moves a complete trailing documentation comment above its following member
    /// </summary>
    [TestMethod]
    public void FormatSyntaxTreeMovesTrailingDocumentationAboveFollowingMember()
    {
        // Arrange
        const string input = """
                             internal class TestClass
                             {
                                 public int Value { get; set; } /// <summary>Trailing summary.</summary>

                                 public int Other { get; set; }
                             }
                             """;
        const string expected = """
                                internal class TestClass
                                {
                                    public int Value { get; set; }

                                    /// <summary>
                                    /// Trailing summary.
                                    /// </summary>
                                    public int Other { get; set; }
                                }
                                """;
        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.GetRoot(TestContext.CancellationToken).ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "Trailing documentation should move intact above its following member.");
    }

    /// <summary>
    /// Verifies the spec example: <see cref="ReihitsuFormatter.FormatNode"/> keeps a documentation comment written behind the token in
    /// front of its node in front of the node, and adds no line break in front of the comment, because it does not read that token
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-012")]
    public void FormatNodeWithPreviousTokenOutsideTargetPreservesTrailingDocumentation()
    {
        const string input = """
                             internal class TestClass
                             {
                                 public int Value { get; set; } /// <summary>Trailing summary.</summary>
                                 public int Other { get; set; }
                             }
                             """;
        const string expectedWithLf = "    /// <summary>\n    /// Trailing summary.\n    /// </summary>\n    public int Other { get; set; }";

        foreach (var endOfLine in _lineEndings)
        {
            var normalizedInput = NormalizeLineEndings(input, endOfLine);
            var expected = NormalizeLineEndings(expectedWithLf, endOfLine);
            var tree = CSharpSyntaxTree.ParseText(normalizedInput, cancellationToken: TestContext.CancellationToken);
            var property = tree.GetRoot(TestContext.CancellationToken)
                               .DescendantNodes()
                               .OfType<PropertyDeclarationSyntax>()
                               .Single(obj => obj.Identifier.ValueText == "Other");

            var result = ReihitsuFormatter.FormatNode(property, indentLevel: 1, cancellationToken: TestContext.CancellationToken).Output;
            var firstPass = result.ToFullString();

            Assert.AreEqual(expected,
                            firstPass,
                            $"Subtree formatting should preserve documentation under {DescribeLineEnding(endOfLine)} line endings.");

            var reparsedTree = CSharpSyntaxTree.ParseText(firstPass, cancellationToken: TestContext.CancellationToken);
            var reparsedProperty = reparsedTree.GetRoot(TestContext.CancellationToken)
                                               .DescendantNodes()
                                               .OfType<PropertyDeclarationSyntax>()
                                               .Single();
            var secondResult = ReihitsuFormatter.FormatNode(reparsedProperty,
                                                            indentLevel: 1,
                                                            cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(firstPass,
                            secondResult.ToFullString(),
                            $"Subtree formatting should be idempotent under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> preserves line endings stored only inside documentation trivia
    /// </summary>
    [TestMethod]
    public void FormatSyntaxTreePreservesDocumentationOnlyLineEndings()
    {
        const string inputWithLf = "/* banner */ /// trailing documentation\ninternal class TestClass;";
        const string expectedWithLf = "/* banner */\n/// trailing documentation\ninternal class TestClass;";

        foreach (var endOfLine in _lineEndings)
        {
            var input = NormalizeLineEndings(inputWithLf, endOfLine);
            var expected = NormalizeLineEndings(expectedWithLf, endOfLine);
            var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);
            var firstResult = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
            var firstPass = firstResult.GetRoot(TestContext.CancellationToken).ToFullString();

            Assert.AreEqual(expected, firstPass, $"Documentation-only input should preserve {DescribeLineEnding(endOfLine)} line endings.");

            var reparsedTree = CSharpSyntaxTree.ParseText(firstPass, cancellationToken: TestContext.CancellationToken);
            var secondResult = ReihitsuFormatter.FormatSyntaxTree(reparsedTree, cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(firstPass,
                            secondResult.GetRoot(TestContext.CancellationToken).ToFullString(),
                            $"Documentation-only input should be idempotent under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> normalizes documentation newlines to the predominant source style and remains idempotent after serialization and reparsing
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-007")]
    [Requirement("FMT-EOL-003")]
    public void FormatSyntaxTreeNormalizesDocumentationNewlinesToPredominantStyle()
    {
        var testCases = new[]
                        {
                            new
                            {
                                Input = "/* banner */ /// trailing documentation\ninternal class TestClass\r\n{\r\n}",
                                Expected = "/* banner */\r\n/// trailing documentation\r\ninternal class TestClass;",
                                Description = "CRLF",
                            },
                            new
                            {
                                Input = "/* banner */ /// trailing documentation\r\ninternal class TestClass\n{\n}",
                                Expected = "/* banner */\n/// trailing documentation\ninternal class TestClass;",
                                Description = "LF",
                            }
                        };

        foreach (var testCase in testCases)
        {
            var tree = CSharpSyntaxTree.ParseText(testCase.Input, cancellationToken: TestContext.CancellationToken);
            var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
            var firstPass = result.GetRoot(TestContext.CancellationToken).ToFullString();

            Assert.AreEqual(testCase.Expected,
                            firstPass,
                            $"Documentation newlines should normalize to predominant {testCase.Description} input.");

            var reparsedTree = CSharpSyntaxTree.ParseText(firstPass, cancellationToken: TestContext.CancellationToken);

            Assert.DoesNotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error,
                                  reparsedTree.GetDiagnostics(TestContext.CancellationToken),
                                  $"Reparsed {testCase.Description} output should not have syntax errors.");

            var secondResult = ReihitsuFormatter.FormatSyntaxTree(reparsedTree, cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(firstPass,
                            secondResult.GetRoot(TestContext.CancellationToken).ToFullString(),
                            $"Documentation newlines should be idempotent under {testCase.Description} input after reparsing.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> handles an empty file without throwing exceptions
    /// </summary>
    [TestMethod]
    public void FormatSyntaxTreeEmptyFileDoesNotThrow()
    {
        // Arrange
        var input = string.Empty;

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;

        // Assert — the formatter may normalize the file (e.g. add a trailing newline),
        // but it must not throw or produce syntax errors.
        Assert.DoesNotContain(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error,
                              result.GetDiagnostics(TestContext.CancellationToken),
                              "Formatted empty file should not have syntax errors.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> formats a given syntax node
    /// </summary>
    [TestMethod]
    public void FormatNodeFormatsGivenNode()
    {
        // Arrange — method with missing blank line before return
        const string input = """
                             namespace Test;
                    
                             public class Foo
                             {
                                 public int Bar()
                                 {
                                     var x = 1;
                                     return x;
                                 }
                             }
                             """;

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);
        var root = tree.GetRoot(TestContext.CancellationToken);
        var methodNode = root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single();

        // Act
        var result = ReihitsuFormatter.FormatNode(methodNode, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.ToFullString();

        // Assert
        Assert.AreNotEqual(methodNode.ToFullString(), actual, "FormatNode should have modified the method node.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> keeps both region directives between the members of a detached
    /// type, with their text as written, while it formats the code around them
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public void FormatNodePreservesRegionsInsideDetachedNode()
    {
        // Arrange
        const string inputWithLf = """
                                   class C
                                   {
                                   #region inner
                                       int value=1;
                                   #endregion
                                   }
                                   """;
        const string expectedWithLf = """
                                      class C
                                      {
                                          #region inner

                                          int value = 1;

                                          #endregion
                                      }
                                      """;

        foreach (var endOfLine in _lineEndings)
        {
            var input = NormalizeLineEndings(inputWithLf, endOfLine);
            var expected = NormalizeLineEndings(expectedWithLf, endOfLine);
            var detachedType = SyntaxFactory.ParseMemberDeclaration(input);

            Assert.IsNotNull(detachedType, "Expected the fixture to parse as a type declaration.");
            Assert.IsNull(detachedType.Parent, "Test setup must use a detached node.");

            // Act
            var firstResult = ReihitsuFormatter.FormatNode(detachedType, cancellationToken: TestContext.CancellationToken).Output;
            var firstPass = firstResult.ToFullString();

            // Assert
            Assert.AreEqual(expected,
                            firstPass,
                            $"Detached-node formatting should retain both directives under {DescribeLineEnding(endOfLine)} line endings.");
            AssertUsesLineEnding(firstPass, endOfLine);

            var reparsedType = SyntaxFactory.ParseMemberDeclaration(firstPass);

            Assert.IsNotNull(reparsedType, "Expected the first-pass output to parse as a type declaration.");

            var secondResult = ReihitsuFormatter.FormatNode(reparsedType, cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(firstPass,
                            secondResult.ToFullString(),
                            $"Detached-node formatting should be idempotent under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> formats a detached node that holds a line break other than
    /// its detected line ending as it formats the node without it, and writes every line break with the detected line ending
    /// </summary>
    [TestMethod]
    public void FormatNodeFormatsDetachedNodeHoldingAForeignLineBreak()
    {
        // Arrange
        const string inputWithLf = "class C\n{\n#region inner\n    int value=1;¶#endregion\n}";
        const string expectedWithLf = "class C\n{\n    #region inner\n\n    int value = 1;\n\n    #endregion\n}";

        foreach (var endOfLine in _lineEndings)
        {
            var expected = NormalizeLineEndings(expectedWithLf, endOfLine);
            var foreignLineBreaks = endOfLine == "\n" ? new[] { "\r\n", "\r", "\u2028" } : new[] { "\n", "\r", "\u2029" };

            foreach (var foreignLineBreak in foreignLineBreaks)
            {
                var description = $"{DescribeLineEnding(endOfLine)} line endings with {string.Join(" ", foreignLineBreak.Select(character => $"U+{(int)character:X4}"))} as the foreign line break";
                var detachedType = SyntaxFactory.ParseMemberDeclaration(NormalizeLineEndings(inputWithLf, endOfLine).Replace("¶", foreignLineBreak));

                Assert.IsNotNull(detachedType, "Expected the fixture to parse as a type declaration.");

                // Act
                var firstPass = ReihitsuFormatter.FormatNode(detachedType, cancellationToken: TestContext.CancellationToken).Output.ToFullString();

                // Assert
                Assert.AreEqual(expected, firstPass, $"Unexpected first pass under {description}.");
                AssertUsesLineEnding(firstPass, endOfLine);

                var reparsedType = SyntaxFactory.ParseMemberDeclaration(firstPass);

                Assert.IsNotNull(reparsedType, "Expected the first-pass output to parse as a type declaration.");
                Assert.AreEqual(firstPass,
                                ReihitsuFormatter.FormatNode(reparsedType, cancellationToken: TestContext.CancellationToken).Output.ToFullString(),
                                $"The second pass must not change the output under {description}.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> indents a node inside a switch section to the level the
    /// layout engine assigns, including the extra indentation the switch section adds to its statement body
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-012")]
    public void FormatNodeIndentsStatementInsideSwitchSectionToSwitchSectionLevel()
    {
        // Arrange — the if sits inside case 1, so its body level is class + method body + switch + switch-section = 4
        const string input = """
                             public class C
                             {
                                 public void M(int x)
                                 {
                                     switch (x)
                                     {
                                         case 1:
                                             if (x > 0)
                                             {
                                                 Foo();
                                             }

                                             break;
                                     }
                                 }
                             }
                             """;

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);
        var root = tree.GetRoot(TestContext.CancellationToken);
        var ifStatement = root.DescendantNodes().OfType<IfStatementSyntax>().Single();

        // Act
        var result = ReihitsuFormatter.FormatNode(ifStatement, cancellationToken: TestContext.CancellationToken).Output;
        var formattedText = result.ToFullString();

        // Assert — level 4 puts the if at column 16 and its body statement at column 20
        Assert.AreEqual(16, LeadingSpaces(formattedText, "if (x > 0)"), "The if should be indented to the switch-section body level.");
        Assert.AreEqual(20, LeadingSpaces(formattedText, "Foo();"), "Statements inside the if body should be one level deeper than the if.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> formats documentation comments for detached/generated nodes
    /// </summary>
    [TestMethod]
    public void FormatNodeWithDetachedDocumentationCommentNodeFormatsWithSynthesizedSyntaxTree()
    {
        // Arrange
        const string expectedDocumentationComment = """
                                                    /// <summary>
                                                    /// Summary text
                                                    /// </summary>
                                                    """;
        var detachedMethodNode = SyntaxFactory.MethodDeclaration(SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.VoidKeyword)),
                                                                 SyntaxFactory.Identifier("Foo"))
                                              .WithModifiers(SyntaxFactory.TokenList(SyntaxFactory.Token(SyntaxKind.PublicKeyword)))
                                              .WithLeadingTrivia(SyntaxFactory.ParseLeadingTrivia("""
                                                                                                  /// <summary>Summary text</summary>
                                                                                                  """))
                                              .WithBody(SyntaxFactory.Block());

        if (detachedMethodNode.Parent != null)
        {
            Assert.Fail("Test setup must use a detached/generated node.");
        }

        Assert.IsNotNull(detachedMethodNode.SyntaxTree, "Detached/generated nodes should receive a synthesized syntax tree from Roslyn.");

        // Act
        var result = ReihitsuFormatter.FormatNode(detachedMethodNode, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.ToFullString();

        // Assert
        Assert.AreEqual("Foo", ((MethodDeclarationSyntax)result).Identifier.ValueText, "Detached/generated node identity should be preserved.");
        Assert.Contains(expectedDocumentationComment, actual, "Documentation comments should be normalized for detached/generated nodes.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> aligns raw strings for detached/generated nodes
    /// </summary>
    [TestMethod]
    public void FormatNodeWithDetachedRawStringNodeFormatsWithSynthesizedSyntaxTree()
    {
        // Arrange
        var rawStringStatement = SyntaxFactory.ParseStatement(""""
                                                              var text = """
                                                              Hello
                                                              """;
                                                              """");
        var detachedMethodNode = SyntaxFactory.MethodDeclaration(SyntaxFactory.PredefinedType(SyntaxFactory.Token(SyntaxKind.VoidKeyword)),
                                                                 SyntaxFactory.Identifier("Foo"))
                                              .WithModifiers(SyntaxFactory.TokenList(SyntaxFactory.Token(SyntaxKind.PublicKeyword)))
                                              .WithBody(SyntaxFactory.Block(rawStringStatement));

        if (detachedMethodNode.Parent != null)
        {
            Assert.Fail("Test setup must use a detached/generated node.");
        }

        Assert.IsNotNull(detachedMethodNode.SyntaxTree, "Detached/generated nodes should receive a synthesized syntax tree from Roslyn.");

        // Act
        var result = ReihitsuFormatter.FormatNode(detachedMethodNode, cancellationToken: TestContext.CancellationToken).Output;
        var rawStringToken = result.DescendantNodes()
                                   .OfType<LiteralExpressionSyntax>()
                                   .Single()
                                   .Token;
        var rawStringLines = rawStringToken.Text.Split('\n');
        var openingColumn = rawStringToken.GetLocation().GetLineSpan().StartLinePosition.Character;
        var contentColumn = rawStringLines[1].TakeWhile(ch => ch == ' ').Count();
        var closingColumn = rawStringLines[^1].TakeWhile(ch => ch == ' ').Count();

        // Assert
        Assert.AreEqual("Foo", ((MethodDeclarationSyntax)result).Identifier.ValueText, "Detached/generated node identity should be preserved.");
        Assert.AreEqual(openingColumn, contentColumn, "Raw string content should align with the opening delimiter for detached/generated nodes.");
        Assert.AreEqual(openingColumn,
                        closingColumn,
                        "Raw string closing delimiter should align with the opening delimiter for detached/generated nodes.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> returns the original document when it contains syntax errors
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-005")]
    public async Task FormatDocumentAsyncWithSyntaxErrorsReturnsOriginalDocument()
    {
        // Arrange
        const string input = """
                             namespace Test;

                             public class Foo
                             {
                                 public void Bar(
                                 {
                                 }
                             }
                             """;

        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(input));

            // Act
            var result = (await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken)).Output;

            // Assert
            var originalText = await document.GetTextAsync(TestContext.CancellationToken);
            var resultText = await result.GetTextAsync(TestContext.CancellationToken);

            Assert.AreEqual(originalText.ToString(), resultText.ToString(), "Document with syntax errors should be returned unchanged.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> returns the original document when the source contains an auto-generated marker
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-006")]
    public async Task FormatDocumentAsyncWithAutoGeneratedMarkerReturnsOriginalDocument()
    {
        // Arrange
        const string input = """
                             // <auto-generated />
                             namespace Test;
                             
                             public class Foo
                             {
                                 public int Bar()
                                 {
                                     var value = 1;
                                     return value;
                                 }
                             }
                             """;

        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(input));

            // Act
            var result = (await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken)).Output;

            // Assert
            var originalText = await document.GetTextAsync(TestContext.CancellationToken);
            var resultText = await result.GetTextAsync(TestContext.CancellationToken);

            Assert.AreEqual(originalText.ToString(),
                            resultText.ToString(),
                            "Document with auto-generated marker should be returned unchanged.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> applies formatting to a valid document
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    public async Task FormatDocumentAsyncValidInputReturnsFormattedDocument()
    {
        // Arrange — missing blank line before `return`
        const string input = """
                             namespace Test;

                             public class Foo
                             {
                                 public int Bar()
                                 {
                                     var x = 1;
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace Test;

                                public class Foo
                                {
                                    public int Bar()
                                    {
                                        var x = 1;

                                        return x;
                                    }
                                }
                                """;

        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(input));

            // Act
            var result = (await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken)).Output;
            var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

            // Assert
            Assert.AreEqual(expected, resultText, "Formatter output should match the fully formatted document.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> keeps blank-line changes scoped to the target node
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-010")]
    public async Task FormatNodeInDocumentAsyncKeepsBlankLineChangesScopedToTargetNode()
    {
        // Arrange
        const string input = """
                             using System;
                             namespace Test
                             {
                                 public class Foo
                                 {
                                     public int Bar()
                                     {
                                         var x = 1;
                                         return x;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                namespace Test
                                {
                                    public class Foo
                                    {
                                        public int Bar()
                                        {
                                            var x = 1;

                                            return x;
                                        }
                                    }
                                }
                                """;

        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(input));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
            var namespaceDeclaration = root?.DescendantNodes().OfType<NamespaceDeclarationSyntax>().Single();

            if (namespaceDeclaration == null)
            {
                Assert.Fail("Expected a namespace declaration in the test document.");
            }

            // Act
            var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                            namespaceDeclaration,
                                                                            cancellationToken: TestContext.CancellationToken)).Output;
            var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

            // Assert
            Assert.AreEqual(expected, resultText, "Only blank-line changes within the namespace should be applied.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> keeps both region directives between the members
    /// of a type inside the target root, with their text as written, while it formats the code around them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-028")]
    public async Task FormatNodeInDocumentAsyncPreservesRegionsInsideTargetRoot()
    {
        // Arrange
        const string inputWithLf = """
                                   class C
                                   {
                                   #region inner
                                       int value=1;
                                   #endregion
                                   }
                                   """;
        const string expectedWithLf = """
                                      class C
                                      {
                                          #region inner

                                          int value = 1;

                                          #endregion
                                      }
                                      """;

        foreach (var endOfLine in _lineEndings)
        {
            var input = NormalizeLineEndings(inputWithLf, endOfLine);
            var expected = NormalizeLineEndings(expectedWithLf, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(input));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

                Assert.IsNotNull(root, "Expected a syntax root in the test document.");

                // Act
                var firstResult = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     root,
                                                                                     cancellationToken: TestContext.CancellationToken)).Output;
                var firstPass = (await firstResult.GetTextAsync(TestContext.CancellationToken)).ToString();

                // Assert
                Assert.AreEqual(expected,
                                firstPass,
                                $"Targeted formatting should retain both directives under {DescribeLineEnding(endOfLine)} line endings.");
                AssertUsesLineEnding(firstPass, endOfLine);

                var firstRoot = await firstResult.GetSyntaxRootAsync(TestContext.CancellationToken);

                Assert.IsNotNull(firstRoot, "Expected a syntax root after the first formatting pass.");

                var secondResult = (await ReihitsuFormatter.FormatNodeInDocumentAsync(firstResult,
                                                                                      firstRoot,
                                                                                      cancellationToken: TestContext.CancellationToken)).Output;
                var secondPass = (await secondResult.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(firstPass,
                                secondPass,
                                $"Targeted formatting should be idempotent under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> keeps using-ordering changes scoped to the target node
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-010")]
    public async Task FormatNodeInDocumentAsyncKeepsUsingOrderingChangesScopedToTargetNode()
    {
        // Arrange
        const string input = """
                             using Zeta;
                             using Alpha;

                             namespace Test
                             {
                                 using Zeta;
                                 using Alpha;

                                 public class Foo
                                 {
                                     public int Bar()
                                     {
                                         var x = 1;
                                         return x;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using Zeta;
                                using Alpha;

                                namespace Test
                                {
                                    using Alpha;

                                    using Zeta;

                                    public class Foo
                                    {
                                        public int Bar()
                                        {
                                            var x = 1;

                                            return x;
                                        }
                                    }
                                }
                                """;

        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(input));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
            var namespaceDeclaration = root?.DescendantNodes().OfType<NamespaceDeclarationSyntax>().Single();

            if (namespaceDeclaration == null)
            {
                Assert.Fail("Expected a namespace declaration in the test document.");
            }

            // Act
            var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                            namespaceDeclaration,
                                                                            cancellationToken: TestContext.CancellationToken)).Output;
            var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

            // Assert
            Assert.AreEqual(expected, resultText, "Only using directives within the namespace should be reordered.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> aligns raw strings within the target node without touching sibling members
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    public async Task FormatNodeInDocumentAsyncAlignsRawStringsWithinTargetNode()
    {
        // Arrange
        var input = CrLf(""""
                         namespace Test;

                         public class Foo
                         {
                             public string First()
                             {
                                 return """
                         Hello
                         """;
                             }

                             public string Second()
                             {
                                 return """
                         World
                         """;
                             }
                         }
                         """");

        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(input));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
            var methods = root?.DescendantNodes().OfType<MethodDeclarationSyntax>().ToArray();

            if (methods == null || methods.Length != 2)
            {
                Assert.Fail("Expected two method declarations in the test document.");
            }

            var originalSecondRawString = methods[1].DescendantNodes()
                                                    .OfType<LiteralExpressionSyntax>()
                                                    .Single()
                                                    .Token
                                                    .Text;

            // Act
            var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                            methods[0],
                                                                            cancellationToken: TestContext.CancellationToken)).Output;
            var resultRoot = await result.GetSyntaxRootAsync(TestContext.CancellationToken);
            var resultMethods = resultRoot?.DescendantNodes().OfType<MethodDeclarationSyntax>().ToArray();

            if (resultMethods == null || resultMethods.Length != 2)
            {
                Assert.Fail("Expected two method declarations in the formatted document.");
            }

            var formattedFirstRawString = resultMethods[0].DescendantNodes()
                                                          .OfType<LiteralExpressionSyntax>()
                                                          .Single()
                                                          .Token;
            var formattedSecondRawString = resultMethods[1].DescendantNodes()
                                                           .OfType<LiteralExpressionSyntax>()
                                                           .Single()
                                                           .Token
                                                           .Text;
            var rawStringLines = formattedFirstRawString.Text.Split('\n');
            var openingColumn = formattedFirstRawString.GetLocation().GetLineSpan().StartLinePosition.Character;
            var contentColumn = rawStringLines[1].TakeWhile(ch => ch == ' ').Count();
            var closingColumn = rawStringLines[^1].TakeWhile(ch => ch == ' ').Count();

            // Assert
            Assert.AreEqual(openingColumn,
                            contentColumn,
                            "Targeted raw-string content should align with the opening delimiter.");
            Assert.AreEqual(openingColumn,
                            closingColumn,
                            "Targeted raw-string closing delimiter should align with the opening delimiter.");
            Assert.AreEqual(originalSecondRawString,
                            formattedSecondRawString,
                            "Only the targeted method should receive raw-string alignment changes.");
        }
    }

    /// <summary>
    /// Verifies that contextual node formatting tracks the target across structural transforms
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-010")]
    public async Task FormatNodeInDocumentWithContextAsyncTracksTargetAcrossStructuralTransforms()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int first, second;
                                 int target
                                     = 1;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int first, second;
                                    int target = 1;
                                }
                                """;

        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(input));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
            var classDeclaration = root?.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
            var target = classDeclaration?.DescendantNodes()
                                         .OfType<VariableDeclaratorSyntax>()
                                         .Single(variable => variable.Identifier.ValueText == "target");

            if (classDeclaration == null || target == null)
            {
                Assert.Fail("Expected a class declaration and target variable in the test document.");
            }

            // Act
            var result = (await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                       target,
                                                                                       classDeclaration,
                                                                                       cancellationToken: TestContext.CancellationToken)).Output;
            var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

            // Assert
            Assert.AreEqual(expected,
                            resultText,
                            "The target variable should remain stable when a preceding field is split.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> returns the original document when the document has syntax errors
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    public async Task FormatNodeInDocumentAsyncWithSyntaxErrorsReturnsOriginalDocument()
    {
        const string input = """
                             namespace Test;

                             public class Foo
                             {
                                 public void Bar(
                                 {
                                 }
                             }
                             """;

        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(input));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

            Assert.IsNotNull(root);

            var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document, root, cancellationToken: TestContext.CancellationToken)).Output;
            var originalText = await document.GetTextAsync(TestContext.CancellationToken);
            var resultText = await result.GetTextAsync(TestContext.CancellationToken);

            Assert.AreEqual(originalText.ToString(),
                            resultText.ToString(),
                            "Syntax-invalid documents must remain unchanged.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> formats the root of a document whose header marks it as
    /// generated when the root is the target, because the node-level entry points do not check the marker
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-006")]
    public async Task FormatNodeInDocumentAsyncWithAutoGeneratedMarkerFormatsTheRootAsTarget()
    {
        const string input = "// <auto-generated />\nclass C\n{\n    void M(){int x=1;}\n}";
        const string expected = "// <auto-generated />\nclass C\n{\n    void M()\n    {\n        int x = 1;\n    }\n}";

        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(input));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

            Assert.IsNotNull(root);

            var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document, root, cancellationToken: TestContext.CancellationToken)).Output;
            var resultText = await result.GetTextAsync(TestContext.CancellationToken);

            Assert.AreEqual(expected, resultText.ToString(), "The root of a generated document must be formatted when it is the target.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> formats the whole document when the target node is the root
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    public async Task FormatNodeInDocumentAsyncFormatsWholeDocumentWhenTargetIsRoot()
    {
        const string input = """
                             namespace Test;

                             public class Foo
                             {
                                 public int Bar()
                                 {
                                     var x = 1;
                                     return x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace Test;

                                public class Foo
                                {
                                    public int Bar()
                                    {
                                        var x = 1;

                                        return x;
                                    }
                                }
                                """;

        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(input));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

            Assert.IsNotNull(root);

            var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document, root, cancellationToken: TestContext.CancellationToken)).Output;
            var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

            Assert.AreEqual(expected,
                            resultText,
                            "Root-target formatting should behave like document-wide formatting.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> preserves \r\n line endings
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-007")]
    public void FormatSyntaxTreeDetectsCarriageReturnLineFeed()
    {
        // Arrange — input uses \r\n line endings
        var input = CrLf("""
                         namespace Test;

                         public class Foo
                         {
                             public int Bar()
                             {
                                 var x = 1;
                                 return x;
                             }
                         }
                         """);
        var expected = CrLf("""
                            namespace Test;

                            public class Foo
                            {
                                public int Bar()
                                {
                                    var x = 1;

                                    return x;
                                }
                            }
                            """);

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.GetRoot(TestContext.CancellationToken).ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "Output should preserve CRLF line endings and full formatted content.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> preserves \n line endings
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-007")]
    public void FormatSyntaxTreeDetectsLineFeed()
    {
        // Arrange — input uses \n line endings
        var input = Lf("""
                       namespace Test;

                       public class Foo
                       {
                           public int Bar()
                           {
                               var x = 1;
                               return x;
                           }
                       }
                       """);
        var expected = Lf("""
                          namespace Test;

                          public class Foo
                          {
                              public int Bar()
                              {
                                  var x = 1;

                                  return x;
                              }
                          }
                          """);

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.GetRoot(TestContext.CancellationToken).ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "Output should preserve LF line endings and full formatted content.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> normalizes mixed line endings to the predominant style
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-007")]
    [Requirement("FMT-EOL-001")]
    public void FormatSyntaxTreeNormalizesMixedLineEndingsToPredominantStyle()
    {
        // Arrange — the source mixes CRLF and LF, but LF is predominant
        const string input = "namespace Test;\n\npublic class Foo\r\n{\n    public int Bar()\r\n    {\n        var x = 1;\r\n        return x;\n    }\n}\r\n";
        var expected = Lf("""
                          namespace Test;

                          public class Foo
                          {
                              public int Bar()
                              {
                                  var x = 1;

                                  return x;
                              }
                          }
                          """);

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.GetRoot(TestContext.CancellationToken).ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "Output should normalize all line endings to the predominant style.");
        Assert.DoesNotContain("\r\n", actual, "Output should not contain non-predominant CRLF line endings.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> writes LF for every line break of a source whose line breaks are all a lone carriage return
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-007")]
    public void FormatSyntaxTreeWritesLineFeedWhenEveryLineBreakIsALoneCarriageReturn()
    {
        // Arrange — every line break of the input is a lone \r
        var input = Lf("""
                       namespace Test;

                       public class Foo
                       {
                           public int Bar()
                           {
                               var x = 1;
                               return x;
                           }
                       }
                       """).Replace("\n", "\r");
        var expected = Lf("""
                          namespace Test;

                          public class Foo
                          {
                              public int Bar()
                              {
                                  var x = 1;

                                  return x;
                              }
                          }
                          """);

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.GetRoot(TestContext.CancellationToken).ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "Every line break of the output should be LF.");
        Assert.DoesNotContain("\r", actual, "Output should not keep a lone carriage return.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> writes LF for every line break when two lone carriage returns, counted as LF, outnumber one CRLF
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-007")]
    public void FormatSyntaxTreeWritesLineFeedWhenLoneCarriageReturnsOutnumberCarriageReturnLineFeed()
    {
        // Arrange — two lone \r line breaks and one \r\n
        const string input = "class C\r{\rvoid M(){}\r\n}";
        const string expected = "class C\n{\n    void M()\n    {\n    }\n}";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.GetRoot(TestContext.CancellationToken).ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "Every line break of the output should be LF.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> writes CRLF for every line break when two lone carriage returns, counted as LF, tie with two CRLF
    /// </summary>
    [TestMethod]
    [Requirement("FMT-PIPE-007")]
    public void FormatSyntaxTreeWritesCarriageReturnLineFeedWhenLoneCarriageReturnsTieWithCarriageReturnLineFeed()
    {
        // Arrange — two lone \r line breaks and two \r\n
        const string input = "class C\r{\rvoid M(){}\r\n}\r\n";
        const string expected = "class C\r\n{\r\n    void M()\r\n    {\r\n    }\r\n}";

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.GetRoot(TestContext.CancellationToken).ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "Every line break of the output should be CRLF.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> throws <see cref="OperationCanceledException"/> when cancellation is requested
    /// </summary>
    [TestMethod]
    public void FormatSyntaxTreeCancellationRequestedThrowsOperationCanceled()
    {
        // Arrange
        var input = CrLf("""
                         namespace Test;

                         public class Foo
                         {
                             public int Bar()
                             {
                                 var x = 1;
                                 return x;
                             }
                         }
                         """);

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        using (var cts = new System.Threading.CancellationTokenSource())
        {
            cts.Cancel();

            Assert.ThrowsExactly<OperationCanceledException>(() => ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: cts.Token).Output);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> collapses extra blank lines before a commented statement without merging lines
    /// </summary>
    [TestMethod]
    public void FormatSyntaxTreeCollapsesExtraBlankLinesBeforeCommentedStatement()
    {
        // Arrange
        var input = CrLf("""
                         class C
                         {
                             void M()
                             {
                                 var value = 0;


                                 // Keep comment on its own line
                                 if (value > 0)
                                 {
                                 }
                             }
                         }
                         """);
        var expected = CrLf("""
                            class C
                            {
                                void M()
                                {
                                    var value = 0;

                                    // Keep comment on its own line
                                    if (value > 0)
                                    {
                                    }
                                }
                            }
                            """);

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        // Act
        var result = ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken).Output;
        var actual = result.GetRoot(TestContext.CancellationToken).ToFullString();

        // Assert
        Assert.AreEqual(expected, actual, "Full formatter output should collapse extra blank lines without merging the comment and statement.");
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatSyntaxTree"/> converts a single-statement accessor block to an
    /// expression body, because document-level formatting runs every structural transform
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-016")]
    public void FormatSyntaxTreeConvertsSingleStatementAccessorToExpressionBody()
    {
        foreach (var endOfLine in _lineEndings)
        {
            // Arrange
            var input = NormalizeLineEndings(BlockBodiedAccessorSource, endOfLine);
            var expected = NormalizeLineEndings(ExpressionBodiedAccessorSource, endOfLine);
            var syntaxTree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

            // Act
            var result = ReihitsuFormatter.FormatSyntaxTree(syntaxTree, cancellationToken: TestContext.CancellationToken).Output;

            // Assert
            Assert.AreEqual(expected,
                            result.GetText(TestContext.CancellationToken).ToString(),
                            $"Document-level formatting must convert the accessor under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> converts a single-statement accessor block to an
    /// expression body, because document-level formatting runs every structural transform
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-016")]
    public async Task FormatDocumentAsyncConvertsSingleStatementAccessorToExpressionBody()
    {
        foreach (var endOfLine in _lineEndings)
        {
            // Arrange
            var input = NormalizeLineEndings(BlockBodiedAccessorSource, endOfLine);
            var expected = NormalizeLineEndings(ExpressionBodiedAccessorSource, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(input));

                // Act
                var result = (await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken)).Output;
                var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                // Assert
                Assert.AreEqual(expected,
                                resultText,
                                $"Document-level formatting must convert the accessor under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> keeps a single-statement accessor block, because node-level
    /// formatting serves code fixes, which must not rewrite accessors they were not asked to change
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-016")]
    [Requirement("FMT-PIPE-011")]
    public void FormatNodeKeepsSingleStatementAccessorBlock()
    {
        foreach (var endOfLine in _lineEndings)
        {
            // Arrange
            var input = NormalizeLineEndings(BlockBodiedAccessorSource, endOfLine);
            var root = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
            var property = root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single();

            // Act
            var result = ReihitsuFormatter.FormatNode(property, cancellationToken: TestContext.CancellationToken).Output;

            // Assert
            var accessor = result.DescendantNodes().OfType<AccessorDeclarationSyntax>().First();

            Assert.IsNotNull(accessor.Body,
                             $"Node-level formatting must keep the accessor block under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.IsNull(accessor.ExpressionBody,
                          $"Node-level formatting must not add an expression body under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> keeps a single-statement accessor block when the
    /// target is the containing property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-016")]
    [Requirement("FMT-PIPE-011")]
    public async Task FormatNodeInDocumentAsyncKeepsSingleStatementAccessorBlock()
    {
        await AssertNodeLevelFormattingKeepsSource(BlockBodiedAccessorSource,
                                                   static root => root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single(),
                                                   static async (document,
                                                                 target,
                                                                 cancellationToken) => (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                                                                          target,
                                                                                                                                          cancellationToken: cancellationToken)).Output);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> keeps a single-statement accessor block when the
    /// target is the document root, because the decision follows the entry point rather than the kind of the target node
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-011")]
    public async Task FormatNodeInDocumentAsyncOnRootKeepsSingleStatementAccessorBlock()
    {
        await AssertNodeLevelFormattingKeepsSource(BlockBodiedAccessorSource,
                                                   static root => root,
                                                   static async (document,
                                                                 target,
                                                                 cancellationToken) => (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                                                                          target,
                                                                                                                                          cancellationToken: cancellationToken)).Output);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> keeps a single-statement accessor
    /// block when the property is formatted within the context of its containing class
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-016")]
    [Requirement("FMT-PIPE-011")]
    public async Task FormatNodeInDocumentWithContextAsyncKeepsSingleStatementAccessorBlock()
    {
        await AssertNodeLevelFormattingKeepsSource(BlockBodiedAccessorSource,
                                                   static root => root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single(),
                                                   static async (document,
                                                                 target,
                                                                 cancellationToken) => (await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                                                                     target,
                                                                                                                                                     target.Ancestors()
                                                                                                                                                           .OfType<ClassDeclarationSyntax>()
                                                                                                                                                           .First(),
                                                                                                                                                     cancellationToken: cancellationToken)).Output);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> keeps the blank line above a nested member
    /// whose accessor body a structural transform braces, under both LF and CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    public async Task FormatNodeInDocumentAsyncKeepsBlankLineAboveTargetWhenStructuralTransformRewritesIt()
    {
        const string inputWithLf = """
                                   public class TestClass
                                   {
                                       private string _d;

                                       public string Description
                                       {
                                           set
                                           {
                                               if (value != null)
                                                   _d = value;
                                           }

                                           get
                                           {
                                               return _d;
                                           }
                                       }
                                   }
                                   """;
        const string expectedWithLf = """
                                      public class TestClass
                                      {
                                          private string _d;

                                          public string Description
                                          {
                                              set
                                              {
                                                  if (value != null)
                                                  {
                                                      _d = value;
                                                  }
                                              }

                                              get
                                              {
                                                  return _d;
                                              }
                                          }
                                      }
                                      """;

        foreach (var endOfLine in _lineEndings)
        {
            var input = NormalizeLineEndings(inputWithLf, endOfLine);
            var expected = NormalizeLineEndings(expectedWithLf, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(input));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var property = root?.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single();

                if (property == null)
                {
                    Assert.Fail("Expected a property declaration in the test document.");
                }

                // Act — the set accessor's if-statement body is braced by a structural transform, without
                // reordering the accessors, so the only expected change is the braced if-body
                var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                property,
                                                                                cancellationToken: TestContext.CancellationToken)).Output;
                var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                // Assert
                Assert.AreEqual(expected,
                                resultText,
                                $"The blank line above the target property should be kept under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> keeps an expression-bodied indexer, because
    /// node-level formatting serves code fixes, which must not rewrite an indexer's body form
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    public async Task FormatNodeInDocumentAsyncKeepsExpressionBodiedIndexer()
    {
        await AssertNodeLevelFormattingKeepsSource(ExpressionBodiedIndexerSource,
                                                   static root => root.DescendantNodes().OfType<IndexerDeclarationSyntax>().Single(),
                                                   static async (document,
                                                                 target,
                                                                 cancellationToken) => (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                                                                          target,
                                                                                                                                          cancellationToken: cancellationToken)).Output);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> converts a get-only property to an
    /// expression-bodied property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-016")]
    public async Task FormatDocumentAsyncConvertsGetOnlyPropertyToExpressionBodiedProperty()
    {
        foreach (var endOfLine in _lineEndings)
        {
            // Arrange
            var input = NormalizeLineEndings(GetOnlyAccessorListSource, endOfLine);
            var expected = NormalizeLineEndings(ExpressionBodiedPropertySource, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(input));

                // Act
                var result = (await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken)).Output;
                var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                // Assert
                Assert.AreEqual(expected,
                                resultText,
                                $"Document-level formatting must convert the get-only property under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> keeps the accessor list of a get-only property, because
    /// node-level formatting serves code fixes, which must not rewrite a property's body form
    /// </summary>
    [TestMethod]
    [Requirement("FMT-STRUCT-016")]
    [Requirement("FMT-PIPE-011")]
    public void FormatNodeKeepsGetOnlyAccessorList()
    {
        foreach (var endOfLine in _lineEndings)
        {
            // Arrange
            var input = NormalizeLineEndings(GetOnlyAccessorListSource, endOfLine);
            var root = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
            var property = root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single();

            // Act
            var result = (PropertyDeclarationSyntax)ReihitsuFormatter.FormatNode(property, cancellationToken: TestContext.CancellationToken).Output;

            // Assert
            Assert.IsNotNull(result.AccessorList,
                             $"Node-level formatting must keep the accessor list under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.IsNull(result.ExpressionBody,
                          $"Node-level formatting must not add a member expression body under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> keeps the accessor list of a get-only
    /// property when the target is the property
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-016")]
    [Requirement("FMT-PIPE-011")]
    public async Task FormatNodeInDocumentAsyncKeepsGetOnlyAccessorList()
    {
        await AssertNodeLevelFormattingKeepsSource(GetOnlyAccessorListSource,
                                                   static root => root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single(),
                                                   static async (document,
                                                                 target,
                                                                 cancellationToken) => (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                                                                          target,
                                                                                                                                          cancellationToken: cancellationToken)).Output);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> keeps the accessor list of a get-only
    /// property when the target is the document root
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-011")]
    public async Task FormatNodeInDocumentAsyncOnRootKeepsGetOnlyAccessorList()
    {
        await AssertNodeLevelFormattingKeepsSource(GetOnlyAccessorListSource,
                                                   static root => root,
                                                   static async (document,
                                                                 target,
                                                                 cancellationToken) => (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                                                                          target,
                                                                                                                                          cancellationToken: cancellationToken)).Output);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentWithContextAsync"/> keeps the accessor list of a
    /// get-only property formatted within the context of its containing class
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-016")]
    [Requirement("FMT-PIPE-011")]
    public async Task FormatNodeInDocumentWithContextAsyncKeepsGetOnlyAccessorList()
    {
        await AssertNodeLevelFormattingKeepsSource(GetOnlyAccessorListSource,
                                                   static root => root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single(),
                                                   static async (document,
                                                                 target,
                                                                 cancellationToken) => (await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                                                                     target,
                                                                                                                                                     target.Ancestors()
                                                                                                                                                           .OfType<ClassDeclarationSyntax>()
                                                                                                                                                           .First(),
                                                                                                                                                     cancellationToken: cancellationToken)).Output);
    }

    /// <summary>
    /// Normalizes line endings in the provided text to LF
    /// </summary>
    /// <param name="text">The text to normalize</param>
    /// <returns>The text with LF line endings</returns>
    private static string Lf(string text)
    {
        return text.Replace("\r\n", "\n");
    }

    /// <summary>
    /// Normalizes line endings in the provided text to CRLF
    /// </summary>
    /// <param name="text">The text to normalize</param>
    /// <returns>The text with CRLF line endings</returns>
    private static string CrLf(string text)
    {
        return Lf(text).Replace("\n", "\r\n");
    }

    /// <summary>
    /// Counts the number of leading spaces on the first line that contains the given marker
    /// </summary>
    /// <param name="text">The text to scan</param>
    /// <param name="marker">The marker identifying the line to measure</param>
    /// <returns>The number of leading spaces on the matched line</returns>
    private static int LeadingSpaces(string text, string marker)
    {
        var line = Lf(text).Split('\n').First(candidate => candidate.Contains(marker));

        return line.TakeWhile(static character => character == ' ').Count();
    }

    /// <summary>
    /// Formats the node selected from the source through a node-level entry point under every line ending and asserts that
    /// the document text stays unchanged
    /// </summary>
    /// <param name="source">The already formatted source</param>
    /// <param name="selectTarget">Selects the node to format from the document root</param>
    /// <param name="format">Invokes the node-level entry point</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertNodeLevelFormattingKeepsSource(string source,
                                                            System.Func<SyntaxNode, SyntaxNode> selectTarget,
                                                            System.Func<Document, SyntaxNode, System.Threading.CancellationToken, Task<Document>> format)
    {
        foreach (var endOfLine in _lineEndings)
        {
            // Arrange
            var input = NormalizeLineEndings(source, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(input));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);

                if (root == null)
                {
                    Assert.Fail("Expected a syntax root in the test document.");
                }

                // Act
                var result = await format(document, selectTarget(root), TestContext.CancellationToken);
                var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                // Assert
                Assert.AreEqual(input,
                                resultText,
                                $"Node-level formatting must keep the source unchanged under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    #endregion // Methods
}