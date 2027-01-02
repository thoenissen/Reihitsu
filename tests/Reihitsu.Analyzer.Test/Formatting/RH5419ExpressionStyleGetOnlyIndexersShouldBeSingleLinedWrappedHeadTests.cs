using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for <see cref="RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer"/>
/// and <see cref="RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedCodeFixProvider"/> with a line break in the head of the
/// declaration, in front of its parameter list
/// </summary>
[TestClass]
public class RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedWrappedHeadTests : BatchCodeFixTestsBase<RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer, RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedCodeFixProvider>
{
    #region Fields

    /// <summary>
    /// The line breaks every head is verified with
    /// </summary>
    private static readonly string[] _lineEndings = ["\n", "\r\n"];

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies that a indexer is reported for a line break in any gap of its head, under LF and CRLF, and that the fix joins it
    /// </summary>
    /// <param name="head">The head as written</param>
    /// <param name="joinedHead">The head as the fix writes it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrappedHeadRows.JoinedHeads), typeof(WrappedHeadRows))]
    [Requirement("RH5419-001")]
    [Requirement("RH5419-003")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyWrappedHeadIsReportedAndJoined(string head, string joinedHead)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyEachFix(WrapInClass($"{{|RH5419:{WriteMember(head)}|}}"), WrapInClass(WriteMember(joinedHead)), endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text at a line break of the head does not keep the indexer from being reported,
    /// under LF and CRLF, and that no code fix is offered
    /// </summary>
    /// <param name="head">The head as written</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrappedHeadRows.HeadsWithTriviaAtTheLineBreak), typeof(WrappedHeadRows))]
    [Requirement("RH5419-001")]
    [Requirement("RH5419-004")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyWrappedHeadWithTriviaIsReportedWithoutAFix(string head)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyNoFix(WrapInClass($"{{|RH5419:{WriteMember(head)}|}}"), endOfLine);
        }
    }

    /// <summary>
    /// Verifies the other side: a comment in a head on one line does not make the head wrapped, so the indexer is not reported
    /// </summary>
    /// <param name="head">The head as written</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrappedHeadRows.HeadsWithACommentOnOneLine), typeof(WrappedHeadRows))]
    [Requirement("RH5419-001")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyHeadOnOneLineWithACommentIsNotReported(string head)
    {
        await Verify(WrapInClass(WriteMember(head)), AllowUnsafe);
    }

    /// <summary>
    /// Verifies that the attribute lists of a indexer, the line breaks behind them, and the trivia in front of its first modifier are not
    /// part of the head
    /// </summary>
    /// <param name="head">The head as written</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrappedHeadRows.HeadsBehindOtherLineBreaks), typeof(WrappedHeadRows))]
    [Requirement("RH5419-001")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyLineBreaksInFrontOfTheHeadAreNotReported(string head)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await Verify(ConvertEndOfLine(WrapInClass(WriteMember(head)), endOfLine), AllowUnsafe);
        }
    }

    /// <summary>
    /// Verifies that a modifier written once per branch of a conditional group makes the head wrapped: the directive stands between the
    /// modifier and the type
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-001")]
    [Requirement("RH5419-004")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyModifierWrittenInAConditionalGroupIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if DEBUG
                                  public
                              #else
                                  {|RH5419:internal
                              #endif
                                      int this[int i] => 1;|}
                              }
                              """;

        await VerifyNoFix(source, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a wrapped head is reported, also between <c>this</c> and the <c>[</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-001")]
    public async Task VerifySpecificationExampleOfAWrappedHeadIsReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int
                                      this[int i] => i;|}

                                  {|RH5419:public
                                      int this[long i] => 1;|}

                                  {|RH5419:(int X,
                                   int Y) this[short i] => (1, 2);|}

                                  {|RH5419:int this
                                      [byte i] => i;|}
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine), AllowUnsafe);
    }

    /// <summary>
    /// Verifies the specification example: the fix joins a wrapped head in front of a parameter list on one line
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifySpecificationExampleFixJoinsAWrappedHead(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    {|RH5419:int
                                        this[int i] => i;|}

                                    {|RH5419:(int X,
                                     int Y) this[short i] => (1, 2);|}

                                    {|RH5419:int this
                                        [byte i] => i;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     int this[int i] => i;

                                     (int X, int Y) this[short i] => (1, 2);

                                     int this[byte i] => i;
                                 }
                                 """;

        await VerifyEachFix(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a line break between <c>this</c> and the <c>[</c> next to a comment or a directive is reported although the rest of the
    /// indexer stands on one line, and that no code fix is offered
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-001")]
    [Requirement("RH5419-004")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyCommentOrDirectiveBetweenThisAndTheOpeningBracketIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  {|RH5419:int this // c
                                      [int i] => i;|}

                                  {|RH5419:int this
                                      /* c */ [long i] => 1;|}

                                  {|RH5419:int this /* a
                                      b */ [short i] => i;|}

                                  {|RH5419:int this
                              #if X
                              #endif
                                      [byte i] => i;|}
                              }
                              """;

        await VerifyNoFix(source, endOfLine);
    }

    /// <summary>
    /// Verifies the other side: a comment between <c>this</c> and the <c>[</c> on one line does not make the head wrapped
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-001")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyCommentBetweenThisAndTheOpeningBracketOnOneLineIsNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  int this /* c */ [int i] => i;
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine), AllowUnsafe);
    }

    /// <summary>
    /// Verifies that a line break inside a function-pointer type, of the indexer or of a parameter, is joined and does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-003")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixJoinsAFunctionPointerTypeOfTheIndexerAndOfAParameter(string endOfLine)
    {
        const string testCode = """
                                unsafe class C
                                {
                                    {|RH5419:delegate*
                                        <int, void> this[int a,
                                                         int b] => null;|}

                                    {|RH5419:int this[long a, delegate* unmanaged[Cdecl,
                                                                         SuppressGCTransition]<int, void> b] => 1;|}
                                }
                                """;
        const string fixedCode = """
                                 unsafe class C
                                 {
                                     delegate*<int, void> this[int a, int b] => null;

                                     int this[long a, delegate* unmanaged[Cdecl, SuppressGCTransition]<int, void> b] => 1;
                                 }
                                 """;

        await VerifyEachFix(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a line break behind <c>ref</c> or behind <c>readonly</c> is reported and joined
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5419-001")]
    [Requirement("RH5419-003")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyFixJoinsTheKeywordsOfARefReturn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    private static int _value;

                                    {|RH5419:ref
                                        int this[int i] => ref _value;|}

                                    {|RH5419:ref
                                        readonly
                                        int this[long i] => ref _value;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     private static int _value;

                                     ref int this[int i] => ref _value;

                                     ref readonly int this[long i] => ref _value;
                                 }
                                 """;

        await VerifyEachFix(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which promises one line, is withheld for a query, whose clauses keep the indexer on several lines, while the
    /// diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5419-004")]
    public async Task VerifyFixIsWithheldForAQuery(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Linq;

                              class C
                              {
                                  private int[] _all;

                                  {|RH5419:IEnumerable<int> this[int i]
                                      => from x in _all where x > 0 select x;|}

                                  {|RH5419:IEnumerable<int> this[string s] =>
                                      from x in _all select x;|}
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine));
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Wraps a member in a class with the using directives and the interface the heads use
    /// </summary>
    /// <param name="member">The member</param>
    /// <returns>The source text</returns>
    private static string WrapInClass(string member)
    {
        return $"using System;\nusing System.Collections.Generic;\n\ninterface I<T>\n{{\n    T this[int i] => default;\n}}\n\nunsafe class C : I<int>\n{{\n    {member}\n}}";
    }

    /// <summary>
    /// Writes the reported member with a head
    /// </summary>
    /// <param name="head">The head, with <c>N</c> in the place of the name</param>
    /// <returns>The member</returns>
    private static string WriteMember(string head)
    {
        return $"{WrappedHeadRows.WithName(head, "this[int i]")} => default;";
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the result of the code fix, and that applying the fix once per marked
    /// diagnostic to the raw text returns exactly the expected text
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyEachFix(string source, string fixedSource, string endOfLine)
    {
        var expected = ConvertEndOfLine(fixedSource, endOfLine);

        await Verify(ConvertEndOfLine(source, endOfLine), expected, static test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));

        var current = RemoveMarkup(ConvertEndOfLine(source, endOfLine));
        var diagnosticCount = source.Split("{|RH5419:").Length - 1;

        for (var index = 0; index < diagnosticCount; index++)
        {
            current = await ApplyCodeFixAsync(current);
        }

        Assert.AreEqual(expected, current);
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source, and that no code fix is offered for any of them
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="endOfLine">Line break of the source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoFix(string source, string endOfLine)
    {
        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), AllowUnsafe);
    }

    /// <summary>
    /// Compiles the test project with unsafe code
    /// </summary>
    /// <param name="test">The test to configure</param>
    private static void AllowUnsafe(CSharpAnalyzerVerifierTest<RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer> test)
    {
        test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject);
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testCode = """
                                internal class C
                                {
                                    {|#0:public
                                        int this[int i] => 1;|}
                                    {|#1:public int
                                        this[long i] => 2;|}
                                    {|#2:public (int X,
                                            int Y) this
                                        [short i] => (1, 2);|}
                                }
                                """;
        const string fixedCode = """
                                 internal class C
                                 {
                                     public int this[int i] => 1;
                                     public int this[long i] => 2;
                                     public (int X, int Y) this[short i] => (1, 2);
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}