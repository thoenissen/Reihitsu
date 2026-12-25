using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> and <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider"/> on parentheses around a whole expression in the condition of a statement, the expression of a <c>switch</c>, <c>lock</c>, <c>yield return</c>, or <c>foreach</c> statement, a lambda body, a switch-expression arm, a <c>when</c> clause, and an attribute argument
/// </summary>
[TestClass]
public class RH3002StatementMustNotUseUnnecessaryParenthesesWholeExpressionPositionTests : BatchCodeFixTestsBase<RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer, RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider>
{
    #region Constants

    /// <summary>
    /// The specification example of the positions of statements, clauses, lambdas, switch-expression arms, and attributes,
    /// with every reported pair marked
    /// </summary>
    private const string StatementPositionsSource = """
                                                    using System;
                                                    using System.Collections.Generic;
                                                    using System.Threading.Tasks;

                                                    class C
                                                    {
                                                        [Obsolete({|RH3002:("x")|})]
                                                        void A()
                                                        {
                                                        }

                                                        [Obsolete({|RH3002:("x")|}, error: {|RH3002:(false)|}, DiagnosticId = {|RH3002:("D")|})]
                                                        void B()
                                                        {
                                                        }

                                                        async Task N(IAsyncEnumerable<int> ys)
                                                        {
                                                            await foreach (var y in {|RH3002:(ys)|})
                                                            {
                                                            }
                                                        }

                                                        IEnumerable<int> M(bool c, int a, object o, int[] xs, (int, int)[] ps)
                                                        {
                                                            if ({|RH3002:(c)|})
                                                            {
                                                            }

                                                            while ({|RH3002:(c)|})
                                                            {
                                                            }

                                                            do
                                                            {
                                                            }
                                                            while ({|RH3002:(c)|});

                                                            for (; {|RH3002:(c)|};)
                                                            {
                                                            }

                                                            switch ({|RH3002:(a)|})
                                                            {
                                                                case 1 when {|RH3002:(c)|}:
                                                                    break;
                                                            }

                                                            lock ({|RH3002:(o)|})
                                                            {
                                                            }

                                                            foreach (var x in {|RH3002:(xs)|})
                                                            {
                                                            }

                                                            foreach (var (p, q) in {|RH3002:(ps)|})
                                                            {
                                                            }

                                                            try
                                                            {
                                                            }
                                                            catch (Exception) when ({|RH3002:(c)|})
                                                            {
                                                            }

                                                            Func<int, int> f = x => {|RH3002:(x)|};
                                                            var s = a switch { 1 when {|RH3002:(c)|} => 1, _ => {|RH3002:(a)|} };

                                                            yield return {|RH3002:(a)|};
                                                        }
                                                    }
                                                    """;

    /// <summary>
    /// The specification example of <see cref="StatementPositionsSource"/> after the fix
    /// </summary>
    private const string StatementPositionsFixedSource = """
                                                         using System;
                                                         using System.Collections.Generic;
                                                         using System.Threading.Tasks;

                                                         class C
                                                         {
                                                             [Obsolete("x")]
                                                             void A()
                                                             {
                                                             }

                                                             [Obsolete("x", error: false, DiagnosticId = "D")]
                                                             void B()
                                                             {
                                                             }

                                                             async Task N(IAsyncEnumerable<int> ys)
                                                             {
                                                                 await foreach (var y in ys)
                                                                 {
                                                                 }
                                                             }

                                                             IEnumerable<int> M(bool c, int a, object o, int[] xs, (int, int)[] ps)
                                                             {
                                                                 if (c)
                                                                 {
                                                                 }

                                                                 while (c)
                                                                 {
                                                                 }

                                                                 do
                                                                 {
                                                                 }
                                                                 while (c);

                                                                 for (; c;)
                                                                 {
                                                                 }

                                                                 switch (a)
                                                                 {
                                                                     case 1 when c:
                                                                         break;
                                                                 }

                                                                 lock (o)
                                                                 {
                                                                 }

                                                                 foreach (var x in xs)
                                                                 {
                                                                 }

                                                                 foreach (var (p, q) in ps)
                                                                 {
                                                                 }

                                                                 try
                                                                 {
                                                                 }
                                                                 catch (Exception) when (c)
                                                                 {
                                                                 }

                                                                 Func<int, int> f = x => x;
                                                                 var s = a switch { 1 when c => 1, _ => a };

                                                                 yield return a;
                                                             }
                                                         }
                                                         """;

    #endregion // Constants

    #region Tests

