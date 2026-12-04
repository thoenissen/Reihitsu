using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Clarity;
using Reihitsu.Analyzer.Rules.Clarity;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Clarity;

/// <summary>
/// Test methods for <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer"/> and <see cref="RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider"/> on parentheses around an operand of a binary operator, the left operand of <c>is</c> and <c>as</c>, the operand of a prefix operator, the receiver of a conditional access, the further primary contents, and the negated literal 2147483648
/// </summary>
[TestClass]
public class RH3002StatementMustNotUseUnnecessaryParenthesesOperandTests : BatchCodeFixTestsBase<RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer, RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example of operands: parentheses around a primary operand of a binary operator, the left
    /// operand of <c>as</c> and of <c>is</c> with a type, a constant, a declaration, and a negated pattern, and the operand
    /// of a prefix <c>!</c>, <c>-</c>, <c>+</c>, <c>~</c>, <c>++</c>, and <c>--</c> are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    [Requirement("RH3002-007")]
    public async Task ParenthesesAroundPrimaryOperandsAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, bool d, int a, string s, object o)
                                    {
                                        var x1 = a + {|RH3002:(a)|};
                                        var x2 = {|RH3002:(a)|} + a;
                                        var x3 = c && {|RH3002:(d)|};
                                        var x4 = {|RH3002:(s)|} ?? string.Empty;
                                        var x5 = a * {|RH3002:(sizeof(int))|};
                                        var x6 = {|RH3002:(o)|} as string;
                                        var x7 = {|RH3002:(o)|} is string;
                                        var x8 = {|RH3002:(o)|} is null;
                                        var x13 = {|RH3002:(o)|} is string t;
                                        var x14 = {|RH3002:(o)|} is not null;
                                        var x15 = {|RH3002:(typeof(int))|} == {|RH3002:($"{a}")|}.GetType();
                                        var x9 = !{|RH3002:(c)|};
                                        var x10 = -{|RH3002:(a)|};
                                        var x11 = +{|RH3002:(a)|};
                                        var x12 = ~{|RH3002:(a)|};
                                        ++{|RH3002:(a)|};
                                        --{|RH3002:(a)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool c, bool d, int a, string s, object o)
                                     {
                                         var x1 = a + a;
                                         var x2 = a + a;
                                         var x3 = c && d;
                                         var x4 = s ?? string.Empty;
                                         var x5 = a * sizeof(int);
                                         var x6 = o as string;
                                         var x7 = o is string;
                                         var x8 = o is null;
                                         var x13 = o is string t;
                                         var x14 = o is not null;
                                         var x15 = typeof(int) == $"{a}".GetType();
                                         var x9 = !c;
                                         var x10 = -a;
                                         var x11 = +a;
                                         var x12 = ~a;
                                         ++a;
                                         --a;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example of the further primary contents: parentheses around a <c>typeof</c>,
    /// <c>default</c>, <c>sizeof</c>, <c>checked</c>, and <c>unchecked</c> expression, an interpolated string, and an
    /// anonymous object creation as a receiver, around the receiver of <c>?.</c> and <c>?[]</c>, and around a
    /// <c>default</c> expression as the operand of <c>await</c> are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundFurtherPrimaryReceiversAndConditionalAccessReceiversAreReportedAndFixed()
    {
        const string testCode = """
                                using System.Threading.Tasks;

                                class C
                                {
                                    async Task M<T>(int a, string s, int[] xs)
                                    {
                                        var r1 = {|RH3002:(typeof(int))|}.Name;
                                        var r2 = {|RH3002:(default(T))|}?.ToString();
                                        var r3 = {|RH3002:(sizeof(int))|}.ToString();
                                        var r4 = {|RH3002:(checked(a + 1))|}.ToString();
                                        var r5 = {|RH3002:(unchecked(a + 1))|}.ToString();
                                        var r6 = {|RH3002:($"x{a}")|}.Length;
                                        var r7 = {|RH3002:(new { A = 1 })|}.A;
                                        var r8 = {|RH3002:(s)|}?.Length;
                                        var r9 = {|RH3002:(xs)|}?[0];
                                        await {|RH3002:(default(ValueTask))|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 using System.Threading.Tasks;

                                 class C
                                 {
                                     async Task M<T>(int a, string s, int[] xs)
                                     {
                                         var r1 = typeof(int).Name;
                                         var r2 = default(T)?.ToString();
                                         var r3 = sizeof(int).ToString();
                                         var r4 = checked(a + 1).ToString();
                                         var r5 = unchecked(a + 1).ToString();
                                         var r6 = $"x{a}".Length;
                                         var r7 = new { A = 1 }.A;
                                         var r8 = s?.Length;
                                         var r9 = xs?[0];
                                         await default(ValueTask);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example: the operand of a cast is no position of the requirement, so its parentheses
    /// are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundTheOperandOfACastAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        return (int)(a);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies parentheses around both operands of <c>+</c>, <c>-</c>, <c>*</c>, <c>/</c>, and <c>%</c> are reported and
    /// fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundBothOperandsOfArithmeticOperatorsAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        var r1 = {|RH3002:(a)|} + {|RH3002:(b)|};
                                        var r2 = {|RH3002:(a)|} - {|RH3002:(b)|};
                                        var r3 = {|RH3002:(a)|} * {|RH3002:(b)|};
                                        var r4 = {|RH3002:(a)|} / {|RH3002:(b)|};
                                        var r5 = {|RH3002:(a)|} % {|RH3002:(b)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int b)
                                     {
                                         var r1 = a + b;
                                         var r2 = a - b;
                                         var r3 = a * b;
                                         var r4 = a / b;
                                         var r5 = a % b;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies parentheses around both operands of <c>&lt;&lt;</c>, <c>&gt;&gt;</c>, and <c>&gt;&gt;&gt;</c> are reported
    /// and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundBothOperandsOfShiftOperatorsAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        var r1 = {|RH3002:(a)|} << {|RH3002:(b)|};
                                        var r2 = {|RH3002:(a)|} >> {|RH3002:(b)|};
                                        var r3 = {|RH3002:(a)|} >>> {|RH3002:(b)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int b)
                                     {
                                         var r1 = a << b;
                                         var r2 = a >> b;
                                         var r3 = a >>> b;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies parentheses around both operands of <c>&lt;</c>, <c>&gt;</c>, <c>&lt;=</c>, <c>&gt;=</c>, <c>==</c>, and
    /// <c>!=</c> are reported and fixed, each comparison in a statement of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundBothOperandsOfRelationalAndEqualityOperatorsAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        var r1 = {|RH3002:(a)|} < {|RH3002:(b)|};
                                        var r2 = {|RH3002:(a)|} > {|RH3002:(b)|};
                                        var r3 = {|RH3002:(a)|} <= {|RH3002:(b)|};
                                        var r4 = {|RH3002:(a)|} >= {|RH3002:(b)|};
                                        var r5 = {|RH3002:(a)|} == {|RH3002:(b)|};
                                        var r6 = {|RH3002:(a)|} != {|RH3002:(b)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int b)
                                     {
                                         var r1 = a < b;
                                         var r2 = a > b;
                                         var r3 = a <= b;
                                         var r4 = a >= b;
                                         var r5 = a == b;
                                         var r6 = a != b;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies parentheses around both operands of <c>&amp;</c>, <c>|</c>, <c>^</c>, <c>&amp;&amp;</c>, <c>||</c>, and
    /// <c>??</c> are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundBothOperandsOfLogicalAndCoalescingOperatorsAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, bool d, string s, string t)
                                    {
                                        var r1 = {|RH3002:(c)|} & {|RH3002:(d)|};
                                        var r2 = {|RH3002:(c)|} | {|RH3002:(d)|};
                                        var r3 = {|RH3002:(c)|} ^ {|RH3002:(d)|};
                                        var r4 = {|RH3002:(c)|} && {|RH3002:(d)|};
                                        var r5 = {|RH3002:(c)|} || {|RH3002:(d)|};
                                        var r6 = {|RH3002:(s)|} ?? {|RH3002:(t)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool c, bool d, string s, string t)
                                     {
                                         var r1 = c & d;
                                         var r2 = c | d;
                                         var r3 = c ^ d;
                                         var r4 = c && d;
                                         var r5 = c || d;
                                         var r6 = s ?? t;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies parentheses around each primary content as an operand are reported and fixed: a literal,
    /// <see langword="this"/>, an invocation, a member access, an element access, an
    /// object creation, an anonymous object creation, a regular, a verbatim, and a raw interpolated string, and a
    /// <c>typeof</c>, <c>default</c>, <c>sizeof</c>, <c>checked</c>, and <c>unchecked</c> expression
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundEachPrimaryContentAsAnOperandAreReportedAndFixed()
    {
        const string testCode = """"
                                class C
                                {
                                    int F() => 1;

                                    void M<T>(int a, string s, int[] xs, object o)
                                    {
                                        var b1 = a + {|RH3002:(1)|};
                                        var b3 = {|RH3002:(this)|} == o;
                                        var b4 = a + {|RH3002:(F())|};
                                        var b5 = a + {|RH3002:(s.Length)|};
                                        var b6 = a + {|RH3002:(xs[0])|};
                                        var b7 = o == {|RH3002:(new object())|};
                                        var b8 = o == {|RH3002:(new { A = 1 })|};
                                        var b9 = s + {|RH3002:($"x{a}")|};
                                        var b10 = s + {|RH3002:($@"x{a}")|};
                                        var b11 = s + {|RH3002:($"""x{a}""")|};
                                        var b12 = o == {|RH3002:(typeof(int))|};
                                        var b13 = o ?? {|RH3002:(default(T))|};
                                        var b14 = a + {|RH3002:(sizeof(int))|};
                                        var b15 = a + {|RH3002:(checked(a + 1))|};
                                        var b16 = a + {|RH3002:(unchecked(a + 1))|};
                                    }
                                }
                                """";

        const string fixedCode = """"
                                 class C
                                 {
                                     int F() => 1;

                                     void M<T>(int a, string s, int[] xs, object o)
                                     {
                                         var b1 = a + 1;
                                         var b3 = this == o;
                                         var b4 = a + F();
                                         var b5 = a + s.Length;
                                         var b6 = a + xs[0];
                                         var b7 = o == new object();
                                         var b8 = o == new { A = 1 };
                                         var b9 = s + $"x{a}";
                                         var b10 = s + $@"x{a}";
                                         var b11 = s + $"""x{a}""";
                                         var b12 = o == typeof(int);
                                         var b13 = o ?? default(T);
                                         var b14 = a + sizeof(int);
                                         var b15 = a + checked(a + 1);
                                         var b16 = a + unchecked(a + 1);
                                     }
                                 }
                                 """";

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies parentheses around content that is not primary as an operand of a binary operator are not reported: a
    /// conditional, cast, <c>switch</c>, unary, assignment, <c>is</c>, <c>await</c>, query, <c>with</c>, and lambda
    /// expression, a conditional access, a postfix <c>!</c> and <c>++</c>, and an array creation with and without a size
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundNonPrimaryContentAsABinaryOperandAreNotReported()
    {
        const string testCode = """
                                using System;
                                using System.Linq;
                                using System.Threading.Tasks;

                                record R;

                                class C
                                {
                                    async Task M(bool c, bool d, int a, object o, string s, int[] xs, Task<int> t, R r, Func<int, int> f)
                                    {
                                        var n1 = a + (c ? 1 : 2);
                                        var n2 = a + ((int)o);
                                        var n3 = a + (a switch { _ => 1 });
                                        var n4 = (-a) + 1;
                                        var n5 = (!c) && d;
                                        var n6 = (a = 1) + 1;
                                        var n7 = (o is int) == c;
                                        var n8 = (await t) + 1;
                                        var n9 = (from x in xs select x) == null;
                                        var n10 = (r with { }) == r;
                                        var n11 = f ?? (x => x);
                                        var n12 = (s?.Length) ?? 0;
                                        var n13 = (s!) + "x";
                                        var n14 = (a++) + 1;
                                        var n15 = (new int[1]) == null;
                                        var n16 = (new[] { 1 }) == null;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies parentheses around content that is not primary as the operand of a prefix operator are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundNonPrimaryContentAsThePrefixOperandAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, bool d, int a, int b, object o, string s)
                                    {
                                        var p1 = !(c && d);
                                        var p2 = -(a + b);
                                        var p3 = +(c ? a : b);
                                        var p4 = ~(a | b);
                                        var p5 = !(o is string);
                                        var p6 = -(s?.Length ?? 0);
                                        var p7 = -(-a);
                                        var p8 = !((bool)o);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies parentheses around content that is not primary as the left operand of <c>is</c> and <c>as</c> and as the
    /// receiver of a conditional access are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundNonPrimaryContentBeforeIsAsAndAConditionalAccessAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, int a, int b, object o, string s, int[] xs, int[] ys)
                                    {
                                        var i1 = (a + b) is int;
                                        var i2 = (c ? o : s) as string;
                                        var i3 = (s?.Length) is null;
                                        var i4 = (o ?? s) is string t;
                                        var q1 = (s?.Length)?.ToString();
                                        var q2 = (o ?? s)?.ToString();
                                        var q3 = (c ? s : null)?.Length;
                                        var q4 = (xs ?? ys)?[0];
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a parenthesized pattern behind <c>is</c> is not reported, while the parentheses around the left operand in
    /// front of it are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesizedPatternBehindIsIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(object o)
                                    {
                                        var a = {|RH3002:(o)|} is (null);
                                        var b = {|RH3002:(o)|} is (string or int);
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(object o)
                                     {
                                         var a = o is (null);
                                         var b = o is (string or int);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies both of two nested pairs around a name as an operand are reported, and Fix All removes both in one pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task NestedParenthesesAroundAPrimaryOperandAreAllReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, int a, int b, object o)
                                    {
                                        var r1 = !{|RH3002:({|RH3002:(c)|})|};
                                        var r2 = a + {|RH3002:({|RH3002:(b)|})|};
                                        var r3 = -{|RH3002:({|RH3002:(a)|})|};
                                        var r4 = {|RH3002:({|RH3002:(o)|})|} is string;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool c, int a, int b, object o)
                                     {
                                         var r1 = !c;
                                         var r2 = a + b;
                                         var r3 = -a;
                                         var r4 = o is string;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, static config => config.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies three pairs around the same name on one line are all reported, and Fix All removes each of them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-002")]
    public async Task ParenthesesAroundTheSameOperandThreeTimesOnOneLineAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a)
                                    {
                                        return {|RH3002:(a)|} + {|RH3002:(a)|} * {|RH3002:(a)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     int M(int a)
                                     {
                                         return a + a * a;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix separates the content from <c>is</c> and <c>as</c> written directly behind the parentheses with one
    /// space, and adds none next to an operator, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3002-008")]
    public async Task FixSeparatesTheContentFromAKeywordWrittenDirectlyBehindTheParentheses(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool M(bool c, int a, int b, object o, string s)
                                    {
                                        var r1 = {|RH3002:(o)|}is string;
                                        var r2 = {|RH3002:(o)|}as string;
                                        var r3 = {|RH3002:(a)|}+{|RH3002:(b)|};
                                        var r4 = {|RH3002:(s)|}??s;
                                        return!{|RH3002:(c)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(bool c, int a, int b, object o, string s)
                                     {
                                         var r1 = o is string;
                                         var r2 = o as string;
                                         var r3 = a+b;
                                         var r4 = s??s;
                                         return!c;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix keeps the comments in front of and after the parentheses of an operand: between an operator and the
    /// parentheses, after the parentheses, and at the end of the line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-008")]
    public async Task FixKeepsTheCommentsAroundTheParenthesesOfAnOperand()
    {
        const string testCode = """
                                class C
                                {
                                    void M(bool c, int a, int b)
                                    {
                                        var r1 = a + /* c */{|RH3002:(b)|};
                                        var r2 = !/* c */{|RH3002:(c)|};
                                        var r3 = {|RH3002:(a)|}/* c */ + b;
                                        var r4 = {|RH3002:(a)|} // c
                                                 + b;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(bool c, int a, int b)
                                     {
                                         var r1 = a + /* c */b;
                                         var r2 = !/* c */c;
                                         var r3 = a/* c */ + b;
                                         var r4 = a // c
                                                  + b;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the fix keeps a <c>#pragma</c> directive and an <c>#if</c> group with excluded code that stand between an
    /// operator and the parentheses of its operand, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">The line ending of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH3002-008")]
    public async Task FixKeepsTheDirectivesInFrontOfTheParenthesesOfAnOperand(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int b)
                                    {
                                        var r1 = a +
                                #pragma warning disable CS0168
                                            {|RH3002:(b)|};
                                        var r2 = a +
                                #if DEBUG
                                            1 +
                                #endif
                                            {|RH3002:(b)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int b)
                                     {
                                         var r1 = a +
                                 #pragma warning disable CS0168
                                             b;
                                         var r2 = a +
                                 #if DEBUG
                                             1 +
                                 #endif
                                             b;
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies parentheses around an operand with a comment directly after the opening parenthesis are reported, and no
    /// code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-009")]
    public async Task CommentInsideTheParenthesesOfAnOperandWithholdsTheCodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        return a + {|RH3002:(/* x */ b)|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies parentheses around an operand whose excluded code stands behind <c>#if DEBUG</c> inside them are reported
    /// without a code fix when the build compiles a name inside them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-010")]
    public async Task ConditionalDirectiveInsideTheParenthesesOfAnOperandIsReportedWithoutCodeFix()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        return a * {|RH3002:(b
                                #if DEBUG
                                            + 1
                                #endif
                                            )|};
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies parentheses around an operand that hold a conditional directive are not reported when the build compiles a
    /// binary expression inside them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-010")]
    public async Task ConditionalDirectiveInsideTheParenthesesOfAnOperandAroundActiveBinaryCodeIsNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    int M(int a, int b)
                                    {
                                        return a * (b
                                #if DEBUG
                                            + 1
                                #endif
                                            );
                                    }
                                }
                                """;

        await VerifyWithPreprocessorSymbols(testCode, "DEBUG");
    }

    /// <summary>
    /// Verifies the specification example: parentheses around the literal 2147483648 without a suffix as the operand of a
    /// prefix <c>-</c> are not reported, in decimal, hexadecimal, and binary notation, with digit separators, as an
    /// argument, and inside another negation
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-012")]
    public async Task ParenthesesThatKeepTheNegatedLiteral2147483648ALongAreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    static string N(int x) => "int";

                                    static string N(long x) => "long";

                                    void M()
                                    {
                                        var v = -(2147483648);
                                        var h = -(0x80000000);
                                        var b = -(0b1000_0000_0000_0000_0000_0000_0000_0000);
                                        var s = -(2_147_483_648);
                                        var n = N(-(2147483648));
                                        var d = -(-(2147483648));
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the specification example: a pair inside such a pair, a suffixed literal, another value, and the literal
    /// as the operand of <c>+</c> and of a binary <c>-</c> are reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-012")]
    [Requirement("RH3002-006")]
    public async Task ParenthesesAroundOtherNegatedLiteralsAndOtherOperatorsAreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        var w = -({|RH3002:(2147483648)|});
                                        var l = -{|RH3002:(2147483648L)|};
                                        var u = -{|RH3002:(2147483648U)|};
                                        var k = -{|RH3002:(1)|};
                                        var p = +{|RH3002:(2147483648)|};
                                        var r = a - {|RH3002:(2147483648)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         var w = -(2147483648);
                                         var l = -2147483648L;
                                         var u = -2147483648U;
                                         var k = -1;
                                         var p = +2147483648;
                                         var r = a - 2147483648;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies parentheses around 2147483648 in further notations as the operand of a prefix <c>-</c> are not reported: an
    /// upper-case hexadecimal and binary prefix, a hexadecimal literal with a separator and with a leading zero, a space
    /// between the operator and the parentheses, and a negation that is itself an operand
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-012")]
    public async Task ParenthesesAroundFurtherNotationsOfTheNegatedLiteral2147483648AreNotReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(long a)
                                    {
                                        var h1 = -(0X80000000);
                                        var b1 = -(0B10000000000000000000000000000000);
                                        var h2 = -(0x8000_0000);
                                        var h3 = -(0x080000000);
                                        var s1 = - (2147483648);
                                        var o1 = a - -(2147483648);
                                        var o2 = a + -(2147483648);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies parentheses around a negated literal next to 2147483648 are reported and fixed: the values 2147483647 and
    /// 2147483649, a real literal of the same value, and the value with a lower-case or a hexadecimal suffixed form
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-012")]
    public async Task ParenthesesAroundNegatedLiteralsNextTo2147483648AreReportedAndFixed()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var v1 = -{|RH3002:(2147483647)|};
                                        var v2 = -{|RH3002:(2147483649)|};
                                        var v3 = -{|RH3002:(2147483648.0)|};
                                        var v4 = -{|RH3002:(2147483648D)|};
                                        var v5 = -{|RH3002:(2147483648u)|};
                                        var v6 = -{|RH3002:(0x80000000L)|};
                                        var v7 = -{|RH3002:(0x80000000U)|};
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                         var v1 = -2147483647;
                                         var v2 = -2147483649;
                                         var v3 = -2147483648.0;
                                         var v4 = -2147483648D;
                                         var v5 = -2147483648u;
                                         var v6 = -0x80000000L;
                                         var v7 = -0x80000000U;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that of three nested pairs around the negated literal 2147483648 the two inner pairs are reported, and Fix
    /// All leaves the outermost pair
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH3002-012")]
    [Requirement("RH3002-006")]
    public async Task NestedParenthesesAroundTheNegatedLiteral2147483648KeepTheOutermostPair()
    {
        const string testCode = """
                                class C
                                {
                                    void M()
                                    {
                                        var v = -({|RH3002:({|RH3002:(2147483648)|})|});
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     void M()
                                     {
                                         var v = -(2147483648);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    bool M(bool c, int a, object o)
                                    {
                                        return {|#0:(o)|} is string && !{|#1:(c)|} && a + {|#2:(a)|} > 0;
                                    }
                                }
                                """;

        const string fixedCode = """
                                 class C
                                 {
                                     bool M(bool c, int a, object o)
                                     {
                                         return o is string && !c && a + a > 0;
                                     }
                                 }
                                 """;

        // Operands of three different operators in one expression are fixed together
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}