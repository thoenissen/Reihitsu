using System;
using System.Text;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Design;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Design;

/// <summary>
/// Test methods for <see cref="RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer"/> on the initializers of
/// fields, properties, and events
/// </summary>
[TestClass]
public class RH2009MethodsShouldNotExceedTheComplexityLimitInitializerTests : AnalyzerTestsBase<RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer>
{
    #region Constants

    /// <summary>
    /// Fourth example of RH2009-007: two variables of one declaration, <c>Up</c> and <c>Down</c>, whose lambdas each
    /// nest three <c>if</c> statements one level deeper — 2, 3, and 4 — so each has a cognitive complexity of 9
    /// </summary>
    private const string UpDownExample = """
                                         using System;

                                         class C
                                         {
                                             private static readonly Func<int, int> {|#0:Up|} = value =>
                                                                                    {
                                                                                        if (value > 0)
                                                                                        {
                                                                                            if (value > 1)
                                                                                            {
                                                                                                if (value > 2)
                                                                                                {
                                                                                                    return 3;
                                                                                                }
                                                                                            }
                                                                                        }

                                                                                        return 0;
                                                                                    },
                                                                                    {|#1:Down|} = value =>
                                                                                    {
                                                                                        if (value < 0)
                                                                                        {
                                                                                            if (value < -1)
                                                                                            {
                                                                                                if (value < -2)
                                                                                                {
                                                                                                    return -3;
                                                                                                }
                                                                                            }
                                                                                        }

                                                                                        return 0;
                                                                                    };
                                         }
                                         """;

    /// <summary>
    /// Last example of RH2009-007: the lambda of <c>Factorial</c> invokes the delegate the field holds, which is not
    /// recursion, so <c>Factorial</c> has a cognitive complexity of 5 — <c>if</c> 2, <c>if</c> 3
    /// </summary>
    private const string FactorialExample = """
                                            using System;

                                            class C
                                            {
                                                private static readonly Func<int, int> {|#0:Factorial|} = value =>
                                                {
                                                    if (value > 1)
                                                    {
                                                        if (value > 2)
                                                        {
                                                            return value * Factorial(value - 1);
                                                        }

                                                        return 2;
                                                    }

                                                    return 1;
                                                };
                                            }
                                            """;

    /// <summary>
    /// A field whose initializer's lambda holds an <c>if</c> (2) with a nested <c>if</c> (3) that only a build which
    /// defines <c>FEATURE</c> compiles
    /// </summary>
    private const string InitializerDirectiveExample = """
                                                       using System;

                                                       class C
                                                       {
                                                           private static readonly Func<int, int> {|#0:Compute|} = value =>
                                                           {
                                                               if (value > 0)
                                                               {
                                                       #if FEATURE
                                                                   if (value > 1)
                                                                   {
                                                                       return 2;
                                                                   }
                                                       #endif
                                                                   return 1;
                                                               }

                                                               return 0;
                                                           };
                                                       }
                                                       """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies the first example of RH2009-007: without a configuration file, the field <c>Score</c> is judged by its
    /// initializer, whose lambda's structures lie one level deeper, and is reported with 21 against the default of 15
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    [Requirement("RH2009-006")]
    public async Task FieldInitializerLambdaIsReportedOnTheFieldAgainstTheDefaultLimit()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  private static readonly Func<int[], int> {|#0:Score|} = values =>
                                  {
                                      int total = 0;

                                      foreach (var value in values)
                                      {
                                          if (value > 0)
                                          {
                                              if (value % 2 == 0)
                                              {
                                                  for (int i = 0; i < value; i++)
                                                  {
                                                      if (i % 3 == 0)
                                                      {
                                                          total += i;
                                                      }
                                                      else if (i % 5 == 0)
                                                      {
                                                          total -= i;
                                                      }
                                                  }
                                              }
                                          }
                                      }

                                      return total;
                                  };
                              }
                              """;

        await VerifyComplexity(source, null, Complexity(0, 21, 15));
    }

    /// <summary>
    /// Verifies the second example of RH2009-007: the <c>const</c> field <c>Mode</c> (3), the property <c>Next</c> (5),
    /// and the event <c>Changed</c> (5) are judged by their initializers and reported, while <c>_start</c> (1, no
    /// nesting increment) is not, and <c>_count</c> and <c>Total</c>, which have no initializer, are not judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    [Requirement("RH2009-006")]
    [Requirement("RH2009-004")]
    public async Task ConstFieldPropertyAndEventAreJudgedByTheirInitializers()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  private const bool Strict = true;

                                  private const bool Upper = false;

                                  private const int {|#0:Mode|} = Strict ? (Upper ? 2 : 1) : 0;

                                  private int _count;

                                  private int _start = Strict ? 1 : 0;

                                  public Func<int, int> {|#1:Next|} { get; } = value =>
                                  {
                                      if (value > 0)
                                      {
                                          if (value > 1)
                                          {
                                              return value - 1;
                                          }
                                      }

                                      return 0;
                                  };

                                  public int Total { get; set; }

                                  public event Action<int> {|#2:Changed|} = value =>
                                  {
                                      foreach (var digit in value.ToString())
                                      {
                                          if (digit == '0')
                                          {
                                              Console.WriteLine(value);
                                          }
                                      }
                                  };
                              }
                              """;

