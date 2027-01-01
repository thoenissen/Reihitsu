using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Tests that the rules that give a statement, its blocks, its <c>else</c>, and the labels and first statements of a
/// <c>switch</c> lines of their own lead to one layout, in whatever order their Fix All runs. A fix that puts a
/// line break into code another rule reports for standing on one line would end that report and leave a layout no rule
/// corrects
/// </summary>
[TestClass]
public class EmbeddedStatementRuleOrderTests
{
    #region Constants

    /// <summary>
    /// The largest number of rounds; a round applies the Fix All of each rule once
    /// </summary>
    private const int MaximumRounds = 10;

    /// <summary>
    /// The number of orders of which one also runs under CRLF; the line endings of each fix are covered by the tests of its rule
    /// </summary>
    private const int OrdersPerCarriageReturnLineFeedRun = 5;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The analyzer and the code fix of each rule
    /// </summary>
    private static readonly Dictionary<string, (DiagnosticAnalyzer Analyzer, CodeFixProvider CodeFix)> _rules = new()
                                                                                                                {
                                                                                                                    ["RH5011"] = (new RH5011BreakStatementsShouldBeFollowedByABlankLineAnalyzer(), new RH5011BreakStatementsShouldBeFollowedByABlankLineCodeFixProvider()),
                                                                                                                    ["RH5120"] = (new RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer(), new RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider()),
                                                                                                                    ["RH5121"] = (new RH5121ElseMustStartOnItsOwnLineAnalyzer(), new RH5121ElseMustStartOnItsOwnLineCodeFixProvider()),
                                                                                                                    ["RH5122"] = (new RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer(), new RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixProvider()),
                                                                                                                    ["RH5123"] = (new RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer(), new RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider()),
                                                                                                                    ["RH5204"] = (new RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer(), new RH5204IndentationMustUseFourSpacesPerScopeLevelCodeFixProvider()),
                                                                                                                    ["RH5302"] = (new RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzer(), new RH5302LogicalExpressionsShouldBeFormattedCorrectlyCodeFixProvider()),
                                                                                                                    ["RH5403"] = (new RH5403StatementMustNotBeOnSingleLineAnalyzer(), new RH5403StatementMustNotBeOnSingleLineCodeFixProvider()),
                                                                                                                    ["RH5405"] = (new RH5405BracesMustNotBeOmittedAnalyzer(), new RH5405BracesMustNotBeOmittedCodeFixProvider()),
                                                                                                                    ["RH5406"] = (new RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzer(), new RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsCodeFixProvider()),
                                                                                                                    ["RH5417"] = (new RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer(), new RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider())
                                                                                                                };

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a loop with an <c>else if</c> chain on its line ends in the same layout in every order of the rules
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-004")]
    [Requirement("RH5121-004")]
    [Requirement("RH5403-003")]
    public async Task ChainBehindALoopHeaderOnOneLineGetsOneLayoutInEveryOrder()
    {
        const string source = """
                              class C
                              {
                                  void M(bool b, bool x, bool y)
                                  {
                                      while (b) if (x) { } else if (y) { M(b, y, x); }
                                  }
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    void M(bool b, bool x, bool y)
                                    {
                                        while (b)
                                            if (x)
                                            {
                                            }
                                            else if (y)
                                            {
                                                M(b, y, x);
                                            }
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5120", "RH5121", "RH5204", "RH5403");
    }

    /// <summary>
    /// Verifies that the same loop ends in the same layout when the block of the <c>else if</c> has its braces on their own
    /// lines already
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-005")]
    [Requirement("RH5121-004")]
    [Requirement("RH5403-003")]
    public async Task LoopWithTheBracesOfItsElseIfOnTheirOwnLinesGetsTheSameLayout()
    {
        const string source = """
                              class C
                              {
                                  void M(bool b, bool x, bool y)
                                  {
                                      while (b) if (x) { } else if (y)
                                      {
                                          M(b, y, x);
                                      }
                                  }
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    void M(bool b, bool x, bool y)
                                    {
                                        while (b)
                                            if (x)
                                            {
                                            }
                                            else if (y)
                                            {
                                                M(b, y, x);
                                            }
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5120", "RH5121", "RH5204", "RH5403");
    }

    /// <summary>
    /// Verifies that an <c>if</c> with its block on the line of a loop ends in the same layout in every order, also when the
    /// fixes of RH5403 and RH5204 run first and leave lines that cannot move with the <c>if</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-004")]
    [Requirement("RH5120-005")]
    [Requirement("RH5403-003")]
    public async Task IfWithABlockBehindALoopHeaderGetsOneLayoutInEveryOrder()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b, int c, int[] xs)
                                  {
                                      while (a) if (c > 0) { c--; }
                                  }
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (a)
                                            if (c > 0)
                                            {
                                                c--;
                                            }
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5120", "RH5121", "RH5204", "RH5403");
    }

