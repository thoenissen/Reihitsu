using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests of the specification examples that <see cref="RH6025CommentsMustNotTouchCodeAnalyzer"/> and <see
/// cref="RH6025CommentsMustNotTouchCodeCodeFixProvider"/> share with the formatter
/// </summary>
[TestClass]
public class RH6025CommentsMustNotTouchCodeSpecExampleTests : BatchCodeFixTestsBase<RH6025CommentsMustNotTouchCodeAnalyzer, RH6025CommentsMustNotTouchCodeCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: each side of a comment counts on its own, a comment on several lines is decided by
    /// its first and its last line, whitespace of any width and another comment separate, and the end of the file does not
    /// touch
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-001")]
    [Requirement("RH6025-001")]
    [Requirement("RH6025-004")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentThatTouchesCodeIsReportedAndSpaced(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      a = a{|RH6025:/* c */|}+ b;
                                      a = a {|RH6025:/* c */|}+ b;
                                      a = a{|RH6025:/* one */|}/* two */ + b;
                                      a = a{|RH6025:/* one */|}{|RH6025:/* two */|}+ b;
                                      a = a /* c */ + b;    // wide
                                      {|RH6025:/* c */|}M(a, b);
                                      M(a, b);{|RH6025:/* open
                                      close */|}M(b, a);{|RH6025:// c|}

                                      return a;
                                  }
                              }{|RH6025:/* last */|}
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                           a = a /* c */ + b;
                                           a = a /* c */ + b;
                                           a = a /* one *//* two */ + b;
                                           a = a /* one *//* two */ + b;
                                           a = a /* c */ + b;    // wide
                                           /* c */ M(a, b);
                                           M(a, b); /* open
                                           close */ M(b, a); // c

                                           return a;
                                       }
                                   } /* last */
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment that documents a declaration is not reported, and one that starts with
    /// <c>/***</c> is, in front of a declaration as well
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-001")]
    [Requirement("RH6025-001")]
    [Requirement("RH6025-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentThatStartsWithThreeStarsIsReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  /** documents */int _a;

                                  {|RH6025:/*** remark ***/|}int _b;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       /** documents */int _a;

                                       /*** remark ***/ int _b;
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment may touch a token on the side on which the token takes no space next to
    /// code, and needs its space on every other side
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-001")]
    [Requirement("RH6025-002")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleTokenThatTakesNoSpaceMayTouchACommentOnThatSide(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;

                              class A : System.Attribute;

                              class C
                              {
                                  [return:{|RH6025:/* c */|}A{|RH6025:/* d */|}]
                                  int M(int{|RH6025:/* c */|}? n = null, int b{|RH6025:/* c */|}= 0)
                                  {
                                      return b;
                                  }

                                  void N(int a, int[] v, string s, object o)
                                  {
                                      M({|RH6025:/* c */|}a{|RH6025:/* d */|});
                                      M(/* c */);
                                      a = v[{|RH6025:/* c */|}a{|RH6025:/* d */|}];
                                      a = v[{|RH6025:/* c */|}..2]{|RH6025:/* d */|}.Length;
                                      a = v[1{|RH6025:/* c */|}..{|RH6025:/* d */|}2].Length + v[1..{|RH6025:/* c */|}].Length;
                                      a = s{|RH6025:/* c */|}.{|RH6025:/* d */|}Length;
                                      s = s{|RH6025:/* c */|}?.Trim();
                                      a{|RH6025:/* c */|}++;
                                      a = -{|RH6025:/* c */|}-a;
                                      a = a -{|RH6025:/* c */|}a;
                                      N{|RH6025:/* c */|}(a, v, s, o);
                                      o = typeof{|RH6025:/* c */|}(int);
                                      o = new{|RH6025:/* c */|}List<{|RH6025:/* c */|}int{|RH6025:/* d */|}>{|RH6025:/* e */|}();
                                      M(n{|RH6025:/* c */|}: 1, b:{|RH6025:/* c */|}2);
                                      global{|RH6025:/* c */|}::{|RH6025:/* d */|}System.Console.WriteLine();
                                      L:{|RH6025:/* c */|};

                                      for (/* c */;;)
                                      {
                                          if{|RH6025:/* c */|}(a > 1)
                                          {
                                              return{|RH6025:/* c */|};
                                          }
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System.Collections.Generic;

                                   class A : System.Attribute;

                                   class C
                                   {
                                       [return: /* c */ A /* d */]
                                       int M(int /* c */? n = null, int b /* c */ = 0)
                                       {
                                           return b;
                                       }

                                       void N(int a, int[] v, string s, object o)
                                       {
                                           M(/* c */ a /* d */);
                                           M(/* c */);
                                           a = v[/* c */ a /* d */];
                                           a = v[/* c */ ..2] /* d */.Length;
                                           a = v[1 /* c */../* d */ 2].Length + v[1.. /* c */].Length;
                                           a = s /* c */./* d */ Length;
                                           s = s /* c */?.Trim();
                                           a /* c */++;
                                           a = -/* c */ -a;
                                           a = a - /* c */ a;
                                           N /* c */(a, v, s, o);
                                           o = typeof /* c */(int);
                                           o = new /* c */ List</* c */ int /* d */> /* e */();
                                           M(n /* c */: 1, b: /* c */ 2);
                                           global /* c */::/* d */ System.Console.WriteLine();
                                           L: /* c */ ;

                                           for (/* c */;;)
                                           {
                                               if /* c */ (a > 1)
                                               {
                                                   return /* c */;
                                               }
                                           }
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: brackets on both sides of the boundary, and the empty statement on the line below
    /// its label
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-002")]
    [Requirement("RH6025-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleBracketWithASpaceInFrontOfItNeedsASpaceBehindTheComment(string endOfLine)
    {
        const string source = """
                              using System;
                              using System.Collections.Generic;

                              class C
                              {
                                  void M(int a, int[] v, object o, (int, int) t)
                                  {
                                      Span<int> s = stackalloc{|RH6025:/* c */|}[] { 1 };
                                      Span<int> u = stackalloc int{|RH6025:/* c */|}[3];
                                      v = new{|RH6025:/* c */|}[] { 1 };
                                      o = new Dictionary<int, int> {{|RH6025:/* c */|}[1] = 2 };
                                      var{|RH6025:/* c */|}(x, y) = t;

                                      if (t is{|RH6025:/* c */|}(1, 2) && v is{|RH6025:/* c */|}[1])
                                      {
                                          M({|RH6025:/* c */|}(a), v, o, t);
                                      }

                                      goto L;
                                      L:
                                      {|RH6025:/* c */|};
                                  }
                              }
                              """;
        const string fixedSource = """
                                   using System;
                                   using System.Collections.Generic;

                                   class C
                                   {
                                       void M(int a, int[] v, object o, (int, int) t)
                                       {
                                           Span<int> s = stackalloc /* c */ [] { 1 };
                                           Span<int> u = stackalloc int /* c */[3];
                                           v = new /* c */[] { 1 };
                                           o = new Dictionary<int, int> { /* c */ [1] = 2 };
                                           var /* c */ (x, y) = t;

                                           if (t is /* c */ (1, 2) && v is /* c */ [1])
                                           {
                                               M(/* c */ (a), v, o, t);
                                           }

                                           goto L;
                                           L:
                                           /* c */ ;
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: where the author's spacing is kept, a comment may touch the side on which the
    /// token is usually tight, and a cast is no such token
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-003")]
    [Requirement("RH6025-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleTokenThatIsUsuallyTightMayTouchAComment(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  ~{|RH6025:/* c */|}C()
                                  {
                                  }

                                  void M<T>(int a, int b, object o, string s)
                                      where T : class{|RH6025:/* c */|}?
                                  {
                                      switch (a)
                                      {
                                          case 1{|RH6025:/* c */|}:
                                              break;
                                      }

                                      goto L;
                                      L{|RH6025:/* c */|}: a = (int){|RH6025:/* c */|}b;
                                      s = $"{{|RH6025:/* c */|}a{|RH6025:/* d */|}}";
                                      s = $"{a{|RH6025:/* c */|}:N2}";
                                      s = $"{a{|RH6025:/* c */|}+ b}";
                                      o = o is P{|RH6025:/* c */|}(1, 2);
                                  }
                              }

                              record P(int X, int Y);
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       ~/* c */ C()
                                       {
                                       }

                                       void M<T>(int a, int b, object o, string s)
                                           where T : class /* c */?
                                       {
                                           switch (a)
                                           {
                                               case 1 /* c */:
                                                   break;
                                           }

                                           goto L;
                                           L /* c */: a = (int) /* c */ b;
                                           s = $"{/* c */ a /* d */}";
                                           s = $"{a /* c */:N2}";
                                           s = $"{a /* c */ + b}";
                                           o = o is P /* c */(1, 2);
                                       }
                                   }

                                   record P(int X, int Y);
                                   """;

        await VerifyEachCodeFixWithEndOfLine(source,
                                             fixedSource,
                                             endOfLine,
                                             static test =>
                                                    {
                                                        test.NumberOfFixAllIterations = 1;
                                                        test.SolutionTransforms.Add(EnableNullableContext);
                                                    });
    }

    /// <summary>
    /// Verifies the specification example: a comma that takes no space next to code has no exception behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TOUCH-004")]
    [Requirement("RH6025-001")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleCommentBehindACompactCommaNeedsItsSpace(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, object o, string s)
                                  {
                                      s = $"{a,{|RH6025:/* c */|}5}";
                                      s = $"{a{|RH6025:/* c */|},5}";
                                      o = typeof(int[,{|RH6025:/* c */|}]);
                                      o = typeof(int[/* c */,{|RH6025:/* d */|},]);
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, object o, string s)
                                       {
                                           s = $"{a, /* c */ 5}";
                                           s = $"{a /* c */,5}";
                                           o = typeof(int[, /* c */]);
                                           o = typeof(int[/* c */, /* d */,]);
                                       }
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Enables the nullable context, without which the compiler warns about a <c>class?</c> constraint
    /// </summary>
    /// <param name="solution">The solution</param>
    /// <param name="projectId">The test project</param>
    /// <returns>The changed solution</returns>
    private static Solution EnableNullableContext(Solution solution, ProjectId projectId)
    {
        return solution.GetProject(projectId)?.CompilationOptions is CSharpCompilationOptions compilationOptions
                   ? solution.WithProjectCompilationOptions(projectId, compilationOptions.WithNullableContextOptions(NullableContextOptions.Enable))
                   : solution;
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              class C
                              {
                                  int M(int a, int b)
                                  {
                                      a = a{|#0:/* c */|}+{|#1:/* d */|}b;{|#2:// e|}
                                      a = a{|#3:/* one */|}{|#4:/* two */|}+ b;

                                      return a;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       int M(int a, int b)
                                       {
                                           a = a /* c */ + /* d */ b; // e
                                           a = a /* one *//* two */ + b;

                                           return a;
                                       }
                                   }
                                   """;

        // Verifies that comments around one token and two comments in one gap are fixed in one Fix All iteration
        return new FixAllScenario(source,
                                  fixedSource,
                                  Diagnostics(RH6025CommentsMustNotTouchCodeAnalyzer.DiagnosticId, MessageFormat, 5),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}