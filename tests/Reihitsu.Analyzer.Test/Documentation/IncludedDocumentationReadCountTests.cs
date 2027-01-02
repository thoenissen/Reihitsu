using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.Analyzer.Rules.Documentation;
using Reihitsu.Analyzer.Test.Base;

using HostMetadataReferences = Reihitsu.Formatter.Test.Helpers.HostMetadataReferences;

namespace Reihitsu.Analyzer.Test.Documentation;

/// <summary>
/// Tests for how often the rules that ask an element for text make the compiler read an included file. The compiler reads and
/// searches the whole file again each time it expands an <c>&lt;include&gt;</c> element, and a file usually grows with the
/// declarations it documents, so the reads decide the cost of these rules. The compiler keeps the expanded documentation of a
/// symbol, which all documentation rules share. The time itself grows with the square of the declarations also without these rules,
/// because each symbol reads the file once, so the reads are compared and not the growth of the time
/// </summary>
[TestClass]
public class IncludedDocumentationReadCountTests
{
    #region Constants

    /// <summary>
    /// The number of declarations, and of entries of the included file
    /// </summary>
    private const int DeclarationCount = 20;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The rules that ask an element for text
    /// </summary>
    private static readonly string[] _textRules = ["RH8030", "RH8031", "RH8104", "RH8106", "RH8111"];

    #endregion // Fields

    #region Properties

    /// <summary>
    /// Test context
    /// </summary>
    public TestContext TestContext { get; set; }

    #endregion // Properties

    #region Tests

    /// <summary>
    /// Verifies that a rule that asks an element for text reads no included file again when every element has text, next to the
    /// documentation rules that need the expanded documentation anyway
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID of the rule</param>
    /// <param name="declaration">
    /// Declaration that is repeated; <c>#</c> stands for its number and <c>[path]</c> for an include element with a path below the
    /// entry of the declaration
    /// </param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation</returns>
    [TestMethod]
    [DataRow("RH8030", "/// [*]\npublic delegate T M#<T>(T a);\n", DisplayName = "RH8030, one include element")]
    [DataRow("RH8030", "/// [summary]\n/// [typeparam]\n/// [param]\n/// [returns]\npublic delegate T M#<T>(T a);\n", DisplayName = "RH8030, one include element for each tag")]
    [DataRow("RH8030", "/// <summary>[summary/*]</summary>\n/// [typeparam]\n/// [param]\n/// [returns]\npublic delegate T M#<T>(T a);\n", DisplayName = "RH8030, inside the summary")]
    [DataRow("RH8031", "/// <summary>Extensions</summary>\npublic static class M#\n{\n/// [*]\nextension<T>(T a) { }\n}\n", DisplayName = "RH8031, one include element")]
    [DataRow("RH8031", "/// <summary>Extensions</summary>\npublic static class M#\n{\n/// <summary>[summary/*]</summary>\n/// [typeparam]\n/// [param]\nextension<T>(T a) { }\n}\n", DisplayName = "RH8031, inside the summary")]
    [DataRow("RH8104", "/// [summary]\n/// [typeparam]\n/// <param name=\"a\">[summary/*]</param>\n/// [returns]\npublic delegate T M#<T>(T a);\n", DisplayName = "RH8104, inside the description")]
    [DataRow("RH8106", "/// [summary]\n/// [typeparam]\n/// [param]\n/// <returns>[summary/*]</returns>\npublic delegate T M#<T>(T a);\n", DisplayName = "RH8106, inside the description")]
    [DataRow("RH8111", "/// [summary]\n/// <typeparam name=\"T\">[summary/*]</typeparam>\n/// [param]\n/// [returns]\npublic delegate T M#<T>(T a);\n", DisplayName = "RH8111, inside the description")]
    public async Task DocumentationWithTextIsNotReadAgain(string diagnosticId, string declaration)
    {
        var otherRules = CreateDocumentationRules().Where(static rule => _textRules.Contains(GetDiagnosticId(rule)) == false).ToImmutableArray();
        var rule = CreateDocumentationRules().Single(rule => GetDiagnosticId(rule) == diagnosticId);

        var expectedCount = await CountReadsAsync(declaration, otherRules, diagnosticId);
        var actualCount = await CountReadsAsync(declaration, otherRules.Add(rule), diagnosticId);

        TestContext.WriteLine($"Reads without {diagnosticId}: {expectedCount}, with it: {actualCount} (ratio {(double)actualCount / expectedCount:F2})");

        Assert.IsGreaterThanOrEqualTo(DeclarationCount, expectedCount, "The other rules must read the documentation of every declaration.");
        Assert.IsLessThanOrEqualTo(expectedCount, actualCount, $"{diagnosticId} must not read the included file again.");
    }