    /// <summary>
    /// Verifies the specification example: parentheses around a whole expression are reported and fixed in an attribute
    /// argument, positional and named, in the condition of an <c>if</c>, <c>while</c>, <c>do</c>, and <c>for</c>
    /// statement, the expression of a <c>switch</c>, <c>lock</c>, and <c>yield return</c> statement, the collection of a
    /// <c>foreach</c>, deconstructing <c>foreach</c>, and <c>await foreach</c> statement, a lambda body, a switch-expression
    /// arm, and the <c>when</c> clause of a switch-expression arm, a <c>case</c> label, and a <c>catch</c> clause
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-007")]
    public async Task ParenthesesAroundAWholeExpressionAreReportedInStatementClauseLambdaArmAndAttributePositions()
    {
        await Verify(StatementPositionsSource, StatementPositionsFixedSource);
    }

    /// <summary>
    /// Verifies parentheses around a positional attribute argument, an argument named with <c>name:</c>, and an argument
    /// named with <c>Name =</c> of a user-defined attribute are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundPositionalAndNamedAttributeArgumentsAreReportedAndFixed()
    {
        const string testCode = """
                                using System;

                                [AttributeUsage(AttributeTargets.All)]
                                class AAttribute : Attribute
                                {
                                    public AAttribute(int x)
                                    {
                                    }

                                    public int X { get; set; }
                                }

                                class C
                                {
                                    [A({|RH3002:(1)|}, X = {|RH3002:(2)|})]
                                    void N()
                                    {
                                    }

                                    [A(x: {|RH3002:(1)|})]
                                    void O()
                                    {
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 [AttributeUsage(AttributeTargets.All)]
                                 class AAttribute : Attribute
                                 {
                                     public AAttribute(int x)
                                     {
                                     }

                                     public int X { get; set; }
                                 }

                                 class C
                                 {
                                     [A(1, X = 2)]
                                     void N()
                                     {
                                     }

                                     [A(x: 1)]
                                     void O()
                                     {
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that in a <c>for</c> statement the parentheses around the condition are reported next to the parentheses
    /// around the value of the declared loop variable, which were reported before
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundTheConditionOfAForStatementAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        for (int i = {|RH3002:(0)|}; {|RH3002:(i < 3)|}; i++)
                                        {
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                         for (int i = 0; i < 3; i++)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies parentheses around a whole expression are reported in the new positions whatever their content is, as
    /// long as it is no cast, lambda, anonymous method, or <c>switch</c> expression: a binary, a relational, a
    /// coalescing, and an <c>is</c> expression, also in an <c>else if</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundNonPrimaryContentInTheNewWholeExpressionPositionsAreReportedAndFixed()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    IEnumerable<int> M(bool c, bool d, int a, object o, int[] xs, int[] ys)
                                    {
                                        if ({|RH3002:(c && d)|})
                                        {
                                        }
                                        else if ({|RH3002:(o is string)|})
                                        {
                                        }

                                        while ({|RH3002:(a > 0)|})
                                        {
                                        }

                                        switch ({|RH3002:(a + 1)|})
                                        {
                                            case 1 when {|RH3002:(c || d)|}:
                                                break;
                                        }

                                        lock ({|RH3002:(o ?? this)|})
                                        {
                                        }

                                        foreach (var x in {|RH3002:(xs ?? ys)|})
                                        {
                                        }

                                        Func<int, int> f = x => {|RH3002:(x + a)|};
                                        var s = a switch { 1 when {|RH3002:(c && d)|} => 1, _ => {|RH3002:(a * 2)|} };

                                        yield return {|RH3002:(a + 1)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     IEnumerable<int> M(bool c, bool d, int a, object o, int[] xs, int[] ys)
                                     {
                                         if (c && d)
                                         {
                                         }
                                         else if (o is string)
                                         {
                                         }

                                         while (a > 0)
                                         {
                                         }

                                         switch (a + 1)
                                         {
                                             case 1 when c || d:
                                                 break;
                                         }

                                         lock (o ?? this)
                                         {
                                         }

                                         foreach (var x in xs ?? ys)
                                         {
                                         }

                                         Func<int, int> f = x => x + a;
                                         var s = a switch { 1 when c && d => 1, _ => a * 2 };

                                         yield return a + 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies parentheses around a cast, a lambda, and a <c>switch</c> expression stay unreported in the new
    /// whole-expression positions
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-003")]
    public async Task ParenthesesAroundCastLambdaOrSwitchInTheNewWholeExpressionPositionsAreNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    IEnumerable<int> M(int a, object o)
                                    {
                                        if (((bool)o))
                                        {
                                        }

                                        foreach (var x in ((int[])o))
                                        {
                                        }

                                        Func<int, object> f = x => ((object)x);
                                        Func<Func<int>> g = () => (() => a);
                                        var s = a switch { _ => (a switch { _ => 1 }) };

                                        yield return ((int)o);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies parentheses around the body of a parenthesized lambda, a lambda with two parameters, and an
    /// <see langword="async"/> lambda are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundTheBodyOfParenthesizedAndAsyncLambdasAreReportedAndFixed()
    {
        const string testCode = """
                                using System;
                                using System.Threading.Tasks;

                                class C
                                {
                                    void M(int a)
                                    {
                                        Func<int> f = () => {|RH3002:(a)|};
                                        Func<int, int, int> g = (x, y) => {|RH3002:(x)|};
                                        Func<int, Task<int>> h = async x => {|RH3002:(await Task.FromResult(x))|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Threading.Tasks;

                                 class C
                                 {
                                     void M(int a)
                                     {
                                         Func<int> f = () => a;
                                         Func<int, int, int> g = (x, y) => x;
                                         Func<int, Task<int>> h = async x => await Task.FromResult(x);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: parentheses around the expression of an interpolation, the branches of a
    /// conditional expression, and an initializer element are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundInterpolationBranchesAndInitializerElementsAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, int a)
                                    {
                                        var i = $"{(a)}";
                                        var k = c ? (a) : (a);
                                        int[] e = { (a) };
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies parentheses around a condition that spans two lines are reported and fixed, and the line break inside
    /// them stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-008")]
    public async Task ParenthesesAroundAMultiLineConditionAreReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, bool d)
                                    {
                                        if ({|RH3002:(c &&
                                            d)|})
                                        {
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool c, bool d)
                                     {
                                         if (c &&
                                             d)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix separates the content from <c>when</c>, <c>in</c>, and <c>return</c> written directly in front of
    /// the parentheses with one space, and adds none behind <c>=&gt;</c>, with which the content cannot form one token,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3002-008")]
    public async Task FixSeparatesTheContentFromAKeywordWrittenDirectlyInFrontOfTheParentheses(string endOfLine)
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    IEnumerable<int> M(bool c, int a, int[] xs)
                                    {
                                        switch (a)
                                        {
                                            case 1 when{|RH3002:(c)|}:
                                                break;
                                        }

                                        foreach (var x in{|RH3002:(xs)|})
                                        {
                                        }

                                        Func<int, int> f = x =>{|RH3002:(x)|};

                                        yield return{|RH3002:(a)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     IEnumerable<int> M(bool c, int a, int[] xs)
                                     {
                                         switch (a)
                                         {
                                             case 1 when c:
                                                 break;
                                         }

                                         foreach (var x in xs)
                                         {
                                         }

                                         Func<int, int> f = x =>x;

                                         yield return a;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix keeps the comments in front of and after the parentheses in a condition and in a <c>when</c> clause,
    /// and adds no space next to them, in an interpolated string that spans lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-008")]
    public async Task FixKeepsTheCommentsAroundTheParenthesesOfAConditionAndAWhenClause()
    {
        const string source = """"
                              using System;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(bool c, int a) => $"""
                                      {N(() =>
                                      {
                                          if (/* a */{|RH3002:(c)|}/* b */)
                                          {
                                          }

                                          switch (a)
                                          {
                                              case 1 when /* c */{|RH3002:(c)|} /* d */:
                                                  break;
                                          }

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(bool c, int a) => $"""
                                           {N(() =>
                                           {
                                               if (/* a */c/* b */)
                                               {
                                               }

                                               switch (a)
                                               {
                                                   case 1 when /* c */c /* d */:
                                                       break;
                                               }

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await Verify(source, fixedSource);
    }

    /// <summary>
    /// Verifies parentheses around a condition with a comment directly after the opening parenthesis are reported, and
    /// no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-009")]
    public async Task CommentInsideTheParenthesesOfAConditionWithholdsTheCodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c)
                                    {
                                        if ({|RH3002:(/* x */ c)|})
                                        {
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies parentheses around a condition that hold a conditional directive are reported, and no code fix is
    /// offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-010")]
    public async Task ConditionalDirectiveInsideTheParenthesesOfAConditionIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, bool d)
                                    {
                                        while ({|RH3002:(c
                                #if DEBUG
                                            && d
                                #endif
                                            )|})
                                        {
                                        }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, bool d)
                                    {
                                        if ({|#0:(c)|})
                                        {
                                        }

                                        while ({|#1:(d)|})
                                        {
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool c, bool d)
                                     {
                                         if (c)
                                         {
                                         }

                                         while (d)
                                         {
                                         }
                                     }
                                 }
                                 """;

        // Two conditions in one method are fixed together
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}