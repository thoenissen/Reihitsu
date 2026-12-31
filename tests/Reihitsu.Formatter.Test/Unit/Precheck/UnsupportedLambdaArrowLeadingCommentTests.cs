using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.Precheck;

/// <summary>
/// Tests for the row of FMT-UNSUP-017 that refuses a comment, a directive, or disabled text between the last token of a lambda's
/// parameter list and its <c>=&gt;</c>: on the arrow's line, on a line of its own, and on one line, whatever the lambda's body and
/// wherever the lambda stands, directives in every build, documentation comments in every documentation mode, the comments
/// outside the gap, every entry point, node-level inputs that hold only part of the gap, and the closure of the formatter's
/// output, each under LF and CRLF line endings
/// </summary>
[TestClass]
public class UnsupportedLambdaArrowLeadingCommentTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// A method <c>M</c> that holds a lambda with a line comment in front of its <c>=&gt;</c>, beside a method <c>N</c> that
    /// holds none
    /// </summary>
    private const string RefusedMethodBesideFormattableMethod = """
                                                                using System;

                                                                class C
                                                                {
                                                                    void M()
                                                                    {
                                                                        Func<int, int> f = x // c
                                                                            => x + 1;
                                                                    }

                                                                    void N(){ }
                                                                }
                                                                """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: a comment on the arrow's line, a comment on a line of its own, a comment on one line,
    /// a comment in front of the <c>=&gt;</c> of a block body, and a conditional group in front of the <c>=&gt;</c> each refuse
    /// the input, which is returned unchanged, and the first comment, which starts in line 7, column 30, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void SpecExampleCommentOrDirectiveInFrontOfTheArrowOfALambdaIsUnsupported()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 void M()
                                 {
                                     Func<int, int> a = x // c1
                                         => x + 1;
                                     Func<int, int> b = x
                                         // c2
                                         => x + 1;
                                     Func<int, int> c = x /* c3 */ => x + 1;
                                     Func<int, int> d = (int x) /* c4 */ =>
                                     {
                                         return x;
                                     };
                                     Func<int, int> e = (int x)
                             #if DEBUG
                                         => x;
                             #else
                                         => -x;
                             #endif
                                 }
                             }
                             """;

        AssertUnsupportedFor(LambdaParameterListCommentReason, input, "// c1");

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        Assert.AreEqual(new LinePosition(6, 29),
                        ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken)
                                         .Unsupported
                                         .Location
                                         .GetLineSpan()
                                         .StartLinePosition);
    }

    /// <summary>
    /// Verifies each lambda of the specification example on its own, and the refused examples of the table row: the input is
    /// refused with the row's reason, and the comment is reported
    /// </summary>
    /// <param name="statement">The statement that holds the lambda</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        Func<int, int> b = x\n            // c2\n            => x + 1;", "// c2", DisplayName = "Comment on a line of its own")]
    [DataRow("        Func<int, int> c = x /* c3 */ => x + 1;", "/* c3 */", DisplayName = "Comment on one line")]
    [DataRow("        Func<int, int> d = (int x) /* c4 */ =>\n        {\n            return x;\n        };", "/* c4 */", DisplayName = "Comment in front of the arrow of a block body")]
    [DataRow("        Func<int, int> f = x /* c */ => x;", "/* c */", DisplayName = "Table row, simple lambda on one line")]
    [DataRow("        Func<int, int> f = (int x) // c\n            => x;", "// c", DisplayName = "Table row, parenthesized lambda")]
    [DataRow("        Func<int, int> f = x // c\n            => { return x; };", "// c", DisplayName = "Table row, block body")]
    public void SpecExampleAndTableRowLambdasAreUnsupported(string statement, string comment)
    {
        AssertUnsupportedFor(LambdaParameterListCommentReason, WrapInMethod(statement), comment);
    }

    /// <summary>
    /// Verifies that a comment in front of a lambda's arrow refuses the input at the end of the parameter's line, at the
    /// start of the arrow's line, over several lines, without whitespace around it, and in front of a second comment, and
    /// that the first comment is reported
    /// </summary>
    /// <param name="statement">The statement that holds the lambda</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        Func<int, int> f = x /* c */\n            => x;", "/* c */", DisplayName = "Block comment at the end of the parameter's line")]
    [DataRow("        Func<int, int> f = x\n            /* c */ => x;", "/* c */", DisplayName = "Block comment at the start of the arrow's line")]
    [DataRow("        Func<int, int> f = x\n            /* c\n               d */\n            => x;", "/* c\n               d */", DisplayName = "Multi-line block comment")]
    [DataRow("        Func<int, int> f = x/* c */=> x;", "/* c */", DisplayName = "Comment without whitespace around it")]
    [DataRow("        Func<int, int> f = x // a\n            // b\n            => x;", "// a", DisplayName = "Two comments, the first reported")]
    public void CommentInFrontOfTheArrowIsUnsupportedInEveryForm(string statement, string comment)
    {
        AssertUnsupportedFor(LambdaParameterListCommentReason, WrapInMethod(statement), comment);
    }

    /// <summary>
    /// Verifies that a comment in front of the arrow refuses the input for a lambda with an empty parameter list, a static
    /// one, an async one, and one with an explicit return type, and that the comment is reported
    /// </summary>
    /// <param name="statement">The statement that holds the lambda</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        Func<int> f = () /* c */ => 1;", "/* c */", DisplayName = "Empty parameter list")]
    [DataRow("        Func<int, int> f = static x /* c */ => x;", "/* c */", DisplayName = "Static simple lambda")]
    [DataRow("        Func<int, Task<int>> f = async (int x) /* c */ => await Task.FromResult(x);", "/* c */", DisplayName = "Async parenthesized lambda")]
    [DataRow("        Func<int, int> f = int (int x) /* c */ => x;", "/* c */", DisplayName = "Explicit return type")]
    public void CommentInFrontOfTheArrowOfEveryKindOfLambdaIsUnsupported(string statement, string comment)
    {
        AssertUnsupportedFor(LambdaParameterListCommentReason, WrapInMethod(statement), comment);
    }

    /// <summary>
    /// Verifies that a comment in front of the arrow refuses the input for a lambda inside another lambda, an argument, an
    /// interpolation hole, and a switch arm, and that the comment is reported
    /// </summary>
    /// <param name="statement">The statement that holds the lambda</param>
    /// <param name="comment">The comment that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        Func<int, Func<int, int>> f = x => y /* c */ => x + y;", "/* c */", DisplayName = "Nested lambda, inner arrow")]
    [DataRow("        Use(x // c\n            => x + 1);", "// c", DisplayName = "Argument")]
    [DataRow("        var i = $\"{Apply(x /* c */ => x)}\";", "/* c */", DisplayName = "Interpolation hole")]
    [DataRow("        Func<int, int> s = n switch\n                           {\n                               1 => x /* c */ => x,\n                               _ => x => -x\n                           };", "/* c */", DisplayName = "Expression of a switch arm")]
    [DataRow("        Action g = () =>\n        {\n            Func<int, int> f = x /* c */ => x;\n        };", "/* c */", DisplayName = "Inside the block body of another lambda")]
    public void CommentInFrontOfTheArrowOfANestedLambdaIsUnsupported(string statement, string comment)
    {
        AssertUnsupportedFor(LambdaParameterListCommentReason, WrapInMethod(statement), comment);
    }

    /// <summary>
    /// Verifies the change document's example inside an argument list: the comment in front of the <c>=&gt;</c> of a lambda
    /// argument refuses the input, and the comment, which starts in line 11, column 13, is reported
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public void CommentInFrontOfTheArrowOfALambdaArgumentIsUnsupported()
    {
        const string input = "using System;\n\nclass C\n{\n    void N(Func<int, int> f)\n    {\n    }\n\n    void M()\n    {\n        N(x // add one\n            => x + 1);\n    }\n}";

        AssertUnsupportedFor(LambdaParameterListCommentReason, input, "// add one");

        var tree = CSharpSyntaxTree.ParseText(input, cancellationToken: TestContext.CancellationToken);

        Assert.AreEqual(new LinePosition(10, 12),
                        ReihitsuFormatter.FormatSyntaxTree(tree, cancellationToken: TestContext.CancellationToken)
                                         .Unsupported
                                         .Location
                                         .GetLineSpan()
                                         .StartLinePosition);
    }

    /// <summary>
    /// Verifies the enclosing members: a comment in front of the <c>=&gt;</c> of a lambda in a field initializer and in a
    /// property's expression body refuses the input with the row's reason
    /// </summary>
    /// <param name="member">The member that holds the lambda</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("    private static Func<int, int> _f = x /* c */ => x;", DisplayName = "Field initializer")]
    [DataRow("    static Func<int> F => () /* c */ => 1;", DisplayName = "Lambda that is a property's expression body")]
    public void CommentInFrontOfTheArrowOfALambdaInAMemberIsUnsupported(string member)
    {
        AssertUnsupportedFor(LambdaParameterListCommentReason, WrapInClass(member), "/* c */");
    }

    /// <summary>
    /// Verifies that a directive, a conditional group with disabled text, and a documentation comment in the gap refuse the input
    /// like a comment, in every documentation mode
    /// </summary>
    /// <param name="statement">The statement that holds the lambda</param>
    /// <param name="reported">The text that is reported</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        Func<int, int> f = x\n#pragma warning disable CS0168\n            => x;", "#pragma warning disable CS0168", DisplayName = "Pragma directive")]
    [DataRow("        Func<int, int> f = x\n#if false\n            junk\n#endif\n            => x;", "#if false", DisplayName = "Fully inactive group with disabled text")]
    [DataRow("        Func<int, int> f = x\n            #region R\n            #endregion\n            => x;", "#region R", DisplayName = "Region directives")]
    [DataRow("        Func<int, int> f = x /** c */ => x;", "/** c */", DisplayName = "Delimited documentation comment")]
    [DataRow("        Func<int, int> f = x /// c\n            => x;", "/// c", DisplayName = "Single-line documentation comment behind the parameter")]
    [DataRow("        Func<int, int> f = x\n            /// c\n            => x;", "/// c", DisplayName = "Single-line documentation comment on a line of its own")]
    public void DirectivesAndDocumentationCommentsInTheGapAreUnsupported(string statement, string reported)
    {
        foreach (var mode in new[] { DocumentationMode.None, DocumentationMode.Parse, DocumentationMode.Diagnose })
        {
            AssertUnsupportedFor(LambdaParameterListCommentReason,
                                 WrapInMethod(statement),
                                 reported,
                                 parseOptions: CSharpParseOptions.Default.WithDocumentationMode(mode));
        }
    }

    /// <summary>
    /// Verifies the specification example's last lambda on its own: a conditional group that chooses the <c>=&gt;</c> refuses the
    /// input in every build, and its <c>#if DEBUG</c>, which stands in front of the active <c>=&gt;</c> in both builds, is
    /// reported
    /// </summary>
    /// <param name="defineDebug">Whether <c>DEBUG</c> is defined</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(false, DisplayName = "DEBUG not defined")]
    [DataRow(true, DisplayName = "DEBUG defined")]
    public void ConditionalGroupInFrontOfTheArrowIsUnsupportedInEveryBuild(bool defineDebug)
    {
        var parseOptions = defineDebug ? CSharpParseOptions.Default.WithPreprocessorSymbols("DEBUG") : CSharpParseOptions.Default;

        AssertUnsupportedFor(LambdaParameterListCommentReason,
                             WrapInMethod("        Func<int, int> e = (int x)\n#if DEBUG\n            => x;\n#else\n            => -x;\n#endif"),
                             "#if DEBUG",
                             parseOptions: parseOptions);
    }

    /// <summary>
    /// Verifies that a lambda inside disabled text is not checked: where <c>X</c> is not defined, the statement is disabled text
    /// and the input is formatted, and where it is defined, the input is refused
    /// </summary>
    /// <param name="defineX">Whether <c>X</c> is defined</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow(false, DisplayName = "X not defined")]
    [DataRow(true, DisplayName = "X defined")]
    public void LambdaInDisabledTextIsNotChecked(bool defineX)
    {
        var input = WrapInMethod("#if X\n        Func<int, int> f = x /* c */ => x;\n#endif\n        Use(n);");
        var parseOptions = defineX ? CSharpParseOptions.Default.WithPreprocessorSymbols("X") : CSharpParseOptions.Default;

        if (defineX)
        {
            AssertUnsupportedFor(LambdaParameterListCommentReason, input, "/* c */", parseOptions: parseOptions);
        }
        else
        {
            AssertSupported(input, parseOptions);
        }
    }

    /// <summary>
    /// Verifies the other side of the gap: a comment above the statement, behind the statement, inside the parameter list in
    /// front of its last token, in front of the opening parenthesis or the parameter, behind the <c>=&gt;</c> of a block body,
    /// and in front of the block of an anonymous method, which has no <c>=&gt;</c>, does not refuse the input
    /// </summary>
    /// <param name="statement">The statement that holds the comment</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        // c\n        Func<int, int> f = x\n            => x + 1;", DisplayName = "Comment above the statement")]
    [DataRow("        Func<int, int> f = x => x + 1; // c", DisplayName = "Comment behind the statement")]
    [DataRow("        Func<int, int, int> f = (int y /* c */, int z) => y + z;", DisplayName = "Comment in front of the last parameter's comma")]
    [DataRow("        Func<int, int> f = (int x /* c */) => x;", DisplayName = "Comment in front of the closing parenthesis")]
    [DataRow("        Use(/* c */ (int x) => x);", DisplayName = "Comment in front of the opening parenthesis")]
    [DataRow("        Use(/* c */ x => x);", DisplayName = "Comment in front of the parameter")]
    [DataRow("        Func<int, int> f = x => // c\n        {\n            return x;\n        };", DisplayName = "Comment behind the arrow of a block body")]
    [DataRow("        Func<int, int> f = delegate (int x) /* c */ { return x; };", DisplayName = "Anonymous method")]
    public void CommentOutsideTheGapIsSupported(string statement)
    {
        AssertSupported(WrapInMethod(statement));
    }

    /// <summary>
    /// Verifies the change document's example: of the lambdas with a comment, only the one whose comment stands above the
    /// statement is formatted, and its <c>=&gt;</c> joins the parameter's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    [Requirement("FMT-BREAK-041")]
    public void ChangeExampleCommentAboveTheStatementIsFormatted()
    {
        const string input = "using System;\n\nclass C\n{\n    void M()\n    {\n        // add one\n        Func<int, int> d = x\n            => x + 1;\n    }\n}";
        const string expected = "using System;\n\nclass C\n{\n    void M()\n    {\n        // add one\n        Func<int, int> d = x => x + 1;\n    }\n}";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatDocumentAsync"/> returns a refused document unchanged and reports the
    /// comment in front of the <c>=&gt;</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public async Task FormatDocumentAsyncRefusesTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedMethodBesideFormattableMethod, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);

                var result = await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await result.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(result.Unsupported, text);
            }
        }
    }

    /// <summary>
    /// Verifies that the node-level entry points refuse a target or a context that holds the lambda with the comment in front of
    /// its <c>=&gt;</c> — the lambda, its statement, and the type as context — and format the method beside it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-UNSUP-017")]
    public async Task NodeLevelEntryPointsRefuseATargetThatHoldsTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(RefusedMethodBesideFormattableMethod, endOfLine);

            using (var workspace = new AdhocWorkspace())
            {
                var document = CreateDocument(workspace, text);
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var type = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Single();
                var lambda = root.DescendantNodes().OfType<SimpleLambdaExpressionSyntax>().Single();
                var statement = root.DescendantNodes().OfType<LocalDeclarationStatementSyntax>().Single();

                var lambdaResult = ReihitsuFormatter.FormatNode(lambda, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(lambda.ToFullString(), lambdaResult.Output.ToFullString());
                AssertReportsComment(lambdaResult.Unsupported, text);

                var statementResult = ReihitsuFormatter.FormatNode(statement, cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(statement.ToFullString(), statementResult.Output.ToFullString());
                AssertReportsComment(statementResult.Unsupported, text);

                var targetResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     lambda,
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await targetResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(targetResult.Unsupported, text);

                var contextResult = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document,
                                                                                                 FindMethod(root, "N"),
                                                                                                 type,
                                                                                                 cancellationToken: TestContext.CancellationToken);

                Assert.AreEqual(text, (await contextResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString());
                AssertReportsComment(contextResult.Unsupported, text);

                var besideResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     FindMethod(root, "N"),
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.IsNull(besideResult.Unsupported);
                Assert.AreNotEqual(text,
                                   (await besideResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString(),
                                   "The method beside the shape must be formatted.");
            }
        }
    }

    /// <summary>
    /// Verifies that a node-level input holds the gap only when it holds both the last token of the parameter list and the
    /// <c>=&gt;</c>: the body of a simple lambda and the parameter list of a parenthesized lambda do not hold the shape, while the
    /// lambdas do
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-017")]
    public void NodeThatHoldsOnlyPartOfTheGapDoesNotHoldTheShape()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings("using System;\n\nclass C\n{\n    void M()\n    {\n        Func<int, int> f = x // c1\n            => x + 1;\n        Func<int, int> g = (int y) /* c2 */ => y;\n    }\n}",
                                            endOfLine);
            var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
            var simple = root.DescendantNodes().OfType<SimpleLambdaExpressionSyntax>().Single();
            var parenthesized = root.DescendantNodes().OfType<ParenthesizedLambdaExpressionSyntax>().Single();

            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(simple.Body));
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(parenthesized.ParameterList));
            Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(parenthesized.Body));
            Assert.IsNull(ReihitsuFormatter.FormatNode(simple.Body, cancellationToken: TestContext.CancellationToken).Unsupported);
            Assert.IsNull(ReihitsuFormatter.FormatNode(parenthesized.Body, cancellationToken: TestContext.CancellationToken).Unsupported);

            Assert.AreEqual(LambdaParameterListCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(simple)?.Reason);
            Assert.AreEqual(LambdaParameterListCommentReason, ReihitsuFormatter.FindUnsupportedSyntax(parenthesized)?.Reason);
        }
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FindUnsupportedSyntax(SyntaxNode)"/> answers for a node a code fix builds: a lambda built
    /// with a comment in front of its <c>=&gt;</c> is refused, and the same lambda without the comment is not
    /// </summary>
    [TestMethod]
    [Requirement("FMT-UNSUP-003")]
    [Requirement("FMT-UNSUP-017")]
    public void FindUnsupportedSyntaxAnswersForABuiltNode()
    {
        var node = SyntaxFactory.ParseExpression("x /* c */ => x");

        var unsupported = ReihitsuFormatter.FindUnsupportedSyntax(node);

        Assert.IsNotNull(unsupported);
        Assert.AreEqual(LambdaParameterListCommentReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, node.ToFullString(), "/* c */", 0, "LF");
        Assert.IsNull(ReihitsuFormatter.FindUnsupportedSyntax(SyntaxFactory.ParseExpression("x => x")));
    }

    /// <summary>
    /// Verifies that the formatter never writes the shape: the output of the join in front of a lambda's <c>=&gt;</c>, formatted
    /// again, is neither refused nor changed, next to a comment above the statement, behind it, and inside the parameter list
    /// </summary>
    /// <param name="statement">The statement whose gap is joined</param>
    [TestMethod]
    [Requirement("FMT-UNSUP-005")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("        // c\n        Func<int, int> f = x\n            => x + 1;", DisplayName = "Comment above the statement")]
    [DataRow("        Func<int, int> f = x\n\n            => x + 1; // c", DisplayName = "Blank line in the gap, comment behind the statement")]
    [DataRow("        Func<int, int> f = (int x /* c */)\n            => x;", DisplayName = "Comment in front of the closing parenthesis")]
    [DataRow("        Func<int, int> f = x\n            =>\n            {\n                return x; // c\n            };", DisplayName = "Block body with a comment")]
    [DataRow("        Use(x\n            => x + 1); // c", DisplayName = "Argument")]
    public void OutputOfTheJoinedGapIsNotUnsupported(string statement)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var endingName = DescribeLineEnding(endOfLine);
            var first = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(NormalizeLineEndings(WrapInMethod(statement), endOfLine),
                                                                                      cancellationToken: TestContext.CancellationToken),
                                                           cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(first.Unsupported, $"The input must be formatted under {endingName} line endings: {first.Unsupported?.Reason}");

            var output = first.Output.ToString();
            var second = ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(output, cancellationToken: TestContext.CancellationToken),
                                                            cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(second.Unsupported, $"The formatted output must not be refused under {endingName} line endings:{endOfLine}{output}");
            Assert.AreEqual(output, second.Output.ToString(), $"The formatted output must be stable under {endingName} line endings.");
            Assert.DoesNotContain(line => line.TrimStart().StartsWith("=>", System.StringComparison.Ordinal),
                                  output.Split(endOfLine),
                                  $"The arrow must join the parameter's line under {endingName} line endings:{endOfLine}{output}");
        }
    }

    /// <summary>
    /// Wraps statements in a method of a class, with the parameters and helpers the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return WrapInClass($"    void M(int n)\n    {{\n{statements}\n    }}");
    }

    /// <summary>
    /// Wraps members in a class <c>C</c> with the usings and helpers its members use
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\nusing System.Threading.Tasks;\n\nstatic class C\n{{\n{members}\n\n    static int Apply(Func<int, int> f)\n    {{\n        return f(1);\n    }}\n\n    static void Use(params object[] values)\n    {{\n    }}\n}}";
    }

    /// <summary>
    /// Asserts that the outcome reports this row's reason and the span of the line comment in the given text
    /// </summary>
    /// <param name="unsupported">The reported outcome</param>
    /// <param name="text">The text of the caller's syntax tree</param>
    private static void AssertReportsComment(UnsupportedSyntax unsupported, string text)
    {
        Assert.IsNotNull(unsupported, "The input must be reported as unsupported.");
        Assert.AreEqual(LambdaParameterListCommentReason, unsupported.Reason);
        AssertLocationIsShape(unsupported.Location, text, "// c", 0, "the document's");
    }

    /// <summary>
    /// Creates a document with the given text in a new project of the workspace
    /// </summary>
    /// <param name="workspace">The workspace</param>
    /// <param name="text">The document's text</param>
    /// <returns>The document</returns>
    private static Document CreateDocument(AdhocWorkspace workspace, string text)
    {
        return workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(text));
    }

    /// <summary>
    /// Finds the method with the given name
    /// </summary>
    /// <param name="root">The root to search</param>
    /// <param name="name">The method's name</param>
    /// <returns>The method</returns>
    private static MethodDeclarationSyntax FindMethod(SyntaxNode root, string name)
    {
        return root.DescendantNodes().OfType<MethodDeclarationSyntax>().Single(method => method.Identifier.ValueText == name);
    }

    #endregion // Methods
}