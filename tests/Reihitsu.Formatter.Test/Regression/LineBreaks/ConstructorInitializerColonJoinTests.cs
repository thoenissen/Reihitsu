using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for a constructor initializer wrapped behind its colon: the <c>this</c> or <c>base</c> keyword joins the
/// colon's line, with the blank lines in the gap, unless a comment, a directive, or disabled text stands in the gap, each under
/// LF and CRLF line endings and on a second pass
/// </summary>
[TestClass]
public class ConstructorInitializerColonJoinTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The base class every fixture's class <c>C</c> derives from, with the constructors the fixtures call
    /// </summary>
    private const string BaseClass = """
                                     class B
                                     {
                                         protected B(int a)
                                         {
                                         }

                                         protected B(int a, int b)
                                         {
                                         }
                                     }


                                     """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the reported input: a constructor initializer whose colon ends the parameter list's line becomes
    /// <c>: this(1)</c> on one line below the parameter list, and a constraint clause wrapped behind its colon joins the colon's
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    [Requirement("FMT-BREAK-037")]
    public void ReportedWrappedInitializerColonAndWrappedConstraintColonAreJoined()
    {
        const string input = """
                             class C
                             {
                                 C(string s) :
                                     this(1)
                                 {
                                 }
                             }

                             class D<T> where T :
                                 class
                             {
                                 int _a;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    C(string s)
                                        : this(1)
                                    {
                                    }
                                }

                                class D<T>
                                    where T : class
                                {
                                    int _a;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a colon that ends the parameter list's line, a colon on its own line, and a blank
    /// line behind the colon each give the initializer on the colon's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void SpecExampleKeywordJoinsTheColonsLine()
    {
        const string input = """
                             class C
                             {
                                 C(string s) :
                                     this(1)
                                 {
                                 }

                                 C(int a)
                                     :
                                     base()
                                 {
                                 }

                                 C(long a) :

                                     this(1)
                                 {
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    C(string s)
                                        : this(1)
                                    {
                                    }

                                    C(int a)
                                        : base()
                                    {
                                    }

                                    C(long a)
                                        : this(1)
                                    {
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: the join moves the initializer's argument list with it, and its later argument
    /// aligns under the first
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void SpecExampleJoinMovesTheArgumentListWithIt()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(int a) :
                                                 base(a,
                                                      2)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(int a)
                                                    : base(a,
                                                           2)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a line comment behind the colon keeps the keyword on its own line at the continuation
    /// indent, and a line comment in front of the colon is not in the gap, so the colon below it keeps its line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void SpecExampleCommentBehindTheColonBlocksTheJoinAndCommentInFrontOfItDoesNot()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(int a) : // c
                                                 base(a, 2)
                                             {
                                             }

                                             C(string s) // d
                                                 : base(1, 2)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(int a)
                                                    : // c
                                                        base(a, 2)
                                                {
                                                }

                                                C(string s) // d
                                                    : base(1, 2)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification's statement on multi-line comments: a line break inside the text of a block comment behind
    /// the colon is no line break, so the colon starts its own line and the comment and the keyword behind its closing line stay
    /// as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void KeywordBehindTheClosingLineOfAMultiLineCommentStaysThere()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(int a) : /* x
                                                 y */ base(a)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(int a)
                                                    : /* x
                                                    y */ base(a)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that two blank lines behind a colon on its own line go with the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void SeveralBlankLinesBehindAColonOnItsOwnLineGoWithTheJoin()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(int a)
                                                 :


                                                 base(a)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(int a)
                                                    : base(a)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a colon written without a space in front of it, at the end of the parameter list's line, is joined and
    /// spaced
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void TightColonAtTheEndOfTheParameterListsLineIsJoined()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(int a):
                                                 base(a)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(int a)
                                                    : base(a)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a keyword wrapped behind the colon whose argument list is wrapped below the keyword joins the colon's line,
    /// and its argument list the keyword's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void KeywordWithAWrappedArgumentListJoinsTheColonsLine()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(decimal a) :
                                                 base
                                                 (1)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(decimal a)
                                                    : base(1)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the initializer of an expression-bodied constructor joins the colon's line, above the block body the
    /// expression body becomes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void InitializerOfAnExpressionBodiedConstructorJoinsTheColonsLine()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(float a) :
                                                 base(1) => M();

                                             void M()
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(float a)
                                                    : base(1)
                                                {
                                                    M();
                                                }

                                                void M()
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a colon at the end of a wrapped parameter list's last line is joined below the parameter list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void ColonBehindAWrappedParameterListIsJoined()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(int a,
                                               int b) :
                                                 base(a)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(int a,
                                                  int b)
                                                    : base(a)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment in front of a colon that starts its line is not in the gap behind the colon, so the keyword
    /// joins the colon's line behind the comment
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void BlockCommentInFrontOfTheColonDoesNotBlockTheJoin()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(uint s)
                                                 /* d */ :
                                                 base(1)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(uint s)
                                                    /* d */ : base(1)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment behind the parameter list, in front of a colon that ends the line, stays behind the
    /// parameter list, while the colon starts its own line and the keyword joins it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void BlockCommentBehindTheParameterListStaysAndTheKeywordJoinsTheColon()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(char a) /* d */ :
                                                 base(1)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(char a) /* d */
                                                    : base(1)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a line comment on its own line between the colon and the keyword blocks the join; the comment and the
    /// keyword keep their lines at the continuation indent, and the comment gets its blank line above
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void LineCommentOnItsOwnLineBehindTheColonBlocksTheJoin()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(string s) :
                                                 // c
                                                 base(1)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(string s)
                                                    :

                                                        // c
                                                        base(1)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment on the colon's line, in front of the line break, blocks the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void BlockCommentOnTheColonsLineBlocksTheJoin()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(long a) : /* c */
                                                 base(1)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(long a)
                                                    : /* c */
                                                        base(1)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a block comment on the keyword's line, behind the line break, blocks the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void BlockCommentOnTheKeywordsLineBlocksTheJoin()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(byte c) :
                                                 /* c */ base(1)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(byte c)
                                                    :
                                                        /* c */ base(1)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a delimited documentation comment on the colon's line blocks the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void DelimitedDocumentationCommentOnTheColonsLineBlocksTheJoin()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(sbyte a) : /** d */
                                                 base(1)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(sbyte a)
                                                    : /** d */
                                                        base(1)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a conditional group between the colon and the keyword blocks the join: the active keyword takes the
    /// continuation indent, and the disabled text keeps its column
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void ConditionalGroupBehindTheColonBlocksTheJoin()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(short a) :
                                         #if DEBUG
                                                 base(1)
                                         #else
                                                 base(2)
                                         #endif
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(short a)
                                                    :
                                            #if DEBUG
                                                    base(1)
                                            #else
                                                        base(2)
                                            #endif
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a pragma directive between the colon and the keyword blocks the join
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void PragmaDirectiveBehindTheColonBlocksTheJoin()
    {
        const string input = BaseClass + """
                                         class C : B
                                         {
                                             C(ushort a) :
                                         #pragma warning disable CS0168
                                                 base(1)
                                             {
                                             }
                                         }
                                         """;
        const string expected = BaseClass + """
                                            class C : B
                                            {
                                                C(ushort a)
                                                    :
                                            #pragma warning disable CS0168
                                                        base(1)
                                                {
                                                }
                                            }
                                            """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the join applies in a node-level root: <see cref="ReihitsuFormatter.FormatNode"/> of a constructor joins its
    /// initializer onto the colon's line, under LF and CRLF line endings
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-055")]
    public void JoinAppliesInANodeLevelRoot()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings("class C\n{\n    C(int a)\n    {\n    }\n\n    C(string s) :\n\n        this(1)\n    {\n    }\n}",
                                            endOfLine);
            var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
            var constructor = root.DescendantNodes()
                                  .OfType<ConstructorDeclarationSyntax>()
                                  .Single(declaration => declaration.Initializer != null);

            var result = ReihitsuFormatter.FormatNode(constructor, cancellationToken: TestContext.CancellationToken);
            var lines = result.Output.ToFullString().Split(endOfLine).Select(line => line.Trim()).ToArray();

            Assert.IsNull(result.Unsupported);
            Assert.Contains(": this(1)", lines, $"The initializer must join the colon's line under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.DoesNotContain(":", lines, $"No colon may stand alone on its line under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    #endregion // Methods
}