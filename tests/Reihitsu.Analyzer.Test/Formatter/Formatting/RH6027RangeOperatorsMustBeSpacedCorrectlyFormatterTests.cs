using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH6027RangeOperatorsMustBeSpacedCorrectlyFormatterTests : FormatterTestsBase<RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter deletes the whitespace between a range operator and its bounds and keeps the space behind the
    /// <c>..</c> of a spread element and a slice pattern, so that its output raises no diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6027-001")]
    [Requirement("RH6027-002")]
    [Requirement("FMT-SPACE-040")]
    public async Task VerifyFormatterFixesViolation()
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(string s, int from, int to, List<int> items, int[] arr)
                                    {
                                        var a = s[from {|RH6027:..|} to];
                                        var b = s[1 {|RH6027:..|}];
                                        var c = s[{|RH6027:..|} ^1];
                                        Range d = ..5;
                                        var e = $"{s[1 {|RH6027:..|} to]}";
                                        List<int> f = [.. items];
                                        var g = arr is [1, .. var rest];
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     void M(string s, int from, int to, List<int> items, int[] arr)
                                     {
                                         var a = s[from..to];
                                         var b = s[1..];
                                         var c = s[..^1];
                                         Range d = ..5;
                                         var e = $"{s[1..to]}";
                                         List<int> f = [.. items];
                                         var g = arr is [1, .. var rest];
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    #endregion // Tests
}