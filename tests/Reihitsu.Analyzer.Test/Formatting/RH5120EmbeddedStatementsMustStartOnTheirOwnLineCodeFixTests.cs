using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests where <see cref="RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider"/> puts an embedded statement that
/// keeps its code
/// </summary>
[TestClass]
public class RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixTests : BatchCodeFixTestsBase<RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer, RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that the fix gives each body a line of its own, one level deeper than its owner, gives the <c>while</c> of a
    /// <c>do</c> a line of its own, and leaves the header, the code of the body, and the lines between the statements as
    /// written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    public async Task BodyMovesOneLevelDeeperAndKeepsItsCode(string endOfLine)
    {
        const string testData = """
                                using System.IO;

                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        while ( a&&b ){|RH5120:c--;|}
                                        do {|RH5120:c--;|} while (a);
                                        while (a) {|RH5120:if (c > 0) { c--; }|}
                                        using (var s = new MemoryStream()) {|RH5120:using (var t = new MemoryStream()) {|RH5120:c--;|}|}
                                        L: while (a) {|RH5120:c--;|}
                                        if (a) goto L;
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.IO;

                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         while ( a&&b )
                                             c--;
                                         do
                                             c--;
                                         while (a);
                                         while (a)
                                             if (c > 0) { c--; }
                                         using (var s = new MemoryStream())
                                             using (var t = new MemoryStream())
                                                 c--;
                                         L: while (a)
                                             c--;
                                         if (a) goto L;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix moves the body of each of the seven statements
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    public async Task BodiesOfTheSevenOwnersMove(string endOfLine)
    {
        const string testData = """
                                using System.IO;

                                class C
                                {
                                    unsafe void M(bool a, int c, int[] xs)
                                    {
                                        while (a) {|RH5120:c--;|}
                                        for (;;) {|RH5120:c--;|}
                                        foreach (var x in xs) {|RH5120:c += x;|}
                                        foreach (var (x, y) in new (int, int)[1]) {|RH5120:c += x;|}
                                        lock (this) {|RH5120:c--;|}
                                        using (var s = new MemoryStream()) {|RH5120:c--;|}
                                        fixed (int* p = xs) {|RH5120:c--;|}
                                        do {|RH5120:c--;|} while (a);
                                        if (a) c++; else c--;
                                        while (a)
                                            c--;
                                        while (a) { c--; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.IO;

                                 class C
                                 {
                                     unsafe void M(bool a, int c, int[] xs)
                                     {
                                         while (a)
                                             c--;
                                         for (;;)
                                             c--;
                                         foreach (var x in xs)
                                             c += x;
                                         foreach (var (x, y) in new (int, int)[1])
                                             c += x;
                                         lock (this)
                                             c--;
                                         using (var s = new MemoryStream())
                                             c--;
                                         fixed (int* p = xs)
                                             c--;
                                         do
                                             c--;
                                         while (a);
                                         if (a) c++; else c--;
                                         while (a)
                                             c--;
                                         while (a) { c--; }
                                     }
                                 }
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine, test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies that the fix moves the body of an <c>await foreach</c> and of an <c>await using</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    public async Task BodiesOfTheAwaitFormsMove(string endOfLine)
    {
        const string testData = """
                                using System;
                                using System.Collections.Generic;
                                using System.Threading.Tasks;

                                class C
                                {
                                    async Task M(IAsyncEnumerable<int> xs, IAsyncDisposable d, int c)
                                    {
                                        await foreach (var x in xs) {|RH5120:c += x;|}
                                        await using (d) {|RH5120:c--;|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;
                                 using System.Collections.Generic;
                                 using System.Threading.Tasks;

                                 class C
                                 {
                                     async Task M(IAsyncEnumerable<int> xs, IAsyncDisposable d, int c)
                                     {
                                         await foreach (var x in xs)
                                             c += x;
                                         await using (d)
                                             c--;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a body whose later lines are written from its first token moves with them, among others what the RH5403
    /// fix leaves
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    public async Task BodyThatSpansLinesMovesAsOnePiece(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        while (a) {|RH5120:if (c > 0)
                                                  {
                                                      c--;
                                                  }|}
                                        while (a) {|RH5120:N(c,
                                                    c);|}
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         while (a)
                                             if (c > 0)
                                             {
                                                 c--;
                                             }
                                         while (a)
                                             N(c,
                                               c);
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the body stands one level deeper than an owner behind another statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    public async Task BodyMovesUnderAnOwnerThatDoesNotStartItsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        c++; while (a) {|RH5120:c--;|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         c++; while (a)
                                                  c--;
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the condition of a <c>do</c> is laid out when its later line would start left of the <c>do</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    public async Task WhileOfADoThatCannotKeepItsLinesIsLaidOut(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|RH5120:c--;|} while (a
                                            && b);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             c--;
                                         while (a
                                                && b);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the unbraced <c>if</c> statements of a lambda in a laid-out condition stay without braces
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    [Requirement("FMT-PIPE-045")]
    public async Task LambdaInTheConditionOfADoGetsNoBraces(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int F(Func<int> f) => f();

                                    void M(bool a, int c)
                                    {
                                        do {|RH5120:c--;|} while (c > F(() =>
                                        {
                                            if (a) return 1;
                                            return 2;
                                        }));
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     static int F(Func<int> f) => f();

                                     void M(bool a, int c)
                                     {
                                         do
                                             c--;
                                         while (c > F(() =>
                                                      {
                                                          if (a) return 1;

                                                          return 2;
                                                      }));
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the statement behind the owner on its line stays there, and that an owner behind the <c>while</c> of a
    /// <c>do</c> is laid out from its own column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    public async Task CodeBehindTheOwnerStaysOnItsLine(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (a) {|RH5120:c--;|} c++;
                                        do {|RH5120:c--;|} while (a); while (b) {|RH5120:c++;|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         while (a)
                                             c--; c++;
                                         do
                                             c--;
                                         while (a); while (b)
                                                        c++;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the <c>while</c> of a <c>do</c> that starts its line already stays there, in the column of the <c>do</c>,
    /// also below a directive
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    [Requirement("FMT-BREAK-074")]
    public async Task WhileOfADoOnItsOwnLineTakesTheColumnOfTheDo(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        do {|RH5120:c--;|}
                                          while (a);
                                        do {|RH5120:c--;|}
                                #pragma warning disable CS0168
                                        while (a);
                                #pragma warning restore CS0168
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         do
                                             c--;
                                         while (a);
                                         do
                                             c--;
                                 #pragma warning disable CS0168
                                         while (a);
                                 #pragma warning restore CS0168
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the body stands one level deeper than an owner behind a <c>case</c> label and than one in the body of a
    /// lambda
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    public async Task OwnersInASectionAndInALambdaAreLaidOutFromTheirColumn(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        switch (c)
                                        {
                                            case 1: while (a) {|RH5120:c--;|} break;
                                        }
                                        System.Action f = () =>
                                                          {
                                                              lock (xs) {|RH5120:c--;|}
                                                          };
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         switch (c)
                                         {
                                             case 1: while (a)
                                                         c--; break;
                                         }
                                         System.Action f = () =>
                                                           {
                                                               lock (xs)
                                                                   c--;
                                                           };
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix moves the bodies of owners that are top-level statements
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    public async Task OwnersAmongTopLevelStatementsAreLaidOut(string endOfLine)
    {
        const string testData = """
                                var c = 9;
                                while (c > 5) {|RH5120:c--;|}
                                do {|RH5120:c++;|} while (c < 5);
                                """;
        const string fixedData = """
                                 var c = 9;
                                 while (c > 5)
                                     c--;
                                 do
                                     c++;
                                 while (c < 5);
                                 """;

        await VerifyEachCodeFixWithEndOfLine(testData, fixedData, endOfLine, test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that a comment line and a blank line in a body that moves as one piece move with it, and that a directive line
    /// in it keeps its column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    public async Task CommentDirectiveAndBlankLineInTheBodyStay(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (a) {|RH5120:if (c > 0)
                                                  {
                                                      // x
                                                      c--;

                                #pragma warning disable CS0168
                                                      c++;
                                #pragma warning restore CS0168
                                                  }|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         while (a)
                                             if (c > 0)
                                             {
                                                 // x
                                                 c--;

                                 #pragma warning disable CS0168
                                                 c++;
                                 #pragma warning restore CS0168
                                             }
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the lines of a raw string move with the body and that the lines of a verbatim string keep their columns
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-004")]
    public async Task StringLiteralsInTheBodyKeepTheirValue(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (a) {|RH5120:S("""
                                                    x
                                                      y
                                                    """, c);|}
                                        while (a) {|RH5120:S(@"x
                                          y", c);|}
                                    }

                                    void S(string x, int y)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         while (a)
                                             S("""
                                               x
                                                 y
                                               """, c);
                                         while (a)
                                             S(@"x
                                           y", c);
                                     }

                                     void S(string x, int y)
                                     {
                                     }
                                 }
                                 """";

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        L: while (a) {|#0:c--;|}
                                        while (b) {|#1:c--;|}
                                        if (a) goto L;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         L: while (a)
                                             c--;
                                         while (b)
                                             c--;
                                         if (a) goto L;
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}