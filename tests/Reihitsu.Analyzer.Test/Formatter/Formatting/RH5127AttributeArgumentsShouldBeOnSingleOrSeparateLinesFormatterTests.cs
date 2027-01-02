using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Formatting;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer"/>
/// </summary>
[TestClass]
public class RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesFormatterTests : FormatterTestsBase<RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter clears the diagnostic for an attribute on a type, a method, a parameter, and a
    /// lambda, and for one in the header of a <c>for</c> statement, a tuple, and an interpolation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    [Requirement("FMT-BREAK-012")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterSeparatesTheArguments()
    {
        const string input = """
                             using System;

                             [A{|RH5127:(1, 2,
                                3)|}]
                             class C
                             {
                                 [A{|RH5127:(1, 2,
                                    3)|}]
                                 void M([A{|RH5127:(1, 2,
                                           3)|}] int a)
                                 {
                                     for (Func<int, int> f = ([A{|RH5127:(1, 2,
                                                                 3)|}] int x) => x; f == null; )
                                     {
                                     }

                                     var t = (1, (Func<int, int>)(([A{|RH5127:(1, 2,
                                                                      3)|}] int x) => x));
                                     var s = $"{((Func<int, int>)(([A{|RH5127:(1, 2,
                                                                      3)|}] int x) => x))(1)}";
                                 }
                             }
                             """;
        const string fixedData = """
                                 using System;

                                 [A(1,
                                    2,
                                    3)]
                                 class C
                                 {
                                     [A(1,
                                        2,
                                        3)]
                                     void M([A(1,
                                               2,
                                               3)] int a)
                                     {
                                         for (Func<int, int> f = ([A(1, 2, 3)] int x) => x; f == null;)
                                         {
                                         }

                                         var t = (1, (Func<int, int>)(([A(1, 2, 3)] int x) => x));
                                         var s = $"{((Func<int, int>)(([A(1,
                                                                          2,
                                                                          3)] int x) => x))(1)}";
                                     }
                                 }
                                 """;

        await VerifyFormatter(AttributeArgumentListSources.WithAttributeDeclaration(input),
                              AttributeArgumentListSources.WithAttributeDeclaration(fixedData));
    }

    /// <summary>
    /// Verifies that the formatter keeps a list on one line, one with an argument per line, and one whose first
    /// argument a comment or a directive holds on a later line, and that the rule reports none of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5127-001")]
    [Requirement("RH5127-002")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterKeepsListsTheRuleDoesNotReport()
    {
        const string source = """"
                              using System;

                              class C
                              {
                                  [A( // c
                                     1,
                                     2)]
                                  void M1()
                                  {
                                  }

                                  [A(
                              #pragma warning disable CS0168
                                     1,
                                     2)]
                                  void M2()
                                  {
                                  }

                                  [A(/* c */ 1, 2)]
                                  void M3()
                                  {
                                  }

                                  [A(1, 2)]
                                  void M4()
                                  {
                                  }

                                  [A(1,
                                     2)]
                                  void M5()
                                  {
                                  }

                                  [A(new[]
                                     {
                                         1,
                                         2
                                     },
                                     3)]
                                  void M6()
                                  {
                                  }

                                  [A(1,
                                     """
                                     a
                                     """)]
                                  void M7()
                                  {
                                  }
                              }
                              """";

        await VerifyFormatter(AttributeArgumentListSources.WithAttributeDeclaration(source));
    }

    #endregion // Tests
}