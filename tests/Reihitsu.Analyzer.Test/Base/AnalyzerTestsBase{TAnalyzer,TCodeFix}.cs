using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Verifiers;
using Reihitsu.Formatter;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Verifying analyzer and code fixers.
/// <para>
/// Test classes do not derive from this base directly. They derive from
/// <see cref="BatchCodeFixTestsBase{TAnalyzer, TCodeFix}"/> when the code fix supports Fix All, and from
/// <see cref="SingleCodeFixTestsBase{TAnalyzer, TCodeFix}"/> when it deliberately does not, so the Fix All
/// coverage of a code fix is decided in code instead of being left to whoever writes the next test
/// </para>
/// </summary>
/// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
/// <typeparam name="TCodeFix">Type of the code fixer</typeparam>
public abstract class AnalyzerTestsBase<TAnalyzer, TCodeFix> : AnalyzerTestsBase<TAnalyzer>
    where TAnalyzer : DiagnosticAnalyzer, new()
    where TCodeFix : CodeFixProvider, new()
{
    #region Methods

    /// <summary>
    /// Verifies the analyzer provides diagnostics which, in combination with the code fix, produce the expected
    /// fixed code
    /// </summary>
    /// <param name="source">The source text to test, which may include markup syntax</param>
    /// <param name="fixedSource">The expected fixed source text. Any remaining diagnostics are defined in markup</param>
    /// <param name="expected">The expected diagnostics. These diagnostics are in addition to any diagnostics defined in markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task Verify(string source, string fixedSource, params DiagnosticResult[] expected)
    {
        await Verify(source, fixedSource, null, expected);
    }

    /// <summary>
    /// Verifies the analyzer provides diagnostics which, in combination with the code fix, produce the expected
    /// fixed code
    /// </summary>
    /// <param name="source">The source text to test, which may include markup syntax</param>
    /// <param name="fixedSource">The expected fixed source text. Any remaining diagnostics are defined in markup</param>
    /// <param name="onConfigure">Additional configuration of the test</param>
    /// <param name="expected">The expected diagnostics. These diagnostics are in addition to any diagnostics defined in markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task Verify(string source,
                                       string fixedSource,
                                       Action<CSharpCodeFixVerifierTest<TAnalyzer, TCodeFix>> onConfigure,
                                       params DiagnosticResult[] expected)
    {
        var test = new CSharpCodeFixVerifierTest<TAnalyzer, TCodeFix>
                   {
                       TestCode = source,
                       FixedCode = fixedSource,
                       ReferenceAssemblies = TestReferenceAssemblies.Value
                   };

        test.ExpectedDiagnostics.AddRange(expected);

        onConfigure?.Invoke(test);

        await test.RunAsync(CancellationToken.None);
    }

    /// <summary>
    /// Normalizes the line endings of the provided text to CRLF, irrespective of how the source file is stored.
    /// This is used by end-of-line regression tests so the document's predominant line ending is CRLF on every
    /// platform, even where <see cref="System.Environment.NewLine"/> is LF
    /// </summary>
    /// <param name="text">Text to normalize</param>
    /// <returns>The text with CRLF line endings</returns>
    protected static string NormalizeToCarriageReturnLineFeed(string text)
    {
        return text.Replace("\r\n", "\n").Replace("\n", "\r\n");
    }

    /// <summary>
    /// Writes every line break of the provided text as <paramref name="endOfLine"/>, irrespective of how the source file
    /// is stored, so a test can build an LF, a CRLF, or a lone carriage return document from one text
    /// </summary>
    /// <param name="text">Text to convert</param>
    /// <param name="endOfLine">Line break to write</param>
    /// <returns>The text with every line break written as <paramref name="endOfLine"/></returns>
    protected static string ConvertEndOfLine(string text, string endOfLine)
    {
        return text.Replace("\r\n", "\n").Replace("\n", endOfLine);
    }

    /// <summary>
    /// Writes the line break of every line that ends in the marker <c>¶</c> as <paramref name="markedEndOfLine"/>, without
    /// the marker, and every other line break as <paramref name="endOfLine"/>, so a test can build a document with mixed
    /// line endings
    /// </summary>
    /// <param name="text">Text to convert, with a marker at the end of at least one line</param>
    /// <param name="endOfLine">Line break of the lines without a marker</param>
    /// <param name="markedEndOfLine">Line break of the lines with a marker</param>
    /// <returns>The text with both line breaks written</returns>
    protected static string WriteMarkedEndOfLines(string text, string endOfLine, string markedEndOfLine)
    {
        Assert.Contains("¶", text, "The text must mark at least one line.");

        return text.Replace("\r\n", "\n")
                   .Replace("¶\n", "¶")
                   .Replace("\n", endOfLine)
                   .Replace("¶", markedEndOfLine);
    }

    /// <summary>
    /// Removes the diagnostic markup from the provided source text
    /// </summary>
    /// <param name="source">Source text with markup</param>
    /// <returns>The source text without markup</returns>
    protected static string RemoveMarkup(string source)
    {
        TestFileMarkupParser.GetSpans(source, out var plainSource, out ImmutableDictionary<string, ImmutableArray<TextSpan>> _);

        return plainSource;
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the result of the code fix with every line break of both texts
    /// written as <paramref name="endOfLine"/>, and asserts that the fix applied to the source without markup returns
    /// exactly the expected text, line endings included
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, with markup only for the compiler errors it still raises</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyCodeFixWithEndOfLine(string source, string fixedSource, string endOfLine)
    {
        var sourceWithEndOfLine = source.Replace("\r\n", "\n").Replace("\n", endOfLine);
        var fixedSourceWithEndOfLine = fixedSource.Replace("\r\n", "\n").Replace("\n", endOfLine);

        await VerifyExactCodeFix(sourceWithEndOfLine, fixedSourceWithEndOfLine);
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the result of the code fix with both texts as given, and asserts
    /// that the fix applied to the source without markup returns exactly the expected text, line endings included
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, with markup only for the compiler errors it still raises</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyExactCodeFix(string source, string fixedSource)
    {
        await Verify(source, fixedSource);

        TestFileMarkupParser.GetSpans(source, out var plainSource, out ImmutableDictionary<string, ImmutableArray<TextSpan>> _);

        Assert.AreEqual(RemoveMarkup(fixedSource), await ApplyCodeFixAsync(plainSource).ConfigureAwait(false));
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and the result of the code fix with every line break of both texts
    /// written as <paramref name="endOfLine"/>, and asserts that applying the fix once per marked diagnostic, each time to
    /// the raw result of the previous fix, returns exactly the expected text, line endings included. Used where the source
    /// marks several diagnostics, which a single fix cannot all remove
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, with markup only for the compiler errors it still raises</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <param name="onConfigure">Additional configuration of the markup-based verification, such as the number of Fix All iterations it expects</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyEachCodeFixWithEndOfLine(string source,
                                                               string fixedSource,
                                                               string endOfLine,
                                                               Action<CSharpCodeFixVerifierTest<TAnalyzer, TCodeFix>> onConfigure = null)
    {
        var sourceWithEndOfLine = source.Replace("\r\n", "\n").Replace("\n", endOfLine);
        var fixedSourceWithEndOfLine = fixedSource.Replace("\r\n", "\n").Replace("\n", endOfLine);

        await Verify(sourceWithEndOfLine, fixedSourceWithEndOfLine, onConfigure);

        TestFileMarkupParser.GetSpans(sourceWithEndOfLine, out var currentSource, out ImmutableDictionary<string, ImmutableArray<TextSpan>> spans);

        // Markup for a compiler error names no diagnostic the fix corrects
        var diagnosticCount = spans.Where(item => item.Key.StartsWith("CS", StringComparison.Ordinal) == false)
                                   .Sum(item => item.Value.Length);

        Assert.IsGreaterThan(1, diagnosticCount, "The source must mark several diagnostics; use VerifyCodeFixWithEndOfLine for one.");

        for (var fixIndex = 0; fixIndex < diagnosticCount; fixIndex++)
        {
            currentSource = await ApplyCodeFixAsync(currentSource).ConfigureAwait(false);

            var otherLineBreaks = currentSource.Replace(endOfLine, string.Empty);

            Assert.IsFalse(otherLineBreaks.Contains('\r') || otherLineBreaks.Contains('\n'),
                           $"Fix {fixIndex + 1} must keep the line ending of the document.");
        }

        Assert.AreEqual(RemoveMarkup(fixedSourceWithEndOfLine), currentSource);
    }

    /// <summary>
    /// Verifies that one Fix All application corrects every diagnostic marked in the source in a single iteration, in the
    /// document, the project, and the solution, and that its result is the result of applying the single fixes one after
    /// another (SHARED-FIX-002), with every line break of both texts written as <paramref name="endOfLine"/>. The single
    /// fixes are also applied to the raw text, so the line ending of every intermediate result is checked
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic, of which there are several</param>
    /// <param name="fixedSource">The expected fixed source text, with markup only for the compiler errors it still raises</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyFixAllInOneIterationWithEndOfLine(string source, string fixedSource, string endOfLine)
    {
        await VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine, test => test.NumberOfFixAllIterations = 1);
    }

    /// <summary>
    /// Verifies the same as <see cref="VerifyFixAllInOneIterationWithEndOfLine(string, string, string)"/> for a source in
    /// which the fix of one diagnostic also corrects another one, such as the diagnostic of an element inside the removed
    /// one, so that fewer single fixes than diagnostics give the expected text. The single fixes are also applied to the raw
    /// text, which is compared only after the last of them; the line endings of the results in between are not checked
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic, of which there are several</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <param name="singleFixCount">Number of single fixes, applied one after another in document order, that give the expected text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyFixAllInOneIterationWithEndOfLine(string source, string fixedSource, string endOfLine, int singleFixCount)
    {
        var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);
        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);

        await Verify(sourceWithEndOfLine,
                     fixedSourceWithEndOfLine,
                     test =>
                     {
                         test.NumberOfIncrementalIterations = singleFixCount;
                         test.NumberOfFixAllIterations = 1;
                     });

        var currentSource = RemoveMarkup(sourceWithEndOfLine);

        for (var fixIndex = 0; fixIndex < singleFixCount; fixIndex++)
        {
            currentSource = await ApplyCodeFixAsync(currentSource).ConfigureAwait(false);
        }

        Assert.AreEqual(fixedSourceWithEndOfLine, currentSource);
    }

    /// <summary>
    /// Verifies that one Fix All application, in the document, the project, and the solution, and the single fixes applied one
    /// after another give the same text for a source in which the fix of at least one diagnostic is withheld, and that the
    /// result still reports exactly the diagnostics marked in it, for which no fix is offered. The single fixes are also
    /// applied to the raw text
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, with markup for every diagnostic that stays</param>
    /// <param name="endOfLine">Line break of both texts</param>
    /// <param name="singleFixCount">Number of single fixes, applied one after another in document order, that give the expected text</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine(string source,
                                                                                  string fixedSource,
                                                                                  string endOfLine,
                                                                                  int singleFixCount)
    {
        var sourceWithEndOfLine = ConvertEndOfLine(source, endOfLine);
        var fixedSourceWithEndOfLine = ConvertEndOfLine(fixedSource, endOfLine);

        await Verify(sourceWithEndOfLine,
                     fixedSourceWithEndOfLine,
                     test =>
                     {
                         test.FixedState.MarkupHandling = MarkupMode.Allow;
                         test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                         test.NumberOfIncrementalIterations = singleFixCount;
                         test.NumberOfFixAllIterations = 1;
                     });

        var currentSource = RemoveMarkup(sourceWithEndOfLine);

        for (var fixIndex = 0; fixIndex < singleFixCount; fixIndex++)
        {
            currentSource = await ApplyCodeFixAsync(currentSource).ConfigureAwait(false);
        }

        Assert.AreEqual(RemoveMarkup(fixedSourceWithEndOfLine), currentSource);
        Assert.IsNull(await TryApplyCodeFixAsync(currentSource).ConfigureAwait(false), "No fix may be offered on the result.");
    }

    /// <summary>
    /// Verifies the sources that repeated applications of the code fix give, one after another: each source reports exactly
    /// the diagnostics marked in it, and both one single fix and one Fix All application, in the document, the project, and
    /// the solution, turn it into the next one. Used where the fix of a further diagnostic is offered only on the result of
    /// an earlier fix. The single fix is also applied to the raw text, so the line endings of each result are checked
    /// </summary>
    /// <param name="sources">The starting code and the code after each application, with markup for every expected diagnostic</param>
    /// <param name="endOfLine">Line break of every source</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyEachFixAllApplicationWithEndOfLine(IReadOnlyList<string> sources, string endOfLine)
    {
        Assert.IsGreaterThan(1, sources.Count, "The starting code and at least one result are needed.");

        for (var index = 1; index < sources.Count; index++)
        {
            var source = ConvertEndOfLine(sources[index - 1], endOfLine);
            var fixedSource = ConvertEndOfLine(sources[index], endOfLine);

            await Verify(source,
                         fixedSource,
                         test =>
                         {
                             // The diagnostics whose fix is not offered yet stay and are marked in the expected source
                             test.FixedState.MarkupHandling = MarkupMode.Allow;
                             test.BatchFixedState.MarkupHandling = MarkupMode.Allow;
                             test.CodeFixTestBehaviors = CodeFixTestBehaviors.FixOne;
                             test.NumberOfIncrementalIterations = 1;
                             test.NumberOfFixAllIterations = 1;
                         });

            Assert.AreEqual(RemoveMarkup(fixedSource), await ApplyCodeFixAsync(RemoveMarkup(source)).ConfigureAwait(false), $"Application {index}.");
        }
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and that the single fixes, applied one after another, and one Fix All
    /// application give the expected text in every documentation mode, under LF and CRLF
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyCodeFixInEveryDocumentationMode(string source, string fixedSource)
    {
        TestFileMarkupParser.GetSpans(source, out _, out ImmutableDictionary<string, ImmutableArray<TextSpan>> spans);

        var isSingleDiagnostic = spans.Values.Sum(item => item.Length) == 1;

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            if (isSingleDiagnostic)
            {
                await VerifyCodeFixWithEndOfLine(source, fixedSource, endOfLine);
            }
            else
            {
                await VerifyFixAllInOneIterationWithEndOfLine(source, fixedSource, endOfLine);
            }

            await Verify(ConvertEndOfLine(source, endOfLine),
                         ConvertEndOfLine(fixedSource, endOfLine),
                         test =>
                         {
                             test.NumberOfFixAllIterations = 1;
                             test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject);
                         });
        }
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source, and that no code fix is offered for any of them where documentation comments are
    /// parsed, under LF and CRLF
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic, of which there is at least one</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(string source)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), DocumentationMode.Parse);
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), DocumentationMode.Diagnose);
        }
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source, and that no code fix is offered for any of them, neither where documentation comments
    /// are parsed nor where they are not, nor for the same code with <c>//</c> and <c>/* */</c> comments, under LF and CRLF
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic, of which there is at least one</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyNoCodeFixIsOfferedInEveryDocumentationMode(string source)
    {
        await VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed(source);

        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(source, endOfLine), DocumentationMode.None);
            await VerifyNoCodeFixIsOffered(ConvertEndOfLine(ConvertToOrdinaryComments(source), endOfLine), DocumentationMode.Parse);
        }
    }

    /// <summary>
    /// Verifies the diagnostics marked in the source and that the single fixes, applied one after another, and one Fix All application
    /// give the expected text where documentation comments are not parsed, and that the same code with <c>//</c> and <c>/* */</c>
    /// comments gets the same result, under LF and CRLF
    /// </summary>
    /// <param name="source">The source text with markup for every expected diagnostic</param>
    /// <param name="fixedSource">The expected fixed source text, without markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyCodeFixWhereDocumentationIsNotParsed(string source, string fixedSource)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            await Verify(ConvertEndOfLine(source, endOfLine),
                         ConvertEndOfLine(fixedSource, endOfLine),
                         test =>
                         {
                             test.NumberOfFixAllIterations = 1;
                             test.SolutionTransforms.Add(ApplyDocumentationModeNoneToTestProject);
                         });

            await Verify(ConvertEndOfLine(ConvertToOrdinaryComments(source), endOfLine),
                         ConvertEndOfLine(ConvertToOrdinaryComments(fixedSource), endOfLine),
                         test => test.NumberOfFixAllIterations = 1);
        }
    }

    /// <summary>
    /// Formats the provided code with the formatter, so a test can compare a code fix result with what the formatter
    /// produces for the same code
    /// </summary>
    /// <param name="code">Code without markup</param>
    /// <returns>The formatted code</returns>
    protected static string Format(string code)
    {
        return ReihitsuFormatter.FormatSyntaxTree(CSharpSyntaxTree.ParseText(code), cancellationToken: CancellationToken.None)
                                .Output
                                .GetText()
                                .ToString();
    }

    /// <summary>
    /// Asserts that formatting the provided code with the formatter changes nothing in it, so a code fix result that
    /// equals this code is laid out as the formatter lays it out
    /// </summary>
    /// <param name="code">Code without markup and without a final line break, which the formatter removes</param>
    protected static void AssertFormattingChangesNothing(string code)
    {
        Assert.AreEqual(code, Format(code), "Formatting the code must change nothing in it.");
    }

    /// <summary>
    /// Verifies that the analyzer reports exactly the diagnostics marked in the source, that the code fix offered for the
    /// first diagnostic produces the text the formatter produces for the whole document, and that the analyzer reports
    /// nothing on the result. Used where a requirement asks for the fix's output to be the formatter's output and the
    /// formatter's own columns for the input are decided elsewhere
    /// </summary>
    /// <param name="source">
    /// Source text with markup for every expected diagnostic, laid out as the formatter lays it out
    /// apart from the code the fix formats, and without a final line break, which the formatter removes
    /// </param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyCodeFixMatchesFormatter(string source)
    {
        await Verify(source);

        TestFileMarkupParser.GetSpans(source, out var plainSource, out ImmutableDictionary<string, ImmutableArray<TextSpan>> _);

        var fixedSource = await ApplyCodeFixAsync(plainSource).ConfigureAwait(false);

        Assert.AreEqual(Format(plainSource), fixedSource, "The code fix must lay out the code as the formatter lays it out.");

        await Verify(fixedSource);
    }

    /// <summary>
    /// Gets the code actions registered for the provided diagnostic on the given source text
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="locationProvider">Callback that selects the diagnostic location from the parsed syntax root</param>
    /// <param name="preprocessorSymbols">Preprocessor symbols to define for parsing</param>
    /// <returns>The registered code actions</returns>
    protected static async Task<List<CodeAction>> GetCodeFixActionsAsync(string source,
                                                                         string diagnosticId,
                                                                         Func<SyntaxNode, Location> locationProvider,
                                                                         params string[] preprocessorSymbols)
    {
        return await GetCodeFixActionsAsync(source,
                                            diagnosticId,
                                            locationProvider,
                                            DocumentationMode.Parse,
                                            preprocessorSymbols).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the code actions registered for the provided diagnostic on the given source text, parsed in the given
    /// documentation mode
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="locationProvider">Callback that selects the diagnostic location from the parsed syntax root</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="preprocessorSymbols">Preprocessor symbols to define for parsing</param>
    /// <returns>The registered code actions</returns>
    protected static async Task<List<CodeAction>> GetCodeFixActionsAsync(string source,
                                                                         string diagnosticId,
                                                                         Func<SyntaxNode, Location> locationProvider,
                                                                         DocumentationMode documentationMode,
                                                                         params string[] preprocessorSymbols)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var (document, _) = CreateTestDocument(workspace, source, documentationMode, preprocessorSymbols);

            return await RegisterCodeFixActionsAsync(document, diagnosticId, locationProvider).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Runs the analyzer over the provided source, applies the first code action offered for the first fixable
    /// diagnostic in document order and returns the resulting source text. Unlike the markup-based verifier, the raw
    /// text is returned without line-ending normalization, so it can be used to assert that a fix preserves the
    /// document's end-of-line style
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="preprocessorSymbols">Preprocessor symbols to define for parsing</param>
    /// <returns>The source text after applying the first offered code action</returns>
    protected static async Task<string> ApplyCodeFixAsync(string source, params string[] preprocessorSymbols)
    {
        return await TryApplyCodeFixAsync(source, preprocessorSymbols).ConfigureAwait(false)
                   ?? throw new InvalidOperationException("No code fix action was registered for the diagnostic.");
    }

    /// <summary>
    /// Runs the analyzer over the provided source, applies the first code action offered for the first fixable
    /// diagnostic in document order and returns the resulting raw source text, or <see langword="null"/> when the code
    /// fix registers no action for that diagnostic. The analyzer reports its diagnostics in no fixed order, so the
    /// diagnostic is chosen by its position in the document, as the single fixes are applied one after another in
    /// document order (SHARED-FIX-002)
    /// </summary>
    /// <param name="source">Source text</param>
    /// <param name="preprocessorSymbols">Preprocessor symbols to define for parsing</param>
    /// <returns>The source text after applying the first offered code action, or <see langword="null"/> when none is offered</returns>
    protected static async Task<string> TryApplyCodeFixAsync(string source, params string[] preprocessorSymbols)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var (document, documentId) = CreateTestDocument(workspace, source, DocumentationMode.Parse, preprocessorSymbols);

            var compilation = await document.Project.GetCompilationAsync(CancellationToken.None).ConfigureAwait(false)
                                  ?? throw new InvalidOperationException("Failed to compile test document.");
            var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(new TAnalyzer());
            var diagnostics = await compilation.WithAnalyzers(analyzers).GetAnalyzerDiagnosticsAsync(CancellationToken.None).ConfigureAwait(false);
            var codeFixProvider = new TCodeFix();
            var diagnostic = diagnostics.Where(item => codeFixProvider.FixableDiagnosticIds.Contains(item.Id))
                                        .OrderBy(item => item.Location.SourceSpan.Start)
                                        .ThenBy(item => item.Location.SourceSpan.End)
                                        .ThenBy(item => item.Id, StringComparer.Ordinal)
                                        .FirstOrDefault()
                                 ?? throw new InvalidOperationException("The analyzer did not report a fixable diagnostic.");
            var actions = new List<CodeAction>();
            var context = new CodeFixContext(document,
                                             diagnostic,
                                             (action, _) => actions.Add(action),
                                             CancellationToken.None);

            await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

            if (actions.Count == 0)
            {
                return null;
            }

            var operations = await actions[0].GetOperationsAsync(CancellationToken.None).ConfigureAwait(false);
            var applyChanges = operations.OfType<ApplyChangesOperation>().First();
            var changedDocument = applyChanges.ChangedSolution.GetDocument(documentId)
                                      ?? throw new InvalidOperationException("Failed to resolve the changed document.");

            await AssertNoWarningWaveDiagnosticIsIntroducedAsync(document, changedDocument).ConfigureAwait(false);

            var text = await changedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false);

            return text.ToString();
        }
    }

    /// <summary>
    /// Applies the first code action the code fix registers for a diagnostic at the location the callback selects and
    /// returns the resulting raw source text, or <see langword="null"/> when the code fix registers no action there.
    /// Used where a source holds several diagnostics and a test has to apply the fix of one of them
    /// </summary>
    /// <param name="source">Source text without markup</param>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="locationProvider">Callback that selects the diagnostic location from the parsed syntax root</param>
    /// <returns>The source text after applying the first offered code action, or <see langword="null"/> when none is offered</returns>
    protected static async Task<string> TryApplyCodeFixAtAsync(string source, string diagnosticId, Func<SyntaxNode, Location> locationProvider)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var (document, documentId) = CreateTestDocument(workspace, source, DocumentationMode.Parse, []);

            var actions = await RegisterCodeFixActionsAsync(document, diagnosticId, locationProvider).ConfigureAwait(false);

            if (actions.Count == 0)
            {
                return null;
            }

            var operations = await actions[0].GetOperationsAsync(CancellationToken.None).ConfigureAwait(false);
            var applyChanges = operations.OfType<ApplyChangesOperation>().First();
            var changedDocument = applyChanges.ChangedSolution.GetDocument(documentId)
                                      ?? throw new InvalidOperationException("Failed to resolve the changed document.");

            await AssertNoWarningWaveDiagnosticIsIntroducedAsync(document, changedDocument).ConfigureAwait(false);

            var text = await changedDocument.GetTextAsync(CancellationToken.None).ConfigureAwait(false);

            return text.ToString();
        }
    }

    /// <summary>
    /// Applies the code fix at each location the callbacks select, one after another in the order given, each time to the
    /// raw result of the previous fix, and returns the resulting raw source text. Used where a test chooses the order in
    /// which a user applies the single fixes, rather than document order, and fails when a fix is not offered at a location
    /// </summary>
    /// <param name="source">Source text without markup</param>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="locationProviders">Callbacks that select, on the current text, the diagnostic location of each fix in turn</param>
    /// <returns>The source text after applying every fix</returns>
    protected static async Task<string> ApplyCodeFixesAtInOrderAsync(string source,
                                                                     string diagnosticId,
                                                                     params Func<SyntaxNode, Location>[] locationProviders)
    {
        var currentSource = source;

        for (var fixIndex = 0; fixIndex < locationProviders.Length; fixIndex++)
        {
            var fixedSource = await TryApplyCodeFixAtAsync(currentSource, diagnosticId, locationProviders[fixIndex]).ConfigureAwait(false);

            Assert.IsNotNull(fixedSource, $"Fix {fixIndex + 1} of the chosen order must be offered on:{Environment.NewLine}{currentSource}");

            currentSource = fixedSource;
        }

        return currentSource;
    }

    /// <summary>
    /// Verifies that the analyzer reports exactly the diagnostics marked in the source, and that the code fix for the
    /// first diagnostic is either withheld, where <paramref name="mayBeWithheld"/> allows it, or produces exactly one
    /// of the accepted texts, line endings included, on which the analyzer reports nothing and which compiles. Used
    /// where the requirements forbid what a fix must not do to an input (such as dropping a comment) but leave open
    /// whether the fix is withheld or which of the accepted layouts it writes
    /// </summary>
    /// <param name="source">Source text with markup for every expected diagnostic</param>
    /// <param name="mayBeWithheld">Whether registering no code action is an accepted outcome</param>
    /// <param name="acceptedFixedSources">The accepted results of the fix, without markup</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyCodeFixIsWithheldOrProducesOneOf(string source, bool mayBeWithheld, params string[] acceptedFixedSources)
    {
        await Verify(source);

        TestFileMarkupParser.GetSpans(source, out var plainSource, out ImmutableDictionary<string, ImmutableArray<TextSpan>> _);

        var fixedSource = await TryApplyCodeFixAsync(plainSource).ConfigureAwait(false);

        if (fixedSource == null)
        {
            Assert.IsTrue(mayBeWithheld, "A code fix must be offered for this input.");

            return;
        }

        Assert.IsTrue(acceptedFixedSources.Contains(fixedSource, StringComparer.Ordinal),
                      $"The code fix produced a result that is not accepted:{Environment.NewLine}{fixedSource}{Environment.NewLine}Accepted results:{Environment.NewLine}{string.Join($"{Environment.NewLine}----{Environment.NewLine}", acceptedFixedSources)}");

        await Verify(fixedSource);
    }

    /// <summary>
    /// Verifies that the analyzer reports exactly the diagnostics marked in the source, and that the code fix
    /// registers no action for any diagnostic the analyzer reports on the source without its markup
    /// </summary>
    /// <param name="source">The source text to test, with markup for every expected diagnostic</param>
    /// <param name="onConfigure">Additional configuration of the analyzer verification</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyNoCodeFixIsOffered(string source, Action<CSharpAnalyzerVerifierTest<TAnalyzer>> onConfigure = null)
    {
        await VerifyNoCodeFixIsOffered(source, onConfigure, DocumentationMode.Parse, []);
    }

    /// <summary>
    /// Verifies that the analyzer reports exactly the diagnostics marked in the source, and that the code fix
    /// registers no action for any diagnostic the analyzer reports on the source without its markup, both with the
    /// given documentation mode and the given preprocessor symbols
    /// </summary>
    /// <param name="source">The source text to test, with markup for every expected diagnostic</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="preprocessorSymbols">Preprocessor symbols to define for parsing</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyNoCodeFixIsOffered(string source, DocumentationMode documentationMode, params string[] preprocessorSymbols)
    {
        await VerifyNoCodeFixIsOffered(source,
                                       test => test.SolutionTransforms.Add((solution,
                                                                            projectId) => solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                                                                                              ? solution.WithProjectParseOptions(projectId,
                                                                                                                                 parseOptions.WithDocumentationMode(documentationMode)
                                                                                                                                             .WithPreprocessorSymbols(preprocessorSymbols))
                                                                                              : solution),
                                       documentationMode,
                                       preprocessorSymbols);
    }

    /// <summary>
    /// Verifies that the analyzer reports exactly the diagnostics marked in the source, and that the code fix
    /// registers no action for any diagnostic the analyzer reports on the source without its markup, both with the
    /// given preprocessor symbols and with additional configuration of the analyzer verification
    /// </summary>
    /// <param name="source">The source text to test, with markup for every expected diagnostic</param>
    /// <param name="onConfigure">Additional configuration of the analyzer verification</param>
    /// <param name="preprocessorSymbols">Preprocessor symbols to define for parsing</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyNoCodeFixIsOffered(string source,
                                                         Action<CSharpAnalyzerVerifierTest<TAnalyzer>> onConfigure,
                                                         params string[] preprocessorSymbols)
    {
        await VerifyNoCodeFixIsOffered(source,
                                       test =>
                                       {
                                           test.SolutionTransforms.Add((solution,
                                                                        projectId) => solution.GetProject(projectId)?.ParseOptions is CSharpParseOptions parseOptions
                                                                                          ? solution.WithProjectParseOptions(projectId,
                                                                                                                             parseOptions.WithPreprocessorSymbols(preprocessorSymbols))
                                                                                          : solution);
                                           onConfigure?.Invoke(test);
                                       },
                                       DocumentationMode.Parse,
                                       preprocessorSymbols);
    }

    /// <summary>
    /// Verifies that the analyzer reports exactly the diagnostics marked in the source, and that the code fix
    /// registers no action for any diagnostic the analyzer reports on the source without its markup, both when the
    /// code is compiled with the given language version
    /// </summary>
    /// <param name="source">The source text to test, with markup for every expected diagnostic</param>
    /// <param name="languageVersion">Language version of the code</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyNoCodeFixIsOffered(string source, LanguageVersion languageVersion)
    {
        await VerifyNoCodeFixIsOffered(source,
                                       test => test.SolutionTransforms.Add(CreateLanguageVersionTransform(languageVersion)),
                                       DocumentationMode.Parse,
                                       [],
                                       languageVersion);
    }

    /// <summary>
    /// Verifies that the code fix is offered for the first diagnostic the analyzer reports on the source, and that, once a syntax
    /// error is added in front of the source's last closing brace (an unclosed parameter list <c>void N(</c>), the analyzer still
    /// reports a diagnostic and the code fix registers no action for any diagnostic it reports
    /// </summary>
    /// <param name="source">The source text without markup, which compiles without a syntax error</param>
    /// <param name="preprocessorSymbols">Preprocessor symbols to define for parsing</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded(string source, params string[] preprocessorSymbols)
    {
        var withoutError = await RegisterActionsForEveryDiagnosticAsync(source, preprocessorSymbols).ConfigureAwait(false);

        Assert.IsNotEmpty(withoutError, "The analyzer must report a diagnostic on the source without the syntax error.");
        Assert.IsNotEmpty(withoutError[0].Actions, "The code fix must be offered on the source without the syntax error.");

        var lastBrace = source.LastIndexOf('}');

        Assert.IsGreaterThanOrEqualTo(0, lastBrace, "The source must end with a closing brace.");

        var endOfLine = source.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var withError = await RegisterActionsForEveryDiagnosticAsync(source.Insert(lastBrace, $"    void N({endOfLine}"),
                                                                     preprocessorSymbols).ConfigureAwait(false);

        Assert.IsNotEmpty(withError, "The analyzer must still report a diagnostic in the file with the syntax error.");

        foreach (var (diagnostic, actions) in withError)
        {
            Assert.IsEmpty(actions,
                           $"No code fix may be offered for the diagnostic at {diagnostic.Location.SourceSpan} in a file with a syntax error.");
        }
    }

    /// <summary>
    /// Verifies that the parser leaves exactly one brace missing around the source's single attribute list, the brace
    /// that <paramref name="missingBrace"/> selects on the nearest enclosing <typeparamref name="TScope"/>, and that the
    /// analyzer reports exactly one diagnostic, on that list, for which the code fix registers no action. A fixture
    /// that the parser reads into another shape fails here instead of passing on a brace the test did not mean
    /// </summary>
    /// <typeparam name="TScope">Kind of the enclosing scope whose brace is missing</typeparam>
    /// <param name="source">The source text without markup</param>
    /// <param name="missingBrace">Selects the missing brace of the scope</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<TScope>(string source, Func<TScope, SyntaxToken> missingBrace)
        where TScope : SyntaxNode
    {
        var attributeList = GetSingleAttributeList(source);
        var scope = attributeList.Ancestors().OfType<TScope>().FirstOrDefault();

        Assert.IsNotNull(scope, $"The attribute list must be enclosed by a {typeof(TScope).Name}.");

        var brace = missingBrace(scope);

        Assert.IsTrue(brace.IsMissing, $"The selected brace of the enclosing {typeof(TScope).Name} must be missing.");
        Assert.IsGreaterThan(scope.SpanStart, attributeList.SpanStart, "The scope must start before the attribute list, so its braces enclose it.");
        AssertOnlyMissingBraceAroundList(attributeList, brace);

        var result = await RegisterActionsForEveryDiagnosticAsync(source, []).ConfigureAwait(false);

        Assert.HasCount(1, result, "The analyzer must report exactly one diagnostic.");
        Assert.AreEqual(attributeList.Span, result[0].Diagnostic.Location.SourceSpan, "The diagnostic must be on the attribute list.");
        Assert.IsEmpty(result[0].Actions, "No code fix may be offered while an enclosing brace is missing.");
    }

    /// <summary>
    /// Verifies that the parser leaves a brace of the declaration that owns the source's single attribute list missing,
    /// and no brace of any other ancestor of the list, and that the analyzer reports the list and the code fix turns the
    /// source into exactly <paramref name="fixedSource"/>, line endings included, on which the analyzer reports nothing
    /// </summary>
    /// <param name="source">The source text without markup</param>
    /// <param name="fixedSource">The expected result of the fix</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyCodeFixWhileABraceOfTheOwnDeclarationIsMissing(string source, string fixedSource)
    {
        var attributeList = GetSingleAttributeList(source);
        var declaration = attributeList.Parent;

        Assert.IsNotNull(declaration);

        var missingOwnBraces = declaration.ChildTokens()
                                          .Where(token => (token.IsKind(SyntaxKind.OpenBraceToken) || token.IsKind(SyntaxKind.CloseBraceToken))
                                                          && token.IsMissing)
                                          .ToList();

        Assert.IsNotEmpty(missingOwnBraces, "A brace of the declaration that owns the attribute list must be missing.");

        foreach (var ancestor in declaration.Ancestors())
        {
            Assert.DoesNotContain(token => token.IsMissing && (token.IsKind(SyntaxKind.OpenBraceToken) || token.IsKind(SyntaxKind.CloseBraceToken)),
                                  ancestor.ChildTokens(),
                                  $"No brace of the enclosing {ancestor.Kind()} may be missing.");
        }

        var result = await RegisterActionsForEveryDiagnosticAsync(source, []).ConfigureAwait(false);

        Assert.HasCount(1, result, "The analyzer must report exactly one diagnostic.");
        Assert.AreEqual(attributeList.Span, result[0].Diagnostic.Location.SourceSpan, "The diagnostic must be on the attribute list.");

        var actual = await TryApplyCodeFixAsync(source).ConfigureAwait(false);

        Assert.IsNotNull(actual, "The code fix must be offered while only a brace of the list's own declaration is missing.");
        Assert.AreEqual(fixedSource, actual);

        var remaining = await RegisterActionsForEveryDiagnosticAsync(actual, []).ConfigureAwait(false);

        Assert.IsEmpty(remaining, "The analyzer must report nothing on the fixed source.");
    }

    /// <summary>
    /// Parses the source and returns its single attribute list
    /// </summary>
    /// <param name="source">The source text without markup</param>
    /// <returns>The attribute list</returns>
    private static AttributeListSyntax GetSingleAttributeList(string source)
    {
        var lists = CSharpSyntaxTree.ParseText(source)
                                    .GetRoot()
                                    .DescendantNodes()
                                    .OfType<AttributeListSyntax>()
                                    .ToList();

        Assert.HasCount(1, lists, "The source must hold exactly one attribute list.");

        return lists[0];
    }

    /// <summary>
    /// Fails the test when an ancestor of the attribute list misses a brace other than the expected one. Other missing
    /// tokens, such as a field's semicolon after an unclosed initializer, enclose nothing and are allowed
    /// </summary>
    /// <param name="attributeList">Attribute list</param>
    /// <param name="expectedMissingBrace">The one brace that is expected to be missing</param>
    private static void AssertOnlyMissingBraceAroundList(SyntaxNode attributeList, SyntaxToken expectedMissingBrace)
    {
        var missingBraces = attributeList.Ancestors()
                                         .SelectMany(ancestor => ancestor.ChildTokens())
                                         .Where(token => token.IsMissing
                                                         && (token.IsKind(SyntaxKind.OpenBraceToken) || token.IsKind(SyntaxKind.CloseBraceToken)))
                                         .ToList();

        Assert.HasCount(1, missingBraces, "Exactly one brace around the attribute list must be missing.");
        Assert.AreEqual(expectedMissingBrace, missingBraces[0], "The missing brace must be the selected one.");
    }

    /// <summary>
    /// Verifies that the analyzer reports exactly the diagnostics marked in the source, and that the code fix
    /// registers no action for any diagnostic the analyzer reports on the source without its markup, parsed with the
    /// given documentation mode and preprocessor symbols
    /// </summary>
    /// <param name="source">The source text to test, with markup for every expected diagnostic</param>
    /// <param name="onConfigure">Additional configuration of the analyzer verification</param>
    /// <param name="documentationMode">Documentation mode of the document the code fix is asked for</param>
    /// <param name="preprocessorSymbols">Preprocessor symbols of the document the code fix is asked for</param>
    /// <param name="languageVersion">Language version of the document the code fix is asked for</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task VerifyNoCodeFixIsOffered(string source,
                                                       Action<CSharpAnalyzerVerifierTest<TAnalyzer>> onConfigure,
                                                       DocumentationMode documentationMode,
                                                       string[] preprocessorSymbols,
                                                       LanguageVersion languageVersion = LanguageVersion.Latest)
    {
        await Verify(source, onConfigure);

        TestFileMarkupParser.GetSpans(source, out var plainSource, out ImmutableDictionary<string, ImmutableArray<TextSpan>> _);

        using (var workspace = new AdhocWorkspace())
        {
            var (document, _) = CreateTestDocument(workspace, plainSource, documentationMode, preprocessorSymbols, languageVersion);

            var compilation = await document.Project.GetCompilationAsync(CancellationToken.None).ConfigureAwait(false)
                                  ?? throw new InvalidOperationException("Failed to compile test document.");
            var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(new TAnalyzer());
            var diagnostics = await compilation.WithAnalyzers(analyzers).GetAnalyzerDiagnosticsAsync(CancellationToken.None).ConfigureAwait(false);
            var codeFixProvider = new TCodeFix();
            var fixableDiagnostics = diagnostics.Where(item => codeFixProvider.FixableDiagnosticIds.Contains(item.Id))
                                                .ToList();

            Assert.IsNotEmpty(fixableDiagnostics, "The analyzer must report a diagnostic on the source without its markup.");

            foreach (var diagnostic in fixableDiagnostics)
            {
                var actions = new List<CodeAction>();
                var context = new CodeFixContext(document,
                                                 diagnostic,
                                                 (action, _) => actions.Add(action),
                                                 CancellationToken.None);

                await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

                Assert.IsEmpty(actions, $"No code fix may be offered for the diagnostic at {diagnostic.Location.SourceSpan}.");
            }
        }
    }

    /// <summary>
    /// Fails the test when the document the code fix produced holds a warning-wave diagnostic the source document does
    /// not hold, as <see cref="CSharpCodeFixVerifierTest{TAnalyzer, TCodeFix}"/> does for the fixed states it verifies
    /// </summary>
    /// <param name="document">Source document</param>
    /// <param name="changedDocument">Document the code fix produced</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertNoWarningWaveDiagnosticIsIntroducedAsync(Document document, Document changedDocument)
    {
        var introduced = await WarningWaveDiagnostics.GetIntroducedAsync(document.Project.Solution,
                                                                         changedDocument.Project.Solution,
                                                                         CancellationToken.None)
                                                     .ConfigureAwait(false);

        Assert.IsTrue(introduced.IsEmpty, WarningWaveDiagnostics.CreateMessage("fixed document", introduced));
    }

    /// <summary>
    /// Runs the analyzer over the source and registers the code fix's actions for every fixable diagnostic it reports
    /// </summary>
    /// <param name="source">The source text without markup</param>
    /// <param name="preprocessorSymbols">Preprocessor symbols to define for parsing</param>
    /// <returns>Every fixable diagnostic, in the order the analyzer reports them, with the actions registered for it</returns>
    private static async Task<List<(Diagnostic Diagnostic, List<CodeAction> Actions)>> RegisterActionsForEveryDiagnosticAsync(string source,
                                                                                                                              string[] preprocessorSymbols)
    {
        using (var workspace = new AdhocWorkspace())
        {
            var (document, _) = CreateTestDocument(workspace, source, DocumentationMode.Parse, preprocessorSymbols);

            var compilation = await document.Project.GetCompilationAsync(CancellationToken.None).ConfigureAwait(false)
                                  ?? throw new InvalidOperationException("Failed to compile test document.");
            var analyzers = ImmutableArray.Create<DiagnosticAnalyzer>(new TAnalyzer());
            var diagnostics = await compilation.WithAnalyzers(analyzers).GetAnalyzerDiagnosticsAsync(CancellationToken.None).ConfigureAwait(false);
            var codeFixProvider = new TCodeFix();
            var result = new List<(Diagnostic Diagnostic, List<CodeAction> Actions)>();

            foreach (var diagnostic in diagnostics.Where(item => codeFixProvider.FixableDiagnosticIds.Contains(item.Id))
                                                  .OrderBy(item => item.Location.SourceSpan.Start))
            {
                var actions = new List<CodeAction>();
                var context = new CodeFixContext(document,
                                                 diagnostic,
                                                 (action, _) => actions.Add(action),
                                                 CancellationToken.None);

                await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

                result.Add((diagnostic, actions));
            }

            return result;
        }
    }

    /// <summary>
    /// Creates an ad-hoc test document for the provided source
    /// </summary>
    /// <param name="workspace">Workspace hosting the document</param>
    /// <param name="source">Source text</param>
    /// <param name="documentationMode">Documentation mode of the syntax tree</param>
    /// <param name="preprocessorSymbols">Preprocessor symbols to define for parsing</param>
    /// <param name="languageVersion">Language version of the syntax tree</param>
    /// <returns>The created document and its identifier</returns>
    private static (Document Document, DocumentId DocumentId) CreateTestDocument(AdhocWorkspace workspace,
                                                                                 string source,
                                                                                 DocumentationMode documentationMode,
                                                                                 string[] preprocessorSymbols,
                                                                                 LanguageVersion languageVersion = LanguageVersion.Latest)
    {
        var projectId = ProjectId.CreateNewId();
        var documentId = DocumentId.CreateNewId(projectId);
        var versionStamp = VersionStamp.Create();
        var parseOptions = new Microsoft.CodeAnalysis.CSharp.CSharpParseOptions(languageVersion: languageVersion,
                                                                                documentationMode: documentationMode,
                                                                                preprocessorSymbols: preprocessorSymbols);
        var solution = workspace.CurrentSolution
                                .AddProject(ProjectInfo.Create(projectId,
                                                               versionStamp,
                                                               "TestProject",
                                                               "TestProject",
                                                               LanguageNames.CSharp,
                                                               parseOptions: parseOptions,
                                                               metadataReferences: HostMetadataReferences.Create()))
                                .AddDocument(documentId, "Test.cs", SourceText.From(source));
        var document = solution.GetDocument(documentId)
                           ?? throw new InvalidOperationException("Failed to create test document.");

        return (document, documentId);
    }

    /// <summary>
    /// Registers the code fix actions for the provided diagnostic on the given document
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="locationProvider">Callback that selects the diagnostic location from the parsed syntax root</param>
    /// <returns>The registered code actions</returns>
    private static async Task<List<CodeAction>> RegisterCodeFixActionsAsync(Document document,
                                                                            string diagnosticId,
                                                                            Func<SyntaxNode, Location> locationProvider)
    {
        var root = await document.GetSyntaxRootAsync(CancellationToken.None).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("Failed to parse test document.");
        var descriptor = new DiagnosticDescriptor(diagnosticId,
                                                  "Title",
                                                  "Message",
                                                  "Testing",
                                                  DiagnosticSeverity.Warning,
                                                  isEnabledByDefault: true);
        var diagnostic = Microsoft.CodeAnalysis.Diagnostic.Create(descriptor, locationProvider(root));
        var actions = new List<CodeAction>();
        var codeFixProvider = new TCodeFix();
        var context = new CodeFixContext(document,
                                         diagnostic,
                                         (action, _) => actions.Add(action),
                                         CancellationToken.None);

        await codeFixProvider.RegisterCodeFixesAsync(context).ConfigureAwait(false);

        return actions;
    }

    /// <summary>
    /// Turns every <c>///</c> and <c>/** */</c> comment into an ordinary comment of the same width
    /// </summary>
    /// <param name="source">The source text</param>
    /// <returns>The source text with ordinary comments</returns>
    private static string ConvertToOrdinaryComments(string source)
    {
        return source.Replace("///", "//=", StringComparison.Ordinal).Replace("/**", "/*=", StringComparison.Ordinal);
    }

    #endregion // Methods
}