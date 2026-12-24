using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

using Reihitsu.Analyzer.Rules.Design;

namespace Reihitsu.Playground.Test;

/// <summary>
/// Runs the RH2009 analyzer over a source compiled as a file of its own, with the implicit usings of a .NET console project, so
/// the totals of the page can be compared with the numbers RH2009 reports
/// </summary>
internal static class ComplexityReference
{
    #region Constants

    /// <summary>
    /// The implicit usings of a .NET console project
    /// </summary>
    private const string ImplicitUsings = "global using System; global using System.Collections.Generic; global using System.IO; global using System.Linq; global using System.Net.Http; global using System.Threading; global using System.Threading.Tasks;";

    /// <summary>
    /// A structure whose complexity is <see cref="NestedStructureComplexity"/> and that makes RH2009 report the member that
    /// holds it, whatever else the member holds
    /// </summary>
    private const string NestedStructure = " while (true) { while (true) { } } ";

    /// <summary>
    /// The complexity of <see cref="NestedStructure"/>
    /// </summary>
    private const int NestedStructureComplexity = 3;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The base class library of the runtime
    /// </summary>
    private static readonly Lazy<ImmutableArray<MetadataReference>> _references = new(CreateReferences);

    #endregion // Fields

    #region Methods

    /// <summary>
    /// Gets the number RH2009 computes for each member with a block body. RH2009 reports only nested members, so each body gets
    /// a nested structure of a known complexity, which is subtracted again
    /// </summary>
    /// <param name="source">The source</param>
    /// <returns>The one-based line and the complexity of each member, in the order of the code</returns>
    internal static List<(int Line, int Complexity)> GetComplexities(string source)
    {
        var bodies = CSharpSyntaxTree.ParseText(source)
                                     .GetRoot()
                                     .DescendantNodes()
                                     .OfType<BlockSyntax>()
                                     .Where(block => block.Parent is BaseMethodDeclarationSyntax
                                                                  or AccessorDeclarationSyntax
                                                                  or LocalFunctionStatementSyntax);
        var changes = bodies.Select(body => new TextChange(new TextSpan(body.CloseBraceToken.SpanStart, 0), NestedStructure));

        return GetReports(SourceText.From(source).WithChanges(changes).ToString(),
                          1).ConvertAll(report => (report.Line, report.Complexity - NestedStructureComplexity));
    }

    /// <summary>
    /// Gets what RH2009 reports for a source
    /// </summary>
    /// <param name="source">The source</param>
    /// <param name="limit">The configured limit; <see langword="null"/> for the default</param>
    /// <returns>The one-based line and the complexity of each diagnostic, in the order of the code</returns>
    internal static List<(int Line, int Complexity)> GetReports(string source, int? limit = null)
    {
        var compilation = CSharpCompilation.Create("Reference",
                                                   [CSharpSyntaxTree.ParseText(source), CSharpSyntaxTree.ParseText(ImplicitUsings)],
                                                   _references.Value,
                                                   new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var configuration = limit == null ? "{}" : $$"""{ "design": { "maximumMethodComplexity": {{limit}} } }""";
        var options = new AnalyzerOptions([new ComplexityConfigurationText(configuration)]);
        var diagnostics = compilation.WithAnalyzers([new RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer()], options)
                                     .GetAnalyzerDiagnosticsAsync(CancellationToken.None)
                                     .GetAwaiter()
                                     .GetResult();

        return diagnostics.OrderBy(diagnostic => diagnostic.Location.SourceSpan.Start)
                          .Select(diagnostic => (diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1, ReadComplexity(diagnostic)))
                          .ToList();
    }

    /// <summary>
    /// Reads the complexity from the message of an RH2009 diagnostic, the first number of it
    /// </summary>
    /// <param name="diagnostic">The diagnostic</param>
    /// <returns>The complexity</returns>
    private static int ReadComplexity(Diagnostic diagnostic)
    {
        if (diagnostic.Id != RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer.DiagnosticId)
        {
            throw new InvalidOperationException(diagnostic.ToString());
        }

        return int.Parse(Regex.Match(diagnostic.GetMessage(CultureInfo.InvariantCulture),
                                     "[0-9]+",
                                     RegexOptions.None,
                                     Regex.InfiniteMatchTimeout).Value,
                         CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Creates the references to the base class library the tests run on
    /// </summary>
    /// <returns>The references</returns>
    private static ImmutableArray<MetadataReference> CreateReferences()
    {
        var directory = Path.GetDirectoryName(typeof(object).Assembly.Location);
        var assemblies = (string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES");

        return [
                   .. assemblies.Split(Path.PathSeparator)
                                .Where(path => Path.GetDirectoryName(path) == directory)
                                .Select(path => MetadataReference.CreateFromFile(path))
               ];
    }

    #endregion // Methods
}