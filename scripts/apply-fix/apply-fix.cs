#:project ../../src/Reihitsu.Tooling/Reihitsu.Tooling.csproj
#:property TargetFramework=net11.0
#:property AssemblyName=Reihitsu.ApplyFix
#:property PublishAot=false
#:property PackAsTool=false

using Reihitsu.Tooling;

// The command runs on a thread pool thread, whose stack size Directory.Build.props fixes, never on the main thread, whose
// stack is the process's stack limit: a fixture is then classified the same way whatever limit the process started with.
var exitCode = await Task.Run(() => CodeFixRunCommand.ExecuteAsync(args, Console.Out, Console.Error));

// dotnet run also uses process exit code 1 for build and launch failures. Use a private
// transport code so the wrappers can distinguish a non-converging fixture from tooling failure.
return exitCode == ExitCodes.NotConverged ? 11 : exitCode;
