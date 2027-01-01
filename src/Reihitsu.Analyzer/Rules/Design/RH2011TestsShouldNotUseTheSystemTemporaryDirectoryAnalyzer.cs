using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Design;

/// <summary>
/// RH2011: Tests should not use the system's temporary directory
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH2011";

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The reported methods, each with the type that declares it (RH2011-002)
    /// </summary>
    private static readonly (string TypeName, string MethodName)[] _reportedMethods = [
                                                                                          ("System.IO.Path", "GetTempPath"),
                                                                                          ("System.IO.Path", "GetTempFileName"),
                                                                                          ("System.IO.Directory", "CreateTempSubdirectory"),
                                                                                          ("Microsoft.VisualBasic.FileIO.FileSystem", "GetTempFileName")
                                                                                      ];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Design)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the symbols of the reported methods the compilation knows
    /// </summary>
    /// <param name="compilation">Compilation</param>
    /// <returns>Symbols of the reported methods</returns>
    private static HashSet<ISymbol> GetReportedMethods(Compilation compilation)
    {
        var methods = new HashSet<ISymbol>(SymbolEqualityComparer.Default);

        foreach (var (typeName, methodName) in _reportedMethods)
        {
            foreach (var type in compilation.GetTypesByMetadataName(typeName))
            {
                methods.UnionWith(type.GetMembers(methodName));
            }
        }

        return methods;
    }

    /// <summary>
    /// Determines whether a name is a use of a reported method: the called method of a call, or a method group
    /// </summary>
    /// <param name="symbolInfo">What the compiler resolves the name to</param>
    /// <param name="reportedMethods">Symbols of the reported methods</param>
    /// <returns><see langword="true"/> when the name is a use of a reported method</returns>
    private static bool IsUse(SymbolInfo symbolInfo, HashSet<ISymbol> reportedMethods)
    {
        if (symbolInfo.Symbol != null)
        {
            return reportedMethods.Contains(symbolInfo.Symbol);
        }

        // A method group converted to a type that is no specific delegate type, such as object, has no symbol, only a
        // candidate with this reason. The operand of a nameof expression has a candidate with the reason MemberGroup
        return symbolInfo.CandidateReason == CandidateReason.OverloadResolutionFailure
               && symbolInfo.CandidateSymbols.Any(reportedMethods.Contains);
    }

    /// <summary>
    /// Start of the compilation
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        if (LineCountAnalyzerBase.IsTestCode(context.Options.AnalyzerConfigOptionsProvider.GlobalOptions) == false)
        {
            return;
        }

        var reportedMethods = GetReportedMethods(context.Compilation);

        if (reportedMethods.Count == 0)
        {
            return;
        }

        var reportedNames = new HashSet<string>(reportedMethods.Select(method => method.Name));

        context.RegisterSyntaxNodeAction(analysisContext => OnIdentifierName(analysisContext, reportedMethods, reportedNames),
                                         SyntaxKind.IdentifierName);
    }

    /// <summary>
    /// Analyzing all <see cref="IdentifierNameSyntax"/> nodes. Only a name that reads like a reported method is resolved, and
    /// a name inside a documentation comment is no use
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="reportedMethods">Symbols of the reported methods</param>
    /// <param name="reportedNames">Names of the reported methods</param>
    private void OnIdentifierName(SyntaxNodeAnalysisContext context, HashSet<ISymbol> reportedMethods, HashSet<string> reportedNames)
    {
        if (context.Node is not IdentifierNameSyntax name
            || reportedNames.Contains(name.Identifier.ValueText) == false
            || name.IsPartOfStructuredTrivia()
            || IsUse(context.SemanticModel.GetSymbolInfo(name, context.CancellationToken), reportedMethods) == false)
        {
            return;
        }

        var method = name.Parent is MemberAccessExpressionSyntax memberAccess && memberAccess.Name == name
                         ? (ExpressionSyntax)memberAccess
                         : name;

        context.ReportDiagnostic(CreateDiagnostic(method.GetLocation()));
    }

    #endregion // Methods

    #region DiagnosticAnalyzer

    /// <inheritdoc/>
    public override void Initialize(AnalysisContext context)
    {
        base.Initialize(context);

        context.RegisterCompilationStartAction(OnCompilationStart);
    }

    #endregion // DiagnosticAnalyzer
}