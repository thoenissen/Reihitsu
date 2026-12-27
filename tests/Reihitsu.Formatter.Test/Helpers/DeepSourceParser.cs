using System.Runtime.ExceptionServices;
using System.Threading;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Reihitsu.Formatter.Test.Helpers;

/// <summary>
/// Parses sources that nest deeply. Roslyn's parser recurses once per nested documentation element without checking the
/// remaining stack, and an overflow ends the test host with every other test in it. How large the stack of a test thread is
/// depends on the platform, so the parse runs on a thread with a stack of its own
/// </summary>
public static class DeepSourceParser
{
    #region Constants

    /// <summary>
    /// The stack size of the thread that parses a source, far larger than the nesting depth of any test needs
    /// </summary>
    private const int StackSize = 64 * 1024 * 1024;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Parses a source on a thread with a stack of <see cref="StackSize"/>. An exception of the parser reaches the caller
    /// </summary>
    /// <param name="source">The source text</param>
    /// <param name="options">The parse options, or <see langword="null"/> for the default ones</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The syntax tree</returns>
    public static SyntaxTree Parse(string source, CSharpParseOptions options, CancellationToken cancellationToken)
    {
        SyntaxTree syntaxTree = null;
        ExceptionDispatchInfo parseException = null;

        var parser = new Thread(() =>
                                {
                                    try
                                    {
                                        syntaxTree = CSharpSyntaxTree.ParseText(source, options, cancellationToken: cancellationToken);
                                    }
                                    catch (Exception exception)
                                    {
                                        parseException = ExceptionDispatchInfo.Capture(exception);
                                    }
                                },
                                StackSize);

        parser.Start();
        parser.Join();
        parseException?.Throw();

        return syntaxTree;
    }

    #endregion // Methods
}