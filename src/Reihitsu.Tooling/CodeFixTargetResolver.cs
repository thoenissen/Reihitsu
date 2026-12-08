using System.Collections.Immutable;
using System.Reflection;

using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Diagnostics;

using Reihitsu.Analyzer.CodeFixes.Rules.Organization;
using Reihitsu.Analyzer.Rules.Organization;

namespace Reihitsu.Tooling;

/// <summary>
/// Resolves a diagnostic ID to the shipped analyzers that report it and, for the code-fix mode, the code fix provider that
/// owns it
/// </summary>
public static class CodeFixTargetResolver
{
    #region Methods

    /// <summary>
    /// Resolves the analyzers and the code fix provider that own the provided diagnostic ID. The ID is the only
    /// stable public handle on these types: analyzer and code fix type names carry no compatibility contract,
    /// and the formatter's structural transforms are internal
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID to resolve</param>
    /// <param name="target">The resolved target when resolution succeeds</param>
    /// <param name="error">The reason resolution failed, naming every candidate that was considered</param>
    /// <returns><see langword="true"/> when exactly one code fix provider owns the ID; otherwise, <see langword="false"/></returns>
    public static bool TryResolve(string diagnosticId, out CodeFixTarget target, out string error)
    {
        return TryResolve(diagnosticId,
                          CreateInstances<DiagnosticAnalyzer>(typeof(RH7101DoNotCombineFieldsAnalyzer).Assembly),
                          CreateInstances<CodeFixProvider>(typeof(RH7101DoNotCombineFieldsCodeFixProvider).Assembly),
                          out target,
                          out error);
    }

    /// <summary>
    /// Resolves the diagnostic ID against explicit candidate sets. The shipped assemblies declare at most one
    /// provider per ID today, so this overload is what makes the zero-candidate and ambiguous-candidate
    /// classifications observable rather than merely written down
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID to resolve</param>
    /// <param name="candidateAnalyzers">Analyzers to consider</param>
    /// <param name="candidateProviders">Code fix providers to consider</param>
    /// <param name="target">The resolved target when resolution succeeds</param>
    /// <param name="error">The reason resolution failed, naming every candidate that was considered</param>
    /// <returns><see langword="true"/> when exactly one code fix provider owns the ID; otherwise, <see langword="false"/></returns>
    public static bool TryResolve(string diagnosticId,
                                  IEnumerable<DiagnosticAnalyzer> candidateAnalyzers,
                                  IEnumerable<CodeFixProvider> candidateProviders,
                                  out CodeFixTarget target,
                                  out string error)
    {
        target = null;

        if (TryResolveAnalyzers(diagnosticId, candidateAnalyzers, out var analyzers, out error) == false)
        {
            return false;
        }

        var providers = candidateProviders.Where(provider => provider.FixableDiagnosticIds.Contains(diagnosticId))
                                          .ToList();

        if (providers.Count == 0)
        {
            error = $"no code fix provider declares '{diagnosticId}' as fixable.";

            return false;
        }

        if (providers.Count > 1)
        {
            var names = string.Join(", ", providers.Select(provider => provider.GetType().Name).OrderBy(name => name, StringComparer.Ordinal));

            error = $"'{diagnosticId}' is claimed by more than one code fix provider: {names}.";

            return false;
        }

        target = new CodeFixTarget(diagnosticId, analyzers, providers[0]);

        return true;
    }

    /// <summary>
    /// Resolves the shipped analyzers that report the provided diagnostic ID, without requiring a code fix provider. The
    /// diagnostics-only mode uses it, so it also resolves a rule that ships no code fix
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID to resolve</param>
    /// <param name="analyzers">The analyzers that report the ID when resolution succeeds</param>
    /// <param name="error">The reason resolution failed</param>
    /// <returns><see langword="true"/> when at least one analyzer reports the ID; otherwise, <see langword="false"/></returns>
    public static bool TryResolveAnalyzers(string diagnosticId, out ImmutableArray<DiagnosticAnalyzer> analyzers, out string error)
    {
        return TryResolveAnalyzers(diagnosticId,
                                   CreateInstances<DiagnosticAnalyzer>(typeof(RH7101DoNotCombineFieldsAnalyzer).Assembly),
                                   out analyzers,
                                   out error);
    }

    /// <summary>
    /// Selects the candidate analyzers that report the diagnostic ID. This is the one statement of which analyzers a
    /// diagnostic ID resolves to, for both modes of the runner
    /// </summary>
    /// <param name="diagnosticId">Diagnostic ID to resolve</param>
    /// <param name="candidateAnalyzers">Analyzers to consider</param>
    /// <param name="analyzers">The analyzers that report the ID when resolution succeeds</param>
    /// <param name="error">The reason resolution failed</param>
    /// <returns><see langword="true"/> when at least one analyzer reports the ID; otherwise, <see langword="false"/></returns>
    private static bool TryResolveAnalyzers(string diagnosticId,
                                            IEnumerable<DiagnosticAnalyzer> candidateAnalyzers,
                                            out ImmutableArray<DiagnosticAnalyzer> analyzers,
                                            out string error)
    {
        error = null;
        analyzers = candidateAnalyzers.Where(analyzer => analyzer.SupportedDiagnostics.Any(descriptor => descriptor.Id == diagnosticId))
                                      .ToImmutableArray();

        if (analyzers.Length == 0)
        {
            error = $"no analyzer reports '{diagnosticId}'.";

            return false;
        }

        return true;
    }

    /// <summary>
    /// Creates one instance of every concrete public type in the assembly that derives from the requested type
    /// </summary>
    /// <typeparam name="T">Base type the instances derive from</typeparam>
    /// <param name="assembly">Assembly to scan</param>
    /// <returns>The created instances</returns>
    private static IEnumerable<T> CreateInstances<T>(Assembly assembly)
        where T : class
    {
        foreach (var type in assembly.GetTypes())
        {
            if (type.IsAbstract
                || type.IsPublic == false
                || typeof(T).IsAssignableFrom(type) == false
                || type.GetConstructor(Type.EmptyTypes) == null)
            {
                continue;
            }

            yield return (T)Activator.CreateInstance(type);
        }
    }

    #endregion // Methods
}