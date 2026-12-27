using System.Text.RegularExpressions;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Ordering;

/// <summary>
/// Base class of the tests that verify where a code fix which organizes a using block is withheld because the block holds
/// another line ending than the document's. The sources mark the diagnostics of RH7203 and RH7207, the marks of the rule that
/// is not tested are removed, and <c>¶</c> marks each line break that is not the one of the other lines
/// </summary>
/// <typeparam name="TAnalyzer">Analyzer</typeparam>
/// <typeparam name="TCodeFix">Code fix</typeparam>
public abstract class UsingDirectiveBlockLineEndingTestsBase<TAnalyzer, TCodeFix> : BatchCodeFixTestsBase<TAnalyzer, TCodeFix>
    where TAnalyzer : DiagnosticAnalyzer, new()
    where TCodeFix : CodeFixProvider, new()
{
    #region Methods

    /// <summary>
    /// Removes the marks of every rule other than the tested one
    /// </summary>
    /// <param name="source">Source text with the marks of both rules</param>
    /// <returns>The source text with the marks of the tested rule</returns>
    private static string KeepOwnMarks(string source)
    {
        var diagnosticId = new TAnalyzer().SupportedDiagnostics[0].Id;

        return Regex.Replace(source,
                             @"\{\|(RH\d{4}):([^|]*)\|\}",
                             match => match.Groups[1].Value == diagnosticId
                                          ? match.Value
                                          : match.Groups[2].Value,
                             RegexOptions.None,
                             Regex.InfiniteMatchTimeout);
    }

    /// <summary>
    /// Verifies that the marked diagnostics are reported and that no code fix is offered
    /// </summary>
    /// <param name="source">Source text with the marks of both rules</param>
    /// <param name="endOfLine">Line break of the lines without a <c>¶</c></param>
    /// <param name="markedEndOfLine">Line break of the lines with a <c>¶</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyWithheld(string source, string endOfLine, string markedEndOfLine)
    {
        await VerifyNoCodeFixIsOffered(WriteMarkedEndOfLines(KeepOwnMarks(source), endOfLine, markedEndOfLine));
    }

    /// <summary>
    /// Verifies that the marked diagnostics are reported and that the code fix gives exactly the expected text
    /// </summary>
    /// <param name="source">Source text with the marks of both rules</param>
    /// <param name="fixedSource">Expected text</param>
    /// <param name="endOfLine">Line break of the lines without a <c>¶</c></param>
    /// <param name="markedEndOfLine">Line break of the lines with a <c>¶</c></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyOffered(string source, string fixedSource, string endOfLine, string markedEndOfLine)
    {
        await VerifyExactCodeFix(WriteMarkedEndOfLines(KeepOwnMarks(source), endOfLine, markedEndOfLine),
                                 WriteMarkedEndOfLines(fixedSource, endOfLine, markedEndOfLine));
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that the fix is withheld when the line breaks inside a comment behind the block decide the line ending of the
    /// document, and the block holds the other one
    /// </summary>
    /// <param name="endOfLine">Line break of the block</param>
    /// <param name="markedEndOfLine">Line break inside the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [Requirement("SHARED-FIX-008")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    public async Task NoCodeFixWhenACommentBehindTheBlockDecidesForTheOtherLineEnding(string endOfLine, string markedEndOfLine)
    {
        const string source = """
                              using {|RH7207:System.Linq|};
                              using {|RH7203:System|};

                              /* a¶
                                 b¶
                                 c¶
                                 d¶
                                 e¶
                                 f¶
                                 g¶
                                 h */
                              class C
                              {
                              }
                              """;

        await VerifyWithheld(source, endOfLine, markedEndOfLine);
    }

    /// <summary>
    /// Verifies the same for disabled text behind the block
    /// </summary>
    /// <param name="endOfLine">Line break of the block</param>
    /// <param name="markedEndOfLine">Line break inside the disabled text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [Requirement("SHARED-FIX-008")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    public async Task NoCodeFixWhenDisabledTextBehindTheBlockDecidesForTheOtherLineEnding(string endOfLine, string markedEndOfLine)
    {
        const string source = """
                              using {|RH7207:System.Linq|};
                              using {|RH7203:System|};

                              #if A
                              class A1;¶
                              class A2;¶
                              class A3;¶
                              class A4;¶
                              class A5;¶
                              class A6;¶
                              class A7;¶
                              class A8;¶
                              #endif
                              class C
                              {
                              }
                              """;

        await VerifyWithheld(source, endOfLine, markedEndOfLine);
    }

    /// <summary>
    /// Verifies that the fix is withheld where it would write a line break of its own next to those of the block: the blank line
    /// between two groups, and the line break in front of a comment behind a <c>;</c>
    /// </summary>
    /// <param name="block">Text up to the end of the block</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [Requirement("SHARED-FIX-008")]
    [DataRow("using {|RH7207:System.Linq|};\nusing Microsoft.Win32;\nusing {|RH7203:System|};")]
    [DataRow("namespace N;  using {|RH7207:System.Linq|};\n// v\nusing {|RH7203:System|};\nusing System.Text;")]
    public async Task NoCodeFixWhereTheFixWouldCreateALineBreakOfTheOtherLineEnding(string block)
    {
        var source = $$"""
                       {{block}}

                       /* a¶
                          b¶
                          c¶
                          d¶
                          e¶
                          f¶
                          g¶
                          h¶
                          i¶
                          j */
                       class C
                       {
                       }
                       """;

        await VerifyWithheld(source, "\n", "\r\n");
        await VerifyWithheld(source, "\r\n", "\n");
    }

    /// <summary>
    /// Verifies that one other line break inside a comment behind the block does not withhold the fix and stays as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="markedEndOfLine">Line break inside the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    public async Task CodeFixIsOfferedWhenACommentBehindTheBlockHoldsOneOtherLineBreak(string endOfLine, string markedEndOfLine)
    {
        const string source = """
                              using {|RH7207:System.Linq|};
                              using {|RH7203:System|};

                              /* a¶
                                 b */
                              class C
                              {
                              }
                              """;
        const string fixedSource = """
                                   using System;
                                   using System.Linq;

                                   /* a¶
                                      b */
                                   class C
                                   {
                                   }
                                   """;

        await VerifyOffered(source, fixedSource, endOfLine, markedEndOfLine);
    }

    /// <summary>
    /// Verifies that one other line break anywhere from the leading trivia of the first directive to the trailing trivia of the
    /// last one withholds the fix
    /// </summary>
    /// <param name="block">Text of the block</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [Requirement("SHARED-FIX-008")]
    [DataRow("/* a¶\n   b */\nusing {|RH7207:System.Linq|};\nusing {|RH7203:System|};\n", DisplayName = "Inside the header")]
    [DataRow("// a¶\nusing {|RH7207:System.Linq|};\nusing {|RH7203:System|};\n", DisplayName = "Behind the header")]
    [DataRow("using {|RH7207:System.Linq|};¶\nusing {|RH7203:System|};\n", DisplayName = "Behind the first directive")]
    [DataRow("using {|RH7207:System.Linq|};\nusing {|RH7203:System|};¶\n", DisplayName = "Behind the last directive")]
    [DataRow("using {|RH7207:System.Linq|};\n/* a¶\n   b */\nusing {|RH7203:System|};\n", DisplayName = "Inside a comment between two directives")]
    [DataRow("using {|RH7207:System.Linq|};\nusing {|RH7203:System|}; /* a¶\n b */\n", DisplayName = "Inside a comment behind the last directive")]
    public async Task NoCodeFixWhenTheBlockHoldsOneOtherLineBreak(string block)
    {
        var source = $$"""
                       {{block}}
                       class C
                       {
                           int x;
                       }
                       """;

        await VerifyWithheld(source, "\n", "\r\n");
        await VerifyWithheld(source, "\r\n", "\n");
    }

    /// <summary>
    /// Verifies that the header without another line break does not withhold the fix and stays at the top
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixIsOfferedWhenTheHeaderHoldsTheLineEndingOfTheDocument(string endOfLine)
    {
        const string source = """
                              /* a
                                 b */
                              using {|RH7207:System.Linq|};
                              using {|RH7203:System|};

                              class C
                              {
                              }
                              """;
        const string fixedSource = """
                                   /* a
                                      b */
                                   using System;
                                   using System.Linq;

                                   class C
                                   {
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(KeepOwnMarks(source), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that the line break which ends a documentation comment behind the last directive, on the line of that directive,
    /// withholds the fix, although the comment belongs to the token behind the block
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="markedEndOfLine">Line break behind the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [Requirement("SHARED-FIX-008")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    public async Task NoCodeFixWhenADocumentationCommentOnTheLineOfTheLastDirectiveEndsInAnotherLineBreak(string endOfLine, string markedEndOfLine)
    {
        const string source = """
                              using {|RH7207:System.Linq|};
                              using {|RH7203:System|}; /// s¶

                              namespace N;

                              class C
                              {
                              }
                              """;

        await VerifyWithheld(source, endOfLine, markedEndOfLine);
    }

    /// <summary>
    /// Verifies that the same comment on a line of its own below the block does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="markedEndOfLine">Line break behind the comment</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    public async Task CodeFixIsOfferedWhenADocumentationCommentBelowTheBlockEndsInAnotherLineBreak(string endOfLine, string markedEndOfLine)
    {
        const string source = """
                              using {|RH7207:System.Linq|};
                              using {|RH7203:System|};
                              /// s¶

                              namespace N;

                              class C
                              {
                              }
                              """;
        const string fixedSource = """
                                   using System;
                                   using System.Linq;
                                   /// s¶

                                   namespace N;

                                   class C
                                   {
                                   }
                                   """;

        await VerifyOffered(source, fixedSource, endOfLine, markedEndOfLine);
    }

    /// <summary>
    /// Verifies that the line break which ends the code in front of the block does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="markedEndOfLine">Line break in front of the block</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    public async Task CodeFixIsOfferedWhenTheLineInFrontOfTheBlockEndsInAnotherLineBreak(string endOfLine, string markedEndOfLine)
    {
        const string source = """
                              namespace N;¶
                              using {|RH7207:System.Linq|};
                              using {|RH7203:System|};

                              class C
                              {
                              }
                              """;
        const string fixedSource = """
                                   namespace N;¶
                                   using System;
                                   using System.Linq;

                                   class C
                                   {
                                   }
                                   """;

        await VerifyOffered(source, fixedSource, endOfLine, markedEndOfLine);
    }

    /// <summary>
    /// Verifies that code on the line of the last directive extends the checked text only to the start of that code, so the line
    /// break which ends the code does not withhold the fix
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="markedEndOfLine">Line break behind the code</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    public async Task CodeFixIsOfferedWhenCodeOnTheLineOfTheLastDirectiveEndsInAnotherLineBreak(string endOfLine, string markedEndOfLine)
    {
        const string source = """
                              using {|RH7207:System.Linq|};
                              using {|RH7203:System|}; class C¶
                              {
                                  int x;
                              }
                              """;
        const string fixedSource = """
                                   using System;
                                   using System.Linq; class C¶
                                   {
                                       int x;
                                   }
                                   """;

        await VerifyOffered(source, fixedSource, endOfLine, markedEndOfLine);
    }

    /// <summary>
    /// Verifies that the fix is offered for a block that ends the file without a line break
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [DataRow("\n")]
    [DataRow("\r\n")]
    public async Task CodeFixIsOfferedForABlockAtTheEndOfTheFile(string endOfLine)
    {
        await VerifyCodeFixWithEndOfLine(KeepOwnMarks("using {|RH7207:System.Linq|};\nusing {|RH7203:System|};"),
                                         "using System;\nusing System.Linq;",
                                         endOfLine);
    }

    /// <summary>
    /// Verifies that a line break in the block withholds the fix in a document whose line breaks are all a lone <c>\r</c>
    /// </summary>
    /// <param name="source">Source text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [Requirement("SHARED-FIX-008")]
    [DataRow("using {|RH7207:System.Linq|};\rusing {|RH7203:System|}; class C\r{\r}", DisplayName = "Between the directives")]
    [DataRow("using {|RH7207:System.Linq|}; using {|RH7203:System|};\rclass C\r{\r}", DisplayName = "Behind the last directive")]
    public async Task NoCodeFixForABlockWithALineBreakInADocumentOfLoneCarriageReturns(string source)
    {
        await VerifyNoCodeFixIsOffered(KeepOwnMarks(source));
    }

    /// <summary>
    /// Verifies that a block without a line break, on a line that other code ends, keeps the fix in such a document, and that the
    /// line break the fix writes is the detected <c>\n</c>
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [Requirement("FMT-PIPE-030")]
    public async Task CodeFixIsOfferedForABlockWithoutALineBreakInADocumentOfLoneCarriageReturns()
    {
        await VerifyExactCodeFix(KeepOwnMarks("using {|RH7207:System.Linq|}; using {|RH7203:System|}; class C\r{\r}"),
                                 "using System;\nusing System.Linq; class C\r{\r}");
    }

    /// <summary>
    /// Verifies that another line break in one block withholds the fix for that block only
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <param name="markedEndOfLine">Line break in the second block</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-USING-012")]
    [DataRow("\n", "\r\n")]
    [DataRow("\r\n", "\n")]
    public async Task AnotherLineBreakWithholdsTheFixForItsOwnBlockOnly(string endOfLine, string markedEndOfLine)
    {
        const string source = """
                              namespace N1
                              {
                                  using System.Linq;
                                  using System;

                                  class C;
                              }

                              namespace N2
                              {
                                  using System.Linq;¶
                                  using System;

                                  class C;
                              }
                              """;
        const string fixedSource = """
                                   namespace N1
                                   {
                                       using System;
                                       using System.Linq;

                                       class C;
                                   }

                                   namespace N2
                                   {
                                       using System.Linq;¶
                                       using System;

                                       class C;
                                   }
                                   """;
        var expected = WriteMarkedEndOfLines(fixedSource, endOfLine, markedEndOfLine);

        Assert.AreEqual(expected, await ApplyCodeFixAsync(WriteMarkedEndOfLines(source, endOfLine, markedEndOfLine)));
        Assert.IsNull(await TryApplyCodeFixAsync(expected), "No code fix may be offered for the second block.");
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              namespace N1
                              {
                                  using {|RH7207:System.Linq|};
                                  using {|RH7203:System|};

                                  /* a¶
                                     b */
                                  class C;
                              }

                              namespace N2
                              {
                                  using {|RH7207:System.Linq|};
                                  using {|RH7203:System|};

                                  class C;
                              }
                              """;
        const string fixedSource = """
                                   namespace N1
                                   {
                                       using System;
                                       using System.Linq;

                                       /* a¶
                                          b */
                                       class C;
                                   }

                                   namespace N2
                                   {
                                       using System;
                                       using System.Linq;

                                       class C;
                                   }
                                   """;
        var diagnosticId = new TAnalyzer().SupportedDiagnostics[0].Id;
        var markup = new Regex(Regex.Escape($"{{|{diagnosticId}:"), RegexOptions.None, Regex.InfiniteMatchTimeout);
        var sourceWithLocations = markup.Replace(KeepOwnMarks(source), "{|#0:", 1);

        sourceWithLocations = markup.Replace(sourceWithLocations, "{|#1:", 1);

        return new FixAllScenario(WriteMarkedEndOfLines(sourceWithLocations, "\n", "\r\n"),
                                  WriteMarkedEndOfLines(fixedSource, "\n", "\r\n"),
                                  Diagnostics(diagnosticId, MessageFormat, 2));
    }

    #endregion // BatchCodeFixTestsBase
}