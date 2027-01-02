using System.Collections.Generic;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the operator chains, method chains, and array initializers in the header of a <c>for</c> statement that cannot stand on one
/// line because of code between braces or a comment that keeps a line break: they are stacked completely, however short their lines are
/// (FMT-BREAK-099). A fixture is put together from a header with the placeholder <see cref="PartPlaceholder"/> and a construct with the
/// placeholder <see cref="CodePlaceholder"/>; the later lines of what replaces a placeholder are indented by the placeholder's column
/// </summary>
[TestClass]
public class ForHeaderStackedConstructTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// Stands for the construct under test in a header
    /// </summary>
    private const char PartPlaceholder = '¤';

    /// <summary>
    /// Stands for the code between braces in a construct
    /// </summary>
    private const char CodePlaceholder = '§';

    /// <summary>
    /// A maximum line length that only the statement of <see cref="LongStatement"/> exceeds
    /// </summary>
    private const int LongStatementMaximum = 58;

    /// <summary>
    /// The name of the code between braces whose statement is too long
    /// </summary>
    private const string LongStatement = "Lambda with a statement that is too long";

    /// <summary>
    /// A lambda with a block on one line
    /// </summary>
    private const string Lambda = "x => { return 1; }";

    /// <summary>
    /// The layout of <see cref="Lambda"/>
    /// </summary>
    private const string LambdaLines = "x =>\n{\n    return 1;\n}";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// For each part of a header, the header on one line and the header with one part per line
    /// </summary>
    private static readonly Dictionary<string, (string OneLine, string Stacked)> _headers = new()
                                                                                            {
                                                                                                ["Initializer"] = ("for (var i = ¤; j; i++)\n{\n}", "for (var i = ¤;\n     j;\n     i++)\n{\n}"),
                                                                                                ["Condition"] = ("for (var i = 0; ¤; i++)\n{\n}", "for (var i = 0;\n     ¤;\n     i++)\n{\n}"),
                                                                                                ["Incrementor"] = ("for (var i = 0; j; i = ¤)\n{\n}", "for (var i = 0;\n     j;\n     i = ¤)\n{\n}")
                                                                                            };

    /// <summary>
    /// Every kind of code between braces, on one line and in its layout
    /// </summary>
    private static readonly Dictionary<string, (string OneLine, string Lines)> _codeBetweenBraces = new()
                                                                                                    {
                                                                                                        ["Lambda"] = (Lambda, LambdaLines),
                                                                                                        [LongStatement] = ("x => { return Get(aaaaaaaaaaaa, bbbbbbbbbbbb); }", "x =>\n{\n    return Get(aaaaaaaaaaaa,\n               bbbbbbbbbbbb);\n}"),
                                                                                                        ["Anonymous method"] = ("delegate { return 1; }", "delegate\n{\n    return 1;\n}"),
                                                                                                        ["Object initializer"] = ("new A { B = 1 }", "new A\n{\n    B = 1\n}"),
                                                                                                        ["Collection initializer"] = ("new A { 1 }", "new A\n{\n    1\n}"),
                                                                                                        ["Anonymous object"] = ("new { B = 1 }", "new\n{\n    B = 1\n}"),
                                                                                                        ["With initializer"] = ("y with { B = 1 }", "y with\n  {\n      B = 1\n  }"),
                                                                                                        ["Switch expression"] = ("y switch { _ => 1 }", "y switch\n{\n    _ => 1\n}")
                                                                                                    };

    /// <summary>
    /// The constructs with a comment behind which the author broke the line, and their layout
    /// </summary>
    private static readonly Dictionary<string, (string Input, string Expected)> _commentsWithALineBreak = new()
                                                                                                          {
                                                                                                              ["Operator chain, first gap"] = ("a /* c */\n&& b && d", "a /* c */\n&& b\n&& d"),
                                                                                                              ["Operator chain, last gap"] = ("a && b /* c */\n&& d", "a\n&& b /* c */\n&& d"),
                                                                                                              ["Operator chain, end-of-line comment"] = ("a // c\n&& b && d", "a // c\n&& b\n&& d"),
                                                                                                              ["Operator chain, comment on its own line"] = ("a\n// c\n&& b && d", "a\n\n// c\n&& b\n&& d"),
                                                                                                              ["Operator chain, comment inside an operand"] = ("a && Get(b, /* c */\nd) && e", "a\n&& Get(b, /* c */\n       d)\n&& e"),
                                                                                                              ["Method chain, first gap"] = ("a.B(1) /* c */\n.C(2).D()", "a.B(1) /* c */\n .C(2)\n .D()"),
                                                                                                              ["Method chain, last gap"] = ("a.B(1).C(2) /* c */\n.D()", "a.B(1)\n .C(2) /* c */\n .D()"),
                                                                                                              ["Method chain, comment inside an argument list"] = ("a.B(1).C(b, /* c */\nd).D()", "a.B(1)\n .C(b, /* c */\n    d)\n .D()"),
                                                                                                              ["Array initializer, first gap"] = ("new[] { a, /* c */\nb, d }", "new[]\n{\n    a, /* c */\n    b,\n    d\n}"),
                                                                                                              ["Array initializer, last gap"] = ("new[] { a, b, /* c */\nd }", "new[]\n{\n    a,\n    b, /* c */\n    d\n}"),
                                                                                                              ["Array initializer, comment behind the opening brace"] = ("new[] { // c\na, b }", "new[]\n{ // c\n    a,\n    b\n}"),
                                                                                                              ["Array initializer, comment in front of the closing brace"] = ("new[] { a, b /* c */\n}", "new[]\n{\n    a,\n    b /* c */\n}"),
                                                                                                              ["Array initializer, comment inside an element"] = ("new[] { a, b, Get(d, /* c */\ne) }", "new[]\n{\n    a,\n    b,\n    Get(d, /* c */\n        e)\n}")
                                                                                                          };

    /// <summary>
    /// The constructs with a comment on one line that is too long, and their layout
    /// </summary>
    private static readonly Dictionary<string, (string Input, string Expected)> _commentsOnALineThatIsTooLong = new()
                                                                                                                {
                                                                                                                    ["Operator chain, first gap"] = ("aaaaaaaa /* c */ && bbbbbbbb && dddddddd", "aaaaaaaa /* c */\n&& bbbbbbbb\n&& dddddddd"),
                                                                                                                    ["Operator chain, last gap"] = ("aaaaaaaa && bbbbbbb /* c */ && dddddddd", "aaaaaaaa\n&& bbbbbbb /* c */\n&& dddddddd"),
                                                                                                                    ["Operator chain, every gap"] = ("aaaaaaaa /* c */ && bbbbbbb /* c */ && ddd", "aaaaaaaa /* c */\n&& bbbbbbb /* c */\n&& ddd"),
                                                                                                                    ["Operator chain, one operator"] = ("aaaaaaaa /* c */ && bbbbbbbbbbbbb", "aaaaaaaa /* c */\n&& bbbbbbbbbbbbb"),
                                                                                                                    ["Method chain, first gap"] = ("a.Bbbb(1) /* c */.Cccccc(2).Dddddd()", "a.Bbbb(1) /* c */\n .Cccccc(2)\n .Dddddd()"),
                                                                                                                    ["Method chain, last gap"] = ("a.Bbbb(1).Cccc(2) /* c */.Dddddd()", "a.Bbbb(1)\n .Cccc(2) /* c */\n .Dddddd()"),
                                                                                                                    ["Array initializer, first gap"] = ("new[] { aaaaaa, /* c */ bbbbbb, dddddd }", "new[]\n{\n    aaaaaa, /* c */\n    bbbbbb,\n    dddddd\n}"),
                                                                                                                    ["Array initializer, last gap"] = ("new[] { aaaaaa, bbbbbb, /* c */ dddddd }", "new[]\n{\n    aaaaaa,\n    bbbbbb, /* c */\n    dddddd\n}")
                                                                                                                };

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Every part of a header with every kind of code between braces
    /// </summary>
    public static IEnumerable<object[]> PartsWithCodeBetweenBraces => Combine(_codeBetweenBraces.Keys);

    /// <summary>
    /// Every part of a header with every comment behind which the author broke the line
    /// </summary>
    public static IEnumerable<object[]> PartsWithACommentAndALineBreak => Combine(_commentsWithALineBreak.Keys);

    /// <summary>
    /// Every part of a header with every comment on a line that is too long
    /// </summary>
    public static IEnumerable<object[]> PartsWithACommentOnALineThatIsTooLong => Combine(_commentsOnALineThatIsTooLong.Keys);

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies the maintainer's examples: a chain around a block whose line is too long, one around a short block, and one with a comment,
    /// written on one line, in the stacked layout, and stacked in part
    /// </summary>
    /// <param name="input">The header</param>
    /// <param name="expected">The expected header</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("for (var index = 0; index < limit && orders.Skip(index).Any(order => { return access.Permits(order.Owner, module.Owner, module.Name); }); index++)", "for (var index = 0;\n     index < limit\n     && orders.Skip(index)\n              .Any(order =>\n                   {\n                       return access.Permits(order.Owner,\n                                             module.Owner,\n                                             module.Name);\n                   });\n     index++)", DisplayName = "Statement that is too long, on one line")]
    [DataRow("for (var index = 0;\n     index < limit && orders.Skip(index).Any(order =>\n                                             {\n                                                 return access.Permits(order.Owner,\n                                                                       module.Owner,\n                                                                       module.Name);\n                                             });\n     index++)", "for (var index = 0;\n     index < limit\n     && orders.Skip(index)\n              .Any(order =>\n                   {\n                       return access.Permits(order.Owner,\n                                             module.Owner,\n                                             module.Name);\n                   });\n     index++)", DisplayName = "Statement that is too long, stacked in part")]
    [DataRow("for (var index = 0; index < limit && orders.Any(order => { return order.IsActive; }); index++)", "for (var index = 0;\n     index < limit\n     && orders.Any(order =>\n                   {\n                       return order.IsActive;\n                   });\n     index++)", DisplayName = "Short block, on one line")]
    [DataRow("for (var index = 0;\n     index < limit && orders.Any(order =>\n                                 {\n                                     return order.IsActive;\n                                 });\n     index++)", "for (var index = 0;\n     index < limit\n     && orders.Any(order =>\n                   {\n                       return order.IsActive;\n                   });\n     index++)", DisplayName = "Short block, stacked in part")]
    [DataRow("for (var index = 0; module.IsActive /* c */ && access.Permits(module.Name) && module.IsKnown; index++)", "for (var index = 0;\n     module.IsActive /* c */\n     && access.Permits(module.Name)\n     && module.IsKnown;\n     index++)", DisplayName = "Comment, on one line")]
    [DataRow("for (var index = 0;\n     module.IsActive /* c */\n     && access.Permits(module.Name) && module.IsKnown;\n     index++)", "for (var index = 0;\n     module.IsActive /* c */\n     && access.Permits(module.Name)\n     && module.IsKnown;\n     index++)", DisplayName = "Comment, stacked in part")]
    public void ExampleIsStackedWhateverLayoutItIsWrittenIn(string input, string expected)
    {
        AssertRuleResult(InMethod(input + "\n{\n}"), InMethod(expected + "\n{\n}"), maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the first method of the specification example: a method chain and an array around a block are stacked, while a row of the array
    /// and an operator chain in front of a comment stay on their lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    public void SpecExampleAMethodChainAndAnArrayAroundABlockAreStacked()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 void M(List<string> names, int limit)
                                 {
                                     for (var name = names.Where(item => { return item.Length > 3; }).OrderBy(item => item.Length).First(); limit > 0; limit--)
                                     {
                                     }

                                     for (int[,] table = { { 1, 2 }, { 3, names.Sum(item => { return item.Length; }) } }; limit > 0; limit--)
                                     {
                                     }

                                     for (var index = 0; index < limit; index = Math.Max(index + limit + 1, // the next one
                                                                                          limit))
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(List<string> names, int limit)
                                    {
                                        for (var name = names.Where(item =>
                                                                    {
                                                                        return item.Length > 3;
                                                                    })
                                                             .OrderBy(item => item.Length)
                                                             .First();
                                             limit > 0;
                                             limit--)
                                        {
                                        }

                                        for (int[,] table = {
                                                                { 1, 2 },
                                                                {
                                                                    3,
                                                                    names.Sum(item =>
                                                                              {
                                                                                  return item.Length;
                                                                              })
                                                                }
                                                            };
                                             limit > 0;
                                             limit--)
                                        {
                                        }

                                        for (var index = 0;
                                             index < limit;
                                             index = Math.Max(index + limit + 1, // the next one
                                                              limit))
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the second method of the specification example: the chains around a string over two lines and in a tuple are stacked, while a
    /// comparison with a literal, operators directly in an index, and the condition of a <c>while</c> statement stay on their lines
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-090")]
    [Requirement("FMT-BREAK-100")]
    [Requirement("FMT-BREAK-101")]
    public void SpecExampleOnlyBreakPointsOfAForHeaderAreStacked()
    {
        // Arrange
        const string input = """
                             using System;
                             using System.Collections.Generic;
                             using System.Linq;

                             class C
                             {
                                 void N(List<string> names, int[] values, string text, int limit)
                                 {
                                     for (var index = 0; index < limit && text != @"first
                             second" && index != 9; index++)
                                     {
                                     }

                                     for (var index = 0; names.Count(item => { return item.Length > 3 && item != text; }) > 0; index++)
                                     {
                                     }

                                     for (var index = 0; index < limit; index = values[index + 1 + names.Sum(item => { return item.Length; })])
                                     {
                                     }

                                     for (var pair = (limit + names.Sum(item => { return item.Length; }) + 1, 2); pair.Item1 > limit; limit++)
                                     {
                                     }

                                     while (limit > 0 && names.Any(item => { return item.Length > limit; }) && text != null)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void N(List<string> names, int[] values, string text, int limit)
                                    {
                                        for (var index = 0;
                                             index < limit
                                             && text != @"first
                                second"
                                             && index != 9;
                                             index++)
                                        {
                                        }

                                        for (var index = 0;
                                             names.Count(item =>
                                                         {
                                                             return item.Length > 3 && item != text;
                                                         }) > 0;
                                             index++)
                                        {
                                        }

                                        for (var index = 0;
                                             index < limit;
                                             index = values[index + 1 + names.Sum(item =>
                                                                                  {
                                                                                      return item.Length;
                                                                                  })])
                                        {
                                        }

                                        for (var pair = (limit
                                                         + names.Sum(item =>
                                                                     {
                                                                         return item.Length;
                                                                     })
                                                         + 1,
                                                         2);
                                             pair.Item1 > limit;
                                             limit++)
                                        {
                                        }

                                        while (limit > 0 && names.Any(item =>
                                                                      {
                                                                          return item.Length > limit;
                                                                      }) && text != null)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies the specification example: a header in which the wrap breaks the line next to a comment is laid out again with that line break
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-077")]
    public void SpecExampleALineBreakNextToACommentLaysTheHeaderOutAgain()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 void M(dynamic access, dynamic module)
                                 {
                                     for (var index = 0; access.Permits(module.DisplayName, /* the owner */ module.Owner) is 1000 or 2000 or 3; index++)
                                     {
                                     }

                                     for (var index = 0; index < 9 /* all */ && module.IsActive; index++)
                                     {
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M(dynamic access, dynamic module)
                                    {
                                        for (var index = 0;
                                             access.Permits(module.DisplayName, /* the owner */
                                                            module.Owner) is 1000 or 2000 or 3;
                                             index++)
                                        {
                                        }

                                        for (var index = 0; index < 9 /* all */ && module.IsActive; index++)
                                        {
                                        }
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected, maximumLineLength: 80);
        AssertRuleResult(input.Replace("/* the owner */ ", "/* the owner */\n", StringComparison.Ordinal), expected, maximumLineLength: 80);
    }

    /// <summary>
    /// Verifies that a line break inside a string, the lines of a directive, and disabled text stack the chain around them as well
    /// </summary>
    /// <param name="input">The statement, its later lines indented as in the document</param>
    /// <param name="expected">The expected statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-092")]
    [DataRow("for (; a\n#if X\n             && b\n#endif\n             && c && d;)\n        {\n        }", "for (;\n             a\n#if X\n             && b\n#endif\n             && c\n             && d;\n             )\n        {\n        }", DisplayName = "Operator chain, disabled text")]
    [DataRow("for (; a != @\"b\nc\" && d && e;)\n        {\n        }", "for (;\n             a != @\"b\nc\"\n             && d\n             && e;\n             )\n        {\n        }", DisplayName = "Operator chain, string")]
    [DataRow("for (; a.B(@\"b\nc\").C(1).D();)\n        {\n        }", "for (;\n             a.B(@\"b\nc\")\n              .C(1)\n              .D();\n             )\n        {\n        }", DisplayName = "Method chain, string")]
    [DataRow("for (var i = new[] { a, @\"b\nc\", d }; i;)\n        {\n        }", "for (var i = new[]\n                     {\n                         a,\n                         @\"b\nc\",\n                         d\n                     };\n             i;\n             )\n        {\n        }", DisplayName = "Array initializer, string")]
    [DataRow("for (; a /* b\nc */\n             && d && e;)\n        {\n        }", "for (;\n             a /* b\nc */\n             && d\n             && e;\n             )\n        {\n        }", DisplayName = "Operator chain, comment over two lines")]
    [DataRow("for (; a is @\"b\nc\" or 1 or 2;)\n        {\n        }", "for (;\n             a is @\"b\nc\"\n               or 1\n               or 2;\n             )\n        {\n        }", DisplayName = "Pattern chain, string")]
    public void ConstructAroundAnotherLineBreakThatStaysIsStacked(string input, string expected)
    {
        AssertRuleResult($"class C\n{{\n    void M()\n    {{\n        {input}\n    }}\n}}",
                         $"class C\n{{\n    void M()\n    {{\n        {expected}\n    }}\n}}");
    }

    /// <summary>
    /// Verifies a construct that ends with a string over several lines: an interpolated string consists of several tokens, so its line break
    /// stands in front of the last token of the construct and stacks it, while a plain string is the last token itself and does not
    /// </summary>
    /// <param name="input">The condition</param>
    /// <param name="expected">The expected condition</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("a != $@\"b\nc\"", "a\n     != $@\"b\nc\"", DisplayName = "Comparison, interpolated string")]
    [DataRow("a != $@\"b{d}\nc\"", "a\n     != $@\"b{d}\nc\"", DisplayName = "Comparison, interpolated string with a hole")]
    [DataRow("a != @\"b\nc\"", "a != @\"b\nc\"", DisplayName = "Comparison, plain string")]
    [DataRow("a && d != $@\"b\nc\"", "a\n     && d\n        != $@\"b\nc\"", DisplayName = "Comparison in a condition, interpolated string")]
    [DataRow("a && d != @\"b\nc\"", "a && d != @\"b\nc\"", DisplayName = "Comparison in a condition, plain string")]
    [DataRow("a ? d : $@\"b\nc\"", "a\n         ? d\n         : $@\"b\nc\"", DisplayName = "Conditional expression, interpolated string")]
    [DataRow("a is 1 or $@\"b\nc\"", "a is 1\n       or $@\"b\nc\"", DisplayName = "Pattern chain, interpolated string")]
    [DataRow("a is 1 or @\"b\nc\"", "a is 1 or @\"b\nc\"", DisplayName = "Pattern chain, plain string")]
    public void ConstructThatEndsWithAStringOverSeveralLinesIsStackedForAnInterpolatedOne(string input, string expected)
    {
        // The later lines of a string stand in the first column, so the document is written without a common indentation
        AssertRuleResult($"class C\n{{\n    void M()\n    {{\n        for (var i = 0; {input}; i++)\n        {{\n        }}\n    }}\n}}",
                         $"class C\n{{\n    void M()\n    {{\n        for (var i = 0;\n             {expected.Replace("\n     ", "\n             ", StringComparison.Ordinal)};\n             i++)\n        {{\n        }}\n    }}\n}}");
    }

    /// <summary>
    /// Verifies the other side: a conditional expression that spans several lines is spread wherever its line break stands, so a plain string
    /// over several lines that ends it spreads it as well
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-018")]
    public void ConditionalExpressionThatEndsWithAPlainStringOverSeveralLinesIsSpread()
    {
        AssertRuleResult("class C\n{\n    void M()\n    {\n        for (var i = 0; a ? d : @\"b\nc\"; i++)\n        {\n        }\n    }\n}",
                         "class C\n{\n    void M()\n    {\n        for (var i = 0;\n             a\n                 ? d\n                 : @\"b\nc\";\n             i++)\n        {\n        }\n    }\n}");
    }

    /// <summary>
    /// Verifies the same at the default maximum line length, where a line between the braces is too long
    /// </summary>
    /// <param name="input">The header</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-PIPE-004")]
    [DataRow("for (var index = 0; index < limit && orders.Skip(index).Any(order => { return registry.IsOrderPermitted(order.Customer.Region, customer.Region, order.Total, customer.MinimumTotal, customer.Owner); }); index++)", DisplayName = "On one line")]
    [DataRow("for (var index = 0;\n     index < limit && orders.Skip(index).Any(order =>\n                                             {\n                                                 return registry.IsOrderPermitted(order.Customer.Region,\n                                                                                  customer.Region,\n                                                                                  order.Total,\n                                                                                  customer.MinimumTotal,\n                                                                                  customer.Owner);\n                                             });\n     index++)", DisplayName = "Stacked in part")]
    public void ChainsAroundAStatementOverTheDefaultMaximumAreStacked(string input)
    {
        const string expected = "for (var index = 0;\n     index < limit\n     && orders.Skip(index)\n              .Any(order =>\n                   {\n                       return registry.IsOrderPermitted(order.Customer.Region,\n                                                        customer.Region,\n                                                        order.Total,\n                                                        customer.MinimumTotal,\n                                                        customer.Owner);\n                   });\n     index++)";

        AssertRuleResult(InMethod(input + "\n{\n}"), InMethod(expected + "\n{\n}"));
    }

    /// <summary>
    /// Verifies that an operator chain around every kind of code between braces breaks at every operator, in every part of a header
    /// </summary>
    /// <param name="part">The part of the header</param>
    /// <param name="code">The code between braces</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-089")]
    [DynamicData(nameof(PartsWithCodeBetweenBraces))]
    public void OperatorChainAroundCodeBetweenBracesIsStacked(string part, string code)
    {
        AssertLaidOut(part, code, "a && b && Get(§) && d", "a\n&& b\n&& Get(§)\n&& d");
    }

    /// <summary>
    /// Verifies that a method chain around every kind of code between braces breaks behind its first call, in every part of a header
    /// </summary>
    /// <param name="part">The part of the header</param>
    /// <param name="code">The code between braces</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-082")]
    [DynamicData(nameof(PartsWithCodeBetweenBraces))]
    public void MethodChainAroundCodeBetweenBracesIsStacked(string part, string code)
    {
        AssertLaidOut(part, code, "a.B(1).C(§).D()", "a.B(1)\n .C(§)\n .D()");
    }

    /// <summary>
    /// Verifies that an array initializer around every kind of code between braces gets one element per line, in every part of a header
    /// </summary>
    /// <param name="part">The part of the header</param>
    /// <param name="code">The code between braces</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-095")]
    [DynamicData(nameof(PartsWithCodeBetweenBraces))]
    public void ArrayInitializerAroundCodeBetweenBracesIsStacked(string part, string code)
    {
        AssertLaidOut(part, code, "new[] { a, b, § }", "new[]\n{\n    a,\n    b,\n    §\n}");
    }

    /// <summary>
    /// Verifies the other side: the constructs that are stacked with the first line break in them, in every part of a header
    /// </summary>
    /// <param name="input">The construct</param>
    /// <param name="expected">The expected construct</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("Get(a, b, §)", "Get(a,\n    b,\n    §)", DisplayName = "Argument list")]
    [DataRow("[a, b, §]", "[\n    a,\n    b,\n    §\n]", DisplayName = "Collection expression")]
    [DataRow("a ? b : §", "a\n    ? b\n    : §", DisplayName = "Conditional expression")]
    [DataRow("(a, b, §)", "(a,\n b,\n §)", DisplayName = "Tuple")]
    public void AnotherConstructAroundCodeBetweenBracesIsStacked(string input, string expected)
    {
        foreach (var part in _headers.Keys)
        {
            AssertLaidOut(part, "Lambda", input, expected);
        }
    }

    /// <summary>
    /// Verifies that an operator chain, a method chain, and an array initializer with a comment that keeps a line break are stacked, in every
    /// part of a header
    /// </summary>
    /// <param name="part">The part of the header</param>
    /// <param name="construct">The construct and its comment</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-001")]
    [DynamicData(nameof(PartsWithACommentAndALineBreak))]
    public void ConstructWithACommentThatKeepsALineBreakIsStacked(string part, string construct)
    {
        var (input, expected) = _commentsWithALineBreak[construct];

        AssertRuleResult(InMethod(Fill(_headers[part].OneLine, PartPlaceholder, input)),
                         InMethod(Fill(_headers[part].Stacked, PartPlaceholder, expected)));
    }

    /// <summary>
    /// Verifies that the constructs with a comment on a line that is too long are stacked and stay so when the header is formatted again
    /// </summary>
    /// <param name="part">The part of the header</param>
    /// <param name="construct">The construct and its comment</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-077")]
    [Requirement("FMT-PIPE-004")]
    [DynamicData(nameof(PartsWithACommentOnALineThatIsTooLong))]
    public void ConstructWithACommentOnALineThatIsTooLongIsStacked(string part, string construct)
    {
        var (input, expected) = _commentsOnALineThatIsTooLong[construct];

        AssertRuleResult(InMethod(Fill(_headers[part].OneLine, PartPlaceholder, input)),
                         InMethod(Fill(_headers[part].Stacked, PartPlaceholder, expected)),
                         maximumLineLength: 40);
    }

    /// <summary>
    /// Verifies the other side: the constructs that are stacked with the first line break in them, with a comment that keeps one
    /// </summary>
    /// <param name="input">The construct</param>
    /// <param name="expected">The expected construct</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-001")]
    [DataRow("Get(a, /* c */\nb, d)", "Get(a, /* c */\n    b,\n    d)", DisplayName = "Argument list")]
    [DataRow("[a, /* c */\nb, d]", "[\n    a, /* c */\n    b,\n    d\n]", DisplayName = "Collection expression")]
    [DataRow("a /* c */\n? b : d", "a /* c */\n    ? b\n    : d", DisplayName = "Conditional expression")]
    [DataRow("a is 1 /* c */\nor 2 or 3", "a is 1 /* c */\n  or 2\n  or 3", DisplayName = "Pattern chain")]
    [DataRow("(a, /* c */\nb, d)", "(a, /* c */\n b,\n d)", DisplayName = "Tuple")]
    public void AnotherConstructWithACommentThatKeepsALineBreakIsStacked(string input, string expected)
    {
        foreach (var (oneLine, stacked) in _headers.Values)
        {
            AssertRuleResult(InMethod(Fill(oneLine, PartPlaceholder, input)),
                             InMethod(Fill(stacked, PartPlaceholder, expected)));
        }
    }

    /// <summary>
    /// Verifies the other side: a comment without a line break behind it stacks no construct whose line fits
    /// </summary>
    /// <param name="construct">The construct</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("a /* c */ && b && d", DisplayName = "Operator chain")]
    [DataRow("a.B(1).C(2, /* c */ 3).D()", DisplayName = "Method chain")]
    [DataRow("new[] { a, /* c */ b, d }", DisplayName = "Array initializer")]
    public void ConstructWithACommentOnItsLineStaysOnOneLine(string construct)
    {
        foreach (var (oneLine, _) in _headers.Values)
        {
            var header = InMethod(Fill(oneLine, PartPlaceholder, construct));

            AssertRuleResult(header, header);
        }
    }

    /// <summary>
    /// Verifies that the chains of every rank of operators are stacked
    /// </summary>
    /// <param name="input">The construct</param>
    /// <param name="expected">The expected construct</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-089")]
    [DataRow("a || b || Get(§)", "a\n|| b\n|| Get(§)", DisplayName = "Conditional or")]
    [DataRow("a + b - Get(§)", "a\n+ b\n- Get(§)", DisplayName = "Sum")]
    [DataRow("a * b / Get(§)", "a\n* b\n/ Get(§)", DisplayName = "Product")]
    [DataRow("a << b >> Get(§)", "a\n<< b\n>> Get(§)", DisplayName = "Shift")]
    [DataRow("a & b & Get(§)", "a\n& b\n& Get(§)", DisplayName = "Bitwise and")]
    [DataRow("a == b != Get(§)", "a\n== b\n!= Get(§)", DisplayName = "Equality")]
    [DataRow("a < Get(§)", "a\n< Get(§)", DisplayName = "Comparison")]
    [DataRow("a ?? b ?? Get(§)", "a\n    ?? b\n    ?? Get(§)", DisplayName = "Null coalescing")]
    [DataRow("Get(§) + a + 1", "Get(§)\n+ a\n+ 1", DisplayName = "Code between braces in the first operand")]
    [DataRow("Get(§) - 1", "Get(§)\n- 1", DisplayName = "One operator with a number on its right")]
    public void OperatorChainOfEveryRankIsStacked(string input, string expected)
    {
        AssertLaidOut("Initializer", "Lambda", input, expected);
    }

    /// <summary>
    /// Verifies the operator chains nested in each other and in the list of another construct: each that holds the code between braces is
    /// stacked
    /// </summary>
    /// <param name="input">The construct</param>
    /// <param name="expected">The expected construct</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("Get(a, b && d && Get(§))", "Get(a,\n    b\n    && d\n    && Get(§))", DisplayName = "Operator chain in an argument list")]
    [DataRow("Get(b && d && Get(§))", "Get(b\n    && d\n    && Get(§))", DisplayName = "Operator chain in an argument list with one argument")]
    [DataRow("[a, b && d && Get(§)]", "[\n    a,\n    b\n    && d\n    && Get(§)\n]", DisplayName = "Operator chain in a collection expression")]
    [DataRow("new[] { a, b && d && Get(§) }", "new[]\n{\n    a,\n    b\n    && d\n    && Get(§)\n}", DisplayName = "Operator chain in an array initializer")]
    [DataRow("a ? b && d && Get(§) : e", "a\n    ? b\n      && d\n      && Get(§)\n    : e", DisplayName = "Operator chain in a branch")]
    [DataRow("a.B(b && d && Get(§)).C()", "a.B(b\n    && d\n    && Get(§))\n .C()", DisplayName = "Operator chain in the argument of a method chain")]
    [DataRow("a + b < d && e && f < g + Get(§) + h", "a + b < d\n&& e\n&& f\n   < g\n     + Get(§)\n     + h", DisplayName = "Operator chains of three ranks")]
    [DataRow("(a && b && Get(§)) || d", "(a\n && b\n && Get(§))\n|| d", DisplayName = "Operator chain in parentheses")]
    [DataRow("(a && b && Get(§), d)", "(a\n && b\n && Get(§),\n d)", DisplayName = "Operator chain in a tuple")]
    [DataRow("$\"{a + b + Get(§)}\"", "$\"{a\n   + b\n   + Get(§)}\"", DisplayName = "Operator chain in an interpolation")]
    public void NestedOperatorChainAroundCodeBetweenBracesIsStacked(string input, string expected)
    {
        AssertLaidOutInConditionAndIncrementor(input, expected);
    }

    /// <summary>
    /// Verifies the method chains and array initializers nested in another construct: each that holds the code between braces is stacked, and a
    /// row of an array beside it that can stand on one line stays there
    /// </summary>
    /// <param name="input">The construct</param>
    /// <param name="expected">The expected construct</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("Get(a, b.C(1).D(§))", "Get(a,\n    b.C(1)\n     .D(§))", DisplayName = "Method chain in an argument list")]
    [DataRow("Get(a, new[] { b, d, § })", "Get(a,\n    new[]\n    {\n        b,\n        d,\n        §\n    })", DisplayName = "Array initializer in an argument list")]
    [DataRow("[a, b.C(1).D(§)]", "[\n    a,\n    b.C(1)\n     .D(§)\n]", DisplayName = "Method chain in a collection expression")]
    [DataRow("a && b.C(1).D(§).E() && d", "a\n&& b.C(1)\n    .D(§)\n    .E()\n&& d", DisplayName = "Method chain in an operator chain")]
    [DataRow("new A { B = 1 }.C(1).D(§)", "new A\n{\n    B = 1\n}.C(1)\n .D(§)", DisplayName = "Method chain behind an object initializer")]
    [DataRow("new[,] { { 1, 2 }, { 3, Get(§) } }", "new[,]\n{\n    { 1, 2 },\n    {\n        3,\n        Get(§)\n    }\n}", DisplayName = "Rows of an array")]
    [DataRow("(a.B(1).C(§), d)", "(a.B(1)\n  .C(§),\n d)", DisplayName = "Method chain in a tuple")]
    public void NestedMethodChainOrArrayInitializerAroundCodeBetweenBracesIsStacked(string input, string expected)
    {
        AssertLaidOutInConditionAndIncrementor(input, expected);
    }

    /// <summary>
    /// Verifies that an operator chain, a method chain, and an array initializer around a nested conditional expression are stacked
    /// </summary>
    /// <param name="input">The construct</param>
    /// <param name="expected">The expected construct</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("a && b && Get(d ? e : f ? g : h)", "a\n&& b\n&& Get(d\n           ? e\n           : f\n               ? g\n               : h)", DisplayName = "Operator chain around a nested conditional expression")]
    [DataRow("a.B(1).C(d ? e : f ? g : h).D()", "a.B(1)\n .C(d\n        ? e\n        : f\n            ? g\n            : h)\n .D()", DisplayName = "Method chain around a nested conditional expression")]
    [DataRow("new[] { a, b, d ? e : f ? g : h }", "new[]\n{\n    a,\n    b,\n    d\n        ? e\n        : f\n            ? g\n            : h\n}", DisplayName = "Array initializer around a nested conditional expression")]
    public void ConstructAroundANestedConditionalExpressionIsStacked(string input, string expected)
    {
        AssertLaidOutInConditionAndIncrementor(input, expected);
    }

    /// <summary>
    /// Verifies that a construct beside the code between braces that can stand on one line stays there
    /// </summary>
    /// <param name="input">The construct</param>
    /// <param name="expected">The expected construct</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("Get(a && b && d, a.B(1).C(2).D(), new[] { 1, 2 }, §)", "Get(a && b && d,\n    a.B(1).C(2).D(),\n    new[] { 1, 2 },\n    §)", DisplayName = "Constructs beside the code between braces")]
    public void ConstructBesideCodeBetweenBracesStaysOnOneLine(string input, string expected)
    {
        AssertLaidOutInConditionAndIncrementor(input, expected);
    }

    /// <summary>
    /// Verifies that a header is laid out again once the wrap has written a line break next to a comment: a list the wrap broke before is joined
    /// when its line now fits and stays broken when it does not
    /// </summary>
    /// <param name="input">The header</param>
    /// <param name="expected">The expected header</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-PIPE-042")]
    [DataRow("for (int i = Get(aaaaaaaaaaaaaaaaaaaa, /* c */ bb), j = Put(dddddddd, eeeeee); j; i++)", "for (int i = Get(aaaaaaaaaaaaaaaaaaaa, /* c */\n                 bb), j = Put(dddddddd, eeeeee);\n     j;\n     i++)", DisplayName = "The later list fits")]
    [DataRow("for (int i = Get(aaaaaaaaaaaaaaaaaaaa, /* c */ bb), j = Put(ddddddddddddddd, eeeeeeeeeeee); j; i++)", "for (int i = Get(aaaaaaaaaaaaaaaaaaaa, /* c */\n                 bb), j = Put(ddddddddddddddd,\n                              eeeeeeeeeeee);\n     j;\n     i++)", DisplayName = "The later list is still too long")]
    [DataRow("for (; j; i = Get(aaaaaaaaaaaaaaaaaaaa, /* c */ bb), j = Put(dddddddd, eeeeee))", "for (;\n     j;\n     i = Get(aaaaaaaaaaaaaaaaaaaa, /* c */\n             bb), j = Put(dddddddd, eeeeee))", DisplayName = "The later list fits, incrementors")]
    public void HeaderIsLaidOutAgainAfterALineBreakNextToAComment(string input, string expected)
    {
        AssertRuleResult(InMethod(input + "\n{\n}"), InMethod(expected + "\n{\n}"), maximumLineLength: 60);
    }

    /// <summary>
    /// Verifies that a header is laid out again as well when the wrap breaks a construct and a phase then starts a line behind a comment
    /// in front of it: what the wrap broke before is joined when its line now fits and stays broken when it does not
    /// </summary>
    /// <param name="part">The part of the header the construct stands in</param>
    /// <param name="input">The construct</param>
    /// <param name="expected">The expected construct</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-PIPE-042")]
    [DataRow("Initializer", "new[] /* c */ { aaaaaaaaaaaaaaaa, bbbbbbbbbbbbbbb }", "new[] /* c */\n{ aaaaaaaaaaaaaaaa, bbbbbbbbbbbbbbb }", DisplayName = "Array, the initializer fits")]
    [DataRow("Initializer", "new[] /* c */ { aaaaaaaaaaaaaaaaaa, bbbbbbbbbbbbbbbbbb }", "new[] /* c */\n{\n    aaaaaaaaaaaaaaaaaa,\n    bbbbbbbbbbbbbbbbbb\n}", DisplayName = "Array, the initializer is still too long")]
    [DataRow("Initializer", "new[] /* c */ { aaaa, bbbb }, k = Put(dddd, eeee)", "new[] /* c */\n{ aaaa, bbbb }, k = Put(dddd, eeee)", DisplayName = "Array, a later list fits")]
    [DataRow("Condition", "aaaaaaaaaaaaaaaaaaaaaaaa is ( /* c */ bbbbbb or cccccc)", "aaaaaaaaaaaaaaaaaaaaaaaa is\n                         ( /* c */\n                             bbbbbb or cccccc\n                         )", DisplayName = "Pattern, the chain fits")]
    [DataRow("Condition", "aaaaaaaaaaaaaaaaaaaaaaaa is ( /* c */ bbbbbbbbbb or cccccccccc)", "aaaaaaaaaaaaaaaaaaaaaaaa is\n                         ( /* c */\n                             bbbbbbbbbb\n                             or cccccccccc\n                         )", DisplayName = "Pattern, the chain is still too long")]
    public void HeaderIsLaidOutAgainAfterAPhaseStartsALineBehindAComment(string part, string input, string expected)
    {
        var output = InMethod(Fill(_headers[part].Stacked, PartPlaceholder, expected));

        AssertRuleResult(InMethod(Fill(_headers[part].OneLine, PartPlaceholder, input)), output, maximumLineLength: 60);
        AssertRuleResult(InMethod(Fill(_headers[part].OneLine, PartPlaceholder, input.Replace("/* c */ ", "/* c */\n", StringComparison.Ordinal))),
                         output,
                         maximumLineLength: 60);
    }

    /// <summary>
    /// Verifies the other side: before C# 11, a hole of a string that is not verbatim cannot hold a line break, so its chain stays on one line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-044")]
    public void OperatorChainInAnInterpolationWithoutLineBreaksIsNotStacked()
    {
        var header = InMethod("for (var i = $\"{a + b + Get(x => { return 1; })}\"; j; i++)\n{\n}");

        AssertRuleResult(header, header, CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies the array initializer of a declaration, whose opening brace stays behind the equals sign
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-046")]
    public void ArrayInitializerOfADeclarationIsStacked()
    {
        AssertRuleResult(InMethod(Fill("for (int[] i = { a, b, Get(§) }; j; i++)\n{\n}", CodePlaceholder, Lambda)),
                         InMethod(Fill("for (int[] i = {\n                   a,\n                   b,\n                   Get(§)\n               };\n     j;\n     i++)\n{\n}",
                                       CodePlaceholder,
                                       LambdaLines)));
    }

    /// <summary>
    /// Verifies the gaps no multi-line form breaks: the operators directly in an index or an array size, a comparison with a literal, and a
    /// chain with one call stay on their lines, while the constructs around them and a method chain between the brackets are stacked
    /// </summary>
    /// <param name="input">The construct</param>
    /// <param name="expected">The expected construct</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-101")]
    [Requirement("FMT-BREAK-090")]
    [Requirement("FMT-BREAK-082")]
    [DataRow("v[a + b + Get(§)]", "v[a + b + Get(§)]", DisplayName = "Operators in an index")]
    [DataRow("v[Get(§) + a + 1]", "v[Get(§) + a + 1]", DisplayName = "Operators in an index behind the braces")]
    [DataRow("new int[a + b + Get(§)]", "new int[a + b + Get(§)]", DisplayName = "Operators in an array size")]
    [DataRow("v[(a + b + Get(§))]", "v[(a + b + Get(§))]", DisplayName = "Operators in parentheses in an index")]
    [DataRow("v[a.B(1).C(§)]", "v[a.B(1)\n   .C(§)]", DisplayName = "Method chain in an index")]
    [DataRow("v[Get(a + b + Get(§))]", "v[Get(a\n      + b\n      + Get(§))]", DisplayName = "Operators in an argument in an index")]
    [DataRow("v[a + Get(§)] + b + d", "v[a + Get(§)]\n+ b\n+ d", DisplayName = "Operators around an index")]
    [DataRow("a.B(1).C(§) > 0", "a.B(1)\n .C(§) > 0", DisplayName = "Comparison with a literal")]
    [DataRow("Get(§) > 0", "Get(§) > 0", DisplayName = "Comparison of a call with a literal")]
    [DataRow("a.B(§).C", "a.B(§).C", DisplayName = "Chain with one call")]
    public void GapThatIsNoBreakPointStaysOnItsLine(string input, string expected)
    {
        AssertLaidOut("Condition", "Lambda", input, expected);
    }

    /// <summary>
    /// Verifies that a construct that is no break point keeps the line break of a comment: operators directly in an index or an array size get
    /// no other one, and a chain with one call gets what a comment in front of its first link gives it anywhere else
    /// </summary>
    /// <param name="construct">The construct</param>
    /// <param name="expected">The expected construct</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-101")]
    [Requirement("SHARED-CHAIN-005")]
    [DataRow("v[a /* c */\n+ b + d]", "v[a /* c */\n  + b + d]", DisplayName = "Index")]
    [DataRow("new int[a /* c */\n+ b + d]", "new int[a /* c */\n        + b + d]", DisplayName = "Array size")]
    [DataRow("a // c\n.B.C(1)", "a // c\n.B\n.C(1)", DisplayName = "Chain with one call")]
    public void ConstructThatIsNoBreakPointKeepsTheLineBreakOfItsComment(string construct, string expected)
    {
        AssertRuleResult(InMethod(Fill(_headers["Condition"].OneLine, PartPlaceholder, construct)),
                         InMethod(Fill(_headers["Condition"].Stacked, PartPlaceholder, expected)));
    }

    /// <summary>
    /// Verifies the other side: a construct that can stand on one line stays there when another part of its header cannot, and is joined when
    /// the author wrapped it
    /// </summary>
    /// <param name="input">The condition</param>
    /// <param name="expected">The expected condition</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("a\n&& b\n&& d", "a && b && d", DisplayName = "Operator chain")]
    [DataRow("a.B(1)\n .C(2)\n .D()", "a.B(1).C(2).D()", DisplayName = "Method chain")]
    [DataRow("new[]\n{\n    a,\n    b\n}", "new[] { a, b }", DisplayName = "Array initializer")]
    public void ConstructThatCanStandOnOneLineIsJoinedBesideAnotherPart(string input, string expected)
    {
        var header = Fill("for (var i = Get(§);\n     ¤;\n     i++)\n{\n}", CodePlaceholder, LambdaLines);

        AssertRuleResult(InMethod(Fill(header, PartPlaceholder, input)),
                         InMethod(Fill(header, PartPlaceholder, expected)));
    }

    /// <summary>
    /// Verifies the other side: a comment that keeps the line break behind a construct, not inside it, does not stack it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    public void CommentBehindAConstructDoesNotStackIt()
    {
        AssertRuleResult(InMethod("for (var i = 0; a && b && d // c\n; i++)\n{\n}"),
                         InMethod("for (var i = 0;\n     a && b && d // c\n    ;\n     i++)\n{\n}"));
    }

    /// <summary>
    /// Verifies the other side: a construct between the braces is laid out as anywhere else, so its authored line breaks stay and code between
    /// braces inside it does not stack it
    /// </summary>
    /// <param name="code">The construct of the header</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("Get(x =>\n    {\n        return a && b\n               && d;\n    })", DisplayName = "Operator chain in a block")]
    [DataRow("Get(x =>\n    {\n        return a && b && Get(y =>\n                             {\n                                 return 1;\n                             });\n    })", DisplayName = "Operator chain around a block in a block")]
    [DataRow("new A\n{\n    B = a.B(1).C(y =>\n                 {\n                     return 1;\n                 }).D()\n}", DisplayName = "Method chain around a block in an object initializer")]
    [DataRow("Get(x =>\n    {\n        return new[]\n               {\n                   a, b,\n                   d\n               };\n    })", DisplayName = "Array initializer in a block")]
    public void ConstructBetweenTheBracesKeepsItsLineBreaks(string code)
    {
        var header = InMethod(Fill(_headers["Condition"].Stacked, PartPlaceholder, code));

        AssertRuleResult(header, header);
    }

    /// <summary>
    /// Verifies that the constructs are stacked without a maximum line length as well
    /// </summary>
    /// <param name="input">The construct</param>
    /// <param name="expected">The expected construct</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [DataRow("a && b.C(1).D(§)", "a\n&& b.C(1)\n    .D(§)", DisplayName = "Operator chain and method chain")]
    [DataRow("new[] { a, b, § }", "new[]\n{\n    a,\n    b,\n    §\n}", DisplayName = "Array initializer")]
    public void ConstructIsStackedWithoutAMaximumLineLength(string input, string expected)
    {
        AssertLaidOut("Condition", "Lambda", input, expected, int.MaxValue);
    }

    /// <summary>
    /// Verifies the other side: in the headers of other statements and in a <c>for</c> statement's body, a construct around code between braces
    /// or with a comment is not stacked when its lines fit
    /// </summary>
    /// <param name="statement">The statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-099")]
    [Requirement("FMT-BREAK-077")]
    [DataRow("if (a && b && Get(§) && d)\n{\n}", DisplayName = "if statement, operator chain")]
    [DataRow("if (a.B(1).C(§).D())\n{\n}", DisplayName = "if statement, method chain")]
    [DataRow("if (Get(new[]\n        {\n            a, b, §\n        }))\n{\n}", DisplayName = "if statement, array initializer")]
    [DataRow("if (a /* c */\n    && b && d)\n{\n}", DisplayName = "if statement, comment")]
    [DataRow("while (a && b && Get(§) && d)\n{\n}", DisplayName = "while statement, operator chain")]
    [DataRow("while (a.B(1).C(§).D())\n{\n}", DisplayName = "while statement, method chain")]
    [DataRow("while (Get(new[]\n           {\n               a, b, §\n           }))\n{\n}", DisplayName = "while statement, array initializer")]
    [DataRow("while (a /* c */\n       && b && d)\n{\n}", DisplayName = "while statement, comment")]
    [DataRow("foreach (var i in a.B(1).C(§).D())\n{\n}", DisplayName = "foreach statement")]
    [DataRow("for (;;)\n{\n    var i = a && b && Get(§);\n}", DisplayName = "Body of a for statement")]
    public void ConstructOutsideAForHeaderIsNotStacked(string statement)
    {
        var text = InMethod(Fill(statement, CodePlaceholder, LambdaLines));

        AssertRuleResult(text, text);
    }

    /// <summary>
    /// Combines every part of a header with every name
    /// </summary>
    /// <param name="names">The names</param>
    /// <returns>The test rows</returns>
    private static IEnumerable<object[]> Combine(IEnumerable<string> names)
    {
        return names.SelectMany(name => _headers.Keys.Select(part => new object[] { part, name }));
    }

    /// <summary>
    /// Verifies the layout of a header with a construct around code between braces, once written on one line and once with one part per line,
    /// the code between the braces laid out, and the construct otherwise on one line
    /// </summary>
    /// <param name="part">The part of the header the construct stands in</param>
    /// <param name="code">The code between braces</param>
    /// <param name="input">The construct on one line</param>
    /// <param name="expected">The expected construct</param>
    /// <param name="maximumLineLength">The maximum line length, or <see langword="null"/> for the one of the code between braces</param>
    private static void AssertLaidOut(string part, string code, string input, string expected, int? maximumLineLength = null)
    {
        var header = _headers[part];

        var (oneLine, lines) = _codeBetweenBraces[code];

        var maximum = maximumLineLength ?? (code == LongStatement ? LongStatementMaximum : FormatterPass.DefaultMaximumLineLength);
        var output = InMethod(Fill(Fill(header.Stacked, PartPlaceholder, expected), CodePlaceholder, lines));

        AssertRuleResult(InMethod(Fill(Fill(header.OneLine, PartPlaceholder, input), CodePlaceholder, oneLine)),
                         output,
                         maximumLineLength: maximum);
        AssertRuleResult(InMethod(Fill(Fill(header.Stacked, PartPlaceholder, input), CodePlaceholder, lines)),
                         output,
                         maximumLineLength: maximum);
    }

    /// <summary>
    /// Replaces a placeholder and indents the later lines of the code, apart from blank ones, by the column of the placeholder
    /// </summary>
    /// <param name="text">The text with the placeholder</param>
    /// <param name="placeholder">The placeholder</param>
    /// <param name="code">The code</param>
    /// <returns>The text with the code</returns>
    private static string Fill(string text, char placeholder, string code)
    {
        var index = text.IndexOf(placeholder, StringComparison.Ordinal);

        if (index < 0)
        {
            return text;
        }

        var indentation = new string(' ', index - text.LastIndexOf('\n', index) - 1);
        var lines = code.Replace("\n", $"\n{indentation}", StringComparison.Ordinal)
                        .Replace($"\n{indentation}\n", "\n\n", StringComparison.Ordinal);

        return $"{text[..index]}{lines}{text[(index + 1)..]}";
    }

    /// <summary>
    /// Puts a statement into a method
    /// </summary>
    /// <param name="statement">The statement, its later lines indented as if it started in the first column</param>
    /// <returns>The document</returns>
    private static string InMethod(string statement)
    {
        return Fill("class C\n{\n    void M()\n    {\n        ¤\n    }\n}", PartPlaceholder, statement);
    }

    /// <summary>
    /// Asserts the layout of a construct around a lambda in the condition and around an object initializer in the incrementor of a header
    /// </summary>
    /// <param name="input">The construct</param>
    /// <param name="expected">The expected construct</param>
    private static void AssertLaidOutInConditionAndIncrementor(string input, string expected)
    {
        AssertLaidOut("Condition", "Lambda", input, expected);
        AssertLaidOut("Incrementor", "Object initializer", input, expected);
    }

    #endregion // Methods
}