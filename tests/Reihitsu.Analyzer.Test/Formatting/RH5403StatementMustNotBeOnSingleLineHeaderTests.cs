using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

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
    /// keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task VerifyACommentBetweenTheHeaderAndTheOpeningBraceStaysBehindTheHeader(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if ( a>0 ) /* c */ {|RH5403:{|} a++; }
                                        while ( a>0 ) // c
                                        {|RH5403:{|} a--; }
                                    }
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     void M(int a)
                                     {
                                         if ( a>0 ) /* c */
                                         {
                                             a++;
                                         }
                                         while ( a>0 ) // c
                                         {
                                             a--;
                                         }
                                     }
                                 }
                                 """;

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
    /// Verifies the change doc's example of a rare class: a header that spans lines with a tab in front of one of its lines
    /// withholds the fix, while the diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-013")]
    public async Task VerifyNoFixIsOfferedForAHeaderThatSpansLinesWithATabInFrontOfALine(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    void M(int a)
                                    {
                                        if (N(1,
                                →→→→2)) {|RH5403:{|} a--; }
                                    }

                                    bool N(int x, int y) => x > y;
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(testCode), endOfLine));
    }

    /// <summary>
    /// Verifies the change example: the fix joins the orderings of an <c>orderby</c> clause in the header of its statement onto one
    /// line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-BREAK-073")]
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