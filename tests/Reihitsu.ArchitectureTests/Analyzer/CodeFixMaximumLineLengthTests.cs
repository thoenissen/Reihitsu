using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using Reihitsu.ArchitectureTests.Helpers;
using Reihitsu.Formatter.Test.Helpers;

using RequirementAttribute = Reihitsu.Analyzer.Test.Base.RequirementAttribute;

namespace Reihitsu.ArchitectureTests.Analyzer;

/// <summary>
/// Every call a code fix makes of <c>FormatNode</c>, <c>FormatNodeInDocumentAsync</c>, or <c>FormatNodeInDocumentWithContextAsync</c>
/// passes the largest maximum line length, 2147483647, so no fix wraps a line because it is long (SHARED-FIX-014). The calls are
/// found in the source of the code-fix project and bound against the built assemblies, so a constant that holds the value is
/// recognized, and a call that passes nothing, another value, or a value that is not a constant is reported
/// </summary>
[TestClass]
public class CodeFixMaximumLineLengthTests
{
    #region Constants

    /// <summary>
    /// The name of the parameter of the entry points that takes the maximum line length
    /// </summary>
    private const string MaximumLineLengthParameter = "maximumLineLength";

    /// <summary>
    /// The full name of the type of the entry points
    /// </summary>
    private const string FormatterTypeName = "Reihitsu.Formatter.ReihitsuFormatter";

    /// <summary>
    /// The fixture into which <see cref="CheckerReportsACallThatDoesNotPassTheLargestLength"/> and
    /// <see cref="CheckerAcceptsACallThatPassesTheLargestLength"/> put one statement in place of <c>STATEMENT</c>
    /// </summary>
    private const string FixtureTemplate = """
                                           using System;
                                           using System.Collections.Generic;
                                           using System.Threading;
                                           using System.Threading.Tasks;

                                           using Microsoft.CodeAnalysis;
                                           using Microsoft.CodeAnalysis.Text;

                                           using Reihitsu.Formatter;

                                           internal static class Fixture
                                           {
                                               private const int NoLimit = int.MaxValue;

                                               private static async Task Run(Document document, SyntaxNode node, IReadOnlyList<TextSpan> parts, int length, CancellationToken cancellationToken)
                                               {
                                                   STATEMENT;
                                               }

                                               private static Task<Document> FormatNodeInDocumentAsync(Document document, SyntaxNode node, CancellationToken cancellationToken)
                                               {
                                                   return Task.FromResult(document);
                                               }
                                           }
                                           """;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The names of the entry points SHARED-FIX-014 names
    /// </summary>
    private static readonly HashSet<string> _entryPointNames = [
                                                                   with(StringComparer.Ordinal),
                                                                   "FormatNode",
                                                                   "FormatNodeInDocumentAsync",
                                                                   "FormatNodeInDocumentWithContextAsync"
                                                               ];

    /// <summary>
    /// The characters that separate the segments of a path
    /// </summary>
    private static readonly char[] _pathSeparators = [Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar];

    #endregion // Fields

    #region Tests

