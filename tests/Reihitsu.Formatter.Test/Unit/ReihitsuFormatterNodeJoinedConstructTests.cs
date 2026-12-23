using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit;

/// <summary>
/// Tests for the fact whether the root of a node-level entry point lies inside the header of a <c>for</c> statement or a tuple, whose
/// line breaks are joined (FMT-PIPE-024)
/// </summary>
[TestClass]
public class ReihitsuFormatterNodeJoinedConstructTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies that a target that is, holds, or lies inside a <c>for</c> header or a tuple is laid out as whole-document formatting lays
    /// it out there
    /// </summary>
    /// <param name="input">The statement, with the target between <c>«</c> and <c>»</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-100")]
    [DataRow("for (var i = 0; «i < 3\n                        && j»; i++)\n        {\n        }", "for (var i = 0; i < 3 && j; i++)\n        {\n        }", DisplayName = "Condition of a for header")]
    [DataRow("for (var i = Get«(a,\n                         b)»; i < 3; i++)\n        {\n        }", "for (var i = Get(a, b); i < 3; i++)\n        {\n        }", DisplayName = "Argument list in the initializer of a for header")]
    [DataRow("for (var «i = a.B(c)\n                      .D()\n                      .E()»; i; i++)\n        {\n        }", "for (var i = a.B(c).D().E(); i; i++)\n        {\n        }", DisplayName = "Declarator of a for header")]
    [DataRow("var x = (Get«(a,\n                     b)», c);", "var x = (Get(a, b), c);", DisplayName = "Argument list in a tuple")]
    [DataRow("var x = (a, «b\n                        ? c\n                        : d»);", "var x = (a, b ? c : d);", DisplayName = "Conditional expression in a tuple")]
    [DataRow("var x = «(a,\n                 b)»;", "var x = (a, b);", DisplayName = "Tuple")]
    [DataRow("var «(a,\n             b)» = c;", "var (a, b) = c;", DisplayName = "Names behind var")]
    [DataRow("var x = (Get(a, «b\n                        + c»), d);", "var x = (Get(a, b + c), d);", DisplayName = "Argument in an argument list inside a tuple")]
    [DataRow("«for (var i = 0;\n             i < 3;\n             i++)\n        {\n        }»", "for (var i = 0; i < 3; i++)\n        {\n        }", DisplayName = "Statement with a for header")]
    [DataRow("«for (var i = Get(() => { return 1; }); i; i++)\n        {\n        }»", "for (var i = Get(() =>\n                         {\n                             return 1;\n                         });\n             i;\n             i++)\n        {\n        }", DisplayName = "Statement with a for header that holds a block")]
    [DataRow("for (var i = 0;\n             «a && b && Get(() => { return 1; })»;\n             i++)\n        {\n        }", "for (var i = 0;\n             a\n             && b\n             && Get(() =>\n                    {\n                        return 1;\n                    });\n             i++)\n        {\n        }", DisplayName = "Operator chain around a block in a for header")]
    [DataRow("for (var i = 0;\n             «a.B(1).C(() => { return 1; }).D()»;\n             i++)\n        {\n        }", "for (var i = 0;\n             a.B(1)\n              .C(() =>\n                 {\n                     return 1;\n                 })\n              .D();\n             i++)\n        {\n        }", DisplayName = "Method chain around a block in a for header")]
    [DataRow("for (var i = «new[] { a, b, new A { B = 1 } }»;\n             j;\n             i++)\n        {\n        }", "for (var i = new[]\n                     {\n                         a,\n                         b,\n                         new A\n                         {\n                             B = 1\n                         }\n                     };\n             j;\n             i++)\n        {\n        }", DisplayName = "Array initializer around an object initializer in a for header")]
    [DataRow("for (var i = («a && b && Get(() => { return 1; })»,\n                      d);\n             j;\n             i++)\n        {\n        }", "for (var i = (a\n                      && b\n                      && Get(() =>\n                             {\n                                 return 1;\n                             }),\n                      d);\n             j;\n             i++)\n        {\n        }", DisplayName = "Operator chain around a block in a tuple in a for header")]
    [DataRow("for (var i = 0;\n             v[Get(«a + b + Get(() => { return 1; })»)];\n             i++)\n        {\n        }", "for (var i = 0;\n             v[Get(a\n                   + b\n                   + Get(() =>\n                         {\n                             return 1;\n                         }))];\n             i++)\n        {\n        }", DisplayName = "Operator chain around a block in an argument in an index in a for header")]
    [DataRow("«var x = (a, // c\n                 b, d);»", "var x = (a, // c\n                 b,\n                 d);", DisplayName = "Statement with a tuple that holds a comment")]
    public async Task TargetInAForHeaderOrATupleIsJoined(string input, string expected)
    {
        await AssertFormatsTarget(input, expected);
    }

    /// <summary>
    /// Verifies the other side: a target behind a block, an initializer, or a switch expression inside the header or the tuple, and one in
    /// a construct that is neither, keeps its wrap, and an operator chain around a block is not stacked in a tuple outside a header or
    /// directly in an index or an array size
    /// </summary>
    /// <param name="input">The statement, with the target between <c>«</c> and <c>»</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous test operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-024")]
    [DataRow("for (var i = Get(() =>\n                         {\n                             return «a\n                                    + b»;\n                         });\n             i < 3;\n             i++)\n        {\n        }", "for (var i = Get(() =>\n                         {\n                             return a\n                                    + b;\n                         });\n             i < 3;\n             i++)\n        {\n        }", DisplayName = "Statement in the block of a lambda in a for header")]
    [DataRow("var x = (new A\n                 {\n                     B = «c\n                         + d»\n                 },\n                 e);", "var x = (new A\n                 {\n                     B = c\n                         + d\n                 },\n                 e);", DisplayName = "Member of an object initializer in a tuple")]
    [DataRow("var x = (a switch\n                 {\n                     _ => «c\n                          + d»\n                 },\n                 e);", "var x = (a switch\n                 {\n                     _ => c\n                          + d\n                 },\n                 e);", DisplayName = "Arm of a switch expression in a tuple")]
    [DataRow("foreach (var i in Get«(a,\n                              b)»)\n        {\n        }", "foreach (var i in Get(a,\n                              b))\n        {\n        }", DisplayName = "Header of a foreach statement")]
    [DataRow("var (a, b) = Get«(c,\n                         d)»;", "var (a, b) = Get(c,\n                         d);", DisplayName = "Behind the equals sign of a deconstruction")]
    [DataRow("var x = («a && b && Get(() => { return 1; })», c);", "var x = (a && b && Get(() =>\n                               {\n                                   return 1;\n                               }), c);", DisplayName = "Operator chain around a block in a tuple outside a for header")]
    [DataRow("for (var i = 0;\n             v[«a + b + Get(() => { return 1; })»];\n             i++)\n        {\n        }", "for (var i = 0;\n             v[a + b + Get(() =>\n                           {\n                               return 1;\n                           })];\n             i++)\n        {\n        }", DisplayName = "Operator chain around a block in an index in a for header")]
    [DataRow("for (var i = 0;\n             new int[«a + b + Get(() => { return 1; })»];\n             i++)\n        {\n        }", "for (var i = 0;\n             new int[a + b + Get(() =>\n                                 {\n                                     return 1;\n                                 })];\n             i++)\n        {\n        }", DisplayName = "Operator chain around a block in an array size in a for header")]
    public async Task TargetBehindBracesOrInAnotherConstructKeepsItsWrap(string input, string expected)
    {
        await AssertFormatsTarget(input, expected);
    }

    /// <summary>
    /// Puts a statement into a method
    /// </summary>
    /// <param name="statement">The statement, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string InMethod(string statement)
    {
        return $"class C\n{{\n    void M()\n    {{\n        {statement}\n    }}\n}}";
    }

    /// <summary>
    /// Formats the marked target of a statement under LF and CRLF and asserts the text of the document
    /// </summary>
    /// <param name="input">The statement, with the target between <c>«</c> and <c>»</c></param>
    /// <param name="expected">The statement after formatting the target</param>
    /// <returns>A task representing the asynchronous operation</returns>
    private async Task AssertFormatsTarget(string input, string expected)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var marked = NormalizeLineEndings(InMethod(input), endOfLine);
            var start = marked.IndexOf('«', StringComparison.Ordinal);
            var span = TextSpan.FromBounds(start, marked.IndexOf('»', StringComparison.Ordinal) - 1);
            var text = marked.Replace("«", string.Empty, StringComparison.Ordinal).Replace("»", string.Empty, StringComparison.Ordinal);

            using (var workspace = new AdhocWorkspace())
            {
                var document = workspace.AddProject("TestProject", LanguageNames.CSharp).AddDocument("Test.cs", SourceText.From(text));
                var root = await document.GetSyntaxRootAsync(TestContext.CancellationToken);
                var target = root.FindNode(span);

                Assert.AreEqual(span, target.Span, "The marks must enclose one node.");

                var result = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, target, TestContext.CancellationToken, int.MaxValue);
                var output = await result.Output.GetTextAsync(TestContext.CancellationToken);

                Assert.IsNull(result.Unsupported);
                Assert.AreEqual(NormalizeLineEndings(InMethod(expected), endOfLine),
                                output.ToString(),
                                $"Unexpected output under {DescribeLineEnding(endOfLine)} line endings.");
            }
        }
    }

    #endregion // Methods
}