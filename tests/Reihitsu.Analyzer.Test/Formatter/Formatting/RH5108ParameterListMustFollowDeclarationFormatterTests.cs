using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5108ParameterListMustFollowDeclarationAnalyzer"/>
/// </summary>
[TestClass]
public class RH5108ParameterListMustFollowDeclarationFormatterTests : FormatterTestsBase<RH5108ParameterListMustFollowDeclarationAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter keeps a method parameter list on the declaration line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string input = """
                             internal class Example
                             {
                                 void Method(
                                     {|#0:int|} value)
                                 {
                                 }
                             }
                             """;
        const string fixedData = """
                                 internal class Example
                                 {
                                     void Method(int value)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFormatter(input,
                              fixedData,
                              Diagnostics(RH5108ParameterListMustFollowDeclarationAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter joins the first parameter of the primary constructor of a class and of a struct to the
    /// opening parenthesis, which clears the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesThePrimaryConstructorListOfAClassAndAStruct()
    {
        const string input = """
                             internal class P(
                                 {|RH5108:int|} a)
                             {
                                 public int A => a;
                             }

                             internal struct S(
                                 {|RH5108:int|} a, int b,
                                 int c)
                             {
                                 public int Sum => a + b + c;
                             }
                             """;
        const string fixedData = """
                                 internal class P(int a)
                                 {
                                     public int A => a;
                                 }

                                 internal struct S(int a,
                                                   int b,
                                                   int c)
                                 {
                                     public int Sum => a + b + c;
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter joins the first parameter of a lambda, an anonymous method, and an extension block to the
    /// opening parenthesis, which clears the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesTheListOfALambdaAnAnonymousMethodAndAnExtensionBlock()
    {
        const string input = """
                             using System;

                             internal class C
                             {
                                 private readonly Func<int, int> _lambda = (
                                     {|RH5108:int|} x) => x;

                                 private readonly Func<int, int, int> _wrapped = (
                                     {|RH5108:int|} x,
                                     int y) => x + y;

                                 private readonly Func<int, int> _method = delegate (
                                     {|RH5108:int|} x)
                                                                           {
                                                                               return x;
                                                                           };
                             }

                             internal static class E
                             {
                                 extension(
                                     {|RH5108:int|} value)
                                 {
                                     public int Twice() => value * 2;
                                 }
                             }
                             """;
        const string fixedData = """
                                 using System;

                                 internal class C
                                 {
                                     private readonly Func<int, int> _lambda = (int x) => x;
                                     private readonly Func<int, int, int> _wrapped = (int x,
                                                                                      int y) => x + y;
                                     private readonly Func<int, int> _method = delegate(int x)
                                                                               {
                                                                                   return x;
                                                                               };
                                 }

                                 internal static class E
                                 {
                                     extension(int value)
                                     {
                                         public int Twice()
                                         {
                                             return value * 2;
                                         }
                                     }
                                 }
                                 """;

        await VerifyFormatter(input, fixedData);
    }

    #endregion // Tests
}