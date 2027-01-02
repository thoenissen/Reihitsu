using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Tests for the order of break points on one line: the outermost construct breaks first, the last of several side by side breaks
/// first, and a construct without a break point keeps no other one on its line (FMT-BREAK-079, FMT-BREAK-080)
/// </summary>
[TestClass]
public class WrapByWidthOuterConstructTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The maximum line length of the tests with short statements
    /// </summary>
    private const int MaximumLineLength = 40;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The parse options of a union
    /// </summary>
    private static readonly CSharpParseOptions _cSharp15 = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp15);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Verifies that an operator or a conditional expression around a list or a chain breaks before it
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-079")]
    [DataRow("var v = Get(first, second) + third1;", "var v = Get(first, second)\n                + third1;", DisplayName = "Arithmetic operator")]
    [DataRow("var v = Get(first, second) << third;", "var v = Get(first, second)\n                << third;", DisplayName = "Shift operator")]
    [DataRow("var v = flags & Get(first, second);", "var v = flags\n                & Get(first, second);", DisplayName = "Bitwise operator")]
    [DataRow("var v = ready && Get(first, second);", "var v = ready\n                && Get(first, second);", DisplayName = "Logical operator")]
    [DataRow("var v = Get(first, second) == third;", "var v = Get(first, second)\n                == third;", DisplayName = "Equality operator")]
    [DataRow("var v = Get(first, second) <= third;", "var v = Get(first, second)\n                <= third;", DisplayName = "Relational operator")]
    [DataRow("var v = Get(first, second) ?? third;", "var v = Get(first, second)\n                    ?? third;", DisplayName = "Null-coalescing operator")]
    [DataRow("var v = ab ? Get(first, second) : c;", "var v = ab\n                    ? Get(first, second)\n                    : c;", DisplayName = "Conditional expression")]
    [DataRow("var v = a.Where(b).Select(c) || dddddddd;", "var v = a.Where(b).Select(c)\n                || dddddddd;", DisplayName = "Chain inside an operator")]
    public void OperatorAroundABreakPointBreaksFirst(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an initializer or a collection expression around a list breaks before it
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-079")]
    [DataRow("int[] v = { Get(first, secon), 123 };", "int[] v = {\n                      Get(first, secon),\n                      123\n                  };", DisplayName = "Array initializer")]
    [DataRow("int[] v = [Get(first, secon), abcd];", "int[] v = [\n                      Get(first, secon),\n                      abcd\n                  ];", DisplayName = "Collection expression")]
    [DataRow("var v = new D\n                {\n                    { Get(ab, cd), value }\n                };", "var v = new D\n                {\n                    {\n                        Get(ab, cd),\n                        value\n                    }\n                };", DisplayName = "Complex element initializer")]
    public void InitializerOrCollectionExpressionAroundABreakPointBreaksFirst(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the break point inside a construct with a single element or a comparison with a literal breaks, and that one inside a
    /// tuple stays
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-079")]
    [Requirement("FMT-BREAK-094")]
    [Requirement("FMT-BREAK-090")]
    [Requirement("FMT-BREAK-100")]
    [DataRow("var v = new[] { Get(first, second) };", "var v = new[]\n                {\n                    Get(first,\n                        second)\n                };", DisplayName = "Array initializer with one element")]
    [DataRow("int[] v = [Get(first, secondary, t)];", "int[] v = [\n                      Get(first,\n                          secondary,\n                          t)\n                  ];", DisplayName = "Collection expression with one element")]
    [DataRow("var v = (from x in xs orderby x.Abcde, x.Ghijk select x).Count() > 1;", "var v = (from x in xs\n                 orderby x.Abcde,\n                         x.Ghijk\n                 select x).Count() > 1;", DisplayName = "Clause in front of a comparison with a literal")]
    [DataRow("var v = (Get(first, second), third);", "var v = (Get(first, second), third);", DisplayName = "Tuple")]
    public void BreakPointInsideAConstructThatIsNoneBreaks(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that an operator or a conditional expression breaks first when it is the last of several break points side by side on a line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-080")]
    [DataRow("Set(first, second).V = abc + defgh;", "Set(first, second).V = abc\n                               + defgh;", DisplayName = "Arithmetic operator")]
    [DataRow("Set(first, second).V = abc >> defg;", "Set(first, second).V = abc\n                               >> defg;", DisplayName = "Shift operator")]
    [DataRow("Set(first, second).V = abc | defgh;", "Set(first, second).V = abc\n                               | defgh;", DisplayName = "Bitwise operator")]
    [DataRow("Set(first, second).V = abc || defg;", "Set(first, second).V = abc\n                               || defg;", DisplayName = "Logical operator")]
    [DataRow("Set(first, second).V = abc != defg;", "Set(first, second).V = abc\n                               != defg;", DisplayName = "Equality operator")]
    [DataRow("Set(first, second).V = abc > defgh;", "Set(first, second).V = abc\n                               > defgh;", DisplayName = "Relational operator")]
    [DataRow("Set(first, second).V = ab ?? defgh;", "Set(first, second).V = ab\n                                   ?? defgh;", DisplayName = "Null-coalescing operator")]
    [DataRow("Set(first, second).V = ab ? cd : e;", "Set(first, second).V = ab\n                                   ? cd\n                                   : e;", DisplayName = "Conditional expression")]
    [DataRow("names.Where(ab).Select(c).V = ee + ff;", "names.Where(ab).Select(c).V = ee\n                                      + ff;", DisplayName = "Operator on a line within the maximum that is as long as the one in front")]
    public void OperatorBehindAnotherBreakPointBreaksFirst(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a pattern, an array initializer, or a collection expression breaks first when it is the last of several break points side
    /// by side on a line
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-080")]
    [DataRow("Set(first, second).V = x is 1 or 2;", "Set(first, second).V = x is 1\n                                 or 2;", DisplayName = "Pattern with or")]
    [DataRow("Set(first, sec).V = x is > 1 and < 9;", "Set(first, sec).V = x is > 1\n                              and < 9;", DisplayName = "Pattern with and")]
    [DataRow("Set(first, sec).V = new[] { 1, 2 };", "Set(first, sec).V = new[]\n                            {\n                                1,\n                                2\n                            };", DisplayName = "Array initializer")]
    [DataRow("Set(first, second).V = [abc, defg];", "Set(first, second).V = [\n                                   abc,\n                                   defg\n                               ];", DisplayName = "Collection expression")]
    [DataRow("Set(ab, cd).V = aaaaaa is [12, 34];", "Set(ab, cd).V = aaaaaa is [\n                                      12,\n                                      34\n                                  ];", DisplayName = "List pattern")]
    [DataRow("Set(ab, cd).V = aaaaaa is (12, 34);", "Set(ab, cd).V = aaaaaa is (\n                                      12,\n                                      34\n                                  );", DisplayName = "Positional pattern")]
    [DataRow("Set(ab, cd).V = x is { A: 1, B: 2 };", "Set(ab, cd).V = x is\n                          {\n                              A: 1,\n                              B: 2\n                          };", DisplayName = "Property pattern with two properties")]
    public void PatternOrCollectionBehindAnotherBreakPointBreaksFirst(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the break point in front breaks as well when its line is still over the maximum
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-080")]
    [DataRow("Set(first, seconds, third).V = abcd + e;", "Set(first,\n            seconds,\n            third).V = abcd\n                       + e;", DisplayName = "List in front of an operator")]
    public void BothSidesBreakWhenTheLineIsStillTooLong(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the list in front of a collection expression, an array initializer, or a pattern without a second element, which is no
    /// break point, breaks
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-080")]
    [Requirement("FMT-BREAK-094")]
    [DataRow("Set(first, secondary).Value = [];", "Set(first,\n            secondary).Value = [];", DisplayName = "Empty collection expression")]
    [DataRow("Set(first, secs).V = new int[] { };", "Set(first,\n            secs).V = new int[] { };", DisplayName = "Empty array initializer")]
    [DataRow("Set(first, secondary).V = [abcdef];", "Set(first,\n            secondary).V = [abcdef];", DisplayName = "Collection expression with one element")]
    [DataRow("Set(first, sec).V = x is { A: 123 };", "Set(first,\n            sec).V = x is { A: 123 };", DisplayName = "Property pattern with one property")]
    [DataRow("Set(first, sec).V = xxxx is [12345];", "Set(first,\n            sec).V = xxxx is [12345];", DisplayName = "List pattern with one element")]
    public void ConstructWithoutASecondElementKeepsNoOtherOnItsLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the list in front of any other construct that is no break point breaks
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-080")]
    [DataRow("Set(first, second).V = x is string;", "Set(first,\n            second).V = x is string;", DisplayName = "Type test")]
    [DataRow("Set(first, second).V = (abc, defg);", "Set(first,\n            second).V = (abc, defg);", DisplayName = "Tuple")]
    [DataRow("Set(first, second).V = abc == null;", "Set(first,\n            second).V = abc == null;", DisplayName = "Comparison with a literal")]
    [DataRow("Set(first, second).V = ab ??= cdef;", "Set(first,\n            second).V = ab ??= cdef;", DisplayName = "Null-coalescing assignment")]
    [DataRow("Set(first, second).V = $\"{a + b}\";", "Set(first,\n            second).V = $\"{a + b}\";", DisplayName = "Operator inside an interpolated string")]
    [DataRow("Set(ab, cd).V = ([A(1 + 2)] x) => x;", "Set(ab,\n            cd).V = ([A(1 + 2)] x) => x;", DisplayName = "Operator inside an attribute")]
    [DataRow("Set(first, second).V = abcdefghijk\n                               && lmn;", "Set(first,\n            second).V = abcdefghijk\n                        && lmn;", DisplayName = "Operator that is broken already")]
    public void ConstructWithoutABreakPointKeepsNoOtherOnItsLine(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that a break point inside another one, and one in front of another one, stays when the first break is enough
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-079")]
    [Requirement("FMT-BREAK-080")]
    [DataRow("Find(a, b).Value = Load(x, y + zz);", "Find(a, b).Value = Load(x,\n                                y + zz);", DisplayName = "Breaking the last list is enough")]
    [DataRow("Find(ab, cdefghi).Value = Loader(x, yz + z);", "Find(ab,\n             cdefghi).Value = Loader(x,\n                                     yz\n                                     + z);", DisplayName = "Operator on a later line that is still too long")]
    [DataRow("Find(ab, cd).Value = Load(x + y, zzz);", "Find(ab, cd).Value = Load(x + y,\n                                  zzz);", DisplayName = "Operator left on the line")]
    [DataRow("var v = a.Where(b && c).Select(d => e);", "var v = a.Where(b && c)\n                 .Select(d => e);", DisplayName = "Operator inside the chain")]
    public void BreakPointsAreCheckedOnTheLineAsItStands(string input, string expected)
    {
        AssertRuleResult(InMethod(input), InMethod(expected), maximumLineLength: MaximumLineLength);
    }

    /// <summary>
    /// Verifies that the base list of a union, which stands behind its case types on one line, breaks first, and the case types only when
    /// their line is still over the maximum
    /// </summary>
    /// <param name="input">The source text</param>
    /// <param name="expected">The expected text</param>
    [TestMethod]
    [Requirement("FMT-BREAK-080")]
    [Requirement("FMT-BREAK-087")]
    [Requirement("FMT-BREAK-096")]
    [DataRow("union Payment(int, string, lng) : IA, IB;", "union Payment(int, string, lng) : IA,\n                                  IB;", DisplayName = "Two base types")]
    [DataRow("union Payment(int, string, longers) : IA, IB;", "union Payment(int,\n              string,\n              longers) : IA,\n                         IB;", DisplayName = "Two base types and case types that are still too long")]
    [DataRow("union Payment(int, string, longers) : IA;", "union Payment(int,\n              string,\n              longers) : IA;", DisplayName = "One base type")]
    public void BaseListOfAUnionBreaksBeforeItsCaseTypes(string input, string expected)
    {
        AssertRuleResult(AtTopLevel(input), AtTopLevel(expected), _cSharp15, maximumLineLength: MaximumLineLength);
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
    /// Puts a declaration behind another one
    /// </summary>
    /// <param name="declaration">The declaration, its later lines indented as in the document</param>
    /// <returns>The document</returns>
    private static string AtTopLevel(string declaration)
    {
        return $"interface IFirst;\n\n{declaration}";
    }

    #endregion // Methods
}