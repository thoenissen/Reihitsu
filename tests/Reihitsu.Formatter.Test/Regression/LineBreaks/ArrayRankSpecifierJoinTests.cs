using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the join of an array rank specifier onto the token in front of it (FMT-BREAK-054): the <c>[</c> of
/// every rank specifier joins the last token of the element type or the <c>]</c> of the rank specifier in front of it, wherever
/// the array type stands
/// </summary>
[TestClass]
public class ArrayRankSpecifierJoinTests : FormatterTestsBase
{
    #region Methods

    /// <summary>
    /// Verifies the specification example: the rank specifier joins its element type in a field, an array creation, a jagged
    /// array creation, <c>typeof</c>, and a cast
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-054")]
    public void SpecExampleRankSpecifierJoinsTheTokenInFrontOfIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int
                                     [] _a;

                                 void M(object o)
                                 {
                                     var f = new int
                                         [3];
                                     var g = new int[3]
                                         [];
                                     var t = typeof(int
                                         []);
                                     var c = (int
                                         [])o;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int[] _a;

                                    void M(object o)
                                    {
                                        var f = new int[3];
                                        var g = new int[3][];
                                        var t = typeof(int[]);
                                        var c = (int[])o;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the places an array type stands that the specification example does not show: the rank specifier joins the token
    /// in front of it
    /// </summary>
    /// <param name="statement">The statement with the line break in front of the rank specifier</param>
    /// <param name="joined">The joined statement</param>
    [TestMethod]
    [Requirement("FMT-BREAK-054")]
    [DataRow("        Span<int> s = stackalloc int\n            [3];", "        Span<int> s = stackalloc int[3];", DisplayName = "Stackalloc array creation")]
    [DataRow("        int\n            [] l = [];", "        int[] l = [];", DisplayName = "Type of a local")]
    [DataRow("        var d = default(int\n            []);", "        var d = default(int[]);", DisplayName = "Default")]
    [DataRow("        var p = o is int\n            [] v;", "        var p = o is int[] v;", DisplayName = "Declaration pattern")]
    [DataRow("        var l = new List<int\n            []>();", "        var l = new List<int[]>();", DisplayName = "Type argument")]
    [DataRow("        int?\n            [] n = null;", "        int?[] n = null;", DisplayName = "Nullable element type")]
    [DataRow("        var m = new int\n            [2, 3];", "        var m = new int[2, 3];", DisplayName = "Multi-dimensional array creation")]
    [DataRow("        var f = new int\n\n            [3];", "        var f = new int[3];", DisplayName = "Across a blank line")]
    [DataRow("        Use(new int\n            [3]);", "        Use(new int[3]);", DisplayName = "Inside a list element")]
    public void RankSpecifierJoinsWhereverTheArrayTypeStands(string statement, string joined)
    {
        AssertRuleResult(WrapInMethod(statement), WrapInMethod(joined));
    }

    /// <summary>
    /// Verifies the array types of declarations the specification example does not show: a parameter and a return type, each
    /// joined
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-054")]
    public void RankSpecifierOfAParameterAndAReturnTypeJoins()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int
                                     [] Get(int
                                     [] a)
                                 {
                                     return a;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int[] Get(int[] a)
                                    {
                                        return a;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Wraps statements in a method of a class, with the parameter and helper the statements use
    /// </summary>
    /// <param name="statements">The statements, indented by eight spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInMethod(string statements)
    {
        return $"using System;\nusing System.Collections.Generic;\n\nclass C\n{{\n    void M(object o)\n    {{\n{statements}\n    }}\n\n    void Use(object value)\n    {{\n    }}\n}}";
    }

    #endregion // Methods
}