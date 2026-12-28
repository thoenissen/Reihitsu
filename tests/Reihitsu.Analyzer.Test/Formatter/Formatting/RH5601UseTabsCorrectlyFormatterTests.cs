using System;
using System.Threading.Tasks;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

using ObservedPipeline = Reihitsu.Formatter.Test.Helpers.ObservedPipeline;

namespace Reihitsu.Analyzer.Test.Formatter.Formatting;

/// <summary>
/// Formatter validation tests for <see cref="RH5601UseTabsCorrectlyAnalyzer"/>
/// </summary>
[TestClass]
public class RH5601UseTabsCorrectlyFormatterTests : FormatterTestsBase<RH5601UseTabsCorrectlyAnalyzer>
{
    #region Tests

    /// <summary>
    /// Verifies that the formatter fixes the targeted violation and clears the analyzer diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesViolation()
    {
        var testData = $"internal class TestClass{Environment.NewLine}{{{Environment.NewLine}{{|#0:\t|}}void Method(){Environment.NewLine}    {{{Environment.NewLine}    }}{Environment.NewLine}}}";
        var fixedData = $"internal class TestClass{Environment.NewLine}{{{Environment.NewLine}    void Method(){Environment.NewLine}    {{{Environment.NewLine}    }}{Environment.NewLine}}}";

        await VerifyFormatter(testData, fixedData, Diagnostics(RH5601UseTabsCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter converts a tab used as the gap before a trailing comment, a position no
    /// other phase normalizes, and clears the analyzer diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesTabBeforeTrailingComment()
    {
        var testData = $"internal class TestClass{Environment.NewLine}{{{Environment.NewLine}    void Method(){Environment.NewLine}    {{{Environment.NewLine}        var x = 1;{{|#0:\t|}}// comment{Environment.NewLine}    }}{Environment.NewLine}}}";
        var fixedData = $"internal class TestClass{Environment.NewLine}{{{Environment.NewLine}    void Method(){Environment.NewLine}    {{{Environment.NewLine}        var x = 1;    // comment{Environment.NewLine}    }}{Environment.NewLine}}}";

        await VerifyFormatter(testData, fixedData, Diagnostics(RH5601UseTabsCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter converts a tab used as the keyword gap inside a #pragma directive, a
    /// position the token-level cleanup pass cannot reach directly since directive trivia is structured,
    /// and clears the analyzer diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    public async Task VerifyFormatterFixesTabInsidePragmaDirective()
    {
        var testData = $"internal class TestClass{Environment.NewLine}{{{Environment.NewLine}#pragma{{|#0:\t|}}warning disable CS0168{Environment.NewLine}    void Method(){Environment.NewLine}    {{{Environment.NewLine}    }}{Environment.NewLine}#pragma warning restore CS0168{Environment.NewLine}}}";
        var fixedData = $"internal class TestClass{Environment.NewLine}{{{Environment.NewLine}#pragma    warning disable CS0168{Environment.NewLine}    void Method(){Environment.NewLine}    {{{Environment.NewLine}    }}{Environment.NewLine}#pragma warning restore CS0168{Environment.NewLine}}}";

        await VerifyFormatter(testData, fixedData, Diagnostics(RH5601UseTabsCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the tab in the closing line of an interpolated multi-line raw string is not reported, and that the
    /// formatter aligns the closing marker under the opening quotes, counting the tab as one column, and writes the tab as a
    /// space
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-002")]
    [Requirement("FMT-RAW-001")]
    [Requirement("FMT-RAW-010")]
    public async Task VerifyFormatterWritesTheClosingLineTabOfAnInterpolatedRawStringAsASpaceAndItIsNotReported()
    {
        const string testData = """"
                                class C
                                {
                                    string s = $"""
                                                →a
                                                →""";
                                }
                                """";
        const string fixedData = """"
                                 class C
                                 {
                                     string s = $"""
                                                 a
                                                 """;
                                 }
                                 """";

        await VerifyFormatter(testData.Replace("→", "\t"), fixedData.Replace("→", "\t"));
    }

    /// <summary>
    /// Verifies that the formatter replaces a tab in front of a delimited documentation comment before it aligns the wrapped
    /// chain link behind it, clears the diagnostic, and stays stable on a second pass
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("FMT-TAB-001")]
    public async Task VerifyFormatterAlignsChainLinkBehindTabAndDelimitedDocumentationCommentInOnePass()
    {
        const string testData = """
                                class C
                                {
                                    void M(string a)
                                    {
                                        var x = a{|#0:→|}/** c */.Trim()
                                .ToUpper();
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     void M(string a)
                                     {
                                         var x = a /** c */.Trim()
                                                           .ToUpper();
                                     }
                                 }
                                 """;

        await VerifyFormatter(testData.Replace("→", "\t"), fixedData, Diagnostics(RH5601UseTabsCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that a tab behind a string literal is reported, and that the formatter replaces it and clears the
    /// diagnostic
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-001")]
    public async Task VerifyFormatterFixesTabBehindAStringLiteral()
    {
        const string testData = """
                                class C
                                {
                                    string f = "a"{|#0:→|}+ "b";
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     string f = "a" + "b";
                                 }
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData), fixedData, Diagnostics(RH5601UseTabsCorrectlyAnalyzer.DiagnosticId, MessageFormat));
    }

    /// <summary>
    /// Verifies that the formatter writes four spaces for a tab in front of a later line of a <c>///</c> comment that starts behind
    /// code and documents nothing, behind a statement and behind a member, and clears the diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-001")]
    [Requirement("FMT-TAB-001")]
    [Requirement("FMT-DOC-003")]
    public async Task VerifyFormatterFixesTabInFrontOfALaterLineOfACommentBehindCodeThatDocumentsNothing()
    {
        const string testData = """
                                class C
                                {
                                    int _a; /// one
                                {|RH5601:→|}/// two

                                    // x
                                    /// <summary>
                                    /// S
                                    /// </summary>
                                    int _b;

                                    void M(int a)
                                    {
                                        a++; /// one
                                {|RH5601:→|}/// two
                                        a--;
                                    }
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     int _a; /// one
                                     /// two

                                     // x
                                     /// <summary>
                                     /// S
                                     /// </summary>
                                     int _b;

                                     void M(int a)
                                     {
                                         a++; /// one
                                     /// two
                                         a--;
                                     }
                                 }
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData), fixedData);
    }

    /// <summary>
    /// Verifies the spec example: the formatter writes four spaces for every tab in the description of a region, which the
    /// <c>#endregion</c> repeats, and in the text behind the <c>#endregion</c> of a region without a description, also in a branch
    /// the build does not compile, and clears the diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-001")]
    [Requirement("FMT-TAB-002")]
    [Requirement("FMT-REGION-002")]
    [Requirement("FMT-REGION-004")]
    [Requirement("FMT-REGION-008")]
    public async Task VerifyFormatterFixesTabsInRegionDescriptionsAndLabels()
    {
        const string testData = """
                                class C
                                {
                                    #region{|RH5601:→|}Baz{|RH5601:→|}qux

                                    int _a;

                                    #endregion // Old{|RH5601:→|}name

                                    #region

                                    int _b;

                                    #endregion // La{|RH5601:→|}bel

                                #if NEVER
                                    #region Di{|RH5601:→|}sabled
                                    int _c;
                                    #endregion // Di{|RH5601:→|}sabled
                                #endif
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                     #region Baz    qux

                                     int _a;

                                     #endregion // Baz    qux

                                     #region

                                     int _b;

                                     #endregion // La    bel

                                 #if NEVER
                                     #region Di    sabled
                                     int _c;
                                     #endregion // Di    sabled
                                 #endif
                                 }
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData), fixedData);
    }

    /// <summary>
    /// Verifies the spec example: the formatter keeps a tab in a region line that is part of a string in the build that compiles
    /// the branch, and the tab is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-005")]
    [Requirement("FMT-PIPE-044")]
    [Requirement("FMT-TAB-002")]
    public async Task VerifyFormatterKeepsTabsInRegionLinesThatArePartOfAStringInAnotherBuild()
    {
        const string testData = """
                                class C
                                {
                                #if NEVER
                                    string _s = @"
                                #region Na→me
                                text
                                #endregion // Na→me
                                ";
                                #endif
                                    int _a;
                                }
                                """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies the other side of the spec example: a regular string is no opening, so the formatter writes four spaces for a tab
    /// in a region line of the uncompiled branch and clears the diagnostics
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-005")]
    [Requirement("FMT-PIPE-044")]
    [Requirement("FMT-TAB-002")]
    public async Task VerifyFormatterFixesTabsInRegionLinesOfAnUncompiledBranchBelowARegularString()
    {
        const string testData = """
                                class C
                                {
                                #if NEVER
                                    string _s = "a";
                                #region Na{|RH5601:→|}me
                                text
                                #endregion // Na{|RH5601:→|}me
                                #endif
                                    int _a;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                 #if NEVER
                                     string _s = "a";
                                 #region Na    me
                                 text
                                 #endregion // Na    me
                                 #endif
                                     int _a;
                                 }
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData), fixedData);
    }

    /// <summary>
    /// Verifies the spec example for every other directive: the tabs between its words and in front of its text are reported and
    /// replaced, and the tabs in a comment, a message, a quoted string, and skipped text are neither reported nor changed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-002")]
    [Requirement("FMT-TAB-002")]
    public async Task VerifyFormatterKeepsTheTabsInTheTextOfOtherDirectivesAndTheyAreNotReported()
    {
        const string testData = """
                                #pragma warning{|RH5601:→|}disable CS1591{|RH5601:→|}// a→b

                                class C
                                {
                                #warning{|RH5601:→|}a→b
                                #line 200{|RH5601:→|}"a→b.cs"
                                    int _a;
                                #pragma{|RH5601:→|}foo→a→b
                                }
                                """;
        const string fixedData = """
                                 #pragma warning    disable CS1591    // a→b

                                 class C
                                 {
                                 #warning    a→b
                                 #line 200    "a→b.cs"
                                     int _a;
                                 #pragma    foo→a→b
                                 }
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData));
    }

    /// <summary>
    /// Verifies the spec example for the two directives of a file-based program: only a tab directly behind the marker is reported
    /// and replaced
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-002")]
    [Requirement("FMT-TAB-002")]
    public async Task VerifyFormatterKeepsTheTabsInTheTextOfFileBasedProgramDirectivesAndTheyAreNotReported()
    {
        const string testData = """
                                class C
                                {
                                #if NEVER
                                #!{|RH5601:→|}/usr/bin/env→dotnet
                                #:{|RH5601:→|}package Foo
                                #:package→Foo
                                #:property A=1→2
                                    int _b;
                                #endif
                                    int _a;
                                }
                                """;
        const string fixedData = """
                                 class C
                                 {
                                 #if NEVER
                                 #!    /usr/bin/env→dotnet
                                 #:    package Foo
                                 #:package→Foo
                                 #:property A=1→2
                                     int _b;
                                 #endif
                                     int _a;
                                 }
                                 """;

        await VerifyFormatter(ExpandWhitespaceMarkers(testData), ExpandWhitespaceMarkers(fixedData));
    }

    /// <summary>
    /// Verifies for every kind of directive the build compiles that the rule reports exactly the tabs the preparation phase
    /// replaces: those next to a token of the directive, and in a region those in its text
    /// </summary>
    /// <param name="directives">The directive lines, with <c>»</c> for a tab that is layout and <c>→</c> for one in a text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#»define»X»// a→b", DisplayName = "Define")]
    [DataRow("#define X\n#undef»X»// a→b", DisplayName = "Undef")]
    [DataRow("#if»!NEVER»&&»true»// a→b\n#endif»// c→d", DisplayName = "If and endif")]
    [DataRow("#if NEVER\n#elif»NEVER»// a→b\n#else»// c→d\n#endif", DisplayName = "Elif and else")]
    [DataRow("#nullable»enable»// a→b", DisplayName = "Nullable")]
    [DataRow("#pragma»warning»disable»CS0168,»CS0169»// a→b", DisplayName = "Pragma warning")]
    [DataRow("#pragma warning disable CS0168»foo→bar→// a", DisplayName = "Skipped text behind a pragma warning")]
    [DataRow("#pragma»checksum»\"a→b.cs\"»\"{ff1816ec-aa5e-4d10-87f7-6f4963833460}\"»\"ab\"»// c→d", DisplayName = "Pragma checksum")]
    [DataRow("#pragma»foo→\"a→b\"→// c→d", DisplayName = "Unknown pragma")]
    [DataRow("#line»200»\"a→b.cs\"»// c→d", DisplayName = "Line with a file")]
    [DataRow("#line»(1,»1)»-»(5,»60)»10»\"a→b.cs\"", DisplayName = "Line span")]
    [DataRow("#line»default»// a→b", DisplayName = "Line default")]
    [DataRow("#warning»a→\"b→c\"→// d", DisplayName = "Message with a quote and slashes")]
    [DataRow("#pragma»»warning disable CS0168»»// a→→b", DisplayName = "Several tabs in a row")]
    [DataRow("#pragma warning disable CS0168»", DisplayName = "End of a line behind a token")]
    [DataRow("#pragma warning disable CS0168 // a→", DisplayName = "End of a comment")]
    [DataRow("#warning a→", DisplayName = "End of a message")]
    [DataRow("#pragma foo a→", DisplayName = "End of skipped text")]
    [DataRow("#»region»\"a»b\"»//»c\n#»endregion»//»d»/*»e»*/»", DisplayName = "Region with a quote and slashes")]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-002")]
    [Requirement("FMT-TAB-002")]
    [Requirement("FMT-TAB-003")]
    [Requirement("FMT-CLEAN-011")]
    public async Task VerifyThePreparationPhaseReplacesExactlyTheReportedTabsOfAnActiveDirective(string directives)
    {
        await VerifyPreparationPhaseReplacesExactlyTheReportedTabs($"{directives}\n\nclass C\n{{\n    int _a;\n}}");
    }

    /// <summary>
    /// Verifies for every kind of directive in a branch the build does not compile that the rule reports exactly the tabs the
    /// preparation phase replaces, the directives the compiler reads only there included
    /// </summary>
    /// <param name="directives">The directive lines, with <c>»</c> for a tab that is layout and <c>→</c> for one in a text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#define»X»// a→b\n#undef»X»// a→b", DisplayName = "Define and undef")]
    [DataRow("#if»A»// a→b\n#elif»B»// c→d\n#else»// e→f\n#endif»// g→h", DisplayName = "Nested conditional group")]
    [DataRow("#nullable»foo→bar", DisplayName = "Nullable with skipped text")]
    [DataRow("#pragma»warning»foo→bar→// a", DisplayName = "Pragma warning with skipped text")]
    [DataRow("#pragma»warning»disable»CS0168»// a→b", DisplayName = "Pragma warning")]
    [DataRow("#pragma»foo→a→// b", DisplayName = "Unknown pragma")]
    [DataRow("#line»bogus→a", DisplayName = "Line with skipped text")]
    [DataRow("#line»200»\"a→b.cs\"»// c→d", DisplayName = "Line with a file")]
    [DataRow("#error»a→b→", DisplayName = "Error")]
    [DataRow("#warning»a→b→", DisplayName = "Warning")]
    [DataRow("#r»\"a→b\"»// c→d", DisplayName = "Reference")]
    [DataRow("#load»\"a→b\"»// c→d", DisplayName = "Load")]
    [DataRow("#!»a→b→", DisplayName = "Shebang")]
    [DataRow("#:»package→a@1→", DisplayName = "File-based program directive")]
    [DataRow("#:»»package a", DisplayName = "Several tabs behind the marker of a file-based program directive")]
    [DataRow("#»region»A»B»\n#»endregion»//»A»B»", DisplayName = "Region")]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-002")]
    [Requirement("FMT-TAB-002")]
    [Requirement("FMT-TAB-003")]
    [Requirement("FMT-CLEAN-011")]
    public async Task VerifyThePreparationPhaseReplacesExactlyTheReportedTabsOfAnInactiveDirective(string directives)
    {
        await VerifyPreparationPhaseReplacesExactlyTheReportedTabs($"class C\n{{\n#if NEVER\n{directives}\n→disabled→text\n#endif\n    int _a;\n}}");
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Verifies, under LF and CRLF, that the rule reports exactly the tabs marked as layout, and that the preparation phase
    /// replaces exactly these with four spaces each
    /// </summary>
    /// <param name="markedSource">The source text, with <c>»</c> for a tab that is layout and <c>→</c> for one in a text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyPreparationPhaseReplacesExactlyTheReportedTabs(string markedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var source = ExpandWhitespaceMarkers(markedSource).Replace("\n", endOfLine);

            await Verify(source.Replace("»", "{|RH5601:\t|}"));

            Assert.AreEqual(source.Replace("»", "    "),
                            ObservedPipeline.RunTabReplacementPhase(source.Replace('»', '\t'), endOfLine));
        }
    }

    #endregion // Methods
}