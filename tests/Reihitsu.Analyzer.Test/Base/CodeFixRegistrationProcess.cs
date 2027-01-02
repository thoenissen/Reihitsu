using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.Text;

namespace Reihitsu.Analyzer.Test.Base;

/// <summary>
/// Registers a code fix in a child process, on a thread with a small stack. A stack overflow cannot be caught and ends its
/// process, so in the test host it would end the whole test run instead of failing one test. The child process is this
/// assembly, started through its entry point <see cref="Main"/>, which no test host calls
/// </summary>
internal static class CodeFixRegistrationProcess
{
    #region Constants

    /// <summary>
    /// The stack size of the thread that registers the fix, smaller than the 1.5 MB that the .NET runtime gives a thread pool
    /// thread on Windows
    /// </summary>
    private const int StackSize = 1024 * 1024;

    /// <summary>
    /// The number of lines of the child's error output that a result keeps; the stack trace of an overflow is much longer
    /// </summary>
    private const int MaximumErrorLines = 10;

    #endregion // Constants

    #region Methods

    /// <summary>
    /// Registers the fix of one diagnostic in a child process and waits for it to end
    /// </summary>
    /// <typeparam name="TCodeFix">Type of the code fix provider</typeparam>
    /// <param name="diagnosticId">Diagnostic ID</param>
    /// <param name="source">Source of the document</param>
    /// <param name="diagnosticSpan">Span of the diagnostic</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>
    /// The exit code, the output, which is the number of code actions offered when the exit code is 0, and the first lines of
    /// the error output
    /// </returns>
    internal static async Task<(int ExitCode, string Output, string Error)> RunAsync<TCodeFix>(string diagnosticId,
                                                                                               string source,
                                                                                               TextSpan diagnosticSpan,
                                                                                               CancellationToken cancellationToken)
        where TCodeFix : CodeFixProvider, new()
    {
        var startInfo = new ProcessStartInfo(GetDotnetHostPath())
                        {
                            RedirectStandardInput = true,
                            RedirectStandardOutput = true,
                            RedirectStandardError = true,
                            UseShellExecute = false
                        };

        startInfo.ArgumentList.Add(typeof(CodeFixRegistrationProcess).Assembly.Location);
        startInfo.ArgumentList.Add(typeof(TCodeFix).AssemblyQualifiedName ?? string.Empty);
        startInfo.ArgumentList.Add(diagnosticId);
        startInfo.ArgumentList.Add(diagnosticSpan.Start.ToString(CultureInfo.InvariantCulture));
        startInfo.ArgumentList.Add(diagnosticSpan.Length.ToString(CultureInfo.InvariantCulture));

        // An overflow must not leave a dump behind
        startInfo.Environment["DOTNET_DbgEnableMiniDump"] = "0";

        using (var process = new Process
                             {
                                 StartInfo = startInfo
                             })
        {
            process.Start();

            var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
            var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);

            try
            {
                await process.StandardInput.WriteAsync(source.AsMemory(), cancellationToken).ConfigureAwait(false);

                process.StandardInput.Close();

                await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                process.Kill(entireProcessTree: true);

                throw;
            }

            var output = await outputTask.ConfigureAwait(false);
            var error = await errorTask.ConfigureAwait(false);

            return (process.ExitCode, output.Trim(), string.Join('\n', error.Split('\n').Take(MaximumErrorLines)));
        }
    }

    /// <summary>
    /// Entry point of the child process: reads the source from the standard input, registers the fix, and writes the number of
    /// code actions offered
    /// </summary>
    /// <param name="args">Type of the code fix provider, diagnostic ID, and start and length of the diagnostic</param>
    private static void Main(string[] args)
    {
        var source = Console.In.ReadToEnd();
        var actionCount = 0;
        ExceptionDispatchInfo registrationException = null;

        var thread = new Thread(() =>
                                {
                                    try
                                    {
                                        actionCount = Register(args, source);
                                    }
                                    catch (Exception exception)
                                    {
                                        registrationException = ExceptionDispatchInfo.Capture(exception);
                                    }
                                },
                                StackSize);

        thread.Start();
        thread.Join();
        registrationException?.Throw();

        Console.WriteLine(actionCount);
    }

    /// <summary>
    /// Registers the fix of the diagnostic. The document is parsed before, so the registration has nothing to wait for and
    /// stays on the calling thread
    /// </summary>
    /// <param name="args">Arguments of the child process</param>
    /// <param name="source">Source</param>
    /// <returns>The number of code actions offered</returns>
    private static int Register(string[] args, string source)
    {
        var codeFixType = Type.GetType(args[0], throwOnError: true)
                              ?? throw new InvalidOperationException("Failed to load the code fix provider.");
        var codeFixProvider = Activator.CreateInstance(codeFixType) as CodeFixProvider
                                  ?? throw new InvalidOperationException("The type is no code fix provider.");
        var descriptor = new DiagnosticDescriptor(args[1], "Title", "Message", "Category", DiagnosticSeverity.Warning, true);
        var diagnosticSpan = new TextSpan(int.Parse(args[2], CultureInfo.InvariantCulture), int.Parse(args[3], CultureInfo.InvariantCulture));

        using (var workspace = new AdhocWorkspace())
        {
            var document = workspace.AddProject("Test", LanguageNames.CSharp)
                                    .AddDocument("Test.cs", SourceText.From(source));
            var tree = document.GetSyntaxTreeAsync(CancellationToken.None)
                               .GetAwaiter()
                               .GetResult()
                           ?? throw new InvalidOperationException("Failed to parse the document.");

            if (tree.GetRoot(CancellationToken.None).ContainsDiagnostics)
            {
                throw new InvalidOperationException("The input must parse without a syntax error.");
            }

            var actions = new List<CodeAction>();
            var context = new CodeFixContext(document,
                                             Diagnostic.Create(descriptor, Location.Create(tree, diagnosticSpan)),
                                             (action, _) => actions.Add(action),
                                             CancellationToken.None);
            var registration = codeFixProvider.RegisterCodeFixesAsync(context);

            if (registration.IsCompleted == false)
            {
                throw new InvalidOperationException("The registration must stay on the thread with the small stack.");
            }

            registration.GetAwaiter()
                        .GetResult();

            return actions.Count;
        }
    }

    /// <summary>
    /// Gets the path of the <c>dotnet</c> host that runs this assembly
    /// </summary>
    /// <returns>The host path</returns>
    private static string GetDotnetHostPath()
    {
        var hostPath = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH");

        if (string.IsNullOrEmpty(hostPath) == false && File.Exists(hostPath))
        {
            return hostPath;
        }

        var processPath = Environment.ProcessPath;

        if (processPath != null
            && string.Equals(Path.GetFileNameWithoutExtension(processPath), "dotnet", StringComparison.OrdinalIgnoreCase))
        {
            return processPath;
        }

        return "dotnet";
    }

    #endregion // Methods
}