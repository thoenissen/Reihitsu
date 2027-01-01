using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests which later lines of an embedded statement <see cref="RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider"/>
/// takes as written from the statement, which then keeps its code, and which as written from its owner
/// </summary>
[TestClass]
public class RH5120EmbeddedStatementsMustStartOnTheirOwnLineLaterLinesTests : BatchCodeFixTestsBase<RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer, RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that braces in the column of a <c>do</c>, a wrapped argument and braces one level deeper, and the body of an
    /// <c>if</c> two levels deeper are laid out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task LinesWrittenFromTheDoAreLaidOut(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|RH5120:if (b)
                                        {
                                            c  --;
                                        }|} while (a);
                                        do {|RH5120:N(c+1,
                                            c);|} while (a);
                                        do {|RH5120:if (b)
                                            {
                                                c  --;
                                            }|} while (a);
                                        do {|RH5120:if (b)
                                                c  --;|} while (a);
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             if (b)
                                             {
                                                 c--;
                                             }
                                         while (a);
                                         do
                                             N(c + 1,
                                               c);
                                         while (a);
                                         do
                                             if (b)
                                             {
                                                 c--;
                                             }
                                         while (a);
                                         do
                                             if (b)
                                                 c--;
                                         while (a);
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a body whose leftmost later line is written from its own first token keeps its code, also when a deeper
    /// line or the same line stands two levels right of the owner
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task LinesWrittenFromTheBodyKeepTheirCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|RH5120:if (b)
                                           {
                                               c  --;
                                           }|} while (a);
                                        do {|RH5120:N(c+1,
                                             c);|} while (a);
                                        do {|RH5120:if (b)
                                           {
                                                c  --;
                                           }|} while (a);
                                        for(;;) {|RH5120:if (b)
                                                {
                                                    c  --;
                                                }|}
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             if (b)
                                             {
                                                 c  --;
                                             }
                                         while (a);
                                         do
                                             N(c+1,
                                               c);
                                         while (a);
                                         do
                                             if (b)
                                             {
                                                  c  --;
                                             }
                                         while (a);
                                         for(;;)
                                             if (b)
                                             {
                                                 c  --;
                                             }
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that braces one level right of a <c>do</c> are written from it unless two spaces put the body into the same
    /// column
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task ColumnOfTheBodyAndNotTheOwnersKindDecides(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do  {|RH5120:if (b)
                                        {
                                            c  --;
                                        }|} while (a);
                                        do  {|RH5120:if (b)
                                            {
                                                c  --;
                                            }|} while (a);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             if (b)
                                             {
                                                 c--;
                                             }
                                         while (a);
                                         do
                                             if (b)
                                             {
                                                 c  --;
                                             }
                                         while (a);
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that lines left of the body are laid out under a <c>for</c> and a <c>while</c>, up to one column left of it,
    /// and that a line in the column of the body keeps its code
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task LinesLeftOfTheBodyAreLaidOutBehindOtherOwners(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        for(;;) {|RH5120:if (b)
                                            {
                                                c  --;
                                            }|}
                                        while (a) {|RH5120:N(c+1,
                                                c);|}
                                        while (a) {|RH5120:N(c+1,
                                                 c);|}
                                        while (a) {|RH5120:N(c+1,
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
                                     void M(bool a, bool b, int c)
                                     {
                                         for(;;)
                                             if (b)
                                             {
                                                 c--;
                                             }
                                         while (a)
                                             N(c + 1,
                                               c);
                                         while (a)
                                             N(c + 1,
                                               c);
                                         while (a)
                                             N(c+1,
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
    /// Verifies that lines written from the start of the line, from a <c>do</c> or a <c>while</c> further right on it, or
    /// from a label are laid out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task OwnerThatDoesNotStartItsLineIsMeasuredFromBothColumns(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        c++; do {|RH5120:if (b)
                                        {
                                            c  --;
                                        }|} while (a);
                                        c++; do {|RH5120:if (b)
                                                 {
                                                     c  --;
                                                 }|} while (a);
                                        c++; c++; while (a) {|RH5120:if (b)
                                                  {
                                                      c  --;
                                                  }|}
                                        L: do {|RH5120:if (b)
                                                {
                                                    c  --;
                                                }|} while (a);
                                        if (a) goto L;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         c++; do
                                                  if (b)
                                                  {
                                                      c--;
                                                  }
                                              while (a);
                                         c++; do
                                                  if (b)
                                                  {
                                                      c--;
                                                  }
                                              while (a);
                                         c++; c++; while (a)
                                                       if (b)
                                                       {
                                                           c--;
                                                       }
                                         L: do
                                             if (b)
                                             {
                                                 c--;
                                             }
                                         while (a);
                                         if (a) goto L;
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the lines of a raw string literal count, and that a line in a verbatim string and a line that hangs from
    /// a joined argument do not
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task OnlyLinesThatMoveWithTheBodyCount(string endOfLine)
    {
        const string testData = """"
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        do {|RH5120:S( """
                                            x
                                            """);|} while (a);
                                        do {|RH5120:S( @"x
                                            y");|} while (a);
                                        do {|RH5120:N(
                                            c+1,
                                            c);|} while (a);
                                    }

                                    void N(int x, int y)
                                    {
                                    }

                                    void S(string x)
                                    {
                                    }
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     void M(bool a, int c)
                                     {
                                         do
                                             S("""
                                               x
                                               """);
                                         while (a);
                                         do
                                             S( @"x
                                             y");
                                         while (a);
                                         do
                                             N(c+1,
                                               c);
                                         while (a);
                                     }

                                     void N(int x, int y)
                                     {
                                     }

                                     void S(string x)
                                     {
                                     }
                                 }
                                 """";

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that an <c>if</c> and its <c>else</c> with braces in the column of the <c>do</c> are laid out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task ElseBelowTheColumnOfTheDoIsLaidOut(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|RH5120:if (b)
                                        {
                                            c  --;
                                        }
                                        else
                                        {
                                            c  ++;
                                        }|} while (a);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             if (b)
                                             {
                                                 c--;
                                             }
                                             else
                                             {
                                                 c++;
                                             }
                                         while (a);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a <c>foreach</c>, a <c>switch</c>, and a <c>try</c> with braces in the column of the <c>do</c> are laid
    /// out without new braces
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task BracesOfEveryKindOfBodyInTheColumnOfTheDoAreLaidOut(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        do {|RH5120:foreach (var x in xs)
                                        {
                                            c  -= x;
                                        }|} while (a);
                                        do {|RH5120:switch (c)
                                        {
                                            case 1:
                                                c  --;
                                                break;
                                        }|} while (a);
                                        do {|RH5120:try
                                        {
                                            c  --;
                                        }
                                        finally
                                        {
                                            c  ++;
                                        }|} while (b);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         do
                                             foreach (var x in xs)
                                             {
                                                 c -= x;
                                             }
                                         while (a);
                                         do
                                             switch (c)
                                             {
                                                 case 1:
                                                     c--;
                                                     break;
                                             }
                                         while (a);
                                         do
                                             try
                                             {
                                                 c--;
                                             }
                                             finally
                                             {
                                                 c++;
                                             }
                                         while (b);
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a call with the block of a lambda in the column of the <c>do</c> is laid out
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task LambdaBlockInTheColumnOfTheDoIsLaidOut(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|RH5120:Run(() =>
                                        {
                                            c  --;
                                        });|} while (a);
                                    }

                                    void Run(Action f)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             Run(() =>
                                                 {
                                                     c--;
                                                 });
                                         while (a);
                                     }

                                     void Run(Action f)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the unbraced body of an <c>if</c> one level deeper than the <c>do</c> is laid out without braces
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-009")]
    public async Task UnbracedBodyOfAnIfOneLevelRightOfTheDoIsLaidOut(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|RH5120:if (b)
                                            c  --;|} while (a);
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             if (b)
                                                 c--;
                                         while (a);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do {|#0:if (b)
                                        {
                                            c--;
                                        }|} while (a);
                                        do {|#1:N(c,
                                            c);|} while (b);
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c)
                                     {
                                         do
                                             if (b)
                                             {
                                                 c--;
                                             }
                                         while (a);
                                         do
                                             N(c,
                                               c);
                                         while (b);
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}