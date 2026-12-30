using System.Threading;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Pipeline.LineBreaks.Rewriter;
using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Unit.LineBreaks;

/// <summary>
/// Tests, by running <see cref="ListElementInteriorJoinRewriter"/> alone on the parsed input, that the join of wraps inside a
/// list element (FMT-BREAK-015) leaves every gap another requirement owns to that owner: the gap behind a parameter's default
/// <c>=</c> (FMT-BREAK-016) and the gaps FMT-BREAK-041 joins. Inside the whole pipeline an earlier rewriter joins these gaps
/// first, so only the rewriter run alone shows whether it decides them too
/// </summary>
[TestClass]
public class ListElementInteriorJoinOwnershipTests : FormatterTestsBase
{
    #region Tests

    /// <summary>
    /// Verifies that the list-element join leaves the gap behind a parameter's default <c>=</c> as written, whatever value
    /// stands behind the <c>=</c>
    /// </summary>
    /// <param name="input">The input source text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-016")]
    [DataRow("class C\n{\n    void M(int a =\n               1)\n    {\n    }\n}\n", DisplayName = "One-line literal")]
    [DataRow("class C\n{\n    void M(int a =\n               -1)\n    {\n    }\n}\n", DisplayName = "Negative literal")]
    [DataRow("class C\n{\n    void M(string s =\n               nameof(C))\n    {\n    }\n}\n", DisplayName = "nameof expression")]
    [DataRow("class C\n{\n    int this[int i, int j =\n                        2] => i + j;\n}\n", DisplayName = "Indexer parameter")]
    [DataRow("class C\n{\n    void M()\n    {\n        var f = (int x =\n                     1) => x;\n    }\n}\n", DisplayName = "Lambda parameter")]
    [DataRow("class C(int a =\n            1)\n{\n}\n", DisplayName = "Primary constructor parameter")]
    [DataRow("class C\n{\n    void M(string s =\n               \"\"\"\n               a\n               \"\"\")\n    {\n    }\n}\n", DisplayName = "Multi-line raw string literal")]
    [DataRow("class C\n{\n    void M(string s =\n               @\"a\nb\")\n    {\n    }\n}\n", DisplayName = "Multi-line verbatim string literal")]
    public void ListElementJoinLeavesTheGapBehindAParameterDefaultsEqualsToItsOwner(string input)
    {
        AssertListElementJoinAloneLeavesInputUnchanged(input);
    }

    /// <summary>
    /// Verifies that the list-element join leaves the gaps of a lambda FMT-BREAK-041 joins inside a list element to that
    /// requirement: behind a lambda's or an anonymous method's modifier, and in front of and behind a lambda's <c>=&gt;</c>
    /// </summary>
    /// <param name="statement">The statement inside the method body, without indentation</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-041")]
    [DataRow("N(static\n  (int x) => x);", DisplayName = "Behind a lambda's static modifier")]
    [DataRow("N(async\n  x => x);", DisplayName = "Behind a lambda's async modifier")]
    [DataRow("N(static\n  delegate (int x) { return x; });", DisplayName = "Behind an anonymous method's static modifier")]
    [DataRow("N(x\n  => x + 1);", DisplayName = "In front of a lambda's arrow")]
    [DataRow("N((int x)\n  => x);", DisplayName = "In front of a parenthesized lambda's arrow")]
    [DataRow("N(x =>\n  x + 1);", DisplayName = "Behind a lambda's arrow")]
    public void ListElementJoinLeavesTheGapsOfALambdaToTheContinuationJoin(string statement)
    {
        AssertListElementJoinAloneLeavesInputUnchanged(CreateStatementFixture(statement));
    }

    /// <summary>
    /// Verifies that the list-element join leaves the other gaps FMT-BREAK-041 joins inside a list element to that
    /// requirement: behind <c>await</c>, <c>new</c>, and a <c>throw</c> expression's <c>throw</c>, behind a cast, and in
    /// front of <c>with</c>
    /// </summary>
    /// <param name="statement">The statement inside the method body, without indentation</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [Requirement("FMT-BREAK-041")]
    [DataRow("N(await\n  t);", DisplayName = "Behind await")]
    [DataRow("N(new\n  R(1));", DisplayName = "Behind new of an object creation")]
    [DataRow("N(new\n  int[] { 1 });", DisplayName = "Behind new of an array creation")]
    [DataRow("N(o ?? throw\n  new Exception());", DisplayName = "Behind throw of a throw expression")]
    [DataRow("N((int)\n  1L);", DisplayName = "Behind a cast")]
    [DataRow("N(r\n  with { A = 1 });", DisplayName = "In front of with")]
    public void ListElementJoinLeavesTheGapsNextToAnOperandToTheContinuationJoin(string statement)
    {
        AssertListElementJoinAloneLeavesInputUnchanged(CreateStatementFixture(statement));
    }

