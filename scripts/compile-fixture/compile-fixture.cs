#:project ../../src/Reihitsu.Tooling/Reihitsu.Tooling.csproj
#:property TargetFramework=net11.0
#:property AssemblyName=Reihitsu.CompileFixture
#:property PublishAot=false
#:property PackAsTool=false

using Reihitsu.Tooling;

var exitCode = await CompileFixtureCommand.ExecuteAsync(args, Console.Out, Console.Error);

// dotnet run also uses process exit code 1 for build and launch failures. Use a private transport code so the
// wrapper can distinguish a fixture that does not compile from a tooling failure.
return exitCode == ExitCodes.CompileErrors ? 11 : exitCode;
