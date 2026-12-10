#:project ../../src/Reihitsu.Tooling/Reihitsu.Tooling.csproj
#:property TargetFramework=net11.0
#:property AssemblyName=Reihitsu.TriviaFree
#:property PublishAot=false
#:property PackAsTool=false

using Reihitsu.Tooling;

return await TriviaFreeCommand.ExecuteAsync(args, Console.Out, Console.Error);