    #endregion // Tests

    #region Methods

    /// <summary>
    /// Creates every documentation rule
    /// </summary>
    /// <returns>The analyzers</returns>
    private static IEnumerable<DiagnosticAnalyzer> CreateDocumentationRules()
    {
        var ruleType = typeof(RH8030ElementDocumentationMustHaveSummaryTextAnalyzer);

        return ruleType.Assembly.GetTypes()
                                .Where(type => type.Namespace == ruleType.Namespace
                                               && type.IsAbstract == false
                                               && typeof(DiagnosticAnalyzer).IsAssignableFrom(type))
                                .Select(static type => (DiagnosticAnalyzer)Activator.CreateInstance(type));
    }

    /// <summary>
    /// Gets the diagnostic ID of a rule
    /// </summary>
    /// <param name="rule">Analyzer</param>
    /// <returns>The diagnostic ID</returns>
    private static string GetDiagnosticId(DiagnosticAnalyzer rule)
    {
        return rule.SupportedDiagnostics[0].Id;
    }

    /// <summary>
    /// Writes a text once for each declaration, with its number
    /// </summary>
    /// <param name="text">Text in which <c>#</c> stands for the number</param>
    /// <returns>The texts</returns>
    private static string RepeatNumbered(string text)
    {
        return string.Concat(Enumerable.Range(0, DeclarationCount)
                                       .Select(index => text.Replace("#", index.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)));
    }

    /// <summary>
    /// Counts how often the included file is read while rules analyze the repeated declaration
    /// </summary>
    /// <param name="declaration">Declaration, as the test describes it</param>
    /// <param name="rules">Analyzers</param>
    /// <param name="diagnosticId">Diagnostic ID that must not be reported</param>
    /// <returns>The number of reads</returns>
    private async Task<int> CountReadsAsync(string declaration, ImmutableArray<DiagnosticAnalyzer> rules, string diagnosticId)
    {
        var source = declaration.Replace("[", "<include file='docs.xml' path='doc/member[@name=\"M#\"]/", StringComparison.Ordinal)
                                .Replace("]\n", "'/>\n", StringComparison.Ordinal)
                                .Replace("]</", "'/></", StringComparison.Ordinal);
        var resolver = new InMemoryXmlReferenceResolver(new Dictionary<string, string>
                                                        {
                                                            ["docs.xml"] = $"<doc>{RepeatNumbered("<member name=\"M#\"><summary>Runs <c>it</c></summary><typeparam name=\"T\">Type</typeparam><param name=\"a\">Value</param><returns>Value</returns></member>\n")}</doc>"
                                                        });
        var compilation = CSharpCompilation.Create("Reads",
                                                   [
                                                       CSharpSyntaxTree.ParseText(RepeatNumbered(source),
                                                                                  new CSharpParseOptions(LanguageVersion.Latest),
                                                                                  cancellationToken: TestContext.CancellationToken)
                                                   ],
                                                   HostMetadataReferences.Create(),
                                                   new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, xmlReferenceResolver: resolver));
        var diagnostics = await compilation.WithAnalyzers(rules, new CompilationWithAnalyzersOptions(null, null, false, false))
                                           .GetAnalyzerDiagnosticsAsync(TestContext.CancellationToken);
        var readCount = resolver.ReadCount;

        Assert.IsEmpty(compilation.GetDiagnostics(TestContext.CancellationToken)
                                  .Where(static diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
        Assert.IsEmpty(diagnostics.Where(diagnostic => diagnostic.Id == diagnosticId || diagnostic.Id == "AD0001"));

        return readCount;
    }

    #endregion // Methods
}