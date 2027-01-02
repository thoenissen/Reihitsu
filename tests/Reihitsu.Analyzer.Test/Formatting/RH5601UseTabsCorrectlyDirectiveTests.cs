using System.Threading.Tasks;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.CodeFixes.Rules.Layout;
using Reihitsu.Analyzer.Rules.Layout;
using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Test methods for <see cref="RH5601UseTabsCorrectlyAnalyzer"/> and <see cref="RH5601UseTabsCorrectlyCodeFixProvider"/> on the
/// lines of preprocessor directives: every tab in the name of a region is reported, and in any other directive only a tab next to
/// one of its tokens. In every fixture, <c>→</c> marks a tab
/// </summary>
[TestClass]
public class RH5601UseTabsCorrectlyDirectiveTests : BatchCodeFixTestsBase<RH5601UseTabsCorrectlyAnalyzer, RH5601UseTabsCorrectlyCodeFixProvider>
{
    #region Tests

    /// <summary>
    /// Verifies that every tab in the description of a region and in the text of an <c>#endregion</c> is reported, whether or not the
    /// region has a description and in a branch the build does not compile as well, and that the fix writes four spaces for each,
    /// under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-004")]
    public async Task SpecExampleTabsInRegionNamesAndLabelsAreDetectedAndFixed(string endOfLine)
    {
        const string source = """
                              class C
                              {
                                  #region Na{|RH5601:→|}me

                                  int _a;

                                  #endregion // Na{|RH5601:→|}me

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
        const string fixedSource = """
                                   class C
                                   {
                                       #region Na    me

                                       int _a;

                                       #endregion // Na    me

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

        await VerifyFixAllInOneIterationWithEndOfLine(ExpandWhitespaceMarkers(source), fixedSource, endOfLine);
    }

    /// <summary>
    /// Verifies that only the tabs next to a token of a directive are reported, not those in a comment, a message, a quoted string,
    /// or text the compiler skips
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-002")]
    public async Task SpecExampleOnlyTabsNextToATokenOfEveryOtherDirectiveAreReported()
    {
        const string testData = """
                                #pragma{|RH5601:→|}warning disable CS0168{|RH5601:→|}// a→b

                                class C
                                {
                                #warning{|RH5601:→|}a→b
                                #line{|RH5601:→|}200{|RH5601:→|}"a→b.cs"
                                    int _a;
                                #pragma{|RH5601:→|}foo→a→// b
                                #pragma warning restore CS0168{|RH5601:→|}
                                }
                                """;

        await VerifyInEveryDocumentationMode(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that no tab in the text of a directive is reported, active and in a branch the build does not compile. A shebang
    /// below the first line carries the two compiler errors it raises also in such a branch
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-002")]
    public async Task SpecExampleTabsInTheTextOfDirectivesAreNotReported()
    {
        const string testData = """
                                #pragma warning disable CS0168 // a→b

                                class C
                                {
                                #warning a→b
                                #pragma checksum "a→b.cs" "{ff1816ec-aa5e-4d10-87f7-6f4963833460}" "ab"
                                #line 200 "a→b.cs" // c→d
                                    int _a;
                                #pragma foo a→b
                                #if NEVER // a→b
                                #error a→b
                                #line bogus→a
                                {|CS9378:#|}{|CS9314:!|}/usr/bin/env→dotnet
                                #:package→Foo
                                #:property A=1→2
                                #endif // a→b
                                }
                                """;

        await VerifyInEveryDocumentationMode(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that a tab in the code around a directive is reported, also behind a directive in front of the same token whose text
    /// holds a tab that is not reported
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-002")]
    public async Task TabsOfTheCodeAroundADirectiveWithATabInItsTextAreReported()
    {
        const string testData = """
                                class C
                                {
                                {|RH5601:→|}#pragma warning disable CS0168 // a→b
                                {|RH5601:→|}// c→d
                                #warning a→b
                                #pragma{|RH5601:→|}warning restore CS0168 // a→b
                                {|RH5601:→|}int{|RH5601:→|}_a;
                                }
                                """;

        await VerifyInEveryDocumentationMode(ExpandWhitespaceMarkers(testData));
    }

    /// <summary>
    /// Verifies that the fix replaces the tabs between the words of a directive and in front of its text, and keeps the tabs in the
    /// text, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-002")]
    [Requirement("RH5601-004")]
    public async Task TheFixKeepsTheTabsInTheTextOfADirective(string endOfLine)
    {
        const string source = """
                              #pragma warning{|RH5601:→|}disable CS1591{|RH5601:→|}// a→b

                              class C
                              {
                              #warning a→b
                              #line 200 "a→b.cs"
                                  int _a;
                              #pragma foo a→b→// c
                              }
                              """;
        const string fixedSource = """
                                   #pragma warning    disable CS1591    // a→b

                                   class C
                                   {
                                   #warning a→b
                                   #line 200 "a→b.cs"
                                       int _a;
                                   #pragma foo a→b→// c
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that only a tab directly behind <c>#:</c> or <c>#!</c> is reported, and that the fix keeps the tabs in the text of
    /// these directives, under LF and CRLF. A shebang below the first line carries the two compiler errors it raises also in a
    /// branch the build does not compile
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-002")]
    [Requirement("RH5601-004")]
    public async Task TheFixReplacesOnlyATabDirectlyBehindTheMarkerOfAFileBasedProgramDirective(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                              {|CS9378:#|}{|CS9314:!|}{|RH5601:→|}/usr/bin/env→dotnet
                              {|CS9378:#|}{|CS9314:!|}/usr/bin/env→dotnet
                              #:{|RH5601:→|}package Foo
                              #:package→Foo
                              #:property A=1→2
                                  int _b;
                              #endif
                                  int _a;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                   {|CS9378:#|}{|CS9314:!|}    /usr/bin/env→dotnet
                                   {|CS9378:#|}{|CS9314:!|}/usr/bin/env→dotnet
                                   #:    package Foo
                                   #:package→Foo
                                   #:property A=1→2
                                       int _b;
                                   #endif
                                       int _a;
                                   }
                                   """;

        await VerifyFixAllInOneIterationWithEndOfLine(ExpandWhitespaceMarkers(source), ExpandWhitespaceMarkers(fixedSource), endOfLine);
    }

    /// <summary>
    /// Verifies that the same holds for the directives at the top of a file-based program, which the build compiles, under LF and CRLF
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-002")]
    public async Task OnlyATabDirectlyBehindTheMarkerIsReportedAtTheTopOfAFileBasedProgram(string endOfLine)
    {
        const string testData = """
                                #!{|RH5601:→|}/usr/bin/env→dotnet
                                #:{|RH5601:→|}package→Foo
                                #:property A=1→2

                                class C;
                                """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(testData), endOfLine),
                     test =>
                     {
                         test.SolutionTransforms.Add((solution,
                                                      projectId) => solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                                                                        ? solution.WithProjectParseOptions(projectId,
                                                                                                           parseOptions.WithFeatures([
                                                                                                                                         new("FileBasedProgram",
                                                                                                                                             "true")
                                                                                                                                     ]))
                                                                        : solution);

                         // The check writes a #pragma in front of the source, but #! has to be the first text of a file
                         test.TestBehaviors |= TestBehaviors.SkipSuppressionCheck;
                     });
    }

    /// <summary>
    /// Verifies the spec example: no tab on the directive lines is reported, whether it stands in front of the <c>#</c>, between
    /// two words, in the name of a region, or at the end, because the disabled text holds an <c>@"</c>
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5601-005")]
    public async Task TabsOnDirectiveLinesInsideAStringOfAnotherBuildAreNotReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = @"
                              #region Na→me
                              →#nullable→enable
                              #endregion // Na→me→
                              ";
                              #endif
                                  int _a;
                              }
                              """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine));
    }

    /// <summary>
    /// Verifies the other side of the spec example: a regular string is no opening, so the tab in the name of the region is
    /// reported and replaced
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-005")]
    public async Task TabInARegionNameOfAnUncompiledBranchBelowARegularStringIsReported(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  string _s = "a";
                                  #region Na{|RH5601:→|}me
                                  #endregion
                              #endif
                                  int _a;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if NEVER
                                       string _s = "a";
                                       #region Na    me
                                       #endregion
                                   #endif
                                       int _a;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine), ConvertEndOfLine(ExpandWhitespaceMarkers(fixedSource), endOfLine));
    }

    /// <summary>
    /// Verifies the spec example: the tab on the <c>#if</c> that opens the branch is reported, and its fix leaves the tab on the
    /// line of the region in the branch as written
    /// </summary>
    /// <param name="endOfLine">Line break of the document</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\n")]
    [DataRow("\r\n")]
    [Requirement("RH5601-001")]
    [Requirement("RH5601-005")]
    [Requirement("SHARED-FIX-003")]
    public async Task TabOnTheDirectiveThatOpensTheUncompiledBranchIsReportedNextToAKeptLine(string endOfLine)
    {
        const string source = """
                              class C
                              {
                              #if{|RH5601:→|}NEVER
                                  string _s = @"a";
                                  #region Na→me
                                  #endregion
                              #endif
                                  int _a;
                              }
                              """;
        const string fixedSource = """
                                   class C
                                   {
                                   #if    NEVER
                                       string _s = @"a";
                                       #region Na→me
                                       #endregion
                                   #endif
                                       int _a;
                                   }
                                   """;

        await Verify(ConvertEndOfLine(ExpandWhitespaceMarkers(source), endOfLine), ConvertEndOfLine(ExpandWhitespaceMarkers(fixedSource), endOfLine));
    }

    /// <summary>
    /// Verifies that the opening of a string in another conditional group silences the tabs on the line of every directive of an
    /// uncompiled branch
    /// </summary>
    /// <param name="directives">The directive lines of the branch, where <c>→</c> marks a tab</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("→#region→Na→me→\n→#endregion→//→Na→me→")]
    [DataRow("→#pragma→warning→disable→X→")]
    [DataRow("→#nullable→enable→")]
    [DataRow("→#define→FOO→")]
    [DataRow("→#if→FOO→\n→#elif→BAR→\n→#else→\n→#endif→")]
    [Requirement("RH5601-005")]
    public async Task TabsOnEveryDirectiveOfAnUncompiledBranchAreNotReportedWithAnOpeningInAnotherBranch(string directives)
    {
        const string source = """
                              class C
                              {
                              #if NEVER
                                  int _b;
                              ⟨directives⟩
                              #endif
                              #if OTHER
                                  string _s = @"C:\temp";
                              #endif
                                  int _a;
                              }
                              """;

        await Verify(ExpandWhitespaceMarkers(source.Replace("\r\n", "\n").Replace("⟨directives⟩", directives)));
    }

    #endregion // Tests

    #region BatchCodeFixTestsBase

    /// <inheritdoc/>
    [TestMethod]
    [Requirement("RH5601-004")]
    public override async Task FixAllCorrectsEveryDiagnostic()
    {
        await base.FixAllCorrectsEveryDiagnostic();
    }

    /// <inheritdoc/>
    protected override FixAllScenario GetFixAllScenario()
    {
        const string source = """
                              #pragma{|#0:→|}warning disable CS0168 // a→b

                              class C
                              {
                                  #region Na{|#1:→|}me

                                  int _a;

                                  #endregion // Na{|#2:→|}me
                              }
                              """;
        const string fixedSource = """
                                   #pragma    warning disable CS0168 // a→b

                                   class C
                                   {
                                       #region Na    me

                                       int _a;

                                       #endregion // Na    me
                                   }
                                   """;

        return new FixAllScenario(ExpandWhitespaceMarkers(source),
                                  ExpandWhitespaceMarkers(fixedSource),
                                  Diagnostics(RH5601UseTabsCorrectlyAnalyzer.DiagnosticId, MessageFormat, 3));
    }

    #endregion // BatchCodeFixTestsBase
}