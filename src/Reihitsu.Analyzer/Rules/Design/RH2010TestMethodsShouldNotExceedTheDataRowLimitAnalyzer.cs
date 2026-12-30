using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.Base;
using Reihitsu.Analyzer.Core;
using Reihitsu.Analyzer.Enumerations;

namespace Reihitsu.Analyzer.Rules.Design;

/// <summary>
/// RH2010: Test methods should not exceed the data row limit
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer : DiagnosticAnalyzerBase
{
    #region Constants

    /// <summary>
    /// Diagnostic ID
    /// </summary>
    public const string DiagnosticId = "RH2010";

    /// <summary>
    /// Default limit of the data rows of a test method
    /// </summary>
    private const int DefaultLimit = 10;

    #endregion // Constants

    #region Fields

    /// <summary>
    /// The attribute class of a data row in each supported test framework, with the attribute that supplies cases from a
    /// data source in the same framework (RH2010-002, RH2010-006)
    /// </summary>
    private static readonly (string RowClassName, string DataSourceName)[] _frameworks = [
                                                                                             ("Microsoft.VisualStudio.TestTools.UnitTesting.DataRowAttribute", "DynamicData"),
                                                                                             ("NUnit.Framework.TestCaseAttribute", "TestCaseSource"),
                                                                                             ("Xunit.InlineDataAttribute", "MemberData")
                                                                                         ];

    #endregion // Fields

    #region Constructor

    /// <summary>
    /// Constructor
    /// </summary>
    public RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer()
        : base(DiagnosticId, DiagnosticCategory.Design)
    {
    }

    #endregion // Constructor

    #region Methods

    /// <summary>
    /// Gets the data-row classes the compilation knows, each with the data source attribute of its test framework
    /// </summary>
    /// <param name="compilation">Compilation</param>
    /// <returns>Name of the data source attribute by data-row class; empty when no supported test framework is referenced</returns>
    private static Dictionary<ISymbol, string> GetDataSourceNames(Compilation compilation)
    {
        var dataSourceNames = new Dictionary<ISymbol, string>(SymbolEqualityComparer.Default);

        foreach (var (rowClassName, dataSourceName) in _frameworks)
        {
            foreach (var rowClass in compilation.GetTypesByMetadataName(rowClassName))
            {
                dataSourceNames[rowClass] = dataSourceName;
            }
        }

        return dataSourceNames;
    }

    /// <summary>
    /// Tries to get the data source attribute of the test framework an attribute is a data row of
    /// </summary>
    /// <param name="attribute">Attribute</param>
    /// <param name="dataSourceNames">Name of the data source attribute by data-row class</param>
    /// <param name="dataSourceName">Name of the data source attribute, or <see langword="null"/></param>
    /// <returns><see langword="true"/> when the attribute's class is, or derives from, a data-row class</returns>
    private static bool TryGetDataSourceName(AttributeData attribute, Dictionary<ISymbol, string> dataSourceNames, out string dataSourceName)
    {
        for (var type = attribute.AttributeClass; type != null; type = type.BaseType)
        {
            if (dataSourceNames.TryGetValue(type, out dataSourceName))
            {
                return true;
            }
        }

        dataSourceName = null;

        return false;
    }

    /// <summary>
    /// Determines whether an attribute is written on a part of a method
    /// </summary>
    /// <param name="attribute">Attribute of the method</param>
    /// <param name="part">Declaration of the part</param>
    /// <returns><see langword="true"/> when the part's declaration holds the attribute</returns>
    private static bool IsWrittenOn(AttributeData attribute, MemberDeclarationSyntax part)
    {
        return attribute.ApplicationSyntaxReference is { } reference
               && reference.SyntaxTree == part.SyntaxTree
               && part.Span.Contains(reference.Span);
    }

    /// <summary>
    /// Start of the compilation
    /// </summary>
    /// <param name="context">Context</param>
    private void OnCompilationStart(CompilationStartAnalysisContext context)
    {
        var dataSourceNames = GetDataSourceNames(context.Compilation);

        if (dataSourceNames.Count == 0)
        {
            return;
        }

        var limit = ConfiguredLimitUtilities.ResolveLimit(ConfiguredLimitUtilities.GetDesignSection(context.Options),
                                                          design => design.MaximumTestMethodDataRows,
                                                          DefaultLimit);

        context.RegisterSyntaxNodeAction(analysisContext => OnMethodDeclaration(analysisContext, dataSourceNames, limit),
                                         SyntaxKind.MethodDeclaration);
    }

    /// <summary>
    /// Analyzing all <see cref="MethodDeclarationSyntax"/> nodes. The compiler gives the symbol of either part of a partial
    /// method the attributes of both parts, so the analysis of each part counts the same rows, and only that of the part
    /// SHARED-DIAG-012 selects reports
    /// </summary>
    /// <param name="context">Context</param>
    /// <param name="dataSourceNames">Name of the data source attribute by data-row class</param>
    /// <param name="limit">Limit that applies</param>
    private void OnMethodDeclaration(SyntaxNodeAnalysisContext context, Dictionary<ISymbol, string> dataSourceNames, int limit)
    {
        if (context.Node is not MethodDeclarationSyntax declaration
            || (declaration.AttributeLists.Count == 0 && declaration.Modifiers.Any(SyntaxKind.PartialKeyword) == false)
            || context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is not { } symbol)
        {
            return;
        }

        var rows = new List<AttributeData>();
        string firstDataSourceName = null;

        foreach (var attribute in symbol.GetAttributes())
        {
            if (TryGetDataSourceName(attribute, dataSourceNames, out var dataSourceName))
            {
                rows.Add(attribute);
                firstDataSourceName ??= dataSourceName;
            }
        }

        if (ConfiguredLimitUtilities.ExceedsLimit(rows.Count, limit) == false)
        {
            return;
        }

        var reportedPart = PartialMemberUtilities.GetReportedPart(declaration,
                                                                  symbol,
                                                                  part => ConfiguredLimitUtilities.ExceedsLimit(rows.Count(row => IsWrittenOn(row,
                                                                                                                                              part)),
                                                                                                                limit),
                                                                  context.Compilation,
                                                                  context.CancellationToken);

        if (reportedPart != null)
        {
            context.ReportDiagnostic(CreateDiagnostic(declaration.Identifier.GetLocation(), rows.Count, limit, firstDataSourceName));
        }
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