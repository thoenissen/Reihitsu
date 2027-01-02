using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer"/>
/// </summary>
[TestClass]
public class RH5125CommaMustBeOnSameLineAsPreviousArgumentFormatterTests : FormatterTestsBase<RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter clears the diagnostic for the argument list of every construct the rule covers, nested lists
    /// and one in an interpolation and a tuple included
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5125-001")]
    [Requirement("FMT-BREAK-012")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterMovesTheCommaBehindTheArgument()
    {
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             [A(1
                                {|RH5125:,|} 2)]
                             class C
                             {
                                 C(int a, int b)
                                 {
                                 }

                                 C()
                                     : this(1
                                            {|RH5125:,|} 2)
                                 {
                                 }

                                 void M(Func<int, int, int> f)
                                 {
                                     C a = new(1
                                               {|RH5125:,|} 2);
                                     Dictionary<string, int> b = [with(4
                                                                       {|RH5125:,|} null)];
                                     var c = (f(1
                                                {|RH5125:,|} 2), 3);
                                     var d = $"{f(1
                                                  {|RH5125:,|} 2)}";
                                     var e = b[""] + f(1
                                                       {|RH5125:,|} f(2
                                                           {|RH5125:,|} 3));
                                 }
                             }

                             class D(int a, int b)
                             {
                                 public int Sum { get; } = a + b;
                             }

                             class E() : D(1
                                           {|RH5125:,|} 2);

                             class A : Attribute
                             {
                                 public A(params int[] values)
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 using System;
                                 using System.Collections.Generic;

                                 [A(1,
                                    2)]
                                 class C
                                 {
                                     C(int a, int b)
                                     {
                                     }

                                     C()
                                         : this(1,
                                                2)
                                     {
                                     }

                                     void M(Func<int, int, int> f)
                                     {
                                         C a = new(1,
                                                   2);
                                         Dictionary<string, int> b = [
                                                                         with(4,
                                                                              null)
                                                                     ];
                                         var c = (f(1, 2), 3);
                                         var d = $"{f(1,
                                                      2)}";
                                         var e = b[""] + f(1,
                                                           f(2,
                                                             3));
                                     }
                                 }

                                 class D(int a, int b)
                                 {
                                     public int Sum { get; } = a + b;
                                 }

                                 class E() : D(1,
                                               2);

                                 class A : Attribute
                                 {
                                     public A(params int[] values)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}