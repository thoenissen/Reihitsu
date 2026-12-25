using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5002IfStatementsShouldBePrecededByABlankLineAnalyzer"/> and <see cref="RH5002IfStatementsShouldBePrecededByABlankLineCodeFixProvider"/>
/// </summary>
[TestClass]
public class RH5002IfStatementsShouldBePrecededByABlankLineAnalyzerTests : BatchCodeFixTestsBase<RH5002IfStatementsShouldBePrecededByABlankLineAnalyzer, RH5002IfStatementsShouldBePrecededByABlankLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies diagnostics are reported when an if statement directly follows another statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5002-001")]
    [Requirement("RH5002-002")]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-001")]
    public async Task VerifyDiagnosticForIfStatementWithoutPrecedingBlankLine()
    {
        const string testCode = """
                                internal class RH5002
                                {
                                    public void Execute()
                                    {
                                        var value = 1;
                                        {|#0:if|} (value > 0)
                                        {
                                            value++;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5002
                                 {
                                     public void Execute()
                                     {
                                         var value = 1;

                                         if (value > 0)
                                         {
                                             value++;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5002IfStatementsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when an if statement already has a preceding blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5002-001")]
    public async Task VerifyNoDiagnosticForIfStatementWithPrecedingBlankLine()
    {
        const string testCode = """
                                internal class RH5002
                                {
                                    public void Execute()
                                    {
                                        var value = 1;

                                        if (value > 0)
                                        {
                                            value++;
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported when an if statement is the first statement in a block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5002-001")]
    public async Task VerifyNoDiagnosticForIfStatementAtStartOfBlock()
    {
        const string testCode = """
                                internal class RH5002
                                {
                                    public void Execute()
                                    {
                                        if (true)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies a diagnostic is reported when a comment line (rather than a whitespace-only blank line) directly precedes the statement, matching the formatter's whitespace-only blank-line definition
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5002-001")]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-001")]
    public async Task VerifyDiagnosticForIfStatementWhenCommentLineDirectlyPrecedesIt()
    {
        const string testCode = """
                                internal class RH5002
                                {
                                    public void Execute(bool isReady)
                                    {
                                        var value = 1;
                                        // Comment before if
                                        {|#0:if|} (isReady)
                                        {
                                            value++;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5002
                                 {
                                     public void Execute(bool isReady)
                                     {
                                         var value = 1;

                                         // Comment before if
                                         if (isReady)
                                         {
                                             value++;
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5002IfStatementsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies no diagnostics are reported when an if statement is the unbraced embedded body of a while statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-002")]
    public async Task VerifyNoDiagnosticForIfStatementAsEmbeddedWhileBody()
    {
        const string testCode = """
                                internal class RH5002
                                {
                                    public int Execute(bool outer, bool inner)
                                    {
                                        while (outer)
                                            if (inner)
                                                return 1;

                                        return 0;
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostics are reported for an else-if statement, since its parent is an else clause rather than a block
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-002")]
    public async Task VerifyNoDiagnosticForElseIfStatement()
    {
        const string testCode = """
                                internal class RH5002
                                {
                                    public void Execute(bool first, bool second)
                                    {
                                        if (first)
                                        {
                                            DoFirst();
                                        }
                                        else if (second)
                                        {
                                            DoSecond();
                                        }
                                    }

                                    private static void DoFirst()
                                    {
                                    }

                                    private static void DoSecond()
                                    {
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies no diagnostic is reported when a preprocessor directive is the last trivia directly above the if statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-003")]
    public async Task VerifyNoDiagnosticForIfStatementDirectlyBelowDirective()
    {
        const string testCode = """
                                internal class RH5002
                                {
                                    public void Execute(int value)
                                    {
                                        value++;
                                #if DEBUG
                                        value--;
                                #endif
                                        if (value > 6)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the fix moves an if statement that shares its line with the previous statement onto its own line after a blank line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5002-001")]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-001")]
    public async Task VerifyIfStatementOnSameLineAsPreviousStatementIsMovedToItsOwnLine()
    {
        const string testCode = """
                                internal class RH5002
                                {
                                    public void Execute(int value)
                                    {
                                        value++; {|#0:if|} (value > 5) { }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5002
                                 {
                                     public void Execute(int value)
                                     {
                                         value++;

                                         if (value > 5) { }
                                     }
                                 }
                                 """;

        await Verify(testCode, fixedCode, Diagnostics(RH5002IfStatementsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies one application of the fix corrects the line in front of the reported <c>if</c>, so the rule does not
    /// report it again
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-001")]
    [Requirement("SHARED-FIX-006")]
    public async Task OneApplicationCorrectsTheLineInFrontOfTheReportedIf()
    {
        const string testCode = "class C\n{\n    void M(int a)\n    {\n        a++;\n        {|RH5002:if|} (a > 1)\n        {\n        }\n    }\n}\n";
        const string fixedCode = "class C\n{\n    void M(int a)\n    {\n        a++;\n\n        if (a > 1)\n        {\n        }\n    }\n}\n";

        await Verify(testCode, fixedCode, test => test.NumberOfIncrementalIterations = 1);
    }

    /// <summary>
    /// Verifies one application of the fix corrects the line in front of the reported <c>if</c> under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-001")]
    public async Task OneApplicationCorrectsTheLineInFrontOfTheReportedIfUnderCarriageReturnLineFeed()
    {
        const string testCode = "class C\r\n{\r\n    void M(int a)\r\n    {\r\n        a++;\r\n        {|RH5002:if|} (a > 1)\r\n        {\r\n        }\r\n    }\r\n}\r\n";
        const string fixedCode = "class C\r\n{\r\n    void M(int a)\r\n    {\r\n        a++;\r\n\r\n        if (a > 1)\r\n        {\r\n        }\r\n    }\r\n}\r\n";

        await Verify(testCode, fixedCode, test => test.NumberOfIncrementalIterations = 1);
    }

    /// <summary>
    /// Verifies the spec example of comments that end on the statement's line: a block comment that starts the statement's line
    /// and a comment that starts an earlier line each get exactly one blank line above the line they start on
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsOneBlankLineForSpecExampleOfCommentsEndingOnStatementLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /* block */ {|RH5002:if|} (a > 1) { }

                                        a++;
                                        /* a
                                        b */ {|RH5002:if|} (a > 2) { }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         /* block */ if (a > 1) { }

                                         a++;

                                         /* a
                                         b */ if (a > 2) { }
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
    /// Verifies one application of the fix inserts exactly one blank line above a block comment that starts the reported
    /// statement's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsOneBlankLineAboveBlockCommentStartingStatementLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /* block */ {|RH5002:if|} (a > 7) { }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         /* block */ if (a > 7) { }
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one application of the fix inserts exactly one blank line above a block comment that starts the reported
    /// statement's line under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsOneBlankLineAboveBlockCommentStartingStatementLineWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /* block */ {|RH5002:if|} (a > 7) { }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         /* block */ if (a > 7) { }
                                     }
                                 }
                                 """;

        await Verify(NormalizeToCarriageReturnLineFeed(testCode),
                     NormalizeToCarriageReturnLineFeed(fixedCode),
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one application of the fix inserts exactly one blank line above a multi-line comment that starts its own
    /// line and ends on the reported statement's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsOneBlankLineAboveMultiLineCommentEndingOnStatementLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /* a
                                        b */ {|RH5002:if|} (a > 7) { }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         /* a
                                         b */ if (a > 7) { }
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one application of the fix inserts exactly one blank line above a comment line that stands above a block
    /// comment starting the reported statement's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsOneBlankLineAboveCommentLineAboveBlockCommentStartingStatementLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /* above */
                                        /* block */ {|RH5002:if|} (a > 7) { }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         /* above */
                                         /* block */ if (a > 7) { }
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one application of the fix inserts exactly one blank line above two block comments that start the reported
    /// statement's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsOneBlankLineAboveTwoBlockCommentsStartingStatementLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /* x */ /* y */ {|RH5002:if|} (a > 7) { }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         /* x */ /* y */ if (a > 7) { }
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one application of the fix inserts exactly one blank line above a block comment that starts the reported
    /// statement's line when a line comment ends the previous statement's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsOneBlankLineAboveBlockCommentWhenLineCommentEndsPreviousLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; // x
                                        /* b */ {|RH5002:if|} (a > 7) { }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++; // x

                                         /* b */ if (a > 7) { }
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one application of the fix inserts exactly one blank line above a delimited documentation comment that
    /// starts the reported statement's line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsOneBlankLineAboveDelimitedDocumentationCommentStartingStatementLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /** d */ {|RH5002:if|} (a > 7) { }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         /** d */ if (a > 7) { }
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one application of the fix moves a statement out from behind a multi-line comment that starts behind the
    /// statement before it and holds every line break between them, with one blank line and no whitespace at the end of the
    /// comment's last line, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixMovesStatementBehindCommentStartingBehindPreviousStatement()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int N(Func<int> f) => f();

                                    string M(int a) => $"""
                                        {N(() => { a++; /* a
                                        b */ {|RH5002:if|} (a > 3) { } return a; })}
                                        """;
                                }
                                """";
        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int N(Func<int> f) => f();

                                     string M(int a) => $"""
                                         {N(() => { a++; /* a
                                         b */

                                             if (a > 3) { } return a; })}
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

    /// <summary>
    /// Verifies the spec example: outside an interpolated string, a comment that starts behind the statement before it and ends
    /// on the statement's line shares that line with the statement that the fix would move, so no code fix is offered
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleCommentStartingBehindThePreviousStatementWithholdsTheFix()
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; /* a
                                      b */ {|RH5002:if|} (a > 3) { }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(source);
    }

    /// <summary>
    /// Verifies one application of the fix moves a statement out from behind a multi-line comment that starts behind the
    /// statement before it under CRLF line endings, in an interpolated string that spans lines, where RH5104 does not report
    /// the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixMovesStatementBehindCommentStartingBehindPreviousStatementWithCarriageReturnLineFeed()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int N(Func<int> f) => f();

                                    string M(int a) => $"""
                                        {N(() => { a++; /* a
                                        b */ {|RH5002:if|} (a > 3) { } return a; })}
                                        """;
                                }
                                """";
        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int N(Func<int> f) => f();

                                     string M(int a) => $"""
                                         {N(() => { a++; /* a
                                         b */

                                             if (a > 3) { } return a; })}
                                         """;
                                 }
                                 """";

        await Verify(NormalizeToCarriageReturnLineFeed(testCode),
                     NormalizeToCarriageReturnLineFeed(fixedCode),
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one application of the fix inserts exactly one blank line above a comment line that a line comment ends
    /// before the reported statement
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsOneBlankLineAboveBlockCommentLineEndedByLineComment()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /* b */ // c
                                        {|RH5002:if|} (a > 7) { }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         /* b */ // c
                                         if (a > 7) { }
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies one application of the fix moves a statement that shares its line with the statement before it and a block
    /// comment between them to a new line, leaving the comment behind the statement before it, in an interpolated string that
    /// spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixMovesStatementBehindSingleLineCommentSharingPreviousStatementLine()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    static int N(Func<int> f) => f();

                                    string M(int a) => $"""
                                        {N(() => { a++; /* c */ {|RH5002:if|} (a > 3) { } return a; })}
                                        """;
                                }
                                """";
        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     static int N(Func<int> f) => f();

                                     string M(int a) => $"""
                                         {N(() => { a++; /* c */

                                             if (a > 3) { } return a; })}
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

    /// <summary>
    /// Verifies that inside an object initializer, an if statement that follows a statement behind a case label spanning
    /// two lines takes the column of break
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyMovedIfStatementTakesSectionColumnWhenLabelSpansMultipleLinesInsideObjectInitializer()
    {
        const string testCode = """
                                internal class RH5002
                                {
                                    private readonly Config _config = new Config
                                    {
                                        Handler = value =>
                                        {
                                            switch (value)
                                            {
                                                case 1 when
                                                    Check(value): Method(1); {|RH5002:if|} (value > 2) { }
                                                    break;
                                            }
                                        }
                                    };

                                    private static bool Check(int value)
                                    {
                                        return true;
                                    }

                                    private static void Method(int value)
                                    {
                                    }
                                }
                                internal sealed class Config
                                {
                                    public System.Action<int> Handler { get; set; }
                                }
                                """;
        const string fixedCode = """
                                 internal class RH5002
                                 {
                                     private readonly Config _config = new Config
                                     {
                                         Handler = value =>
                                         {
                                             switch (value)
                                             {
                                                 case 1 when
                                                     Check(value): Method(1);

                                                     if (value > 2) { }
                                                     break;
                                             }
                                         }
                                     };

                                     private static bool Check(int value)
                                     {
                                         return true;
                                     }

                                     private static void Method(int value)
                                     {
                                     }
                                 }
                                 internal sealed class Config
                                 {
                                     public System.Action<int> Handler { get; set; }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the spec example: the empty line directly below a documentation comment is blank, so the if statement
    /// below it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-001")]
    public async Task VerifyNoDiagnosticForSpecExampleEmptyLineBelowDocumentationComment()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        while (a > 0)
                                        {
                                            a--;

                                            break;
                                            /// doc

                                            if (a > 1)
                                            {
                                            }
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the line directly below a documentation comment that holds only spaces is blank, so the if statement below
    /// it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-001")]
    public async Task VerifyNoDiagnosticWhenLineBelowDocumentationCommentHoldsSpaces()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        while (a > 0)
                                        {
                                            a--;

                                            break;
                                            /// doc
                                            ····
                                            if (a > 1)
                                            {
                                            }
                                        }
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testCode));
    }

    /// <summary>
    /// Verifies the line directly below a documentation comment that holds only spaces is blank also when documentation
    /// comments are not parsed, so the if statement below it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-001")]
    public async Task VerifyNoDiagnosticWhenLineBelowDocumentationCommentHoldsSpacesWithDocumentationModeNone()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        while (a > 0)
                                        {
                                            a--;

                                            break;
                                            /// doc
                                            ····
                                            if (a > 1)
                                            {
                                            }
                                        }
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testCode), test => test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject));
    }

    /// <summary>
    /// Verifies the line directly below a documentation comment that holds only spaces is blank under CRLF line endings,
    /// so the if statement below it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-001")]
    public async Task VerifyNoDiagnosticWhenLineBelowDocumentationCommentHoldsSpacesWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        while (a > 0)
                                        {
                                            a--;

                                            break;
                                            /// doc
                                            ····
                                            if (a > 1)
                                            {
                                            }
                                        }
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(NormalizeToCarriageReturnLineFeed(testCode)));
    }

    /// <summary>
    /// Verifies the empty line directly below a documentation comment is blank when a comment line stands between it and
    /// the if statement, so the if statement is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-001")]
    public async Task VerifyNoDiagnosticWhenBlankLineBelowDocumentationCommentPrecedesCommentLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /// doc

                                        // note
                                        if (a > 1)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the spec example: the empty line directly below an endif directive is blank, so the if statement below the
    /// comment line under it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-001")]
    public async Task VerifyNoDiagnosticForSpecExampleEmptyLineBelowEndIfDirective()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #if DEBUG
                                        a--;
                                #endif

                                        // note
                                        if (a > 1)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the line directly below an endif directive that holds only spaces is blank, so the if statement below the
    /// comment line under it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-001")]
    public async Task VerifyNoDiagnosticWhenLineBelowEndIfDirectiveHoldsSpaces()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #if DEBUG
                                        a--;
                                #endif
                                                ····
                                        // note
                                        if (a > 1)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(testCode));
    }

    /// <summary>
    /// Verifies the line directly below an endif directive that holds only spaces is blank under CRLF line endings
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-001")]
    public async Task VerifyNoDiagnosticWhenLineBelowEndIfDirectiveHoldsSpacesWithCarriageReturnLineFeed()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #if DEBUG
                                        a--;
                                #endif
                                                ····
                                        // note
                                        if (a > 1)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(ExpandWhitespaceMarkers(NormalizeToCarriageReturnLineFeed(testCode)));
    }

    /// <summary>
    /// Verifies the spec example: the empty line directly below an if directive whose condition is not defined is the first
    /// line of an inactive branch and lies inside disabled text, so it does not count as a blank line and the if statement
    /// below the comment line under the endif directive is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-001")]
    public async Task VerifyDiagnosticForSpecExampleEmptyLineInsideDisabledText()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #if NEVER_DEFINED

                                #endif
                                        // note
                                        {|RH5002:if|} (a > 1)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies the empty line directly below a pragma directive is blank, so the if statement below the comment line
    /// under it is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-001")]
    public async Task VerifyNoDiagnosticWhenEmptyLineFollowsPragmaDirective()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #pragma warning disable CS0168

                                        // note
                                        if (a > 1)
                                        {
                                        }
                                    }
                                }
                                """;

        await Verify(testCode);
    }

    /// <summary>
    /// Verifies an if statement directly below a documentation comment, with no blank line, stays reported and the fix
    /// puts the blank line above the comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-BLANK-001")]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyDiagnosticWhenDocumentationCommentDirectlyPrecedesIfStatement()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /// doc
                                        {|RH5002:if|} (a > 1)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         /// doc
                                         if (a > 1)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await Verify(testCode,
                     fixedCode,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies an <c>if</c> statement inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is not
    /// reported when the code is compiled with C# 10, while an <c>if</c> statement that only contains an interpolated string is
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task IfStatementInsideANonVerbatimInterpolationIsNotReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { var a = 1; if (a > 0) { a++; } return a; })} b";

                                    string N() => $@"x {$"a {F(() => { var a = 1; if (a > 0) { a++; } return a; })} b"} y";

                                    int O()
                                    {
                                        var a = 1;
                                        {|RH5002:if|} ($"{a}".Length > 0)
                                        {
                                            a++;
                                        }

                                        return a;
                                    }
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies an <c>if</c> statement inside an interpolation of a non-verbatim interpolated string, also behind a verbatim one, is
    /// reported when the code is compiled with C# 11
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task IfStatementInsideANonVerbatimInterpolationIsReportedFromCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $"a {F(() => { var a = 1; {|RH5002:if|} (a > 0) { a++; } return a; })} b";

                                    string N() => $@"x {$"a {F(() => { var a = 1; {|RH5002:if|} (a > 0) { a++; } return a; })} b"} y";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies an <c>if</c> statement inside an interpolation of a verbatim interpolated string, written <c>$@</c> or <c>@$</c>, is
    /// reported when the code is compiled with C# 10
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-005")]
    public async Task IfStatementInsideAVerbatimInterpolationIsReportedBeforeCSharp11()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    string M() => $@"a {F(() => { var a = 1; {|RH5002:if|} (a > 0) { a++; } return a; })} b";

                                    string P() => @$"a {F(() => { var a = 1; {|RH5002:if|} (a > 0) { a++; } return a; })} b";
                                }
                                """;

        await Verify(testCode, test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the SHARED-STMT-006 example: when a directive opens the gap, the fix inserts the blank line behind the last
    /// directive — behind a conditional group whose branch the build does not compile, behind an <c>#endif</c> that closes the
    /// branch the previous statement stands in, and directly behind an <c>#if</c> that opens the statement's branch
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task SpecExampleFixInsertsBlankLineBehindLastDirectiveThatOpensTheGap(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #if NEVER
                                        a--;
                                #endif
                                        // why
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }

                                    void N(int a)
                                    {
                                #if NEVER
                                        a--;
                                #else
                                        a++;
                                #endif
                                        // why
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }

                                    void O(int a)
                                    {
                                        a++;
                                #if !NEVER
                                        // why
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                #endif
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                 #if NEVER
                                         a--;
                                 #endif

                                         // why
                                         if (a > 0)
                                         {
                                         }
                                     }

                                     void N(int a)
                                     {
                                 #if NEVER
                                         a--;
                                 #else
                                         a++;
                                 #endif

                                         // why
                                         if (a > 0)
                                         {
                                         }
                                     }

                                     void O(int a)
                                     {
                                         a++;
                                 #if !NEVER

                                         // why
                                         if (a > 0)
                                         {
                                         }
                                 #endif
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-STMT-006 example of both sides of its condition: a comment on its own line that opens the gap gets
    /// the blank line above it, with the directive and the comment below it kept as written, while a comment at the end of the
    /// previous statement's line is that statement's trailing trivia, so the directive below it opens the gap and the blank
    /// line goes behind the directive
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    [Requirement("SHARED-STMT-004")]
    public async Task SpecExampleBlankLineGoesAboveCommentThatOpensTheGapAndBehindDirectiveThatOpensIt(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        // first
                                #pragma warning disable CS0168
                                        // second
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }

                                    void N(int a)
                                    {
                                        a++; // t
                                #pragma warning restore CS0168
                                        // second
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         // first
                                 #pragma warning disable CS0168
                                         // second
                                         if (a > 0)
                                         {
                                         }
                                     }

                                     void N(int a)
                                     {
                                         a++; // t
                                 #pragma warning restore CS0168

                                         // second
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a comment on its own line that opens the gap keeps the blank line above it when a whole conditional group with
    /// disabled text and a second comment follow it: the group and the comment below it stay as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsBlankLineAboveCommentThatOpensTheGapInFrontOfConditionalGroup(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        // first
                                #if NEVER
                                        a--;
                                #endif
                                        // second
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         // first
                                 #if NEVER
                                         a--;
                                 #endif
                                         // second
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies a block comment spanning two lines of its own that opens the gap keeps the blank line above it when a directive
    /// and a second comment follow it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    [Requirement("SHARED-STMT-004")]
    public async Task VerifyFixInsertsBlankLineAboveMultiLineBlockCommentThatOpensTheGapInFrontOfDirective(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        /* first
                                           more */
                                #pragma warning disable CS0168
                                        // second
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         /* first
                                            more */
                                 #pragma warning disable CS0168
                                         // second
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the <c>#endif</c> of an empty conditional group that opens the gap,
    /// above the comment below it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindEndIfOfEmptyConditionalGroup(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #if X
                                #endif
                                        // note
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                 #if X
                                 #endif

                                         // note
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the <c>#endif</c> of a conditional group whose disabled text holds an
    /// empty line, and inserts nothing into the disabled text
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindEndIfWhenDisabledTextHoldsEmptyLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #if NEVER_DEFINED

                                #endif
                                        // note
                                        {|RH5002:if|} (a > 1)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                 #if NEVER_DEFINED

                                 #endif

                                         // note
                                         if (a > 1)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the last directive when a comment stands between two directives of one
    /// conditional group, and keeps that comment as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindEndIfWhenCommentStandsInsideTheGroup(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #if !NEVER
                                        // mid
                                #endif
                                        // second
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                 #if !NEVER
                                         // mid
                                 #endif

                                         // second
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the second of two pragma directives with a comment between them, and
    /// keeps that comment as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindSecondOfTwoPragmaDirectives(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #pragma warning disable CS0168
                                        // x
                                #pragma warning restore CS0168
                                        // y
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                 #pragma warning disable CS0168
                                         // x
                                 #pragma warning restore CS0168

                                         // y
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the last of three directives, so neither the first nor the middle one
    /// is taken for it, and keeps the comments between them as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindLastOfThreeDirectives(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #pragma warning disable CS0168
                                        // x
                                #if !NEVER
                                        // y
                                #endif
                                        // z
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                 #pragma warning disable CS0168
                                         // x
                                 #if !NEVER
                                         // y
                                 #endif

                                         // z
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the second of two identical directives, not behind the first one
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindSecondOfTwoIdenticalDirectives(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #pragma warning disable CS0168
                                        // x
                                #pragma warning disable CS0168
                                        // y
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                 #pragma warning disable CS0168
                                         // x
                                 #pragma warning disable CS0168

                                         // y
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line directly behind an <c>#else</c> that opens the branch the statement stands in,
    /// and inserts nothing into the disabled text of the branch above it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindElseDirectiveThatOpensTheStatementBranch(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #if NEVER
                                        a--;
                                #else
                                        // c
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                #endif
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                 #if NEVER
                                         a--;
                                 #else

                                         // c
                                         if (a > 0)
                                         {
                                         }
                                 #endif
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind a <c>#nullable</c> directive that opens the gap
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindNullableDirective(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #nullable enable
                                        // c
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                 #nullable enable

                                         // c
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind a <c>#region</c> directive inside a member that opens the gap, like
    /// behind any other directive
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindRegionDirectiveInsideMember(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        #region R
                                        // c
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                        #endregion
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                         #region R

                                         // c
                                         if (a > 0)
                                         {
                                         }
                                         #endregion
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the last directive when the directives are indented, with whitespace in
    /// front of the hash sign
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindIndentedEndIfDirective(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        #if NEVER
                                        a--;
                                        #endif
                                        // c
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                         #if NEVER
                                         a--;
                                         #endif

                                         // c
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the directive that opens the gap when a block comment starts the
    /// statement's line below it, so the comment stays in front of the statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindDirectiveAboveBlockCommentStartingStatementLine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #if X
                                #endif
                                        /* c */ {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                 #if X
                                 #endif

                                         /* c */ if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the directive that opens the gap, above a block comment that spans two
    /// lines of its own in front of the statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindDirectiveAboveMultiLineBlockComment(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #pragma warning disable CS0168
                                        /* c
                                           d */
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                 #pragma warning disable CS0168

                                         /* c
                                            d */
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the directive that opens the gap, above a documentation comment, in the
    /// single-line and in the delimited form: a documentation comment is not a directive
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindDirectiveAboveDocumentationComments(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                #if X
                                #endif
                                        /// c
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }

                                    void N(int a)
                                    {
                                        a++;
                                #if X
                                #endif
                                        /** c */
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;
                                 #if X
                                 #endif

                                         /// c
                                         if (a > 0)
                                         {
                                         }
                                     }

                                     void N(int a)
                                     {
                                         a++;
                                 #if X
                                 #endif

                                         /** c */
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the directive that opens the gap inside a switch section
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindDirectiveInsideSwitchSection(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        switch (a)
                                        {
                                            case 1:
                                                a++;
                                #pragma warning disable CS0168
                                                // why
                                                {|RH5002:if|} (a > 0)
                                                {
                                                }
                                                break;
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         switch (a)
                                         {
                                             case 1:
                                                 a++;
                                 #pragma warning disable CS0168

                                                 // why
                                                 if (a > 0)
                                                 {
                                                 }
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix inserts the blank line behind the directive that opens the gap when the previous statement ends with a
    /// closing brace, the place the blank line after a closing brace takes in the same gap
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-006")]
    public async Task VerifyFixInsertsBlankLineBehindDirectiveWhenPreviousStatementEndsWithClosingBrace(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (a > 0)
                                        {
                                        }
                                #if X
                                #endif
                                        // note
                                        {|RH5002:if|} (a > 1)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if (a > 0)
                                         {
                                         }
                                 #if X
                                 #endif

                                         // note
                                         if (a > 1)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the fix lays out a gap that a directive opens as the formatter lays out the whole document: the blank line
    /// behind the <c>#endif</c> that closes the branch the previous statement stands in
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFixMatchesFormatterWhenDirectiveOpensTheGap()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                #if NEVER
                                        a--;
                                #else
                                        a++;
                                #endif
                                        // note
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;

        await VerifyCodeFixMatchesFormatter(testCode);
    }

    /// <summary>
    /// Verifies the fix lays out a gap that a comment on its own line opens, with a directive below that comment, as the
    /// formatter lays out the whole document: the blank line above that comment
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFixMatchesFormatterWhenCommentOpensTheGapInFrontOfDirective()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        // first
                                #if NEVER
                                        a--;
                                #endif
                                        // second
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;

        await VerifyCodeFixMatchesFormatter(testCode);
    }

    /// <summary>
    /// Verifies the SHARED-STMT-007 example inside an object initializer: behind two statements and next to a statement that
    /// stands two columns right of the list's column, both moved statements take the column one level below the line of their
    /// block's opening brace, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-STMT-007")]
    public async Task SpecExampleMovedStatementsInsideObjectInitializerTakeColumnBelowOpeningBraceLine(string endOfLine)
    {
        const string testCode = """
                                class Holder
                                {
                                    public System.Action<int> A { get; set; }

                                    public System.Action<int> B { get; set; }
                                }

                                class C
                                {
                                    Holder Create()
                                    {
                                        return new Holder
                                        {
                                            A = value =>
                                            {
                                                value++; value++; {|RH5002:if|} (value > 2) { }
                                            },
                                            B = value =>
                                            {
                                                  value++; {|RH5002:if|} (value > 2) { }
                                            },
                                        };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class Holder
                                 {
                                     public System.Action<int> A { get; set; }

                                     public System.Action<int> B { get; set; }
                                 }

                                 class C
                                 {
                                     Holder Create()
                                     {
                                         return new Holder
                                         {
                                             A = value =>
                                             {
                                                 value++; value++;

                                                 if (value > 2) { }
                                             },
                                             B = value =>
                                             {
                                                   value++;

                                                 if (value > 2) { }
                                             },
                                         };
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-STMT-007 example in a method body: a lambda's block laid out under the lambda, a block whose
    /// opening brace stands behind the if statement that owns it, a section whose first label stands behind another section's
    /// label, and a section whose first label stands behind the switch statement's opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task SpecExampleMovedStatementsTakeColumnBelowTheLineOnWhichTheirListOpens()
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int a)
                                    {
                                        Action<int> f = value =>
                                                        {
                                                            value++; {|RH5002:if|} (value > 0) { }
                                                        };

                                        if (a > 0) {
                                            a++; {|RH5002:if|} (a > 1) { }
                                        }

                                        switch (a)
                                        {
                                            case 1: break; case 2: a++; {|RH5002:if|} (a > 2) { }
                                                break;
                                        }

                                        switch (a) { case 3: a++; {|RH5002:if|} (a > 3) { } break; }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int a)
                                     {
                                         Action<int> f = value =>
                                                         {
                                                             value++;

                                                             if (value > 0) { }
                                                         };

                                         if (a > 0) {
                                             a++;

                                             if (a > 1) { }
                                         }

                                         switch (a)
                                         {
                                             case 1: break; case 2: a++;

                                                 if (a > 2) { }
                                                 break;
                                         }

                                         switch (a) { case 3: a++;

                                             if (a > 3) { } break; }
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, "\n");
    }

    /// <summary>
    /// Verifies the SHARED-STMT-007 example of lines on which a list opens that start with code of another nesting level,
    /// with the rest of a block comment, and with the rest of a verbatim string: each moved statement takes the column one
    /// level below the first character of that line that is not whitespace, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-007")]
    public async Task SpecExampleMovedStatementsFollowTheOpeningLineWhateverStartsIt(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(int a)
                                    {
                                        switch (a)
                                        {
                                            case 1: if (a > 0) {
                                                a++; {|RH5002:if|} (a > 1) { }
                                            }
                                                break;
                                        }

                                        /* note
                                  end */ if (a > 0) {
                                            a++; {|RH5002:if|} (a > 2) { }
                                        }

                                        var s = @"abc
                                  def" + F(() => {
                                            int value = 1; {|RH5002:if|} (value > 0) { }
                                        });
                                    }

                                    static string F(Action a) => "";
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(int a)
                                     {
                                         switch (a)
                                         {
                                             case 1: if (a > 0) {
                                                 a++;

                                                 if (a > 1) { }
                                             }
                                                 break;
                                         }

                                         /* note
                                   end */ if (a > 0) {
                                             a++;

                                       if (a > 2) { }
                                         }

                                         var s = @"abc
                                   def" + F(() => {
                                             int value = 1;

                                       if (value > 0) { }
                                         });
                                     }

                                     static string F(Action a) => "";
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the SHARED-STMT-007 example of a line on which the list opens that begins inside a comment, behind a tab: the
    /// moved statement starts behind one space for the tab and four spaces, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-STMT-007")]
    [Requirement("SHARED-FIX-016")]
    public async Task SpecExampleMovedStatementCopiesTheTabInFrontOfTheOpeningLineAsASpace(string endOfLine)
    {
        const string source = """"
                              using System;

                              class C
                              {
                                  static int N(Func<int> f) => f();

                                  string M(int a) => $"""
                                      {N(() => /* a
                              →*/ { a++; {|RH5002:if|} (a > 0) { } return a; })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;

                                   class C
                                   {
                                       static int N(Func<int> f) => f();

                                       string M(int a) => $"""
                                           {N(() => /* a
                                   →*/ { a++;

                                        if (a > 0) { } return a; })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that no fix is offered where the line on which the list opens is indented with a tab followed by
    /// spaces, because RH5601 reports the tab
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    public async Task NoFixIsOfferedWhereTheOpeningLineIsIndentedWithATabAndSpaces()
    {
        const string testCode = "class C\n{\n\tvoid M(int a)\n\t  {\n\t\ta++; {|RH5002:if|} (a > 0) { }\n\t  }\n}";

        await VerifyNoCodeFixIsOffered(testCode);
    }

    /// <summary>
    /// Verifies that a block that opens on a line which starts with the rest of a raw string literal gives the moved
    /// statement the column one level below the first character of that line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task MovedStatementFollowsOpeningLineThatStartsWithTheRestOfARawString()
    {
        const string testCode = """"
                                using System;

                                class C
                                {
                                    void M()
                                    {
                                        var s = """
                                  abc
                                  """ + F(() => {
                                            int value = 1; {|RH5002:if|} (value > 0) { }
                                        });
                                    }

                                    static string F(Action a) => "";
                                }
                                """";
        const string fixedCode = """"
                                 using System;

                                 class C
                                 {
                                     void M()
                                     {
                                         var s = """
                                   abc
                                   """ + F(() => {
                                             int value = 1;

                                       if (value > 0) { }
                                         });
                                     }

                                     static string F(Action a) => "";
                                 }
                                 """";

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
    }

    /// <summary>
    /// Verifies the moved statement follows a block whose opening brace stands off the depth, rather than the depth itself
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task MovedStatementFollowsOpeningBraceThatStandsOffTheDepth()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                      {
                                          a++; {|RH5002:if|} (a > 0) { }
                                      }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                       {
                                           a++;

                                           if (a > 0) { }
                                       }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
    }

    /// <summary>
    /// Verifies the moved statement follows the line of a switch section's label that stands off the depth, rather than the
    /// section's statement column by depth
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task MovedStatementFollowsSwitchLabelThatStandsOffTheDepth()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        switch (a)
                                        {
                                              case 1: a++; {|RH5002:if|} (a > 0) { }
                                                break;
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         switch (a)
                                         {
                                               case 1: a++;

                                                   if (a > 0) { }
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
    }

    /// <summary>
    /// Verifies that in a switch section with several labels, of which the first stands at the depth and a later one off it,
    /// a pattern label with a when clause, and a default label, each moved statement takes the column one level below the
    /// line on which the section's first label starts
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task MovedStatementsTakeColumnBelowTheLineOfTheSectionsFirstLabel()
    {
        const string testCode = """
                                class C
                                {
                                    void M(object o, int a)
                                    {
                                        switch (o)
                                        {
                                            case 1:
                                              case 2: a++; {|RH5002:if|} (a > 0) { }
                                                break;
                                            case int i when i > 5: a++; {|RH5002:if|} (a > 1) { }
                                                break;
                                            default: a++; {|RH5002:if|} (a > 2) { }
                                                break;
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(object o, int a)
                                     {
                                         switch (o)
                                         {
                                             case 1:
                                               case 2: a++;

                                                 if (a > 0) { }
                                                 break;
                                             case int i when i > 5: a++;

                                                 if (a > 1) { }
                                                 break;
                                             default: a++;

                                                 if (a > 2) { }
                                                 break;
                                         }
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, "\n");
    }

    /// <summary>
    /// Verifies that a block whose opening brace stands behind the closing brace of the preceding block, as in
    /// <c>} else {</c>, gives the moved statement the column one level below that line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task MovedStatementTakesColumnBelowElseLineThatStartsWithClosingBrace()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (a > 0) {
                                        } else {
                                            a++; {|RH5002:if|} (a > 1) { }
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if (a > 0) {
                                         } else {
                                             a++;

                                             if (a > 1) { }
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, "\n");
    }

    /// <summary>
    /// Verifies that inside an anonymous object, a collection initializer, and a <c>with</c> initializer, a statement behind
    /// one that stands off the list's column is moved one level below the line of its block's opening brace
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-007")]
    public async Task MovedStatementsInsideAnonymousObjectCollectionInitializerAndWithInitializerTakeColumnBelowOpeningBraceLine()
    {
        const string testCode = """
                                using System;
                                using System.Collections.Generic;

                                record R(Action<int> A);

                                class C
                                {
                                    object CreateAnonymous()
                                    {
                                        return new
                                        {
                                            A = (Action<int>)(value =>
                                            {
                                                  value++; {|RH5002:if|} (value > 2) { }
                                            }),
                                        };
                                    }

                                    List<Action<int>> CreateList()
                                    {
                                        return new List<Action<int>>
                                        {
                                            value =>
                                            {
                                                  value++; {|RH5002:if|} (value > 2) { }
                                            },
                                        };
                                    }

                                    R Change(R r)
                                    {
                                        return r with
                                        {
                                            A = value =>
                                            {
                                                  value++; {|RH5002:if|} (value > 2) { }
                                            },
                                        };
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 using System.Collections.Generic;

                                 record R(Action<int> A);

                                 class C
                                 {
                                     object CreateAnonymous()
                                     {
                                         return new
                                         {
                                             A = (Action<int>)(value =>
                                             {
                                                   value++;

                                                 if (value > 2) { }
                                             }),
                                         };
                                     }

                                     List<Action<int>> CreateList()
                                     {
                                         return new List<Action<int>>
                                         {
                                             value =>
                                             {
                                                   value++;

                                                 if (value > 2) { }
                                             },
                                         };
                                     }

                                     R Change(R r)
                                     {
                                         return r with
                                         {
                                             A = value =>
                                             {
                                                   value++;

                                                 if (value > 2) { }
                                             },
                                         };
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, "\n");
    }

    /// <summary>
    /// Verifies that Fix All gives the result of the single fixes applied one after another in document order when the
    /// first fix moves the line on which the second statement's block opens: the second statement takes the column one level
    /// below that line where the first fix left it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-002")]
    [Requirement("SHARED-STMT-007")]
    public async Task FixAllFollowsOpeningLineThatAnEarlierFixOfTheSameApplicationMoves()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                      a++; {|RH5002:if|} (a > 0) {
                                            a++; {|RH5002:if|} (a > 1) { }
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                       a++;

                                         if (a > 0) {
                                             a++;

                                             if (a > 1) { }
                                         }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testCode, fixedCode, "\n");
    }

    /// <summary>
    /// Verifies the specification example: the fix writes a blank line below a line with a comment behind its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task ACommentOnTheLineAboveTheInsertedBlankLineDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int b)
                                  {
                                      b++; // two
                                      {|RH5002:if|} (b > 0)
                                      {
                                      }
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int b)
                                       {
                                           b++; // two

                                           if (b > 0)
                                           {
                                           }
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a comment on the line that the fix would split withholds the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleACommentInFrontOfTheStatementOnALineItSharesWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a)
                                  {
                                      a++; /* note */ {|RH5002:if|} (a > 0) { }
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a comment inside an interpolated string that spans lines, on the line that the fix
    /// splits, does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-017")]
    public async Task SpecExampleACommentInsideAnInterpolatedStringThatSpansLinesDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """"
                              using System;

                              class C
                              {
                                  static int F(Action f) => 1;

                                  string N(int x) => $"""
                                      {F(() => { x++; /* f */ {|RH5002:if|} (x > 0) { } })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   using System;

                                   class C
                                   {
                                       static int F(Action f) => 1;

                                       string N(int x) => $"""
                                           {F(() => { x++; /* f */

                                               if (x > 0) { } })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the example of SHARED-COMMENT-013: the blank line goes below every line of the <c>///</c> comment behind the statement before,
    /// and above a comment on a line of its own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-COMMENT-013")]
    public async Task SpecExampleDocumentationCommentBehindTheStatementBeforeStaysOnItsLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; /// one
                                             /// two
                                        {|RH5002:if|} (a > 0) { }

                                        a++; /** three */
                                        /// four
                                        {|RH5002:if|} (a > 1) { }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++; /// one
                                              /// two

                                         if (a > 0) { }

                                         a++; /** three */

                                         /// four
                                         if (a > 1) { }
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the example of SHARED-STMT-004: the blank line goes below a comment behind the statement before and above comments on lines of
    /// their own
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    public async Task SpecExampleCommentsBehindTheStatementBeforeAndOnTheirOwnLine()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; /// other
                                        {|RH5002:if|} (a > 1) { }

                                        a++; /** other */
                                        // own line
                                        {|RH5002:if|} (a > 2) { }

                                        a++;
                                        /// own line
                                        {|RH5002:if|} (a > 3) { }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++; /// other

                                         if (a > 1) { }

                                         a++; /** other */

                                         // own line
                                         if (a > 2) { }

                                         a++;

                                         /// own line
                                         if (a > 3) { }
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies the example of SHARED-STMT-006: a <c>//</c> or <c>///</c> comment behind the statement before does not open the gap, so the blank
    /// line goes behind the directive below it
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-006")]
    public async Task SpecExampleDocumentationCommentBehindTheStatementBeforeDoesNotOpenTheGap()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++;
                                        // first
                                #pragma warning disable CS0168
                                        // second
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }

                                    void N(int a)
                                    {
                                        a++; // t
                                #pragma warning restore CS0168
                                        // second
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }

                                    void O(int a)
                                    {
                                        a++; /// t
                                #pragma warning restore CS0168
                                        // second
                                        {|RH5002:if|} (a > 0)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++;

                                         // first
                                 #pragma warning disable CS0168
                                         // second
                                         if (a > 0)
                                         {
                                         }
                                     }

                                     void N(int a)
                                     {
                                         a++; // t
                                 #pragma warning restore CS0168

                                         // second
                                         if (a > 0)
                                         {
                                         }
                                     }

                                     void O(int a)
                                     {
                                         a++; /// t
                                 #pragma warning restore CS0168

                                         // second
                                         if (a > 0)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    /// <summary>
    /// Verifies that a <c>/** */</c> comment that spans lines behind the statement before stays there, with the comments behind it on its last line
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-STMT-004")]
    [Requirement("SHARED-COMMENT-013")]
    public async Task DelimitedCommentOnSeveralLinesBehindTheStatementBeforeStaysThere()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        a++; /** one
                                                two */ /// three
                                        {|RH5002:if|} (a > 0) { }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         a++; /** one
                                                 two */ /// three

                                         if (a > 0) { }
                                     }
                                 }
                                 """;

        await VerifyCodeFixInEveryDocumentationMode(testCode, fixedCode);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class RH5002
                                {
                                    public void Execute()
                                    {
                                        var value = 1;
                                        {|#0:if|} (value > 0)
                                        {
                                            value++;
                                        }
                                        {|#1:if|} (value > 1)
                                        {
                                            value++;
                                        }
                                    }
                                }
                                """;

        const string fixedCode = """
                                 internal class RH5002
                                 {
                                     public void Execute()
                                     {
                                         var value = 1;

                                         if (value > 0)
                                         {
                                             value++;
                                         }

                                         if (value > 1)
                                         {
                                             value++;
                                         }
                                     }
                                 }
                                 """;

        // Two adjacent if statements, each missing its preceding blank line, so the second fix's insertion point
        // sits directly against the first fix's closing brace
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5002IfStatementsShouldBePrecededByABlankLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}