    /// <summary>
    /// Verifies that every call of a node-level entry point in the code-fix project passes the largest maximum line length
    /// </summary>
    [TestMethod]
    [Requirement("SHARED-FIX-014")]
    public void EveryCodeFixCallOfANodeLevelEntryPointPassesTheLargestMaximumLineLength()
    {
        var projectDirectory = Path.Combine(RepositoryRoot.Find(), "src", "Reihitsu.Analyzer.CodeFixes");
        var syntaxTrees = Directory.EnumerateFiles(projectDirectory, "*.cs", SearchOption.AllDirectories)
                                   .Where(path => IsBuildOutput(projectDirectory, path) == false)
                                   .Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path),
                                                                              ParseOptions,
                                                                              path,
                                                                              cancellationToken: TestContext.CancellationToken))
                                   .ToList();

        var compilation = CreateCompilation(syntaxTrees);
        var errors = compilation.GetDiagnostics(TestContext.CancellationToken)
                                .Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)
                                .ToList();

        Assert.IsEmpty(errors,
                       $"The scanned code-fix project must compile, so every call binds:{Environment.NewLine}{string.Join(Environment.NewLine, errors)}");

        var violations = FindCallsThatDoNotPassTheLargestLength(compilation, projectDirectory, out var callCount);
        var writtenCallCount = CountCallsWrittenOnTheFormatter(syntaxTrees);

        Assert.IsGreaterThan(0, writtenCallCount, "The code-fix project must call a node-level entry point.");
        Assert.IsGreaterThanOrEqualTo(writtenCallCount, callCount, "Every call written as ReihitsuFormatter.<entry point>(...) must be checked.");
        Assert.IsEmpty(violations, string.Join(Environment.NewLine, violations));
    }

    /// <summary>
    /// Verifies that the check reports a call that passes no maximum line length, another constant, or a value that is not a
    /// constant, for each node-level entry point and the overload that keeps lines, and a reference to an entry point that is
    /// not called
    /// </summary>
    /// <param name="statement">The statement of the fixture</param>
    [TestMethod]
    [DataRow("_ = ReihitsuFormatter.FormatNode(node)")]
    [DataRow("_ = ReihitsuFormatter.FormatNode(node, cancellationToken: cancellationToken, maximumLineLength: 150)")]
    [DataRow("_ = ReihitsuFormatter.FormatNode(node, cancellationToken: cancellationToken, maximumLineLength: int.MaxValue - 1)")]
    [DataRow("_ = ReihitsuFormatter.FormatNode(node, cancellationToken: cancellationToken, maximumLineLength: length)")]
    [DataRow("_ = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, node, cancellationToken: cancellationToken)")]
    [DataRow("_ = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, node, parts, cancellationToken: cancellationToken)")]
    [DataRow("_ = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, node, parts, keepsLinesAboveParts: true, keepsLineBreaksInParts: false, cancellationToken: cancellationToken)")]
    [DataRow("_ = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document, node, node.Parent, cancellationToken: cancellationToken)")]
    [DataRow("Delegate format = ReihitsuFormatter.FormatNodeInDocumentWithContextAsync")]
    public void CheckerReportsACallThatDoesNotPassTheLargestLength(string statement)
    {
        var compilation = CreateFixtureCompilation(statement, out var errors);

        Assert.IsEmpty(errors, string.Join(Environment.NewLine, errors));

        var violations = FindCallsThatDoNotPassTheLargestLength(compilation, null, out _);

        Assert.HasCount(1, violations, statement);
    }

    /// <summary>
    /// Verifies that the check accepts a call that passes the largest maximum line length, written as <c>int.MaxValue</c>, as
    /// its digits, or through a constant, for each node-level entry point and the overload that keeps lines, and does not count
    /// a <c>nameof</c>, a method of another type with the name of an entry point, or another entry point
    /// </summary>
    /// <param name="statement">The statement of the fixture</param>
    /// <param name="expectedCallCount">The number of calls of a node-level entry point in the statement</param>
    [TestMethod]
    [DataRow("_ = ReihitsuFormatter.FormatNode(node, cancellationToken: cancellationToken, maximumLineLength: int.MaxValue)", 1)]
    [DataRow("_ = ReihitsuFormatter.FormatNode(node, cancellationToken: cancellationToken, maximumLineLength: 2147483647)", 1)]
    [DataRow("_ = ReihitsuFormatter.FormatNode(node, cancellationToken: cancellationToken, maximumLineLength: NoLimit)", 1)]
    [DataRow("_ = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, node, cancellationToken: cancellationToken, maximumLineLength: int.MaxValue)", 1)]
    [DataRow("_ = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, node, parts, cancellationToken: cancellationToken, maximumLineLength: int.MaxValue)", 1)]
    [DataRow("_ = await ReihitsuFormatter.FormatNodeInDocumentAsync(document, node, parts, keepsLinesAboveParts: true, keepsLineBreaksInParts: false, cancellationToken: cancellationToken, maximumLineLength: int.MaxValue)", 1)]
    [DataRow("_ = await ReihitsuFormatter.FormatNodeInDocumentWithContextAsync(document, node, node.Parent, cancellationToken: cancellationToken, maximumLineLength: int.MaxValue)", 1)]
    [DataRow("_ = nameof(ReihitsuFormatter.FormatNode)", 0)]
    [DataRow("_ = await FormatNodeInDocumentAsync(document, node, cancellationToken: cancellationToken)", 0)]
    [DataRow("_ = await ReihitsuFormatter.FormatDocumentAsync(document, cancellationToken: cancellationToken)", 0)]
    public void CheckerAcceptsACallThatPassesTheLargestLength(string statement, int expectedCallCount)
    {
        var compilation = CreateFixtureCompilation(statement, out var errors);

        Assert.IsEmpty(errors, string.Join(Environment.NewLine, errors));

        var violations = FindCallsThatDoNotPassTheLargestLength(compilation, null, out var callCount);

        Assert.IsEmpty(violations, string.Join(Environment.NewLine, violations));
        Assert.AreEqual(expectedCallCount, callCount);
    }

    #endregion // Tests

    #region Properties

    /// <summary>
    /// Test context for the current test
    /// </summary>
    public TestContext TestContext { get; set; }

    /// <summary>
    /// The parse options of the code-fix project
    /// </summary>
    private static CSharpParseOptions ParseOptions => CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Preview);

    #endregion // Properties

    #region Methods

    /// <summary>
    /// Finds every call of a node-level entry point that does not pass the largest maximum line length as a constant, and every
    /// reference to such an entry point that is not a call
    /// </summary>
    /// <param name="compilation">The compilation</param>
    /// <param name="baseDirectory">The directory the reported paths are relative to, or <see langword="null"/> for the paths as they are</param>
    /// <param name="callCount">The number of calls of a node-level entry point</param>
    /// <returns>One description per violation</returns>
    private static List<string> FindCallsThatDoNotPassTheLargestLength(Compilation compilation, string baseDirectory, out int callCount)
    {
        var violations = new List<string>();

        callCount = 0;

        foreach (var syntaxTree in compilation.SyntaxTrees)
        {
            var semanticModel = compilation.GetSemanticModel(syntaxTree);

            foreach (var name in syntaxTree.GetRoot().DescendantNodes().OfType<SimpleNameSyntax>())
            {
                callCount += CheckName(semanticModel, name, baseDirectory, violations);
            }
        }

        return violations;
    }

    /// <summary>
    /// Counts, from the syntax alone, the calls of a node-level entry point written with the formatter's type as the receiver,
    /// so the check can be shown to reach each of them
    /// </summary>
    /// <param name="syntaxTrees">The syntax trees</param>
    /// <returns>The number of such calls</returns>
    private static int CountCallsWrittenOnTheFormatter(IEnumerable<SyntaxTree> syntaxTrees)
    {
        return syntaxTrees.SelectMany(syntaxTree => syntaxTree.GetRoot().DescendantNodes().OfType<InvocationExpressionSyntax>())
                          .Count(invocation => invocation.Expression is MemberAccessExpressionSyntax memberAccess
                                               && _entryPointNames.Contains(memberAccess.Name.Identifier.ValueText)
                                               && memberAccess.Expression is IdentifierNameSyntax { Identifier.ValueText: "ReihitsuFormatter" }
                                                                          or MemberAccessExpressionSyntax { Name.Identifier.ValueText: "ReihitsuFormatter" });
    }

    /// <summary>
    /// Checks one name and records a violation when it names a node-level entry point that is not called with the largest maximum line length
    /// </summary>
    /// <param name="semanticModel">The semantic model</param>
    /// <param name="name">The name</param>
    /// <param name="baseDirectory">The directory the reported paths are relative to, or <see langword="null"/> for the paths as they are</param>
    /// <param name="violations">The violations</param>
    /// <returns>1 when the name is a call of a node-level entry point, otherwise 0</returns>
    private static int CheckName(SemanticModel semanticModel, SimpleNameSyntax name, string baseDirectory, List<string> violations)
    {
        if (_entryPointNames.Contains(name.Identifier.ValueText) == false
            || IsInsideNameOf(name))
        {
            return 0;
        }

        var symbolInfo = semanticModel.GetSymbolInfo(name);
        var methods = symbolInfo.Symbol != null
                          ? ImmutableArray.Create(symbolInfo.Symbol)
                          : symbolInfo.CandidateSymbols;

        if (methods.OfType<IMethodSymbol>().Any(IsEntryPoint) == false)
        {
            return 0;
        }

        var lineSpan = name.GetLocation().GetLineSpan();
        var location = $"{(baseDirectory == null ? lineSpan.Path : Path.GetRelativePath(baseDirectory, lineSpan.Path))}:{lineSpan.StartLinePosition.Line + 1}";
        var callee = name.Parent is MemberAccessExpressionSyntax memberAccess && memberAccess.Name == name
                         ? (ExpressionSyntax)memberAccess
                         : name;

        if (callee.Parent is not InvocationExpressionSyntax invocation
            || invocation.Expression != callee)
        {
            violations.Add($"{location}: {name.Identifier.ValueText} is referenced without being called, so the maximum line length it is passed cannot be checked.");

            return 0;
        }

        if (semanticModel.GetOperation(invocation) is not IInvocationOperation operation
            || IsEntryPoint(operation.TargetMethod) == false)
        {
            violations.Add($"{location}: the call of {name.Identifier.ValueText} could not be bound.");

            return 0;
        }

        var argument = operation.Arguments.FirstOrDefault(candidate => candidate.Parameter?.Name == MaximumLineLengthParameter);

        if (argument == null
            || argument.ArgumentKind == ArgumentKind.DefaultValue
            || IsLargestLength(argument.Value) == false)
        {
            violations.Add($"{location}: the call of {name.Identifier.ValueText} does not pass {int.MaxValue} as {MaximumLineLengthParameter}.");
        }

        return 1;
    }

    /// <summary>
    /// Determines whether a method is one of the node-level entry points of the formatter
    /// </summary>
    /// <param name="method">The method</param>
    /// <returns><see langword="true"/> for a node-level entry point</returns>
    private static bool IsEntryPoint(IMethodSymbol method)
    {
        return method.ContainingType?.ToDisplayString() == FormatterTypeName
               && _entryPointNames.Contains(method.Name);
    }

    /// <summary>
    /// Determines whether a value is the constant 2147483647, also behind a conversion
    /// </summary>
    /// <param name="value">The value</param>
    /// <returns><see langword="true"/> for the largest length</returns>
    private static bool IsLargestLength(IOperation value)
    {
        while (value is IConversionOperation conversion)
        {
            value = conversion.Operand;
        }

        return value.ConstantValue is { HasValue: true, Value: int length } && length == int.MaxValue;
    }

    /// <summary>
    /// Determines whether a name stands inside a <c>nameof</c> expression
    /// </summary>
    /// <param name="name">The name</param>
    /// <returns><see langword="true"/> inside <c>nameof</c></returns>
    private static bool IsInsideNameOf(SyntaxNode name)
    {
        return name.Ancestors()
                   .OfType<InvocationExpressionSyntax>()
                   .Any(invocation => invocation.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" });
    }

    /// <summary>
    /// Determines whether a file lies in the build output of the project
    /// </summary>
    /// <param name="projectDirectory">The project directory</param>
    /// <param name="path">The full path of the file</param>
    /// <returns><see langword="true"/> for a file below <c>bin</c> or <c>obj</c></returns>
    private static bool IsBuildOutput(string projectDirectory, string path)
    {
        var firstSegment = Path.GetRelativePath(projectDirectory, path).Split(_pathSeparators)[0];

        return firstSegment is "bin" or "obj";
    }

    /// <summary>
    /// Creates the compilation of syntax trees against the assemblies of the test host, under the name of the code-fix
    /// assembly, so the internal members the formatter makes visible to it bind
    /// </summary>
    /// <param name="syntaxTrees">The syntax trees</param>
    /// <returns>The compilation</returns>
    private static CSharpCompilation CreateCompilation(IEnumerable<SyntaxTree> syntaxTrees)
    {
        return CSharpCompilation.Create("Reihitsu.Analyzer.CodeFixes",
                                        syntaxTrees,
                                        HostMetadataReferences.Create(),
                                        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    }

    /// <summary>
    /// Creates the compilation of the fixture with one statement
    /// </summary>
    /// <param name="statement">The statement</param>
    /// <param name="errors">The errors of the compilation</param>
    /// <returns>The compilation</returns>
    private static CSharpCompilation CreateFixtureCompilation(string statement, out List<Diagnostic> errors)
    {
        var compilation = CreateCompilation([
                                                CSharpSyntaxTree.ParseText(FixtureTemplate.Replace("STATEMENT", statement, StringComparison.Ordinal),
                                                                           ParseOptions,
                                                                           "Fixture.cs")
                                            ]);

        errors = [.. compilation.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error)];

        return compilation;
    }

    #endregion // Methods
}