using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer"/>
/// </summary>
[TestClass]
public class RH5124OpeningParenthesisOfArgumentListMustNotStartLineFormatterTests : FormatterTestsBase<RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter clears the diagnostic for the argument list of every construct the rule covers, in a chain
    /// as elsewhere
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5124-001")]
    [Requirement("FMT-BREAK-039")]
    [Requirement("FMT-BREAK-107")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterJoinsTheOpeningParenthesis()
    {
        const string input = """
                             using System;
                             using System.Collections.Generic;

                             [A
                                 {|RH5124:(|}1,
                                  2)]
                             class C
                             {
                                 C(int a)
                                 {
                                 }

                                 C()
                                     : this
                                         {|RH5124:(|}1)
                                 {
                                 }

                                 C Foo(int a)
                                 {
                                     C b = new
                                         {|RH5124:(|}1);
                                     List<int> c = [with
                                                        {|RH5124:(|}4), 1];

                                     return new C
                                                {|RH5124:(|}1).Foo
                                                       {|RH5124:(|}2)
                                                   .Foo(c[0] + b.Foo
                                                                    {|RH5124:(|}3).GetHashCode());
                                 }
                             }

                             class D(int a)
                             {
                                 public int A { get; } = a;
                             }

                             class E() : D
                                 {|RH5124:(|}1);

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
                                     C(int a)
                                     {
                                     }

                                     C()
                                         : this(1)
                                     {
                                     }

                                     C Foo(int a)
                                     {
                                         C b = new(1);
                                         List<int> c = [
                                                           with(4),
                                                           1
                                                       ];

                                         return new C(1).Foo(2)
                                                        .Foo(c[0] + b.Foo(3).GetHashCode());
                                     }
                                 }

                                 class D(int a)
                                 {
                                     public int A { get; } = a;
                                 }

                                 class E() : D(1);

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