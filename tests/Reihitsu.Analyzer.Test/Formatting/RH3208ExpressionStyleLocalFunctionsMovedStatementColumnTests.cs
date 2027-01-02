using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedCodeFixProvider"/> on the column of the
/// statement the fix moves out from behind a comment that holds every line break: one level below the line on which the
/// statement's block or switch section opens, inside an object initializer and in a switch section
/// </summary>
[TestClass]
public class RH3208ExpressionStyleLocalFunctionsMovedStatementColumnTests : BatchCodeFixTestsBase<RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer, RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that inside an object initializer, the statement behind a comment that holds every line break, on the
    /// continuation line of a multi-line case label in the column of the label, moves one level below the line on which the
    /// label starts, although no other statement of the section starts its own line, in an interpolated string that spans
    /// lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementBehindCommentOnLabelContinuationLineAtLabelColumnTakesColumnBelowLabelLine()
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
                                                    b */ M(); return 0;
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

                                                         M(); return 0;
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
    /// Verifies that inside an object initializer, the statement behind a comment that holds every line break, on the
    /// continuation line of a multi-line case label indented deeper than the label, moves one level below the line on which the
    /// label starts, although no other statement of the section starts its own line, in an interpolated string that spans
    /// lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementBehindCommentOnLabelContinuationLineDeeperThanLabelTakesColumnBelowLabelLine()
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
                                                        b */ M(); return 0;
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

                                                         M(); return 0;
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
    /// Verifies that inside an object initializer, the statement behind a comment that holds every line break moves one level
    /// below the line of its block's opening brace when the local function in front of it starts on the last line of a
    /// multi-line comment, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementBehindCommentTakesColumnBelowOpeningBraceWhenLocalFunctionStartsOnLastLineOfMultiLineCommentInsideObjectInitializer()
    {
        const string testCode = """"
                                internal class RH3208
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value => $"""
                                            {N(() =>
                                            {
                                                var a = value; /* x
                                                        y */ int M() {|RH3208:=> 1|}; /* a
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
                                                 var a = value; /* x
                                                         y */ int M()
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
    /// below the line of its block's opening brace when the local function in front of it starts on the line of an earlier
    /// statement's wrapped argument, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementBehindCommentTakesColumnBelowOpeningBraceWhenLocalFunctionStartsOnWrappedArgumentLineInsideObjectInitializer()
    {
        const string testCode = """"
                                internal class RH3208
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value => $"""
                                            {N(() =>
                                            {
                                                var a = Add(value,
                                                            1); int M() {|RH3208:=> 1|}; /* a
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
                                                 var a = Add(value,
                                                             1); int M()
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
    /// below the line of its block's opening brace when the local function in front of it starts on the line of an earlier if
    /// statement's unbraced embedded statement, in an interpolated string that spans lines, where RH5104 does not report the
    /// comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementBehindCommentTakesColumnBelowOpeningBraceWhenLocalFunctionStartsOnLineOfNestedUnbracedStatementInsideObjectInitializer()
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
                                                if (a > 2)
                                                    a--; int M() {|RH3208:=> 1|}; /* a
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
                                                 if (a > 2)
                                                     a--; int M()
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
    /// below the line on which the case label starts when the local function in front of it starts on the last line of a
    /// multi-line comment behind the label, in an interpolated string that spans lines, where RH5104 does not report the
    /// comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementBehindCommentTakesColumnBelowLabelLineWhenLocalFunctionStartsOnLastLineOfMultiLineCommentInSwitchSectionInsideObjectInitializer()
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
                                                    case 1: /* x
                                                            y */ int M() {|RH3208:=> 1|}; /* a
                                                    b */ M(); return 0;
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
                                                     case 1: /* x
                                                             y */ int M()
                                                                  {
                                                                      return 1;
                                                                  } /* a
                                                     b */

                                                         M(); return 0;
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
    /// Verifies that inside an object initializer, the statement behind a comment that holds every line break moves one level
    /// below the line of its block's opening brace when the local function in front of it starts on the line of an earlier
    /// block statement's closing brace, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementBehindCommentTakesColumnBelowOpeningBraceWhenLocalFunctionStartsOnLineOfClosingBraceOfEarlierBlockInsideObjectInitializer()
    {
        const string testCode = """"
                                internal class RH3208
                                {
                                    private static int N(System.Func<int> f) => f();

                                    private readonly Config _config = new Config
                                    {
                                        Handler = value => $"""
                                            {N(() =>
                                            {
                                                if (value > 2)
                                                {
                                                    value--;
                                                } int M() {|RH3208:=> 1|}; /* a
                                                b */ M();

                                                return 0;
                                            })}
                                            """
                                    };
                                }
                                internal sealed class Config
                                {
                                    public System.Func<int, string> Handler { get; set; }
                                }
                                """";

        const string fixedCode = """"
                                 internal class RH3208
                                 {
                                     private static int N(System.Func<int> f) => f();

                                     private readonly Config _config = new Config
                                     {
                                         Handler = value => $"""
                                             {N(() =>
                                             {
                                                 if (value > 2)
                                                 {
                                                     value--;
                                                 } int M()
                                                   {
                                                       return 1;
                                                   } /* a
                                                 b */

                                                 M();

                                                 return 0;
                                             })}
                                             """
                                     };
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
    /// Verifies the SHARED-AFTERBRACE-002 example: inside an object initializer, in an interpolated string that spans lines,
    /// the local function stands on the continuation line of a wrapped argument list, and the moved statement takes column 20,
    /// one level below the line of its block's opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifySpecExampleStatementBehindCommentTakesColumnBelowOpeningBraceWhenLocalFunctionStartsOnWrappedArgumentLine()
    {
        const string testCode = """"
                                using System;

                                class Holder
                                {
                                    public Func<int, string> F { get; set; }
                                }

                                class C
                                {
                                    static int N(Func<int> f) => f();

                                    Holder Create()
                                    {
                                        return new Holder
                                        {
                                            F = value => $"""
                                                {N(() =>
                                                {
                                                    var a = Add(value,
                                                                1); int M() {|RH3208:=> 1|}; /* a
                                                    b */ M();

                                                    return a;
                                                })}
                                                """,
                                        };
                                    }

                                    static int Add(int left, int right)
                                    {
                                        return left + right;
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 using System;

                                 class Holder
                                 {
                                     public Func<int, string> F { get; set; }
                                 }

                                 class C
                                 {
                                     static int N(Func<int> f) => f();

                                     Holder Create()
                                     {
                                         return new Holder
                                         {
                                             F = value => $"""
                                                 {N(() =>
                                                 {
                                                     var a = Add(value,
                                                                 1); int M()
                                                                     {
                                                                         return 1;
                                                                     } /* a
                                                     b */

                                                     M();

                                                     return a;
                                                 })}
                                                 """,
                                         };
                                     }

                                     static int Add(int left, int right)
                                     {
                                         return left + right;
                                     }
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
    /// Verifies that inside an object initializer, the statements behind the comments on the continuation lines of two
    /// multi-line case labels each move one level below the line on which their section's label starts, whether the
    /// continuation is deeper than the label or in its column, in an interpolated string that spans lines, where RH5104 does
    /// not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementsBehindCommentsOnLabelContinuationLinesTakeColumnBelowTheirLabelLines()
    {
        const string testCode = """"
                                class Holder
                                {
                                    public System.Func<int, string> F { get; set; }
                                }

                                class C
                                {
                                    Holder Create()
                                    {
                                        return new Holder
                                        {
                                            F = value => $"""
                                                {N(() =>
                                                {
                                                    switch (value)
                                                    {
                                                        case 1 when
                                                            Check(value): int One() {|RH3208:=> 1|}; /* a
                                                            b */ One(); return 1;
                                                        case 2 when
                                                        Check(value): int Two() {|RH3208:=> 2|}; /* a
                                                        b */ Two(); return 2;
                                                        default:
                                                            return 0;
                                                    }
                                                })}
                                                """,
                                        };
                                    }

                                    static int N(System.Func<int> f) => f();

                                    static bool Check(int value)
                                    {
                                        return value > 0;
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 class Holder
                                 {
                                     public System.Func<int, string> F { get; set; }
                                 }

                                 class C
                                 {
                                     Holder Create()
                                     {
                                         return new Holder
                                         {
                                             F = value => $"""
                                                 {N(() =>
                                                 {
                                                     switch (value)
                                                     {
                                                         case 1 when
                                                             Check(value): int One()
                                                                           {
                                                                               return 1;
                                                                           } /* a
                                                             b */

                                                             One(); return 1;
                                                         case 2 when
                                                         Check(value): int Two()
                                                                       {
                                                                           return 2;
                                                                       } /* a
                                                         b */

                                                             Two(); return 2;
                                                         default:
                                                             return 0;
                                                     }
                                                 })}
                                                 """,
                                         };
                                     }

                                     static int N(System.Func<int> f) => f();

                                     static bool Check(int value)
                                     {
                                         return value > 0;
                                     }
                                 }
                                 """";

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that when the converted local function stands on the line on which its switch section's label starts, the
    /// statement behind the comment that holds every line break takes the column one level below that line, in an interpolated
    /// string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-AFTERBRACE-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task VerifyStatementBehindCommentTakesColumnBelowLabelLineWhenLocalFunctionStandsOnThatLine()
    {
        const string testCode = """"
                                class C
                                {
                                    static int N(System.Func<int> f) => f();

                                    string M(int a) => $"""
                                        {N(() =>
                                        {
                                            switch (a)
                                            {
                                                case 1: int N() {|RH3208:=> 1|}; /* a
                                                b */ N();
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

                                     string M(int a) => $"""
                                         {N(() =>
                                         {
                                             switch (a)
                                             {
                                                 case 1: int N()
                                                         {
                                                             return 1;
                                                         } /* a
                                                 b */

                                                     N();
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

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """"
                                using System;

                                class C
                                {
                                    static int N(Func<int> f) => f();

                                    string M() => $"""
                                        {N(() =>
                                        {
                                            int N() {|#0:=> 1|}; /* a
                                            b */ N();
                                            int O() {|#1:=> 2|}; /* c
                                            d */ return O();
                                        })}
                                        """;
                                }
                                """";

        const string resultData = """"
                                  using System;

                                  class C
                                  {
                                      static int N(Func<int> f) => f();

                                      string M() => $"""
                                          {N(() =>
                                          {
                                              int N()
                                              {
                                                  return 1;
                                              } /* a
                                              b */

                                              N();
                                              int O()
                                              {
                                                  return 2;
                                              } /* c
                                              d */

                                              return O();
                                          })}
                                          """;
                                  }
                                  """";

        // Two expression-bodied local functions, each followed by a statement behind a comment that holds every line break
        return new FixAllScenario(testData,
                                  resultData,
                                  Diagnostics(RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}