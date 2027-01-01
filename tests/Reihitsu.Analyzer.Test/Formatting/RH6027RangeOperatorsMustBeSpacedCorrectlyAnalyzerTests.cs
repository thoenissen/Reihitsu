using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzer"/> and <see cref="RH6027RangeOperatorsMustBeSpacedCorrectlyCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzerTests : BatchCodeFixTestsBase<RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzer, RH6027RangeOperatorsMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Verifies that whitespace on either side of the operator, and on both, is reported once and deleted
    /// </summary>
    /// <param name="code">The code, with <c>@</c> for the operator and the gaps next to it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyWhitespaceOnEitherSideIsReportedAndDeleted(string code)
    {
        var fixedSource = code.Replace("@", "..");

        await Verify(code.Replace("@", " {|RH6027:..|} "), fixedSource);
        await Verify(code.Replace("@", "  {|RH6027:..|}"), fixedSource);
        await Verify(code.Replace("@", "{|RH6027:..|}  "), fixedSource);
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the example of the requirement: a range operator with whitespace between it and a bound on its line is reported
    /// once, and a side with a comment does not count
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6027-001")]
    [Requirement("RH6027-003")]
    [Requirement("SHARED-SPACING-001")]
    public async Task SpecExampleWhitespaceBetweenTheOperatorAndABoundIsReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(string s, int from, int to, int[] arr)
                                    {
                                        var a = s[from {|RH6027:..|} to];
                                        var b = s[1 {|RH6027:..|}];
                                        var c = s[{|RH6027:..|} ^1];
                                        var d = arr[from→{|RH6027:..|}to];
                                        var e = arr[from{|RH6027:..|}  to];
                                        var f = from {|RH6027:..|} /* c */ to;
                                        var g = $"{s[1 {|RH6027:..|} to]}";
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies the example of the requirement: a tight operator, a side with a line break, a side without a bound, and the
    /// <c>..</c> of a spread element and a slice pattern are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6027-002")]
    public async Task SpecExampleOtherGapsAreNotReported()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(string s, List<int> items, int[] arr, bool b, Range r)
                                    {
                                        var a = s[1..2];
                                        var c = s[1
                                            ..2];
                                        Range d = ..5;
                                        var e = b ? 1.. : ..2;
                                        var f = r.End.. switch { _ => 1 };
                                        List<int> g = [..items];
                                        List<int> h = [.. items];
                                        var i = arr is [1, ..var rest];
                                        var j = arr is [1, .. var tail];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the example of the requirement: of a range with one bound, only the side of that bound is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6027-002")]
    public async Task SpecExampleASideWithoutABoundIsNotReported()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int N(Range r)
                                    {
                                        return 1;
                                    }

                                    void M(int[] a, bool b)
                                    {
                                        var c = a[ ..2];
                                        var d = a[1.. ];
                                        var e = N( ..2);
                                        var f = N(1.. );
                                        var g = (1.. , 2);
                                        var h = b ? 1.. : ..2;
                                        var i = a[ {|RH6027:..|} 2];
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the example of the requirement: a side on which the operator would touch another dot is not reported, while its
    /// other side is. A range or a <c>double</c> is no index, so the source does not compile
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6027-002")]
    public async Task SpecExampleASideNextToADotIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(int[] a)
                                    {
                                        var q = a[1 {|RH6027:..|} ..2];
                                        var t = a[1.. .5];
                                    }
                                }
                                """;

        await Verify(testData, static test => test.CompilerDiagnostics = CompilerDiagnostics.None);
    }

    /// <summary>
    /// Verifies that the fix of an operator with a dot next to one side deletes the whitespace on the other side only
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6027-002")]
    [Requirement("RH6027-004")]
    public async Task FixKeepsTheSpaceNextToADot()
    {
        Assert.AreEqual("class C { object M(int[] a) => a[1.. ..2]; }", await ApplyCodeFixAsync("class C { object M(int[] a) => a[1 .. ..2]; }"));
        Assert.AreEqual("class C { object M(int[] a) => a[1.. .5]; }", await ApplyCodeFixAsync("class C { object M(int[] a) => a[1 .. .5]; }"));
    }

    /// <summary>
    /// Verifies that whitespace on either side of the operator, and on both, is reported once and deleted, whatever token starts
    /// or ends the bound
    /// </summary>
    /// <param name="code">The code, with <c>@</c> for the operator and the gaps next to it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { string M(string s, int n) => s[n@n]; }", DisplayName = "Identifiers")]
    [DataRow("class C { string M(string s) => s[1@2]; }", DisplayName = "Numeric literals")]
    [DataRow("class C { string M(string s) => s[^2@^1]; }", DisplayName = "Index operators")]
    [DataRow("class C { string M(string s, int n) => s[(n)@(n)]; }", DisplayName = "Parentheses")]
    [DataRow("class C { string M(string s, int[] n) => s[n[0]@n[1]]; }", DisplayName = "Bracket in front")]
    [DataRow("class C { string M(string s, int n) => s[-n@-n]; }", DisplayName = "Prefix operators")]
    [DataRow("class C { string M(string s, int n) => s[n++@n]; }", DisplayName = "Postfix operator in front")]
    [Requirement("RH6027-001")]
    [Requirement("RH6027-003")]
    [Requirement("RH6027-004")]
    public async Task WhitespaceNextToEveryKindOfBoundIsReportedAndDeleted(string code)
    {
        await VerifyWhitespaceOnEitherSideIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies that whitespace on either side of the operator, and on both, is reported once and deleted, wherever the range
    /// stands
    /// </summary>
    /// <param name="code">The code, with <c>@</c> for the operator and the gaps next to it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { object M() => 1@2; }", DisplayName = "Expression body")]
    [DataRow("class C { object M() { return 1@2; } }", DisplayName = "Return value")]
    [DataRow("class C { System.Range[] F = [1@2]; }", DisplayName = "Collection-expression element")]
    [DataRow("class C { System.Range M(System.Range r) => M(1@2); }", DisplayName = "Argument")]
    [DataRow("class C { string M(string s) => $\"{s[1@2]}\"; }", DisplayName = "Interpolation")]
    [DataRow("class C { int M() => (1@2) switch { _ => 1 }; }", DisplayName = "Operand of a switch expression")]
    [Requirement("RH6027-001")]
    [Requirement("RH6027-003")]
    [Requirement("RH6027-004")]
    public async Task WhitespaceInARangeIsReportedAndDeletedWhereverTheRangeStands(string code)
    {
        await VerifyWhitespaceOnEitherSideIsReportedAndDeleted(code);
    }

    /// <summary>
    /// Verifies that a range without a left or a right bound is reported for the side of its bound only, and that the fix leaves
    /// the other side as it is
    /// </summary>
    /// <param name="code">The code, with <c>@</c> for the operator</param>
    /// <param name="fixedCode">The code with the whitespace next to the bound deleted</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { string M(string s) => s[ @ 2]; }", "class C { string M(string s) => s[ ..2]; }", DisplayName = "No left bound behind a bracket")]
    [DataRow("class C { System.Range M(System.Range r) => M( @ 2); }", "class C { System.Range M(System.Range r) => M( ..2); }", DisplayName = "No left bound behind a parenthesis")]
    [DataRow("class C { System.Range F = @ 2; }", "class C { System.Range F = ..2; }", DisplayName = "No left bound behind an assignment")]
    [DataRow("class C { string M(string s) => s[1 @ ]; }", "class C { string M(string s) => s[1.. ]; }", DisplayName = "No right bound in front of a bracket")]
    [DataRow("class C { object M() => (1 @ , 2); }", "class C { object M() => (1.. , 2); }", DisplayName = "No right bound in front of a comma")]
    [DataRow("class C { int M() => 1 @ switch { _ => 1 }; }", "class C { int M() => 1.. switch { _ => 1 }; }", DisplayName = "No right bound in front of a switch")]
    [Requirement("RH6027-001")]
    [Requirement("RH6027-002")]
    [Requirement("RH6027-004")]
    public async Task OnlyTheSideOfTheBoundIsReportedAndFixed(string code, string fixedCode)
    {
        await Verify(code.Replace("@", "{|RH6027:..|}"), fixedCode);
    }

    /// <summary>
    /// Verifies that whitespace next to a range operator on a side without a bound is not reported, and neither is whitespace
    /// next to the <c>..</c> of a spread element or a slice pattern
    /// </summary>
    /// <param name="code">The code, without a reported operator</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("class C { string M(string s) => s[ .. ]; }", DisplayName = "No bounds")]
    [DataRow("class C { string M(string s) => s[ ..2]; }", DisplayName = "No left bound")]
    [DataRow("class C { string M(string s) => s[1.. ]; }", DisplayName = "No right bound")]
    [DataRow("class C { object M(int[] a) { int[] b = [1, .. a, ..a, ..  a]; return b; } }", DisplayName = "Spread element")]
    [DataRow("class C { bool M(int[] a) => a is [1, .. var b]; }", DisplayName = "Slice pattern")]
    [DataRow("class C { bool M(int[] a) => a is [ .. ]; }", DisplayName = "Slice pattern without a pattern")]
    [Requirement("RH6027-002")]
    public async Task SpacesNextToAnotherTokenThanABoundAreNotReported(string code)
    {
        await Verify(code);
    }

    /// <summary>
    /// Verifies that a side on which a line break stands between the operator and its bound is not reported, whatever whitespace,
    /// directive, or comment stands there
    /// </summary>
    /// <param name="gap">The gap between the operator and the bound</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n            ", DisplayName = "Line break")]
    [DataRow("  \n            ", DisplayName = "Spaces and a line break")]
    [DataRow("\n#pragma warning disable CS0168\n            ", DisplayName = "Directive")]
    [DataRow("  \n#if FEATURE\n#endif\n            ", DisplayName = "Conditional directives")]
    [DataRow(" // c\n            ", DisplayName = "Comment that ends the line")]
    [Requirement("RH6027-002")]
    public async Task SideWithALineBreakIsNotReported(string gap)
    {
        var testData = $$"""
                         class C
                         {
                             void M(string s)
                             {
                                 _ = s[1{{gap}}..2];
                                 _ = s[1..{{gap}}2];
                             }
                         }
                         """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the example of the requirement: one Fix All application deletes the whitespace on every reported side, and leaves
    /// a wrapped side and a side with a comment unchanged
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6027-004")]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-GAP-001")]
    [Requirement("SHARED-SPACING-002")]
    public async Task SpecExampleTheFixDeletesTheWhitespaceOnEachReportedSide(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  void M(string s, int from, int to)
                                  {
                                      var a = s[from {|RH6027:..|} to];
                                      var b = s[1 {|RH6027:..|}];
                                      var c = s[{|RH6027:..|} ^1];
                                      var d = s[from {|RH6027:..|}
                                          // end
                                          to];
                                      var e = $"""
                                          {s[from /* c */ {|RH6027:..|} to]}
                                          """;
                                  }
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       void M(string s, int from, int to)
                                       {
                                           var a = s[from..to];
                                           var b = s[1..];
                                           var c = s[..^1];
                                           var d = s[from..
                                               // end
                                               to];
                                           var e = $"""
                                               {s[from /* c */ ..to]}
                                               """;
                                       }
                                   }
                                   """";

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All application corrects several identical operators on one line, one of them inside the bound of
    /// another
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6027-004")]
    [Requirement("SHARED-FIX-002")]
    public async Task FixAllCorrectsSeveralOperatorsOnOneLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  string M(string s, int n) => s[1 {|RH6027:..|} n][1 {|RH6027:..|} n][s[1 {|RH6027:..|} 2].Length {|RH6027:..|} n];
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       string M(string s, int n) => s[1..n][1..n][s[1..2].Length..n];
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a directive on a wrapped side stays where it is when the fix deletes the whitespace on the other side
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6027-004")]
    [Requirement("SHARED-GAP-001")]
    public async Task DirectiveOnAWrappedSideKeepsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(string s, int n)
                                  {
                                      _ = s[1 {|RH6027:..|}
                              #if FEATURE
                                          n];
                              #else
                                          2];
                              #endif
                                      _ = s[1
                              #pragma warning disable CS0168
                                          {|RH6027:..|} 2];
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(string s, int n)
                                       {
                                           _ = s[1..
                                   #if FEATURE
                                               n];
                                   #else
                                               2];
                                   #endif
                                           _ = s[1
                                   #pragma warning disable CS0168
                                               ..2];
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that a comment on the line of the operator outside an interpolated string that spans lines leaves the operator
    /// reported and withholds the fix, on either side of the operator and behind the statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6027-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentOnTheLineOfTheOperatorWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(string s)
                                  {
                                      _ = s[1 /* c */ {|RH6027:..|} 2];
                                      _ = s[1 {|RH6027:..|} /* c */ 2];
                                      _ = s[1 {|RH6027:..|} 2]; // c
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a tab next to the operator is reported and withholds the fix, and that the fix deletes the whole gap once
    /// the tab is replaced
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6027-001")]
    [Requirement("RH6027-004")]
    [Requirement("SHARED-FIX-015")]
    public async Task ATabWithholdsTheFixUntilItIsReplaced(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  string M(string s) => s[1→{|RH6027:..|} →2];
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       string M(string s) => s[1..2];
                                   }
                                   """;

        await VerifyNoCodeFixIsOffered(ExpandWhitespaceMarkers(ConvertEndOfLine(source, endOfLine)));
        await VerifyCodeFixWithEndOfLine(source.Replace("→", "    "), fixedSource, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method(string s)
                                    {
                                        _ = s[1 {|#0:..|} 2];
                                        _ = s[1 {|#1:..|}][{|#2:..|} ^1];
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method(string s)
                                     {
                                         _ = s[1..2];
                                         _ = s[1..][..^1];
                                     }
                                 }
                                 """;

        // The operators stand on adjacent lines and next to each other on one line, spaced on both sides, in front, and behind;
        // each fix deletes the gaps of its own operator only, so the batch fixer converges in one pass
        return new FixAllScenario(testData, fixedData, Diagnostics(RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}