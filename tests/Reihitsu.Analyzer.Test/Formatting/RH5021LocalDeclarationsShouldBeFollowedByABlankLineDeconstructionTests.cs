using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5021LocalDeclarationsShouldBeFollowedByABlankLineAnalyzer"/> and
/// <see cref="RH5021LocalDeclarationsShouldBeFollowedByABlankLineCodeFixProvider"/> on deconstruction declarations: which
/// deconstructions count as local declarations in front of an expression statement, which are exempt as assignments, and where
/// the fix inserts the blank line behind one
/// </summary>
[TestClass]
public class RH5021LocalDeclarationsShouldBeFollowedByABlankLineDeconstructionTests : BatchCodeFixTestsBase<RH5021LocalDeclarationsShouldBeFollowedByABlankLineAnalyzer, RH5021LocalDeclarationsShouldBeFollowedByABlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: an expression statement behind a deconstruction declaration, a mixed one and one
    /// of discards included, is reported on its first token, and one behind a deconstructing assignment that holds no
    /// declaration is not; one fix per diagnostic and Fix All in one iteration give the same result
    /// </summary>
    /// <param name="endOfLine">Line break of the source and of the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5021-001")]
    [Requirement("RH5021-003")]
    [Requirement("SHARED-BLANK-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleExpressionStatementBehindDeconstructionDeclarationIsReported(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t)
                                    {
                                        var (b, c) = t;
                                        {|RH5021:M|}(b + c, f, t);

                                        (var h, f) = t;
                                        {|RH5021:M|}(h, f, t);

                                        var (_, _) = t;
                                        {|RH5021:a|}++;

                                        (a, f) = t;
                                        M(a, f, t);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int f, (int, int) t)
                                     {
                                         var (b, c) = t;

                                         M(b + c, f, t);

                                         (var h, f) = t;

                                         M(h, f, t);

                                         var (_, _) = t;

                                         a++;

                                         (a, f) = t;
                                         M(a, f, t);
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: behind a local declaration, a deconstructing assignment that holds no declaration
    /// is exempt as an assignment, and a deconstruction declaration is a local declaration and not checked
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5021-001")]
    [Requirement("RH5021-002")]
    [Requirement("SHARED-BLANK-009")]
    public async Task SpecExampleDeconstructingAssignmentIsExemptAndDeconstructionDeclarationIsNotChecked()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        var b = a;
                                        var c = a;
                                        (b, c) = (c, b);

                                        var (e, f) = t;
                                        (var g, b) = t;

                                        M(b + c + e + f + g, t);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a simple, a compound, and a deconstructing assignment behind a deconstruction declaration are exempt as
    /// behind a local declaration statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5021-002")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyNoDiagnosticForAssignmentsBehindDeconstructionDeclaration()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t)
                                    {
                                        var (b, c) = t;
                                        a = b;

                                        var (d, e) = t;
                                        a += d;

                                        (int g, int h) = t;
                                        (a, f) = t;

                                        M(a + c + e + g + h, f, t);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that deconstruction declarations directly behind each other are not checked, so a run of them stays together
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5021-001")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyNoDiagnosticForConsecutiveDeconstructionDeclarations()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t)
                                    {
                                        var (b, c) = t;
                                        (var h, f) = t;
                                        (int e, int g) = t;
                                        var (_, _) = t;

                                        M(b + c + h + e + g, f, t);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an expression statement behind a declaration inside a nested tuple of the left side, behind a declaration
    /// expression with a parenthesized designation as a tuple element, behind a nested designation, behind a chained
    /// deconstruction whose outer left side declares, and behind a mixed left side whose only declaration designates a
    /// discard, is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5021-001")]
    [Requirement("RH5021-003")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyDiagnosticForExpressionStatementBehindNestedAndChainedDeconstructionDeclarations()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t, (int, (int, int)) n)
                                    {
                                        (f, (var i, _)) = n;
                                        {|RH5021:a|}++;

                                        (f, var (j, k)) = n;
                                        {|RH5021:a|}++;

                                        var (l, (m, o)) = n;
                                        {|RH5021:a|}++;

                                        var (b, c) = (a, f) = t;
                                        {|RH5021:a|}++;

                                        (var _, f) = t;
                                        {|RH5021:a|}++;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int f, (int, int) t, (int, (int, int)) n)
                                     {
                                         (f, (var i, _)) = n;

                                         a++;

                                         (f, var (j, k)) = n;

                                         a++;

                                         var (l, (m, o)) = n;

                                         a++;

                                         var (b, c) = (a, f) = t;

                                         a++;

                                         (var _, f) = t;

                                         a++;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that an expression statement behind a deconstructing assignment without a declaration, or behind an expression
    /// statement that declares a variable elsewhere than as an element of a deconstruction's left side, is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyNoDiagnosticBehindDeconstructingAssignmentOrDeclarationOutsideTheLeftSide()
    {
        const string testCode = """
                                class C
                                {
                                    private readonly int[] _arr = new int[1];

                                    void M(int a, int f, (int, int) t, (int, (int, int)) n, string s, object o)
                                    {
                                        (_, _) = t;
                                        a++;
                                        (a, (f, _)) = n;
                                        a++;
                                        (_arr[N(out var x)], f) = t;
                                        a++;
                                        (a, f) = (N(out var y), 1);
                                        a++;
                                        a = N(out var z);
                                        a++;
                                        int.TryParse(s, out var p);
                                        a++;
                                        _ = o is int q;
                                        a++;
                                    }

                                    int N(out int x)
                                    {
                                        x = 0;

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a call that declares a variable through an <c>out var</c> argument is an expression statement, not a local
    /// declaration, so it is reported behind a local declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5021-001")]
    [Requirement("RH5021-003")]
    public async Task VerifyDiagnosticForOutVarCallBehindLocalDeclaration()
    {
        const string testCode = """
                                class C
                                {
                                    void M(string s)
                                    {
                                        var b = s;
                                        {|#0:int|}.TryParse(b, out var p);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(string s)
                                     {
                                         var b = s;

                                         int.TryParse(b, out var p);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5021LocalDeclarationsShouldBeFollowedByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the specification example of a labeled deconstruction: it is a labeled statement, not a local declaration, so
    /// the expression statement behind the local declaration that follows it is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-009")]
    public async Task SpecExampleExpressionStatementBehindLocalDeclarationBehindLabeledDeconstructionIsReported()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        a++;
                                        L: var (b, c) = t;
                                        var d = b + c;
                                        {|#0:M|}(d, t);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, (int, int) t)
                                     {
                                         a++;
                                         L: var (b, c) = t;
                                         var d = b + c;

                                         M(d, t);
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5021LocalDeclarationsShouldBeFollowedByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an expression statement directly behind a labeled deconstruction is not reported, because the labeled
    /// statement in front of it is not a local declaration
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyNoDiagnosticForExpressionStatementBehindLabeledDeconstruction()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        a++;
                                        L: var (b, c) = t;
                                        M(b + c, t);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an expression statement behind a deconstruction declaration of a switch section is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5021-001")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyDiagnosticForExpressionStatementBehindDeconstructionDeclarationInSwitchSection()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                var (b, c) = t;
                                                {|#0:M|}(b + c, t);

                                                break;
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, (int, int) t)
                                     {
                                         switch (a)
                                         {
                                             case 1:
                                                 var (b, c) = t;

                                                 M(b + c, t);

                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5021LocalDeclarationsShouldBeFollowedByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that an expression statement directly behind a conditional group behind a deconstruction declaration is not
    /// reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-003")]
    public async Task VerifyNoDiagnosticWhenExpressionStatementDirectlyFollowsEndIfDirectiveBehindDeconstructionDeclaration()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        var (b, c) = t;
                                #if DEBUG
                                        a++;
                                #endif
                                        M(b + c, t);
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that one application of the fix inserts exactly one blank line above a line comment between a deconstruction
    /// declaration and the expression statement behind it, and below the end-of-line comment of the deconstruction declaration,
    /// which stays on its line, also when the deconstruction declaration spans several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyFixInsertsOneBlankLineAroundCommentsBehindDeconstructionDeclaration()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        var (b, c) = t;
                                        // why
                                        {|RH5021:a|}++;

                                        (var d, var e) = t; // after
                                        {|RH5021:a|}++;

                                        (var o,
                                         var p) = t;
                                        {|RH5021:M|}(b + c + d + e + o + p, t);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, (int, int) t)
                                     {
                                         var (b, c) = t;

                                         // why
                                         a++;

                                         (var d, var e) = t; // after

                                         a++;

                                         (var o,
                                          var p) = t;

                                         M(b + c + d + e + o + p, t);
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 3;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the analyzer side of the line-break example: an expression statement on the line of a deconstruction
    /// declaration's closing line, and one behind the closing line of a multi-line comment that starts behind a deconstruction
    /// declaration, are reported, and the fixes move the one behind the comment to a line of its own below a blank line, in an
    /// interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyFixMovesExpressionStatementBehindCommentTailOfDeconstructionDeclarationToItsOwnLine()
    {
        const string testCode = """"
                                class C
                                {
                                    static int N(System.Func<int> f) => f();

                                    void M(int a, (int, int) t)
                                    {
                                        a++;
                                        ; var (b, c) = t;
                                        {|RH5021:a|}++;
                                        _ = b + c;
                                    }

                                    string P(int a, (int, int) t) => $"""
                                        {N(() =>
                                        {
                                            var (f, g) = t; /* y
                                            */ {|RH5021:a|}++;

                                            return f + g;
                                        })}
                                        """;
                                }
                                """";
        const string fixedCode = """"
                                 class C
                                 {
                                     static int N(System.Func<int> f) => f();

                                     void M(int a, (int, int) t)
                                     {
                                         a++;
                                         ; var (b, c) = t;

                                         a++;
                                         _ = b + c;
                                     }

                                     string P(int a, (int, int) t) => $"""
                                         {N(() =>
                                         {
                                             var (f, g) = t; /* y
                                             */

                                             a++;

                                             return f + g;
                                         })}
                                         """;
                                 }
                                 """";

        await Verify(testCode, fixedCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t)
                                    {
                                        var (b, c) = t;
                                        {|#0:M|}(b + c, f, t);
                                        (var h, f) = t;
                                        {|#1:M|}(h, f, t);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int f, (int, int) t)
                                     {
                                         var (b, c) = t;

                                         M(b + c, f, t);
                                         (var h, f) = t;

                                         M(h, f, t);
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5021LocalDeclarationsShouldBeFollowedByABlankLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}