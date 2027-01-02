using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH6026KeywordsMustBePrecededBySpaceAnalyzer"/>
/// </summary>
[TestClass]
public class RH6026KeywordsMustBePrecededBySpaceFormatterTests : FormatterTestsBase<RH6026KeywordsMustBePrecededBySpaceAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter writes one space in front of every keyword the rule reports, so that its output raises no
    /// diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6026-001")]
    [Requirement("FMT-SPACE-020")]
    [Requirement("FMT-SPACE-025")]
    [Requirement("FMT-SPACE-039")]
    public async Task VerifyFormatterFixesViolation()
    {
        const string testData = """
                                using System;

                                record P(int X)
                                {
                                    P Q()
                                    {
                                        return this;
                                    }

                                    int M(int[] arr, int i, bool b, Range r)
                                    {
                                        var p = Q(){|RH6026:with|}
                                                    {
                                                        X = 2
                                                    };
                                        var u = r.End..{|RH6026:switch|}
                                                {
                                                    _ => 1
                                                };

                                        switch (i)
                                        {
                                            case 1  {|RH6026:when|} b:
                                                return 1;
                                        }

                                        try
                                        {
                                        }
                                        catch (Exception){|RH6026:when|} (b)
                                        {
                                        }

                                        return arr[0]{|RH6026:switch|}
                                               {
                                                   (1){|RH6026:when|} b => p.X,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 record P(int X)
                                 {
                                     P Q()
                                     {
                                         return this;
                                     }

                                     int M(int[] arr, int i, bool b, Range r)
                                     {
                                         var p = Q() with
                                                     {
                                                         X = 2
                                                     };
                                         var u = r.End.. switch
                                                 {
                                                     _ => 1
                                                 };

                                         switch (i)
                                         {
                                             case 1 when b:
                                                 return 1;
                                         }

                                         try
                                         {
                                         }
                                         catch (Exception) when (b)
                                         {
                                         }

                                         return arr[0] switch
                                                {
                                                    (1) when b => p.X,
                                                    _ => 0
                                                };
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    #endregion // Tests
}