using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.Spacing;

/// <summary>
/// Full-pipeline and node-level tests for the token pairs whose gap the spacing phase decides since the change that gave them a
/// rule: a line aligned to a token that moves one column follows it, whether the space is removed or inserted, and a node-level
/// entry point writes the same spacing as whole-document formatting
/// </summary>
[TestClass]
public class TokenPairSpacingAlignmentTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies the change example of the aligned lines: a wrapped operand aligned under an element access's index moves left with
    /// the removed space, a wrapped condition aligned under a <c>when</c> guard's parenthesis moves right with the inserted space,
    /// and an argument aligned under the first argument moves left with the removed space
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-034")]
    [Requirement("FMT-SPACE-041")]
    public void ChangeExampleLinesAlignedToAMovedTokenFollowIt()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 bool M(int[] arr, int i, bool b)
                                 {
                                     var y = arr [i +
                                                  1];

                                     switch (i)
                                     {
                                         case 1 when(b &&
                                                     b):
                                             return y > 0;
                                     }

                                     return F (i,
                                               b);
                                 }

                                 static bool F(int i, bool b)
                                 {
                                     return b;
                                 }
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    bool M(int[] arr, int i, bool b)
                                    {
                                        var y = arr[i
                                                    + 1];

                                        switch (i)
                                        {
                                            case 1 when (b
                                                         && b):
                                                return y > 0;
                                        }

                                        return F(i,
                                                 b);
                                    }

                                    static bool F(int i, bool b)
                                    {
                                        return b;
                                    }
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the aligned lines the change example does not show: the next link of a chain aligned under a link behind a moved
    /// argument list, and the content and closing quotes of a multi-line raw string whose opening quotes stand on a line aligned
    /// to a moved argument
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-034")]
    public void ChainLinkAndRawStringAlignedToAMovedTokenFollowIt()
    {
        // Arrange
        const string input = """"
                             class C
                             {
                                 string M(string s, int a)
                                 {
                                     var t = F (s).Trim()
                                                  .ToUpper();

                                     return G (s,
                                               """
                                               x
                                               """);
                                 }

                                 static string F(string s)
                                 {
                                     return s;
                                 }

                                 static string G(string s, string r)
                                 {
                                     return s + r;
                                 }
                             }
                             """";
        const string expected = """"
                                class C
                                {
                                    string M(string s, int a)
                                    {
                                        var t = F(s).Trim()
                                                    .ToUpper();

                                        return G(s,
                                                 """
                                                 x
                                                 """);
                                    }

                                    static string F(string s)
                                    {
                                        return s;
                                    }

                                    static string G(string s, string r)
                                    {
                                        return s + r;
                                    }
                                }
                                """";

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that <see cref="ReihitsuFormatter.FormatNode"/> on a detached method writes the new spacing of every pair it holds,
    /// as whole-document formatting does
    /// </summary>
    [TestMethod]
    [Requirement("FMT-SPACE-034")]
    [Requirement("FMT-SPACE-035")]
    [Requirement("FMT-SPACE-037")]
    [Requirement("FMT-SPACE-039")]
    [Requirement("FMT-SPACE-040")]
    [Requirement("FMT-SPACE-041")]
    public void FormatNodeOnADetachedMethodWritesTheSpacing()
    {
        const string source = "class C\n{\n    int M(int[] a, object o, string s)\n    {\n        var t = typeof (C);\n        var b = o is string{Length:1} ? a [0] : s[1 .. 2].Length;\n\n        return N (b)switch { 1 when(b > 0) => new[] {1}[0], _ => 0 };\n    }\n\n    static int N(int x)\n    {\n        return x;\n    }\n}";
        const string expected = "int M(int[] a, object o, string s)\n    {\n        var t = typeof(C);\n        var b = o is string { Length: 1 } ? a[0] : s[1..2].Length;\n\n        return N(b) switch\n               {\n                   1 when (b > 0) => new[] { 1 }[0],\n                   _ => 0\n               };\n    }";

        foreach (var endOfLine in _lineEndings)
        {
            var tree = CSharpSyntaxTree.ParseText(NormalizeLineEndings(source, endOfLine), cancellationToken: TestContext.CancellationToken);
            var method = tree.GetRoot(TestContext.CancellationToken).DescendantNodes().OfType<MethodDeclarationSyntax>().First();

            var result = ReihitsuFormatter.FormatNode(method, cancellationToken: TestContext.CancellationToken).Output.ToString();

            Assert.AreEqual(NormalizeLineEndings(expected, endOfLine), result, $"Under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    #endregion // Tests
}