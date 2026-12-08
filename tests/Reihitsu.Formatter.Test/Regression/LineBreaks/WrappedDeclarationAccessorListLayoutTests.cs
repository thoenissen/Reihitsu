using System.Linq;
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
/// behind a comment or a directive that keeps a line break inside it, a wrap another requirement keeps, or a literal or a
/// comment that itself spans lines — and whether the list was written on that line or over several lines (FMT-BREAK-024).
/// The lists this does not decide or change — an attributed accessor, a comment inside the list, trivia in the gap in front
/// of the opening brace — keep today's layout
/// </summary>
[TestClass]
public class WrappedDeclarationAccessorListLayoutTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example of declarations that stay over several lines: a comment between the type and the
    /// name keeps its line break, an indexer's parameter list that a comment keeps from being joined keeps one parameter per
    /// line, and each accessor list stays on, or joins, the line the declaration ends on
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void SpecificationExampleOfDeclarationsThatStayOverSeveralLines()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int // c
                                     P { get; set; }

                                 public int // c
                                     Q
                                 {
                                     get;
                                     set;
                                 } = 5;
                             }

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
                                class C
                                {
                                    public int // c
                                        P { get; set; }

                                    public int // c
                                        Q { get; set; } = 5;
                                }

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
    /// Verifies that the accessor list of a property whose name a comment behind the type keeps on the next line stays on
    /// the name's line where it was written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListOnTheNameLineBehindAnEndOfLineCommentStays()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int // c
                                     P { get; set; }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an accessor list written over several lines behind a name that a comment keeps on its own line joins
    /// the name's line, and that the initializer follows it there
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExpandedListWithInitializerBehindAnEndOfLineCommentJoinsTheNameLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int // c
                                     Q
                                 {
                                     get;
                                     set;
                                 } = 5;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int // c
                                        Q { get; set; } = 5;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an accessor list written partly over two lines behind a wrapped declaration joins the name's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void PartlyWrappedListBehindAnEndOfLineCommentJoinsTheNameLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int // c
                                     V { get;
                                     set; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int // c
                                        V { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a one-line accessor list whose opening brace was written on the line below a wrapped declaration joins
    /// the name's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void OneLineListBelowTheNameBehindAnEndOfLineCommentJoinsTheNameLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int // c
                                     W
                                 { get; set; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int // c
                                        W { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> comment at the end of the type's line keeps the line break and that the list, with an
    /// accessor modifier, stays on the name's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListWithAccessorModifierBehindADelimitedCommentStaysOnTheNameLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int /* c */
                                     R { get; private set; }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment at the end of the type's line keeps the line break and that the expanded list
    /// joins the name's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExpandedListBehindADocumentationStyleDelimitedCommentJoinsTheNameLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int /** d */
                                     D
                                 {
                                     get;
                                     set;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int /** d */
                                        D { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> comment that spans lines inside the declaration keeps the list on the line the
    /// declaration ends on
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListBehindADelimitedCommentSpanningLinesStaysOnTheCommentsLastLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int /* a
                                 b */ P { get; set; }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the active name of a property between <c>#else</c> and <c>#endif</c> gets its expanded list on its line,
    /// while the copy in the inactive <c>#if</c> branch stays as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExpandedListOfTheActiveNameBetweenConditionalDirectivesJoinsTheNameLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int
                             #if X
                                     S { get; init; }
                             #else
                                     S
                                 {
                                     get;
                                     init;
                                 }
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int
                                #if X
                                        S { get; init; }
                                #else
                                        S { get; init; }
                                #endif
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that disabled text of an <c>#if false</c> block between the type and the name keeps the line breaks and that
    /// the expanded list joins the name's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExpandedListBehindDisabledTextJoinsTheNameLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int
                             #if false
                                     dead
                             #endif
                                     F
                                 {
                                     get;
                                     set;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int
                                #if false
                                        dead
                                #endif
                                        F { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>#pragma</c> directive between the type and the name keeps the line breaks and that the list stays
    /// on the name's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListBehindAPragmaDirectiveStaysOnTheNameLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int
                             #pragma warning disable CS0168
                                     G { get; set; }
                             #pragma warning restore CS0168
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a comment inside a type argument list keeps the line break, and that the list stays on the line of the
    /// closing angle bracket and the name, whose column does not move
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListBehindACommentInsideATypeArgumentListStaysOnTheNameLine()
    {
        // Arrange
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 public List<int // c
                                     > T { get; set; }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    public List<int // c
                                                > T { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment inside a tuple type keeps the line break, and that the list stays on the line of the tuple's
    /// last element and the name
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListBehindACommentInsideATupleTypeStaysOnTheNameLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public (int, // c
                                     int) U { get; set; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public (int, // c
                                            int) U { get; set; }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the list stays on the name's line when the initializer behind it is a binary expression wrapped in front
    /// of its operator, which starts its line under the left operand
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListBehindAnEndOfLineCommentKeepsAWrappedBinaryInitializerAlignedToItsLeftOperand()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int // c
                                     X { get; set; } = 1 +
                                                       2;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int // c
                                        X { get; set; } = 1
                                                          + 2;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment behind the list's closing brace keeps the initializer on the line below, and that the list
    /// stays on the name's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListFollowedByACommentAndAnInitializerOnTheNextLineStaysOnTheNameLine()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int // c
                                     Q { get; set; } // t
                                     = 5;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that the declaring part of a partial property whose name a comment keeps on its own line keeps its accessor
    /// list on the name's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListOfAPartialPropertyBehindAnEndOfLineCommentStaysOnTheNameLine()
    {
        // Arrange
        const string input = """
                             partial class K
                             {
                                 public partial int // c
                                     P { get; set; }
                             }

                             partial class K
                             {
                                 public partial int P
                                 {
                                     get => 1;
                                     set
                                     {
                                     }
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an init-only list of a record property behind a comment that keeps the name on its own line joins the
    /// name's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ExpandedInitOnlyListOfARecordPropertyBehindAnEndOfLineCommentJoinsTheNameLine()
    {
        // Arrange
        const string input = """
                             record R
                             {
                                 public int // c
                                     P
                                 {
                                     get;
                                     init;
                                 }
                             }
                             """;
        const string expected = """
                                record R
                                {
                                    public int // c
                                        P { get; init; }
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
    /// Verifies that a comment between <c>this</c> and the opening bracket of an indexer keeps the line break, and that the
    /// list stays on the line of the parameter list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void ListOfAnIndexerBehindACommentInFrontOfTheOpeningBracketStaysOnTheParameterListLine()
    {
        // Arrange
        const string input = """
                             interface I
                             {
                                 int this /* c */
                                     [byte a] { get; }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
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
    public void ListWithAnAttributedAccessorBehindAnEndOfLineCommentIsLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int // c
                                     Y { [System.Obsolete] get; set; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int // c
                                        Y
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
    public void ListWithAnInteriorCommentBehindAnEndOfLineCommentIsLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int // c
                                     Z { get; /* in */ set; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int // c
                                        Z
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
    /// Characterizes a <c>/* */</c> comment between a one-line declaration and the opening brace of its list, which the
    /// accessor-list requirement leaves undecided: the list is laid out over several lines, as before
    /// </summary>
    [TestMethod]
    public void ListBehindADelimitedCommentInFrontOfTheOpeningBraceIsLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int Q /* q */ { get; set; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int Q /* q */
                                    {
                                        get;
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Characterizes a <c>/* */</c> comment in front of the opening brace of a list behind a declaration that stays over
    /// several lines, which the accessor-list requirement leaves undecided: the list is laid out over several lines, as before
    /// </summary>
    [TestMethod]
    public void ListBehindADelimitedCommentInFrontOfTheOpeningBraceOfAWrappedDeclarationIsLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int // c
                                     Z1 /* gap */ { get; set; }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    public int // c
                                        Z1 /* gap */
                                    {
                                        get;
                                        set;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Characterizes a directive on its own line in front of the opening brace of a list behind a declaration that stays over
    /// several lines, which the accessor-list requirement leaves undecided: the list is laid out over several lines, as before
    /// </summary>
    [TestMethod]
    public void ListBehindADirectiveInFrontOfTheOpeningBraceOfAWrappedDeclarationIsLaidOut()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 public int // c
                                     H
                             #if X
                             #endif
                                 {
                                     get;
                                     set;
                                 }
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that formatting a detached property through <see cref="ReihitsuFormatter.FormatNode"/>, as a code fix formats
    /// a member, joins its expanded list onto the line of a name that a comment keeps on its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-024")]
    public void FormatNodeJoinsTheExpandedListOfAPropertyBehindAnEndOfLineComment()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings("class C\n{\n    public int // c\n        P\n    {\n        get;\n        set;\n    }\n}", endOfLine), cancellationToken: TestContext.CancellationToken);
            var target = tree.GetRoot(TestContext.CancellationToken).DescendantNodes().OfType<PropertyDeclarationSyntax>().Single();

            var result = ReihitsuFormatter.FormatNode(target, cancellationToken: TestContext.CancellationToken).Output;

            Assert.AreEqual(NormalizeLineEndings("    public int // c\n        P { get; set; }", endOfLine), result.ToFullString().TrimEnd('\r', '\n'), $"Unexpected output under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, System.Threading.CancellationToken)"/> joins the wrapped parameter list of the target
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

                var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, TestContext.CancellationToken)).Output;
                var resultText = (await result.GetTextAsync(TestContext.CancellationToken)).ToString();

                Assert.AreEqual(NormalizeLineEndings(expected, endOfLine), resultText, $"Unexpected output under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    #endregion // Methods
}