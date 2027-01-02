#:project ../../src/Reihitsu.Tooling/Reihitsu.Tooling.csproj
#:property TargetFramework=net11.0
#:property AssemblyName=Reihitsu.CompileFixture
#:property PublishAot=false
#:property PackAsTool=false

using Reihitsu.Tooling;

// The command runs on a thread pool thread, whose stack size Directory.Build.props fixes, never on the main thread, whose
// stack is the process's stack limit: a fixture then compiles to the same report whatever limit the process started with.
var exitCode = await Task.Run(() => CompileFixtureCommand.ExecuteAsync(args, Console.Out, Console.Error));

// dotnet run also uses process exit code 1 for build and launch failures. Use a private transport code so the
// wrapper can distinguish a fixture that does not compile from a tooling failure.
return exitCode == ExitCodes.CompileErrors ? 11 : exitCode;
