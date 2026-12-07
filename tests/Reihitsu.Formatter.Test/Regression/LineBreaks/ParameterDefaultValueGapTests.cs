using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests that the value of a parameter's default starts on the line of its <c>=</c>, whatever value stands behind the
/// <c>=</c> and whichever declaration owns the parameter list (FMT-BREAK-016)
/// </summary>
[TestClass]
public class ParameterDefaultValueGapTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the example of FMT-BREAK-016: a parameter's default value that is a multi-line raw string literal starts on
    /// the <c>=</c> line, its content and closing quotes under its opening quotes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    public void SpecExampleMultiLineRawStringDefaultStartsOnTheEqualsLine()
    {
        const string input = """"
                             class C
                             {
                                 void M(string s =
                                            """
                                            a
                                            """)
                                 {
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    void M(string s = """
                                                      a
                                                      """)
                                    {
                                    }
                                }
                                """";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter's default value that is a multi-line verbatim string literal starts on the <c>=</c> line and
    /// keeps its content as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    public void MultiLineVerbatimStringDefaultStartsOnTheEqualsLine()
    {
        const string input = "class C\n{\n    void M(string s =\n               @\"a\nb\")\n    {\n    }\n}";
        const string expected = "class C\n{\n    void M(string s = @\"a\nb\")\n    {\n    }\n}";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that a parameter's default value that is a multi-line interpolated raw string literal starts on the <c>=</c>
    /// line, its content and closing quotes under its opening quotes
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    public void MultiLineInterpolatedRawStringDefaultStartsOnTheEqualsLine()
    {
        const string input = """"
                             class C
                             {
                                 void M(string s =
                                            $"""
                                            a {K}
                                            """)
                                 {
                                 }

                                 const string K = "k";
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    void M(string s = $"""
                                                       a {K}
                                                       """)
                                    {
                                    }

                                    const string K = "k";
                                }
                                """";

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies, for each declaration that owns a parameter list other than a method, that a one-line default value wrapped
    /// behind its <c>=</c> is joined onto the <c>=</c> line
    /// </summary>
    /// <param name="input">The input source text</param>
    /// <param name="expected">The expected output</param>
    [TestMethod]
    [Requirement("FMT-BREAK-016")]
    [DataRow("class C(int a =\n            1)\n{\n    int A => a;\n}", "class C(int a = 1)\n{\n    int A => a;\n}", DisplayName = "Primary constructor")]
    [DataRow("class C\n{\n    C(int a =\n          1)\n    {\n    }\n}", "class C\n{\n    C(int a = 1)\n    {\n    }\n}", DisplayName = "Constructor")]
    [DataRow("class C\n{\n    int this[int i, int j =\n                        2] => i + j;\n}", "class C\n{\n    int this[int i, int j = 2] => i + j;\n}", DisplayName = "Indexer")]
    [DataRow("delegate void D(int a =\n                1);", "delegate void D(int a = 1);", DisplayName = "Delegate")]
    [DataRow("class C\n{\n    void M()\n    {\n        var f = (int x =\n                     1) => x;\n    }\n}", "class C\n{\n    void M()\n    {\n        var f = (int x = 1) => x;\n    }\n}", DisplayName = "Lambda")]
    [DataRow("class C\n{\n    void M()\n    {\n        L();\n\n        void L(int a =\n                   1)\n        {\n        }\n    }\n}", "class C\n{\n    void M()\n    {\n        L();\n\n        void L(int a = 1)\n        {\n        }\n    }\n}", DisplayName = "Local function")]
    public void OneLineDefaultWrappedBehindTheEqualsIsJoined(string input, string expected)
    {
        AssertRuleResult(input, expected);
    }

    #endregion // Tests
}