        await VerifyComplexity(source, Limit(2), Complexity(0, 3, 2), Complexity(1, 5, 2), Complexity(2, 5, 2));
    }

    /// <summary>
    /// Verifies the third example of RH2009-007: both lambdas of one initializer count toward the field
    /// <c>Handlers</c>, 9 each, which is reported with 18 against the default of 15
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    public async Task EveryLambdaOfOneInitializerCountsTowardItsMember()
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  private static readonly Dictionary<int, Func<int, int>> {|#0:Handlers|} = new()
                                  {
                                      [1] = value =>
                                      {
                                          if (value > 0)
                                          {
                                              if (value > 1)
                                              {
                                                  if (value > 2)
                                                  {
                                                      return 3;
                                                  }
                                              }
                                          }

                                          return 0;
                                      },
                                      [2] = value =>
                                      {
                                          if (value < 0)
                                          {
                                              if (value < -1)
                                              {
                                                  if (value < -2)
                                                  {
                                                      return -3;
                                                  }
                                              }
                                          }

                                          return 0;
                                      },
                                  };
                              }
                              """;

        await VerifyComplexity(source, null, Complexity(0, 18, 15));
    }

    /// <summary>
    /// Verifies the fourth example of RH2009-007: the two variables <c>Up</c> and <c>Down</c> of one declaration, 9
    /// each, are not summed and are not reported against the default of 15
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    public async Task VariablesOfOneDeclarationAreNotSummed()
    {
        await VerifyComplexity(Unmarked(UpDownExample), null);
    }

    /// <summary>
    /// Verifies that the two variables <c>Up</c> and <c>Down</c> of one declaration are reported each on its own
    /// identifier with its own complexity of 9 once the limit is below it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    [Requirement("RH2009-006")]
    public async Task VariablesOfOneDeclarationAreReportedEachWithItsOwnComplexity()
    {
        await VerifyComplexity(UpDownExample, Limit(8), Complexity(0, 9, 8), Complexity(1, 9, 8));
    }

    /// <summary>
    /// Verifies the prose of the fourth example of RH2009-007: <c>Up</c> and <c>Down</c> written as two separate
    /// declarations are not reported against the default of 15 either
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    public async Task SeparateDeclarationsAreNotSummed()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  private static readonly Func<int, int> Up = value =>
                                  {
                                      if (value > 0)
                                      {
                                          if (value > 1)
                                          {
                                              if (value > 2)
                                              {
                                                  return 3;
                                              }
                                          }
                                      }

                                      return 0;
                                  };

                                  private static readonly Func<int, int> Down = value =>
                                  {
                                      if (value < 0)
                                      {
                                          if (value < -1)
                                          {
                                              if (value < -2)
                                              {
                                                  return -3;
                                              }
                                          }
                                      }

                                      return 0;
                                  };
                              }
                              """;

        await VerifyComplexity(source, null);
    }

    /// <summary>
    /// Verifies the fifth example of RH2009-007: <c>Clamp</c> (5) is reported, while <c>Sign</c> of the same
    /// declaration (4), whose only nesting comes from the lambda, is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    [Requirement("RH2009-004")]
    public async Task VariablesOfOneDeclarationAreJudgedOneByOne()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  private static readonly Func<int, int> {|#0:Clamp|} = value =>
                                                                         {
                                                                             if (value > 0)
                                                                             {
                                                                                 if (value > 10)
                                                                                 {
                                                                                     return 10;
                                                                                 }
                                                                             }

                                                                             return 0;
                                                                         },
                                                                         Sign = value =>
                                                                         {
                                                                             if (value > 0)
                                                                             {
                                                                                 return 1;
                                                                             }

                                                                             if (value < 0)
                                                                             {
                                                                                 return -1;
                                                                             }

                                                                             return 0;
                                                                         };
                              }
                              """;

        await VerifyComplexity(source, Limit(1), Complexity(0, 5, 1));
    }

    /// <summary>
    /// Verifies that of three variables of one declaration — the first without an initializer, the middle one with a
    /// nesting lambda, the last with a flat lambda — only the middle one is judged above the limit and reported, on
    /// its own identifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    [Requirement("RH2009-006")]
    public async Task OnlyTheMiddleVariableAboveTheLimitIsReported()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  private static Func<int, int> First,
                                                                 {|#0:Second|} = value =>
                                                                 {
                                                                     if (value > 0)
                                                                     {
                                                                         if (value > 1)
                                                                         {
                                                                             return 2;
                                                                         }
                                                                     }

                                                                     return 0;
                                                                 },
                                                                 Third = value => value;
                              }
                              """;

        await VerifyComplexity(source, Limit(1), Complexity(0, 5, 1));
    }

    /// <summary>
    /// Verifies that an event field declaration with two variables is judged per variable: the first, with a nesting
    /// lambda, is reported with 5 on its own identifier, and the second, with an empty lambda, is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    [Requirement("RH2009-006")]
    public async Task EventFieldWithSeveralVariablesIsJudgedPerVariable()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  public event Action<int> {|#0:Added|} = value =>
                                                           {
                                                               if (value > 0)
                                                               {
                                                                   if (value > 1)
                                                                   {
                                                                       Console.WriteLine(value);
                                                                   }
                                                               }
                                                           },
                                                           Removed = value => { };
                              }
                              """;

        await VerifyComplexity(source, Limit(1), Complexity(0, 5, 1));
    }

    /// <summary>
    /// Verifies the sixth example of RH2009-007: the property <c>Level</c> is judged by its initializer (3) and its
    /// <c>get</c> accessor by its own body (3), each reported on its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    [Requirement("RH2009-002")]
    public async Task PropertyWithInitializerAndAccessorBodiesIsJudgedByEach()
    {
        const string source = """
                              class C
                              {
                                  private const int Default = 2;

                                  public int {|#0:Level|}
                                  {
                                      {|#1:get|} => field > 0 ? (field > 1 ? 2 : 1) : 0;
                                      set => field = value;
                                  } = Default > 0 ? (Default > 1 ? 2 : 1) : 0;
                              }
                              """;

        await VerifyComplexity(source, Limit(2), Complexity(0, 3, 2), Complexity(1, 3, 2));
    }

    /// <summary>
    /// Verifies the seventh example of RH2009-007: the local function <c>Digits</c> in the initializer's lambda is
    /// judged on its own (3) and does not count toward the field <c>Count</c> (0)
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    [Requirement("RH2009-005")]
    public async Task LocalFunctionInInitializerLambdaDoesNotCountTowardTheField()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  private static readonly Func<int, int> Count = value =>
                                  {
                                      return Digits(value);

                                      int {|#0:Digits|}(int input)
                                      {
                                          foreach (var digit in input.ToString())
                                          {
                                              if (digit == '0')
                                              {
                                                  return 0;
                                              }
                                          }

                                          return input;
                                      }
                                  };
                              }
                              """;

        await VerifyComplexity(source, Limit(2), Complexity(0, 3, 2));
    }

    /// <summary>
    /// Verifies the last example of RH2009-007: invoking the delegate the field <c>Factorial</c> holds is not
    /// recursion, so its complexity of 5 is not reported against a limit of 5
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    public async Task InvokingTheDelegateTheFieldHoldsIsNotRecursion()
    {
        await VerifyComplexity(Unmarked(FactorialExample), Limit(5));
    }

    /// <summary>
    /// Verifies the last example of RH2009-007 against a limit of 4: <c>Factorial</c> is reported with 5
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    public async Task FieldWithoutRecursionIsReportedBelowItsComplexity()
    {
        await VerifyComplexity(FactorialExample, Limit(4), Complexity(0, 5, 4));
    }

    /// <summary>
    /// Verifies that a lambda nested in an argument, in the true branch of a conditional expression, or in another
    /// lambda of an initializer is scored as the same expression is scored as a property's expression body
    /// </summary>
    /// <param name="separator">Separator between the member and the expression: <c>=</c> for a field initializer, <c>=&gt;</c> for an expression-bodied property</param>
    /// <param name="type">Type of the member</param>
    /// <param name="expression">Initializer or expression body</param>
    /// <param name="complexity">Expected cognitive complexity</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    [Requirement("RH2009-005")]
    [DataRow("=", "Func<int, int>", "Wrap(value => { if (value > 0) { if (value > 1) { return 2; } } return 0; })", 5)]
    [DataRow("=>", "Func<int, int>", "Wrap(value => { if (value > 0) { if (value > 1) { return 2; } } return 0; })", 5)]
    [DataRow("=", "Func<int, int>", "Environment.TickCount > 0 ? value => { if (value > 0) { return 1; } return 0; } : value => 0", 4)]
    [DataRow("=>", "Func<int, int>", "Environment.TickCount > 0 ? value => { if (value > 0) { return 1; } return 0; } : value => 0", 4)]
    [DataRow("=", "Func<int, Func<int, int>>", "a => b => { if (b > a) { if (b > 1) { return 2; } } return 0; }", 7)]
    [DataRow("=>", "Func<int, Func<int, int>>", "a => b => { if (b > a) { if (b > 1) { return 2; } } return 0; }", 7)]
    public async Task NestedInitializerLambdaIsScoredLikeAnExpressionBody(string separator, string type, string expression, int complexity)
    {
        var source = $$"""
                       using System;

                       class C
                       {
                           public static {{type}} {|#0:F|} {{separator}} {{expression}};

                           private static Func<int, int> Wrap(Func<int, int> function) => function;
                       }
                       """;

        await VerifyComplexity(source, Limit(1), Complexity(0, complexity, 1));
    }

    /// <summary>
    /// Verifies that the initializer of an explicit interface implementation of a property is judged and reported on
    /// the property's identifier, not on the interface name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    [Requirement("RH2009-006")]
    public async Task ExplicitInterfacePropertyInitializerIsReportedOnItsIdentifier()
    {
        const string source = """
                              interface I
                              {
                                  int P { get; }
                              }

                              class C : I
                              {
                                  int I.{|#0:P|} { get; } = true ? (false ? 1 : 2) : 0;
                              }
                              """;

        await VerifyComplexity(source, Limit(1), Complexity(0, 3, 1));
    }

    /// <summary>
    /// Verifies that a partial property is judged once by the initializer on its implementing part, reported on that
    /// part's identifier
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    public async Task PartialPropertyIsJudgedByTheInitializerOfItsImplementingPart()
    {
        const string source = """
                              partial class C
                              {
                                  public partial int P { get; }

                                  public partial int {|#0:P|} { get => field; } = true ? (false ? 1 : 2) : 0;
                              }
                              """;

        await VerifyComplexity(source, Limit(1), Complexity(0, 3, 1));
    }

    /// <summary>
    /// Verifies that the initializers of a static field, a static property, and a static event of an interface are
    /// judged: <c>F</c> (5) and <c>P</c> (3) are reported, the empty lambda of <c>E</c> is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    public async Task StaticInterfaceMemberInitializersAreJudged()
    {
        const string source = """
                              using System;

                              interface I
                              {
                                  static Func<int, int> {|#0:F|} = value => value > 0 ? (value > 1 ? 2 : 1) : 0;

                                  static int {|#1:P|} { get; } = true ? (false ? 1 : 2) : 0;

                                  static event Action E = () => { };
                              }
                              """;

        await VerifyComplexity(source, Limit(1), Complexity(0, 5, 1), Complexity(1, 3, 1));
    }

    /// <summary>
    /// Verifies that the field initializer of a struct (5) and the property initializer of a record (3) are judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    public async Task StructFieldAndRecordPropertyInitializersAreJudged()
    {
        const string source = """
                              using System;

                              struct S
                              {
                                  public S()
                                  {
                                  }

                                  private Func<int, int> {|#0:_compute|} = value => value > 0 ? (value > 1 ? 2 : 1) : 0;
                              }

                              record R(int X)
                              {
                                  public int {|#1:X|} { get; init; } = X > 0 ? (X > 1 ? 2 : 1) : 0;
                              }
                              """;

        await VerifyComplexity(source, Limit(1), Complexity(0, 5, 1), Complexity(1, 3, 1));
    }

    /// <summary>
    /// Verifies both sides of the boundary in one class with a primary constructor: the lambda in the arguments of
    /// its base type is not judged, while the initializer of its field <c>_first</c> (3) is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-007")]
    [Requirement("RH2009-005")]
    public async Task FieldInitializerIsJudgedNextToUnjudgedBaseTypeArguments()
    {
        const string source = """
                              using System;

                              class B
                              {
                                  public B(Func<int, int> compute)
                                  {
                                  }
                              }

                              class D(int start) : B(value => value > start ? (value > 1 ? 2 : 1) : 0)
                              {
                                  private readonly int {|#0:_first|} = start > 0 ? (start > 1 ? 2 : 1) : 0;
                              }
                              """;

        await VerifyComplexity(source, Limit(1), Complexity(0, 3, 1));
    }

    /// <summary>
    /// Verifies that a field with a verbatim identifier is reported on the whole identifier token
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-006")]
    public async Task VerbatimFieldIdentifierIsReportedOnTheWholeToken()
    {
        const string source = """
                              using System;

                              class C
                              {
                                  private static readonly Func<int, int> {|#0:@event|} = value =>
                                  {
                                      if (value > 0)
                                      {
                                          if (value > 1)
                                          {
                                              return 2;
                                          }
                                      }

                                      return 0;
                                  };
                              }
                              """;

        await VerifyComplexity(source, Limit(1), Complexity(0, 5, 1));
    }

    /// <summary>
    /// Verifies that the nested <c>if</c> of an initializer's lambda counts in a build that defines <c>FEATURE</c>,
    /// where the field has a cognitive complexity of 5
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-006")]
    [Requirement("RH2009-007")]
    public async Task IncludedCodeInAnInitializerCounts()
    {
        await VerifyComplexity(InitializerDirectiveExample, Limit(1), DefineSymbols("FEATURE"), Complexity(0, 5, 1));
    }

    /// <summary>
    /// Verifies that code a conditional directive excludes from an initializer's lambda counts as absent: without
    /// <c>FEATURE</c>, the field has 2, whose only nesting comes from the lambda, and is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH2009-006")]
    [Requirement("RH2009-007")]
    public async Task ExcludedCodeInAnInitializerCountsAsAbsent()
    {
        await VerifyComplexity(Unmarked(InitializerDirectiveExample), Limit(1));
    }

    /// <summary>
    /// Verifies that the value of an enum member is not judged
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task EnumMemberValueIsNotJudged()
    {
        const string source = """
                              enum E
                              {
                                  A = true ? (false ? 1 : 2) : 0,
                              }
                              """;

        await VerifyComplexity(source, Limit(1));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates the expected diagnostic at a markup location with the message that states the complexity and the limit
    /// </summary>
    /// <param name="markupKey">Markup key of the location</param>
    /// <param name="complexity">Cognitive complexity of the member's body</param>
    /// <param name="limit">Limit that applies</param>
    /// <returns>Expected diagnostic</returns>
    private static DiagnosticResult Complexity(int markupKey, int complexity, int limit)
    {
        return Diagnostic(RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer.DiagnosticId).WithLocation(markupKey,
                                                                                                            DiagnosticLocationOptions.InterpretAsMarkupKey)
                                                                                              .WithMessage(string.Format(MessageFormat,
                                                                                                                         complexity,
                                                                                                                         limit));
    }

    /// <summary>
    /// Creates the text of a <c>reihitsu.json</c> that sets the complexity limit
    /// </summary>
    /// <param name="limit">Value of <c>design.maximumMethodComplexity</c></param>
    /// <returns>Text of <c>reihitsu.json</c></returns>
    private static string Limit(int limit)
    {
        return $$"""{ "design": { "maximumMethodComplexity": {{limit}} } }""";
    }

    /// <summary>
    /// Verifies the analyzer in a production project with the given configuration file
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="configuration">Text of <c>reihitsu.json</c>, or <see langword="null"/> for no file</param>
    /// <param name="expected">Expected diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyComplexity(string source, string configuration, params DiagnosticResult[] expected)
    {
        await VerifyComplexity(source, configuration, null, expected);
    }

    /// <summary>
    /// Verifies the analyzer with the given configuration file and further configuration of the test
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <param name="configuration">Text of <c>reihitsu.json</c>, or <see langword="null"/> for no file</param>
    /// <param name="onConfigure">Further configuration of the test, or <see langword="null"/> for none</param>
    /// <param name="expected">Expected diagnostics</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyComplexity(string source,
                                               string configuration,
                                               Action<CSharpAnalyzerVerifierTest<RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer>> onConfigure,
                                               params DiagnosticResult[] expected)
    {
        await Verify(source,
                     test =>
                     {
                         if (configuration != null)
                         {
                             test.TestState.AdditionalFiles.Add(("reihitsu.json", configuration));
                         }

                         onConfigure?.Invoke(test);
                     },
                     expected);
    }

    /// <summary>
    /// Creates a configuration that defines the given preprocessor symbols for the test project
    /// </summary>
    /// <param name="symbols">Preprocessor symbols</param>
    /// <returns>Configuration of the test</returns>
    private static Action<CSharpAnalyzerVerifierTest<RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer>> DefineSymbols(params string[] symbols)
    {
        return test => test.SolutionTransforms.Add((solution,
                                                    projectId) => solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                                                                      ? solution.WithProjectParseOptions(projectId,
                                                                                                         parseOptions.WithPreprocessorSymbols(symbols))
                                                                      : solution);
    }

    /// <summary>
    /// Removes the markup of every location from the source, so no diagnostic is expected there
    /// </summary>
    /// <param name="source">Source with markup</param>
    /// <returns>Source without markup</returns>
    private static string Unmarked(string source)
    {
        var builder = new StringBuilder(source);

        for (var key = 0; key < 10; key++)
        {
            builder.Replace($"{{|#{key}:", string.Empty);
        }

        return builder.Replace("|}", string.Empty).ToString();
    }

    #endregion // Methods
}