using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests where <see cref="RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider"/> lays out an embedded statement
/// that cannot keep its lines like formatted code, without braces
/// </summary>
[TestClass]
public class RH5120EmbeddedStatementsMustStartOnTheirOwnLineLaidOutBodyTests : BatchCodeFixTestsBase<RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer, RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that a common block below two headers, a wrapped argument, a block one level deeper than its owner, and a
    /// lambda are laid out like formatted code, without braces around the body
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-005")]
    [Requirement("FMT-PIPE-045")]
    public async Task BodyWrittenFromTheOwnersLineIsLaidOut(string endOfLine)
    {
        const string testData = """
                                using System;
                                using System.IO;

                                class C
                                {
                                    void M(bool a, int c, int[] xs)
                                    {
                                        using (var s = new MemoryStream()) {|RH5120:using (var t = new MemoryStream())
                                        {
                                            c--;
                                        }|}
                                        while (a) {|RH5120:N(c,
                                            c);|}
                                        while (a) {|RH5120:if (c > 0)
                                            {
                                                c--;
                                            }|}
                                        while (c > 0) {|RH5120:Array.ForEach(xs, x =>
                                        {
                                            c--;
                                        });|}
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;
                                 using System.IO;

                                 class C
                                 {
                                     void M(bool a, int c, int[] xs)
                                     {
                                         using (var s = new MemoryStream())
                                             using (var t = new MemoryStream())
                                             {
                                                 c--;
                                             }
                                         while (a)
                                             N(c,
                                               c);
                                         while (a)
                                             if (c > 0)
                                             {
                                                 c--;
                                             }
                                         while (c > 0)
                                             Array.ForEach(xs,
                                                           x =>
                                                           {
                                                               c--;
                                                           });
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that the bodies, the switch section, and the expression-bodied local function inside a laid-out body get no
    /// braces, and that a nested loop body and an <c>else</c> get a line of their own
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-005")]
    [Requirement("FMT-PIPE-045")]
    [Requirement("FMT-BREAK-004")]
    public async Task CodeInsideALaidOutBodyGetsNoBraces(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        foreach (var x in xs) {|RH5120:if (x > 0)
                                            c--;|}
                                        while (a) {|RH5120:while (b) {|RH5120:N(c,
                                            c);|}|}
                                        foreach (var x in xs) {|RH5120:switch (x)
                                        {
                                            case 1:
                                                c--;
                                                c++;
                                                break;
                                        }|}
                                        while (a) {|RH5120:if (b) c++; else N(c,
                                            c);|}
                                        while (a) {|RH5120:Run(() =>
                                        {
                                            int G() => 1;
                                            c = G();
                                        });|}
                                    }

                                    void N(int x, int y)
                                    {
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
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         foreach (var x in xs)
                                             if (x > 0)
                                                 c--;
                                         while (a)
                                             while (b)
                                                 N(c,
                                                   c);
                                         foreach (var x in xs)
                                             switch (x)
                                             {
                                                 case 1:
                                                     c--;
                                                     c++;
                                                     break;
                                             }
                                         while (a)
                                             if (b) c++;
                                             else N(c,
                                                    c);
                                         while (a)
                                             Run(() =>
                                                 {
                                                     int G() => 1;
                                                     c = G();
                                                 });
                                     }

                                     void N(int x, int y)
                                     {
                                     }

                                     void Run(Action f)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 5);
    }

    /// <summary>
    /// Verifies that a body with a line break behind <c>?.</c> is laid out, although every later line stands right of its first
    /// token
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-005")]
    public async Task LineBreakThatMovesAcrossTwoTokensLaysTheBodyOut(string endOfLine)
    {
        const string testData = """
                                class P
                                {
                                    public P Q { get; set; }

                                    public P R { get; set; }

                                    public P F(int x) => this;

                                    void M(bool a, P n)
                                    {
                                        while (a) {|RH5120:n?.Q?.
                                                   F(1)?.R
                                                   ?.F(2);|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 class P
                                 {
                                     public P Q { get; set; }

                                     public P R { get; set; }

                                     public P F(int x) => this;

                                     void M(bool a, P n)
                                     {
                                         while (a)
                                             n?.Q?.F(1)
                                                 ?.R
                                                 ?.F(2);
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a body whose only later line is joined keeps its spacing
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-005")]
    public async Task BodyWhoseOnlyLaterLineIsJoinedKeepsItsCode(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, int c)
                                    {
                                        while (a) {|RH5120:N(
                                            c+1);|}
                                    }

                                    void N(int x)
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
                                             N(c+1);
                                     }

                                     void N(int x)
                                     {
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that a body with a later line left of its first token is laid out, whether moving the body as one piece would
    /// put that line into the column of the owner or one column further left
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-005")]
    [Requirement("RH5120-009")]
    public async Task LaterLineLeftOfTheBodyLaysItOutWhereverTheMoveWouldPutIt(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (a) {|RH5120:N(c,
                                              c+1);|}
                                        while (b) {|RH5120:N(c,
                                             c+1);|}
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         while (a)
                                             N(c,
                                               c + 1);
                                         while (b)
                                             N(c,
                                               c + 1);
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies that fixing the nested diagnostic first gives the same layout as fixing the outer one first, for a body that
    /// cannot keep its lines and for a block below two headers
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-005")]
    public async Task ResultDoesNotDependOnWhetherTheOuterOrTheInnerBodyIsFixedFirst(string endOfLine)
    {
        const string testData = """
                                using System.IO;

                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (a) while (b) N(c,
                                            c);
                                        using (var s = new MemoryStream()) using (var t = new MemoryStream())
                                        {
                                            c--;
                                        }
                                    }

                                    void N(int x, int y)
                                    {
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System.IO;

                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         while (a)
                                             while (b)
                                                 N(c,
                                                   c);
                                         using (var s = new MemoryStream())
                                             using (var t = new MemoryStream())
                                             {
                                                 c--;
                                             }
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        var source = ConvertEndOfLine(testData, endOfLine);
        var outerFirst = await ApplyCodeFixesAtInOrderAsync(source,
                                                            RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer.DiagnosticId,
                                                            static root => GetBodyLocation<WhileStatementSyntax>(root, 0),
                                                            static root => GetBodyLocation<UsingStatementSyntax>(root, 0));
        var innerFirst = await ApplyCodeFixesAtInOrderAsync(source,
                                                            RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer.DiagnosticId,
                                                            static root => GetBodyLocation<WhileStatementSyntax>(root, 1),
                                                            static root => GetBodyLocation<WhileStatementSyntax>(root, 0),
                                                            static root => GetBodyLocation<UsingStatementSyntax>(root, 0));

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), outerFirst);
        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), innerFirst);
    }

    /// <summary>
    /// Verifies that fixing a loop in the body of a <c>do</c> first gives the same layout as fixing the <c>do</c> first, for
    /// later lines written from the <c>do</c> and from the innermost statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5120-005")]
    [Requirement("RH5120-009")]
    public async Task ResultForADoDoesNotDependOnWhetherTheOuterOrTheInnerBodyIsFixedFirst(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        do while (b) N(c+1,
                                            c); while (a);
                                        do while (b) N(c+1,
                                                       c); while (a);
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
                                             while (b)
                                                 N(c + 1,
                                                   c);
                                         while (a);
                                         do
                                             while (b)
                                                 N(c+1,
                                                   c);
                                         while (a);
                                     }

                                     void N(int x, int y)
                                     {
                                     }
                                 }
                                 """;

        var source = ConvertEndOfLine(testData, endOfLine);
        var outerFirst = await ApplyCodeFixesAtInOrderAsync(source,
                                                            RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer.DiagnosticId,
                                                            static root => GetBodyLocation<DoStatementSyntax>(root, 0),
                                                            static root => GetBodyLocation<DoStatementSyntax>(root, 1),
                                                            static root => GetBodyLocation<WhileStatementSyntax>(root, 1));
        var innerFirst = await ApplyCodeFixesAtInOrderAsync(source,
                                                            RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer.DiagnosticId,
                                                            static root => GetBodyLocation<WhileStatementSyntax>(root, 0),
                                                            static root => GetBodyLocation<DoStatementSyntax>(root, 0),
                                                            static root => GetBodyLocation<WhileStatementSyntax>(root, 1),
                                                            static root => GetBodyLocation<DoStatementSyntax>(root, 1));

        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), outerFirst);
        Assert.AreEqual(ConvertEndOfLine(fixedData, endOfLine), innerFirst);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets the location of the body of a loop or a <c>using</c> statement
    /// </summary>
    /// <typeparam name="TOwner">Type of the owner</typeparam>
    /// <param name="root">Syntax root</param>
    /// <param name="index">Index of the owner among the statements of its type, in document order</param>
    /// <returns>The location of the body</returns>
    private static Location GetBodyLocation<TOwner>(SyntaxNode root, int index)
        where TOwner : StatementSyntax
    {
        return root.DescendantNodes()
                   .OfType<TOwner>()
                   .ElementAt(index)
                   .ChildNodes()
                   .OfType<StatementSyntax>()
                   .Single()
                   .GetLocation();
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (a) {|#0:N(c,
                                            c);|}
                                        while (b) {|#1:if (c > 0)
                                        {
                                            c--;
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
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         while (a)
                                             N(c,
                                               c);
                                         while (b)
                                             if (c > 0)
                                             {
                                                 c--;
                                             }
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