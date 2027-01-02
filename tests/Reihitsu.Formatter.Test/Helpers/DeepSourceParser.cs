using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// Parses sources that nest deeply. Roslyn's parser recurses once per nested documentation element without checking the
/// remaining stack, and an overflow ends the test host with every other test in it, so <see cref="LargeStackThread"/> runs the
/// parse
/// </summary>
public static class DeepSourceParser
{
    #region Methods

    /// <summary>
    /// Parses a source by <see cref="LargeStackThread"/>. An exception of the parser reaches the caller
    /// </summary>
    /// <param name="source">The source text</param>
    /// <param name="options">The parse options, or <see langword="null"/> for the default ones</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The syntax tree</returns>
    public static SyntaxTree Parse(string source, CSharpParseOptions options, CancellationToken cancellationToken)
    {
        return LargeStackThread.Run(() => CSharpSyntaxTree.ParseText(source, options, cancellationToken: cancellationToken));
    }

    #endregion // Methods
}