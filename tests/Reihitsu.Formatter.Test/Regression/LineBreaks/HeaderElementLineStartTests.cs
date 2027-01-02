using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the line start of the header elements of a compilation unit, a namespace, and a file-scoped namespace:
/// an extern alias directive, a using directive, or a file attribute list that shares a line with the <c>;</c> of an extern alias
/// directive, a using directive, or a file-scoped namespace's head, or with the <c>]</c> of a file attribute list, starts its own
/// line; a comment behind that token stays on its line, and an element that already starts its line is not changed
/// </summary>
[TestClass]
public class HeaderElementLineStartTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The class that follows the header in every fixture of a compilation unit
    /// </summary>
    private const string TrailingClass = "\nclass C\n{\n    int x;\n}";

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies the first example of FMT-BREAK-064: two extern alias directives, a using directive, and an attribute list on one
    /// line each start their own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void HeaderOnOneLineStartsEachElementOnItsOwnLine()
    {
        const string input = """
                             extern alias X;extern alias Y;using System;[assembly: CLSCompliant(true)]
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                extern alias X;
                                extern alias Y;

                                using System;

                                [assembly: CLSCompliant(true)]

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the second example of FMT-BREAK-064: a header whose elements already start their own lines is left unchanged
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void HeaderWithEachElementOnItsOwnLineIsUnchanged()
    {
        const string input = """
                             extern alias X;
                             extern alias Y;

                             using System;

                             [assembly: CLSCompliant(true)]

                             class C
                             {
                                 int x;
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies the comment example of FMT-BREAK-064: a <c>/* */</c> comment behind the directive stays on the directive's line,
    /// and the attribute list starts the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void CommentBehindDirectiveStaysOnTheDirectivesLine()
    {
        const string input = """
                             using System; /* c */[assembly: CLSCompliant(true)]
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System; /* c */

                                [assembly: CLSCompliant(true)]

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the file-scoped namespace example of FMT-BREAK-064: a using directive behind the namespace's head starts its own
    /// line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void UsingBehindFileScopedNamespaceHeadStartsItsOwnLine()
    {
        const string input = """
                             namespace N;using System;
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                namespace N;

                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the namespace example of FMT-BREAK-064: a using directive behind an extern alias directive in a namespace starts
    /// its own line, at the namespace's indentation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void UsingBehindExternAliasInNamespaceStartsItsOwnLine()
    {
        const string input = """
                             namespace N
                             {
                                 extern alias X;using System;
                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    extern alias X;

                                    using System;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the reorder example of FMT-BREAK-064: the attribute list behind the directive that the using phase makes the
    /// block's last starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void AttributeListBehindTheDirectiveTheReorderMakesLastStartsItsOwnLine()
    {
        const string input = """
                             using System.Text;using System;[assembly: CLSCompliant(true)]
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Text;

                                [assembly: CLSCompliant(true)]

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the attribute list behind a block of three directives starts its own line when the reorder makes the first
    /// directive of the input the block's last, so neither the input's last directive nor the middle one keeps the list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void AttributeListBehindThreeReorderedDirectivesStartsItsOwnLine()
    {
        const string input = """
                             using System.Text;using System;using System.Linq;[assembly: CLSCompliant(true)]
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System;
                                using System.Linq;
                                using System.Text;

                                [assembly: CLSCompliant(true)]

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the attribute list behind two identical directives on one line starts its own line behind the second one
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void AttributeListBehindTwoIdenticalDirectivesStartsItsOwnLine()
    {
        const string input = """
                             using System;using System;[assembly: CLSCompliant(true)]
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System;
                                using System;

                                [assembly: CLSCompliant(true)]

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies, for every pair of header elements in a compilation unit, that the element behind the directive on its line starts
    /// its own line, whatever kind of extern alias or using directive stands in front of it and whether the gap holds a space
    /// </summary>
    /// <param name="header">The header of the input, on one line</param>
    /// <param name="expectedHeader">The expected header</param>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    [DataRow("extern alias X;extern alias Y;", "extern alias X;\nextern alias Y;\n", DisplayName = "Extern alias behind an extern alias")]
    [DataRow("extern alias X;using System;", "extern alias X;\n\nusing System;\n", DisplayName = "Using directive behind an extern alias")]
    [DataRow("extern alias X;[assembly: System.CLSCompliant(true)]", "extern alias X;\n\n[assembly: System.CLSCompliant(true)]\n", DisplayName = "Assembly attribute list behind an extern alias")]
    [DataRow("using System;[assembly: CLSCompliant(true)]", "using System;\n\n[assembly: CLSCompliant(true)]\n", DisplayName = "Assembly attribute list behind a using directive")]
    [DataRow("using System;[module: CLSCompliant(true)]", "using System;\n\n[module: CLSCompliant(true)]\n", DisplayName = "Module attribute list behind a using directive")]
    [DataRow("using System; [assembly: CLSCompliant(true)]", "using System;\n\n[assembly: CLSCompliant(true)]\n", DisplayName = "Assembly attribute list behind a using directive and a space")]
    [DataRow("global using System;[assembly: CLSCompliant(true)]", "global using System;\n\n[assembly: CLSCompliant(true)]\n", DisplayName = "Assembly attribute list behind a global using directive")]
    [DataRow("using S = System;[assembly: S.CLSCompliant(true)]", "using S = System;\n\n[assembly: S.CLSCompliant(true)]\n", DisplayName = "Assembly attribute list behind a using alias")]
    [DataRow("using static System.Math;[assembly: System.CLSCompliant(true)]", "using static System.Math;\n\n[assembly: System.CLSCompliant(true)]\n", DisplayName = "Assembly attribute list behind a static using directive")]
    public void ElementBehindTheDirectiveOnItsLineStartsItsOwnLine(string header, string expectedHeader)
    {
        AssertRuleResult(header + TrailingClass, expectedHeader + TrailingClass);
    }

    /// <summary>
    /// Verifies that an attribute list behind another attribute list on its line starts its own line, while the first list, which
    /// already starts its line behind the using directive, is not changed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void AttributeListBehindAnAttributeListStartsItsOwnLine()
    {
        const string input = """
                             using System;
                             [assembly: CLSCompliant(true)][module: CLSCompliant(true)]
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System;

                                [assembly: CLSCompliant(true)]
                                [module: CLSCompliant(true)]

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attribute list written over several lines behind a using directive starts its own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void MultiLineAttributeListBehindUsingDirectiveStartsItsOwnLine()
    {
        const string input = """
                             using System;[assembly: CLSCompliant(
                                 true)]
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System;

                                [assembly: CLSCompliant(true)]

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attribute list behind a using directive starts its own line in a file with top-level statements
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void AttributeListBehindUsingDirectiveStartsItsOwnLineAboveTopLevelStatements()
    {
        const string input = """
                             using System;[assembly: CLSCompliant(true)]
                             Console.WriteLine();
                             """;
        const string expected = """
                                using System;

                                [assembly: CLSCompliant(true)]

                                Console.WriteLine();
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that, in a file-scoped namespace, an extern alias directive behind the namespace's head, a second extern alias
    /// directive, and a using directive behind them each start their own line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void ExternAliasesAndUsingBehindFileScopedNamespaceHeadStartTheirOwnLines()
    {
        const string input = """
                             namespace N;extern alias X;extern alias Y;using System;
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                namespace N;

                                extern alias X;
                                extern alias Y;

                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that, in a namespace, an extern alias directive behind another one and a using directive behind them each start
    /// their own line at the namespace's indentation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void ExternAliasesAndUsingInNamespaceStartTheirOwnLines()
    {
        const string input = """
                             namespace N
                             {
                                 extern alias X;extern alias Y;using System;
                                 class C
                                 {
                                     int x;
                                 }
                             }
                             """;
        const string expected = """
                                namespace N
                                {
                                    extern alias X;
                                    extern alias Y;

                                    using System;

                                    class C
                                    {
                                        int x;
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that, in a namespace nested in another namespace, a using directive behind an extern alias directive starts its
    /// own line at the inner namespace's indentation
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void UsingBehindExternAliasInNestedNamespaceStartsItsOwnLine()
    {
        const string input = """
                             namespace A
                             {
                                 namespace B
                                 {
                                     extern alias X;using System;
                                     class C
                                     {
                                         int x;
                                     }
                                 }
                             }
                             """;
        const string expected = """
                                namespace A
                                {
                                    namespace B
                                    {
                                        extern alias X;

                                        using System;

                                        class C
                                        {
                                            int x;
                                        }
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> comment written directly behind the directive's <c>;</c> stays on the directive's line,
    /// one space behind the <c>;</c>, and the attribute list starts the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    [Requirement("FMT-SPACE-046")]
    public void CommentDirectlyBehindDirectiveStaysOnTheDirectivesLine()
    {
        const string input = """
                             using System;/* c */[assembly: CLSCompliant(true)]
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System; /* c */

                                [assembly: CLSCompliant(true)]

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a <c>/* */</c> comment behind an extern alias directive stays on its line, and the using directive behind it
    /// starts the next line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void CommentBehindExternAliasStaysOnItsLine()
    {
        const string input = """
                             extern alias X; /* c */using System;
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                extern alias X; /* c */

                                using System;

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attribute list behind a line that ends with a <c>//</c> comment behind the directive already starts its
    /// line and is not changed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void AttributeListBehindEndOfLineCommentIsUnchanged()
    {
        const string input = """
                             using System; // c

                             [assembly: CLSCompliant(true)]

                             class C
                             {
                                 int x;
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an attribute list on a line of its own behind a <c>/* */</c> comment on the line between it and the directive
    /// is not changed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    public void AttributeListBehindCommentLineIsUnchanged()
    {
        const string input = """
                             using System;

                             /* c */
                             [assembly: CLSCompliant(true)]

                             class C
                             {
                                 int x;
                             }
                             """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that an attribute list behind a <c>#pragma</c> directive on the line between it and the using directive
    /// already starts its line, and that only the blank lines behind the using block, in front of the directive, and
    /// behind the attribute list are inserted
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    [Requirement("FMT-BLANK-023")]
    [Requirement("FMT-BLANK-026")]
    [Requirement("FMT-BLANK-027")]
    public void AttributeListBehindPragmaDirectiveStaysOnItsLine()
    {
        const string input = """
                             using System;
                             #pragma warning disable CS3021
                             [assembly: CLSCompliant(true)]
                             class C
                             {
                                 int x;
                             }
                             """;
        const string expected = """
                                using System;

                                #pragma warning disable CS3021
                                [assembly: CLSCompliant(true)]

                                class C
                                {
                                    int x;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that an attribute list inside an <c>#if</c> group behind the using directive already starts its line and is not
    /// changed, also when the group's condition is false and the list is disabled text
    /// </summary>
    /// <param name="condition">The condition of the <c>#if</c> directive</param>
    [TestMethod]
    [Requirement("FMT-BREAK-064")]
    [DataRow("DEBUG", DisplayName = "Active group")]
    [DataRow("false", DisplayName = "Disabled group")]
    public void AttributeListInsideConditionalGroupIsUnchanged(string condition)
    {
        var input = $$"""
                      using System;
                      #if {{condition}}
                      [assembly: CLSCompliant(true)]
                      #endif

                      class C
                      {
                          int x;
                      }
                      """;

        AssertRuleResult(input);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment between the directive and the attribute list on its line, which documents
    /// nothing, stays on the directive's line with the space it lacks and does not keep the attribute list there: the
    /// comment's text survives exactly once, and the output is a fixed point
    /// </summary>
    [TestMethod]
    [Requirement("FMT-DOC-014")]
    [Requirement("FMT-DOC-003")]
    [Requirement("FMT-BREAK-064")]
    [Requirement("FMT-PIPE-002")]
    [Requirement("FMT-SPACE-046")]
    public void AttributeListBehindDelimitedDocumentationCommentLeavesTheDirectivesLine()
    {
        const string input = """
                             using System;/** c */[assembly: CLSCompliant(true)]
                             class C
                             {
                                 int x;
                             }
                             """;

        foreach (var endOfLine in _lineEndings)
        {
            var output = FormatWithPipeline(input, endOfLine);
            var lines = output.Split(endOfLine);
            var index = Array.FindIndex(lines, line => line.Contains("using System;", StringComparison.Ordinal));

            Assert.IsGreaterThanOrEqualTo(0,
                                          index,
                                          $"The output under {DescribeLineEnding(endOfLine)} line endings lost the using directive:{endOfLine}{output}");
            Assert.AreEqual("using System; /** c */",
                            lines[index],
                            $"The using directive's line must end behind the documentation comment under {DescribeLineEnding(endOfLine)} line endings:{endOfLine}{output}");
            Assert.IsGreaterThan(index,
                                 Array.FindIndex(lines, line => line.Contains("[assembly: CLSCompliant(true)]", StringComparison.Ordinal)),
                                 $"The attribute list must follow the directive's line under {DescribeLineEnding(endOfLine)} line endings:{endOfLine}{output}");

            const string comment = "/** c */";

            var commentIndex = output.IndexOf(comment, StringComparison.Ordinal);
            var usingEnd = output.IndexOf("using System;", StringComparison.Ordinal) + "using System;".Length;
            var listIndex = output.IndexOf("[assembly: CLSCompliant(true)]", StringComparison.Ordinal);

            Assert.IsGreaterThanOrEqualTo(0,
                                          commentIndex,
                                          $"The output under {DescribeLineEnding(endOfLine)} line endings lost the documentation comment or changed its text:{endOfLine}{output}");
            Assert.AreEqual(-1,
                            output.IndexOf(comment, commentIndex + comment.Length, StringComparison.Ordinal),
                            $"The documentation comment must occur exactly once under {DescribeLineEnding(endOfLine)} line endings:{endOfLine}{output}");
            Assert.IsGreaterThanOrEqualTo(usingEnd,
                                          commentIndex,
                                          $"The documentation comment must stay behind the using directive under {DescribeLineEnding(endOfLine)} line endings:{endOfLine}{output}");
            Assert.IsGreaterThan(commentIndex,
                                 listIndex,
                                 $"The documentation comment must stay in front of the attribute list under {DescribeLineEnding(endOfLine)} line endings:{endOfLine}{output}");
            Assert.IsTrue(string.IsNullOrWhiteSpace(output[(commentIndex + comment.Length)..listIndex]),
                          $"Only whitespace may stand between the documentation comment and the attribute list under {DescribeLineEnding(endOfLine)} line endings:{endOfLine}{output}");
        }

        AssertSecondPassIsStable(input);
    }

    #endregion // Tests
}