    /// <summary>
    /// Verifies the other side of the exclusions: the list-element join still joins the wraps inside a list element that no
    /// other requirement owns — behind an argument's <c>out</c>, behind a parameter's modifier, behind a named argument's
    /// <c>:</c> in front of a parenthesized lambda without a return type, and in front of a parameter's default <c>=</c>
    /// </summary>
    /// <param name="statement">The statement inside the method body, without indentation</param>
    /// <param name="lineStart">The start of the line that must hold the whole element after the join</param>
    /// <param name="lineEnd">The end of that line</param>
    [TestMethod]
    [Requirement("FMT-BREAK-015")]
    [DataRow("N(out\n  var v);", "N(out", "var v);", DisplayName = "Behind an argument's out")]
    [DataRow("N(f:\n  (x) => x);", "N(f:", "(x) => x);", DisplayName = "Behind a named argument's colon, in front of a lambda's parenthesis")]
    [DataRow("void L(ref\n       int a)\n{\n}", "void L(ref", "int a)", DisplayName = "Behind a parameter's modifier")]
    [DataRow("void L(int a\n       = 1)\n{\n}", "void L(int a", "= 1)", DisplayName = "In front of a parameter's default equals")]
    public void ListElementJoinJoinsTheWrapsNoOtherRequirementOwns(string statement, string lineStart, string lineEnd)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var output = RunListElementJoinAlone(CreateStatementFixture(statement), endOfLine);
            var line = output.Split(endOfLine).SingleOrDefault(candidate => candidate.TrimStart().StartsWith(lineStart, StringComparison.Ordinal));
            var description = $"Under {DescribeLineEnding(endOfLine)} line endings:{Environment.NewLine}{output}";

            Assert.IsNotNull(line, description);
            Assert.EndsWith(lineEnd, line, description);
        }
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Places the statement into a method body that declares every name the statements use
    /// </summary>
    /// <param name="statement">The statement, without indentation, lines separated by <c>\n</c></param>
    /// <returns>The fixture's text, with <c>\n</c> line endings</returns>
    private static string CreateStatementFixture(string statement)
    {
        var indented = string.Join("\n", statement.Split('\n').Select(line => $"        {line}"));

        return $"using System;\nusing System.Threading.Tasks;\n\nrecord R(int A);\n\nclass C\n{{\n    async Task M(object o, R r, Task<int> t, Func<int, int> f)\n    {{\n{indented}\n    }}\n\n    void N(object o)\n    {{\n    }}\n}}\n";
    }

    /// <summary>
    /// Runs <see cref="ListElementInteriorJoinRewriter"/> alone on the parsed input
    /// </summary>
    /// <param name="input">The input source text, with <c>\n</c> line endings</param>
    /// <param name="endOfLine">The end-of-line sequence of the input and of the formatting context</param>
    /// <returns>The rewriter's output text</returns>
    private static string RunListElementJoinAlone(string input, string endOfLine)
    {
        var (root, context) = SecondPassInput.Create(NormalizeLineEndings(input, endOfLine), endOfLine, null);

        return new ListElementInteriorJoinRewriter(context, CancellationToken.None).Visit(root).ToFullString();
    }

    /// <summary>
    /// Asserts, under every line ending, that <see cref="ListElementInteriorJoinRewriter"/> run alone leaves the input unchanged
    /// </summary>
    /// <param name="input">The input source text, with <c>\n</c> line endings</param>
    private static void AssertListElementJoinAloneLeavesInputUnchanged(string input)
    {
        foreach (var endOfLine in _lineEndings)
        {
            var expected = NormalizeLineEndings(input, endOfLine);

            Assert.AreEqual(expected, RunListElementJoinAlone(input, endOfLine), $"Under {DescribeLineEnding(endOfLine)} line endings");
        }
    }

    #endregion // Methods
}