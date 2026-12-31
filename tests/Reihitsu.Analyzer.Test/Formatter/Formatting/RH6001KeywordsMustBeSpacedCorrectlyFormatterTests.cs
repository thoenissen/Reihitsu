using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Spacing;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Formatter;

using PhaseStabilityCheck = Reihitsu.Formatter.Test.Helpers.PhaseStabilityCheck;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH6001KeywordsMustBeSpacedCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH6001KeywordsMustBeSpacedCorrectlyFormatterTests : FormatterTestsBase<RH6001KeywordsMustBeSpacedCorrectlyAnalyzer>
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
                                    void Method()
                                    {
                                        {|#0:if|}(true)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     void Method()
                                     {
                                         if (true)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData,
                              fixedData,
                              Diagnostics(RH6001KeywordsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter's output for an <c>if</c> keyword directly followed by a documentation comment gets
    /// one space between them, and that neither the source nor the output raises a diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    [Requirement("FMT-SPACE-046")]
    public async Task VerifyFormatterOutputWithStrayDocumentationCommentBehindKeywordIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c, int[] items)
                                    {
                                        if/// x
                                            (c)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class C
                                 {
                                     internal void M(bool c, int[] items)
                                     {
                                         if /// x
                                             (c)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter's output for an <c>if</c> keyword followed by a block comment and a documentation comment
    /// gets one space behind the keyword and none between the comments, and that neither the source nor the output raises a
    /// diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-002")]
    [Requirement("FMT-SPACE-046")]
    public async Task VerifyFormatterOutputWithBlockCommentAndStrayDocumentationCommentBehindKeywordIsNotReported()
    {
        const string testData = """
                                internal class C
                                {
                                    internal void M(bool c)
                                    {
                                        if/* c *//// x
                                            (c)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class C
                                 {
                                     internal void M(bool c)
                                     {
                                         if /* c *//// x
                                             (c)
                                         {
                                         }
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    /// <summary>
    /// Verifies that the formatter puts one space behind a <c>fixed</c> keyword glued to its parenthesis, which clears the
    /// diagnostic, that formatting its output again changes nothing, and that no formatter phase run alone changes that
    /// output, under LF and CRLF line endings. The fixture needs an <c>unsafe</c> compilation, so it is checked here rather than through <see cref="FormatterTestsBase{TAnalyzer}.VerifyFormatter(string, string, Microsoft.CodeAnalysis.Testing.DiagnosticResult[])"/>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-001")]
    public async Task VerifyFormatterFixesGluedFixedKeyword()
    {
        const string testData = """
                                internal class TestClass
                                {
                                    internal unsafe void Method(int[] items)
                                    {
                                        {|#0:fixed|}(int* p = items)
                                        {
                                        }
                                    }
                                }
                                """;
        const string fixedData = """
                                 internal class TestClass
                                 {
                                     internal unsafe void Method(int[] items)
                                     {
                                         fixed (int* p = items)
                                         {
                                         }
                                     }
                                 }
                                 """;
        const string plainSource = """
                                   internal class TestClass
                                   {
                                       internal unsafe void Method(int[] items)
                                       {
                                           fixed(int* p = items)
                                           {
                                           }
                                       }
                                   }
                                   """;

        await Verify(testData,
                     test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject),
                     Diagnostics(RH6001KeywordsMustBeSpacedCorrectlyAnalyzer.DiagnosticId, MessageFormat));

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var expected = fixedData.Replace("\r\n", "\n").Replace("\n", endOfLine);
            var firstPass = Format(plainSource.Replace("\r\n", "\n").Replace("\n", endOfLine));

            Assert.AreEqual(expected, firstPass, $"Unexpected formatter output under {(endOfLine == "\n" ? "LF" : "CRLF")} line endings.");
            Assert.AreEqual(firstPass,
                            Format(firstPass),
                            $"The second pass must not change the output under {(endOfLine == "\n" ? "LF" : "CRLF")} line endings.");

            PhaseStabilityCheck.AssertNoPhaseChanges(firstPass, endOfLine, CSharpParseOptions.Default);

            await Verify(firstPass, test => test.SolutionTransforms.Add(ApplyAllowUnsafeToTestProject));
        }
    }

    /// <summary>
    /// Verifies that the formatter writes the space behind a <c>when</c> in all three places, so that its output raises no
    /// diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH6001-001")]
    [Requirement("RH6001-002")]
    [Requirement("FMT-SPACE-041")]
    public async Task VerifyFormatterFixesGluedWhen()
    {
        const string testData = """
                                using System;

                                class C
                                {
                                    int M(int i, bool b)
                                    {
                                        switch (i)
                                        {
                                            case 1 {|RH6001:when|}(b):
                                                return 1;
                                            case 2 when!b:
                                                return 2;
                                        }

                                        try
                                        {
                                        }
                                        catch (Exception) {|RH6001:when|}(b)
                                        {
                                        }

                                        return i switch
                                               {
                                                   1 {|RH6001:when|}(b) => 10,
                                                   _ => 0
                                               };
                                    }
                                }
                                """;
        const string fixedData = """
                                 using System;

                                 class C
                                 {
                                     int M(int i, bool b)
                                     {
                                         switch (i)
                                         {
                                             case 1 when (b):
                                                 return 1;
                                             case 2 when !b:
                                                 return 2;
                                         }

                                         try
                                         {
                                         }
                                         catch (Exception) when (b)
                                         {
                                         }

                                         return i switch
                                                {
                                                    1 when (b) => 10,
                                                    _ => 0
                                                };
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData, fixedData);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Formats the source with the formatter
    /// </summary>
    /// <param name="source">The source text</param>
    /// <returns>The formatted text</returns>
    private static string Format(string source)
    {
        return ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(source), cancellationToken: CancellationToken.None)
                                .Output
                                .GetText()
                                .ToString();
    }

    #endregion // Methods
}