    /// <summary>
    /// Verifies that an <c>if</c> with its block behind a <c>do</c> ends in the same layout in every order, also when the fixes
    /// of RH5403 and RH5204 run first and leave the braces under the <c>if</c> or one level right of the <c>do</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-004")]
    [Requirement("RH5120-009")]
    [Requirement("RH5403-003")]
    public async Task IfWithABlockBehindADoGetsOneLayoutInEveryOrder()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b, int c)
                                  {
                                      do if (b) { c--; } while (a);
                                  }
                              }
                              """;
        const string expected = """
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
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5120", "RH5121", "RH5204", "RH5403");
    }

    /// <summary>
    /// Verifies that two <c>using</c> headers above a common block end in the same layout in every order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-005")]
    public async Task TwoHeadersAboveOneBlockGetOneLayoutInEveryOrder()
    {
        const string source = """
                              using System.IO;

                              class C
                              {
                                  void M(bool a, bool b, int c, int[] xs)
                                  {
                                      using (var s = new MemoryStream()) using (var t = new MemoryStream())
                                      {
                                          c--;
                                      }
                                  }
                              }
                              """;
        const string expected = """
                                using System.IO;

                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        using (var s = new MemoryStream())
                                            using (var t = new MemoryStream())
                                            {
                                                c--;
                                            }
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5120", "RH5121", "RH5204", "RH5403");
    }

    /// <summary>
    /// Verifies that the body of a loop that is the body of an <c>if</c> or an <c>else</c> on one line moves once RH5405 has
    /// given the loop its braces, in every order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-008")]
    public async Task LoopInsideAnUnbracedBodyOnOneLineWaitsForItsBraces()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b, int c, int[] xs)
                                  {
                                      if (a) while (b) c--;
                                      if (b)
                                      {
                                          c++;
                                      }
                                      else while (a) c--;
                                  }
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        if (a)
                                        {
                                            while (b)
                                                c--;
                                        }
                                        if (b)
                                        {
                                            c++;
                                        }
                                        else
                                        {
                                            while (a)
                                                c--;
                                        }
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5120", "RH5405", "RH5406");
    }

    /// <summary>
    /// Verifies that the body of a loop in a block on one line moves once RH5403 or RH5417 has laid out the block, in every
    /// order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5120-008")]
    public async Task LoopInsideABlockOnOneLineWaitsForTheLinesOfTheBlock()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b, int c)
                                  {
                                      while (a) { while (b) c--; }
                                  }

                                  void N(bool a, int c) { while (a) c--; }
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        while (a)
                                        {
                                            while (b)
                                                c--;
                                        }
                                    }

                                    void N(bool a, int c)
                                    {
                                        while (a)
                                            c--;
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5120", "RH5403", "RH5417");
    }

    /// <summary>
    /// Verifies that an <c>else</c> in a block, a method body, or an unbraced body on one line moves once RH5405 or RH5417 has
    /// laid out the code around it, in every order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5121-007")]
    public async Task ElseInsideCodeOnOneLineWaitsForTheLinesAroundIt()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b, int c)
                                  {
                                      if (a) if (b) { c++; } else { c--; }
                                  }

                                  void N(bool a, int c) { if (a) { c++; } else { c--; } }
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        if (a)
                                        {
                                            if (b) { c++; }
                                            else { c--; }
                                        }
                                    }

                                    void N(bool a, int c)
                                    {
                                        if (a) { c++; }
                                        else { c--; }
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5121", "RH5405", "RH5417");
    }

    /// <summary>
    /// Verifies that an <c>else</c> in a block on one line moves once RH5403 has laid out the block, in every order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5121-007")]
    public async Task ElseInsideABlockOnOneLineWaitsForTheLinesOfTheBlock()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b, int c, int[] xs)
                                  {
                                      while (a) { if (b) { c++; } else { c--; } }
                                  }
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int c, int[] xs)
                                    {
                                        while (a)
                                        {
                                            if (b)
                                            {
                                                c++;
                                            }
                                            else
                                            {
                                                c--;
                                            }
                                        }
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5121", "RH5403");
    }

    /// <summary>
    /// Verifies that RH5302 aligns the later line of a condition behind an <c>else</c> that the RH5121 fix moves, in every
    /// order
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5121-003")]
    public async Task WrappedConditionBehindAnElseIsAlignedByItsOwnRule()
    {
        const string source = """
                              class C
                              {
                                  void M(bool a, bool b, int c)
                                  {
                                      if (a)
                                      {
                                          c++;
                                      } else if (b
                                                 && c > 0)
                                      {
                                          c--;
                                      }
                                  }
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    void M(bool a, bool b, int c)
                                    {
                                        if (a)
                                        {
                                            c++;
                                        }
                                        else if (b
                                                 && c > 0)
                                        {
                                            c--;
                                        }
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5121", "RH5302");
    }

    /// <summary>
    /// Verifies that a switch label behind a <c>break</c> and behind a body without braces ends in the same column,
    /// whichever of the fixes that move it runs first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5122-004")]
    [Requirement("RH5011-010")]
    [Requirement("SHARED-BRACE-002")]
    public async Task LabelBehindCodeThatOtherFixesMoveGetsOneLayoutInEveryOrder()
    {
        const string source = """
                              class C
                              {
                                  int M(int x, int y, bool b)
                                  {
                                      switch (x)
                                      {
                                          case 1:
                                              y++;
                                              break; case 2:
                                              if (b) return 1; else return 2; case 3:
                                              return 3;
                                      }

                                      return 0;
                                  }
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                y++;
                                                break;

                                            case 2:
                                                if (b)
                                                {
                                                    return 1;
                                                } else
                                                {
                                                    return 2;
                                                }
                                            case 3:
                                                return 3;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5011", "RH5122", "RH5405");
    }

    /// <summary>
    /// Verifies that the labels and the first statements of a <c>switch</c> on one line end in the same layout in every
    /// order: the fix for a statement waits for the line of its label, and both wait for the block around them
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5122-004")]
    [Requirement("RH5122-007")]
    [Requirement("RH5123-004")]
    [Requirement("RH5123-006")]
    public async Task SwitchOnOneLineGetsOneLayoutInEveryOrder()
    {
        const string source = """
                              class C
                              {
                                  int M(int x, int y, bool b)
                                  {
                                      while (b) { switch (x) { case 1: case 2: break; case 3: return 3; } }

                                      return 0;
                                  }
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        while (b)
                                        {
                                            switch (x) {
                                                case 1:
                                                case 2:
                                                    break;
                                                case 3:
                                                    return 3; }
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5122", "RH5123", "RH5403");
    }

    /// <summary>
    /// Verifies that the fix for a label of a <c>switch</c> behind other code releases the fix that wraps the body in front of
    /// that label, and that both end in one layout, whichever runs first
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5122-004")]
    [Requirement("SHARED-BRACE-003")]
    public async Task LabelThatWithholdsTheBracesOfTheBodyInFrontOfItGetsOneLayoutInEveryOrder()
    {
        const string source = """
                              class C
                              {
                                  int M(int x, int y, bool b)
                                  {
                                      switch (x)
                                      {
                                          case 1:
                                              if (b) return 1;
                                              else return 2; case 2: switch (y) { case 5:
                                              if (b) return 5;
                                              else return 6; case 6:
                                              return 7; }
                                              return 0;
                                      }

                                      return 0;
                                  }
                              }
                              """;
        const string expected = """
                                class C
                                {
                                    int M(int x, int y, bool b)
                                    {
                                        switch (x)
                                        {
                                            case 1:
                                                if (b)
                                                {
                                                    return 1;
                                                }
                                                else
                                                {
                                                    return 2;
                                                }
                                            case 2: switch (y) {
                                                case 5:
                                                if (b)
                                                {
                                                    return 5;
                                                }
                                                else
                                                {
                                                    return 6;
                                                }
                                                case 6:
                                                return 7; }
                                                return 0;
                                        }

                                        return 0;
                                    }
                                }
                                """;

        await VerifyEveryOrderAsync(source, expected, "RH5122", "RH5405");
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Gets every order of the given rules
    /// </summary>
    /// <param name="ruleIds">Diagnostic IDs of the rules</param>
    /// <returns>The orders</returns>
    private static IEnumerable<IReadOnlyList<string>> GetOrders(IReadOnlyList<string> ruleIds)
    {
        if (ruleIds.Count == 0)
        {
            return [[]];
        }

        return ruleIds.SelectMany(first => GetOrders(ruleIds.Where(ruleId => ruleId != first).ToList()).Select(rest => (IReadOnlyList<string>)[
                                                                                                                                                  first,
                                                                                                                                                  .. rest
                                                                                                                                              ]));
    }

    /// <summary>
    /// Applies the Fix All of the rules in every order, round after round until a round changes nothing, under LF, and in
    /// every <see cref="OrdersPerCarriageReturnLineFeedRun"/>th order under CRLF, and asserts the text each order ends in and that
    /// none of the rules reports anything on it
    /// </summary>
    /// <param name="sourceWithLf">Source with LF line endings</param>
    /// <param name="expectedWithLf">Expected text with LF line endings</param>
    /// <param name="ruleIds">Diagnostic IDs of the rules</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private async Task VerifyEveryOrderAsync(string sourceWithLf, string expectedWithLf, params string[] ruleIds)
    {
        foreach (var endOfLine in LinearCostVerifier.LineEndings)
        {
            var source = sourceWithLf.Replace("\r\n", "\n").Replace("\n", endOfLine);
            var expected = expectedWithLf.Replace("\r\n", "\n").Replace("\n", endOfLine);

            var ordersPerRun = endOfLine == "\n" ? 1 : OrdersPerCarriageReturnLineFeedRun;

            foreach (var order in GetOrders(ruleIds).Where((_, index) => index % ordersPerRun == 0))
            {
                var description = $"{string.Join(", ", order)} under {LinearCostVerifier.GetLineEndingName(endOfLine)}";
                var result = await ApplyRoundsAsync(source, order, description);

                Assert.AreEqual(expected, result, $"Unexpected layout for the order {description}.");
            }
        }
    }

    /// <summary>
    /// Applies the Fix All of the rules in the given order, round after round until a round changes nothing, and asserts that
    /// none of the rules reports anything on the result
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="order">Diagnostic IDs of the rules in the order in which they run</param>
    /// <param name="description">Description of the order for the failure messages</param>
    /// <returns>The resulting text</returns>
    private async Task<string> ApplyRoundsAsync(string source, IReadOnlyList<string> order, string description)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var project = workspace.AddProject(ProjectInfo.Create(ProjectId.CreateNewId(),
                                                                  VersionStamp.Create(),
                                                                  "Test",
                                                                  "Test",
                                                                  LanguageNames.CSharp,
                                                                  compilationOptions: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary),
                                                                  metadataReferences: HostMetadataReferences.Create()));
            var document = project.AddDocument("Test.cs", SourceText.From(source));
            var text = source;

            for (var round = 1; round <= MaximumRounds; round++)
            {
                var previousText = text;

                foreach (var ruleId in order)
                {
                    document = await ApplyFixAllAsync(document, _rules[ruleId].Analyzer, _rules[ruleId].CodeFix);
                }

                text = (await document.GetTextAsync(TestContext.CancellationToken)).ToString();

                if (text == previousText)
                {
                    break;
                }

                Assert.AreNotEqual(MaximumRounds,
                                   round,
                                   $"The fixes must come to an end for the order {description}. Last text:{Environment.NewLine}{text}");
            }

            foreach (var ruleId in order)
            {
                Assert.IsEmpty(await GetDiagnosticsAsync(document, _rules[ruleId].Analyzer),
                               $"{ruleId} must report nothing at the end of the order {description}. Last text:{Environment.NewLine}{text}");
            }

            return text;
        }
    }

    /// <summary>
    /// Applies the Fix All of a rule to the document, when the rule offers a fix for any of its diagnostics
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="analyzer">Analyzer of the rule</param>
    /// <param name="codeFixProvider">Code fix of the rule</param>
    /// <returns>The changed document, or the given one when no fix is offered</returns>
    private async Task<Document> ApplyFixAllAsync(Document document, DiagnosticAnalyzer analyzer, CodeFixProvider codeFixProvider)
    {
        var diagnostics = await GetDiagnosticsAsync(document, analyzer);
        var actions = new List<CodeAction>();

        foreach (var diagnostic in diagnostics)
        {
            await codeFixProvider.RegisterCodeFixesAsync(new CodeFixContext(document,
                                                                            diagnostic,
                                                                            (action, _) => actions.Add(action),
                                                                            TestContext.CancellationToken));
        }

        if (actions.Count == 0)
        {
            return document;
        }

        var fixAllContext = new FixAllContext(document,
                                              codeFixProvider,
                                              FixAllScope.Document,
                                              actions[0].EquivalenceKey,
                                              codeFixProvider.FixableDiagnosticIds,
                                              new FixedDiagnosticProvider(document, diagnostics),
                                              TestContext.CancellationToken);
        var fixAll = await codeFixProvider.GetFixAllProvider().GetFixAsync(fixAllContext);

        Assert.IsNotNull(fixAll, "The Fix All must be offered where a single fix is.");

        var operations = await fixAll.GetOperationsAsync(TestContext.CancellationToken);

        return operations.OfType<ApplyChangesOperation>()
                         .Single()
                         .ChangedSolution
                         .GetDocument(document.Id);
    }

    /// <summary>
    /// Gets the diagnostics of an analyzer on the document
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="analyzer">Analyzer</param>
    /// <returns>The diagnostics</returns>
    private async Task<ImmutableArray<Diagnostic>> GetDiagnosticsAsync(Document document, DiagnosticAnalyzer analyzer)
    {
        var compilation = await document.Project.GetCompilationAsync(TestContext.CancellationToken);

        Assert.IsNotNull(compilation, "The document must have a compilation.");

        var compilationWithAnalyzers = new CompilationWithAnalyzers(compilation,
                                                                    [analyzer],
                                                                    new CompilationWithAnalyzersOptions(null, null, false, false));

        return await compilationWithAnalyzers.GetAnalyzerDiagnosticsAsync(TestContext.CancellationToken);
    }

    #endregion // Methods
}