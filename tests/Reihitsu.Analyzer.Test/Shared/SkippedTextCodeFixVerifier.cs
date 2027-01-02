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
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;
using Microsoft.CodeAnalysis.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Test.Base;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Shared;

/// <summary>
/// Verifies which fixes of a rule are offered in a document that holds text the parser skips, under LF and CRLF and in the
/// documentation modes <see cref="DocumentationMode.Diagnose"/>, in which the compiler may report no error about the text, and
/// <see cref="DocumentationMode.Parse"/>. A source marks each diagnostic the rule reports as <c>{|withheld:...|}</c> or
/// <c>{|offered:...|}</c>
/// </summary>
internal static class SkippedTextCodeFixVerifier
{
    #region Constants

    /// <summary>
    /// Markup name of a diagnostic for which no fix is offered
    /// </summary>
    private const string Withheld = "withheld";

    /// <summary>
    /// Markup name of a diagnostic for which a fix is offered
    /// </summary>
    private const string Offered = "offered";

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Verifies that the rule reports exactly the marked diagnostics, and that a fix is offered for those marked as offered and
    /// for no other one. The result of every offered fix compiles where the source does
    /// </summary>
    /// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
    /// <typeparam name="TCodeFix">Type of the code fix</typeparam>
    /// <param name="source">Source text with markup for every diagnostic</param>
    /// <param name="compiles">Whether the source compiles in the mode <see cref="DocumentationMode.Diagnose"/></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    internal static async Task VerifyOfferedFixesAsync<TAnalyzer, TCodeFix>(string source, bool compiles = true)
        where TAnalyzer : DiagnosticAnalyzer, new()
        where TCodeFix : CodeFixProvider, new()
    {
        await ForEachVariantAsync<TAnalyzer>(source,
                                             compiles,
                                             async (document, diagnostics, offeredStarts, variant) =>
                                             {
                                                 foreach (var diagnostic in diagnostics)
                                                 {
                                                     var span = diagnostic.Location.SourceSpan;
                                                     var result = await ApplyFirstFixAsync(document, diagnostic, new TCodeFix());

                                                     if (offeredStarts.Contains(span.Start))
                                                     {
                                                         Assert.IsNotNull(result,
                                                                          $"{variant}: a code fix must be offered for the diagnostic at {span}.");

                                                         if (compiles)
                                                         {
                                                             await AssertCompilesWhereDiagnosedAsync(result, $"{variant}, fix at {span}");
                                                         }
                                                     }
                                                     else if (result != null)
                                                     {
                                                         Assert.Fail($"{variant}: no code fix may be offered for the diagnostic at {span}. It is, and its result is:{Environment.NewLine}"
                                                                     + $"{await result.GetTextAsync(CancellationToken.None)}{Environment.NewLine}with the errors: {await GetErrorsAsync(result)}");
                                                     }
                                                 }
                                             });
    }

    /// <summary>
    /// Verifies that the rule reports exactly the marked diagnostics, and that one Fix All in the document, the project, and the
    /// solution gives the expected text, which compiles where the source does
    /// </summary>
    /// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
    /// <typeparam name="TCodeFix">Type of the code fix</typeparam>
    /// <param name="source">Source text with markup for every diagnostic</param>
    /// <param name="fixedSource">Expected text, without markup, or <see langword="null"/> when Fix All changes nothing</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    internal static async Task VerifyFixAllAsync<TAnalyzer, TCodeFix>(string source, string fixedSource = null)
        where TAnalyzer : DiagnosticAnalyzer, new()
        where TCodeFix : CodeFixProvider, new()
    {
        await ForEachVariantAsync<TAnalyzer>(source,
                                             true,
                                             async (document, diagnostics, _, variant) =>
                                             {
                                                 var sourceText = (await document.GetTextAsync(CancellationToken.None)).ToString();
                                                 var endOfLine = sourceText.Contains('\r') ? "\r\n" : "\n";
                                                 var expected = fixedSource == null ? sourceText : WriteEndOfLines(fixedSource, endOfLine);

                                                 foreach (var scope in new[] { FixAllScope.Document, FixAllScope.Project, FixAllScope.Solution })
                                                 {
                                                     var result = await ApplyFixAllAsync(document, diagnostics, new TCodeFix(), scope);
                                                     var text = await result.GetTextAsync(CancellationToken.None);

                                                     Assert.AreEqual(expected,
                                                                     text.ToString(),
                                                                     $"{variant}, Fix All in the {scope}; errors of the result: {await GetErrorsAsync(result)}");

                                                     await AssertCompilesWhereDiagnosedAsync(result, $"{variant}, Fix All in the {scope}");
                                                 }
                                             });
    }

