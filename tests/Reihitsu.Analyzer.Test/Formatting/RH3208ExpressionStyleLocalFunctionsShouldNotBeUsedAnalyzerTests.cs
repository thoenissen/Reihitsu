using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer"/>
/// </summary>
[TestClass]
public class RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests : BatchCodeFixTestsBase<RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer, RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifying that an expression-bodied returning local function is detected and fixed to a return statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-001")]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyReturningLocalFunctionIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate(int value)
                                    {
                                        return Double(value);

                                        int Double(int x) {|#0:=> x * 2|};
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate(int value)
                                      {
                                          return Double(value);

                                          int Double(int x)
                                          {
                                              return x * 2;
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an expression-bodied void local function is fixed to an expression statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyVoidLocalFunctionIsFixedToExpressionStatement()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public void Run()
                                    {
                                        Log("start");

                                        void Log(string message) {|#0:=> System.Console.WriteLine(message)|};
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public void Run()
                                      {
                                          Log("start");

                                          void Log(string message)
                                          {
                                              System.Console.WriteLine(message);
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an expression-bodied async Task local function is fixed to an expression statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyAsyncTaskLocalFunctionIsFixedToExpressionStatement()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                internal class RH3208
                                {
                                    public Task RunAsync()
                                    {
                                        return WaitAsync();

                                        async Task WaitAsync() {|#0:=> await Task.Delay(1)|};
                                    }
                                }
                                """;

        const string resultData = """
                                  using System.Threading.Tasks;

                                  internal class RH3208
                                  {
                                      public Task RunAsync()
                                      {
                                          return WaitAsync();

                                          async Task WaitAsync()
                                          {
                                              await Task.Delay(1);
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an expression-bodied async Task of T local function is fixed to a return statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyAsyncGenericTaskLocalFunctionIsFixedToReturnStatement()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                internal class RH3208
                                {
                                    public Task<int> RunAsync()
                                    {
                                        return LoadAsync();

                                        async Task<int> LoadAsync() {|#0:=> await Task.FromResult(1)|};
                                    }
                                }
                                """;

        const string resultData = """
                                  using System.Threading.Tasks;

                                  internal class RH3208
                                  {
                                      public Task<int> RunAsync()
                                      {
                                          return LoadAsync();

                                          async Task<int> LoadAsync()
                                          {
                                              return await Task.FromResult(1);
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a throw-expression-bodied local function is fixed to a throw statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyThrowExpressionBodiedLocalFunctionIsFixedToThrowStatement()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        return Fail();

                                        int Fail() {|#0:=> throw new System.InvalidOperationException()|};
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate()
                                      {
                                          return Fail();

                                          int Fail()
                                          {
                                              throw new System.InvalidOperationException();
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an expression-bodied local function inside a lambda block is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyLocalFunctionInsideLambdaIsDetectedAndFixed()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public System.Func<int, int> Create()
                                    {
                                        return value =>
                                               {
                                                   return Double(value);

                                                   int Double(int x) {|#0:=> x * 2|};
                                               };
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public System.Func<int, int> Create()
                                      {
                                          return value =>
                                                 {
                                                     return Double(value);

                                                     int Double(int x)
                                                     {
                                                         return x * 2;
                                                     }
                                                 };
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that an expression-bodied local function in top-level statements is detected and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyLocalFunctionInTopLevelStatementsIsDetectedAndFixed()
    {
        const string testData = """
                                System.Console.WriteLine(Double(2));

                                int Double(int x) {|#0:=> x * 2|};
                                """;

        const string resultData = """
                                  System.Console.WriteLine(Double(2));

                                  int Double(int x)
                                  {
                                      return x * 2;
                                  }
                                  """;

        await Verify(testData,
                     resultData,
                     static test =>
                            {
                                test.TestState.OutputKind = OutputKind.ConsoleApplication;
                                test.FixedState.OutputKind = OutputKind.ConsoleApplication;
                            },
                     Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a nested expression-bodied local function is converted together with its expression-bodied owner
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-001")]
    public async Task VerifyNestedLocalFunctionsAreBothFixed()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate(int value)
                                    {
                                        return Outer(value);

                                        int Outer(int x) {|#0:=> Apply(y =>
                                                                {
                                                                    return Inner(y);

                                                                    int Inner(int z) {|#1:=> z + 1|};
                                                                }, x)|};

                                        int Apply(System.Func<int, int> function, int argument)
                                        {
                                            return function(argument);
                                        }
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate(int value)
                                      {
                                          return Outer(value);

                                          int Outer(int x)
                                          {
                                              return Apply(y =>
                                                           {
                                                               return Inner(y);

                                                               int Inner(int z)
                                                               {
                                                                   return z + 1;
                                                               }
                                                           },
                                                           x);
                                          }

                                          int Apply(System.Func<int, int> function, int argument)
                                          {
                                              return function(argument);
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData,
                     resultData,
                     static test =>
                            {
                                // Fixing the outer function formats its whole body, which converts the inner function too
                                test.NumberOfIncrementalIterations = 1;
                                test.NumberOfFixAllIterations = 1;
                            },
                     Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    /// <summary>
    /// Verifying that a block-bodied local function is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-001")]
    public async Task VerifyBlockBodiedLocalFunctionIsNotReported()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate(int value)
                                    {
                                        return Double(value);

                                        int Double(int x)
                                        {
                                            return x * 2;
                                        }
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifying that an extern local function without a body is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-001")]
    public async Task VerifyExternLocalFunctionWithoutBodyIsNotReported()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        return GetValue();

                                        [System.Runtime.InteropServices.DllImport("native")]
                                        static extern int GetValue();
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a local function whose expression body carries a directive before the expression is not reported,
    /// because the formatter refuses to rewrite it and the code fix could therefore not converge
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    public async Task VerifyExpressionBodyWithDirectiveBeforeExpressionIsNotReported()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        return GetValue();

                                        int GetValue() =>
                                #pragma warning disable CS0618
                                            1;
                                #pragma warning restore CS0618
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a local function whose expression body carries a conditional group before the expression is not reported,
    /// because the formatter refuses to move the group behind the generated return keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    public async Task VerifyExpressionBodyWithConditionalGroupBeforeExpressionIsNotReported()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        return GetValue();

                                        int GetValue() =>
                                #if DEBUG
                                            1;
                                #else
                                            2;
                                #endif
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that a local function whose expression body carries a directive after the expression is still reported
    /// and fixed, because that directive travels into the generated statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionBodyWithDirectiveAfterExpressionIsFixed()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        return GetValue();

                                        int GetValue() {|#0:=> 1|}
                                #pragma warning disable CS0618
                                            ;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate()
                                      {
                                          return GetValue();

                                          int GetValue()
                                          {
                                              return 1
                                  #pragma warning disable CS0618
                                                  ;
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a local function whose expression starts on the line after the arrow is fixed to a single-spaced return statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-002")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyExpressionOnNextLineIsFixedToSingleSpacedReturn()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate(int value)
                                    {
                                        return Double(value);

                                        int Double(int x) {|#0:=>
                                            x * 2|};
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate(int value)
                                      {
                                          return Double(value);

                                          int Double(int x)
                                          {
                                              return x * 2;
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix of a local function whose expression stands behind a blank line below the arrow joins the expression to the
    /// created <c>return</c> keyword and drops the blank line, as the formatter does, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-STRUCT-006")]
    [Requirement("SHARED-BODY-003")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyExpressionBehindABlankLineIsFixedToSingleSpacedReturn(string endOfLine)
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate(int value)
                                    {
                                        return Double(value);

                                        int Double(int x) {|#0:=>

                                            x * 2|};
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate(int value)
                                      {
                                          return Double(value);

                                          int Double(int x)
                                          {
                                              return x * 2;
                                          }
                                      }
                                  }
                                  """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(resultData, endOfLine),
                     Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that the fix separates the converted local function from a directly following statement by a blank line,
    /// so the closing brace it creates does not violate the blank-line-after-closing-brace rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    [Requirement("SHARED-AFTERBRACE-001")]
    public async Task VerifyStatementDirectlyAfterLocalFunctionIsSeparatedByBlankLine()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        var y = 1;
                                        int Local() {|#0:=> y|};
                                        var z = Local();

                                        return z;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate()
                                      {
                                          var y = 1;
                                          int Local()
                                          {
                                              return y;
                                          }

                                          var z = Local();

                                          return z;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that the fix separates the converted local function from a directly following statement in a switch section by a blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    public async Task VerifyStatementDirectlyAfterLocalFunctionInSwitchSectionIsSeparatedByBlankLine()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1:
                                                int Local() {|#0:=> 1|};
                                                return Local();

                                            default:
                                                return 0;
                                        }
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate(int value)
                                      {
                                          switch (value)
                                          {
                                              case 1:
                                                  int Local()
                                                  {
                                                      return 1;
                                                  }

                                                  return Local();

                                              default:
                                                  return 0;
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that the fix adds no blank line before a terminal break owned directly by the switch section,
    /// because that break is exempt from the blank-line-after-closing-brace rule
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    public async Task VerifyTerminalSwitchSectionBreakAfterLocalFunctionStaysAttached()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public void Run(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1:
                                                void Log() {|#0:=> System.Console.WriteLine()|};
                                                break;
                                        }
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public void Run(int value)
                                      {
                                          switch (value)
                                          {
                                              case 1:
                                                  void Log()
                                                  {
                                                      System.Console.WriteLine();
                                                  }
                                                  break;
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that the fix keeps an existing single blank line between the converted local function and the following statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    public async Task VerifyExistingBlankLineAfterLocalFunctionIsKept()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        int Local() {|#0:=> 1|};

                                        return Local();
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate()
                                      {
                                          int Local()
                                          {
                                              return 1;
                                          }

                                          return Local();
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that the fix adds nothing after a converted local function that ends its block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    public async Task VerifyLocalFunctionEndingItsBlockGetsNoTrailingBlankLine()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        return Local();
                                        int Local() {|#0:=> 1|};
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate()
                                      {
                                          return Local();
                                          int Local()
                                          {
                                              return 1;
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a comment trailing the semicolon of a local function withholds the fix: a comment that RH5104 reports
    /// stands on a line that the fix would change, so the diagnostic is reported and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifyCommentTrailingTheSemicolonWithholdsTheFix()
    {
        const string source = """
                              internal class RH3208
                              {
                                  public int Calculate()
                                  {
                                      return Triple(1);

                                      int Triple(int x) {|RH3208:=> x * 3|}; // because
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a comment trailing the arrow withholds the fix, because the formatter refuses the member it would format,
    /// while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentTrailingTheArrow(string endOfLine)
    {
        const string source = """
                              internal class RH3208
                              {
                                  public int Calculate()
                                  {
                                      return Double(1);

                                      int Double(int x) {|RH3208:=> // why
                                          x * 2|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifying that the fix separates a labeled local function from a directly following statement by a blank line,
    /// because the label's statement ends with the closing brace the fix creates
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    [Requirement("RH3208-003")]
    public async Task VerifyStatementDirectlyAfterLabeledLocalFunctionIsSeparatedByBlankLine()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        L: int Local() {|#0:=> 1|};
                                        var z = Local();

                                        return z;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate()
                                      {
                                          L: int Local()
                                          {
                                              return 1;
                                          }

                                          var z = Local();

                                          return z;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that the fix separates a local function behind nested labels from a directly following statement by a blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    [Requirement("RH3208-003")]
    public async Task VerifyStatementDirectlyAfterNestedLabeledLocalFunctionIsSeparatedByBlankLine()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        A: B: int Local() {|#0:=> 1|};
                                        var z = Local();

                                        return z;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate()
                                      {
                                          A: B: int Local()
                                          {
                                              return 1;
                                          }

                                          var z = Local();

                                          return z;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that the blank line the fix inserts after the local function lands above a comment that leads the next statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    [Requirement("SHARED-AFTERBRACE-001")]
    public async Task VerifyBlankLineIsInsertedAboveCommentLeadingNextStatement()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        int Local() {|#0:=> 1|};
                                        // note
                                        var z = Local();

                                        return z;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate()
                                      {
                                          int Local()
                                          {
                                              return 1;
                                          }

                                          // note
                                          var z = Local();

                                          return z;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that the blank line the fix inserts after the local function lands behind a directive that leads the next statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    [Requirement("SHARED-AFTERBRACE-001")]
    public async Task VerifyBlankLineIsInsertedAfterDirectiveLeadingNextStatement()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        int Local() {|#0:=> 1|};
                                #pragma warning disable CS0168
                                        var z = Local();
                                #pragma warning restore CS0168

                                        return z;
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate()
                                      {
                                          int Local()
                                          {
                                              return 1;
                                          }
                                  #pragma warning disable CS0168

                                          var z = Local();
                                  #pragma warning restore CS0168

                                          return z;
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a labeled local function that ends its block is indented from the label's statement column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-003")]
    public async Task VerifyLabeledLocalFunctionEndingItsBlockIsIndentedFromStatementColumn()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public void Run()
                                    {
                                        goto L;
                                        L: int Local() {|#0:=> 1|};
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public void Run()
                                      {
                                          goto L;
                                          L: int Local()
                                          {
                                              return 1;
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a labeled local function in a switch section is indented from the label's statement column and separated from the next statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    [Requirement("RH3208-003")]
    public async Task VerifyLabeledLocalFunctionInSwitchSectionIsIndentedFromStatementColumn()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate(int value)
                                    {
                                        switch (value)
                                        {
                                            case 1:
                                                L: int Local() {|#0:=> 1|};
                                                return Local();

                                            default:
                                                goto case 1;
                                        }
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate(int value)
                                      {
                                          switch (value)
                                          {
                                              case 1:
                                                  L: int Local()
                                                  {
                                                      return 1;
                                                  }

                                                  return Local();

                                              default:
                                                  goto case 1;
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a local function on the line below an outdented label is indented from its own column and separated from the next statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    [Requirement("RH3208-003")]
    public async Task VerifyLocalFunctionBelowOutdentedLabelIsIndentedFromOwnColumn()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        goto L;
                                    L:
                                        int Local() {|#0:=> 1|};
                                        return Local();
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate()
                                      {
                                          goto L;
                                      L:
                                          int Local()
                                          {
                                              return 1;
                                          }

                                          return Local();
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a local function on the line below an outdented label that ends its block is indented from its own column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-003")]
    public async Task VerifyLastLocalFunctionBelowOutdentedLabelIsIndentedFromOwnColumn()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public void Run()
                                    {
                                        goto L;
                                    L:
                                        void Local() {|#0:=> System.Console.WriteLine()|};
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public void Run()
                                      {
                                          goto L;
                                      L:
                                          void Local()
                                          {
                                              System.Console.WriteLine();
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a local function sharing its line with an inner label below an outdented outer label is indented from that line's column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    [Requirement("RH3208-003")]
    public async Task VerifyLocalFunctionAfterInnerLabelBelowOutdentedLabelIsIndentedFromLineColumn()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate()
                                    {
                                        goto A;
                                    A:
                                        B: int Local() {|#0:=> 1|};
                                        return Local();
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate()
                                      {
                                          goto A;
                                      A:
                                          B: int Local()
                                          {
                                              return 1;
                                          }

                                          return Local();
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifying that a local function ending its block on the line of an inner label below an outdented outer label is indented from that line's column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-003")]
    public async Task VerifyLastLocalFunctionAfterInnerLabelBelowOutdentedLabelIsIndentedFromLineColumn()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public void Run()
                                    {
                                        goto A;
                                    A:
                                        B: void Local() {|#0:=> System.Console.WriteLine()|};
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public void Run()
                                      {
                                          goto A;
                                      A:
                                          B: void Local()
                                          {
                                              System.Console.WriteLine();
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies expression-bodied local functions in a lambda and <c>async</c> ones are reported, while block-bodied
    /// and extern local functions are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-001")]
    public async Task LocalFunctionsInLambdaAndAsyncAreReportedButBlockBodiedAndExternAreNot()
    {
        const string testData = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M()
                                    {
                                        Func<int> f = () =>
                                        {
                                            int One() {|RH3208:=> 1|};

                                            return One();
                                        };

                                        async Task RunAsync() {|RH3208:=> await Task.Delay(1)|};

                                        int Fail()
                                        {
                                            throw new InvalidOperationException();
                                        }

                                        static extern int Native();
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies the fix separates the new block from a following statement, also behind a label, but not from a
    /// terminal <c>break</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-002")]
    public async Task FixSeparatesTheNewBlockFromTheNextStatementExceptATerminalBreak()
    {
        const string testData = """
                                class C
                                {
                                    int M()
                                    {
                                        int Twice(int x) {|RH3208:=> x * 2|};
                                        return Twice(1);
                                    }

                                    void O(int a)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                int Twice(int x) {|RH3208:=> x * 2|};
                                                break;
                                        }
                                    }

                                    int P()
                                    {
                                        L: int Local() {|RH3208:=> 1|};
                                        return Local();
                                    }
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      int M()
                                      {
                                          int Twice(int x)
                                          {
                                              return x * 2;
                                          }

                                          return Twice(1);
                                      }

                                      void O(int a)
                                      {
                                          switch (a)
                                          {
                                              case 1:
                                                  int Twice(int x)
                                                  {
                                                      return x * 2;
                                                  }
                                                  break;
                                          }
                                      }

                                      int P()
                                      {
                                          L: int Local()
                                          {
                                              return 1;
                                          }

                                          return Local();
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies the block of a local function behind a label on its line is laid out from the line's column, and
    /// below a label on its own line from the function's column
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-003")]
    public async Task FixLaysOutTheBlockFromTheLineStartOrTheFunctionColumn()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        goto L;
                                        L: int Local() {|RH3208:=> 1|};
                                    }

                                    int N()
                                    {
                                        goto L;
                                    L:
                                        int Local() {|RH3208:=> 1|};
                                        return Local();
                                    }
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      void M()
                                      {
                                          goto L;
                                          L: int Local()
                                          {
                                              return 1;
                                          }
                                      }

                                      int N()
                                      {
                                          goto L;
                                      L:
                                          int Local()
                                          {
                                              return 1;
                                          }

                                          return Local();
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies the RH3208-003 case of a local function behind a label that does not start its line: behind a <c>case</c> label
    /// and behind another statement, the block is laid out from the first label on the line, in columns 20 and 13, not from the
    /// start of the line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    [Requirement("FMT-PIPE-041")]
    public async Task FixLaysOutTheBlockFromTheFirstLabelBehindACaseLabelOrAnotherStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int c)
                                    {
                                        switch (c)
                                        {
                                            case 1: L: int F() {|RH3208:=> 1|};
                                                return F();
                                        }

                                        c++; K: int G() {|RH3208:=> 1|};
                                        return G();
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int c)
                                     {
                                         switch (c)
                                         {
                                             case 1: L: int F()
                                                     {
                                                         return 1;
                                                     }

                                                 return F();
                                         }

                                         c++; K: int G()
                                              {
                                                  return 1;
                                              }

                                         return G();
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH3208-003 case of a comment on one line between the label's colon and the local function: the local
    /// function stands on the line of the colon, so the block is laid out from the label; the expression body starts on the
    /// next line, so the fix does not change the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    [Requirement("FMT-PIPE-041")]
    public async Task FixLaysOutTheBlockFromTheLabelBehindACommentOnTheLineOfTheColon(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M()
                                    {
                                        goto L;
                                        L: /* a */ int F()
                                                 {|RH3208:=> 1|};
                                        return F();
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M()
                                     {
                                         goto L;
                                         L: /* a */ int F()
                                         {
                                             return 1;
                                         }

                                         return F();
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the RH3208-003 example of a comment that begins on the line of the label's colon and ends on the local function's
    /// line, in front of it: the fix is withheld, while the diagnostic stays. A comment that ends on the colon's line is fixed
    /// (<see cref="FixLaysOutTheBlockFromTheLabelBehindACommentOnTheLineOfTheColon"/>)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    public async Task NoFixIsOfferedForALocalFunctionBehindAMultiLineCommentThatBeginsBehindTheColon(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M()
                                  {
                                      goto L;
                                      L: /* a
                                         b */ int F() {|RH3208:=> 1|};
                                      return F();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the RH3208-003 example of a further label between the end of a comment that spans lines from the first label's
    /// colon and the local function: the fix is withheld, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    public async Task NoFixIsOfferedForALocalFunctionBehindAFurtherLabelBehindAMultiLineCommentThatBeginsBehindTheColon(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M()
                                  {
                                      goto A;
                                      A: /* x
                                         y */ B: int F() {|RH3208:=> 1|};
                                      goto B;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies RH3208-003 with a further comment between the end of a comment that spans lines from the label's colon and the
    /// local function: the fix is withheld, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    public async Task NoFixIsOfferedForALocalFunctionBehindAFurtherCommentBehindAMultiLineCommentThatBeginsBehindTheColon(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M()
                                  {
                                      goto L;
                                      L: /* a
                                         b */ /* c */ int F() {|RH3208:=> 1|};
                                      return F();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies RH3208-003 for a comment of every kind: a <c>/** */</c> comment that spans lines from the label's colon to the
    /// local function's line withholds the fix too, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    public async Task NoFixIsOfferedForALocalFunctionBehindAMultiLineDocumentationCommentThatBeginsBehindTheColon(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M()
                                  {
                                      goto L;
                                      L: /** a
                                         b */ int F() {|RH3208:=> 1|};
                                      return F();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the RH3208-003 example of a comment that spans lines from the label's colon and ends on a line of its own: the
    /// local function starts the next line, so the fix is offered and lays out the block from the local function
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    public async Task FixLaysOutTheBlockFromTheLocalFunctionBelowAMultiLineCommentThatEndsOnALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M()
                                    {
                                        goto L;
                                        L: /* a
                                           b */
                                        int F() {|RH3208:=> 1|};
                                        return F();
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M()
                                     {
                                         goto L;
                                         L: /* a
                                            b */
                                         int F()
                                         {
                                             return 1;
                                         }

                                         return F();
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies RH3208-003 for a comment that spans lines and ends on the label's line, in front of the label: the line of the
    /// label and the local function begins inside that comment, so the fix is withheld, while the diagnostic stays. A comment
    /// that ends on a line of its own in front of the label is fixed
    /// (<see cref="FixLaysOutTheBlockFromTheLabelBelowAMultiLineCommentThatEndsOnALineOfItsOwn"/>)
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    public async Task NoFixIsOfferedForALocalFunctionBehindALabelBehindAMultiLineCommentThatEndsOnTheLabelsLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M()
                                  {
                                      goto L;
                                      /* a
                                         b */ L: int F() {|RH3208:=> 1|};
                                      return F();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies RH3208-003 for a comment of every kind in front of the label: a <c>/** */</c> comment that spans lines and ends
    /// on the label's line withholds the fix too, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    public async Task NoFixIsOfferedForALocalFunctionBehindALabelBehindAMultiLineDocumentationCommentThatEndsOnTheLabelsLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M()
                                  {
                                      goto L;
                                      /** a
                                          b */ L: int F() {|RH3208:=> 1|};
                                      return F();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the other side of the RH3208-003 cause in front of the label: a comment that spans lines and ends on a line of
    /// its own leaves the label at the start of the next line, so the fix is offered and lays out the block from the label
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    public async Task FixLaysOutTheBlockFromTheLabelBelowAMultiLineCommentThatEndsOnALineOfItsOwn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M()
                                    {
                                        goto L;

                                        /* a
                                           b */
                                        L: int F() {|RH3208:=> 1|};
                                        return F();
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M()
                                     {
                                         goto L;

                                         /* a
                                            b */
                                         L: int F()
                                         {
                                             return 1;
                                         }

                                         return F();
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the RH3208-003 example of a comment on one line in front of the label: the label stands behind the comment, so
    /// the fix is withheld, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    public async Task NoFixIsOfferedForALocalFunctionBehindALabelBehindACommentOnTheLabelsLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M()
                                  {
                                      goto L;
                                      /* a */ L: int F() {|RH3208:=> 1|};
                                      return F();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the RH3208-003 example of a comment behind the first label on the line, between two labels, with the expression
    /// body on the next line: the fix is offered and lays out the block from the first label, and formatting the result changes
    /// nothing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    public async Task FixLaysOutTheBlockFromTheFirstLabelBehindACommentBetweenTwoLabels(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M()
                                    {
                                        goto A;
                                        A: /* x */ B: int F()
                                            {|RH3208:=> 1|};
                                        goto B;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M()
                                     {
                                         goto A;
                                         A: /* x */ B: int F()
                                         {
                                             return 1;
                                         }

                                         goto B;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);

        AssertFormattingChangesNothing(ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the RH3208-003 example of a comment between two labels with the expression body on their line: the fix would
    /// change a line that the comment shares with code, so none is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-003")]
    [Requirement("SHARED-FIX-017")]
    public async Task FixIsWithheldForACommentBetweenTwoLabelsOnTheLineOfTheExpressionBody()
    {
        const string source = """
                              class C
                              {
                                  int M()
                                  {
                                      goto A;
                                      A: /* x */ B: int F() {|RH3208:=> 1|};
                                      goto B;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the RH3208-003 case of a comment that ends on the label's line with a statement between it and the label: the
    /// comment does not stand in the gap directly in front of the label, so the fix is offered and lays out the block from the
    /// label; the expression body starts on the next line, so the fix does not change the line of the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH3208-003")]
    public async Task FixLaysOutTheBlockFromTheLabelBehindACommentAndAStatement(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    int M(int c)
                                    {
                                        goto L;
                                        /* x */ c++; L: int F()
                                                 {|RH3208:=> 1|};
                                        return F();
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int M(int c)
                                     {
                                         goto L;
                                         /* x */ c++; L: int F()
                                                      {
                                                          return 1;
                                                      }

                                         return F();
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the blank line after the new block goes above a comment and behind a directive that lead the next
    /// statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-001")]
    public async Task FixInsertsTheBlankLineAboveACommentAndBehindADirective()
    {
        const string testData = """
                                class C
                                {
                                    int M()
                                    {
                                        int Twice(int x) {|RH3208:=> x * 2|};
                                        // Use it.
                                        return Twice(1);
                                    }

                                    int N()
                                    {
                                        int Twice(int x) {|RH3208:=> x * 2|};
                                #pragma warning disable CS0168
                                        return Twice(1);
                                    }
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      int M()
                                      {
                                          int Twice(int x)
                                          {
                                              return x * 2;
                                          }

                                          // Use it.
                                          return Twice(1);
                                      }

                                      int N()
                                      {
                                          int Twice(int x)
                                          {
                                              return x * 2;
                                          }
                                  #pragma warning disable CS0168

                                          return Twice(1);
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies the specified example: an async local function returning an alias of <c>Task</c> is reported, and no
    /// code fix is offered for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-004")]
    public async Task VerifyAsyncLocalFunctionReturningTaskAliasIsReportedWithoutCodeFix()
    {
        const string source = """
                              using T = System.Threading.Tasks.Task;

                              class C
                              {
                                  void M()
                                  {
                                      async T RunAsync() {|RH3208:=> await T.Delay(1)|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a static async local function returning an alias of <c>Task</c> is reported, and no code fix is
    /// offered for it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-004")]
    public async Task VerifyStaticAsyncLocalFunctionReturningTaskAliasIsReportedWithoutCodeFix()
    {
        const string source = """
                              using T = System.Threading.Tasks.Task;

                              class C
                              {
                                  T M()
                                  {
                                      return RunAsync();

                                      static async T RunAsync() {|RH3208:=> await T.Delay(1)|};
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that an async local function returning a nullable-annotated <c>Task</c> is fixed to an expression
    /// statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-004")]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyAsyncLocalFunctionReturningNullableTaskIsFixed()
    {
        const string testData = """
                                #nullable enable

                                using System.Threading.Tasks;

                                internal class RH3208
                                {
                                    public Task? RunAsync()
                                    {
                                        return WaitAsync();

                                        async Task? WaitAsync() {|#0:=> await Task.Delay(1)|};
                                    }
                                }
                                """;

        const string resultData = """
                                  #nullable enable

                                  using System.Threading.Tasks;

                                  internal class RH3208
                                  {
                                      public Task? RunAsync()
                                      {
                                          return WaitAsync();

                                          async Task? WaitAsync()
                                          {
                                              await Task.Delay(1);
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix of a local function behind a label and several spaces keeps those spaces, keeps the wrapped
    /// parameter under the first parameter, and starts the block in the column of the label's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-003")]
    [Requirement("FMT-PIPE-017")]
    [Requirement("SHARED-FIX-007")]
    public async Task VerifyLocalFunctionBehindALabelAndSeveralSpacesKeepsItsWrappedParameterUnderTheFirstParameter()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        L:    int F(int a,
                                                    int b) {|#0:=> a + b|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         L:    int F(int a,
                                                     int b)
                                         {
                                             return a + b;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
        await Verify(NormalizeToCarriageReturnLineFeed(testData),
                     NormalizeToCarriageReturnLineFeed(fixedData),
                     Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix of a local function one space behind its label keeps the wrapped parameter under the first
    /// parameter and starts the block in the column of the label's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-003")]
    [Requirement("FMT-PIPE-017")]
    public async Task VerifyLocalFunctionOneSpaceBehindALabelKeepsItsWrappedParameterUnderTheFirstParameter()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        L: int F(int a,
                                                 int b) {|#0:=> a + b|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         L: int F(int a,
                                                  int b)
                                         {
                                             return a + b;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the fix of a local function directly behind its label keeps the wrapped parameter under the first
    /// parameter and starts the block in the column of the label's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-003")]
    [Requirement("FMT-PIPE-017")]
    public async Task VerifyLocalFunctionDirectlyBehindALabelKeepsItsWrappedParameterUnderTheFirstParameter()
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        L:int F(int a,
                                                int b) {|#0:=> a + b|};
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         L:int F(int a,
                                                 int b)
                                         {
                                             return a + b;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testData, fixedData, Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a refused comment inside a labeled local function withholds the fix: the fix formats the local
    /// function in the context of the first label on its line, which the formatter refuses
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    public async Task NoFixIsOfferedForALabeledLocalFunctionWhoseBodyHoldsACommentTheFormatterRefuses()
    {
        const string source = """
                              using System;

                              internal class C
                              {
                                  public void Run()
                                  {
                                      goto L;
                                      L: int Local() {|RH3208:=> Get(() => { int /* c */ y = 1; return y; })|};
                                  }

                                  private static int Get(Func<int> value)
                                  {
                                      return value();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies the spec example: when every line break between the new closing brace and the next statement lies inside a
    /// comment, one application of the fix moves the statement below the comment with one blank line, at the column of the
    /// block's statements, and leaves no whitespace at the end of the comment's last line, in an interpolated string that spans
    /// lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("RH3208-002")]
    public async Task VerifyStatementBehindCommentHoldingEveryLineBreakMovesBelowComment()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int N(Func<int> f) => f();

                                    string M() => $"""
                                        {N(() => { int L() {|RH3208:=> 1|}; /* a
                                        b */ return L(); })}
                                        """;
                                }
                                """";
        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int N(Func<int> f) => f();

                                     string M() => $"""
                                         {N(() => { int L()
                                                    {
                                                        return 1;
                                                    } /* a
                                         b */

                                             return L(); })}
                                         """;
                                 }
                                 """";

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the specification example: outside an interpolated string, the comment that holds every line break shares its
    /// last line with the statement that the fix would move, so no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-FIX-017")]
    public async Task VerifySpecificationExampleOfAStatementBehindACommentHoldingEveryLineBreakWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int L() {|RH3208:=> 1|}; /* a
                                      b */ L();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies one application of the fix moves a statement behind a comment that holds every line break below the comment
    /// under CRLF line endings, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("RH3208-002")]
    public async Task VerifyStatementBehindCommentHoldingEveryLineBreakMovesBelowCommentWithCarriageReturnLineFeed()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int N(Func<int> f) => f();

                                    string M() => $"""
                                        {N(() => { int L() {|RH3208:=> 1|}; /* a
                                        b */ return L(); })}
                                        """;
                                }
                                """";
        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int N(Func<int> f) => f();

                                     string M() => $"""
                                         {N(() => { int L()
                                                    {
                                                        return 1;
                                                    } /* a
                                         b */

                                             return L(); })}
                                         """;
                                 }
                                 """";

        await Verify(NormalizeToCarriageReturnLineFeed(testCode),
                     NormalizeToCarriageReturnLineFeed(fixedCode),
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one Fix All application converts two local functions of one document and moves the statement behind the comment
    /// that follows each below that comment, in an interpolated string that spans lines, where RH5104 does not report the
    /// comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("RH3208-002")]
    public async Task VerifyFixAllMovesStatementsBehindCommentsHoldingEveryLineBreakInOneIteration()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int N(Func<int> f) => f();

                                    string M() => $"""
                                        {N(() =>
                                        {
                                            int L() {|RH3208:=> 1|}; /* a
                                            b */ return L();
                                        })}
                                        {N(() =>
                                        {
                                            int K() {|RH3208:=> 2|}; /* c
                                            d */ return K();
                                        })}
                                        """;
                                }
                                """";
        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int N(Func<int> f) => f();

                                     string M() => $"""
                                         {N(() =>
                                         {
                                             int L()
                                             {
                                                 return 1;
                                             } /* a
                                             b */

                                             return L();
                                         })}
                                         {N(() =>
                                         {
                                             int K()
                                             {
                                                 return 2;
                                             } /* c
                                             d */

                                             return K();
                                         })}
                                         """;
                                 }
                                 """";

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 2;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one application of the fix moves a statement of a switch section that stands behind a comment holding every
    /// line break below the comment, at the column of the section's statements, in an interpolated string that spans lines,
    /// where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("RH3208-002")]
    public async Task VerifyStatementBehindCommentHoldingEveryLineBreakMovesBelowCommentInSwitchSection()
    {
        const string testCode = """"
                                class C
                                {
                                    static int N(System.Func<int> f) => f();

                                    string M(int value) => $"""
                                        {N(() =>
                                        {
                                            switch (value)
                                            {
                                                case 1:
                                                    int L() {|RH3208:=> 1|}; /* a
                                                    b */ L();
                                                    break;
                                            }

                                            return 0;
                                        })}
                                        """;
                                }
                                """";
        const string fixedCode = """"
                                 class C
                                 {
                                     static int N(System.Func<int> f) => f();

                                     string M(int value) => $"""
                                         {N(() =>
                                         {
                                             switch (value)
                                             {
                                                 case 1:
                                                     int L()
                                                     {
                                                         return 1;
                                                     } /* a
                                                     b */

                                                     L();
                                                     break;
                                             }

                                             return 0;
                                         })}
                                         """;
                                 }
                                 """";

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that when a line break outside the comment ends the comment's last line, one application of the fix inserts one
    /// blank line in front of the next statement and moves nothing, in an interpolated string that spans lines, where RH5104
    /// does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-001")]
    [Requirement("RH3208-002")]
    public async Task VerifyStatementBelowCommentEndingItsLineGetsOneBlankLine()
    {
        const string testCode = """"
                                class C
                                {
                                    static int N(System.Func<int> f) => f();

                                    string M() => $"""
                                        {N(() =>
                                        {
                                            int L() {|RH3208:=> 1|}; /* a
                                            b */
                                            L();

                                            return 0;
                                        })}
                                        """;
                                }
                                """";
        const string fixedCode = """"
                                 class C
                                 {
                                     static int N(System.Func<int> f) => f();

                                     string M() => $"""
                                         {N(() =>
                                         {
                                             int L()
                                             {
                                                 return 1;
                                             } /* a
                                             b */

                                             L();

                                             return 0;
                                         })}
                                         """;
                                 }
                                 """";

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the specification example: a statement behind a comment on the line of the local function, with no line break
    /// in front of it, stays on the line of the new closing brace, in an interpolated string that spans lines, where RH5104
    /// does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    public async Task VerifyStatementBehindSingleLineCommentStaysOnClosingBraceLine()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int N(Func<int> f) => f();

                                    string M() => $"""
                                        {N(() => { int L() {|RH3208:=> 1|}; /* a */ return L(); })}
                                        """;
                                }
                                """";
        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int N(Func<int> f) => f();

                                     string M() => $"""
                                         {N(() => { int L()
                                                    {
                                                        return 1;
                                                    } /* a */ return L(); })}
                                         """;
                                 }
                                 """";

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Characterizes that a statement on the line of the local function, with no comment and no line break in front of it,
    /// stays on the line of the new closing brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyStatementOnLocalFunctionLineStaysOnClosingBraceLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        int L() {|RH3208:=> 1|}; L();
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                         int L()
                                         {
                                             return 1;
                                         } L();
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an object initializer, the statement behind a comment that holds every line break, on the
    /// continuation line of a multi-line case label, moves to the column one level below the line on which that label starts,
    /// in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementBehindCommentOnLabelContinuationLineTakesColumnBelowLabelLine()
    {
        const string testCode = """"
                                internal class RH3208
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value => $"""
                                            {N(() =>
                                            {
                                                switch (value)
                                                {
                                                    case 2 when
                                                    Check(value): int M() {|RH3208:=> 1|}; /* a
                                                    b */ M();
                                                        break;
                                                }

                                                return 0;
                                            })}
                                            """
                                    };

                                    private static int N(System.Func<int> f) => f();

                                    private static bool Check(int value)
                                    {
                                        return true;
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Func<int, string> Handler { get; set; }
                                }
                                """";
        const string fixedCode = """"
                                 internal class RH3208
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value => $"""
                                             {N(() =>
                                             {
                                                 switch (value)
                                                 {
                                                     case 2 when
                                                     Check(value): int M()
                                                                   {
                                                                       return 1;
                                                                   } /* a
                                                     b */

                                                         M();
                                                         break;
                                                 }

                                                 return 0;
                                             })}
                                             """
                                     };

                                     private static int N(System.Func<int> f) => f();

                                     private static bool Check(int value)
                                     {
                                         return true;
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Func<int, string> Handler { get; set; }
                                 }
                                 """";

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an object initializer, the statement behind a comment that holds every line break moves to the
    /// column one level below the line of the block's opening brace when the local function in front of it starts its own line,
    /// in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementBehindCommentTakesColumnBelowOpeningBraceLineWhenLocalFunctionStartsItsLineInsideObjectInitializer()
    {
        const string testCode = """"
                                internal class RH3208
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value => $"""
                                            {N(() =>
                                            {
                                                var a = value;
                                                int M() {|RH3208:=> 1|}; /* a
                                                b */ M();

                                                return 0;
                                            })}
                                            """
                                    };

                                    private static int N(System.Func<int> f) => f();

                                    private static int Add(int left, int right)
                                    {
                                        return left + right;
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Func<int, string> Handler { get; set; }
                                }
                                """";
        const string fixedCode = """"
                                 internal class RH3208
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value => $"""
                                             {N(() =>
                                             {
                                                 var a = value;
                                                 int M()
                                                 {
                                                     return 1;
                                                 } /* a
                                                 b */

                                                 M();

                                                 return 0;
                                             })}
                                             """
                                     };

                                     private static int N(System.Func<int> f) => f();

                                     private static int Add(int left, int right)
                                     {
                                         return left + right;
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Func<int, string> Handler { get; set; }
                                 }
                                 """";

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an object initializer, the statement behind a comment that holds every line break moves to the
    /// column one level below the line of the block's opening brace when the local function in front of it shares the line of
    /// an earlier statement, not to the column of the local function, in an interpolated string that spans lines, where RH5104
    /// does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementBehindCommentTakesColumnBelowOpeningBraceLineWhenLocalFunctionSharesEarlierStatementsLineInsideObjectInitializer()
    {
        const string testCode = """"
                                internal class RH3208
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value => $"""
                                            {N(() =>
                                            {
                                                var a = value; int M() {|RH3208:=> 1|}; /* a
                                                b */ M();

                                                return 0;
                                            })}
                                            """
                                    };

                                    private static int N(System.Func<int> f) => f();

                                    private static int Add(int left, int right)
                                    {
                                        return left + right;
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Func<int, string> Handler { get; set; }
                                }
                                """";
        const string fixedCode = """"
                                 internal class RH3208
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value => $"""
                                             {N(() =>
                                             {
                                                 var a = value; int M()
                                                                {
                                                                    return 1;
                                                                } /* a
                                                 b */

                                                 M();

                                                 return 0;
                                             })}
                                             """
                                     };

                                     private static int N(System.Func<int> f) => f();

                                     private static int Add(int left, int right)
                                     {
                                         return left + right;
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Func<int, string> Handler { get; set; }
                                 }
                                 """";

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that inside an object initializer, the statement behind a comment that holds every line break moves one level
    /// deeper than the case label when the local function in front of it shares the label's line, in an interpolated string
    /// that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    public async Task VerifyStatementBehindCommentTakesSectionColumnWhenLocalFunctionSharesCaseLabelLineInsideObjectInitializer()
    {
        const string testCode = """"
                                internal class RH3208
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value => $"""
                                            {N(() =>
                                            {
                                                switch (value)
                                                {
                                                    case 1: int M() {|RH3208:=> 1|}; /* a
                                                    b */ M();
                                                        break;
                                                }

                                                return 0;
                                            })}
                                            """
                                    };

                                    private static int N(System.Func<int> f) => f();

                                    private static int Add(int left, int right)
                                    {
                                        return left + right;
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Func<int, string> Handler { get; set; }
                                }
                                """";
        const string fixedCode = """"
                                 internal class RH3208
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value => $"""
                                             {N(() =>
                                             {
                                                 switch (value)
                                                 {
                                                     case 1: int M()
                                                             {
                                                                 return 1;
                                                             } /* a
                                                     b */

                                                         M();
                                                         break;
                                                 }

                                                 return 0;
                                             })}
                                             """
                                     };

                                     private static int N(System.Func<int> f) => f();

                                     private static int Add(int left, int right)
                                     {
                                         return left + right;
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Func<int, string> Handler { get; set; }
                                 }
                                 """";

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that the fix converts only the body of a local function and keeps the spacing of its signature, and of
    /// the containing method and its other statements
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyFixKeepsTheSpacingOfTheSignature()
    {
        const string testData = """
                                class C
                                {
                                    int  Run( int a )
                                    {
                                        int  x = a;

                                        return Local(x);

                                        int  Local( int  v ) {|RH3208:=> v + 1|};
                                    }
                                }
                                """;

        const string resultData = """
                                  class C
                                  {
                                      int  Run( int a )
                                      {
                                          int  x = a;

                                          return Local(x);

                                          int  Local( int  v )
                                          {
                                              return v + 1;
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix of an <c>async</c> local function keeps the spacing of its signature
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    public async Task VerifyFixKeepsTheSpacingOfTheSignatureOfAnAsyncLocalFunction()
    {
        const string testData = """
                                using System.Threading.Tasks;

                                class C
                                {
                                    async Task<int> Run()
                                    {
                                        return await Local();

                                        async  Task<int>  Local( ) {|RH3208:=> await Task.FromResult(1)|};
                                    }
                                }
                                """;

        const string resultData = """
                                  using System.Threading.Tasks;

                                  class C
                                  {
                                      async Task<int> Run()
                                      {
                                          return await Local();

                                          async  Task<int>  Local( )
                                          {
                                              return await Task.FromResult(1);
                                          }
                                      }
                                  }
                                  """;

        await Verify(testData, resultData);
    }

    /// <summary>
    /// Verifies that the fix, which lays out its result through the formatter, is not offered in a file with a syntax error,
    /// while the diagnostic is still reported, and that it is offered once the syntax error is gone
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-011")]
    public async Task NoFixIsOfferedInAFileWithASyntaxError()
    {
        const string source = """
                              internal class RH3208
                              {
                                  public int Calculate(int value)
                                  {
                                      int Double(int x) => x * 2;
                                      int Triple(int x) => x * 3;
                                      return Double(value) + Triple(value);
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(source);
    }

    /// <summary>
    /// Verifies the change example: a comment behind the signature of a local function in front of the arrow withholds the fix,
    /// because the formatter refuses the local function it would format, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    [Requirement("SHARED-FIX-010")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentInFrontOfTheArrow(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M()
                                  {
                                      int Local() // c
                                          {|RH3208:=> 1|};

                                      Local();
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies an expression-bodied local function inside an interpolation of a non-verbatim interpolated string is reported
    /// and offers no code fix when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-004")]
    public async Task LocalFunctionInsideANonVerbatimInterpolationOffersNoFixBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { int L() {|RH3208:=> 1|}; return L(); })} b";
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, LanguageVersion.CSharp10);
    }

    /// <summary>
    /// Verifies an expression-bodied local function inside a verbatim interpolated string that stands in an interpolation of a
    /// non-verbatim one is reported and offers no code fix when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-004")]
    public async Task LocalFunctionInsideANonVerbatimInterpolationBehindAVerbatimOneOffersNoFixBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"x {$@"a {F(() => { int L() {|RH3208:=> 1|}; return L(); })} b"} y";
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode, LanguageVersion.CSharp10);
    }

    /// <summary>
    /// Verifies an expression-bodied local function inside an interpolation of a non-verbatim interpolated string is converted
    /// to a block body when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-004")]
    public async Task LocalFunctionInsideANonVerbatimInterpolationIsFixedFromCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { int L() {|RH3208:=> 1|}; return L(); })} b";
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string M() => $"a {F(() => { int L()
                                                                  {
                                                                      return 1;
                                                                  } return L(); })} b";
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies an expression-bodied local function inside an interpolation of a verbatim interpolated string is converted to a
    /// block body when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-004")]
    public async Task LocalFunctionInsideAVerbatimInterpolationIsFixedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $@"a {F(() => { int L() {|RH3208:=> 1|}; return L(); })} b";
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string M() => $@"a {F(() => { int L()
                                                                   {
                                                                       return 1;
                                                                   } return L(); })} b";
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies an expression-bodied local function that only contains an interpolated string is converted to a block body
    /// when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-004")]
    public async Task LocalFunctionHoldingAnInterpolatedStringIsFixedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    int M()
                                    {
                                        int L() {|RH3208:=> $"{1}".Length|};

                                        return L();
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     int M()
                                     {
                                         int L()
                                         {
                                             return $"{1}".Length;
                                         }

                                         return L();
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies Fix All converts the local function outside every interpolation and leaves the one inside an interpolation of
    /// a non-verbatim interpolated string reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-004")]
    public async Task FixAllLeavesTheLocalFunctionInsideANonVerbatimInterpolationBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { int L() {|RH3208:=> 1|}; return L(); })} b";

                                    int N()
                                    {
                                        int L() {|RH3208:=> 1|};

                                        return L();
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     string M() => $"a {F(() => { int L() {|RH3208:=> 1|}; return L(); })} b";

                                     int N()
                                     {
                                         int L()
                                         {
                                             return 1;
                                         }

                                         return L();
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10));

                         // The diagnostic whose fix is withheld stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                     });
    }

    /// <summary>
    /// Verifies that a <c>#pragma warning</c> directive inside the expression body of a local function whose restore stands behind the
    /// member would have the new closing brace between the two, so no fix is offered and the diagnostic stays
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-005")]
    public async Task NoFixIsOfferedForAPragmaWarningPairSplitByTheClosingBrace()
    {
        const string source = """
                              class C
                              {
                                  static int Foo(int a, int b)
                                  {
                                      return a + b;
                                  }

                                  int N()
                                  {
                                      return L();

                                      int L() {|RH3208:=> Foo(1,
                              #pragma warning disable CS0618
                                          2)|};
                              #pragma warning restore CS0618
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies that a comment between the expression and the semicolon of a local function withholds the fix, because the
    /// formatter refuses a comment in front of the semicolon of a statement, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-001")]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentInFrontOfTheSemicolon(string endOfLine)
    {
        const string source = """
                              internal class RH3208
                              {
                                  public int Calculate()
                                  {
                                      return Double(1);

                                      int Double(int x) {|RH3208:=> x * 2|} /* c */;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix lays out the converted local function as the formatter does, so a switch section in a lambda
    /// of its body, behind a section that ends with a closing brace, gets the blank line in front of it, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BODY-003")]
    [Requirement("FMT-BLANK-025")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixSeparatesSwitchSectionBehindClosingBraceInLambdaOfLocalFunction(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        void L(int x) {|#0:=> Run(() =>
                                        {
                                            switch (x)
                                            {
                                                case 1:
                                                    {
                                                        x++;

                                                        break;
                                                    }
                                                default:
                                                    {
                                                        x--;

                                                        break;
                                                    }
                                            }
                                        })|};

                                        L(1);
                                    }

                                    void Run(Action a)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         void L(int x)
                                         {
                                             Run(() =>
                                                 {
                                                     switch (x)
                                                     {
                                                         case 1:
                                                             {
                                                                 x++;

                                                                 break;
                                                             }

                                                         default:
                                                             {
                                                                 x--;

                                                                 break;
                                                             }
                                                     }
                                                 });
                                         }

                                         L(1);
                                     }

                                     void Run(Action a)
                                     {
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that no code fix is offered when a comment stands on the line in front of the label of the local function inside
    /// an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3208-003")]
    public async Task FixIsWithheldForACommentInFrontOfTheLabelInsideAnInterpolatedString()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"""
                                        {F(() =>
                                        {
                                            /* a */ L: int G() {|RH3208:=> 1|};

                                            return G();
                                        })}
                                        """;
                                }
                                """";

        await VerifyNoCodeFixIsOffered(testCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                internal class RH3208
                                {
                                    public int Calculate(int value)
                                    {
                                        int Double(int x) {|#0:=> x * 2|};
                                        int Triple(int x) {|#1:=> x * 3|};
                                        return Double(value) + Triple(value);
                                    }
                                }
                                """;

        const string resultData = """
                                  internal class RH3208
                                  {
                                      public int Calculate(int value)
                                      {
                                          int Double(int x)
                                          {
                                              return x * 2;
                                          }

                                          int Triple(int x)
                                          {
                                              return x * 3;
                                          }

                                          return Double(value) + Triple(value);
                                      }
                                  }
                                  """;

        // Verifies two adjacent expression-bodied local functions are fixed and separated from each other and from the
        // following statement in one Fix All iteration
        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}