using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests that a collection expression, a list pattern, and a positional pattern clause that span several lines are laid out
/// alike: one element per line, the first element on the line after the opening delimiter, the closing delimiter on a line of
/// its own (FMT-BREAK-022), every element one level deeper than the opening delimiter, and the closing delimiter in its column
/// (FMT-INDENT-025), with one, with three, and with nested elements
/// </summary>
[TestClass]
public class DelimitedListLayoutParityTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the layout of one wrapped delimited list
    /// </summary>
    /// <param name="statement">The statement of the input, indented as a statement of the method body</param>
    /// <param name="expectedStatement">The expected statement of the output</param>
    [TestMethod]
    [Requirement("FMT-BREAK-022")]
    [Requirement("FMT-INDENT-025")]
    [DataRow("        int[] a = [\n            1];",
             "        int[] a = [\n                      1\n                  ];",
             DisplayName = "Collection expression, one element")]
    [DataRow("        int[] b = [1, 2,\n            3];",
             "        int[] b = [\n                      1,\n                      2,\n                      3\n                  ];",
             DisplayName = "Collection expression, three elements")]
    [DataRow("        int[][] c = [[1,\n            2], [3]];",
             "        int[][] c = [\n                        [\n                            1,\n                            2\n                        ],\n                        [3]\n                    ];",
             DisplayName = "Collection expression, nested")]
    [DataRow("        var d = xs is [\n            1];",
             "        var d = xs is [\n                          1\n                      ];",
             DisplayName = "List pattern, one element")]
    [DataRow("        var e = xs is [1, 2,\n            3];",
             "        var e = xs is [\n                          1,\n                          2,\n                          3\n                      ];",
             DisplayName = "List pattern, three elements")]
    [DataRow("        var f = ys is [[1,\n            2], ..];",
             "        var f = ys is [\n                          [\n                              1,\n                              2\n                          ],\n                          ..\n                      ];",
             DisplayName = "List pattern, nested")]
    [DataRow("        var g = o is P1(\n            1);",
             "        var g = o is P1(\n                           1\n                       );",
             DisplayName = "Positional pattern with a type, one element")]
    [DataRow("        var h = o is P(1, 2,\n            3);",
             "        var h = o is P(\n                          1,\n                          2,\n                          3\n                      );",
             DisplayName = "Positional pattern with a type, three elements")]
    [DataRow("        var i = o is (1, (2,\n            3));",
             "        var i = o is (\n                         1,\n                         (\n                             2,\n                             3\n                         )\n                     );",
             DisplayName = "Positional pattern without a type, nested")]
    public void WrappedDelimitedListGetsOneElementPerLineIndentedFromItsOpeningDelimiter(string statement, string expectedStatement)
    {
        AssertRuleResult(CreateFixture(statement), CreateFixture(expectedStatement));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Places the statement into a method body that declares every name the statements use
    /// </summary>
    /// <param name="statement">The statement, indented as a statement of the method body</param>
    /// <returns>The fixture's text</returns>
    private static string CreateFixture(string statement)
    {
        return $"record P(int A, int B, int C);\n\nrecord P1(int A);\n\nclass C\n{{\n    void M(object o, int[] xs, int[][] ys)\n    {{\n{statement}\n    }}\n}}";
    }

    #endregion // Methods
}