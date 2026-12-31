using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

namespace Reihitsu.Analyzer.Test.Formatting;

/// <summary>
/// Base class for the tests of the rules that ask for a blank line behind a part of the header of a file or a namespace. The tests are
/// those of the behavior the rules share, and each rule runs all of them on its own element. The tests of a conditional group in the gap
/// are in <see cref="HeaderBlockBlankLineTestsBase{TAnalyzer,TCodeFix}"/>, because such a group belongs to the code behind the gap where
/// the element is the head of a file-scoped namespace
/// </summary>
/// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
/// <typeparam name="TCodeFix">Type of the code fix</typeparam>
public abstract class HeaderElementBlankLineTestsBase<TAnalyzer, TCodeFix> : BatchCodeFixTestsBase<TAnalyzer, TCodeFix>
    where TAnalyzer : DiagnosticAnalyzer, new()
    where TCodeFix : CodeFixProvider, new()
{
    #region Constants

    /// <summary>
    /// Placeholder for the element of the rule in a source
    /// </summary>
    private const string Placeholder = "<E>";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// The text of an element the rule under test checks, on one line
    /// </summary>
    protected abstract string Element { get; }

    /// <summary>
    /// The first line of code that can stand behind the element and takes no documentation comment
    /// </summary>
    protected abstract string UndocumentedNextElement { get; }

    /// <summary>
    /// ID of the rule under test
    /// </summary>
    private static string RuleId => new TAnalyzer().SupportedDiagnostics[0].Id;

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies that exactly the marked diagnostics are reported, whether or not documentation comments are parsed, under LF and CRLF
    /// </summary>
    /// <param name="source">Source with a mark for every expected diagnostic, or without any</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyReported(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            foreach (var documentationMode in new[] { DocumentationMode.Parse, DocumentationMode.None })
            {
                await Verify(ConvertEndOfLine(source, endOfLine),
                             test =>
                             {
                                 test.CompilerDiagnostics = CompilerDiagnostics.None;
                                 test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                          projectId,
                                                                                                                          documentationMode));
                             });
            }
        }
    }

    /// <summary>
    /// Verifies that exactly the marked diagnostics are reported and that one application of the fix gives exactly the expected text,
    /// on which nothing is reported, for a single fix, for the raw text of a single fix, and for Fix All, whether or not documentation
    /// comments are parsed, under LF and CRLF. No reference provides the alias of an extern alias directive, so compiler diagnostics are
    /// not compared
    /// </summary>
    /// <param name="source">Source, with a mark or the placeholder at the one reported element</param>
    /// <param name="fixedSource">Expected source, without marks</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected async Task VerifyFix(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var markedSource = ConvertEndOfLine(MarkElement(source), endOfLine);
            var expectedSource = ConvertEndOfLine(WriteElement(fixedSource), endOfLine);

            foreach (var documentationMode in new[] { DocumentationMode.Parse, DocumentationMode.None })
            {
                await Verify(markedSource,
                             expectedSource,
                             test =>
                             {
                                 test.CompilerDiagnostics = CompilerDiagnostics.None;
                                 test.NumberOfIncrementalIterations = 1;
                                 test.NumberOfFixAllIterations = 1;
                                 test.SolutionTransforms.Add((solution, projectId) => ApplyDocumentationModeToTestProject(solution,
                                                                                                                          projectId,
                                                                                                                          documentationMode));
                             });
            }

            Assert.AreEqual(expectedSource, await ApplyCodeFixAsync(RemoveMarkup(markedSource)).ConfigureAwait(false));
        }
    }

    /// <summary>
    /// Verifies that nothing is reported, whether or not documentation comments are parsed, under LF and CRLF
    /// </summary>
    /// <param name="source">Source with the placeholder at the element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected async Task VerifyNotReported(string source)
    {
        await VerifyReported(WriteElement(source));
    }

    /// <summary>
    /// Verifies that the element is reported, whether or not documentation comments are parsed, and that no fix is offered for it, under
    /// LF and CRLF
    /// </summary>
    /// <param name="source">Source with the placeholder at the element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected async Task VerifyReportedWithoutFix(string source)
    {
        var markedSource = MarkElement(source);

        await VerifyReported(markedSource);

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(markedSource, endOfLine), test => test.CompilerDiagnostics = CompilerDiagnostics.None);
        }
    }

    /// <summary>
    /// Writes the element at the placeholder, marked as reported
    /// </summary>
    /// <param name="source">Source with the placeholder</param>
    /// <returns>The source with the marked element</returns>
    private string MarkElement(string source)
    {
        return source.Replace(Placeholder, $"{{|{RuleId}:{Element}|}}");
    }

    /// <summary>
    /// Writes the element at the placeholder, without a mark
    /// </summary>
    /// <param name="source">Source with the placeholder</param>
    /// <returns>The source with the element</returns>
    private string WriteElement(string source)
    {
        return source.Replace(Placeholder, Element);
    }

    #endregion // Methods

    #region Tests

    /// <summary>
    /// Verifies that the element is reported when the code behind it starts on the next line, and that the fix inserts one empty
    /// line and keeps the spaces and the comment behind the element on its line
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\nclass C;", "<E>\n\nclass C;")]
    [DataRow("<E>   \nclass C;", "<E>   \n\nclass C;")]
    [DataRow("<E> // note\nclass C;", "<E> // note\n\nclass C;")]
    [DataRow("<E> /* note */\nclass C;", "<E> /* note */\n\nclass C;")]
    [DataRow("<E>/* note */\nclass C;", "<E>/* note */\n\nclass C;")]
    [DataRow("<E> /***/\nclass C;", "<E> /***/\n\nclass C;")]
    [DataRow("<E> /* a\n   b */\nclass C;", "<E> /* a\n   b */\n\nclass C;")]
    [DataRow("<E> /* a\nb */ // c\nclass C;", "<E> /* a\nb */ // c\n\nclass C;")]
    [DataRow("<E> /* a\n\nb */\nclass C;", "<E> /* a\n\nb */\n\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-003")]
    [Requirement("SHARED-HEADER-004")]
    public async Task ElementWithoutABlankLineBehindItIsReported(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a comment on its own line directly below the element, also one glued to the code or with a blank line below
    /// it, does not silence the rule, and that the empty line goes above the comment
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n// about C\nclass C;", "<E>\n\n// about C\nclass C;")]
    [DataRow("<E>\n// about C\n\nclass C;", "<E>\n\n// about C\n\nclass C;")]
    [DataRow("<E>\n/* c */\nclass C;", "<E>\n\n/* c */\nclass C;")]
    [DataRow("<E>\n/* c */ class C;", "<E>\n\n/* c */ class C;")]
    [DataRow("<E>\n/// <summary>C</summary>\nclass C;", "<E>\n\n/// <summary>C</summary>\nclass C;")]
    [DataRow("<E>\n/** <summary>C</summary> */\nclass C;", "<E>\n\n/** <summary>C</summary> */\nclass C;")]
    [DataRow("<E>\n/// <summary>C</summary>\n\nclass C;", "<E>\n\n/// <summary>C</summary>\n\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    public async Task CommentBelowTheElementDoesNotSilenceTheRule(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the empty line goes between a comment on the element's line and a comment on the line below it, whatever
    /// delimiters the two have, also when a documentation comment documents the code
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E> // note\n// about C\nclass C;", "<E> // note\n\n// about C\nclass C;")]
    [DataRow("<E> /* note */\n/// <summary>C</summary>\nclass C;", "<E> /* note */\n\n/// <summary>C</summary>\nclass C;")]
    [DataRow("<E> // note\n/** <summary>C</summary> */ class C;", "<E> // note\n\n/** <summary>C</summary> */ class C;")]
    [DataRow("<E> /// n\n// c\n/// <summary>C</summary>\nclass C;", "<E> /// n\n\n// c\n/// <summary>C</summary>\nclass C;")]
    [DataRow("<E> /// n\n/// m\n// c\n/// <summary>C</summary>\nclass C;", "<E> /// n\n/// m\n\n// c\n/// <summary>C</summary>\nclass C;")]
    [DataRow("<E> /** n */\n/* c */\n/// <summary>C</summary>\nclass C;", "<E> /** n */\n\n/* c */\n/// <summary>C</summary>\nclass C;")]
    [DataRow("<E> /// n\n#pragma warning disable CS0169\n/// <summary>C</summary>\nclass C;", "<E> /// n\n\n#pragma warning disable CS0169\n\n/// <summary>C</summary>\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    [Requirement("SHARED-COMMENT-013")]
    public async Task CommentsBehindAndBelowTheElementAreSeparated(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the element is not reported when a blank line stands directly below its line, also one that holds spaces,
    /// several blank lines, and a blank line below a comment on the element's line
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n\nclass C;")]
    [DataRow("<E>\n    \nclass C;")]
    [DataRow("<E>\n\n\nclass C;")]
    [DataRow("<E> // note\n\n// about C\nclass C;")]
    [DataRow("<E>\n\n/// <summary>C</summary>\nclass C;")]
    [DataRow("<E>\n\n/* c */ class C;")]
    [DataRow("<E> /* a\nb */\n\nclass C;")]
    [DataRow("<E>\n\n// c\n\n// d\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    public async Task ElementWithABlankLineBehindItIsNotReported(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that a switching directive below the element gets the empty line in front of it, that the author's blank line
    /// below it is kept and does not stand in, and that a comment below it gets an empty line of its own in the same application
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#pragma warning disable CS0169\nclass C;", "<E>\n\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("<E>\n#pragma warning disable CS0169\n\nclass C;", "<E>\n\n#pragma warning disable CS0169\n\nclass C;")]
    [DataRow("<E>\n#pragma warning disable CS0169\n// about C\nclass C;", "<E>\n\n#pragma warning disable CS0169\n\n// about C\nclass C;")]
    [DataRow("<E>\n\n#pragma warning disable CS0169\n// about C\nclass C;", "<E>\n\n#pragma warning disable CS0169\n\n// about C\nclass C;")]
    [DataRow("<E>\n#pragma warning disable CS0169\n\n// about C\nclass C;", "<E>\n\n#pragma warning disable CS0169\n\n// about C\nclass C;")]
    [DataRow("<E> // note\n#nullable enable\nclass C;", "<E> // note\n\n#nullable enable\nclass C;")]
    [DataRow("<E>\n#warning W\nclass C;", "<E>\n\n#warning W\nclass C;")]
    [DataRow("<E>\n#line 200\nclass C;", "<E>\n\n#line 200\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    public async Task MissingBlankLinesNextToASwitchingDirectiveAreInserted(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that a restoring directive below the element stays with it and gets the empty line below it, and that a blank
    /// line in front of the directive is kept and does not stand in
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#pragma warning restore CS0105\nclass C;", "<E>\n#pragma warning restore CS0105\n\nclass C;")]
    [DataRow("<E>\n\n#pragma warning restore CS0105\nclass C;", "<E>\n\n#pragma warning restore CS0105\n\nclass C;")]
    [DataRow("<E>\n#pragma warning restore CS0105\n// about C\nclass C;", "<E>\n#pragma warning restore CS0105\n\n// about C\nclass C;")]
    [DataRow("<E>\n#pragma warning restore CS0105\n#pragma warning disable CS0169\nclass C;", "<E>\n#pragma warning restore CS0105\n\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("<E>\n#nullable restore\nclass C;", "<E>\n#nullable restore\n\nclass C;")]
    [DataRow("<E>\n#line default\nclass C;", "<E>\n#line default\n\nclass C;")]
    [DataRow("<E>\n\n// c\n#pragma warning restore CS0105\n// d\nclass C;", "<E>\n\n// c\n#pragma warning restore CS0105\n\n// d\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    public async Task MissingBlankLineBelowARestoringDirectiveIsInserted(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the element is not reported when the blank lines stand where the formatter writes them: in front of a
    /// switching directive, below a restoring one, and nowhere below a comment that introduces a directive and the code together
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("<E>\n\n#pragma warning disable CS0169\n\nclass C;")]
    [DataRow("<E>\n\n#pragma warning disable CS0169\n\n// about C\nclass C;")]
    [DataRow("<E>\n#pragma warning restore CS0105\n\nclass C;")]
    [DataRow("<E>\n#pragma warning restore CS0105\n\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("<E>\n\n// c\n#pragma warning restore CS0105\nclass C;")]
    [DataRow("<E>\n\n// c\n#pragma warning disable CS0169\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    public async Task DirectiveWithItsBlankLinesIsNotReported(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that a region directive directly below the element, or below a restoring directive that stays with it, gets the
    /// empty line above it, also when a blank line stands higher in the gap
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#region R\n\nclass C;\n\n#endregion // R", "<E>\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("#region Usings\n\n<E>\n#endregion // Usings\n\nclass C;", "#region Usings\n\n<E>\n\n#endregion // Usings\n\nclass C;")]
    [DataRow("<E> // note\n#region R\n\nclass C;\n\n#endregion // R", "<E> // note\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("<E>\n#pragma warning restore CS0105\n#region R\n\nclass C;\n\n#endregion // R", "<E>\n#pragma warning restore CS0105\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("<E>\n\n#pragma warning restore CS0105\n#region R\n\nclass C;\n\n#endregion // R", "<E>\n\n#pragma warning restore CS0105\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("#region Usings\n\n<E>\n#pragma warning restore CS0105\n#endregion // Usings\n\nclass C;", "#region Usings\n\n<E>\n#pragma warning restore CS0105\n\n#endregion // Usings\n\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    public async Task MissingBlankLineAboveARegionDirectiveIsInserted(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the fix leaves out the blank line that only a region directive in the gap needs: the one below it, and the
    /// one between it and a comment, a switching directive, or another region directive above it
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#region R\nclass C;\n\n#endregion // R", "<E>\n\n#region R\nclass C;\n\n#endregion // R")]
    [DataRow("<E>\n// about C\n#region R\n\nclass C;\n\n#endregion // R", "<E>\n\n// about C\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("<E>\n#pragma warning disable CS0169\n#region R\n\nclass C;\n\n#endregion // R", "<E>\n\n#pragma warning disable CS0169\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("<E>\n#region Q\n#region R\n\nclass C;\n\n#endregion // R\n\n#endregion // Q", "<E>\n\n#region Q\n#region R\n\nclass C;\n\n#endregion // R\n\n#endregion // Q")]
    [DataRow("<E>\n\n#region R\n\n#pragma warning restore CS0105\nclass C;\n\n#endregion // R", "<E>\n\n#region R\n\n#pragma warning restore CS0105\n\nclass C;\n\n#endregion // R")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    public async Task BlankLineThatOnlyARegionDirectiveNeedsIsNotInserted(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the element is not reported when only a region directive in the gap misses a blank line: below it, or above
    /// it where a comment, a switching directive, or another region directive stands directly above it
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n\n#region R\nclass C;\n\n#endregion // R")]
    [DataRow("<E>\n\n// about C\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("#region Usings\n\n<E>\n\n#endregion // Usings\nclass C;")]
    [DataRow("<E>\n\n#pragma warning disable CS0169\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("<E>\n\n#region Q\n#region R\n\nclass C;\n\n#endregion // R\n\n#endregion // Q")]
    [DataRow("<E>\n\n#region R\n#pragma warning disable CS0169\nclass C;\n\n#endregion // R")]
    [DataRow("<E>\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("<E>\n#pragma warning restore CS0105\n\n#region R\n\nclass C;\n\n#endregion // R")]
    [Requirement("SHARED-HEADER-001")]
    public async Task MissingBlankLineThatOnlyARegionDirectiveNeedsIsNotReported(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that the empty line goes in front of the <c>#if</c> when the build compiles the code inside the group, so that
    /// code ends the gap
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#if !NEVER\nclass C;\n#endif", "<E>\n\n#if !NEVER\nclass C;\n#endif")]
    [DataRow("<E>\n#if !NEVER\n\nclass C;\n#endif", "<E>\n\n#if !NEVER\n\nclass C;\n#endif")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    public async Task CodeInsideAnActiveGroupGetsTheBlankLineInFrontOfTheGroup(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the empty line goes behind the <c>#endif</c> when the element is the last code of an active branch,
    /// whichever directives of the group stand in the gap
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("#if NEVER\nusing System.Text;\n#else\n<E>\n#endif\nclass C;", "#if NEVER\nusing System.Text;\n#else\n<E>\n#endif\n\nclass C;")]
    [DataRow("#if !NEVER\n<E>\n#endif\nclass C;", "#if !NEVER\n<E>\n#endif\n\nclass C;")]
    [DataRow("#if !NEVER\n<E>\n#else\nusing System.Text;\n#endif\nclass C;", "#if !NEVER\n<E>\n#else\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("#if !NEVER\n<E>\n#elif OTHER\nusing System.Text;\n#endif\nclass C;", "#if !NEVER\n<E>\n#elif OTHER\nusing System.Text;\n#endif\n\nclass C;")]
    [DataRow("#if !NEVER\n<E>\n\n#endif\nclass C;", "#if !NEVER\n<E>\n\n#endif\n\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    public async Task ElementInsideAnActiveBranchGetsTheBlankLineBehindTheEndIf(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the element is not reported when no line break stands between it and the code behind it, with a space,
    /// nothing, or a comment between the two
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E> class C;")]
    [DataRow("<E>class C;")]
    [DataRow("<E> /* c */ class C;")]
    [DataRow("<E> /** c */ class C;")]
    [DataRow("<E> /* c */ /* d */ class C;")]
    [Requirement("SHARED-HEADER-002")]
    public async Task CodeOnTheElementsLineIsNotReported(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that the element is reported, and no fix is offered, when the code starts on the last line of a comment that
    /// starts on the element's line
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E> /* a\nb */ class C;")]
    [DataRow("<E> /* a\n\nb */ class C;")]
    [DataRow("<E> /** a\nb */ class C;")]
    [DataRow("<E> /* a\nb */ /* c */ class C;")]
    [Requirement("SHARED-HEADER-002")]
    [Requirement("SHARED-HEADER-007")]
    public async Task CodeBehindACommentThatSpansLinesIsReportedWithoutAFix(string source)
    {
        await VerifyReportedWithoutFix(source);
    }

    /// <summary>
    /// Verifies that the fix is offered, with the empty line above the comment, when a comment that spans lines starts on a line
    /// of its own, also with the code on its last line
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n/* a\nb */ class C;", "<E>\n\n/* a\nb */ class C;")]
    [DataRow("<E>\n/* a\n\nb */\nclass C;", "<E>\n\n/* a\n\nb */\nclass C;")]
    [Requirement("SHARED-HEADER-007")]
    [Requirement("SHARED-HEADER-004")]
    public async Task CommentThatSpansLinesOnItsOwnLineKeepsTheFix(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the element is not reported when only the end of the file follows it, whatever the gap holds
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>")]
    [DataRow("<E>\n")]
    [DataRow("<E> // note\n")]
    [DataRow("<E>\n// c")]
    [DataRow("<E>\n#pragma warning disable CS0169")]
    [DataRow("<E>\n#if NEVER\nusing System.Text;\n#endif")]
    [Requirement("SHARED-HEADER-001")]
    public async Task ElementAtTheEndOfItsScopeIsNotReported(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that the element is not reported when the compiler reports a syntax error between it and the next element:
    /// skipped text or an invalid directive
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n}\nclass C;")]
    [DataRow("<E> )\nclass C;")]
    [DataRow("<E>\n#endregion\nclass C;")]
    [DataRow("<E>\n#endif\nclass C;")]
    [DataRow("<E>\n#error E\nclass C;")]
    [DataRow("<E>\n#pragma warning disable CS0169\n#error E\nclass C;")]
    [DataRow("<E>\n#unknown\nclass C;")]
    [Requirement("SHARED-HEADER-006")]
    public async Task SyntaxErrorBehindTheElementSilencesTheRule(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that the element is not reported when a syntax error stands between it and the next element and the code behind that
    /// error, on one line with the next element, is an error too
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#error E\nusing class C;")]
    [DataRow("<E>\n}\nusing class C;")]
    [DataRow("<E>\n#endregion\nusing class C;")]
    [DataRow("<E>\n#unknown\nusing class C;")]
    [DataRow("<E>\n#error E\nusing namespace M;")]
    [DataRow("<E>\n}\nusing namespace M;")]
    [Requirement("SHARED-HEADER-006")]
    public async Task SyntaxErrorBehindTheElementInFrontOfAnotherOneSilencesTheRule(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that the element is reported, and its fix is offered, when a syntax error stands anywhere but in the element and
    /// the gap behind it: in the code behind the gap, in front of the element, or in a directive of an inactive branch
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\nclass C\n{\n    int x\n}", "<E>\n\nclass C\n{\n    int x\n}")]
    [DataRow("<E>\nclass\n{\n}", "<E>\n\nclass\n{\n}")]
    [DataRow("<E>\nclass C;\n}", "<E>\n\nclass C;\n}")]
    [DataRow("#error E\n<E>\nclass C;", "#error E\n<E>\n\nclass C;")]
    [DataRow("#endregion\n<E>\nclass C;", "#endregion\n<E>\n\nclass C;")]
    [DataRow("<E>\nclass C;\n#error E", "<E>\n\nclass C;\n#error E")]
    [DataRow("}\n<E>\nclass C;", "}\n<E>\n\nclass C;")]
    [DataRow("} <E>\nclass C;", "} <E>\n\nclass C;")]
    [DataRow("<E>\n[\nclass C;", "<E>\n\n[\nclass C;")]
    [DataRow("<E>\nclass C\n{\n    )\n}", "<E>\n\nclass C\n{\n    )\n}")]
    [Requirement("SHARED-HEADER-006")]
    [Requirement("SHARED-HEADER-004")]
    public async Task SyntaxErrorElsewhereChangesNothing(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the element is reported, and its fix is offered, when the next element misses a part at its start or its end: the
    /// compiler can place that error directly behind the element of the rule, but the error is about the next element
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\nwhere\nasync\n: x\nclass C;", "<E>\n\nwhere\nasync\n: x\nclass C;")]
    [DataRow("<E>\n[ \"a\"\nclass C;", "<E>\n\n[ \"a\"\nclass C;")]
    [Requirement("SHARED-HEADER-006")]
    [Requirement("SHARED-HEADER-004")]
    public async Task SyntaxErrorOfTheNextElementPlacedBehindTheElementChangesNothing(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the element is reported, and its fix is offered, when the next element starts with <c>partial</c> and the parser reads
    /// it as a part of that element, whether or not the element holds a syntax error
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\npartial x;", "<E>\n\npartial x;")]
    [DataRow("<E>\npartial void M();", "<E>\n\npartial void M();")]
    [DataRow("<E>\npartial class C;", "<E>\n\npartial class C;")]
    [DataRow("<E>\npartial const int X = 1;", "<E>\n\npartial const int X = 1;")]
    [Requirement("SHARED-HEADER-006")]
    [Requirement("SHARED-HEADER-004")]
    public async Task PartialAtTheStartOfTheNextElementChangesNothing(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies that the element is not reported when the gap behind it holds text the parser skips and the compiler reports only a
    /// warning there, whether the text stands on its own line or on the line of the next element
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#pragma foo\n)\nclass C;")]
    [DataRow("<E>\n#pragma foo\n) class C;")]
    [DataRow("<E>\n#warning W\n)\nclass C;")]
    [Requirement("SHARED-HEADER-006")]
    public async Task SkippedTextWithoutASyntaxErrorSilencesTheRule(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that the element is not reported either when a blank line or a comment stands in the gap next to text the parser skips
    /// and the compiler reports only a warning there
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#pragma foo\n) /* a */ class C;")]
    [DataRow("<E> // note\n#pragma foo\n)\nclass C;")]
    [DataRow("<E>\n\n#pragma foo\n)\nclass C;")]
    [DataRow("<E>\n// note\n#pragma foo\n)\nclass C;")]
    [DataRow("<E>\n#pragma foo\n)\n// about C\nclass C;")]
    [DataRow("<E>\n#pragma foo\n)\n/// <summary>C</summary>\nclass C;")]
    [Requirement("SHARED-HEADER-006")]
    public async Task SkippedTextWithABlankLineOrACommentInTheGapSilencesTheRule(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that the element is not reported either when another directive stands in the gap above, below, or around text the parser
    /// skips and the compiler reports only a warning there
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#pragma warning restore CS0105\n#pragma foo\n)\nclass C;")]
    [DataRow("<E>\n#pragma foo\n)\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("<E>\n#if NEVER\n#endif\n#pragma foo\n)\nclass C;")]
    [DataRow("<E>\n#if !NEVER\n#pragma foo\n)\n#endif\nclass C;")]
    [DataRow("<E>\n#pragma foo\n)\n#region R\n\nclass C;\n\n#endregion // R")]
    [Requirement("SHARED-HEADER-006")]
    public async Task SkippedTextWithAnotherDirectiveInTheGapSilencesTheRule(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that the element is reported, and its fix is offered, when the text next to it is not text the parser skips in the gap:
    /// the unknown words of a directive, or a malformed reference inside a documentation comment
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <param name="fixedSource">Expected source, with the same placeholder</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E>\n#pragma foo\nclass C;", "<E>\n\n#pragma foo\nclass C;")]
    [DataRow("<E>\n/// <summary>\n/// <see cref=\"A B\"/>\n/// </summary>\nclass C;", "<E>\n\n/// <summary>\n/// <see cref=\"A B\"/>\n/// </summary>\nclass C;")]
    [Requirement("SHARED-HEADER-006")]
    [Requirement("SHARED-HEADER-004")]
    public async Task TextOfADirectiveOrACommentIsNotSkippedText(string source, string fixedSource)
    {
        await VerifyFix(source, fixedSource);
    }

    /// <summary>
    /// Verifies the spec example: text the parser skips behind the next element, in another gap of the file, does not keep the element from being
    /// reported and fixed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-HEADER-006")]
    [Requirement("SHARED-HEADER-004")]
    public async Task SpecExampleSkippedTextInAnotherGapChangesNothing()
    {
        await VerifyFix("<E>\nclass C;\n#pragma foo\n)", "<E>\n\nclass C;\n#pragma foo\n)");
    }

    /// <summary>
    /// Verifies that the element is reported, and no fix is offered, when documentation of the code behind the gap starts on the
    /// element's line and the gap holds no blank line; an empty line inside a comment or inside disabled text is none
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E> /// <summary>C</summary>\nclass C;")]
    [DataRow("<E> /** <summary>C</summary> */\nclass C;")]
    [DataRow("<E> /// <summary>\n/// C\n/// </summary>\nclass C;")]
    [DataRow("<E> /** n */\n/// <summary>C</summary>\nclass C;")]
    [DataRow("<E> /// <summary>C</summary>\n#pragma warning disable CS0169\nclass C;")]
    [DataRow("<E> /// <summary>C</summary>\n// note\nclass C;")]
    [DataRow("<E> /// <summary>C</summary>\n/* a\n\nb */\nclass C;")]
    [DataRow("<E> /// <summary>C</summary>\n#if NEVER\n\n#endif\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-005")]
    [Requirement("SHARED-BLANK-001")]
    public async Task DocumentationBehindTheElementWithoutABlankLineIsReportedWithoutAFix(string source)
    {
        await VerifyReportedWithoutFix(source);
    }

    /// <summary>
    /// Verifies that the element is not reported when documentation of the code behind the gap starts on the element's line and a
    /// blank line stands anywhere in the gap
    /// </summary>
    /// <param name="source">Source with a placeholder for the element of the rule</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("<E> /// <summary>C</summary>\n\nclass C;")]
    [DataRow("<E> /** <summary>C</summary> */\n\nclass C;")]
    [DataRow("<E> /// <summary>C</summary>\n#pragma warning restore CS0105\n\nclass C;")]
    [DataRow("<E> /// <summary>C</summary>\n#pragma warning disable CS0169\n\nclass C;")]
    [DataRow("<E> /// <summary>C</summary>\n// note\n\nclass C;")]
    [DataRow("<E> /// <summary>C</summary>\n#region R\n\nclass C;\n\n#endregion // R")]
    [DataRow("<E> /// <summary>C</summary>\n\n#pragma warning restore CS0105\nclass C;")]
    [DataRow("<E> /// <summary>C</summary>\n#if NEVER\nusing System.Text;\n#endif\n\nclass C;")]
    [Requirement("SHARED-HEADER-001")]
    public async Task DocumentationBehindTheElementWithABlankLineIsNotReported(string source)
    {
        await VerifyNotReported(source);
    }

    /// <summary>
    /// Verifies that a <c>///</c> or <c>/** */</c> comment on the element's line belongs to that line, with the later lines of a
    /// <c>///</c> comment, when the code behind the gap takes no documentation: the empty line goes below it
    /// </summary>
    /// <param name="comment">Comment behind the element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow(" /// a")]
    [DataRow(" /// a\n/// b")]
    [DataRow(" /// a\n    /// b\n/// c")]
    [DataRow(" /** a */")]
    [DataRow(" /** a\n    b */")]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-HEADER-004")]
    [Requirement("SHARED-COMMENT-013")]
    public async Task CommentThatDocumentsNothingStaysOnTheElementsLineWithItsLaterLines(string comment)
    {
        await VerifyFix($"<E>{comment}\n{UndocumentedNextElement}\n\nclass C;", $"<E>{comment}\n\n{UndocumentedNextElement}\n\nclass C;");
    }

    /// <summary>
    /// Verifies that a blank line below the last line of a <c>///</c> comment that starts on the element's line keeps the element
    /// unreported, whether or not documentation comments are parsed
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [Requirement("SHARED-HEADER-001")]
    [Requirement("SHARED-COMMENT-013")]
    public async Task BlankLineBelowEveryLineOfTheCommentBehindTheElementCounts()
    {
        await VerifyNotReported($"<E> /// a\n/// b\n\n{UndocumentedNextElement}\n\nclass C;");
    }

    /// <summary>
    /// Verifies that the fix writes the line ending the document uses, also when the line of the element ends with another one,
    /// which stays as it is
    /// </summary>
    /// <param name="endOfLine">Line ending of the document</param>
    /// <param name="otherEndOfLine">Line ending of the line of the element</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("\r\n", "\n")]
    [DataRow("\n", "\r\n")]
    [Requirement("SHARED-HEADER-004")]
    [Requirement("SHARED-FIX-008")]
    public async Task InsertedLineBreakIsTheLineEndingOfTheDocument(string endOfLine, string otherEndOfLine)
    {
        var source = WriteMarkedEndOfLines(WriteElement("// a\n// b\n<E>¶\nclass C\n{\n}\n"), endOfLine, otherEndOfLine);
        var expected = WriteMarkedEndOfLines(WriteElement("// a\n// b\n<E>¶\n\nclass C\n{\n}\n"), endOfLine, otherEndOfLine);

        Assert.AreEqual(expected, await ApplyCodeFixAsync(source).ConfigureAwait(false));
    }

    #endregion // Tests
}