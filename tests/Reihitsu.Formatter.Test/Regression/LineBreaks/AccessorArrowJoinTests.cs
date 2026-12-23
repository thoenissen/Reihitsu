using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the arrow of an expression-bodied accessor (FMT-BREAK-026): the <c>=&gt;</c> and the start of its
/// expression join the line of the accessor's keyword, for every <c>get</c>, <c>set</c>, <c>init</c>, <c>add</c>, and
/// <c>remove</c> accessor of a property, an indexer, or an event, while an accessor with a block body keeps its braces, each
/// under LF and CRLF line endings and on a second pass
/// </summary>
[TestClass]
public class AccessorArrowJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the arrow of an accessor, and an expression written below it, join the accessor
    /// keyword's line in a property, an indexer, and an event, and an accessor with a block body keeps its braces on lines of
    /// their own
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void SpecExampleArrowOfEveryAccessorJoinsItsKeyword()
    {
        const string input = """
                             using System;

                             class C
                             {
                                 private int _v;
                                 private Action _h;

                                 int V
                                 {
                                     get
                                         => _v;
                                     set =>
                                         _v = value;
                                 }

                                 int this[int i]
                                 {
                                     get
                                         =>
                                         i;
                                     set
                                     {
                                         _v = i;
                                         _v += value;
                                     }
                                 }

                                 event Action E
                                 {
                                     add
                                         => _h += value;
                                     remove
                                         => _h -= value;
                                 }
                             }
                             """;
        const string expected = """
                                using System;

                                class C
                                {
                                    private int _v;
                                    private Action _h;

                                    int V
                                    {
                                        get => _v;
                                        set => _v = value;
                                    }

                                    int this[int i]
                                    {
                                        get => i;
                                        set
                                        {
                                            _v = i;
                                            _v += value;
                                        }
                                    }

                                    event Action E
                                    {
                                        add => _h += value;
                                        remove => _h -= value;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies every accessor kind and owner one at a time: the gap in front of the arrow, the gap behind it, and both, with a
    /// blank line, behind a modifier and an attribute list, of a static property, an explicit interface implementation, an
    /// indexer, and an event
    /// </summary>
    /// <param name="accessors">The accessor list's content with the wrapped arrow, indented by eight spaces</param>
    /// <param name="joined">The formatted content</param>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    [DataRow("    public int P\n    {\n        get\n            => _v;\n        set\n            => _v = value;\n    }", "    public int P\n    {\n        get => _v;\n        set => _v = value;\n    }", DisplayName = "Get and set, arrow below the keyword")]
    [DataRow("    public int P\n    {\n        get =>\n            _v;\n        set =>\n            _v = value;\n    }", "    public int P\n    {\n        get => _v;\n        set => _v = value;\n    }", DisplayName = "Get and set, expression below the arrow")]
    [DataRow("    public int P\n    {\n        get\n            =>\n            _v;\n        set => _v = value;\n    }", "    public int P\n    {\n        get => _v;\n        set => _v = value;\n    }", DisplayName = "Both gaps")]
    [DataRow("    public int P\n    {\n        get\n\n            => _v;\n        set => _v = value;\n    }", "    public int P\n    {\n        get => _v;\n        set => _v = value;\n    }", DisplayName = "Blank line in front of the arrow")]
    [DataRow("    public int P\n    {\n        get => _v;\n        private set\n            => _v = value;\n    }", "    public int P\n    {\n        get => _v;\n        private set => _v = value;\n    }", DisplayName = "Accessor with a modifier")]
    [DataRow("    public int P\n    {\n        [A]\n        get\n            => _v;\n        init\n            => _v = value;\n    }", "    public int P\n    {\n        [A]\n        get => _v;\n        init => _v = value;\n    }", DisplayName = "Accessor with an attribute list, and init")]
    [DataRow("    static int S\n    {\n        get\n            => _s;\n        set\n            => _s = value;\n    }", "    static int S\n    {\n        get => _s;\n        set => _s = value;\n    }", DisplayName = "Static property")]
    [DataRow("    int I.Q\n    {\n        get\n            => _v;\n        set\n            => _v = value;\n    }", "    int I.Q\n    {\n        get => _v;\n        set => _v = value;\n    }", DisplayName = "Explicit interface implementation")]
    [DataRow("    int this[int i]\n    {\n        get\n            => i;\n        set\n            => _v = i;\n    }", "    int this[int i]\n    {\n        get => i;\n        set => _v = i;\n    }", DisplayName = "Indexer")]
    [DataRow("    event Action E\n    {\n        add =>\n            _h += value;\n        remove =>\n            _h -= value;\n    }", "    event Action E\n    {\n        add => _h += value;\n        remove => _h -= value;\n    }", DisplayName = "Event, expression below the arrow")]
    public void ArrowOfEveryAccessorJoinsItsKeyword(string accessors, string joined)
    {
        AssertRuleResult(WrapInClass(accessors), WrapInClass(joined));
    }

    /// <summary>
    /// Verifies the default accessors of an interface property: both arrows join their keyword's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void ArrowOfAnInterfaceAccessorJoinsItsKeyword()
    {
        const string input = "using System;\n\ninterface J\n{\n    int D\n    {\n        get\n            => 1;\n        set\n            => Console.WriteLine(value);\n    }\n}";
        const string expected = "using System;\n\ninterface J\n{\n    int D\n    {\n        get => 1;\n        set => Console.WriteLine(value);\n    }\n}";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the multi-line expressions, decided on the joined line: a binary continuation, a switch expression whose braces
    /// align as when the arrow is written on the keyword's line, and a conditional expression
    /// </summary>
    /// <param name="accessors">The accessor list's content with the wrapped arrow</param>
    /// <param name="joined">The formatted content</param>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    [DataRow("    int B\n    {\n        get\n            => _v\n            + 1;\n        set => _v = value;\n    }", "    int B\n    {\n        get => _v\n               + 1;\n        set => _v = value;\n    }", DisplayName = "Binary continuation")]
    [DataRow("    int B\n    {\n        get => _v;\n        set\n            => _v = value switch\n            {\n                1 => 2,\n                _ => 3\n            };\n    }", "    int B\n    {\n        get => _v;\n        set => _v = value switch\n                    {\n                        1 => 2,\n                        _ => 3\n                    };\n    }", DisplayName = "Switch expression")]
    [DataRow("    int B\n    {\n        get\n            => _v > 0\n                ? 1\n                : 2;\n        set => _v = value;\n    }", "    int B\n    {\n        get => _v > 0\n                   ? 1\n                   : 2;\n        set => _v = value;\n    }", DisplayName = "Conditional expression")]
    public void MultiLineExpressionOfAnAccessorStartsOnTheKeywordLine(string accessors, string joined)
    {
        AssertRuleResult(WrapInClass(accessors), WrapInClass(joined));
    }

    /// <summary>
    /// Verifies the other side: an accessor whose arrow already stands on its keyword's line, and an accessor with a block body,
    /// keep their layout
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void AccessorOnItsKeywordLineAndBlockBodiedAccessorKeepTheirLayout()
    {
        AssertRuleResult(WrapInClass("    public int P\n    {\n        get => _v;\n        set\n        {\n            _v = value;\n            _v += 1;\n        }\n    }"));
    }

    /// <summary>
    /// Verifies that the join applies in a node-level root: <see cref="ReihitsuFormatter.FormatNode"/> of a property joins its
    /// accessors' arrows onto their keywords' lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void JoinAppliesInANodeLevelRoot()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(WrapInClass("    public int P\n    {\n        get\n            => _v;\n        set =>\n            _v = value;\n    }"),
                                            endOfLine);
            var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
            var property = root.DescendantNodes().OfType<PropertyDeclarationSyntax>().Single(declaration => declaration.Identifier.ValueText == "P");

            var result = ReihitsuFormatter.FormatNode(property, cancellationToken: TestContext.CancellationToken);
            var lines = result.Output.ToFullString().Split(endOfLine).Select(line => line.Trim()).ToArray();

            Assert.IsNull(result.Unsupported);
            Assert.Contains("get => _v;", lines, $"The getter must be joined under {DescribeLineEnding(endOfLine)} line endings.");
            Assert.Contains("set => _v = value;", lines, $"The setter must be joined under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Wraps members in a class <c>C</c> with the fields, the attribute, and the interface its members use
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using System;\n\nclass AAttribute : Attribute;\n\ninterface I\n{{\n    int Q {{ get; set; }}\n}}\n\nclass C : I\n{{\n    private static int _s;\n\n    private int _v;\n    private Action _h;\n\n{members}\n}}";
    }

    #endregion // Methods
}