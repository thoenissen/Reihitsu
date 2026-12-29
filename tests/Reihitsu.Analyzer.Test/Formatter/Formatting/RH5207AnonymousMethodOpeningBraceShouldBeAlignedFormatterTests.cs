using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer"/>
/// </summary>
[TestClass]
public class RH5207AnonymousMethodOpeningBraceShouldBeAlignedFormatterTests : FormatterTestsBase<RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter gives the spec example of the fix the layout the fix gives it, which the analyzer does not report
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("FMT-INDENT-031")]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             using System;
                             using System.Threading.Tasks;

                             class C
                             {
                                 void M()
                                 {
                                     Func<int> a = delegate
                                     {|RH5207:{|}
                                         return 1;
                                     };
                                     Func<int> b = static delegate {|RH5207:{|}
                                         return 1;
                                     };
                                     Func<Task<int>> c = async delegate
                                                               {|RH5207:{|}
                                                                   return await Task.FromResult(1);
                                                               };
                                     Func<int, int, int> d = delegate(int x,
                                                                      int y) {|RH5207:{|}
                                         return x + y;
                                     };
                                 }
                             }
                             """;
        const string fixedData = """
                                 using System;
                                 using System.Threading.Tasks;

                                 class C
                                 {
                                     void M()
                                     {
                                         Func<int> a = delegate
                                                       {
                                                           return 1;
                                                       };
                                         Func<int> b = static delegate
                                                              {
                                                                  return 1;
                                                              };
                                         Func<Task<int>> c = async delegate
                                                             {
                                                                 return await Task.FromResult(1);
                                                             };
                                         Func<int, int, int> d = delegate(int x,
                                                                          int y)
                                                                 {
                                                                     return x + y;
                                                                 };
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the layout the formatter gives a field value, a list element, a hole of a raw string, an argument, and a nested anonymous method is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("FMT-INDENT-031")]
    public async Task FormattedAnonymousMethodsAreNotReported()
    {
        const string source = """"
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  private readonly Func<int> _f = delegate
                                                                  {
                                                                      return 1;
                                                                  };

                                  int F(Func<int> f, int k = 0)
                                  {
                                      List<Func<int>> list = [
                                                                 delegate
                                                                 {
                                                                     return 1;
                                                                 },
                                                                 null
                                                             ];
                                      var s = $"""
                                               A {F(static delegate
                                                           {
                                                               return 1;
                                                           })}
                                               """;

                                      return F(delegate
                                               {
                                                   return F(delegate
                                                            {
                                                                return 2;
                                                            });
                                               },
                                               list.Count + s.Length);
                                  }
                              }
                              """";

        await VerifyFormatter(source);
    }

    /// <summary>
    /// Verifies that the layout the formatter gives a block behind a comment on the line of <c>delegate</c> or behind a directive is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5207-001")]
    [Requirement("SHARED-DIAG-010")]
    public async Task FormattedAnonymousMethodsBehindCommentsAndDirectivesAreNotReported()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  void M()
                                  {
                                      Func<int> a = delegate // c
                                                    {
                                                        return 1;
                                                    };
                                      Func<int> b = delegate
                              #pragma warning disable CS0168
                                                    {
                                                        return 1;
                                                    };
                                      Func<int> c = delegate
                              #if X
                                      {
                              #else
                                                    {
                              #endif
                                                        return 1;
                                                    };
                                  }
                              }
                              """;

        await VerifyFormatter(source);
    }

    #endregion // Tests
}