using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests for <see cref="RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedAnalyzer"/>
/// and <see cref="RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedCodeFixProvider"/> with a line break in the head of the
/// declaration, in front of its name
/// </summary>
[TestClass]
public class RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedWrappedHeadTests : BatchCodeFixTestsBase<RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedAnalyzer, RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedCodeFixProvider>
{
    #region Fields

    /// <summary>
    /// The line breaks every head is verified with
    /// </summary>
    private static readonly string[] _lineEndings = ["\n", "\r\n"];

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies that a property is reported for a line break in any gap of its head, under LF and CRLF, and that the fix joins it
    /// </summary>
    /// <param name="head">The head as written</param>
    /// <param name="joinedHead">The head as the fix writes it</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrappedHeadRows.JoinedHeads), typeof(WrappedHeadRows))]
    [Requirement("RH5401-001")]
    [Requirement("RH5401-003")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyWrappedHeadIsReportedAndJoined(string head, string joinedHead)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyEachFix(WrapInClass($"{{|RH5401:{WriteMember(head)}|}}"), WrapInClass(WriteMember(joinedHead)), endOfLine);
        }
    }

    /// <summary>
    /// Verifies that a comment, a directive, or disabled text at a line break of the head does not keep the property from being reported,
    /// under LF and CRLF, and that no code fix is offered
    /// </summary>
    /// <param name="head">The head as written</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrappedHeadRows.HeadsWithTriviaAtTheLineBreak), typeof(WrappedHeadRows))]
    [Requirement("RH5401-001")]
    [Requirement("RH5401-004")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyWrappedHeadWithTriviaIsReportedWithoutAFix(string head)
    {
        foreach (var endOfLine in _lineEndings)
        {
            await VerifyNoFix(WrapInClass($"{{|RH5401:{WriteMember(head)}|}}"), endOfLine);
        }
    }

    /// <summary>
    /// Verifies the other side: a comment in a head on one line does not make the head wrapped, so the property is not reported
    /// </summary>
    /// <param name="head">The head as written</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrappedHeadRows.HeadsWithACommentOnOneLine), typeof(WrappedHeadRows))]
    [Requirement("RH5401-001")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyHeadOnOneLineWithACommentIsNotReported(string head)
    {
        await Verify(WrapInClass(WriteMember(head)), AllowUnsafe);
    }

    /// <summary>
    /// Verifies that the attribute lists of a property, the line breaks behind them, and the trivia in front of its first modifier are not
    /// part of the head
    /// </summary>
    /// <param name="head">The head as written</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DynamicData(nameof(WrappedHeadRows.HeadsBehindOtherLineBreaks), typeof(WrappedHeadRows))]
    [Requirement("RH5401-001")]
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
    [Requirement("RH5401-001")]
    [Requirement("RH5401-004")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyModifierWrittenInAConditionalGroupIsReportedWithoutAFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if DEBUG
                                  public
                              #else
                                  {|RH5401:internal
                              #endif
                                      int R => 1;|}
                              }
                              """;

        await VerifyNoFix(source, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a wrapped head is reported, also in front of an expression that continues on later lines
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5401-001")]
    public async Task VerifySpecificationExampleOfAWrappedHeadIsReported(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;

                              class C
                              {
                                  {|RH5401:int
                                      A => 1;|}

                                  {|RH5401:public
                                      int B => 1;|}

                                  {|RH5401:List<int
                                      > D => null;|}

                                  {|RH5401:(int X,
                                   int Y) E => (1, 2);|}

                                  {|RH5401:int
                                      F => 1
                                           + 2;|}
                              }
                              """;

        await Verify(ConvertEndOfLine(source, endOfLine), AllowUnsafe);
    }

    /// <summary>
    /// Verifies the specification example: the fix joins a wrapped head, also together with a wrapped arrow
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5401-003")]
    [Requirement("RH5401-004")]
    public async Task VerifySpecificationExampleFixJoinsAWrappedHead(string endOfLine)
    {
        const string testCode = """
                                using System.Collections.Generic;

                                class C
                                {
                                    {|RH5401:int
                                        A => 1;|}

                                    {|RH5401:public
                                        int B => 1;|}

                                    {|RH5401:List<int
                                        > D => null;|}

                                    {|RH5401:(int X,
                                     int Y) E => (1, 2);|}

                                    {|RH5401:(int X,
                                     int Y) F
                                        => (1, 2);|}
                                }
                                """;
        const string fixedCode = """
                                 using System.Collections.Generic;

                                 class C
                                 {
                                     int A => 1;

                                     public int B => 1;

                                     List<int> D => null;

                                     (int X, int Y) E => (1, 2);

                                     (int X, int Y) F => (1, 2);
                                 }
                                 """;

        await VerifyEachFix(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that a line break inside a function-pointer type or between the brackets of an array type does not withhold the fix for a
    /// wrapped arrow
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5401-003")]
    [Requirement("RH5401-004")]
    public async Task VerifyFixJoinsAFunctionPointerTypeAndArrayBracketsInFrontOfAWrappedArrow(string endOfLine)
    {
        const string testCode = """
                                unsafe class C
                                {
                                    {|RH5401:int[
                                        ] A
                                        => null;|}

                                    {|RH5401:delegate*
                                        <int, void> B
                                        => null;|}
                                }
                                """;
        const string fixedCode = """
                                 unsafe class C
                                 {
                                     int[] A => null;

                                     delegate*<int, void> B => null;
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
    [Requirement("RH5401-001")]
    [Requirement("RH5401-003")]
    [Requirement("SHARED-JOIN-003")]
    public async Task VerifyFixJoinsTheKeywordsOfARefReturn(string endOfLine)
    {
        const string testCode = """
                                class C
                                {
                                    private static int _value;

                                    {|RH5401:ref
                                        int A => ref _value;|}

                                    {|RH5401:ref
                                        readonly
                                        int B => ref _value;|}
                                }
                                """;
        const string fixedCode = """
                                 class C
                                 {
                                     private static int _value;

                                     ref int A => ref _value;

                                     ref readonly int B => ref _value;
                                 }
                                 """;

        await VerifyEachFix(testCode, fixedCode, endOfLine);
    }

    /// <summary>
    /// Verifies that the fix, which promises one line, is withheld for a query, whose clauses keep the property on several lines, while the
    /// diagnostic stays
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH5401-004")]
    public async Task VerifyFixIsWithheldForAQuery(string endOfLine)
    {
        const string source = """
                              using System.Collections.Generic;
                              using System.Linq;

                              class C
                              {
                                  private int[] _all;

                                  {|RH5401:IEnumerable<int> P
                                      => from x in _all where x > 0 select x;|}

                                  {|RH5401:IEnumerable<int> P2 =>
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
        return $"using System;\nusing System.Collections.Generic;\n\ninterface I<T>\n{{\n    T P => default;\n}}\n\nunsafe class C : I<int>\n{{\n    {member}\n}}";
    }

    /// <summary>
    /// Writes the reported member with a head
    /// </summary>
    /// <param name="head">The head, with <c>N</c> in the place of the name</param>
    /// <returns>The member</returns>
    private static string WriteMember(string head)
    {
        return $"{WrappedHeadRows.WithName(head, "P")} => default;";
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
        var diagnosticCount = source.Split("{|RH5401:").Length - 1;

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
    private static void AllowUnsafe(CSharpAnalyzerVerifierTest<RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedAnalyzer> test)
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
                                        int A => 1;|}
                                    {|#1:public int
                                        B => 2;|}
                                    {|#2:public (int X,
                                            int Y) D => (1, 2);|}
                                }
                                """;
        const string fixedCode = """
                                 internal class C
                                 {
                                     public int A => 1;
                                     public int B => 2;
                                     public (int X, int Y) D => (1, 2);
                                 }
                                 """;

        return new FixAllScenario(testCode,
                                  fixedCode,
                                  Diagnostics(RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}