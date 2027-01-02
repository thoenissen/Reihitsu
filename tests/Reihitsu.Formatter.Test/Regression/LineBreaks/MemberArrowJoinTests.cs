using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Formatter.Test.Helpers;

namespace Reihitsu.Formatter.Test.Regression.LineBreaks;

/// <summary>
/// Full-pipeline tests for the arrow of an expression-bodied method, local function, constructor, finalizer, operator, and
/// conversion operator whose expression body the formatter keeps (FMT-BREAK-026): the start of the expression joins the line of
/// the <c>=&gt;</c>, and the <c>=&gt;</c> starts a line of its own behind a constraint clause or a constructor initializer and
/// joins the line of the token in front of it otherwise, each under LF and CRLF line endings and on a second pass
/// </summary>
[TestClass]
public class MemberArrowJoinTests : FormatterTestsBase
{
    #region Constants

    /// <summary>
    /// The input of the specification example of a head that spans lines
    /// </summary>
    private const string HeadThatSpansLinesInput = """
                                                   using T = System.Threading.Tasks.Task;

                                                   class B
                                                   {
                                                       protected B(int x)
                                                       {
                                                       }
                                                   }

                                                   class C : B
                                                   {
                                                       int _x;

                                                       C(int x)
                                                           : base(x)
                                                       {
                                                           _x = x;
                                                       }

                                                       async T RunAsync<U>(U u) where U : class => await T.Delay(1);

                                                       async T StartAsync<U>(U u)
                                                           where U : class

                                                           =>
                                                           await T.Delay(1);

                                                       async T GoAsync(int a,
                                                                       int b)
                                                           => await T.Delay(a + b);

                                                       void M()
                                                       {
                                                           async T LocalAsync<U>(U u) where U : class
                                                               => await T.Delay(1);
                                                       }

                                                   #if DEBUG
                                                       C()
                                                           : this(1)
                                                           => _x = 1
                                                   #else
                                                       C() : this(0) =>
                                                           _x = 0
                                                   #endif
                                                           ;

                                                   #if DEBUG
                                                       C(string s)
                                                           : base(1)
                                                           => _x = 1
                                                   #else
                                                       C(string s)
                                                           : base(0) => _x = 0
                                                   #endif
                                                           ;
                                                   }
                                                   """;

