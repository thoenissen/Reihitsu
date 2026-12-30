using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the gap between the last token of a lambda's parameter list and its <c>=&gt;</c>, which the
/// line-break phase joins (FMT-BREAK-041): the <c>=&gt;</c> joins the line of the parameter or of the <c>)</c>, whatever the
/// lambda's body and wherever the lambda stands, and the construct around it is then laid out as when written on one line,
/// each under LF and CRLF line endings and on a second pass
/// </summary>
[TestClass]
public class LambdaArrowJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the <c>=&gt;</c> of a lambda joins the line of its parameter list for an expression
    /// body and for a block body, whose block then gets the layout of FMT-INDENT-028, and the <c>=&gt;</c> below a statement
    /// with a comment above it joins as well, while the comment gets the blank line above it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void SpecExampleArrowOfEveryLambdaJoinsItsParameterList()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 void M()
                                 {
                                     Func<int> f = ()
                                         =>
                                         1;
                                     Func<int, int> g = x
                                         => x + 1;
                                     Func<int, int> h = (int x)
                                         => {
                                             return x;
                                         };
                                     // c
                                     Func<int, int> k = x
                                         => x + 1;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int> f = () => 1;
                                        Func<int, int> g = x => x + 1;
                                        Func<int, int> h = (int x) =>
                                                           {
                                                               return x;
                                                           };

                                        // c
                                        Func<int, int> k = x => x + 1;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the gap in front of a lambda's <c>=&gt;</c> in a local's initializer: behind a simple parameter and behind an empty parameter
    /// list, also behind a blank line and with both gaps wrapped
    /// </summary>
    /// <param name="statement">The statement with the <c>=&gt;</c> below the parameter list</param>
    /// <param name="joined">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("        Func<int, int> g = x\n            => x + 1;", "        Func<int, int> g = x => x + 1;", DisplayName = "Initializer of a local, simple lambda")]
    [DataRow("        Func<int> f = ()\n            => 1;", "        Func<int> f = () => 1;", DisplayName = "Initializer of a local, empty parameter list")]
    [DataRow("        Func<int, int> g = x\n\n            => x + 1;", "        Func<int, int> g = x => x + 1;", DisplayName = "Blank line in the gap")]
    [DataRow("        Func<int, int> g = x\n            =>\n            x + 1;", "        Func<int, int> g = x => x + 1;", DisplayName = "Both gaps of the arrow")]
    public void ArrowJoinsTheParameterListInTheInitializerOfALocal(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the gap in front of a lambda's <c>=&gt;</c> in every other enclosing construct of a statement: an assignment, an argument, an
    /// object initializer, a switch arm's expression, a nested lambda, a regular and a raw interpolation hole, and a conditional branch
    /// </summary>
    /// <param name="statement">The statement with the <c>=&gt;</c> below the parameter list</param>
    /// <param name="joined">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("        Func<int, int> t;\n        t = x\n            => x;", "        Func<int, int> t;\n        t = x => x;", DisplayName = "Assignment")]
    [DataRow("        N(x\n          => x + 1);", "        N(x => x + 1);", DisplayName = "Argument")]
    [DataRow("        var h = new H { F = x\n            => x };", "        var h = new H\n                {\n                    F = x => x\n                };", DisplayName = "Assignment in an object initializer")]
    [DataRow("        Func<int, int> s = n switch\n                           {\n                               1 => x\n                                   => x,\n                               _ => x => -x\n                           };", "        Func<int, int> s = n switch\n                           {\n                               1 => x => x,\n                               _ => x => -x\n                           };", DisplayName = "Expression of a switch arm")]
    [DataRow("        Func<int, Func<int, int>> y2 = x\n            => y\n                => x + y;", "        Func<int, Func<int, int>> y2 = x => y => x + y;", DisplayName = "Nested lambda")]
    [DataRow("        var i = $\"{Apply(x\n            => x)}\";", "        var i = $\"{Apply(x => x)}\";", DisplayName = "Interpolation hole")]
    [DataRow("        var j = $$\"\"\"{{Apply(x\n            => x)}}\"\"\";", "        var j = $$\"\"\"{{Apply(x => x)}}\"\"\";", DisplayName = "Raw interpolation hole")]
    [DataRow("        Func<int, int> c = b ? x\n            => x : x => -x;", "        Func<int, int> c = b ? x => x : x => -x;", DisplayName = "Conditional branch")]
    public void ArrowJoinsTheParameterListInEveryEnclosingConstruct(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the gap in front of a lambda's <c>=&gt;</c> for every lambda form: a <c>static</c> or <c>async</c> lambda, an explicit return
    /// type, and a parenthesized parameter list
    /// </summary>
    /// <param name="statement">The statement with the <c>=&gt;</c> below the parameter list</param>
    /// <param name="joined">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("        Func<int, int> st = static x\n            => x;", "        Func<int, int> st = static x => x;", DisplayName = "Static simple lambda")]
    [DataRow("        Func<int, int> st = static (int x)\n            => x;", "        Func<int, int> st = static (int x) => x;", DisplayName = "Static parenthesized lambda")]
    [DataRow("        Func<int, Task<int>> a = async x\n            => await Task.FromResult(x);", "        Func<int, Task<int>> a = async x => await Task.FromResult(x);", DisplayName = "Async simple lambda")]
    [DataRow("        Func<int, int> r = int (int x)\n            => x;", "        Func<int, int> r = int (int x) => x;", DisplayName = "Explicit return type")]
    public void ArrowJoinsTheParameterListOfEveryLambdaForm(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the gap in front of a lambda's <c>=&gt;</c> in the enclosing constructs of a member: a field initializer, a
    /// property's expression body, and a <c>return</c> statement
    /// </summary>
    /// <param name="member">The member with the <c>=&gt;</c> below the parameter</param>
    /// <param name="joined">The formatted member</param>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("    private Func<int, int> _f = x\n        => x + 1;", "    private Func<int, int> _f = x => x + 1;", DisplayName = "Field initializer")]
    [DataRow("    Func<int, int> P => x\n        => x;", "    Func<int, int> P => x => x;", DisplayName = "Expression body of a property")]
    [DataRow("    Func<int, int> R()\n    {\n        return x\n            => x;\n    }", "    Func<int, int> R()\n    {\n        return x => x;\n    }", DisplayName = "Return statement")]
    public void ArrowJoinsTheParameterListInEveryEnclosingMember(string member, string joined)
    {
        AssertRuleResult(WrapInClass(member), WrapInClass(joined));
    }

    /// <summary>
    /// Verifies the multi-line forms: a parameter list over several lines, whose <c>=&gt;</c> joins its <c>)</c>; an expression
    /// body over several lines, laid out as when the <c>=&gt;</c> is written on the parameter's line; a block body of a simple
    /// lambda and of an <c>async</c> lambda, aligned under the parameter and under <c>async</c>; and an element of a collection
    /// expression, which stays multi-line as written
    /// </summary>
    /// <param name="statement">The statement with the <c>=&gt;</c> below the parameter list</param>
    /// <param name="joined">The formatted statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    [DataRow("        Func<int, int, int> p = (int a,\n                                 int b)\n            => a + b;", "        Func<int, int, int> p = (int a,\n                                 int b) => a + b;", DisplayName = "Parameter list over several lines")]
    [DataRow("        Func<int, int> e = x\n            => x\n            + 1;", "        Func<int, int> e = x => x\n                                + 1;", DisplayName = "Expression body over several lines")]
    [DataRow("        Func<int, int> g = x\n            => {\n                return x;\n            };", "        Func<int, int> g = x =>\n                           {\n                               return x;\n                           };", DisplayName = "Block body of a simple lambda")]
    [DataRow("        Func<int, Task<int>> a = async x\n            =>\n            {\n                return await Task.FromResult(x);\n            };", "        Func<int, Task<int>> a = async x =>\n                                 {\n                                     return await Task.FromResult(x);\n                                 };", DisplayName = "Block body of an async lambda")]
    [DataRow("        Func<int, int>[] col = [x\n            => x];", "        Func<int, int>[] col = [\n                                   x => x\n                               ];", DisplayName = "Element of a collection expression")]
    public void ArrowJoinsTheParameterListInEveryForm(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies that the join applies in a node-level root: <see cref="ReihitsuFormatter.FormatNode"/> of the lambda and of its
    /// statement joins the <c>=&gt;</c> onto the parameter's line, and <see cref="ReihitsuFormatter.FormatNodeInDocumentAsync(Microsoft.CodeAnalysis.Document, Microsoft.CodeAnalysis.SyntaxNode, int, System.Threading.CancellationToken)"/>
    /// of the lambda gives the document whole-document formatting gives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public async Task JoinAppliesInANodeLevelRoot()
    {
        const string input = "using System;\n\nclass C\n{\n    void M()\n    {\n        Func<int, int> g = x\n            => x + 1;\n    }\n}";
        const string expected = "using System;\n\nclass C\n{\n    void M()\n    {\n        Func<int, int> g = x => x + 1;\n    }\n}";

        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(input, endOfLine);
            var root = await CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken)
                                             .GetRootAsync(TestContext.CancellationToken);
            var lambda = root.DescendantNodes().OfType<SimpleLambdaExpressionSyntax>().Single();
            var statement = root.DescendantNodes().OfType<LocalDeclarationStatementSyntax>().Single();

            var lambdaResult = ReihitsuFormatter.FormatNode(lambda, cancellationToken: TestContext.CancellationToken);
            var statementResult = ReihitsuFormatter.FormatNode(statement, cancellationToken: TestContext.CancellationToken);

            Assert.IsNull(lambdaResult.Unsupported);
            Assert.AreEqual("x => x + 1",
                            lambdaResult.Output.ToString().Trim(),
                            $"The lambda must be joined under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.IsNull(statementResult.Unsupported);
            Assert.AreEqual("Func<int, int> g = x => x + 1;",
                            statementResult.Output.ToString().Trim(),
                            $"The statement must be joined under {DescribeLineEnding(endOfLine)} line endings.");

            using (var workspace = new AdhocWorkspace())
            {
                var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(text));
                var target = (await document.GetSyntaxRootAsync(TestContext.CancellationToken)).DescendantNodes()
                                                                                               .OfType<SimpleLambdaExpressionSyntax>()
                                                                                               .Single();

                var targetResult = await ReihitsuFormatter.FormatNodeInDocumentAsync(document,
                                                                                     target,
                                                                                     cancellationToken: TestContext.CancellationToken);

                Assert.IsNull(targetResult.Unsupported);
                Assert.AreEqual(NormalizeLineEndings(expected, endOfLine),
                                (await targetResult.Output.GetTextAsync(TestContext.CancellationToken)).ToString(),
                                $"The target must be joined under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    /// <summary>
    /// Verifies the other side: a lambda whose <c>=&gt;</c> already stands on its parameter's line, and a block body below the
    /// <c>=&gt;</c>, keep their layout
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-041")]
    public void ArrowOnTheParameterLineKeepsItsLayout()
    {
        AssertRuleResult(WrapInMethod("        Func<int, int> g = x => x + 1;\n\n        N(x => x + 1);\n\n        Func<int, int> h = (int x) =>\n                           {\n                               return x;\n                           };"));
    }

    /// <summary>
    /// Wraps statements in a method of a class, with the helpers and the types the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return WrapInClass($"    void M(int n, bool b)\n    {{\n{statements}\n    }}");
    }

    /// <summary>
    /// Wraps members in a class <c>C</c>, with the helpers and the types its members use
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\nusing System.Threading.Tasks;\n\nclass H\n{{\n    public Func<int, int> F {{ get; set; }}\n}}\n\nclass C\n{{\n    static int Apply(Func<int, int> f)\n    {{\n        return f(1);\n    }}\n\n    void N(Func<int, int> f)\n    {{\n    }}\n\n{members}\n}}";
    }

    #endregion // Methods
}