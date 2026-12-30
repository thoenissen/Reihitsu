using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer"/>
/// </summary>
[TestClass]
public class RH5118ClosingParenthesisMustBeOnLineOfLastArgumentFormatterTests : FormatterTestsBase<RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter clears the diagnostic of a wrapped list, of a list without arguments, and of an attribute
    /// argument list
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-001")]
    [Requirement("FMT-BREAK-059")]
    public async Task VerifyFormatterMovesTheClosingParenthesisBehindTheLastArgument()
    {
        const string input = """
                             using System;

                             [A(1
                                {|#0:)|}]
                             class C
                             {
                                 void N()
                                 {
                                     M(1,
                                       2
                                     {|#1:)|};
                                     M(
                                     {|#2:)|};
                                 }

                                 void M(params int[] values)
                                 {
                                 }
                             }

                             [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                             class A : Attribute
                             {
                                 public A(params int[] values)
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 using System;

                                 [A(1)]
                                 class C
                                 {
                                     void N()
                                     {
                                         M(1,
                                           2);
                                         M();
                                     }

                                     void M(params int[] values)
                                     {
                                     }
                                 }

                                 [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
                                 class A : Attribute
                                 {
                                     public A(params int[] values)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    /// <summary>
    /// Verifies that a closing parenthesis the formatter keeps on its line, because a comment or a directive stands in front of it,
    /// is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5118-001")]
    [Requirement("FMT-BREAK-059")]
    public async Task VerifyParenthesisThatACommentHoldsIsNotReported()
    {
        const string testData = """
                                class C
                                {
                                    void N()
                                    {
                                        M(1, 2 // two
                                          );
                                        M( // none
                                          );
                                        M(1,
                                          2
                                #pragma warning disable CS0168
                                          );
                                    }

                                    void M(params int[] values)
                                    {
                                    }
                                }
                                """;

        await VerifyFormatter(testData);
    }

    #endregion // Tests
}