using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer"/> and
/// <see cref="RH5029LocalDeclarationsShouldBePrecededByABlankLineCodeFixProvider"/> on deconstruction declarations: which
/// deconstructions count as local declarations, and where the fix inserts the blank line in front of one
/// </summary>
[TestClass]
public class RH5029LocalDeclarationsShouldBePrecededByABlankLineDeconstructionTests : BatchCodeFixTestsBase<RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer, RH5029LocalDeclarationsShouldBePrecededByABlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: deconstruction declarations, a mixed one and one of discards included, are local
    /// declarations, reported on their first token behind another kind of statement and not behind a declaration, and
    /// deconstructing assignments that hold no declaration are not; one fix per diagnostic and Fix All in one iteration give
    /// the same result
    /// </summary>
    /// <param name="endOfLine">Line break of the source and of the fixed source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    [Requirement("RH5029-002")]
    [Requirement("SHARED-BLANK-009")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task SpecExampleDeconstructionDeclarationsAreLocalDeclarations(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t)
                                    {
                                        a++;
                                        {|RH5029:var|} (b, c) = t;
                                        var d = b + c;

                                        M(d, f, t);
                                        {|RH5029:(|}var h, f) = t;

                                        M(h, f, t);
                                        {|RH5029:var|} (_, _) = t;
                                        (int e, int g) = t;

                                        M(e + g, f, t);
                                        (a, f) = t;
                                        (_, _) = t;
                                        M(a, f, t);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int f, (int, int) t)
                                     {
                                         a++;

                                         var (b, c) = t;
                                         var d = b + c;

                                         M(d, f, t);

                                         (var h, f) = t;

                                         M(h, f, t);

                                         var (_, _) = t;
                                         (int e, int g) = t;

                                         M(e + g, f, t);
                                         (a, f) = t;
                                         (_, _) = t;
                                         M(a, f, t);
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a tuple of declarations is reported on its opening parenthesis, and that a mixed left side whose only
    /// declaration designates a discard counts as a deconstruction declaration all the same
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    [Requirement("RH5029-002")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyDiagnosticForTupleOfDeclarationsAndDeclaredDiscardsOnOpeningParenthesis()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t)
                                    {
                                        a++;
                                        {|RH5029:(|}int e, int g) = t;
                                        a++;
                                        {|RH5029:(|}var _, f) = t;
                                        a++;
                                        {|RH5029:(|}int _, f) = t;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int f, (int, int) t)
                                     {
                                         a++;

                                         (int e, int g) = t;
                                         a++;

                                         (var _, f) = t;
                                         a++;

                                         (int _, f) = t;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a declaration inside a nested tuple of the left side, a declaration expression with a parenthesized
    /// designation as a tuple element, a nested designation, and a chained deconstruction whose outer left side declares are
    /// all reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    [Requirement("RH5029-002")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyDiagnosticForNestedAndChainedDeconstructionDeclarations()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t, (int, (int, int)) n)
                                    {
                                        a++;
                                        {|RH5029:(|}f, (var i, _)) = n;
                                        a++;
                                        {|RH5029:(|}f, var (j, k)) = n;
                                        a++;
                                        {|RH5029:var|} (l, (m, o)) = n;
                                        a++;
                                        {|RH5029:var|} (b, c) = (a, f) = t;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int f, (int, int) t, (int, (int, int)) n)
                                     {
                                         a++;

                                         (f, (var i, _)) = n;
                                         a++;

                                         (f, var (j, k)) = n;
                                         a++;

                                         var (l, (m, o)) = n;
                                         a++;

                                         var (b, c) = (a, f) = t;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that deconstructing assignments whose left side holds no declaration expression are not reported, also with
    /// a nested tuple on the left side
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyNoDiagnosticForDeconstructingAssignmentsWithoutDeclaration()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t, (int, (int, int)) n)
                                    {
                                        a++;
                                        (a, f) = t;
                                        a++;
                                        (_, _) = t;
                                        a++;
                                        (a, (f, _)) = n;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that an expression statement that declares a variable elsewhere than as an element of a deconstruction's
    /// left side is not reported: inside a left element, on the right side, through an <c>out var</c> argument, or through a
    /// pattern variable
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyNoDiagnosticForDeclarationOutsideTheLeftSideOfADeconstruction()
    {
        const string testCode = """
                                class C
                                {
                                    private readonly int[] _arr = new int[1];

                                    void M(int a, int f, (int, int) t, string s, object o)
                                    {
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
    /// Verifies that a deconstruction declaration behind a local declaration statement, behind another deconstruction
    /// declaration, and a local declaration statement behind a deconstruction declaration are not reported, so a run of
    /// declarations stays together whichever syntax declares its variables
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyNoDiagnosticForDeconstructionDeclarationsInARunOfDeclarations()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, int f, (int, int) t)
                                    {
                                        var b = a;
                                        var (c, d) = t;
                                        (var h, f) = t;
                                        const int e = 1;
                                        (int g, int i) = t;
                                        var j = c + d + e + g + h + i;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that a deconstruction declaration behind another statement of a switch section is reported, and one that is
    /// the first statement of its section is not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5029-001")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyDiagnosticForDeconstructionDeclarationInSwitchSection()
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
                                                a++;
                                                {|RH5029:var|} (d, e) = t;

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
                                                 a++;

                                                 var (d, e) = t;

                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the specification example of a labeled deconstruction: it is a labeled statement, not a local declaration, so
    /// it is not reported and the local declaration behind it is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-009")]
    public async Task SpecExampleLabeledDeconstructionIsNotALocalDeclaration()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        a++;
                                        L: var (b, c) = t;
                                        {|#0:var|} d = b + c;
                                        M(d, t);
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

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a deconstruction declaration that is the embedded statement of an <c>if</c> statement, and one among the
    /// top-level statements, are not reported, because neither stands in a block or a switch section
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-002")]
    public async Task VerifyNoDiagnosticForDeconstructionDeclarationOutsideAStatementList()
    {
        const string embeddedCode = """
                                    class C
                                    {
                                        void M(int a, (int, int) t)
                                        {
                                            if (a > 0) var (b, c) = t;
                                        }
                                    }
                                    """;
        const string topLevelCode = """
                                    System.Console.WriteLine("Before");
                                    var (a, b) = (1, 2);
                                    System.Console.WriteLine(a + b);
                                    """;

        await Verify(embeddedCode);
        await Verify(topLevelCode, test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that a deconstruction declaration directly behind a conditional group is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-003")]
    public async Task VerifyNoDiagnosticWhenDeconstructionDeclarationDirectlyFollowsEndIfDirective()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        a++;
                                #if DEBUG
                                        a++;
                                #endif
                                        var (b, c) = t;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies that one application of the fix inserts exactly one blank line above a block comment that starts the reported
    /// deconstruction declaration's line, and above a line comment on its own line in front of it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyFixInsertsOneBlankLineAboveCommentsInFrontOfDeconstructionDeclaration()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        a++;
                                        /* block */ {|RH5029:(|}int e, int g) = t;
                                        a++;
                                        // why
                                        {|RH5029:var|} (b, c) = t;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, (int, int) t)
                                     {
                                         a++;

                                         /* block */ (int e, int g) = t;
                                         a++;

                                         // why
                                         var (b, c) = t;
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 2;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies that the fix inserts the blank line below the line of the statement in front, whose end-of-line comment stays
    /// on its line, for a deconstruction declaration written on one line and on several lines
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyFixInsertsBlankLineBehindEndOfLineCommentInFrontOfDeconstructionDeclaration()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a, (int, int) t)
                                    {
                                        a++; // first
                                        {|RH5029:var|} (b, c) = t;
                                        a++; // second
                                        {|RH5029:(|}var o,
                                         var p) = t;
                                        a++;
                                        {|RH5029:var|} (q, r) =
                                            t;
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, (int, int) t)
                                     {
                                         a++; // first

                                         var (b, c) = t;
                                         a++; // second

                                         (var o,
                                          var p) = t;
                                         a++;

                                         var (q, r) =
                                             t;
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that inside an object initializer the moved deconstruction declaration, whose first token is the opening
    /// parenthesis of its tuple, takes the column one level below the line of its block's opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyDiagnosticWhenDeconstructionDeclarationInsideObjectInitializerSharesTheLineOfTheStatementInFront()
    {
        const string testCode = """
                                internal class RH5029
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = () =>
                                        {
                                                                          Consume(); {|#0:(|}var value, var other) = GetPair();
                                        }
                                    };

                                    private static (string, string) GetPair()
                                    {
                                        return (string.Empty, string.Empty);
                                    }

                                    private static void Consume()
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action Handler { get; set; }
                                }
                                """;
        const string fixedCode = """
                                 internal class RH5029
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = () =>
                                         {
                                                                           Consume();

                                             (var value, var other) = GetPair();
                                         }
                                     };

                                     private static (string, string) GetPair()
                                     {
                                         return (string.Empty, string.Empty);
                                     }

                                     private static void Consume()
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action Handler { get; set; }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies the analyzer side of the line-break example: a deconstruction declaration behind an empty statement on its
    /// line, and one behind the closing line of a multi-line comment that starts behind the statement in front, are reported,
    /// and the fixes move each to a line of its own below a blank line, in an interpolated string that spans lines, where
    /// RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-BLANK-009")]
    public async Task VerifyFixMovesDeconstructionDeclarationBehindEmptyStatementAndCommentTailToItsOwnLine()
    {
        const string testCode = """"
                                class C
                                {
                                    static int N(System.Func<int> f) => f();

                                    void M((int, int) t)
                                    {
                                        ; {|RH5029:var|} (b, c) = t;

                                        _ = b + c;
                                    }

                                    string P(int a, (int, int) t) => $"""
                                        {N(() =>
                                        {
                                            a++; /* x
                                            */ {|RH5029:var|} (d, e) = t;

                                            return d + e;
                                        })}
                                        """;
                                }
                                """";
        const string fixedCode = """"
                                 class C
                                 {
                                     static int N(System.Func<int> f) => f();

                                     void M((int, int) t)
                                     {
                                         ;

                                         var (b, c) = t;

                                         _ = b + c;
                                     }

                                     string P(int a, (int, int) t) => $"""
                                         {N(() =>
                                         {
                                             a++; /* x
                                             */

                                             var (d, e) = t;

                                             return d + e;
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
                                        a++;
                                        {|#0:var|} (b, c) = t;
                                        M(b + c, f, t);
                                        {|#1:(|}var h, f) = t;
                                        M(h, f, t);
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a, int f, (int, int) t)
                                     {
                                         a++;

                                         var (b, c) = t;
                                         M(b + c, f, t);

                                         (var h, f) = t;
                                         M(h, f, t);
                                     }
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}