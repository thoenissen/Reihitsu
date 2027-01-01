using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

using FormatterPass = Reihitsu.Formatter.Test.Helpers.FormatterPass;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH6009OpeningBracesMustBeSpacedCorrectlyFormatterTests : FormatterTestsBase<RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter fixes the targeted violation and clears the analyzer diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    int Property{|#0:{|} get; set; }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     int Property { get; set; }
                                 }
                                 """;

        await VerifyFormatter(testData,
                              fixedData,
                              Diagnostics(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the opening brace of an array initializer in an interpolation hole is reported, and that the
    /// formatter writes a space in front of it and clears the diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-001")]
    public async Task VerifyFormatterFixesArrayInitializerBraceInAHole()
    {
        const string testData = """
                                class C
                                {
                                    string s = $"{new int[]{|#0:{|} 1 }.Length}";
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string s = $"{new int[] { 1 }.Length}";
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData, Diagnostics(RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter writes a space between a comment behind an opening bracket and the opening brace of a property
    /// pattern glued to it, and that neither the missing space nor the output is reported
    /// </summary>
    /// <param name="before">The text in front of the comment</param>
    /// <param name="after">The text behind the property pattern</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-SPACE-045")]
    [Requirement("RH6009-001")]
    [Requirement("SHARED-SPACING-001")]
    [DataRow("(", ")", DisplayName = "Behind the parenthesis of a pattern")]
    [DataRow("[", ", ..]", DisplayName = "Behind the bracket of a list pattern")]
    public async Task VerifyFormatterSeparatesThePropertyPatternBraceFromACommentBehindABracket(string before, string after)
    {
        var testData = $$"""
                         class C
                         {
                             bool M(object[] o)
                             {
                                 return o is {{before}}/* c */{ }{{after}};
                             }
                         }
                         """;
        var fixedData = $$"""
                          class C
                          {
                              bool M(object[] o)
                              {
                                  return o is {{before}}/* c */ { }{{after}};
                              }
                          }
                          """;

        await VerifyFormatter(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter writes the space behind the brace of an accessor list, an initializer, and a property pattern,
    /// and one space into the gap two braces share, so that its output raises no diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6009-005")]
    [Requirement("FMT-SPACE-022")]
    [Requirement("FMT-SPACE-037")]
    public async Task VerifyFormatterFixesBracesGluedToTheTokenBehindThem()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    public int X {|RH6009:{|}get; set; }

                                    void M(object o)
                                    {
                                        var a = new int[] {|RH6009:{|}1, 2 };
                                        var b = new byte[]{|RH6009:{|}1, 2 };
                                        var c = new int[,] {|RH6009:{|}{|RH6009:{|}1, 2 }, { 3, 4 } };
                                        var d = o is C {|RH6009:{|}X: 1 };
                                        var s = $"{a}";
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     public int X { get; set; }

                                     void M(object o)
                                     {
                                         var a = new int[] { 1, 2 };
                                         var b = new byte[] { 1, 2 };
                                         var c = new int[,] { { 1, 2 }, { 3, 4 } };
                                         var d = o is C { X: 1 };
                                         var s = $"{a}";
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter writes the space behind every brace that stays on its line in an interpolation with C# 10,
    /// also behind a brace it inserts, so that its output raises no diagnostic and a second pass keeps it
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n", DisplayName = "LF")]
    [DataRow("\r\n", DisplayName = "CRLF")]
    [Requirement("RH6009-005")]
    [Requirement("FMT-SPACE-037")]
    [Requirement("SHARED-DIAG-010")]
    public async Task VerifyFormatterOutputInAOneLineInterpolationIsNotReportedInCSharp10(string endOfLine)
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    static int N(Action f)
                                    {
                                        return 1;
                                    }

                                    void M(int i)
                                    {
                                        var a = $"{N(() => { if (i > 0) i++; })}";
                                        var b = $"{new {|RH6009:{|}X = 1 }.X}";
                                        var c = $"{i switch {|RH6009:{|}1 => 2, _ => 3 }}";
                                        var d = $"{N(delegate {|RH6009:{|}i++; })}";
                                        var e = $"{N(() => { ; })}";
                                        var f = $"{i}";
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     static int N(Action f)
                                     {
                                         return 1;
                                     }

                                     void M(int i)
                                     {
                                         var a = $"{N(() => { if (i > 0) { i++; } })}";
                                         var b = $"{new { X = 1 }.X}";
                                         var c = $"{i switch { 1 => 2, _ => 3 }}";
                                         var d = $"{N(delegate { i++; })}";
                                         var e = $"{N(() => {; })}";
                                         var f = $"{i}";
                                     }
                                 }
                                 """;

        await Verify(testData.ReplaceLineEndings(endOfLine), UseCSharp10);

        var formatted = FormatterPass.Format(testData.ReplaceLineEndings(endOfLine).Replace("{|RH6009:{|}", "{"),
                                             endOfLine,
                                             new CSharpParseOptions(LanguageVersion.CSharp10));

        Assert.AreEqual(fixedData.ReplaceLineEndings(endOfLine), formatted);
        Assert.AreEqual(formatted, FormatterPass.Format(formatted, endOfLine, new CSharpParseOptions(LanguageVersion.CSharp10)));

        await Verify(formatted, UseCSharp10);

        static void UseCSharp10(CSharpAnalyzerVerifierTest<RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer> test)
        {
            test.SolutionTransforms.Add(CreateLanguageVersionTransform(LanguageVersion.CSharp10));
        }
    }

    #endregion // Tests
}