    /// <summary>
    /// The formatted output of the specification example of a head that spans lines
    /// </summary>
    private const string HeadThatSpansLinesExpected = """
                                                      using T = System.Threading.Tasks.Task;

                                                      class B
                                                      {
                                                          protected B(int x)
                                                          {
                                                          }
                                                      }

                                                      class C : B
                                                      {
                                                          int _x;

                                                          C(int x)
                                                              : base(x)
                                                          {
                                                              _x = x;
                                                          }

                                                          async T RunAsync<U>(U u)
                                                              where U : class
                                                              => await T.Delay(1);

                                                          async T StartAsync<U>(U u)
                                                              where U : class
                                                              => await T.Delay(1);

                                                          async T GoAsync(int a,
                                                                          int b) => await T.Delay(a + b);

                                                          void M()
                                                          {
                                                              async T LocalAsync<U>(U u)
                                                                  where U : class
                                                                  => await T.Delay(1);
                                                          }

                                                      #if DEBUG
                                                          C()
                                                              : this(1)
                                                              => _x = 1
                                                      #else
                                                          C()
                                                              : this(0)
                                                              => _x = 0
                                                      #endif
                                                              ;

                                                      #if DEBUG
                                                          C(string s)
                                                              : base(1)
                                                              => _x = 1
                                                      #else
                                                          C(string s)
                                                              : base(0)
                                                              => _x = 0
                                                      #endif
                                                              ;
                                                      }
                                                      """;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies the specification example: an <c>async</c> method and an <c>async</c> local function whose return type is an
    /// alias keep their expression body, and their arrow and expression join the line of the parameter list's <c>)</c>, also
    /// across a blank line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void SpecExampleArrowOfAnAsyncMemberReturningAnAliasJoinsTheParameterList()
    {
        const string input = """
                             using T = System.Threading.Tasks.Task;

                             class C
                             {
                                 async T RunAsync()
                                     => await T.Delay(1);

                                 async T StartAsync() =>
                                     await T.Delay(1);

                                 async T GoAsync()

                                     => await T.Delay(1);

                                 void M()
                                 {
                                     async T LocalAsync()
                                         => await T.Delay(1);
                                 }
                             }
                             """;
        const string expected = """
                                using T = System.Threading.Tasks.Task;

                                class C
                                {
                                    async T RunAsync() => await T.Delay(1);

                                    async T StartAsync() => await T.Delay(1);

                                    async T GoAsync() => await T.Delay(1);

                                    void M()
                                    {
                                        async T LocalAsync() => await T.Delay(1);
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: only the two gaps at the arrow are joined, and the line break inside the expression
    /// stays, its line placed from the joined arrow's line
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void SpecExampleLineBreakInsideTheExpressionStays()
    {
        const string input = """
                             using T = System.Threading.Tasks.Task;

                             class C
                             {
                                 T _first;
                                 T _second;

                                 async T RunAsync()
                                     => await (_first
                                               ?? _second);
                             }
                             """;
        const string expected = """
                                using T = System.Threading.Tasks.Task;

                                class C
                                {
                                    T _first;
                                    T _second;

                                    async T RunAsync() => await (_first
                                                                     ?? _second);
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example: a method, a constructor, a finalizer, an operator, and a conversion operator kept for
    /// a conditional group that crosses their expression body join the arrow of the branch the build compiles, while the branch
    /// the build does not compile stays as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void SpecExampleArrowOfAMemberKeptForAConditionalGroupJoinsInTheCompiledBranch()
    {
        const string input = """
                             class C
                             {
                                 int _x;

                             #if DEBUG
                                 int M()
                                     => 1
                             #else
                                 int M() =>
                                     0
                             #endif
                                     ;

                             #if DEBUG
                                 C()
                                     => _x = 1
                             #else
                                 C() =>
                                     _x = 0
                             #endif
                                     ;

                             #if DEBUG
                                 ~C()
                                     => _x = 1
                             #else
                                 ~C() =>
                                     _x = 0
                             #endif
                                     ;

                             #if DEBUG
                                 public static C operator +(C a, C b)
                                     => a
                             #else
                                 public static C operator +(C a, C b) =>
                                     b
                             #endif
                                     ;

                             #if DEBUG
                                 public static explicit operator int(C c)
                                     => 1
                             #else
                                 public static explicit operator int(C c)
                                     => 0
                             #endif
                                     ;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _x;

                                #if DEBUG
                                    int M()
                                        => 1
                                #else
                                    int M() => 0
                                #endif
                                        ;

                                #if DEBUG
                                    C()
                                        => _x = 1
                                #else
                                    C() => _x = 0
                                #endif
                                        ;

                                #if DEBUG
                                    ~C()
                                        => _x = 1
                                #else
                                    ~C() => _x = 0
                                #endif
                                        ;

                                #if DEBUG
                                    public static C operator +(C a, C b)
                                        => a
                                #else
                                    public static C operator +(C a, C b) => b
                                #endif
                                        ;

                                #if DEBUG
                                    public static explicit operator int(C c)
                                        => 1
                                #else
                                    public static explicit operator int(C c) => 0
                                #endif
                                        ;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the specification example of a head that spans lines: behind the last constraint clause and behind a constructor
    /// initializer the <c>=&gt;</c> starts a line of its own, also where it was written on the clause's or the initializer's
    /// line and behind a blank line, and the expression joins it; behind the <c>)</c> of a parameter list over several lines the
    /// <c>=&gt;</c> joins the <c>)</c>
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void SpecExampleArrowBehindAHeadThatSpansLines()
    {
        AssertRuleResult(HeadThatSpansLinesInput, HeadThatSpansLinesExpected);
    }

    /// <summary>
    /// Verifies the join behind the <c>)</c> of a parameter list for every task type the formatter cannot see and for every gap:
    /// the arrow below the list, the expression below the arrow, both, and a blank line in front of or behind the arrow
    /// </summary>
    /// <param name="members">The members with the wrapped arrow, indented by four spaces</param>
    /// <param name="joined">The formatted members</param>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    [DataRow("    async MyTask StartAsync()\n        => await T.Delay(1);", "    async MyTask StartAsync() => await T.Delay(1);", DisplayName = "Custom task type, arrow below the parameter list")]
    [DataRow("    async MyTask<int> GetAsync() =>\n        await Compute();", "    async MyTask<int> GetAsync() => await Compute();", DisplayName = "Generic custom task type, expression below the arrow")]
    [DataRow("    async V GetAsync()\n        =>\n        await Compute();", "    async V GetAsync() => await Compute();", DisplayName = "Alias of a generic task type, both gaps")]
    [DataRow("    async T? RunAsync()\n        => await T.Delay(1);", "    async T? RunAsync() => await T.Delay(1);", DisplayName = "Nullable-annotated alias")]
    [DataRow("    async T RunAsync() =>\n\n        await T.Delay(1);", "    async T RunAsync() => await T.Delay(1);", DisplayName = "Blank line behind the arrow")]
    [DataRow("    async T RunAsync()\n\n        =>\n\n        await T.Delay(1);", "    async T RunAsync() => await T.Delay(1);", DisplayName = "Blank line in front of and behind the arrow")]
    [DataRow("    public static async T RunAsync()\n        => await T.Delay(1);", "    public static async T RunAsync() => await T.Delay(1);", DisplayName = "Method with modifiers")]
    [DataRow("    async T RunAsync<U>(U u)\n        => await T.Delay(1);", "    async T RunAsync<U>(U u) => await T.Delay(1);", DisplayName = "Generic method without a constraint clause")]
    public void ArrowOfAnAsyncMethodJoinsTheParameterList(string members, string joined)
    {
        AssertRuleResult(WrapInClass(members), WrapInClass(joined));
    }

    /// <summary>
    /// Verifies the join of an <c>async</c> local function returning an alias in every enclosing scope: a method's block, a
    /// <c>static</c> local function, a local function inside another local function, a lambda's block, and an accessor's block
    /// </summary>
    /// <param name="members">The members with the wrapped arrow, indented by four spaces</param>
    /// <param name="joined">The formatted members</param>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    [DataRow("    void M()\n    {\n        static async T RunAsync()\n            => await T.Delay(1);\n    }", "    void M()\n    {\n        static async T RunAsync() => await T.Delay(1);\n    }", DisplayName = "Static local function")]
    [DataRow("    void M()\n    {\n        void Outer()\n        {\n            async T InnerAsync() =>\n                await T.Delay(1);\n        }\n    }", "    void M()\n    {\n        void Outer()\n        {\n            async T InnerAsync() => await T.Delay(1);\n        }\n    }", DisplayName = "Local function inside a local function")]
    [DataRow("    void M()\n    {\n        System.Action a = () =>\n                          {\n                              async T LocalAsync()\n                                  => await T.Delay(1);\n                          };\n    }", "    void M()\n    {\n        System.Action a = () =>\n                          {\n                              async T LocalAsync() => await T.Delay(1);\n                          };\n    }", DisplayName = "Local function in a lambda's block")]
    [DataRow("    int P\n    {\n        get\n        {\n            async T LocalAsync()\n                => await T.Delay(1);\n\n            return 1;\n        }\n    }", "    int P\n    {\n        get\n        {\n            async T LocalAsync() => await T.Delay(1);\n\n            return 1;\n        }\n    }", DisplayName = "Local function in an accessor's block")]
    public void ArrowOfAnAsyncLocalFunctionJoinsInEveryEnclosingScope(string members, string joined)
    {
        AssertRuleResult(WrapInClass(members), WrapInClass(joined));
    }

    /// <summary>
    /// Verifies the join of an <c>async</c> method returning an alias in an extension block
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void ArrowOfAnAsyncMethodInAnExtensionBlockJoins()
    {
        const string input = """
                             using T = System.Threading.Tasks.Task;

                             static class E
                             {
                                 extension(string text)
                                 {
                                     public async T WaitAsync()
                                         => await T.Delay(text.Length);
                                 }
                             }
                             """;
        const string expected = """
                                using T = System.Threading.Tasks.Task;

                                static class E
                                {
                                    extension(string text)
                                    {
                                        public async T WaitAsync() => await T.Delay(text.Length);
                                    }
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the join behind the <c>)</c> of a parameter list over several lines: the <c>=&gt;</c> joins the <c>)</c> also
    /// behind a blank line and where the expression stood below the arrow, and the line break inside the list stays
    /// </summary>
    /// <param name="members">The members with the wrapped arrow, indented by four spaces</param>
    /// <param name="joined">The formatted members</param>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    [DataRow("    async T GoAsync(int a,\n                    int b)\n\n        => await T.Delay(a + b);", "    async T GoAsync(int a,\n                    int b) => await T.Delay(a + b);", DisplayName = "Blank line in front of the arrow")]
    [DataRow("    async T GoAsync(int a,\n                    int b) =>\n        await T.Delay(a + b);", "    async T GoAsync(int a,\n                    int b) => await T.Delay(a + b);", DisplayName = "Expression below the arrow")]
    public void ArrowJoinsTheClosingParenthesisOfAParameterListOverSeveralLines(string members, string joined)
    {
        AssertRuleResult(WrapInClass(members), WrapInClass(joined));
    }

    /// <summary>
    /// Verifies the arrow behind the last constraint clause, whatever token ends the clause: it starts a line of its own in the
    /// clause's column, with the expression on its line, behind the second of two clauses, behind the <c>)</c> of a
    /// <c>new()</c> constraint, behind the <c>&gt;</c> of a generic type constraint, and behind a clause that follows a
    /// parameter list over several lines
    /// </summary>
    /// <param name="members">The members with the wrapped arrow, indented by four spaces</param>
    /// <param name="formatted">The formatted members</param>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    [DataRow("    async T RunAsync<U, W>(U u, W w) where U : class where W : struct => await T.Delay(1);", "    async T RunAsync<U, W>(U u, W w)\n        where U : class\n        where W : struct\n        => await T.Delay(1);", DisplayName = "Two clauses on the declaration's line")]
    [DataRow("    async T RunAsync<U>() where U : new() => await T.Delay(1);", "    async T RunAsync<U>()\n        where U : new()\n        => await T.Delay(1);", DisplayName = "New constraint ending in a parenthesis")]
    [DataRow("    async T RunAsync<U>()\n        where U : System.IComparable<U> =>\n        await T.Delay(1);", "    async T RunAsync<U>()\n        where U : System.IComparable<U>\n        => await T.Delay(1);", DisplayName = "Generic type constraint, expression below the arrow")]
    [DataRow("    async T GoAsync<U>(int a,\n                       int b)\n        where U : class => await T.Delay(a + b);", "    async T GoAsync<U>(int a,\n                       int b)\n        where U : class\n        => await T.Delay(a + b);", DisplayName = "Clause behind a parameter list over several lines")]
    [DataRow("    void M()\n    {\n        async T LocalAsync<U>() where U : new() =>\n\n            await T.Delay(1);\n    }", "    void M()\n    {\n        async T LocalAsync<U>()\n            where U : new()\n            => await T.Delay(1);\n    }", DisplayName = "Local function, blank line behind the arrow")]
    public void ArrowStartsALineBehindTheLastConstraintClause(string members, string formatted)
    {
        AssertRuleResult(WrapInClass(members), WrapInClass(formatted));
    }

    /// <summary>
    /// Verifies the other side: an arrow that already starts a line behind a constraint clause, an arrow on the line of a
    /// parameter list over several lines, and a kept member on one line stay as they are
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void LaidOutArrowsOfKeptMembersStay()
    {
        AssertRuleResult(WrapInClass("    async T RunAsync<U>()\n        where U : class\n        => await T.Delay(1);\n\n    async T GoAsync(int a,\n                    int b) => await T.Delay(a + b);\n\n    async T StartAsync() => await T.Delay(1);"));
    }

    /// <summary>
    /// Verifies that an expression over several lines behind an arrow that starts a line behind a constraint clause is laid out
    /// from the arrow's line: the continuation keeps its place relative to the expression, as behind a joined arrow
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void ExpressionOverSeveralLinesBehindAnArrowBelowAConstraintClause()
    {
        const string input = """
                             using T = System.Threading.Tasks.Task;

                             class C
                             {
                                 T _first;
                                 T _second;

                                 async T RunAsync<U>()
                                     where U : class => await (_first
                                         ?? _second);
                             }
                             """;
        const string expected = """
                                using T = System.Threading.Tasks.Task;

                                class C
                                {
                                    T _first;
                                    T _second;

                                    async T RunAsync<U>()
                                        where U : class
                                        => await (_first
                                                      ?? _second);
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that expressions over several lines behind a joined arrow are laid out from the joined line, as behind the
    /// arrow of a property: a lambda's block under the lambda's parenthesis, and a switch expression's braces under its
    /// governing expression
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void MultiLineExpressionsBehindAJoinedArrowAreLaidOutFromTheJoinedLine()
    {
        const string input = """
                             using T = System.Threading.Tasks.Task;

                             class C
                             {
                                 int _v;

                                 async T RunAsync()
                                     => await T.Run(() =>
                                     {
                                         _v = 1;
                                     });

                             #if DEBUG
                                 int S()
                                     => 1
                             #else
                                 int S()
                                     => _v switch
                                     {
                                         1 => 2,
                                         _ => 3
                                     }
                             #endif
                                     ;
                             }
                             """;
        const string expected = """
                                using T = System.Threading.Tasks.Task;

                                class C
                                {
                                    int _v;

                                    async T RunAsync() => await T.Run(() =>
                                                                      {
                                                                          _v = 1;
                                                                      });

                                #if DEBUG
                                    int S()
                                        => 1
                                #else
                                    int S() => _v switch
                                               {
                                                   1 => 2,
                                                   _ => 3
                                               }
                                #endif
                                        ;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the arrow behind a constructor initializer whose argument list spans lines, and behind an initializer without
    /// arguments: the <c>=&gt;</c> starts a line of its own, with the expression on its line, and the lines of the argument
    /// list stay
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void ArrowStartsALineBehindAConstructorInitializer()
    {
        const string input = """
                             class C
                             {
                                 int _v;

                                 C(int a, int b)
                                 {
                                 }

                             #if DEBUG
                                 C()
                                     : this(1,
                                            2)
                                     => _v = 1
                             #else
                                 C()
                                     : this(1,
                                            2) => _v = 0
                             #endif
                                     ;

                             #if DEBUG
                                 C(string s)
                                     : base()
                                     => _v = 1
                             #else
                                 C(string s)
                                     : base() =>
                                     _v = 0
                             #endif
                                     ;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    int _v;

                                    C(int a, int b)
                                    {
                                    }

                                #if DEBUG
                                    C()
                                        : this(1,
                                               2)
                                        => _v = 1
                                #else
                                    C()
                                        : this(1,
                                               2)
                                        => _v = 0
                                #endif
                                        ;

                                #if DEBUG
                                    C(string s)
                                        : base()
                                        => _v = 1
                                #else
                                    C(string s)
                                        : base()
                                        => _v = 0
                                #endif
                                        ;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies the join of a local function kept for a conditional group, and of a method whose compiled branch is the
    /// <c>#if</c> branch of the group, while the branch the build does not compile stays as written
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void ArrowOfALocalFunctionAndOfAnIfBranchKeptForAConditionalGroupJoins()
    {
        const string input = """
                             class C
                             {
                                 void M()
                                 {
                             #if DEBUG
                                     int L()
                                         => 1
                             #else
                                     int L() =>
                                         0
                             #endif
                                         ;
                                 }

                             #if !DEBUG
                                 int N()
                                     =>
                                     0
                             #else
                                 int N()
                                     => 1
                             #endif
                                     ;
                             }
                             """;
        const string expected = """
                                class C
                                {
                                    void M()
                                    {
                                #if DEBUG
                                        int L()
                                            => 1
                                #else
                                        int L() => 0
                                #endif
                                            ;
                                    }

                                #if !DEBUG
                                    int N() => 0
                                #else
                                    int N()
                                        => 1
                                #endif
                                        ;
                                }
                                """;

        AssertRuleResult(input, expected);
    }

    /// <summary>
    /// Verifies that no line break is written into a non-verbatim interpolation before C# 11: the arrow of an <c>async</c>
    /// local function behind a constraint clause stays on the clause's line there
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-044")]
    public void ArrowBehindAConstraintClauseInANonVerbatimInterpolationKeepsItsLineInCSharp10()
    {
        const string input = """
                             using System;

                             using T = System.Threading.Tasks.Task;

                             class C
                             {
                                 void M()
                                 {
                                     var s = $"a {F(() => { async T G<U>() where U : class => await T.Delay(1); return 1; })} b";
                                 }

                                 string F(Func<int> f)
                                 {
                                     return null;
                                 }
                             }
                             """;

        AssertRuleResult(input, null, CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp10));
    }

    /// <summary>
    /// Verifies that the join applies in a node-level root: <see cref="ReihitsuFormatter.FormatNode"/> of an <c>async</c>
    /// method returning an alias joins its arrow and expression onto the line of its parameter list
    /// </summary>
    [TestMethod]
    [Requirement("FMT-BREAK-026")]
    public void JoinAppliesInANodeLevelRoot()
    {
        foreach (var endOfLine in _lineEndings)
        {
            var text = NormalizeLineEndings(WrapInClass("    async T RunAsync()\n        =>\n        await T.Delay(1);"), endOfLine);
            var root = CSharpSyntaxTree.ParseText(text, cancellationToken: TestContext.CancellationToken).GetRoot(TestContext.CancellationToken);
            var method = root.DescendantNodes()
                             .OfType<MethodDeclarationSyntax>()
                             .Single(declaration => declaration.Identifier.ValueText == "RunAsync");

            var result = ReihitsuFormatter.FormatNode(method, cancellationToken: TestContext.CancellationToken);
            var lines = result.Output.ToFullString().Split(endOfLine).Select(line => line.Trim()).ToArray();

            Assert.IsNull(result.Unsupported);
            Assert.Contains("async T RunAsync() => await T.Delay(1);",
                            lines,
                            $"The arrow must be joined under {DescribeLineEnding(endOfLine)} line endings.");
        }
    }

    /// <summary>
    /// Wraps members in a class <c>C</c> behind the aliases its members return
    /// </summary>
    /// <param name="members">The members, indented by four spaces</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string members)
    {
        return $"using T = System.Threading.Tasks.Task;\nusing V = System.Threading.Tasks.ValueTask<int>;\n\nclass C\n{{\n{members}\n}}";
    }

    #endregion // Methods
}