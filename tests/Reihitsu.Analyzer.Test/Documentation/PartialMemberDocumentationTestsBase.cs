using System;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis.Testing;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;
using Reihitsu.Analyzer.Test.Verifiers;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Base class of the tests that verify the documentation of the parts of a partial member. Every test runs its source once per
/// rule: the source marks the diagnostics of all the rules, and the marks of the other rules are removed. The analyzer of the
/// base class only provides the helper for included files
/// </summary>
public abstract class PartialMemberDocumentationTestsBase : AnalyzerTestsBase<RH8101ElementParametersMustBeDocumentedAnalyzer>
{
    #region Constants

    /// <summary>
    /// The included file of the tests with a separator between two documentation comments
    /// </summary>
    protected const string SeparatorDocumentation = """
                                                    <doc>
                                                        <members>
                                                            <member name="Full">
                                                                <summary>From the file</summary>
                                                                <typeparam name="T">Element</typeparam>
                                                                <param name="value">Value</param>
                                                                <returns>Result</returns>
                                                            </member>
                                                            <member name="Summary">
                                                                <summary>From the file</summary>
                                                            </member>
                                                            <member name="Inheritdoc">
                                                                <inheritdoc/>
                                                            </member>
                                                        </members>
                                                    </doc>
                                                    """;

    /// <summary>
    /// The line of a source that a test replaces with what stands between two documentation comments
    /// </summary>
    protected const string SeparatorPlaceholder = "// Separator";

    #endregion // Constants

    #region Properties

    /// <summary>
    /// What makes the compiler ignore the documentation comments in front of it when another one follows
    /// </summary>
    protected static string[] Separators => [
                                                "// Note",
                                                "/* Note */",
                                                "#pragma warning disable CS1591",
                                                "#region Note\n#endregion // Note",
                                                "#if UNDEFINED\n#endif",
                                                "#if UNDEFINED\nint Removed;\n#endif"
                                            ];

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Verifies, with LF and with CRLF line endings, that one rule reports exactly the diagnostics marked with its ID
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule</param>
    /// <param name="source">Source with the marked diagnostics of every rule of the test</param>
    /// <param name="documentation">Content of the file <c>docs.xml</c>, or <see langword="null"/> without an included file</param>
    /// <param name="otherSource">Path and content of a second source file, or <see langword="null"/></param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    protected static async Task VerifyRule(string diagnosticId,
                                           string source,
                                           string documentation = null,
                                           (string Path, string Content)? otherSource = null)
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
        return diagnosticId switch
               {
                   RH8001NonPrivateClassesMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8001NonPrivateClassesMustBeDocumentedAnalyzer>(),
                   RH8017NonPrivateConstructorsMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8017NonPrivateConstructorsMustBeDocumentedAnalyzer>(),
                   RH8018PrivateConstructorsMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8018PrivateConstructorsMustBeDocumentedAnalyzer>(),
                   RH8020NonPrivateMethodsMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8020NonPrivateMethodsMustBeDocumentedAnalyzer>(),
                   RH8021PrivateMethodsMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8021PrivateMethodsMustBeDocumentedAnalyzer>(),
                   RH8022NonPrivatePropertiesMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8022NonPrivatePropertiesMustBeDocumentedAnalyzer>(),
                   RH8023PrivatePropertiesMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8023PrivatePropertiesMustBeDocumentedAnalyzer>(),
                   RH8024NonPrivateIndexersMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8024NonPrivateIndexersMustBeDocumentedAnalyzer>(),
                   RH8025PrivateIndexersMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8025PrivateIndexersMustBeDocumentedAnalyzer>(),
                   RH8028NonPrivateEventsMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8028NonPrivateEventsMustBeDocumentedAnalyzer>(),
                   RH8029PrivateEventsMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8029PrivateEventsMustBeDocumentedAnalyzer>(),
                   RH8101ElementParametersMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8101ElementParametersMustBeDocumentedAnalyzer>(),
                   RH8105ElementReturnValueMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8105ElementReturnValueMustBeDocumentedAnalyzer>(),
                   RH8108GenericTypeParametersMustBeDocumentedAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8108GenericTypeParametersMustBeDocumentedAnalyzer>(),
                   RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.DiagnosticId => new CSharpAnalyzerVerifierTest<RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer>(),
                   _ => throw new ArgumentOutOfRangeException(nameof(diagnosticId), diagnosticId, null)
               };
    }

    #endregion // Methods
}