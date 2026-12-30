using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Shared;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5403StatementMustNotBeOnSingleLineAnalyzer"/> and <see cref="RH5403StatementMustNotBeOnSingleLineCodeFixProvider"/>
/// that verify the fix keeps the header of the statement, the code between its blocks, and the code behind its last block
/// </summary>
[TestClass]
public class RH5403StatementMustNotBeOnSingleLineHeaderTests : BatchCodeFixTestsBase<RH5403StatementMustNotBeOnSingleLineAnalyzer, RH5403StatementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the RH5403-003 example: the header keeps its code, a lambda in it included, and so does the code behind the block
    /// of a <c>do</c> statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-006")]
    public async Task VerifySpecificationExampleOfTheHeaderALambdaInItAndTheCodeBehindADoBlockIsKept(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    bool Q(Func<int> f) => f() > 0;

                                    void M(int a)
                                    {
                                        if (Q(() => { return  1; })) {|RH5403:{|} a++; }
                                        while ( a>0 ) {|RH5403:{|} a--; }
                                        do {|RH5403:{|} a--; } while ( a>0 );
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     bool Q(Func<int> f) => f() > 0;

                                     void M(int a)
                                     {
                                         if (Q(() => { return  1; }))
                                         {
                                             a++;
                                         }
                                         while ( a>0 )
                                         {
                                             a--;
                                         }
                                         do
                                         {
                                             a--;
                                         }
                                         while ( a>0 );
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an anonymous method in the header keeps its code with the header
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task VerifyAnAnonymousMethodInTheHeaderIsKept(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    bool Q(Func<int> f) => f() > 0;

                                    void M(int a)
                                    {
                                        if (Q(delegate { return  1; })) {|RH5403:{|} a++; }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     bool Q(Func<int> f) => f() > 0;

                                     void M(int a)
                                     {
                                         if (Q(delegate { return  1; }))
                                         {
                                             a++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the RH5403-003 example: the header of an <c>else if</c> behind the reported block of the <c>if</c> keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task VerifySpecificationExampleOfTheHeaderOfAnElseIfIsKept(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool Q(int x) => x > 0;

                                    void M(int a)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; } else if (Q( a+1 ))
                                        {
                                            a--;
                                        }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     bool Q(int x) => x > 0;

                                     void M(int a)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else if (Q( a+1 ))
                                         {
                                             a--;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change doc's example: the header of an <c>else if</c> whose own block is reported keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task VerifyTheHeaderOfAnElseIfWhoseBlockIsReportedIsKept(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool Q(int x) => x > 0;

                                    void M(int a)
                                    {
                                        if (a > 0)
                                        {
                                            a++;
                                        }
                                        else if (Q( a+1 )) {|RH5403:{|} a--; }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     bool Q(int x) => x > 0;

                                     void M(int a)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else if (Q( a+1 ))
                                         {
                                             a--;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix of the first block of an <c>if</c>, <c>else if</c>, <c>else</c> chain written on one line lays out
    /// the braces of every block of the chain and keeps the header of the <c>if</c>, the <c>else if</c> between the blocks, and
    /// the <c>else</c> as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task VerifyTheHeadersAlongAnElseIfChainAreKept(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if ( a>0 ) {|RH5403:{|} a++; } else  if ( a<0 ) {|RH5403:{|} a--; } else {|RH5403:{|} a = 0; }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if ( a>0 )
                                         {
                                             a++;
                                         }
                                         else  if ( a<0 )
                                         {
                                             a--;
                                         }
                                         else
                                         {
                                             a = 0;
                                         }
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine), ConvertEndOfLine(fixedCode, endOfLine));
    }

    /// <summary>
    /// Verifies the RH5403-003 example: an embedded statement that is not a block keeps its code with the part that holds it and
    /// gets no braces, and a trailing comma in an initializer in the header stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task VerifySpecificationExampleOfEmbeddedStatementsAndATrailingCommaIsKept(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    bool Q(int[] xs) => xs.Length > 0;

                                    void M(int a)
                                    {
                                        if (a > 0) {|RH5403:{|} a++; } else a--;
                                    }

                                    void N(int a)
                                    {
                                        if (a > 1) a++; else {|RH5403:{|} a--; }
                                    }

                                    void O(int a)
                                    {
                                        if (a > 2) {|RH5403:{|} a++; } else if (a < 0) a--;
                                    }

                                    void P(int a)
                                    {
                                        if (Q(new[] { 1, 2, })) {|RH5403:{|} a++; }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     bool Q(int[] xs) => xs.Length > 0;

                                     void M(int a)
                                     {
                                         if (a > 0)
                                         {
                                             a++;
                                         }
                                         else a--;
                                     }

                                     void N(int a)
                                     {
                                         if (a > 1) a++; else
                                         {
                                             a--;
                                         }
                                     }

                                     void O(int a)
                                     {
                                         if (a > 2)
                                         {
                                             a++;
                                         }
                                         else if (a < 0) a--;
                                     }

                                     void P(int a)
                                     {
                                         if (Q(new[] { 1, 2, }))
                                         {
                                             a++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the headers of a <c>using</c>, a <c>lock</c>, a <c>for</c>, and a <c>foreach</c> statement keep their code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task VerifyTheHeadersOfUsingLockForAndForEachStatementsAreKept(string endOfLine)
    {
        const string testCode = """
                                using System;

                                class C
                                {
                                    void M(IDisposable d, object o, int[] xs, int a)
                                    {
                                        using ( d ) {|RH5403:{|} a++; }
                                        lock ( o ) {|RH5403:{|} a--; }
                                        for ( int i=0 ;i<a ;i++ ) {|RH5403:{|} a--; }
                                        foreach ( var x  in  xs ) {|RH5403:{|} a++; }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;

                                 class C
                                 {
                                     void M(IDisposable d, object o, int[] xs, int a)
                                     {
                                         using ( d )
                                         {
                                             a++;
                                         }
                                         lock ( o )
                                         {
                                             a--;
                                         }
                                         for ( int i=0 ;i<a ;i++ )
                                         {
                                             a--;
                                         }
                                         foreach ( var x  in  xs )
                                         {
                                             a++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a block comment and a line comment between the header and the opening brace stay behind the header, which
    /// keeps its code, in an interpolated string that spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task VerifyACommentBetweenTheHeaderAndTheOpeningBraceStaysBehindTheHeader(string endOfLine)
    {
        const string testCode = """"
                                class C
                                {
                                    static int N(System.Func<int> f) => f();

                                    string M(int a) => $"""
                                        {N(() =>
                                        {
                                            if ( a>0 ) /* c */ {|RH5403:{|} a++; }
                                            while ( a>0 ) // c
                                            {|RH5403:{|} a--; }

                                            return 0;
                                        })}
                                        """;
                                }
                                """";
        const string fixedCode = """"
                                 class C
                                 {
                                     static int N(System.Func<int> f) => f();

                                     string M(int a) => $"""
                                         {N(() =>
                                         {
                                             if ( a>0 ) /* c */
                                             {
                                                 a++;
                                             }
                                             while ( a>0 ) // c
                                             {
                                                 a--;
                                             }

                                             return 0;
                                         })}
                                         """;
                                 }
                                 """";

        await VerifyEachCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a conditional directive pair between the header and the opening brace stays on its lines, and the header
    /// keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task VerifyADirectiveBetweenTheHeaderAndTheOpeningBraceStaysOnItsLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if ( a>0 )
                                #if X
                                #endif
                                        {|RH5403:{|} a++; }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if ( a>0 )
                                 #if X
                                 #endif
                                         {
                                             a++;
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a header whose condition spans lines keeps its lines: the wrapped line stays in its column, where formatting
    /// the document would align it under the first argument
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task VerifyAHeaderThatSpansLinesKeepsItsLines(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (N(1,
                                                2)) {|RH5403:{|} a--; }
                                    }

                                    bool N(int x, int y) => x > y;
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if (N(1,
                                                 2))
                                         {
                                             a--;
                                         }
                                     }

                                     bool N(int x, int y) => x > y;
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change example: the fix joins the orderings of an <c>orderby</c> clause in the header of its statement onto one
    /// line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-075")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixJoinsAnOrderByClauseInTheHeader(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        foreach (var x in from y in xs orderby y,
                                            -y select y) {|RH5403:{|} M(xs); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int[] xs)
                                     {
                                         foreach (var x in from y in xs orderby y, -y select y)
                                         {
                                             M(xs);
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix keeps the header of its statement as written where a line comment keeps a line break behind a comma of an
    /// <c>orderby</c> clause: the second ordering keeps its column, and the third one stays on its line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixKeepsAnOrderByClauseThatACommentWrapsInTheHeader(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        foreach (var x in from y in xs orderby y, // c
                                            -y, y + 2 select y) {|RH5403:{|} M(xs); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int[] xs)
                                     {
                                         foreach (var x in from y in xs orderby y, // c
                                             -y, y + 2 select y)
                                         {
                                             M(xs);
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins an <c>orderby</c> clause in the header whose orderings each stand on one line, also when
    /// formatting would break the block of a lambda or an anonymous method in one of them over several lines: the ordering keeps its
    /// line, so it wraps nothing
    /// </summary>
    /// <param name="ordering">Ordering that formatting would break over several lines</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-075")]
    [DataRow("xs.Count(z => { return true; })", "\n", DisplayName = "Block of a lambda, LF")]
    [DataRow("xs.Count(z => { return true; })", "\r\n", DisplayName = "Block of a lambda, CRLF")]
    [DataRow("xs.Count(delegate(int z) { return true; })", "\n", DisplayName = "Block of an anonymous method, LF")]
    [DataRow("xs.Count(delegate(int z) { return true; })", "\r\n", DisplayName = "Block of an anonymous method, CRLF")]
    public async Task VerifyFixJoinsAnOrderByClauseInTheHeaderWithAOneLineBlockThatFormattingWouldBreak(string ordering, string endOfLine)
    {
        await VerifyFixJoinsOrderByClauseInTheHeader(ordering, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins an <c>orderby</c> clause in the header whose orderings each stand on one line, also when
    /// formatting would break a conditional expression, a switch expression, or an initializer in one of them over several lines:
    /// the ordering keeps its line, so it wraps nothing
    /// </summary>
    /// <param name="ordering">Ordering that formatting would break over several lines</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-075")]
    [DataRow("y > 1 ? y > 2 ? 1 : 2 : 3", "\n", DisplayName = "Nested conditional expression, LF")]
    [DataRow("y > 1 ? y > 2 ? 1 : 2 : 3", "\r\n", DisplayName = "Nested conditional expression, CRLF")]
    [DataRow("y switch { 1 => 2, _ => 3 }", "\n", DisplayName = "Switch expression, LF")]
    [DataRow("y switch { 1 => 2, _ => 3 }", "\r\n", DisplayName = "Switch expression, CRLF")]
    [DataRow("new R { A = y }.A", "\n", DisplayName = "Object initializer, LF")]
    [DataRow("new R { A = y }.A", "\r\n", DisplayName = "Object initializer, CRLF")]
    [DataRow("(new R() with { A = y }).A", "\n", DisplayName = "With expression, LF")]
    [DataRow("(new R() with { A = y }).A", "\r\n", DisplayName = "With expression, CRLF")]
    public async Task VerifyFixJoinsAnOrderByClauseInTheHeaderWithAOneLineExpressionThatFormattingWouldBreak(string ordering, string endOfLine)
    {
        await VerifyFixJoinsOrderByClauseInTheHeader(ordering, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins every line break around the commas of an <c>orderby</c> clause in the header, blank lines
    /// included
    /// </summary>
    /// <param name="orderings">Orderings of the clause as written</param>
    /// <param name="expected">Orderings of the clause as the fix leaves them</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-075")]
    [DataRow("y,\n            xs.Count(z => { return true; }),\n            -y", "y, xs.Count(z => { return true; }), -y", "\n", DisplayName = "Behind both commas, LF")]
    [DataRow("y,\n            xs.Count(z => { return true; }),\n            -y", "y, xs.Count(z => { return true; }), -y", "\r\n", DisplayName = "Behind both commas, CRLF")]
    [DataRow("y, xs.Count(z => { return true; })\n            , -y", "y, xs.Count(z => { return true; }), -y", "\n", DisplayName = "In front of a comma, LF")]
    [DataRow("y, xs.Count(z => { return true; })\n            , -y", "y, xs.Count(z => { return true; }), -y", "\r\n", DisplayName = "In front of a comma, CRLF")]
    [DataRow("y, xs.Count(z => { return true; })\n            ,\n            -y", "y, xs.Count(z => { return true; }), -y", "\n", DisplayName = "On both sides of a comma, LF")]
    [DataRow("y, xs.Count(z => { return true; })\n            ,\n            -y", "y, xs.Count(z => { return true; }), -y", "\r\n", DisplayName = "On both sides of a comma, CRLF")]
    [DataRow("y, xs.Count(z => { return true; }),\n\n            -y", "y, xs.Count(z => { return true; }), -y", "\n", DisplayName = "Blank line behind a comma, LF")]
    [DataRow("y, xs.Count(z => { return true; }),\n\n            -y", "y, xs.Count(z => { return true; }), -y", "\r\n", DisplayName = "Blank line behind a comma, CRLF")]
    [DataRow("y, xs\n            .Count(z => { return true; }),\n            -y", "y, xs.Count(z => { return true; }), -y", "\n", DisplayName = "Ordering on one line once its own line break is joined, LF")]
    [DataRow("y, xs\n            .Count(z => { return true; }),\n            -y", "y, xs.Count(z => { return true; }), -y", "\r\n", DisplayName = "Ordering on one line once its own line break is joined, CRLF")]
    public async Task VerifyFixJoinsEveryLineBreakAroundTheCommasOfAnOrderByClauseInTheHeader(string orderings, string expected, string endOfLine)
    {
        await VerifyFixJoinsTheOrderingsInTheHeader(orderings, expected, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins an <c>orderby</c> clause in the header when the ordering that formatting would break over several
    /// lines is the first or the last one
    /// </summary>
    /// <param name="orderings">Orderings of the clause as written</param>
    /// <param name="expected">Orderings of the clause as the fix leaves them</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-075")]
    [DataRow("xs.Count(z => { return true; }),\n            y, -y", "xs.Count(z => { return true; }), y, -y", "\n", DisplayName = "Ordering that formatting would break first, LF")]
    [DataRow("xs.Count(z => { return true; }),\n            y, -y", "xs.Count(z => { return true; }), y, -y", "\r\n", DisplayName = "Ordering that formatting would break first, CRLF")]
    [DataRow("y, -y,\n            xs.Count(z => { return true; })", "y, -y, xs.Count(z => { return true; })", "\n", DisplayName = "Ordering that formatting would break last, LF")]
    [DataRow("y, -y,\n            xs.Count(z => { return true; })", "y, -y, xs.Count(z => { return true; })", "\r\n", DisplayName = "Ordering that formatting would break last, CRLF")]
    public async Task VerifyFixJoinsAnOrderByClauseInTheHeaderWhoseFirstOrLastOrderingFormattingWouldBreak(string orderings,
                                                                                                           string expected,
                                                                                                           string endOfLine)
    {
        await VerifyFixJoinsTheOrderingsInTheHeader(orderings, expected, endOfLine);
    }

    /// <summary>
    /// Verifies the other side: an ordering written over several lines keeps the line breaks around the commas of the <c>orderby</c>
    /// clause in the header as written, and the fix writes none where the clause has none
    /// </summary>
    /// <param name="orderings">Orderings of the clause, as written and as the fix leaves them</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-075")]
    [DataRow("y, xs.Count(z =>\n            {\n                return true;\n            }),\n            -y", "\n", DisplayName = "Lambda written over several lines, LF")]
    [DataRow("y, xs.Count(z =>\n            {\n                return true;\n            }),\n            -y", "\r\n", DisplayName = "Lambda written over several lines, CRLF")]
    [DataRow("xs.Count(z => { return true; }),\n            y\n            + 1, -y", "\n", DisplayName = "Ordering over several lines next to one that formatting would break, LF")]
    [DataRow("xs.Count(z => { return true; }),\n            y\n            + 1, -y", "\r\n", DisplayName = "Ordering over several lines next to one that formatting would break, CRLF")]
    [DataRow("y\n            + 1\n            , -y", "\n", DisplayName = "Line break in front of a comma behind an ordering over several lines, LF")]
    [DataRow("y\n            + 1\n            , -y", "\r\n", DisplayName = "Line break in front of a comma behind an ordering over several lines, CRLF")]
    public async Task VerifyFixKeepsAnOrderByClauseInTheHeaderWithAnOrderingWrittenOverSeveralLines(string orderings, string endOfLine)
    {
        var testCode = $$"""
                         using System.Linq;

                         class C
                         {
                             void M(int[] xs)
                             {
                                 foreach (var x in from y in xs orderby {{orderings}} select y) {|RH5403:{|} M(xs); }
                             }
                         }
                         """;
        var fixedCode = $$"""
                          using System.Linq;

                          class C
                          {
                              void M(int[] xs)
                              {
                                  foreach (var x in from y in xs orderby {{orderings}} select y)
                                  {
                                      M(xs);
                                  }
                              }
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an ordering on one line keeps the line break of its <c>orderby</c> clause in the header as written when the ordering
    /// holds a local function with an attribute list, which formatting would put on a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-075")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixKeepsAnOrderByClauseInTheHeaderWithAnAttributedLocalFunctionInAnOrdering(string endOfLine)
    {
        const string testCode = """
                                using System;
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        foreach (var x in from y in xs orderby y, xs.Count(z => { [Obsolete] bool F() => true; return F(); }),
                                            -y select y) {|RH5403:{|} M(xs); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int[] xs)
                                     {
                                         foreach (var x in from y in xs orderby y, xs.Count(z => { [Obsolete] bool F() => true; return F(); }),
                                             -y select y)
                                         {
                                             M(xs);
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that before C# 11 the fix joins an <c>orderby</c> clause in the header whose ordering holds a local function with an attribute
    /// list in an interpolation of a non-verbatim interpolated string, where formatting writes no line break behind the attribute list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-BREAK-075")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixJoinsAnOrderByClauseInTheHeaderWithAnAttributedLocalFunctionInAnInterpolationInCSharp10(string endOfLine)
    {
        const string testCode = """
                                using System;
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        foreach (var x in from y in xs orderby $"{xs.Count(z => { [Obsolete] bool F() => true; return F(); })}".Length,
                                            -y select y) {|RH5403:{|} M(xs); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int[] xs)
                                     {
                                         foreach (var x in from y in xs orderby $"{xs.Count(z => { [Obsolete] bool F() => true; return F(); })}".Length, -y select y)
                                         {
                                             M(xs);
                                         }
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the other side: with C# 11, formatting puts the attribute list in the interpolation on a line of its own, so the <c>orderby</c>
    /// clause in the header keeps its line break as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-075")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixKeepsAnOrderByClauseInTheHeaderWithAnAttributedLocalFunctionInAnInterpolationInCSharp11(string endOfLine)
    {
        const string testCode = """
                                using System;
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        foreach (var x in from y in xs orderby $"{xs.Count(z => { [Obsolete] bool F() => true; return F(); })}".Length,
                                            -y select y) {|RH5403:{|} M(xs); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int[] xs)
                                     {
                                         foreach (var x in from y in xs orderby $"{xs.Count(z => { [Obsolete] bool F() => true; return F(); })}".Length,
                                             -y select y)
                                         {
                                             M(xs);
                                         }
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp11)));
    }

    /// <summary>
    /// Verifies that the fix joins an index list in the header whose elements each stand on one line, also when formatting would break the
    /// lambda in one of them over several lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-014")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixJoinsAnIndexListInTheHeaderWithAOneLineElementThatFormattingWouldBreak(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    int[] this[int a, int b] => null;

                                    void M(int[] xs)
                                    {
                                        foreach (var x in this[xs.Count(z => { return true; }),
                                            2]) {|RH5403:{|} M(xs); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     int[] this[int a, int b] => null;

                                     void M(int[] xs)
                                     {
                                         foreach (var x in this[xs.Count(z => { return true; }), 2])
                                         {
                                             M(xs);
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that an element on one line keeps the line break of its index list in the header as written when the element holds a local
    /// function with an attribute list, which formatting would put on a line of its own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-014")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixKeepsAnIndexListInTheHeaderWithAnAttributedLocalFunctionInAnElement(string endOfLine)
    {
        const string testCode = """
                                using System;
                                using System.Linq;

                                class C
                                {
                                    int[] this[int a, int b] => null;

                                    void M(int[] xs)
                                    {
                                        foreach (var x in this[xs.Count(z => { [Obsolete] bool F() => true; return F(); }),
                                            2]) {|RH5403:{|} M(xs); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int[] this[int a, int b] => null;

                                     void M(int[] xs)
                                     {
                                         foreach (var x in this[xs.Count(z => { [Obsolete] bool F() => true; return F(); }),
                                             2])
                                         {
                                             M(xs);
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that before C# 11 the fix joins an index list in the header whose element holds a local function with an attribute list in an
    /// interpolation of a non-verbatim interpolated string, where formatting writes no line break behind the attribute list
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-044")]
    [Requirement("FMT-BREAK-014")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixJoinsAnIndexListInTheHeaderWithAnAttributedLocalFunctionInAnInterpolationInCSharp10(string endOfLine)
    {
        const string testCode = """
                                using System;
                                using System.Linq;

                                class C
                                {
                                    int[] this[int a, int b] => null;

                                    void M(int[] xs)
                                    {
                                        foreach (var x in this[$"{xs.Count(z => { [Obsolete] bool F() => true; return F(); })}".Length,
                                            2]) {|RH5403:{|} M(xs); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System;
                                 using System.Linq;

                                 class C
                                 {
                                     int[] this[int a, int b] => null;

                                     void M(int[] xs)
                                     {
                                         foreach (var x in this[$"{xs.Count(z => { [Obsolete] bool F() => true; return F(); })}".Length, 2])
                                         {
                                             M(xs);
                                         }
                                     }
                                 }
                                 """;

        await Verify(ConvertEndOfLine(testCode, endOfLine),
                     ConvertEndOfLine(fixedCode, endOfLine),
                     test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10)));
    }

    /// <summary>
    /// Verifies the other side: an element written over several lines keeps the line break behind the comma of the index list in the header
    /// as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-014")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixKeepsAnIndexListInTheHeaderWithAnElementWrittenOverSeveralLines(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    int[] this[int a, int b] => null;

                                    void M(int[] xs)
                                    {
                                        foreach (var x in this[xs.Count(z =>
                                            {
                                                return true;
                                            }),
                                            2]) {|RH5403:{|} M(xs); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     int[] this[int a, int b] => null;

                                     void M(int[] xs)
                                     {
                                         foreach (var x in this[xs.Count(z =>
                                             {
                                                 return true;
                                             }),
                                             2])
                                         {
                                             M(xs);
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the other side: a header that cannot keep its lines, because its <c>select</c> stands left of the statement, is laid out
    /// as the formatter lays it out, so the lambda is broken over several lines and wraps the clause
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-BREAK-075")]
    [Requirement("FMT-INDENT-041")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyFixWrapsAnOrderByClauseInAHeaderThatCannotKeepItsLines(string endOfLine)
    {
        const string testCode = """
                                using System.Linq;

                                class C
                                {
                                    void M(int[] xs)
                                    {
                                        foreach (var x in from y in xs orderby y, xs.Count(z => { return true; }),
                                            -y
                                    select y) {|RH5403:{|} M(xs); }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 using System.Linq;

                                 class C
                                 {
                                     void M(int[] xs)
                                     {
                                         foreach (var x in from y in xs
                                                           orderby y,
                                                                   xs.Count(z =>
                                                                            {
                                                                                return true;
                                                                            }),
                                                                   -y
                                                           select y)
                                         {
                                             M(xs);
                                         }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies the change example: a comment in front of the <c>&lt;</c> of a type argument list withholds the fix, because the
    /// formatter refuses the statement it would format, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-010")]
    [Requirement("FMT-UNSUP-017")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task VerifyNoFixIsOfferedForACommentInFrontOfATypeArgumentList(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  int[] M(bool b)
                                  {
                                      if (b) {|RH5403:{|} return Array.Empty /* c */ <int>(); }

                                      return null;
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    /// <summary>
    /// Verifies that the fix, which keeps the code of the lambda and moves it as one piece, leaves the lines of the inactive
    /// directives in its body as written where the formatter would remove one of the blank lines next to them
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-035")]
    [Requirement("FMT-PIPE-044")]
    public async Task FixKeepsDirectiveLinesOfAConditionNextToAnOpeningOfAString(string endOfLine)
    {
        const string source = $$"""
                                using System;

                                class C
                                {
                                    void M(int a)
                                    {
                                        if (Q(x =>
                                              {
                                                  int y = x;


                                {{KeptDirectiveLines.InsideAString}}


                                                  return y;
                                              })) {|RH5403:{|} a++; }
                                    }

                                    bool Q(Func<int, int> f)
                                    {
                                        return true;
                                    }
                                }
                                """;
        const string fixedSource = $$"""
                                     using System;

                                     class C
                                     {
                                         void M(int a)
                                         {
                                             if (Q(x =>
                                                   {
                                                       int y = x;


                                     {{KeptDirectiveLines.InsideAString}}


                                                       return y;
                                                   }))
                                             {
                                                 a++;
                                             }
                                         }

                                         bool Q(Func<int, int> f)
                                         {
                                             return true;
                                         }
                                     }
                                     """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that the fix joins an <c>orderby</c> clause in the header that has the given ordering
    /// </summary>
    /// <param name="ordering">Ordering that formatting would break over several lines</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixJoinsOrderByClauseInTheHeader(string ordering, string endOfLine)
    {
        var testCode = $$"""
                         using System.Linq;

                         class C
                         {
                             void M(int[] xs)
                             {
                                 foreach (var x in from y in xs orderby y, {{ordering}},
                                     -y select y) {|RH5403:{|} M(xs); }
                             }
                         }

                         struct R
                         {
                             public int A;
                         }
                         """;
        var fixedCode = $$"""
                          using System.Linq;

                          class C
                          {
                              void M(int[] xs)
                              {
                                  foreach (var x in from y in xs orderby y, {{ordering}}, -y select y)
                                  {
                                      M(xs);
                                  }
                              }
                          }

                          struct R
                          {
                              public int A;
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix joins the orderings of an <c>orderby</c> clause in the header
    /// </summary>
    /// <param name="orderings">Orderings of the clause as written</param>
    /// <param name="expected">Orderings of the clause as the fix leaves them</param>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixJoinsTheOrderingsInTheHeader(string orderings, string expected, string endOfLine)
    {
        var testCode = $$"""
                         using System.Linq;

                         class C
                         {
                             void M(int[] xs)
                             {
                                 foreach (var x in from y in xs orderby {{orderings}} select y) {|RH5403:{|} M(xs); }
                             }
                         }
                         """;
        var fixedCode = $$"""
                          using System.Linq;

                          class C
                          {
                              void M(int[] xs)
                              {
                                  foreach (var x in from y in xs orderby {{expected}} select y)
                                  {
                                      M(xs);
                                  }
                              }
                          }
                          """;

        await VerifyCodeFixWithEndOfLine(testCode, fixedCode, endOfLine);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if ( a>0 ) {|#0:{|} a++; }
                                        while ( a>0 ) {|#1:{|} a--; }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if ( a>0 )
                                         {
                                             a++;
                                         }
                                         while ( a>0 )
                                         {
                                             a--;
                                         }
                                     }
                                 }
                                 """;

        // Each fix lays out the braces of its own statement and keeps that statement's header
        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}