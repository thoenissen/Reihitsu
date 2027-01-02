using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Testing;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Base class of the tests that verify several documentation rules with one source. Every test runs its source once per rule: the
/// source marks the diagnostics of all the rules, and the marks of the other rules are removed. The analyzer of the base class
/// only provides the helper for included files
/// </summary>
public abstract class DocumentationRulesTestsBase : AnalyzerTestsBase<RH8101ElementParametersMustBeDocumentedAnalyzer>
{
    #region Methods

    /// <summary>
    /// Verifies, with LF and with CRLF line endings, that one rule reports exactly the diagnostics marked with its ID
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule</param>
    /// <param name="source">Source with the marked diagnostics of every rule of the test</param>
    /// <param name="documentation">Content of the file <c>docs.xml</c>, or <see langword="null"/> without an included file</param>
    /// <param name="otherSource">Path and content of a second source file, or <see langword="null"/></param>
    /// <param name="configure">Changes the test before it runs, or <see langword="null"/></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyRule(string diagnosticId,
                                           string source,
                                           string documentation = null,
                                           (string Path, string Content)? otherSource = null,
                                           Action<AnalyzerTest<DefaultVerifier>> configure = null)
    {
        foreach (var endOfLine in new[] { "\n", "\r\n" })
        {
            var test = CreateTest(diagnosticId);

            test.ReferenceAssemblies = TestReferenceAssemblies.Value;
            test.TestState.Sources.Add(PrepareSource(diagnosticId, source, endOfLine));

            if (otherSource is { } other)
            {
                test.TestState.Sources.Add((other.Path, PrepareSource(diagnosticId, other.Content, endOfLine)));
            }

            if (documentation != null)
            {
                test.SolutionTransforms.Add(CreateIncludedDocumentationTransform("docs.xml", documentation));
            }

            configure?.Invoke(test);

            await test.RunAsync(CancellationToken.None);
        }
    }

    /// <summary>
    /// Removes the marks of every other rule from a source and sets its line endings
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID whose marks are kept</param>
    /// <param name="source">Source</param>
    /// <param name="endOfLine">Line ending</param>
    /// <returns>The source for the rule</returns>
    private static string PrepareSource(string diagnosticId, string source, string endOfLine)
    {
        return Regex.Replace(source,
                             @"\{\|(?<id>RH\d{4}):(?<text>[^|]*)\|\}",
                             match => match.Groups["id"].Value == diagnosticId ? match.Value : match.Groups["text"].Value,
                             RegexOptions.None,
                             Regex.InfiniteMatchTimeout)
                    .ReplaceLineEndings(endOfLine);
    }

    /// <summary>
    /// Creates the test of one rule
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule</param>
    /// <returns>The test without sources</returns>
    private static AnalyzerTest<DefaultVerifier> CreateTest(string diagnosticId)
    {
        var analyzerType = typeof(RH8101ElementParametersMustBeDocumentedAnalyzer).Assembly
                                                                                  .GetTypes()
                                                                                  .Single(type => type.IsAbstract == false
                                                                                                  && type.GetField("DiagnosticId")
                                                                                                         ?.GetRawConstantValue() is string id
                                                                                                  && id == diagnosticId
                                                                                                  && typeof(DiagnosticAnalyzer).IsAssignableFrom(type));

        return (AnalyzerTest<DefaultVerifier>)Activator.CreateInstance(typeof(CSharpAnalyzerVerifierTest<>).MakeGenericType(analyzerType));
    }

    #endregion // Methods
}