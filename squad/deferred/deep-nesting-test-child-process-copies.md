# Two test classes repeat the code that starts a child process for a stack-overflow test

| | |
|---|---|
| Kind | cleanup |
| Component | tests of deep nesting |

## Input

- `tests/Reihitsu.Analyzer.Test/Base/CodeFixRegistrationProcess.cs`, `GetDotnetHostPath` and `RunAsync`
- `tests/Reihitsu.Cli.Test/EndToEnd/CliDeepNestingEndToEndTests.cs`, `GetDotnetHostPath` and the start of the process

Both find the `dotnet` host, start an assembly in a child process, and read its exit code and output.

## Output today

The copies agree in how they find the host. Checked by reading both.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | rh8401-documents-nothing | #2509 |
