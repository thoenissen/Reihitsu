using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Indentation;

/// <summary>
/// Tests for anchors that are the first token of a line that a comment leads: the comment takes the column the line starts
/// in, the anchor is measured behind the comment where it stands, and every line aligned to the anchor follows it, through the
/// whole pipeline over two passes
/// </summary>
[TestClass]
public class CommentLedFirstTokenAnchorTests : FormatterTestsBase
{
    #region Initializer braces

    /// <summary>
    /// Verifies the spec example: a comment leads the line of a complex element initializer's opening brace, so the element's
    /// expressions start one level deeper than the brace and its closing brace starts under it, while the next element, whose
    /// comment stands on the line above, keeps its brace at the line's column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-INDENT-023")]
    public void ComplexElementAlignsToItsBraceBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M()
                                 {
                                     var d = new Dictionary<int, int>
                                             {
                                                 /* e */ {
                                                     1,
                                                     2
                                                 },

                                                 // f
                                                 {
                                                     3,
                                                     4
                                                 }
                                             };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var d = new Dictionary<int, int>
                                                {
                                                    /* e */ {
                                                                1,
                                                                2
                                                            },

                                                    // f
                                                    {
                                                        3,
                                                        4
                                                    }
                                                };
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec sentence on a token behind the last line of a multi-line comment: the complex element's brace is
    /// measured where that line puts it, and the expressions and the closing brace follow the brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-INDENT-023")]
    public void ComplexElementAlignsToItsBraceBehindTheLastLineOfAMultiLineComment()
    {
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M()
                                 {
                                     var d = new Dictionary<int, int>
                                             {
                                                 /* a
                                                    b */ {
                                                     1,
                                                     2
                                                 }
                                             };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var d = new Dictionary<int, int>
                                                {
                                                    /* a
                                                       b */ {
                                                                1,
                                                                2
                                                            }
                                                };
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a complex element whose brace stands behind the last line of a multi-line comment is measured from that
    /// brace also when the collection initializer's opening brace moves
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-030")]
    [Requirement("FMT-INDENT-023")]
    public void ComplexElementAlignsToItsBraceBehindTheLastLineOfAMultiLineCommentWhenTheInitializerBraceMoves()
    {
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M()
                                 {
                                     var d = new Dictionary<int, int>
                                           {
                                                 /* a
                                                    b */ {
                                                     1,
                                                     2
                                                 }
                                             };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var d = new Dictionary<int, int>
                                                {
                                                    /* a
                                                       b */ {
                                                                1,
                                                                2
                                                            }
                                                };
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the spec example: a comment leads the line of a complex element initializer's opening brace, takes the
    /// element's column, 33, the brace stands in column 41, and the elements and the closing brace follow the brace
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-023")]
    [Requirement("FMT-INDENT-030")]
    public void ComplexElementOfAFieldInitializerAlignsToItsBraceBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 Dictionary<int, int> D = new()
                                                          {
                                                              /* c */ {
                                                              3,
                                                              4
                                                              }
                                                          };
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    Dictionary<int, int> D = new()
                                                             {
                                                                 /* c */ {
                                                                             3,
                                                                             4
                                                                         }
                                                             };
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a comment in front of the opening brace of a nested initializer assigned to a member stands behind the
    /// <c>=</c> of the assignment, so the input is refused and returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-020")]
    public void NestedInitializerBehindCommentThatLeadsTheLineIsUnsupported()
    {
        const string input = """
                             class P
                             {
                                 public int X { get; set; }

                                 public P Child { get; set; } = new P();
                             }

                             class C
                             {
                                 void M()
                                 {
                                     var p = new P
                                             {
                                                 Child =
                                                 /* c */ {
                                                     X = 2
                                                 }
                                             };
                                 }
                             }
                             """;

        AssertUnsupportedFor(AssignmentCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that a comment on the line above the opening brace of a nested initializer assigned to a member stands behind the
    /// <c>=</c> of the assignment, so the input is refused and returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-020")]
    public void NestedInitializerBelowCommentOnTheLineAboveIsUnsupported()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var p = new P
                                             {
                                                 Child =

                                                 // c
                                                 {
                                                     X = 2
                                                 }
                                             };
                                 }
                             }
                             """;

        AssertUnsupportedFor(AssignmentCommentReason, input, "// c");
    }

    /// <summary>
    /// Verifies that a comment in front of the opening brace of a property's array initializer stands behind the <c>=</c> of the
    /// property's initializer, so the input is refused and returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-020")]
    public void ArrayInitializerOfAPropertyBehindCommentThatLeadsTheLineIsUnsupported()
    {
        const string input = """
                             class C
                             {
                                 int[] B { get; } =
                                 /* c */ {
                                 1,
                                 2
                                 };
                             }
                             """;

        AssertUnsupportedFor(AssignmentCommentReason, input, "/* c */");
    }

    /// <summary>
    /// Verifies that a comment on the line above the opening brace of a property's array initializer stands behind the <c>=</c>
    /// of the property's initializer, so the input is refused and returned unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-020")]
    public void ArrayInitializerOfAPropertyBelowCommentOnTheLineAboveIsUnsupported()
    {
        const string input = """
                             class C
                             {
                                 int[] B { get; } =

                                     // c
                                     {
                                         1,
                                         2
                                     };
                             }
                             """;

        AssertUnsupportedFor(AssignmentCommentReason, input, "// c");
    }

    /// <summary>
    /// Verifies the spec sentence on a token that anchors nothing: the opening brace of a creation initializer behind a comment
    /// that leads its line moves no other line, and the members stay one level deeper than <c>new</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-022")]
    [Requirement("FMT-INDENT-030")]
    public void CreationInitializerBraceBehindCommentThatLeadsTheLineMovesNoOtherLine()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      var p = new P
                                              /* o */ {
                                                  X = 2
                                              };
                                  }
                              }
                              """;

        AssertRuleResult(source);
    }

    #endregion // Initializer braces

    #region Collection expressions and list patterns

    /// <summary>
    /// Verifies the change doc's row for a collection expression: the opening bracket stands behind the comment in column 20,
    /// and the elements and the closing bracket follow it.
    /// The line follows the opening parenthesis of a parenthesized expression, because a comment behind an assignment
    /// operator makes the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-025")]
    [Requirement("FMT-INDENT-030")]
    public void CollectionExpressionAlignsToItsBracketBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             class C
                             {
                                 List<int> M()
                                 {
                                     _ = (
                                     /* c */ [
                                     1,
                                     2
                                     ]);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    List<int> M()
                                    {
                                        _ = (
                                            /* c */ [
                                                        1,
                                                        2
                                                    ]);
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side of the collection expression's row: a comment on the line above leaves the opening bracket at the
    /// start of its line.
    /// The line follows the opening parenthesis of a parenthesized expression, because a comment behind an assignment
    /// operator makes the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-025")]
    [Requirement("FMT-INDENT-030")]
    public void CollectionExpressionBelowCommentOnTheLineAboveKeepsItsBracketAtTheLineColumn()
    {
        const string source = """
                              class C
                              {
                                  List<int> M()
                                  {
                                      _ = (

                                          // c
                                          [
                                              1,
                                              2
                                          ]);
                                  }
                              }
                              """;

        AssertRuleResult(source);
    }

    /// <summary>
    /// Verifies that a comment that leads the line of a list pattern behind <c>is</c> stands between <c>is</c> and its pattern,
    /// a gap the line-break phase joins, so the input is refused as unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void ListPatternBehindCommentThatLeadsTheLineBehindIsIsUnsupported()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                                     var t = o is
                                     /* c */ [
                                     1,
                                     2
                                     ];
                                 }
                             }
                             """;

        AssertUnsupportedFor(IsPatternCommentReason, input, "/* c */");
    }

    #endregion // Collection expressions and list patterns

    #region Creation expressions

    /// <summary>
    /// Verifies the change doc's row for an object creation: <c>new</c> stands behind the comment in column 20, the braces align
    /// to it, and the member starts one level deeper.
    /// The line follows the opening parenthesis of a parenthesized expression, because a comment behind an assignment
    /// operator makes the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-022")]
    [Requirement("FMT-INDENT-030")]
    public void ObjectCreationAlignsToNewBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             class C
                             {
                                 P M()
                                 {
                                     _ = (
                                     /* c */ new P
                                     {
                                     X = 2
                                     });
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    P M()
                                    {
                                        _ = (
                                            /* c */ new P
                                                    {
                                                        X = 2
                                                    });
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change doc's row for a collection creation: <c>new</c> stands behind the comment in column 20, the braces
    /// align to it, and the element starts one level deeper.
    /// The line follows the opening parenthesis of a parenthesized expression, because a comment behind an assignment
    /// operator makes the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-022")]
    [Requirement("FMT-INDENT-030")]
    public void CollectionCreationAlignsToNewBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             class C
                             {
                                 List<int> M()
                                 {
                                     _ = (
                                     /* c */ new List<int>
                                     {
                                     2
                                     });
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    List<int> M()
                                    {
                                        _ = (
                                            /* c */ new List<int>
                                                    {
                                                        2
                                                    });
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change doc's row for an anonymous object: <c>new</c> stands behind the comment in column 20, the braces align
    /// to it, and the member starts one level deeper.
    /// The line follows the opening parenthesis of a parenthesized expression, because a comment behind an assignment
    /// operator makes the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-024")]
    [Requirement("FMT-INDENT-030")]
    public void AnonymousObjectAlignsToNewBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             class C
                             {
                                 object M()
                                 {
                                     _ = (
                                     /* c */ new
                                     {
                                     X = 1
                                     });
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    object M()
                                    {
                                        _ = (
                                            /* c */ new
                                                    {
                                                        X = 1
                                                    });
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Creation expressions

    #region Other anchors

    /// <summary>
    /// Verifies the change doc's row for a switch expression: its governing expression stands behind the comment in column 20,
    /// the braces align to it, and the arms start one level deeper.
    /// The line follows the opening parenthesis of a parenthesized expression, because a comment behind an assignment
    /// operator makes the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-027")]
    [Requirement("FMT-INDENT-030")]
    public void SwitchExpressionAlignsToGoverningExpressionBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             class C
                             {
                                 int M(int v)
                                 {
                                     _ = (
                                     /* c */ v switch
                                     {
                                     1 => 2,
                                     _ => 3
                                     });
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(int v)
                                    {
                                        _ = (
                                            /* c */ v switch
                                                    {
                                                        1 => 2,
                                                        _ => 3
                                                    });
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change doc's row for a lambda: its parameter list stands behind the comment in column 20, the braces of the
    /// block body align to it, and the statement starts one level deeper.
    /// The line follows the opening parenthesis of a parenthesized expression, because a comment behind an assignment
    /// operator makes the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-028")]
    [Requirement("FMT-INDENT-030")]
    public void LambdaBlockAlignsToLambdaBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             class C
                             {
                                 Action M()
                                 {
                                     _ = (
                                     /* c */ () =>
                                     {
                                     M());
                                     };
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    Action M()
                                    {
                                        _ = (
                                            /* c */ () =>
                                                    {
                                                        M());
                                                    };
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change doc's row for a wrapped binary expression: the left operand stands behind the comment in column 20,
    /// and the wrapped operator aligns to it.
    /// The line follows the opening parenthesis of a parenthesized expression, because a comment behind an assignment
    /// operator makes the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-018")]
    [Requirement("FMT-INDENT-030")]
    public void BinaryOperatorAlignsToLeftOperandBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             class C
                             {
                                 bool M(bool a, bool b)
                                 {
                                     _ = (
                                     /* c */ a
                                     && b);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    bool M(bool a, bool b)
                                    {
                                        _ = (
                                            /* c */ a
                                                    && b);
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change doc's row for a conditional expression: the condition stands behind the comment in column 20, and the
    /// wrapped branches start one level deeper.
    /// The line follows the opening parenthesis of a parenthesized expression, because a comment behind an assignment
    /// operator makes the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-020")]
    [Requirement("FMT-INDENT-030")]
    public void ConditionalBranchesAlignToConditionBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             class C
                             {
                                 int M(bool a)
                                 {
                                     _ = (
                                     /* c */ a
                                     ? 1
                                     : 2);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int M(bool a)
                                    {
                                        _ = (
                                            /* c */ a
                                                        ? 1
                                                        : 2);
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change doc's row for a method chain: the chain starts behind the comment, and the wrapped link aligns to the
    /// first link, <c>.Trim</c>, in column 21.
    /// The line follows the opening parenthesis of a parenthesized expression, because a comment behind an assignment
    /// operator makes the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-029")]
    [Requirement("FMT-INDENT-030")]
    public void ChainLinkAlignsToFirstLinkOfChainThatStartsBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             class C
                             {
                                 string M(string s)
                                 {
                                     _ = (
                                     /* c */ s.Trim()
                                     .ToUpper());
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    string M(string s)
                                    {
                                        _ = (
                                            /* c */ s.Trim()
                                                     .ToUpper());
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the change doc's row for a wrapped pattern combinator: the pattern's <c>is</c> stands behind the comment in
    /// column 22, and the wrapped <c>or</c> aligns to it.
    /// The line follows the opening parenthesis of a parenthesized expression, because a comment behind an assignment
    /// operator makes the input unsupported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-INDENT-019")]
    [Requirement("FMT-INDENT-030")]
    public void PatternCombinatorAlignsToIsBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             class C
                             {
                                 bool M(object o)
                                 {
                                     _ = (
                                     /* c */ o is int
                                     or long);
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    bool M(object o)
                                    {
                                        _ = (
                                            /* c */ o is int
                                                      or long);
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    #endregion // Other anchors

    #region Node-level entry point

    /// <summary>
    /// Verifies the one-line side of the node-level case: document-scoped node formatting of a statement and of its
    /// equals-value clause measures a complex element's brace behind a one-line comment that leads its line, as the
    /// document-level entry point does
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-INDENT-030")]
    public async Task FormatNodeInDocumentAlignsComplexElementToItsBraceBehindCommentThatLeadsTheLine()
    {
        const string input = """
                             using System.Collections.Generic;

                             class C
                             {
                                 void M()
                                 {
                                     var d = new Dictionary<int, int>
                                             {
                                                 /* e */ {
                                                     1,
                                                     2
                                                 }
                                             };
                                 }
                             }
                             """;
        const string expected = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M()
                                    {
                                        var d = new Dictionary<int, int>
                                                {
                                                    /* e */ {
                                                                1,
                                                                2
                                                            }
                                                };
                                    }
                                }
                                """;

        await AssertFormatNodeInDocument(input, expected);
    }

    /// <summary>
    /// Formats the only local declaration statement of the input, and then the equals-value clause of its declarator, through
    /// <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/> under LF and CRLF, and asserts the document's text after one and
    /// after two applications of each
    /// </summary>
    /// <param name="input">Input document text</param>
    /// <param name="expected">Expected document text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task AssertFormatNodeInDocument(string input, string expected)
    {
        foreach (var targetKind in new[] { typeof(LocalDeclarationStatementSyntax), typeof(EqualsValueClauseSyntax) })
        {
            foreach (var endOfLine in _lineEndings)
            {
                var normalizedExpected = NormalizeLineEndings(expected, endOfLine);
                var firstPass = await FormatNodeInDocument(NormalizeLineEndings(input, endOfLine), targetKind);

                Assert.AreEqual(normalizedExpected,
                                firstPass,
                                $"FormatNodeInDocumentAsync of the {targetKind.Name} output mismatch under {DescribeLineEnding(endOfLine)} line endings.");

                var secondPass = await FormatNodeInDocument(firstPass, targetKind);

                Assert.AreEqual(normalizedExpected,
                                secondPass,
                                $"FormatNodeInDocumentAsync of the {targetKind.Name} is not idempotent under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Formats the only node of the given kind in the given text through <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/>
    /// </summary>
    /// <param name="text">Document text</param>
    /// <param name="targetKind">Syntax type of the node to format</param>
    /// <returns>The document's text after formatting</returns>
    private async Task<string> FormatNodeInDocument(string text, Type targetKind)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject("TestProject", LanguageNames.CSharp);
            var document = project.AddDocument("Test.cs", SourceText.From(text));
            var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
            var target = root?.DescendantNodes().Single(node => node.GetType() == targetKind);

            if (target == null)
            {
                Assert.Fail($"Expected a {targetKind.Name} in the test document.");
            }

            var result = (await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                            target,
                                                                            cancellationToken: TestContext.CancellationToken)).Output;

            return (await result.GetTextAsync(TestContext.CancellationToken)).ToString();
        }
    }

    #endregion // Node-level entry point
}