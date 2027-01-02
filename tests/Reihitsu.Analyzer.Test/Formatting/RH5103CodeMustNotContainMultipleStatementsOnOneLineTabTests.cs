using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider"/> in documents that hold tabs. The class
/// covers the condition every code fix shares: a tab RH5601 reports withholds the fix, wherever it stands, and a tab in a
/// string, a comment, disabled text, or the text of a directive other than a region does not. It also covers the copy of the whitespace of a line that holds such a tab
/// </summary>
[TestClass]
public class RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests : BatchCodeFixTestsBase<RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer, RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies the specification example: the tabs stand on a line the fix would not change, so the statement is reported
    /// and no fix is offered; with four spaces in place of each tab, as the RH5601 fix writes them, the fix is offered, under
    /// LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleATabOnALineTheFixWouldNotChangeWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:a += 2;|}
                              →→b++;
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           a++;
                                           a += 2;
                                           b++;
                                       }
                                   }
                                   """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
        await VerifyCodeFixWithEndOfLine(source.Replace("→", "    "), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies the specification example: a <c>#pragma warning disable RH5601</c> covers the tab, so RH5601 reports nothing,
    /// and no fix is offered, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleATabAPragmaCoversWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              #pragma warning disable RH5601
                              class C
                              {
                              →int _x;
                              #pragma warning restore RH5601

                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies that a tab in a type whose <c>[SuppressMessage]</c> attribute suppresses RH5601 withholds the fix, under LF
    /// and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-015")]
    public async Task ATabASuppressMessageAttributeCoversWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              using System.Diagnostics.CodeAnalysis;

                              [SuppressMessage("Layout", "RH5601")]
                              class C
                              {
                              →int _x;

                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies that a tab withholds the fix in a project whose configuration turns RH5601 off, so that the statement is still
    /// reported after every fix that is offered has run
    /// </summary>
    /// <param name="lines">The lines in front of the method, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("→int _x;", DisplayName = "In front of a member")]
    [DataRow("    /// <summary>\n→/// x</summary>\n    int _x;", DisplayName = "In front of a later documentation comment line")]
    [Requirement("SHARED-FIX-015")]
    public async Task ATabWithholdsTheFixWhereTheConfigurationTurnsRH5601Off(string lines)
    {
        const string source = """
                              class C
                              {
                              {LINES}

                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }
                              }
                              """;
        const string configuration = """
                                     root = true

                                     [*.cs]
                                     dotnet_diagnostic.RH5601.severity = none
                                     """;

        var sourceWithTab = ExpandWhitespaceMarkers(source.Replace("{LINES}", lines));

        await Verify(sourceWithTab,
                     sourceWithTab,
                     test =>
                     {
                         test.TestState.AnalyzerConfigFiles.Add(("/.editorconfig", configuration));
                         test.FixedState.AnalyzerConfigFiles.Add(("/.editorconfig", configuration));
                     });
    }

    /// <summary>
    /// Verifies that a tab withholds the fix wherever RH5601 reports it in code: in its whitespace, next to a literal, and in an
    /// interpolation hole
    /// </summary>
    /// <param name="lines">The lines in front of the method, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("→int _x;", DisplayName = "Indentation")]
    [DataRow("    int→_x;", DisplayName = "Between two tokens")]
    [DataRow("    int _x;→", DisplayName = "At the end of a line")]
    [DataRow("    int _x;\n→\n    int _y;", DisplayName = "On a blank line")]
    [DataRow("    string _x =→\"a\";", DisplayName = "In front of a literal")]
    [DataRow("    string _x = $\"{→1}\";", DisplayName = "In an interpolation hole")]
    [DataRow("    string _x = $\"\"\"\n        {1\n→+ 2}\n        \"\"\";", DisplayName = "In a hole of a raw string")]
    [Requirement("SHARED-FIX-015")]
    public async Task NoFixIsOfferedForATabRH5601ReportsInCode(string lines)
    {
        await VerifyTabWithholdsTheFix(lines);
    }

    /// <summary>
    /// Verifies that a tab withholds the fix wherever RH5601 reports it next to a comment
    /// </summary>
    /// <param name="lines">The lines in front of the method, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    int _x;→// c", DisplayName = "In front of a trailing comment")]
    [DataRow("→// c\n    int _x;", DisplayName = "In front of a comment line")]
    [DataRow("    /* c */→int _x;", DisplayName = "Behind a comment on its line")]
    [DataRow("    string _x = /** c */→\"a\";", DisplayName = "Behind a delimited documentation comment")]
    [DataRow("→/// <summary>x</summary>\n    int _x;", DisplayName = "In front of the first documentation comment line")]
    [DataRow("    /// <summary>\n→/// x</summary>\n    int _x;", DisplayName = "In front of a later documentation comment line")]
    [DataRow("    int _x; /// <summary>S</summary>\n→/// <remarks>R</remarks>\n    int _y;", DisplayName = "In front of a later line of a documentation comment behind code that documents the next member")]
    [DataRow("    int _x; /// one\n→/// two\n\n    // x\n    /// <summary>S</summary>\n    int _y;", DisplayName = "In front of a later line of a documentation comment behind code that documents nothing")]
    [Requirement("SHARED-FIX-015")]
    public async Task NoFixIsOfferedForATabRH5601ReportsNextToAComment(string lines)
    {
        await VerifyTabWithholdsTheFix(lines);
    }

    /// <summary>
    /// Verifies that a tab withholds the fix wherever RH5601 reports it on the line of a region directive
    /// </summary>
    /// <param name="lines">The lines in front of the method, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    #region A→B\n\n    int _x;\n\n    #endregion", DisplayName = "In a region name")]
    [DataRow("    #region\n\n    int _x;\n\n    #endregion // A→B", DisplayName = "In the text behind the end of a region without a name")]
    [DataRow("    #region A→\n\n    int _x;\n\n    #endregion", DisplayName = "At the end of a region name")]
    [DataRow("#if NEVER\n    #region A→B\n    #endregion\n#endif", DisplayName = "In a region name in a branch the build does not compile")]
    [Requirement("SHARED-FIX-015")]
    public async Task NoFixIsOfferedForATabRH5601ReportsOnTheLineOfARegionDirective(string lines)
    {
        await VerifyTabWithholdsTheFix(lines);
    }

    /// <summary>
    /// Verifies that a tab withholds the fix wherever RH5601 reports it on the line of a directive other than a region. A shebang
    /// below the first line carries the two compiler errors it raises also in a branch the build does not compile
    /// </summary>
    /// <param name="lines">The lines in front of the method, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#pragma→warning disable CS0169\n    int _x;", DisplayName = "Between the tokens of a directive")]
    [DataRow("→#pragma warning disable CS0169\n    int _x;", DisplayName = "In front of a directive")]
    [DataRow("#pragma warning disable CS0169→// a\n    int _x;", DisplayName = "In front of a comment behind a directive")]
    [DataRow("#warning→a", DisplayName = "In front of the message of a warning")]
    [DataRow("#line 5→\"a\"\n#line default", DisplayName = "In front of the file name of a line directive")]
    [DataRow("#pragma→foo a", DisplayName = "In front of the text of an unknown pragma")]
    [DataRow("#if NEVER\n#:→package Foo\n#endif", DisplayName = "Directly behind the marker of a file-based program directive")]
    [DataRow("#if NEVER\n{|CS9378:#|}{|CS9314:!|}→/usr/bin/env dotnet\n#endif", DisplayName = "Directly behind the marker of a shebang")]
    [DataRow("#if !NEVER→\n    int _x;\n#endif", DisplayName = "Behind the condition of an active branch")]
    [Requirement("SHARED-FIX-015")]
    public async Task NoFixIsOfferedForATabRH5601ReportsOnTheLineOfAnotherDirective(string lines)
    {
        await VerifyTabWithholdsTheFix(lines);
    }

    /// <summary>
    /// Verifies the specification example: RH5601 reports a tab in the text behind an <c>#endregion</c>, so no fix is
    /// offered, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleATabInTheTextBehindARegionEndWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  #region A

                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }

                                  #endregion // A→B
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies that a tab between the tokens of a <c>#define</c> directive in front of the code withholds the fix, under LF
    /// and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-015")]
    public async Task ATabBetweenTheTokensOfADefineDirectiveWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              #define→FEATURE
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }
                              }
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies that a tab behind the last token of the document withholds the fix, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-015")]
    public async Task ATabBehindTheLastTokenOfTheDocumentWithholdsTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }
                              }→
                              """;

        await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies the specification example of the other side: with tabs in literals and comments only, the fix is offered,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleTabsInLiteralsAndCommentsOnlyWithholdNothing(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  string _x = "a→b"; // c→d

                                  string _y = @"
                              →e";

                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       string _x = "a→b"; // c→d

                                       string _y = @"
                                   →e";

                                       void M(int a, int b)
                                       {
                                           a++;
                                           b++;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies the specification example of the other side: with the tabs in a comment behind the code, in a comment behind a
    /// directive, and in the message of a warning, the fix is offered and the tabs stay, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleTabsInCommentsAndInTheTextOfOtherDirectivesWithholdNothing(string endOfLine)
    {
        const string source = """
                              #pragma warning disable CS1591 // c→d
                              #warning e→f
                              class C
                              {
                                  #region A // B

                                  void M(int a, int b) // a→b
                                  {
                                      a++; {|RH5103:b++;|}
                                  }

                                  #endregion // A
                              }
                              """;
        const string fixedSource = """
                                   #pragma warning disable CS1591 // c→d
                                   #warning e→f
                                   class C
                                   {
                                       #region A // B

                                       void M(int a, int b) // a→b
                                       {
                                           a++;
                                           b++;
                                       }

                                       #endregion // A
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that a tab in the text of a literal does not withhold the fix, and stays as written
    /// </summary>
    /// <param name="lines">The lines in front of the method, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    string _x = \"a→b\";", DisplayName = "Regular string")]
    [DataRow("    string _x = @\"a\n→b\";", DisplayName = "Verbatim string")]
    [DataRow("    char _x = '→';", DisplayName = "Character")]
    [DataRow("    static System.ReadOnlySpan<byte> X => \"a→b\"u8;", DisplayName = "UTF-8 string")]
    [DataRow("    string _x = $\"{1}→\";", DisplayName = "Interpolated string")]
    [DataRow("    string _x = $\"{1:0→0}\";", DisplayName = "Format clause")]
    [DataRow("    string _x = \"\"\"\n→→a→b\n→→\"\"\";", DisplayName = "Raw string")]
    [DataRow("    string _x = $\"\"\"\n→→a{1}\n→→\"\"\";", DisplayName = "Interpolated raw string")]
    [DataRow("    static System.ReadOnlySpan<byte> X => \"\"\"\n→→a\n→→\"\"\"u8;", DisplayName = "UTF-8 raw string")]
    [DataRow("    string _x = \"\"\"→\n        a\n        \"\"\";", DisplayName = "Behind the opening quotes of a raw string")]
    [Requirement("SHARED-FIX-015")]
    public async Task FixIsOfferedForATabInTheTextOfALiteral(string lines)
    {
        await VerifyTabDoesNotWithholdTheFix(lines);
    }

    /// <summary>
    /// Verifies that a tab in the text of a comment or in disabled text does not withhold the fix, and stays as written
    /// </summary>
    /// <param name="lines">The lines in front of the method, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("    // a→b", DisplayName = "Line comment")]
    [DataRow("    /* a\n→b */", DisplayName = "Comment that spans lines")]
    [DataRow("    /// <summary>a→b\n    ///→</summary>\n    int _x;", DisplayName = "Text of a documentation comment")]
    [DataRow("    /**\n→<summary>a→b</summary> */\n    int _x;", DisplayName = "Delimited documentation comment")]
    [DataRow("#if NEVER\n→int→_x;→// a→b\n#endif", DisplayName = "Disabled text")]
    [Requirement("SHARED-FIX-015")]
    public async Task FixIsOfferedForATabInACommentOrInDisabledText(string lines)
    {
        await VerifyTabDoesNotWithholdTheFix(lines);
    }

    /// <summary>
    /// Verifies that a tab in the text of a directive other than a region, or in the comment behind it, does not withhold the fix,
    /// and stays as written. A shebang below the first line carries the two compiler errors it raises also in a branch the build does
    /// not compile
    /// </summary>
    /// <param name="lines">The lines in front of the method, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#pragma warning disable CS0169 // a→b\n    int _x;", DisplayName = "Comment behind a directive")]
    [DataRow("#pragma warning disable CS0169 // a→\n    int _x;", DisplayName = "End of a comment behind a directive")]
    [DataRow("#warning a→b\n    int _x;", DisplayName = "Message of a warning")]
    [DataRow("#line 5 \"a→b\"\n#line default\n    int _x;", DisplayName = "File name of a line directive")]
    [DataRow("#pragma foo a→b\n    int _x;", DisplayName = "Text of an unknown pragma")]
    [DataRow("#pragma foo a→// b\n    int _x;", DisplayName = "In front of slashes in the text of an unknown pragma")]
    [DataRow("#if NEVER\n#error a→b\n#endif", DisplayName = "Message of an error in a branch the build does not compile")]
    [DataRow("#if NEVER\n#:package→Foo\n#endif", DisplayName = "Text of a file-based program directive")]
    [DataRow("#if NEVER\n#:property A=1→2\n#endif", DisplayName = "Value in a file-based program directive")]
    [DataRow("#if NEVER\n{|CS9378:#|}{|CS9314:!|}/usr/bin/env→dotnet\n#endif", DisplayName = "Text of a shebang")]
    [Requirement("SHARED-FIX-015")]
    public async Task FixIsOfferedForATabInTheTextOfADirective(string lines)
    {
        await VerifyTabDoesNotWithholdTheFix(lines);
    }

    /// <summary>
    /// Verifies the specification example: the block opens on a line that begins inside a verbatim string, behind a tab, so
    /// both moved statements start behind one space for the tab and four spaces, applied one after the other and with Fix
    /// All, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-016")]
    [Requirement("SHARED-FIX-002")]
    public async Task SpecExampleTheCopyOfTheWhitespaceOfALineInsideAStringHoldsASpaceForTheTab(string endOfLine)
    {
        const string source = """
                              using System;

                              class C
                              {
                                  string _s = @"a
                              →b" + F(() => {
                                      int i = 0; {|RH5103:i++;|} {|RH5103:i--;|}
                                  });

                                  static string F(Action a) => null;
                              }
                              """;
        const string fixedSource = """
                                   using System;

                                   class C
                                   {
                                       string _s = @"a
                                   →b" + F(() => {
                                           int i = 0;
                                        i++;
                                        i--;
                                       });

                                       static string F(Action a) => null;
                                   }
                                   """;

        await VerifyEachCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that the copy of the whitespace <c>·→→··</c> in front of a label that stands behind a comment is five spaces,
    /// one for each character, in front of the four of one indentation level, under LF and CRLF, in an interpolated string that
    /// spans lines, where RH5104 does not report the comment
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("SHARED-FIX-016")]
    [Requirement("SHARED-STMT-007")]
    public async Task TheCopyKeepsEveryWhitespaceCharacterAndWritesOneSpaceForEachTab(string endOfLine)
    {
        const string source = """"
                              class C
                              {
                                  static int N(System.Func<int> f) => f();

                                  string M(int a) => $"""
                                      {N(() =>
                                      {
                                          switch (a)
                                          {
                                              /* a
                              ·→→··*/ case 1: a++; {|RH5103:break;|}
                                          }

                                          return 0;
                                      })}
                                      """;
                              }
                              """";
        const string fixedSource = """"
                                   class C
                                   {
                                       static int N(System.Func<int> f) => f();

                                       string M(int a) => $"""
                                           {N(() =>
                                           {
                                               switch (a)
                                               {
                                                   /* a
                                    →→  */ case 1: a++;
                                            break;
                                               }

                                               return 0;
                                           })}
                                           """;
                                   }
                                   """";

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that a Fix All, at every scope, which applies the fixes in document order, corrects the diagnostic of the
    /// document without a tab and leaves the one of the document that holds a tab, with its diagnostic still reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-FIX-015")]
    public async Task FixAllLeavesADocumentWithATabUnchanged()
    {
        const string source = """
                              class C
                              {
                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                       void M(int a, int b)
                                       {
                                           a++;
                                           b++;
                                       }
                                   }
                                   """;
        const string otherSource = """
                                   class D
                                   {
                                   →int _x;

                                       void M(int a, int b)
                                       {
                                           a++; {|RH5103:b++;|}
                                       }
                                   }
                                   """;

        await Verify(source,
                     fixedSource,
                     test =>
                     {
                         test.TestState.Sources.Add(("/0/Test1.cs", ExpandWhitespaceMarkers(otherSource)));
                         test.FixedState.Sources.Add(("/0/Test1.cs", ExpandWhitespaceMarkers(otherSource)));

                         // The diagnostic in the document that holds the tab stays and is marked in the expected source
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = 1;
                         test.NumberOfFixAllIterations = 1;
                         test.NumberOfFixAllInDocumentIterations = 1;
                         test.NumberOfFixAllInProjectIterations = 1;
                     });
    }

    /// <summary>
    /// Verifies the spec example: RH5601 does not report the tabs in the region lines that are text of a string in another build,
    /// so the fix is offered, and the tabs stay
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5601-005")]
    [Requirement("SHARED-FIX-015")]
    public async Task SpecExampleATabInARegionNameInsideAStringOfAnotherBuildDoesNotWithholdTheFix(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"
                              #region A→B
                              #endregion // A→B
                              ";
                              #endif

                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = @"
                                   #region A→B
                                   #endregion // A→B
                                   ";
                                   #endif

                                       void M(int a, int b)
                                       {
                                           a++;
                                           b++;
                                       }
                                   }
                                   """;

        await VerifyCodeFixWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies that no fix is offered in a class with the given lines, under LF and CRLF
    /// </summary>
    /// <param name="lines">The lines in front of the method, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTabWithholdsTheFix(string lines)
    {
        const string source = """
                              class C
                              {
                              {LINES}

                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }
                              }
                              """;

        var expandedLines = ExpandWhitespaceMarkers(lines);
        var sourceWithLines = source.Replace("{LINES}", expandedLines);

        await VerifyNoCodeFixIsOffered(sourceWithLines);
        await VerifyNoCodeFixIsOffered(NormalizeToCarriageReturnLineFeed(sourceWithLines));
    }

    /// <summary>
    /// Verifies that the fix is offered in a class with the given lines, and leaves them as written, under LF and CRLF
    /// </summary>
    /// <param name="lines">The lines in front of the method, with <c>→</c> for each tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyTabDoesNotWithholdTheFix(string lines)
    {
        const string source = """
                              class C
                              {
                              {LINES}

                                  void M(int a, int b)
                                  {
                                      a++; {|RH5103:b++;|}
                                  }
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   {LINES}

                                       void M(int a, int b)
                                       {
                                           a++;
                                           b++;
                                       }
                                   }
                                   """;

        var expandedLines = ExpandWhitespaceMarkers(lines);
        var sourceWithLines = source.Replace("{LINES}", expandedLines);
        var fixedSourceWithLines = fixedSource.Replace("{LINES}", expandedLines);

        await VerifyCodeFixWithEndOfLine(sourceWithLines, fixedSourceWithLines, "\n");
        await VerifyCodeFixWithEndOfLine(sourceWithLines, fixedSourceWithLines, "\r\n");
    }

    #endregion // Methods

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string testData = """
                                class C
                                {
                                    string _x = "a→b"; // c→d

                                    void M(int a, int b)
                                    {
                                        a++; {|#0:b++;|} {|#1:a--;|}
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string _x = "a→b"; // c→d

                                     void M(int a, int b)
                                     {
                                         a++;
                                         b++;
                                         a--;
                                     }
                                 }
                                 """;

        return new FixAllScenario(ExpandWhitespaceMarkers(testData),
                                  ExpandWhitespaceMarkers(fixedData),
                                  Diagnostics(RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.DiagnosticId, MessageFormat, 2),
                                  static config => config.NumberOfFixAllIterations = 1);
    }

    #endregion // BatchCodeFixTestsBase
}