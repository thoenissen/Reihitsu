using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests how <see cref="RH5403StatementMustNotBeOnSingleLineAnalyzer"/> and
/// <see cref="RH5403StatementMustNotBeOnSingleLineCodeFixProvider"/> handle a block without a statement
/// </summary>
[TestClass]
public class RH5403StatementMustNotBeOnSingleLineEmptyBlockTests : BatchCodeFixTestsBase<RH5403StatementMustNotBeOnSingleLineAnalyzer, RH5403StatementMustNotBeOnSingleLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that an empty block and one that holds only a comment are reported like a block with statements, on the line of
    /// the header and below it, and that a block over two lines, the blocks of a <c>try</c> statement, and the body of a lambda
    /// are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-001")]
    [Requirement("RH5403-002")]
    public async Task EmptyBlockOnOneLineIsReported()
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        if (a) {|RH5403:{|} M(a); }
                                        else {|RH5403:{|} M(a); M(a); }
                                        while (a) {|RH5403:{|} }
                                        if (a) {|RH5403:{|} } else {|RH5403:{|} }
                                        if (a)
                                        {|RH5403:{|} }
                                        while (a) {|RH5403:{|} /* wait */ }
                                        if (a)
                                        {
                                        }
                                        try { } finally { }
                                        System.Action f = () => { M(a); };
                                    }
                                }
                                """;

        await Verify(testData);
    }

    /// <summary>
    /// Verifies that the empty block on one line of each remaining covered statement is reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5403-001")]
    [Requirement("SHARED-BLOCK-001")]
    public async Task EmptyBlockOfEveryCoveredStatementIsReported()
    {
        const string testData = """
                                using System.IO;

                                class C
                                {
                                    unsafe void M(bool a, int c, int[] xs)
                                    {
                                        for (;;) {|RH5403:{|} }
                                        foreach (var x in xs) {|RH5403:{|} }
                                        foreach (var (x, y) in new (int, int)[1]) {|RH5403:{|} }
                                        lock (this) {|RH5403:{|} }
                                        using (var s = new MemoryStream()) {|RH5403:{|}}
                                        fixed (int* p = xs) {|RH5403:{|} }
                                        do {|RH5403:{|} } while (a);
                                        try { } catch { } finally { }
                                        { }
                                    }
                                }
                                """;

        await Verify(testData, test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
    }

    /// <summary>
    /// Verifies that the fix puts each brace of an empty block on its own line, and that it is withheld for a block that holds
    /// a comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-017")]
    public async Task EmptyBlocksAreLaidOutAndACommentWithholdsTheFix(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a)
                                    {
                                        while (a) {|RH5403:{|} }
                                        if (a) {|RH5403:{|} } else {|RH5403:{|} }
                                        if (a)
                                        {|RH5403:{|} }
                                        while (a) {|RH5403:{|} /* wait */ }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a)
                                     {
                                         while (a)
                                         {
                                         }
                                         if (a)
                                         {
                                         }
                                         else
                                         {
                                         }
                                         if (a)
                                         {
                                         }
                                         while (a) {|RH5403:{|} /* wait */ }
                                     }
                                 }
                                 """;

        // The block with the comment stays reported and is marked in the expected source
        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     static test =>
                            {
                                test.FixedState.MarkupHandling = MarkupMode.Allow;
                                test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                            });
    }

    /// <summary>
    /// Verifies that no fix is offered for a block that holds only a comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    [Requirement("SHARED-FIX-017")]
    public async Task FixIsWithheldForABlockThatHoldsOnlyAComment(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (a) {|RH5403:{|} /* wait */ }
                                    }
                                }
                                """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(testData, endOfLine));
    }

    /// <summary>
    /// Verifies that the first fix lays out every block of a chain that does not start its line, under the <c>if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5403-003")]
    public async Task EmptyBlocksOfAnElseIfChainBehindALoopHeaderStandUnderTheirIf(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (b) if (a) {|RH5403:{|} } else if (c > 0) {|RH5403:{|} } else {|RH5403:{|} }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         while (b) if (a)
                                                   {
                                                   }
                                                   else if (c > 0)
                                                   {
                                                   }
                                                   else
                                                   {
                                                   }
                                     }
                                 }
                                 """;

        await VerifyFixAllInOneIterationWithEndOfLine(testData, fixedData, endOfLine, 1);
    }

    /// <summary>
    /// Verifies the FMT-PIPE-036 example of an <c>else</c> behind the whole <c>if</c> that owns it, on one line: the fix of the
    /// second block puts the braces and the body under that <c>if</c>, which starts the line, not under the <c>else</c>, and
    /// the fix of the first, empty block lays out the whole statement
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-036")]
    [Requirement("RH5403-003")]
    public async Task FixOfAnElseIfBehindAWholeIfOnOneLinePutsTheBracesWhereTheLineStarts(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool x, bool y)
                                    {
                                        if (x) {|RH5403:{|} } else if (y) {|RH5403:{|} M(y, x); }
                                    }
                                }
                                """;
        const string fixedByElseIfData = """
                                         class C
                                         {
                                             void M(bool x, bool y)
                                             {
                                                 if (x) {|RH5403:{|} } else if (y)
                                                 {
                                                     M(y, x);
                                                 }
                                             }
                                         }
                                         """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool x, bool y)
                                     {
                                         if (x)
                                         {
                                         }
                                         else if (y)
                                         {
                                             M(y, x);
                                         }
                                     }
                                 }
                                 """;

        await VerifyFixOfTheElseIfBlock(testData, fixedByElseIfData, endOfLine);
        await VerifyCodeFixWithEndOfLine(fixedByElseIfData, fixedData, endOfLine);
        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    /// <summary>
    /// Verifies the shape the maintainer decided with no special handling: the fix of the second block of an <c>if</c>/<c>else
    /// if</c> chain on the line of a loop header puts the braces of the <c>else if</c> where that line starts, and the fix of
    /// the first, empty block lays out the whole chain under its <c>if</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("FMT-PIPE-036")]
    [Requirement("RH5403-003")]
    public async Task FixOfAnElseIfBehindALoopHeaderOnOneLinePutsTheBracesWhereTheLineStarts(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M(bool b, bool x, bool y)
                                    {
                                        while (b) if (x) {|RH5403:{|} } else if (y) {|RH5403:{|} M(b, y, x); }
                                    }
                                }
                                """;
        const string fixedByElseIfData = """
                                         class C
                                         {
                                             void M(bool b, bool x, bool y)
                                             {
                                                 while (b) if (x) {|RH5403:{|} } else if (y)
                                                 {
                                                     M(b, y, x);
                                                 }
                                             }
                                         }
                                         """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool b, bool x, bool y)
                                     {
                                         while (b) if (x)
                                                   {
                                                   }
                                                   else if (y)
                                                   {
                                                       M(b, y, x);
                                                   }
                                     }
                                 }
                                 """;

        await VerifyFixOfTheElseIfBlock(testData, fixedByElseIfData, endOfLine);
        await VerifyCodeFixWithEndOfLine(fixedByElseIfData, fixedData, endOfLine);
        await VerifyCodeFixWithEndOfLine(testData, fixedData, endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that applying the fix of the block of the <c>else if</c> first gives the expected text, whose other blocks stay reported
    /// </summary>
    /// <param name="source">Source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">Expected text with markup for every remaining diagnostic</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyFixOfTheElseIfBlock(string source, string fixedSource, string endOfLine)
    {
        var actual = await TryApplyCodeFixAtAsync(RemoveMarkup(ConvertEndOfLine(source, endOfLine)),
                                                  RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId,
                                                  root => root.DescendantNodes()
                                                              .OfType<BlockSyntax>()
                                                              .Single(block => block.Parent is IfStatementSyntax { Parent: ElseClauseSyntax })
                                                              .OpenBraceToken
                                                              .GetLocation());

        Assert.AreEqual(RemoveMarkup(ConvertEndOfLine(fixedSource, endOfLine)), actual);

        await Verify(ConvertEndOfLine(fixedSource, endOfLine));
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
                                        while (a) {|#0:{|} }
                                        if (a) {|#1:{|} c++; }
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(bool a, bool b, int c, int[] xs)
                                     {
                                         while (a)
                                         {
                                         }
                                         if (a)
                                         {
                                             c++;
                                         }
                                     }
                                 }
                                 """;

        return new FixAllScenario(testData, fixedData, Diagnostics(RH5403StatementMustNotBeOnSingleLineAnalyzer.DiagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}