    /// <summary>
    /// Analyzes the source under each line ending and documentation mode, verifies its premise, and passes it on
    /// </summary>
    /// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
    /// <param name="source">Source text with markup for every diagnostic</param>
    /// <param name="compiles">Whether the source compiles in the mode <see cref="DocumentationMode.Diagnose"/></param>
    /// <param name="verifyAsync">Verifies one variant, from its document, its diagnostics in document order, the starts of those marked as offered, and its name</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task ForEachVariantAsync<TAnalyzer>(string source,
                                                             bool compiles,
                                                             Func<Document, ImmutableArray<Diagnostic>, HashSet<int>, string, Task> verifyAsync)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        foreach (var documentationMode in new[] { DocumentationMode.Diagnose, DocumentationMode.Parse })
        {
            foreach (var endOfLine in new[] { "\n", "\r\n" })
            {
                TestFileMarkupParser.GetSpans(WriteEndOfLines(source, endOfLine),
                                              out var plainSource,
                                              out ImmutableDictionary<string, ImmutableArray<TextSpan>> spans);

                using (var workspace = new AdhocWorkspace())
                {
                    var variant = $"{documentationMode}, {(endOfLine == "\n" ? "LF" : "CRLF")}";
                    var document = CreateDocument(workspace, plainSource, documentationMode);

                    var root = await document.GetSyntaxRootAsync(CancellationToken.None);

                    Assert.Contains(static trivia => trivia.IsKind(SyntaxKind.SkippedTokensTrivia),
                                    root.DescendantTrivia(),
                                    $"{variant}: the source must hold text the parser skips.");

                    if (compiles)
                    {
                        await AssertCompilesWhereDiagnosedAsync(document, $"{variant}, source");
                    }

                    var diagnostics = await GetDiagnosticsAsync<TAnalyzer>(document);

                    Assert.IsTrue(spans.Keys.All(static name => name is Withheld or Offered), "The markup names are withheld and offered.");
                    Assert.AreEqual(string.Join(", ", spans.Values.SelectMany(static item => item).OrderBy(static span => span.Start)),
                                    string.Join(", ", diagnostics.Select(static diagnostic => diagnostic.Location.SourceSpan)),
                                    $"{variant}: the rule must report exactly the marked diagnostics.");

                    await verifyAsync(document,
                                      diagnostics,
                                      spans.TryGetValue(Offered, out var offered) ? [.. offered.Select(static span => span.Start)] : [],
                                      variant);
                }
            }
        }
    }

    /// <summary>
    /// Writes every line break of a text as the given one
    /// </summary>
    /// <param name="text">Text</param>
    /// <param name="endOfLine">Line break to write</param>
    /// <returns>The converted text</returns>
    private static string WriteEndOfLines(string text, string endOfLine)
    {
        return text.Replace("\r\n", "\n").Replace("\n", endOfLine);
    }

    /// <summary>
    /// Creates a document with the given text
    /// </summary>
    /// <param name="workspace">Workspace that holds the document</param>
    /// <param name="source">Source text</param>
    /// <param name="documentationMode">Documentation mode</param>
    /// <returns>The document</returns>
    private static Document CreateDocument(AdhocWorkspace workspace, string source, DocumentationMode documentationMode)
    {
        var projectId = ProjectId.CreateNewId();
        var documentId = DocumentId.CreateNewId(projectId);

        return workspace.CurrentSolution
                        .AddProject(ProjectInfo.Create(projectId,
                                                       VersionStamp.Create(),
                                                       "TestProject",
                                                       "TestProject",
                                                       LanguageNames.CSharp,
                                                       compilationOptions: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary),
                                                       parseOptions: new CSharpParseOptions(LanguageVersion.Latest, documentationMode),
                                                       metadataReferences: HostMetadataReferences.Create()))
                        .AddDocument(documentId, "Test.cs", SourceText.From(source))
                        .GetDocument(documentId);
    }

    /// <summary>
    /// Gets the diagnostics the analyzer reports for a document
    /// </summary>
    /// <typeparam name="TAnalyzer">Type of the analyzer</typeparam>
    /// <param name="document">Document</param>
    /// <returns>The diagnostics in document order</returns>
    private static async Task<ImmutableArray<Diagnostic>> GetDiagnosticsAsync<TAnalyzer>(Document document)
        where TAnalyzer : DiagnosticAnalyzer, new()
    {
        var compilation = await document.Project.GetCompilationAsync(CancellationToken.None);
        var diagnostics = await compilation.WithAnalyzers([new TAnalyzer()]).GetAnalyzerDiagnosticsAsync(CancellationToken.None);

        return [.. diagnostics.OrderBy(static diagnostic => diagnostic.Location.SourceSpan.Start)];
    }

    /// <summary>
    /// Applies the first fix offered for a diagnostic
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="diagnostic">Diagnostic</param>
    /// <param name="codeFixProvider">Code fix provider</param>
    /// <returns>The changed document, or <see langword="null"/> when no fix is offered</returns>
    private static async Task<Document> ApplyFirstFixAsync(Document document, Diagnostic diagnostic, CodeFixProvider codeFixProvider)
    {
        var actions = new List<CodeAction>();

        await codeFixProvider.RegisterCodeFixesAsync(new CodeFixContext(document,
                                                                        diagnostic,
                                                                        (action, _) => actions.Add(action),
                                                                        CancellationToken.None));

        return actions.Count == 0
                   ? null
                   : await ApplyActionAsync(document, actions[0]);
    }

    /// <summary>
    /// Applies one Fix All to the diagnostics of a document, with the equivalence key the code fixes of this repository register
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="diagnostics">Diagnostics of the document</param>
    /// <param name="codeFixProvider">Code fix provider</param>
    /// <param name="scope">Scope of the Fix All</param>
    /// <returns>The document after the Fix All</returns>
    private static async Task<Document> ApplyFixAllAsync(Document document,
                                                         ImmutableArray<Diagnostic> diagnostics,
                                                         CodeFixProvider codeFixProvider,
                                                         FixAllScope scope)
    {
        var context = new FixAllContext(document,
                                        codeFixProvider,
                                        scope,
                                        codeFixProvider.GetType().Name,
                                        codeFixProvider.FixableDiagnosticIds,
                                        new FixedDiagnosticProvider(document, diagnostics),
                                        CancellationToken.None);
        var action = await codeFixProvider.GetFixAllProvider().GetFixAsync(context);

        return action == null
                   ? document
                   : await ApplyActionAsync(document, action);
    }

    /// <summary>
    /// Applies a code action
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="action">Code action</param>
    /// <returns>The document as the action leaves it</returns>
    private static async Task<Document> ApplyActionAsync(Document document, CodeAction action)
    {
        var operations = await action.GetOperationsAsync(CancellationToken.None);

        return operations.OfType<ApplyChangesOperation>().SingleOrDefault()?.ChangedSolution.GetDocument(document.Id)
                   ?? document;
    }

    /// <summary>
    /// Fails the test when a document parsed in the mode <see cref="DocumentationMode.Diagnose"/> does not compile
    /// </summary>
    /// <param name="document">Document</param>
    /// <param name="name">Name of the document in the failure message</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    private static async Task AssertCompilesWhereDiagnosedAsync(Document document, string name)
    {
        if (document.Project.ParseOptions.DocumentationMode == DocumentationMode.Diagnose)
        {
            Assert.AreEqual(string.Empty, await GetErrorsAsync(document), $"{name}: the code must compile.");
        }
    }

    /// <summary>
    /// Gets the errors the compiler reports for a document, parsed again from its text as a build parses it
    /// </summary>
    /// <param name="document">Document</param>
    /// <returns>The errors, or an empty text when there are none</returns>
    private static async Task<string> GetErrorsAsync(Document document)
    {
        var text = await document.GetTextAsync(CancellationToken.None);
        var compilation = await document.WithText(SourceText.From(text.ToString()))
                                        .Project
                                        .GetCompilationAsync(CancellationToken.None);

        return string.Join("; ",
                           compilation.GetDiagnostics(CancellationToken.None)
                                      .Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
    }

    #endregion // Methods
}