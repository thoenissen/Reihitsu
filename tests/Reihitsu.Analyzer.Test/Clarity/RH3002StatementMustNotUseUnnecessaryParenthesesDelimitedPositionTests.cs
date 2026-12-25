using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> and <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider"/> on parentheses around a whole expression in the resource of a <c>using</c> statement, the content of <c>checked</c> and <c>unchecked</c>, a query clause, a collection-expression element, an array size, <c>goto case</c>, and an anonymous object member, and on the pairs that keep a collection-expression element, a query in front of <c>into</c>, or a simple name in <c>select</c> or <c>group</c> from changing meaning
/// </summary>
[TestClass]
public class RH3002StatementMustNotUseUnnecessaryParenthesesDelimitedPositionTests : BatchCodeFixTestsBase<RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer, RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: parentheses around the resource of a <c>using</c> and an <c>await using</c>
    /// statement, the content of <c>checked</c> and <c>unchecked</c>, the expression of every query clause, a
    /// collection-expression element and a spread operand, every size of an array creation and a <c>stackalloc</c>, the
    /// expression of <c>goto case</c>, and the value of an anonymous object member are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesInTheRemainingWholeExpressionPositionsAreReportedAndFixed()
    {
        const string testCode = """
                                using System;
                                using System.Linq;
                                using System.Threading.Tasks;

                                class C
                                {
                                    async Task N(IAsyncDisposable ad)
                                    {
                                        await using ({|RH3002:(ad)|})
                                        {
                                        }
                                    }

                                    void M(IDisposable d, int a, int b, int[] xs, int[] ys, bool c)
                                    {
                                        using ({|RH3002:(d)|})
                                        {
                                        }

                                        var k = checked({|RH3002:(a + b)|});
                                        var u = unchecked({|RH3002:(a)|});
                                        var q = from x in {|RH3002:(xs)|} let y = {|RH3002:(x + a)|} where {|RH3002:(c)|} orderby {|RH3002:(x)|} select {|RH3002:(x + y)|};
                                        var j = from x in xs join y in {|RH3002:(ys)|} on {|RH3002:(x)|} equals {|RH3002:(y)|} group {|RH3002:(x + a)|} by {|RH3002:(x % 2)|};
                                        int[] e = [{|RH3002:(a)|}, {|RH3002:(a + b)|}, .. {|RH3002:(c ? xs : ys)|}];
                                        var n = new int[{|RH3002:(a)|}, {|RH3002:(b)|}];
                                        Span<int> s = stackalloc int[{|RH3002:(a)|}];
                                        var o = new { V = {|RH3002:(a + b)|} };

                                        switch (a)
                                        {
                                            case 1:
                                                goto case {|RH3002:(2)|};
                                            case 2:
                                                break;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;
                                 using System.Threading.Tasks;

                                 class C
                                 {
                                     async Task N(IAsyncDisposable ad)
                                     {
                                         await using (ad)
                                         {
                                         }
                                     }

                                     void M(IDisposable d, int a, int b, int[] xs, int[] ys, bool c)
                                     {
                                         using (d)
                                         {
                                         }

                                         var k = checked(a + b);
                                         var u = unchecked(a);
                                         var q = from x in xs let y = x + a where c orderby x select x + y;
                                         var j = from x in xs join y in ys on x equals y group x + a by x % 2;
                                         int[] e = [a, a + b, .. c ? xs : ys];
                                         var n = new int[a, b];
                                         Span<int> s = stackalloc int[a];
                                         var o = new { V = a + b };

                                         switch (a)
                                         {
                                             case 1:
                                                 goto case 2;
                                             case 2:
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies parentheses after <c>in</c> of a <c>from</c> clause in the query body, of a <c>from</c> clause in a query
    /// continuation, and around a query that is the source of another query are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAfterInOfEveryFromClauseAreReportedAndFixed()
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs, int[] ys)
                                    {
                                        var p = from x in xs from y in {|RH3002:(ys)|} select x + y;
                                        var q = from x in xs select x + 1 into z from y in {|RH3002:(ys)|} select z + y;
                                        var r = from x in {|RH3002:(from y in {|RH3002:(ys)|} select y + 1)|} select x + 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int[] xs, int[] ys)
                                     {
                                         var p = from x in xs from y in ys select x + y;
                                         var q = from x in xs select x + 1 into z from y in ys select z + y;
                                         var r = from x in from y in ys select y + 1 select x + 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a collection expression inside a collection expression, an array creation inside the size of another, and
    /// <c>checked</c> inside <c>checked</c> report the pairs of both levels
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task ParenthesesInNestedCollectionExpressionsArraySizesAndCheckedExpressionsAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        int[][] e = [{|RH3002:([{|RH3002:(a)|}, b])|}, [{|RH3002:(b)|}]];
                                        var n = new int[{|RH3002:(new int[{|RH3002:(a)|}].Length)|}];
                                        var k = checked({|RH3002:(unchecked({|RH3002:(a + b)|}) * 2)|});
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int b)
                                     {
                                         int[][] e = [[a, b], [b]];
                                         var n = new int[new int[a].Length];
                                         var k = checked(unchecked(a + b) * 2);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies nested pairs in the content of <c>checked</c>, a collection-expression element, an anonymous object member,
    /// and a <c>where</c> clause are all reported and removed in one Fix All iteration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-001")]
    public async Task NestedParenthesesInTheRemainingWholeExpressionPositionsAreAllReportedAndFixed()
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(int a, int b, int[] xs, bool c)
                                    {
                                        var k = checked({|RH3002:({|RH3002:(a)|})|});
                                        int[] e = [{|RH3002:({|RH3002:(a + b)|})|}];
                                        var o = new { V = {|RH3002:({|RH3002:(a)|})|} };
                                        var q = from x in xs where {|RH3002:({|RH3002:(c)|})|} select x + 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int a, int b, int[] xs, bool c)
                                     {
                                         var k = checked(a);
                                         int[] e = [a + b];
                                         var o = new { V = a };
                                         var q = from x in xs where c select x + 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, static config => config.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies parentheses around a cast, a lambda, and a <c>switch</c> expression stay unreported in the content of
    /// <c>checked</c>, a query clause, a collection-expression element, an anonymous object member, and an array size
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-003")]
    public async Task ParenthesesAroundCastLambdaOrSwitchInTheRemainingWholeExpressionPositionsAreNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Linq;

                                class C
                                {
                                    void M(int a, long l, int[] xs)
                                    {
                                        var k = checked(((int)l));
                                        var q = from x in xs select ((object)x);
                                        Func<int>[] f = [(() => a)];
                                        var o = new { V = (a switch { _ => 1 }) };
                                        var n = new int[((int)l)];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example: of the pairs at the start of a collection-expression element, the pair around
    /// a range without a left operand stays, while a pair directly inside it, a pair around the right operand, and a pair
    /// around a range with a left operand are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-006")]
    public async Task ParenthesesThatKeepAnElementFromBecomingASpreadAreNotReported()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        Range[] r = [(..a), ({|RH3002:(..a)|}), (..{|RH3002:(b)|}), {|RH3002:(a..b)|}];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int a, int b)
                                     {
                                         Range[] r = [(..a), (..a), (..b), a..b];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: a pair whose content starts with a method named <c>with</c>, written exactly so,
    /// stays at the start of an element, as the element, as a receiver or an operand there, and as a pair around such a
    /// receiver, while the same pair further inside the element, a pair directly inside a kept pair, another receiver at the
    /// start, and a pair around the verbatim name <c>@with</c> or the name written with a Unicode escape are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-002")]
    public async Task ParenthesesThatKeepAnElementFromBecomingAWithElementAreNotReported()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    static int with(int x) => x;

                                    void M(bool c, int r)
                                    {
                                        List<int> a = [(with(5))];
                                        List<string> b = [(with(5)).ToString()];
                                        List<int> d = [(with(5)) + 1];
                                        List<int> e = [1 + {|RH3002:(with(5))|}];
                                        List<string> f = [{|RH3002:(c)|}.ToString()];
                                        List<string> g = [({|RH3002:(with(5))|}.ToString())];
                                        List<int> h = [((..r).ToString()).Length];
                                        List<int> i = [{|RH3002:(\u0077ith(5))|}];
                                        List<int> j = [{|RH3002:(@with(5))|}];
                                        List<string> k = [{|RH3002:(@with(5))|}.ToString()];
                                        List<string> l = [{|RH3002:(\u0077ith(5))|}.ToString()];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     static int with(int x) => x;

                                     void M(bool c, int r)
                                     {
                                         List<int> a = [(with(5))];
                                         List<string> b = [(with(5)).ToString()];
                                         List<int> d = [(with(5)) + 1];
                                         List<int> e = [1 + with(5)];
                                         List<string> f = [c.ToString()];
                                         List<string> g = [(with(5).ToString())];
                                         List<int> h = [((..r).ToString()).Length];
                                         List<int> i = [\u0077ith(5)];
                                         List<int> j = [@with(5)];
                                         List<string> k = [@with(5).ToString()];
                                         List<string> l = [\u0077ith(5).ToString()];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a pair that is an element whose content, read past the pair it starts with, starts with <c>..</c> stays, a
    /// pair directly inside a pair around <c>with(…)</c> is reported, and a pair around a range without a left operand stays
    /// in the middle and at the end of the element list and in a nested collection expression
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-006")]
    public async Task PairsWhoseContentStartsWithASpreadOrAWithElementThroughLeadingPairsAreKeptAtTheStartOfAnElement()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                class C
                                {
                                    static int with(int x) => x;

                                    void M(int a, int b)
                                    {
                                        List<string> s = [((..a).ToString()), ({|RH3002:(with(5))|}.ToString())];
                                        List<int> w = [({|RH3002:(with(5))|})];
                                        Range[] r = [a..b, (..a), (..b)];
                                        Range[][] n = [[(..a)], [a..b, (..b)]];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     static int with(int x) => x;

                                     void M(int a, int b)
                                     {
                                         List<string> s = [((..a).ToString()), (with(5).ToString())];
                                         List<int> w = [(with(5))];
                                         Range[] r = [a..b, (..a), (..b)];
                                         Range[][] n = [[(..a)], [a..b, (..b)]];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a pair that is an element of a collection expression, around a binary expression whose left operand is a kept
    /// pair around a range without a left operand, is not reported: its content, read past the pair it starts with, starts
    /// with <c>..</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    public async Task PairAroundABinaryExpressionStartingWithAKeptPairAroundARangeIsNotReportedAsAnElement()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    void M(int a, string b)
                                    {
                                        List<string> s = [((..a) + b)];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a pair at the start of an element around a receiver or a left operand that starts with a kept pair around a
    /// range without a left operand or around a binary expression starting with a method named <c>with</c> is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    public async Task PairAroundAReceiverOrAnOperandStartingWithAKeptPairAtTheStartOfAnElementIsNotReported()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    static int with(int x) => x;

                                    void M(int a)
                                    {
                                        List<int> t1 = [((..a).ToString()).Length];
                                        List<int> t2 = [((with(5) + 1).ToString()).Length];
                                        List<string> t3 = [((..a).ToString()) + "x"];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that of a pair around a pair around a method named <c>with</c> as the left operand at the start of an element,
    /// the outer pair stays and the inner pair is reported and fixed, and the fixed element is not reported again
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-002")]
    public async Task PairAroundAnOperandAroundAWithInvocationAtTheStartOfAnElementStaysAndTheOperandPairIsReportedAndFixed()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    static int with(int x) => x;

                                    void M()
                                    {
                                        List<int> a = [({|RH3002:(with(5))|} + 1)];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     static int with(int x) => x;

                                     void M()
                                     {
                                         List<int> a = [(with(5) + 1)];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a pair around a method named <c>with</c> written with a Unicode escape is reported and fixed at the start of an
    /// element as the element, as a receiver, as a left operand, as a pair around such a receiver or operand, and as both pairs
    /// of a nested pair, as the parser reads only the name written exactly <c>with</c> as the keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-002")]
    public async Task PairAroundAWithInvocationWrittenWithAUnicodeEscapeAtTheStartOfAnElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    static int with(int x) => x;

                                    void M()
                                    {
                                        List<int> a = [{|RH3002:(\u0077ith(5))|}];
                                        List<string> b = [{|RH3002:(\u0077ith(5))|}.ToString()];
                                        List<int> d = [{|RH3002:(\u0077ith(5))|} + 1];
                                        List<string> e = [{|RH3002:({|RH3002:(\u0077ith(5))|}.ToString())|}];
                                        List<int> f = [{|RH3002:({|RH3002:(\u0077ith(5))|} + 1)|}];
                                        List<int> g = [{|RH3002:({|RH3002:(\u0077ith(5))|})|}];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     static int with(int x) => x;

                                     void M()
                                     {
                                         List<int> a = [\u0077ith(5)];
                                         List<string> b = [\u0077ith(5).ToString()];
                                         List<int> d = [\u0077ith(5) + 1];
                                         List<string> e = [\u0077ith(5).ToString()];
                                         List<int> f = [\u0077ith(5) + 1];
                                         List<int> g = [\u0077ith(5)];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a pair around the verbatim name <c>@with</c> followed by <c>(</c> at the start of an element is reported and
    /// fixed as the element, as a receiver, as a left operand, and as both pairs of a nested pair, as the parser never reads a
    /// verbatim name as the keyword
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-013")]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-002")]
    public async Task PairAroundAVerbatimWithInvocationAtTheStartOfAnElementIsReportedAndFixed()
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    static int with(int x) => x;

                                    void M()
                                    {
                                        List<int> a = [{|RH3002:(@with(5))|}];
                                        List<string> b = [{|RH3002:(@with(5))|}.ToString()];
                                        List<int> d = [{|RH3002:(@with(5))|} + 1];
                                        List<int> e = [{|RH3002:({|RH3002:(@with(5))|})|}];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     static int with(int x) => x;

                                     void M()
                                     {
                                         List<int> a = [@with(5)];
                                         List<string> b = [@with(5).ToString()];
                                         List<int> d = [@with(5) + 1];
                                         List<int> e = [@with(5)];
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: a pair in front of <c>into</c> whose content is a query, or ends in one behind
    /// the false branch of a conditional expression, an assignment, or a lambda, or in a pair behind the false branch of a
    /// conditional expression or the right operand of <c>??</c>, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-014")]
    public async Task ParenthesesThatKeepAQueryFromTakingInTheContinuationAreNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs, int[] ys, bool c, IEnumerable<int> e, Func<int, IEnumerable<int>> f)
                                    {
                                        var q1 = from a in xs select (from b in ys select b) into g select g.Count();
                                        var q2 = from a in xs group a by (from b in ys select b) into g select g.Key;
                                        var q3 = from a in xs select (c ? xs : from b in ys select b) into g select g.Count();
                                        var q5 = from a in xs select (e = from b in ys select b) into g select g.Count();
                                        var q6 = from a in xs select (f = y => from b in ys select b) into g select g;
                                        var q7 = from a in xs select (c ? xs : (from b in ys select b)) into g select g.Count();
                                        var q8 = from a in xs select (e ?? (from b in ys select b)) into g select g.Count();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a pair in front of <c>into</c> whose content ends in a query behind the right operand of <c>??</c> or
    /// <c>+</c>, behind several such constructs, in a pair behind them, or in front of the <c>into</c> of a <c>join</c> clause
    /// is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-014")]
    public async Task ParenthesesInFrontOfIntoAroundContentEndingInAQueryAreNotReported()
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs, int[] ys, object[] os, bool c, IEnumerable<int> e)
                                    {
                                        var q1 = from a in xs select (e ?? from b in ys select b) into g select g.Count();
                                        var q2 = from a in xs select ("x" + from b in ys select b) into g select g.Length;
                                        var q3 = from a in xs select (c ? xs : e ?? from b in ys select b) into g select g.Count();
                                        var q4 = from a in os join b in os on a equals (from d in ys select d) into g select g.Count();
                                        var q5 = from a in xs select ("x" + (from b in ys select b)) into g select g.Length;
                                        var q6 = from a in xs select (c ? xs : e ?? (from b in ys select b)) into g select g.Count();
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a pair in front of <c>into</c> whose content ends in a query behind a user-defined prefix <c>-</c> or
    /// <c>!</c>, in a <c>select</c>, a <c>group</c>, and a <c>join</c> clause, or behind the <c>..</c> of a range is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-014")]
    public async Task ParenthesesInFrontOfIntoAroundContentEndingInAQueryBehindAPrefixOperatorOrARangeAreNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Linq;

                                class Q
                                {
                                    public Q Select(Func<int, int> selector) => this;

                                    public static Q operator -(Q q) => q;

                                    public static Q operator !(Q q) => q;

                                    public static implicit operator Index(Q q) => default;
                                }

                                class C
                                {
                                    void M(int[] xs, object[] os, Q ys)
                                    {
                                        var q1 = from p in xs select (-from q in ys select q) into g select g;
                                        var q2 = from p in xs select (!from q in ys select q) into g select g;
                                        var q3 = from p in xs group p by (-from q in ys select q) into g select g.Key;
                                        var q4 = from p in os join r in os on p equals (-from q in ys select q) into g select g;
                                        var q5 = from p in xs select (p..from q in ys select q) into g select g;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a pair in front of <c>into</c> around a prefix <c>-</c> or a range whose operand is a query closed by an
    /// argument list is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-014")]
    [Requirement("RH3002-001")]
    public async Task ParenthesesInFrontOfIntoAroundAPrefixOperatorOrARangeEndingInAnArgumentListAreReportedAndFixed()
    {
        const string testCode = """
                                using System;
                                using System.Linq;

                                class Q
                                {
                                    public Q Select(Func<int, int> selector) => this;

                                    public static Q operator -(Q q) => q;

                                    public static implicit operator Index(Q q) => default;
                                }

                                class C
                                {
                                    static Q F(Q q) => q;

                                    void M(int[] xs, Q ys)
                                    {
                                        var r1 = from p in xs select {|RH3002:(-F(from q in ys select q))|} into g select g;
                                        var r2 = from p in xs select {|RH3002:(p..F(from q in ys select q))|} into g select g;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 class Q
                                 {
                                     public Q Select(Func<int, int> selector) => this;

                                     public static Q operator -(Q q) => q;

                                     public static implicit operator Index(Q q) => default;
                                 }

                                 class C
                                 {
                                     static Q F(Q q) => q;

                                     void M(int[] xs, Q ys)
                                     {
                                         var r1 = from p in xs select -F(from q in ys select q) into g select g;
                                         var r2 = from p in xs select p..F(from q in ys select q) into g select g;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: a pair directly inside a pair in front of <c>into</c> and a pair around a query as
    /// the right side of an assignment inside it, a pair in front of <c>into</c> around other content, a query closed by an
    /// argument list included, and a pair around a query that no <c>into</c> follows are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-014")]
    [Requirement("RH3002-006")]
    public async Task OtherParenthesesInFrontOfIntoAreReportedAndFixed()
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs, int[] ys, bool c, IEnumerable<int> e)
                                    {
                                        var q4 = from a in xs select ({|RH3002:(from b in ys select b)|}) into g select g.Count();
                                        var q9 = from a in xs select (e = {|RH3002:(from b in ys select b)|}) into g select g.Count();
                                        var q10 = from a in xs select (from b in ys select {|RH3002:(b + 1)|}) into g select g.Count();
                                        var r1 = from a in xs select {|RH3002:(a + 1)|} into g select g;
                                        var r2 = from a in xs select {|RH3002:(c ? xs : ys)|} into g select g.Count();
                                        var r3 = from a in xs select {|RH3002:(from b in ys select b)|};
                                        var r4 = from a in xs select {|RH3002:(xs.Concat(from b in ys select b))|} into g select g.Count();
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int[] xs, int[] ys, bool c, IEnumerable<int> e)
                                     {
                                         var q4 = from a in xs select (from b in ys select b) into g select g.Count();
                                         var q9 = from a in xs select (e = from b in ys select b) into g select g.Count();
                                         var q10 = from a in xs select (from b in ys select b + 1) into g select g.Count();
                                         var r1 = from a in xs select a + 1 into g select g;
                                         var r2 = from a in xs select c ? xs : ys into g select g.Count();
                                         var r3 = from a in xs select from b in ys select b;
                                         var r4 = from a in xs select xs.Concat(from b in ys select b) into g select g.Count();
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a pair in front of <c>into</c> whose content closes an argument list or a brace after the query, also inside
    /// a pair at the end of the content, which is reported too, and a pair around a query in front of a clause keyword other
    /// than <c>into</c>, are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-014")]
    [Requirement("RH3002-001")]
    public async Task ParenthesesAroundAQueryClosedBeforeIntoOrFollowedByAnotherClauseAreReportedAndFixed()
    {
        const string testCode = """
                                using System.Collections.Generic;
                                using System.Linq;

                                class C
                                {
                                    static int F(IEnumerable<int> e) => 0;

                                    void M(int[] xs, int[] ys)
                                    {
                                        var r1 = from a in xs select {|RH3002:(F(from b in ys select b))|} into g select g;
                                        var r2 = from a in xs select {|RH3002:(new[] { from b in ys select b })|} into g select g.Length;
                                        var r3 = from a in xs let q = {|RH3002:(from b in ys select b)|} where q.Any() select q.Count();
                                        var r4 = from a in xs select {|RH3002:(1 + {|RH3002:(F(from b in ys select b))|})|} into g select g;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Collections.Generic;
                                 using System.Linq;

                                 class C
                                 {
                                     static int F(IEnumerable<int> e) => 0;

                                     void M(int[] xs, int[] ys)
                                     {
                                         var r1 = from a in xs select F(from b in ys select b) into g select g;
                                         var r2 = from a in xs select new[] { from b in ys select b } into g select g.Length;
                                         var r3 = from a in xs let q = from b in ys select b where q.Any() select q.Count();
                                         var r4 = from a in xs select 1 + F(from b in ys select b) into g select g;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: a pair around a simple name as the expression of <c>select</c> or the grouped
    /// element of <c>group</c> is not reported, behind another clause or not, for the range variable or another name
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-015")]
    public async Task ParenthesesAroundASimpleNameInSelectOrGroupAreNotReported()
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs, int y)
                                    {
                                        var a = from x in xs where x > 0 select (x);
                                        var b = from x in xs group (x) by x % 2;
                                        var c = from x in xs select (x);
                                        var d = from x in xs select (y);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example: a pair around other content in <c>select</c> or <c>group</c>, around the key
    /// after <c>by</c>, and directly inside a pair around a simple name in <c>select</c> is reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-015")]
    [Requirement("RH3002-006")]
    public async Task OtherParenthesesInSelectAndGroupAreReportedAndFixed()
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var a = from x in xs where x > 0 select {|RH3002:(x + 1)|};
                                        var b = from x in xs select {|RH3002:(x.ToString())|};
                                        var c = from x in xs group {|RH3002:(x + 1)|} by {|RH3002:(x)|};
                                        var e = from x in xs where x > 0 select ({|RH3002:(x)|});
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int[] xs)
                                     {
                                         var a = from x in xs where x > 0 select x + 1;
                                         var b = from x in xs select x.ToString();
                                         var c = from x in xs group x + 1 by x;
                                         var e = from x in xs where x > 0 select (x);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies a pair around a verbatim name in <c>select</c>, around the name of a query continuation in its
    /// <c>select</c>, and around the grouped name in front of a key in parentheses stays, while <c>this</c>, the key, and
    /// the source of a query whose <c>select</c> keeps its pair are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-015")]
    public async Task OnlyASimpleNameKeepsItsParenthesesInSelectOrGroup()
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        var a = from @x in xs where @x > 0 select (@x);
                                        var b = from x in xs select x + 1 into g select (g);
                                        var c = from x in xs group (x) by {|RH3002:(x)|};
                                        var d = from x in xs select {|RH3002:(this)|};
                                        var e = from y in {|RH3002:(from x in xs select (x))|} select y + 1;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int[] xs)
                                     {
                                         var a = from @x in xs where @x > 0 select (@x);
                                         var b = from x in xs select x + 1 into g select (g);
                                         var c = from x in xs group (x) by x;
                                         var d = from x in xs select this;
                                         var e = from y in from x in xs select (x) select y + 1;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix separates the content from a keyword written directly in front of or behind the parentheses in a
    /// query clause, in front of <c>switch</c>, and after <c>goto case</c>, and adds no space where the tokens stay apart,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3002-008")]
    public async Task FixSeparatesTheContentFromKeywordsWrittenDirectlyAroundTheParenthesesInTheRemainingPositions(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(int a, int[] xs, int[] ys, bool c)
                                    {
                                        var q = from x in{|RH3002:(xs)|}where{|RH3002:(c)|}orderby{|RH3002:(x)|}descending select x;
                                        var j = from x in xs join y in ys on{|RH3002:(x)|}equals{|RH3002:(y)|} select{|RH3002:(x + a)|}into g select g;
                                        var s = {|RH3002:(a)|}switch { _ => 1 };
                                        int[] e = [..{|RH3002:(xs)|}];

                                        switch (a)
                                        {
                                            case 1:
                                                goto case{|RH3002:(2)|};
                                            case 2:
                                                break;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int a, int[] xs, int[] ys, bool c)
                                     {
                                         var q = from x in xs where c orderby x descending select x;
                                         var j = from x in xs join y in ys on x equals y select x + a into g select g;
                                         var s = a switch { _ => 1 };
                                         int[] e = [..xs];

                                         switch (a)
                                         {
                                             case 1:
                                                 goto case 2;
                                             case 2:
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix keeps the comments in front of and after the parentheses of <c>goto case</c>, a collection-expression
    /// element, and a <c>select</c> clause, and adds no space next to them, in an interpolated string that spans lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-008")]
    public async Task FixKeepsTheCommentsAroundTheParenthesesInTheRemainingPositions()
    {
        const string source = """"
                              using System;
                              using System.Linq;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  static int N(int[] a) => a.Length;

                                  string M(int a, int[] xs) => $"""
                                      {N([/* a */{|RH3002:(a)|} /* b */])}
                                      {from x in xs select /* c */{|RH3002:(x + 1)|}/* d */}
                                      {N(() =>
                                      {
                                          switch (a)
                                          {
                                              case 1:
                                                  goto case /* e */{|RH3002:(2)|}/* f */;
                                              case 2:
                                                  break;
                                          }

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;
                                   using System.Linq;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       static int N(int[] a) => a.Length;

                                       string M(int a, int[] xs) => $"""
                                           {N([/* a */a /* b */])}
                                           {from x in xs select /* c */x + 1/* d */}
                                           {N(() =>
                                           {
                                               switch (a)
                                               {
                                                   case 1:
                                                       goto case /* e */2/* f */;
                                                   case 2:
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
    /// Verifies parentheses around an anonymous object member value and a <c>where</c> condition with a comment directly
    /// after the opening parenthesis are reported, and no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-009")]
    public async Task CommentInsideTheParenthesesInTheRemainingPositionsWithholdsTheCodeFix()
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(int a, int[] xs, bool c)
                                    {
                                        var o = new { V = {|RH3002:(/* x */ a)|} };
                                        var q = from x in xs where {|RH3002:(/* y */ c)|} select x + 1;
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies parentheses around a collection-expression element that hold a conditional directive are reported, and no
    /// code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-010")]
    public async Task ConditionalDirectiveInsideTheParenthesesOfACollectionElementIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        int[] e = [{|RH3002:(a
                                #if DEBUG
                                            + b
                                #endif
                                            )|}];
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies parentheses around a collection-expression element and an anonymous object member value that span two
    /// lines are reported and fixed, and the line break inside them stays, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3002-001")]
    [Requirement("RH3002-008")]
    public async Task MultiLineParenthesesInTheRemainingPositionsAreReportedAndFixed(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        int[] e = [{|RH3002:(a +
                                                    b)|}];
                                        var o = new { V = {|RH3002:(a *
                                                          b)|} };
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int b)
                                     {
                                         int[] e = [a +
                                                     b];
                                         var o = new { V = a *
                                                           b };
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        int[] e = [{|#0:(a)|}, {|#1:(a)|}, {|#2:(a)|}];
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         int[] e = [a, a, a];
                                     }
                                 }
                                 """;

        // Three identical elements of one collection expression are fixed together
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}