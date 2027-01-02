using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// The accessor list of a property or an indexer whose accessors are all auto accessors without attributes, comments, or
/// directives is on one line, on the line the declaration ends on, also when the declaration stays over several lines —
/// behind a wrap another requirement keeps, such as an indexer's parameter list that a comment keeps from being joined, or a
/// literal or a comment that itself spans lines — and whether the list was written on that line or over several lines
/// (FMT-BREAK-024). The lists this does not decide or change — an attributed accessor, a comment inside the list, trivia in
/// the gap in front of the opening brace — keep today's layout. A comment, a directive, or disabled text between a
/// declaration's type and its name, inside its type, or between an indexer's <c>this</c> and its <c>[</c> no longer keeps a
/// declaration over several lines: it refuses the input (FMT-UNSUP-017, FMT-UNSUP-024)
/// </summary>
[TestClass]
public class WrappedDeclarationAccessorListLayoutTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example of a declaration that stays over several lines: an indexer's parameter list that a
    /// comment keeps from being joined keeps one parameter per line, and each accessor list stays on, or joins, the line the
    /// declaration ends on
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void SpecificationExampleOfDeclarationsThatStayOverSeveralLines()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[int a, // a
                                          int b] { get; }

                                 int this[long a, // a
                                          long b]
                                 {
                                     get;
                                     set;
                                 }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[int a, // a
                                             int b] { get; }

                                    int this[long a, // a
                                             long b] { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an accessor list written partly over two lines behind an indexer whose parameter list a comment keeps over
    /// several lines joins the line of the closing bracket
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void PartlyWrappedListOfAnIndexerThatStaysOverSeveralLinesJoinsTheClosingBracketLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[int a, // a
                                          int b] { get;
                                     set; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[int a, // a
                                             int b] { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a one-line accessor list whose opening brace was written on the line below an indexer that stays over
    /// several lines joins the line of the closing bracket
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void OneLineListBelowAnIndexerThatStaysOverSeveralLinesJoinsTheClosingBracketLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[long a, // a
                                          long b]
                                 { get; set; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[long a, // a
                                             long b] { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the list, with an accessor modifier, of an indexer that stays over several lines stays on the line of the
    /// closing bracket
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListWithAccessorModifierOfAnIndexerThatStaysOverSeveralLinesStaysOnTheClosingBracketLine()
    {
        // Arrange
        const string input = """
                             abstract class L
                             {
                                 public abstract int this[short a, // a
                                                          short b] { get; protected set; }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> comment that spans lines inside an indexer's parameter list keeps the list on the line the
    /// declaration ends on
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListBehindParametersWithACommentSpanningLinesStaysOnTheDeclarationsLastLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[int a, /* x
                                                y */
                                          int b] { get; }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a declaration whose head a comment between its type and its name, or between an indexer's <c>this</c> and its <c>[</c>,
    /// would keep over several lines is refused instead of having its accessor list laid out, wherever the list was written and whatever
    /// follows it
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="input">The source text</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(DeclarationTypeNameCommentReason, "class C\n{\n    public int // c\n        P { get; set; }\n}", "// c", DisplayName = "List on the name line behind an end-of-line comment")]
    [DataRow(DeclarationTypeNameCommentReason, "class C\n{\n    public int // c\n        Q\n    {\n        get;\n        set;\n    } = 5;\n}", "// c", DisplayName = "Expanded list with an initializer behind an end-of-line comment")]
    [DataRow(DeclarationTypeNameCommentReason, "class C\n{\n    public int /** d */\n        D\n    {\n        get;\n        set;\n    }\n}", "/** d */", DisplayName = "Expanded list behind a delimited documentation comment")]
    [DataRow(DeclarationTypeNameCommentReason, "class C\n{\n    public int /* a\n    b */ P { get; set; }\n}", "/* a\n    b */", DisplayName = "List behind a delimited comment spanning lines")]
    [DataRow(DeclarationTypeNameCommentReason, "class C\n{\n    public int // c\n        X { get; set; } = 1 +\n                          2;\n}", "// c", DisplayName = "List behind an end-of-line comment with a wrapped binary initializer")]
    [DataRow(DeclarationTypeNameCommentReason, "class C\n{\n    public int // c\n        Q { get; set; } // t\n        = 5;\n}", "// c", DisplayName = "List followed by a comment and an initializer on the next line")]
    [DataRow(DeclarationTypeNameCommentReason, "partial class K\n{\n    public partial int // c\n        P { get; set; }\n}\n\npartial class K\n{\n    public partial int P\n    {\n        get => 1;\n        set\n        {\n        }\n    }\n}", "// c", DisplayName = "List of a partial property behind an end-of-line comment")]
    [DataRow(DeclarationTypeNameCommentReason, "record R\n{\n    public int // c\n        P\n    {\n        get;\n        init;\n    }\n}", "// c", DisplayName = "Init-only list of a record property behind an end-of-line comment")]
    [DataRow(IndexerBracketCommentReason, "interface I\n{\n    int this /* c */\n        [byte a] { get; }\n}", "/* c */", DisplayName = "List of an indexer behind a comment in front of the opening bracket")]
    public void DeclarationKeptOverSeveralLinesByACommentInAGapOfItsHeadIsUnsupported(string reason, string input, string reported)
    {
        AssertUnsupportedFor(reason, input, reported);
    }

    /// <summary>
    /// Verifies that a declaration whose head a directive or disabled text between its type and its name would keep over several lines is
    /// refused instead of having its accessor list laid out, wherever the list was written
    /// </summary>
    /// <param name="reason">The reason that is given</param>
    /// <param name="input">The source text</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(DeclarationTypeNameCommentReason, "class C\n{\n    public int\n#if X\n        S { get; init; }\n#else\n        S\n    {\n        get;\n        init;\n    }\n#endif\n}", "#if X", DisplayName = "Active name between conditional directives")]
    [DataRow(DeclarationTypeNameCommentReason, "class C\n{\n    public int\n#if false\n        dead\n#endif\n        F\n    {\n        get;\n        set;\n    }\n}", "#if false", DisplayName = "Expanded list behind disabled text")]
    [DataRow(DeclarationTypeNameCommentReason, "class C\n{\n    public int\n#pragma warning disable CS0168\n        G { get; set; }\n#pragma warning restore CS0168\n}", "#pragma warning disable CS0168", DisplayName = "List behind a pragma directive")]
    public void DeclarationKeptOverSeveralLinesByADirectiveInAGapOfItsHeadIsUnsupported(string reason, string input, string reported)
    {
        AssertUnsupportedFor(reason, input, reported);
    }

    /// <summary>
    /// Verifies that a declaration whose type a comment inside a type argument list or a tuple type would keep over several lines
    /// is refused instead of having its accessor list laid out
    /// </summary>
    /// <param name="input">The source text</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-024")]
    [DataRow("using System.Collections.Generic;\n\nclass C\n{\n    public List<int // c\n        > T { get; set; }\n}", DisplayName = "Comment inside a type argument list")]
    [DataRow("class C\n{\n    public (int, // c\n        int) U { get; set; }\n}", DisplayName = "Comment inside a tuple type")]
    public void DeclarationKeptOverSeveralLinesByACommentInsideItsTypeIsUnsupported(string input)
    {
        AssertUnsupportedFor(DeclarationTypeCommentReason, input, "// c");
    }

    /// <summary>
    /// Verifies that an init-only list written over several lines behind an indexer that stays over several lines joins the line
    /// of the closing bracket
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExpandedInitOnlyListOfAnIndexerThatStaysOverSeveralLinesJoinsTheClosingBracketLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[byte a, // a
                                          byte b]
                                 {
                                     get;
                                     init;
                                 }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[byte a, // a
                                             byte b] { get; init; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the list of an indexer whose default value is a binary expression wrapped in front of its operator stays
    /// on the line of the closing bracket
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListOfAnIndexerWithAWrappedBinaryDefaultValueStaysOnTheClosingBracketLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[short a = 1 +
                                                    2] { get; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[short a = 1
                                                       + 2] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the list of an indexer whose default value is a verbatim string spanning two lines stays on the
    /// literal's last line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListOfAnIndexerBehindAVerbatimStringSpanningLinesStaysOnTheLiteralsLastLine()
    {
        // Arrange
        const string input = """"
                             interface I
                             {
                                 int this[string a = @"x
                             y"] { get; }
                             }
                             """";

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the list of an indexer whose default value is a raw string literal spanning several lines stays on the
    /// line of the closing quotes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListOfAnIndexerBehindARawStringSpanningLinesStaysOnTheClosingQuotesLine()
    {
        // Arrange
        const string input = """"
                             interface I
                             {
                                 int this[int a,
                                          string b = """
                                                     x
                                                     """] { get; }
                             }
                             """";

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the expanded list of an explicit interface indexer whose parameter list a comment keeps one parameter per
    /// line joins the line of the closing bracket
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExpandedListOfAnExplicitInterfaceIndexerWithOneParameterPerLineJoinsTheClosingBracketLine()
    {
        // Arrange
        const string input = """
                             interface J
                             {
                                 int this[string a, string b] { get; }
                             }

                             interface I : J
                             {
                                 abstract int J.this[string a, // a
                                                     string b]
                                 {
                                     get;
                                 }
                             }
                             """;
        const string expected = """
                                interface J
                                {
                                    int this[string a, string b] { get; }
                                }

                                interface I : J
                                {
                                    abstract int J.this[string a, // a
                                                        string b] { get; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the expanded list of an abstract class indexer whose parameter list a comment keeps one parameter per line
    /// joins the line of the closing bracket
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExpandedListOfAnAbstractIndexerWithOneParameterPerLineJoinsTheClosingBracketLine()
    {
        // Arrange
        const string input = """
                             abstract class L
                             {
                                 public abstract int this[int a, // a
                                                          int b]
                                 {
                                     get;
                                     set;
                                 }
                             }
                             """;
        const string expected = """
                                abstract class L
                                {
                                    public abstract int this[int a, // a
                                                             int b] { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the attribute condition: an accessor list with an attributed accessor behind a declaration
    /// that stays over several lines is still laid out over several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListWithAnAttributedAccessorBehindAnIndexerThatStaysOverSeveralLinesIsLaidOut()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[int a, // a
                                          int b] { [System.Obsolete] get; set; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[int a, // a
                                             int b]
                                    {
                                        [System.Obsolete]
                                        get;
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the comment condition: an accessor list with a comment inside it behind a declaration that
    /// stays over several lines is laid out over several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-025")]
    public void ListWithAnInteriorCommentBehindAnIndexerThatStaysOverSeveralLinesIsLaidOut()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this[int a, // a
                                          int b] { get; /* in */ set; }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[int a, // a
                                             int b]
                                    {
                                        get; /* in */
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> comment between a one-line declaration and the opening brace of its list of auto accessors,
    /// which the list would join across, refuses the input, which is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public void ListBehindADelimitedCommentInFrontOfTheOpeningBraceIsUnsupported()
    {
        const string input = """
                             class C
                             {
                                 int Q /* q */ { get; set; }
                             }
                             """;

        AssertUnsupportedFor(AccessorListGapCommentReason, input, "/* q */");
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> comment in front of the opening brace of a list of auto accessors behind a declaration that
    /// stays over several lines refuses the input, which is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public void ListBehindADelimitedCommentInFrontOfTheOpeningBraceOfAWrappedDeclarationIsUnsupported()
    {
        const string input = """
                             interface I
                             {
                                 int this[int a, // a
                                          int b] /* gap */ { get; set; }
                             }
                             """;

        AssertUnsupportedFor(AccessorListGapCommentReason, input, "/* gap */");
    }

    /// <summary>
    /// Verifies that a directive on its own line in front of the opening brace of a list of auto accessors behind a declaration
    /// that stays over several lines refuses the input, which is returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-025")]
    public void ListBehindADirectiveInFrontOfTheOpeningBraceOfAWrappedDeclarationIsUnsupported()
    {
        const string input = """
                             interface I
                             {
                                 int this[int a, // a
                                          int b]
                             #if X
                             #endif
                                 {
                                     get;
                                     set;
                                 }
                             }
                             """;

        AssertUnsupportedFor(AccessorListGapCommentReason, input, "#if X");
    }

    /// <summary>
    /// Verifies that formatting a detached indexer through <see cref="ReihitsuFormatter.FormatNode"/>, as a code fix formats a
    /// member, joins its expanded list onto the line of the closing bracket of a parameter list that a comment keeps over
    /// several lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void FormatNodeJoinsTheExpandedListOfAnIndexerThatStaysOverSeveralLines()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings("interface I\n{\n    int this[int a, // a\n             int b]\n    {\n        get;\n        set;\n    }\n}",
                                                                       endOfLine),
                                                  cancellationToken: TestContext.CancellationToken);
            var target = tree.GetRoot(TestContext.CancellationToken).DescendantNodes().OfType<IndexerDeclarationSyntax>().Single();

            var result = ReihitsuFormatter.FormatNode(target, cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(NormalizeLineEndings("    int this[int a, // a\n             int b] { get; set; }", endOfLine),
                            result.ToFullString().TrimEnd('\r', '\n'),
                            $"Unexpected output under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> joins the wrapped parameter list of the target
    /// indexer and its expanded accessor list onto one line, and leaves both lists of the indexer behind the target as written
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-058")]
    public async Task FormatNodeInDocumentAsyncJoinsTheExpandedListOfTheTargetIndexerOnly()
    {
        const string input = """
                             interface I
                             {
                                 int this[int a,
                                          int b]
                                 {
                                     get;
                                 }

                                 int this[long a,
                                          long b]
                                 {
                                     get;
                                 }
                             }
                             """;
        const string expected = """
                                interface I
                                {
                                    int this[int a, int b] { get; }

                                    int this[long a,
                                             long b]
                                    {
                                        get;
                                    }
                                }
                                """;

        foreach (var endOfLine in _lineEndings)
        {
            using (var workspace = new AdhocWorkspace())
            {
                var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
                var document = project.AddDocument("Test.cs", SourceText.From(NormalizeLineEndings(input, endOfLine)));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var target = root?.DescendantNodes().OfType<IndexerDeclarationSyntax>().First();

                Assert.IsNotNull(target);

                var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                target,
                                                                                cancellationToken: TestContext.CancellationToken)).Output;
                var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(NormalizeLineEndings(expected, endOfLine),
                                resultText,
                                $"Unexpected output under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    #endregion // Methods
}