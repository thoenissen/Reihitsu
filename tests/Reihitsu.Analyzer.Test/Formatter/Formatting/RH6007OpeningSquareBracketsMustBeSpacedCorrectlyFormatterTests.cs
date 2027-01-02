using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH6007OpeningSquareBracketsMustBeSpacedCorrectlyFormatterTests : FormatterTestsBase<RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter fixes the targeted violation and clears the analyzer diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    void Method()
                                    {
                                        int[] values = [0];
                                        _ = values[{|#0: |}0];
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         int[] values = [0];
                                         _ = values[0];
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData,
                              fixedData,
                              Diagnostics(RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter deletes the whitespace in front of every bracket the rule reports, and keeps the space in
    /// front of the brackets it does not report, so that its output raises no diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6007-004")]
    [Requirement("RH6007-005")]
    [Requirement("FMT-SPACE-034")]
    [Requirement("FMT-SPACE-043")]
    public async Task VerifyFormatterFixesWhitespaceInFrontOfBrackets()
    {
        const string testData = """
                                using System;

                                unsafe struct F
                                {
                                    public fixed int _b{|RH6007: |}[4];
                                    public delegate* unmanaged{|RH6007: |}[Cdecl]<int, void> _f;
                                }

                                class C
                                {
                                    int this{|RH6007: |}[int i] => i;

                                    int M(int{|RH6007: |}[] arr, int[]{|RH6007: |}[] j, (int, int){|RH6007: |}[] t)
                                    {
                                        var d = new int{|RH6007: |}[3];
                                        Span<int> s = stackalloc int{|RH6007: |}[3];
                                        Span<int> g = stackalloc [] { 1 };
                                        int[] c = [1, 2];
                                        var e = j[0]{|RH6007:  |}[1];

                                        return arr{|RH6007: |}[0] + this{|RH6007: |}[1];
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 unsafe struct F
                                 {
                                     public fixed int _b[4];
                                     public delegate* unmanaged[Cdecl]<int, void> _f;
                                 }

                                 class C
                                 {
                                     int this[int i] => i;

                                     int M(int[] arr, int[][] j, (int, int)[] t)
                                     {
                                         var d = new int[3];
                                         Span<int> s = stackalloc int[3];
                                         Span<int> g = stackalloc [] { 1 };
                                         int[] c = [1, 2];
                                         var e = j[0][1];

                                         return arr[0] + this[1];
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    #endregion // Tests
}