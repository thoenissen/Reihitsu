using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.CodeFixes.Rules.Spacing;
using Reihitsu.Analyzer.Rules.Spacing;

namespace Reihitsu.Analyzer.Test.Verifiers;

/// <summary>
/// Test execution that runs every spacing analyzer and every spacing code fix at once, taken from the namespaces of the
/// spacing rules so a new rule is covered without a change here
/// </summary>
internal sealed class SpacingRulesVerifierTest : CSharpCodeFixVerifierTest<RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer, RH6006OpeningParenthesisMustBeSpacedCorrectlyCodeFixProvider>
{
    #region Methods

    /// <summary>
    /// Creates an instance of every concrete type in the namespace of the anchor that derives from the given type
    /// </summary>
    /// <typeparam name="T">Base type of the instances</typeparam>
    /// <param name="anchor">A type of the namespace and the assembly to search</param>
    /// <returns>The instances</returns>
    private static List<T> CreateInstances<T>(Type anchor)
    {
        return anchor.Assembly
                     .GetTypes()
                     .Where(type => type.Namespace == anchor.Namespace
                                    && type.IsAbstract == false
                                    && typeof(T).IsAssignableFrom(type))
                     .Select(type => (T)Activator.CreateInstance(type))
                     .ToList();
    }

    #endregion // Methods

    #region AnalyzerTest

    /// <inheritdoc/>
    protected override IEnumerable<DiagnosticAnalyzer> GetDiagnosticAnalyzers()
    {
        return CreateInstances<DiagnosticAnalyzer>(typeof(RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer));
    }

    #endregion // AnalyzerTest

    #region CodeFixTest

    /// <inheritdoc/>
    protected override IEnumerable<CodeFixProvider> GetCodeFixProviders()
    {
        return CreateInstances<CodeFixProvider>(typeof(RH6006OpeningParenthesisMustBeSpacedCorrectlyCodeFixProvider));
    }

    #endregion // CodeFixTest
}