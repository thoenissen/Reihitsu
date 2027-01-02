using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH7303DoNotPlaceRegionsWithinElementsAnalyzer"/> and <see cref="RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider"/> in a file with top-level
/// statements, and for the first and the last lines of a file
/// </summary>
[TestClass]
public class RH7303DoNotPlaceRegionsWithinElementsTopLevelStatementsTests : BatchCodeFixTestsBase<RH7303DoNotPlaceRegionsWithinElementsAnalyzer, RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Writes the region directives a source names by placeholders, each on a line of its own
    /// </summary>
    /// <param name="source">Source with the placeholders <c>[R]</c>, <c>[E]</c>, <c>[r]</c>, and <c>[e]</c></param>
    /// <param name="endOfLine">Line break of the result</param>
    /// <returns>The source with markup for every reported directive</returns>
    private static string WriteDirectives(string source, string endOfLine)
    {
        return ConvertEndOfLine(source.Replace("[R]", "\n{|RH7303:#region R|}\n")
                                      .Replace("[E]", "\n{|RH7303:#endregion|}\n")
                                      .Replace("[r]", "\n#region R\n")
                                      .Replace("[e]", "\n#endregion\n")
                                      .TrimStart('\n'),
                                endOfLine);
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source of a program and the result of the code fix, and asserts that the fix
    /// applied once returns exactly the expected text, line endings included
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTopLevelCodeFix(string source, string fixedSource)
    {
        await Verify(source, fixedSource, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);

        Assert.AreEqual(fixedSource, await ApplyCodeFixAsync(RemoveMarkup(source)));
    }

    /// <summary>
    /// Verifies that both directives of the region in the given file are reported, and that the fix removes both lines and nothing
    /// else, under LF and CRLF
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyRegionInTopLevelStatementsIsReportedAndRemoved(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyTopLevelCodeFix(WriteDirectives(source, endOfLine),
                                        ConvertEndOfLine(source.Replace("[R]", "\n").Replace("[E]", "\n").Trim('\n'), endOfLine));
        }
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies the specification example: regions around, between, and inside top-level statements are reported, and those
    /// around the usings, around the types, and between the members of a type are not
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-008")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-002")]
    public async Task RegionsAroundAndBetweenTopLevelStatementsAreReported()
    {
        const string testData = """
                                #region License
                                // Text
                                #endregion

                                #region Usings
                                using System;
                                #endregion

                                {|RH7303:#region Setup|}
                                Console.WriteLine(1);
                                {|RH7303:#endregion|}

                                {|RH7303:#region Note|}
                                // Text
                                {|RH7303:#endregion|}

                                Console.WriteLine(2);

                                Func<int> f = () =>
                                    {|RH7303:#region Value|}
                                    1;
                                    {|RH7303:#endregion|}

                                #region Types
                                class D
                                {
                                    #region Fields
                                    int _a;
                                    #endregion

                                    int M() =>
                                        {|RH7303:#region Result|}
                                        1;
                                        {|RH7303:#endregion|}
                                }
                                #endregion
                                """;

        await Verify(testData, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies the specification example: a region around usings and a statement, and one around a statement and a type, are
    /// reported with both directives
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-TYPEREGION-008")]
    [Requirement("RH7303-001")]
    public async Task RegionsThatHoldAStatementAndUsingsOrATypeAreReported()
    {
        const string testData = """
                                {|RH7303:#region Start|}
                                using System;

                                Console.WriteLine(1);
                                {|RH7303:#endregion|}

                                {|RH7303:#region End|}
                                Console.WriteLine(2);

                                class D
                                {
                                }
                                {|RH7303:#endregion|}
                                """;

        await Verify(testData, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies the specification example: regions around the usings, around the types, and between the members of a type of a
    /// file with a top-level statement are not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH7303-002")]
    [Requirement("SHARED-TYPEREGION-008")]
    public async Task RegionsAroundUsingsAndTypesOfAFileWithTopLevelStatementsAreNotReported()
    {
        const string testData = """
                                #region Usings
                                using System;
                                #endregion

                                Console.WriteLine(1);

                                #region Types
                                class D
                                {
                                    #region Fields
                                    int _a;
                                    #endregion
                                }
                                #endregion
                                """;

        await Verify(testData, static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that both directives of a region that holds a top-level statement or stands between two of them are reported, and
    /// that the fix removes both lines and nothing else
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("[R]System.Console.WriteLine(1);[E]", DisplayName = "Around the only statement")]
    [DataRow("[R]System.Console.WriteLine(1);[E]System.Console.WriteLine(2);\nSystem.Console.WriteLine(3);", DisplayName = "Around the first of three statements")]
    [DataRow("System.Console.WriteLine(1);[R]System.Console.WriteLine(2);[E]System.Console.WriteLine(3);", DisplayName = "Around the second of three statements")]
    [DataRow("System.Console.WriteLine(1);\nSystem.Console.WriteLine(2);[R]System.Console.WriteLine(3);[E]", DisplayName = "Around the last of three statements")]
    [DataRow("System.Console.WriteLine(1);[R]System.Console.WriteLine(2);[E]class D\n{\n}", DisplayName = "Around the last statement in front of a type")]
    [DataRow("System.Console.WriteLine(1);[R][E]System.Console.WriteLine(2);", DisplayName = "Between two statements")]
    [DataRow("[R]using System;\nConsole.WriteLine(1);[E]Console.WriteLine(2);", DisplayName = "Around usings and the first statement")]
    [DataRow("[R]using System;\nConsole.WriteLine(1);\nclass D\n{\n}[E]", DisplayName = "Around the whole file")]
    [Requirement("SHARED-TYPEREGION-008")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionAroundOrBetweenTopLevelStatementsIsReportedAndRemoved(string source)
    {
        await VerifyRegionInTopLevelStatementsIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies that both directives of a region that ends inside a top-level statement, starting in front of it or inside it, are
    /// reported, and that the fix removes both lines and nothing else
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("[R]using System;\nConsole[E].WriteLine(1);", DisplayName = "From above the usings into the first statement")]
    [DataRow("using[R] System;\nConsole[E].WriteLine(1);", DisplayName = "From a using directive into the first statement")]
    [DataRow("[assembly:[R] System.CLSCompliant(false)]\nSystem[E].Console.WriteLine(1);", DisplayName = "From an attribute list of the file into the first statement")]
    [DataRow("System.Console.WriteLine(1);[R]System[E].Console.WriteLine(2);", DisplayName = "From directly in front of a statement into it")]
    [DataRow("System.Console.WriteLine([R]1[E]);", DisplayName = "Inside one statement")]
    [Requirement("SHARED-TYPEREGION-008")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionThatEndsInsideATopLevelStatementIsReportedAndRemoved(string source)
    {
        await VerifyRegionInTopLevelStatementsIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies that both directives of a region that starts inside a top-level statement or a member of the file and ends behind it
    /// are reported, and that the fix removes both lines and nothing else
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("System.Console.WriteLine([R]1);\nSystem.Console.WriteLine([E]2);", DisplayName = "From one statement into the next")]
    [DataRow("System.Console.WriteLine([R]1);[E]System.Console.WriteLine(2);", DisplayName = "From a statement to directly behind it in front of the next")]
    [DataRow("System.Console.WriteLine([R]1);[E]", DisplayName = "From the last statement to the end of the file")]
    [DataRow("System.Console.WriteLine([R]1);[E]class D\n{\n}", DisplayName = "From the last statement to directly behind it in front of a type")]
    [DataRow("System.Console.WriteLine([R]1);\nclass D\n{\n}[E]class F\n{\n}", DisplayName = "From the last statement to behind a type")]
    [DataRow("System.Console.WriteLine([R]1);\nclass D\n{\n    int _a;[E]    int _b;\n}", DisplayName = "From the last statement to between the members of a type")]
    [DataRow("System.Console.WriteLine([R]1);\nclass D[E]{\n}", DisplayName = "From the last statement into the header of a type")]
    [DataRow("System.Console.WriteLine([R]1);\nclass D\n{\n    int F() =>[E] 1;\n}", DisplayName = "From the last statement into an expression body")]
    [DataRow("System.Console.WriteLine([R]1);\nclass D\n{\n    void M()\n    {[E]    }\n}", DisplayName = "From the last statement into a block body")]
    [DataRow("System.Console.WriteLine(1);\nclass D\n{\n    int F() =>[R] 1;[E]    int _a;\n}", DisplayName = "Inside a member behind the statements")]
    [Requirement("SHARED-TYPEREGION-008")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-004")]
    public async Task RegionThatStartsInsideATopLevelStatementOrAMemberAndEndsBehindItIsReportedAndRemoved(string source)
    {
        await VerifyRegionInTopLevelStatementsIsReportedAndRemoved(source);
    }

    /// <summary>
    /// Verifies that a region that lies wholly in front of the first or wholly behind the last top-level statement is not reported
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("[r]using System;[e]Console.WriteLine(1);", DisplayName = "Around usings, ending directly in front of the first statement")]
    [DataRow("System.Console.WriteLine(1);[r]class D\n{\n}[e]", DisplayName = "Directly behind the last statement")]
    [DataRow("System.Console.WriteLine(1);[r]class D\n{\n}\nclass F\n{\n}[e]class G\n{\n}", DisplayName = "Around two types")]
    [DataRow("[r]// License\n[e]System.Console.WriteLine(1);", DisplayName = "In front of a file without usings")]
    [Requirement("SHARED-TYPEREGION-008")]
    [Requirement("RH7303-002")]
    public async Task RegionInFrontOfOrBehindTheTopLevelStatementsIsNotReported(string source)
    {
        await Verify(WriteDirectives(source, "\n"), static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
        await Verify(WriteDirectives(source, "\r\n"), static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that a region in front of or behind the top-level statements with only one directive inside an element is reported
    /// at that directive only, without a fix
    /// </summary>
    /// <param name="source">Source in which <c>[R]</c> and <c>[E]</c> stand for a reported <c>#region</c> and <c>#endregion</c> line, and <c>[r]</c> and <c>[e]</c> for one that is not reported</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("System.Console.WriteLine(1);\nclass D\n{\n    int F() =>[R] 1;\n    int _a;[e]    int _b;\n}", DisplayName = "From a member to behind the next member")]
    [DataRow("[r]using[E] System;\nConsole.WriteLine(1);", DisplayName = "From above a using directive into it")]
    [DataRow("System.Console.WriteLine(1);[r]class D[E]{\n}", DisplayName = "From above a type into its header")]
    [Requirement("SHARED-TYPEREGION-008")]
    [Requirement("SHARED-TYPEREGION-005")]
    [Requirement("RH7303-005")]
    public async Task RegionThatHoldsNoStatementIsJudgedAsInAnyOtherFile(string source)
    {
        await VerifyNoCodeFixIsOffered(WriteDirectives(source, "\n"), static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    /// <summary>
    /// Verifies that a region directive without a partner is reported when the token below it belongs to a top-level statement, the
    /// first token included, and that no fix is offered
    /// </summary>
    /// <param name="source">Source with markup for the reported directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("{|RH7303:#region Setup|}\nSystem.Console.WriteLine(1);", DisplayName = "#region in front of the first statement")]
    [DataRow("System.Console.WriteLine(1);\n{|RH7303:#region Setup|}\nSystem.Console.WriteLine(2);", DisplayName = "#region in front of a later statement")]
    [DataRow("System.Console.WriteLine(\n{|RH7303:#endregion|}\n1);", DisplayName = "#endregion inside a statement")]
    [Requirement("SHARED-TYPEREGION-008")]
    [Requirement("RH7303-001")]
    [Requirement("RH7303-005")]
    public async Task DirectiveWithoutAPartnerInFrontOfATokenOfAStatementIsReportedWithoutAFix(string source)
    {
        await VerifyNoCodeFixIsOffered(source,
                                       static test =>
                                              {
                                                  test.TestState.OutputKind = OutputKind.ConsoleApplication;
                                                  test.CompilerDiagnostics = CompilerDiagnostics.None;
                                              });
    }

    /// <summary>
    /// Verifies that a region directive without a partner is not reported when the token below it belongs to no top-level statement
    /// and no other element holds it
    /// </summary>
    /// <param name="source">Source without a reported directive</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#region Usings\nusing System;\n\nConsole.WriteLine(1);", DisplayName = "#region above the usings")]
    [DataRow("System.Console.WriteLine(1);\n#region Types\nclass D\n{\n}", DisplayName = "#region behind the last statement")]
    [DataRow("System.Console.WriteLine(1);\n#endregion", DisplayName = "#endregion at the end of the file")]
    [Requirement("SHARED-TYPEREGION-008")]
    [Requirement("RH7303-002")]
    public async Task DirectiveWithoutAPartnerInFrontOfAnotherTokenIsNotReported(string source)
    {
        await Verify(source,
                     static test =>
                            {
                                test.TestState.OutputKind = OutputKind.ConsoleApplication;
                                test.CompilerDiagnostics = CompilerDiagnostics.None;
                            });
    }

    /// <summary>
    /// Verifies the specification example: the region around the only top-level statement, in front of a type, is removed with the
    /// blank lines the removal leaves doubled
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-TYPEREGION-008")]
    public async Task CodeFixRemovesTheRegionAroundALastStatementInFrontOfAType(string endOfLine)
    {
        const string testData = """
                                using System;

                                {|RH7303:#region Setup|}

                                Console.WriteLine(1);

                                {|RH7303:#endregion|}

                                class D
                                {
                                }
                                """;

        const string fixedData = """
                                 using System;

                                 Console.WriteLine(1);

                                 class D
                                 {
                                 }
                                 """;

        await VerifyTopLevelCodeFix(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a region that ends on the last line of the file leaves no line break behind the last
    /// statement, whether or not a line break follows the <c>#endregion</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixLeavesNoLineBreakAtTheEndOfTheFile(string endOfLine)
    {
        const string testData = """
                                using System;

                                Console.WriteLine(1);

                                {|RH7303:#region Setup|}

                                Console.WriteLine(2);

                                {|RH7303:#endregion|}
                                """;

        const string fixedData = """
                                 using System;

                                 Console.WriteLine(1);

                                 Console.WriteLine(2);
                                 """;

        await VerifyTopLevelCodeFix(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));
        await VerifyTopLevelCodeFix(ConvertEndOfLine(testData, endOfLine) + endOfLine, ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies the specification example: a region that starts on the first line of the file leaves no blank line at the start
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixLeavesNoBlankLineAtTheStartOfTheFile(string endOfLine)
    {
        const string testData = """
                                {|RH7303:#region Setup|}

                                System.Console.WriteLine(1);

                                {|RH7303:#endregion|}

                                System.Console.WriteLine(2);
                                """;

        const string fixedData = """
                                 System.Console.WriteLine(1);

                                 System.Console.WriteLine(2);
                                 """;

        await VerifyTopLevelCodeFix(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment directly above an <c>#endregion</c> on the last line of the file keeps the fix, and that the file
    /// then ends with the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-006")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixIsOfferedForACommentAboveAnEndRegionOnTheLastLineOfTheFile(string endOfLine)
    {
        const string testData = """
                                System.Console.WriteLine(1);
                                {|RH7303:#region Setup|}
                                System.Console.WriteLine(2);
                                // The end of the setup
                                {|RH7303:#endregion|}
                                """;

        const string fixedData = """
                                 System.Console.WriteLine(1);
                                 System.Console.WriteLine(2);
                                 // The end of the setup
                                 """;

        await VerifyTopLevelCodeFix(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine));
    }

    /// <summary>
    /// Verifies that a comment above the <c>#endregion</c> lines of two nested regions keeps both fixes when the file ends behind
    /// them, and that the file then ends with the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-006")]
    public async Task CodeFixIsOfferedForACommentAboveTheEndRegionsOfNestedRegionsAtTheEndOfTheFile(string endOfLine)
    {
        const string testData = """
                                {|RH7303:#region Outer|}
                                System.Console.WriteLine(1);
                                {|RH7303:#region Inner|}
                                System.Console.WriteLine(2);
                                // The end of the setup
                                {|RH7303:#endregion|}
                                {|RH7303:#endregion|}
                                """;

        const string fixedData = """
                                 System.Console.WriteLine(1);
                                 System.Console.WriteLine(2);
                                 // The end of the setup
                                 """;

        await Verify(ConvertEndOfLine(testData, endOfLine),
                     ConvertEndOfLine(fixedData, endOfLine),
                     static test =>
                            {
                                test.TestState.OutputKind = OutputKind.ConsoleApplication;
                                test.NumberOfFixAllIterations = 1;
                            });
    }

    /// <summary>
    /// Verifies that the file ends with a directive, without its line break, where the removal of the <c>#endregion</c> leaves that
    /// directive as the last line
    /// </summary>
    /// <param name="end">Text behind the <c>#endregion</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("", DisplayName = "Without a line break behind the region")]
    [DataRow("\n", DisplayName = "With a line break behind the region")]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixLeavesNoLineBreakBehindADirectiveThatEndsTheFile(string end)
    {
        const string testData = """
                                System.Console.WriteLine(1);
                                {|RH7303:#region Setup|}
                                System.Console.WriteLine(2);
                                #pragma warning restore CS0168

                                {|RH7303:#endregion|}
                                """;

        const string fixedData = """
                                 System.Console.WriteLine(1);
                                 System.Console.WriteLine(2);
                                 #pragma warning restore CS0168
                                 """;

        await VerifyTopLevelCodeFix(ConvertEndOfLine($"{testData}{end}", "\n"), ConvertEndOfLine(fixedData, "\n"));
        await VerifyTopLevelCodeFix(ConvertEndOfLine($"{testData}{end}", "\r\n"), ConvertEndOfLine(fixedData, "\r\n"));
    }

    /// <summary>
    /// Verifies that the fix of a region inside a type leaves the blank line at the start and the line break at the end of the file
    /// as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH7303-004")]
    [Requirement("SHARED-FIX-007")]
    public async Task CodeFixKeepsTheLineBreaksAtTheEdgesOfTheFileThatTheRemovalDoesNotLeave(string endOfLine)
    {
        const string testData = """
                                class C
                                {
                                    void M()
                                    {
                                        {|RH7303:#region Work|}
                                        M();
                                        {|RH7303:#endregion|}
                                    }
                                }
                                """;

        const string fixedData = """
                                 class C
                                 {
                                     void M()
                                     {
                                         M();
                                     }
                                 }
                                 """;

        await VerifyCodeFixWithEndOfLine($"\n{testData}\n", $"\n{fixedData}\n", endOfLine);
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                {|#0:#region Start|}
                                using System;

                                Console.WriteLine(1);
                                {|#1:#endregion|}

                                Console.WriteLine(2);

                                Func<int> f = () =>
                                    {|#2:#region Value|}
                                    1;
                                    {|#3:#endregion|}

                                class D
                                {
                                    int F() =>
                                        {|#4:#region Result|}
                                        1;
                                        {|#5:#endregion|}
                                }
                                """;

        const string fixedData = """
                                 using System;

                                 Console.WriteLine(1);

                                 Console.WriteLine(2);

                                 Func<int> f = () =>
                                     1;

                                 class D
                                 {
                                     int F() =>
                                         1;
                                 }
                                 """;

        // One region starts on the first line of the file, one ends directly behind the last statement, and one lies in a type
        return new FixAllScenario(testData,
                                  fixedData,
                                  Diagnostics(RH7303DoNotPlaceRegionsWithinElementsAnalyzer.DiagnosticId, MessageFormat, 6),
                                  static test => test.TestState.OutputKind = OutputKind.ConsoleApplication);
    }

    #endregion // BatchCodeFixTestsBase
}