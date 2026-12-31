using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the <c>;</c> that ends a declaration or a directive (FMT-BREAK-009): the line breaks and the blank
/// lines in front of it are removed for every kind of declaration and directive, wherever it stands, and a directive in front of
/// it keeps it below, each under LF and CRLF line endings and on a second pass
/// </summary>
[TestClass]
public class DeclarationSemicolonJoinTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The input of the specification example
    /// </summary>
    private const string SpecExampleInput = """
                                            extern alias Foo
                                                ;
                                            using System
                                                ;

                                            namespace N
                                                ;

                                            abstract class C
                                            {
                                                int _a
                                                    ;

                                                event Action E1
                                                    ;

                                                int Q { get; set; }
                                                    = 5
                                                    ;

                                                int B
                                                {
                                                    [Obsolete]
                                                    get
                                                        ;
                                                    set;
                                                }

                                                public abstract void M()
                                                    ;

                                                public extern C()
                                                    ;

                                                extern ~C()
                                                    ;

                                                public static extern C operator -(C c)
                                                    ;

                                                public static extern implicit operator int(C c)
                                                    ;

                                                public abstract void G<T>()
                                                    where T : class
                                                    ;

                                                public int P => 1
                                                    ;

                                                public int this[int i] => i
                                                    ;

                                                public event Action E2
                                                {
                                                    add => M()
                                                        ;
                                                    remove => M()
                                                        ;
                                                }
                                            }

                                            interface I
                                            {
                                                void N()
                                                    ;
                                            }

                                            partial class D
                                            {
                                                partial void O()
                                                    ;
                                            }

                                            delegate void H()
                                                ;

                                            record R(int X)
                                                ;

                                            record struct S(int Y)
                                                ;

                                            class F : D
                                                ;
                                            """;

    /// <summary>
    /// The output of the specification example
    /// </summary>
    private const string SpecExampleExpected = """
                                               extern alias Foo;

                                               using System;

                                               namespace N;

                                               abstract class C
                                               {
                                                   int _a;

                                                   event Action E1;

                                                   int Q { get; set; } = 5;

                                                   int B
                                                   {
                                                       [Obsolete]
                                                       get;
                                                       set;
                                                   }

                                                   public abstract void M();

                                                   public extern C();

                                                   extern ~C();

                                                   public static extern C operator -(C c);

                                                   public static extern implicit operator int(C c);

                                                   public abstract void G<T>()
                                                       where T : class;

                                                   public int P => 1;

                                                   public int this[int i] => i;

                                                   public event Action E2
                                                   {
                                                       add => M();
                                                       remove => M();
                                                   }
                                               }

                                               interface I
                                               {
                                                   void N();
                                               }

                                               partial class D
                                               {
                                                   partial void O();
                                               }

                                               delegate void H();

                                               record R(int X);

                                               record struct S(int Y);

                                               class F : D;
                                               """;

    /// <summary>
    /// An input whose declarations and directives hold a line break in front of their <c>;</c> in every place
    /// </summary>
    private const string EveryPlaceInput = """
                                           using System
                                               ;
                                           using System.Collections.Generic

                                               ;

                                           namespace N
                                           {
                                               using System.Text
                                                   ;

                                               abstract class C<T>
                                                   where T : class
                                               {
                                                   private int _v

                                                       ;

                                                   public abstract void M(int a,
                                                                          int b)
                                                       ;

                                                   public List<int> L { get; } = new List<int>
                                                                                 {
                                                                                     1
                                                                                 }
                                                       ;

                                                   public int Chain => _v.ToString()
                                                                         .Length
                                                       ;

                                                   public int R { get
                                                       ; set
                                                       ; }

                                                   int S { [Obsolete] get
                                                       ; set; }

                                                   public int this[int i]
                                                   {
                                                       get => i
                                                           ;
                                                       set => _v = value
                                                           ;
                                                   }

                                                   public abstract void G<U>()
                                                       where U : struct
                                                       ;

                                                   class Nested
                                                   {
                                                       public void K()
                                                       {
                                                           Action a = () =>
                                                                      {
                                                                          static extern int X()
                                                                              ;
                                                                      };
                                                       }
                                                   }
                                               }

                                               interface I
                                               {
                                                   int P { get
                                                       ; }

                                                   void N()
                                                       ;
                                               }

                                               struct S
                                                   ;

                                               interface J
                                                   ;

                                               class D<T> : C<T>
                                                   where T : class
                                                   ;
                                           }
                                           """;

    /// <summary>
    /// The output of <see cref="EveryPlaceInput"/>
    /// </summary>
    private const string EveryPlaceExpected = """
                                              using System;
                                              using System.Collections.Generic;

                                              namespace N
                                              {
                                                  using System.Text;

                                                  abstract class C<T>
                                                      where T : class
                                                  {
                                                      private int _v;

                                                      public abstract void M(int a,
                                                                             int b);

                                                      public List<int> L { get; } = new List<int>
                                                                                    {
                                                                                        1
                                                                                    };

                                                      public int Chain => _v.ToString()
                                                                            .Length;

                                                      public int R { get; set; }

                                                      int S { [Obsolete] get; set; }

                                                      public int this[int i]
                                                      {
                                                          get => i;
                                                          set => _v = value;
                                                      }

                                                      public abstract void G<U>()
                                                          where U : struct;

                                                      class Nested
                                                      {
                                                          public void K()
                                                          {
                                                              Action a = () =>
                                                                         {
                                                                             static extern int X();
                                                                         };
                                                          }
                                                      }
                                                  }

                                                  interface I
                                                  {
                                                      int P { get; }

                                                      void N();
                                                  }

                                                  struct S;

                                                  interface J;

                                                  class D<T> : C<T>
                                                      where T : class;
                                              }
                                              """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: the <c>;</c> of every kind of declaration and directive joins the line of the code in
    /// front of it
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-009")]
    public void SpecExampleDeclarationAndDirectiveSemicolonsJoin()
    {
        // Act & Assert
        AssertRuleResult(SpecExampleInput, SpecExampleExpected);
    }

    /// <summary>
    /// Verifies the specification example of the other side: a conditional group or a <c>#pragma</c> pair that closes in front of
    /// a member's <c>;</c> keeps the <c>;</c> below the directive, and the <c>;</c> behind a type's closing brace is removed
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-009")]
    [Requirement("FMT-BREAK-001")]
    [Requirement("FMT-STRUCT-031")]
    public void SpecExampleDirectiveInFrontOfTheSemicolonKeepsItBelow()
    {
        // Arrange
        const string input = """
                             abstract class C
                             {
                                 public abstract void M()
                             #if DEBUG
                                     ;
                             #else
                                     ;
                             #endif

                                 public abstract void N()
                             #pragma warning disable CS0618
                                     ;
                             #pragma warning restore CS0618
                             }

                             class D
                             {
                                 int _x;
                             }
                             ;
                             """;
        const string expected = """
                                abstract class C
                                {
                                    public abstract void M()
                                #if DEBUG
                                        ;
                                #else
                                        ;
                                #endif

                                    public abstract void N()
                                #pragma warning disable CS0618
                                        ;
                                #pragma warning restore CS0618
                                }

                                class D
                                {
                                    int _x;
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>;</c> joins whatever token stands in front of it and wherever the declaration stands: behind a blank
    /// line, a wrapped parameter list, a multi-line initializer, a chain, a constraint clause, and a base list, inside a
    /// block-scoped namespace, a nested type, and an interface, for the accessors of a one-line and a multi-line accessor list, an
    /// attributed accessor included, and for a local function without a body inside a lambda
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-009")]
    [Requirement("FMT-BREAK-024")]
    [Requirement("FMT-BREAK-051")]
    public void SemicolonJoinsWhateverStandsInFrontOfIt()
    {
        // Act & Assert
        AssertRuleResult(EveryPlaceInput, EveryPlaceExpected);
    }

    /// <summary>
    /// Verifies that the <c>;</c> behind the expression body of an <c>async</c> method of an unknown task type, which the formatter
    /// keeps (FMT-STRUCT-025), joins the line of the code in front of it: behind an alias of a task type and of a task type with a
    /// result, across a blank line, behind an expression over several lines, behind a custom task-like type, and behind an arrow
    /// that starts its line below a constraint clause
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-009")]
    [Requirement("FMT-STRUCT-025")]
    public void SemicolonBehindTheKeptExpressionBodyOfAnAsyncMethodOfAnUnknownTaskTypeJoins()
    {
        // Arrange
        const string input = """
                             using T = System.Threading.Tasks.Task;
                             using V = System.Threading.Tasks.ValueTask<int>;

                             class C
                             {
                                 async T RunAsync() => await T.Delay(1)
                                     ;

                                 async V GetAsync() => await Compute()

                                     ;

                                 async MyTask StartAsync() => await Prepare(1,
                                                                            2)
                                     ;

                                 async T GoAsync<U>()
                                     where U : class
                                     => await T.Delay(1)
                                     ;
                             }
                             """;
        const string expected = """
                                using T = System.Threading.Tasks.Task;
                                using V = System.Threading.Tasks.ValueTask<int>;

                                class C
                                {
                                    async T RunAsync() => await T.Delay(1);

                                    async V GetAsync() => await Compute();

                                    async MyTask StartAsync() => await Prepare(1,
                                                                               2);

                                    async T GoAsync<U>()
                                        where U : class
                                        => await T.Delay(1);
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that the <c>;</c> behind the expression body of a method, a constructor, a finalizer, an operator, and a conversion
    /// operator that the formatter keeps because a conditional directive in the span from the arrow to the <c>;</c> has its partner
    /// outside that span (FMT-STRUCT-007) joins the line of the code in front of it where no directive stands in the gap
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-009")]
    [Requirement("FMT-STRUCT-007")]
    public void SemicolonBehindAnExpressionBodyKeptForAConditionalGroupJoins()
    {
        // Arrange
        const string input = """
                             class C
                             {
                                 int _x;

                                 int M() => 1
                             #if DEBUG
                                     ;
                             #else
                                            + 2
                                     ;
                             #endif

                                 C() => _x = 1
                             #if DEBUG
                                     ;
                             #else
                                             + 2
                                     ;
                             #endif

                                 ~C() => _x = 1
                             #if DEBUG
                                     ;
                             #else
                                              + 2
                                     ;
                             #endif

                                 public static int operator +(C a, C b) => 1
                             #if DEBUG
                                     ;
                             #else
                                                                           + 2
                                     ;
                             #endif

                                 public static explicit operator int(C c) => 1
                             #if DEBUG
                                     ;
                             #else
                                                                             + 2
                                     ;
                             #endif
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;

                                    int M() => 1
                                #if DEBUG
                                        ;
                                #else
                                               + 2;
                                #endif

                                    C() => _x = 1
                                #if DEBUG
                                        ;
                                #else
                                                + 2;
                                #endif

                                    ~C() => _x = 1
                                #if DEBUG
                                        ;
                                #else
                                                 + 2;
                                #endif

                                    public static int operator +(C a, C b) => 1
                                #if DEBUG
                                        ;
                                #else
                                                                              + 2;
                                #endif

                                    public static explicit operator int(C c) => 1
                                #if DEBUG
                                        ;
                                #else
                                                                                + 2;
                                #endif
                                }
                                """;

        // Act & Assert
        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the other side for a kept expression body: a conditional group that closes in front of the <c>;</c> of an
    /// <c>async</c> method of an unknown task type is supported, the join is refused across it, and the <c>;</c> keeps its line
    /// below the directive
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-009")]
    [Requirement("FMT-BREAK-001")]
    public void DirectiveInFrontOfTheSemicolonOfAKeptExpressionBodyKeepsItBelow()
    {
        // Arrange
        const string input = """
                             using T = System.Threading.Tasks.Task;

                             class C
                             {
                                 async T WaitAsync() => await T.Delay(1)
                             #if DEBUG
                                     .ConfigureAwait(false)
                             #endif
                                     ;
                             }
                             """;

        // Act & Assert
        AssertRuleResult(input);
    }

    #endregion // Methods
}