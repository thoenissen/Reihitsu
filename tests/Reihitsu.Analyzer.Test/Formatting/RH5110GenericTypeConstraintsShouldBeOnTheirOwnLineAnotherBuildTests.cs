using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Shared;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer"/> and <see cref="RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider"/>
/// where another build configuration can read a semicolon behind a closing brace in the declaration the fix formats or behind it, or can
/// read directive lines in that declaration as text of a string
/// </summary>
[TestClass]
public class RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnotherBuildTests : BatchCodeFixTestsBase<RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer, RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a nested class's semicolon that another build reads as the end of the declaration in disabled text, parsed
    /// without a symbol <c>X</c>, stays as written: the fix moves only the clause and keeps the body behind it
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyFixKeepsTheSemicolonOfANestedClassThatAnotherBuildReadsDifferently(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                {
                                    class A
                                    {
                                        int _x;
                                    }
                                #if X
                                    class D
                                #endif
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                     class A
                                     {
                                         int _x;
                                     }
                                 #if X
                                     class D
                                 #endif
                                     ;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of an empty class followed by disabled text that holds a semicolon, parsed without a symbol
    /// <c>X</c>, moves only the clause and keeps the braces and the disabled text as written
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyEmptyClassFollowedByDisabledTextKeepsItsBracesInTheFix(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                {
                                }
                                #if X
                                ;
                                #endif
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                 }
                                 #if X
                                 ;
                                 #endif
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a nested empty class followed by disabled text that holds a semicolon, inside the body the fix keeps, keeps
    /// its braces, parsed without a symbol <c>X</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyNestedEmptyClassFollowedByDisabledTextKeepsItsBracesInTheFix(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                {
                                    class E
                                    {
                                    }
                                #if X
                                    ;
                                #endif
                                }
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                     class E
                                     {
                                     }
                                 #if X
                                     ;
                                 #endif
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the semicolon of a nested class whose body holds a conditional directive, parsed without a
    /// symbol <c>DEBUG</c>, as written, because the nested class belongs to the body behind the clause
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifySemicolonOfANestedClassWithADirectiveInsideStaysInTheFix(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                {
                                    class A
                                    {
                                #if DEBUG
                                        int _x;
                                #endif
                                    }
                                    ;
                                }
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                     class A
                                     {
                                 #if DEBUG
                                         int _x;
                                 #endif
                                     }
                                     ;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the class's own semicolon on its closing brace's line where the class's body holds a
    /// conditional directive, parsed without a symbol <c>DEBUG</c>: it moves only the clause
    /// </summary>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    public async Task VerifyOwnSemicolonOfAClassWithADirectiveInsideStaysInTheFix(string endOfLine)
    {
        const string testData = """
                                class C<T> {|RH5110:where|} T : class
                                {
                                #if DEBUG
                                    T _x;
                                #endif
                                };
                                """;
        const string fixedData = """
                                 class C<T>
                                     where T : class
                                 {
                                 #if DEBUG
                                     T _x;
                                 #endif
                                 };
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, parsed without a symbol <c>X</c>, keeps the semicolon of an extension block below a conditional
    /// directive where it lays out the body, because the line of the closing brace starts left of the block
    /// </summary>
    /// <param name="closing">The closing brace of the extension block and its semicolon</param>
    /// <param name="fixedClosing">The same code in the expected result</param>
    /// <param name="endOfLine">Line break of the source and the expected result</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5110-003")]
    [Requirement("FMT-STRUCT-031")]
    [DataRow("};", "};", "\n", DisplayName = "Semicolon on the line of the brace, LF")]
    [DataRow("};", "};", "\r\n", DisplayName = "Semicolon on the line of the brace, CRLF")]
    [DataRow("}\n;", "}\n    ;", "\n", DisplayName = "Semicolon on a line of its own, LF")]
    [DataRow("}\n;", "}\n    ;", "\r\n", DisplayName = "Semicolon on a line of its own, CRLF")]
    public async Task VerifySemicolonOfAnExtensionBlockBelowAConditionalDirectiveStaysWhenTheBodyIsLaidOut(string closing,
                                                                                                           string fixedClosing,
                                                                                                           string endOfLine)
    {
        const string testData = """
                                static class S
                                {
                                #if X
                                    static int _a;
                                #endif
                                    extension<T>(T value) {|RH5110:where|} T : class
                                    {
                                        public int P => 1;
                                SEMI
                                }
                                """;
        const string fixedData = """
                                 static class S
                                 {
                                 #if X
                                     static int _a;
                                 #endif
                                     extension<T>(T value)
                                         where T : class
                                     {
                                         public int P => 1;
                                     SEMI
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData.Replace("SEMI", closing), fixedData.Replace("SEMI", fixedClosing), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which keeps the members of the type as written, leaves the lines of the inactive directives between
    /// two members as written where the formatter would remove one of the blank lines next to them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task FixKeepsDirectiveLinesOfATypeBelowTooManyBlankLinesNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = $$"""
                                class C<T> {|RH5110:where|} T : class
                                {
                                    int _a;


                                {{KeptDirectiveLines.InsideAString}}


                                    int _b;
                                }
                                """;
        const string fixedSource = $$"""
                                     class C<T>
                                         where T : class
                                     {
                                         int _a;


                                     {{KeptDirectiveLines.InsideAString}}


                                         int _b;
                                     }
                                     """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which keeps the members of the type as written, leaves the lines of the inactive directives between
    /// two members as written where the formatter would insert a blank line next to them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task FixKeepsDirectiveLinesOfATypeWithoutBlankLinesNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = $$"""
                                class C<T> {|RH5110:where|} T : class
                                {
                                    int _a;
                                {{KeptDirectiveLines.InsideAString}}
                                    void M()
                                    {
                                    }
                                }
                                """;
        const string fixedSource = $$"""
                                     class C<T>
                                         where T : class
                                     {
                                         int _a;
                                     {{KeptDirectiveLines.InsideAString}}
                                         void M()
                                         {
                                         }
                                     }
                                     """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which keeps the body of the method as written, leaves the lines of the inactive directives between
    /// two statements as written where the formatter would remove one of the blank lines next to them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task FixKeepsDirectiveLinesOfAMethodBodyNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = $$"""
                                class C
                                {
                                    void M<T>() {|RH5110:where|} T : class
                                    {
                                        M<T>();


                                {{KeptDirectiveLines.InsideAString}}


                                        M<T>();
                                    }
                                }
                                """;
        const string fixedSource = $$"""
                                     class C
                                     {
                                         void M<T>()
                                             where T : class
                                         {
                                             M<T>();


                                     {{KeptDirectiveLines.InsideAString}}


                                             M<T>();
                                         }
                                     }
                                     """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that the opening of a string in front of the type the fix lays out keeps the lines of the inactive directives
    /// between two members of that type as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task FixKeepsDirectiveLinesOfATypeBehindAnOpeningOfAString(string endOfLine)
    {
        const string source = """
                              #if NEVER
                              class A
                              {
                                  string _s = @"C:\temp";
                              }
                              #endif

                              class C<T> {|RH5110:where|} T : class
                              {
                                  int _a;
                              #if NEVER
                              ··#pragma→warning disable X···
                              #endif
                                  void M()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   #if NEVER
                                   class A
                                   {
                                       string _s = @"C:\temp";
                                   }
                                   #endif

                                   class C<T>
                                       where T : class
                                   {
                                       int _a;
                                   #if NEVER
                                   ··#pragma→warning disable X···
                                   #endif
                                       void M()
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies the other side: next to a regular string, the line of the inactive directive between two members of the type loses
    /// the whitespace at its end, as every line of the type does
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task FixRemovesWhitespaceAtTheEndOfADirectiveLineOfATypeNextToARegularString(string endOfLine)
    {
        const string source = """
                              class C<T> {|RH5110:where|} T : class
                              {
                                  int _a;
                              #if NEVER
                                  string _s = "a";
                              ··#pragma warning disable X···
                              #endif
                                  void M()
                                  {
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C<T>
                                       where T : class
                                   {
                                       int _a;
                                   #if NEVER
                                       string _s = "a";
                                   ··#pragma warning disable X
                                   #endif
                                       void M()
                                       {
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that one Fix All over a type and a method leaves the lines of the inactive directives inside both as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task FixAllKeepsDirectiveLinesOfSeveralTypesNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = $$"""
                                class C<T> {|RH5110:where|} T : class
                                {
                                    int _a;
                                {{KeptDirectiveLines.InsideAString}}
                                    void M()
                                    {
                                    }
                                }

                                class D
                                {
                                    void M<T>() {|RH5110:where|} T : class
                                    {
                                        M<T>();


                                {{KeptDirectiveLines.InsideAString}}


                                        M<T>();
                                    }
                                }
                                """;
        const string fixedSource = $$"""
                                     class C<T>
                                         where T : class
                                     {
                                         int _a;
                                     {{KeptDirectiveLines.InsideAString}}
                                         void M()
                                         {
                                         }
                                     }

                                     class D
                                     {
                                         void M<T>()
                                             where T : class
                                         {
                                             M<T>();


                                     {{KeptDirectiveLines.InsideAString}}


                                             M<T>();
                                         }
                                     }
                                     """;

        await VerifyFixAllInOneIterationWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C<T> {|#0:where|} T : class
                                {
                                }
                                #if X
                                ;
                                #endif
                                class D<T> {|#1:where|} T : class
                                {
                                }
                                #if X
                                ;
                                #endif
                                """;
        const string fixedCode = """
                                 class C<T>
                                     where T : class
                                 {
                                 }
                                 #if X
                                 ;
                                 #endif
                                 class D<T>
                                     where T : class
                                 {
                                 }
                                 #if X
                                 ;
                                 #endif
                                 """;

        // Each fix moves only its clause, so each empty class keeps its braces and the disabled text behind them
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}