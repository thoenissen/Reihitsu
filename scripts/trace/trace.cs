#:project ../../src/Reihitsu.Cli/Reihitsu.Cli.csproj
#:property TargetFramework=net11.0
#:property AssemblyName=Reihitsu.Trace
#:property PublishAot=false
#:property PackAsTool=false

using Reihitsu.Cli.Diagnostics;

// The command runs on a thread pool thread, whose stack size Directory.Build.props fixes; the main thread's stack
// follows the process's stack limit (ulimit -s) instead.
var exitCode = await Task.Run(() => PipelineTraceCommand.ExecuteAsync(args, Console.Out, Console.Error));

// dotnet run also uses process exit code 1 for build and launch failures. Use a private
// transport code so the wrappers can distinguish trace exhaustion from tooling failure.
return exitCode == Reihitsu.Cli.ExitCodes.FormattingNeeded ? 11 : exitCode;
