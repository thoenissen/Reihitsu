Role: test implementer
Commit: b1c9189d863e3cf349b303b1a138f5e8ea3b8457
Verdict: #2011: tests written; #2013: no scenario

## thoenissen/Reihitsu#2011

The issue allows a new script or an `apply-fix.sh` mode. The tests choose a new command, because its arguments (one path, no diagnostic ID) and its exit-code meaning (1 = the fixture does not compile) differ from `apply-fix`'s. The prompt carried no intended fix to ignore.

### Command surface the tests assume

- Entry point: `public static class Reihitsu.Tooling.CompileFixtureCommand` with `public static Task<int> ExecuteAsync(string[] args, TextWriter output, TextWriter error, CancellationToken cancellationToken = default)`, the same shape as `CodeFixRunCommand.ExecuteAsync`.
- New constant `Reihitsu.Tooling.ExitCodes.CompileErrors = 1`. `ExitCodes.Success` (0) and `ExitCodes.Error` (2) are reused.
- Wrapper: `scripts/compile-fixture.sh <fixture-file-or-directory> [--lang-version <version>] [--no-install]`, which the architecture tests call through `bash`. Its process exit codes are 0 when everything compiles, 1 when a fixture has a compile error, and 2 when the command cannot run. `dotnet run` also exits with 1 when the build or launch fails, so a shim has to carry the compile-error code through a private value, as `scripts/apply-fix/apply-fix.cs` does with 11.
- Arguments: one positional path, either a file or a directory; `--lang-version <v>` in any position; `--help` / `-h`; a literal `--` ends option parsing. All argument errors go to standard error as `compile-fixture: <message>`, followed by the usage text, and exit with 2:
  - `expected one fixture file or directory.` when no path is given;
  - `expected exactly one fixture file or directory.` when a second path is given;
  - `unknown argument '<arg>'.`;
  - `missing value for --lang-version.`, `--lang-version may only be specified once.`, and `invalid value for --lang-version: '<v>'. Expected a C# language version such as 12, 12.0, latest, or preview.`, the same texts as `apply-fix`.
- Usage, printed for `--help` on standard output with exit 0 (the test asserts these exact two lines):
  `usage: compile-fixture <fixture-file-or-directory> [--lang-version <version>]`
  `       compile-fixture --help`
- Language version: resolved as `apply-fix` resolves it (`LanguageVersionResolver`). Without the option and with `latest`, the newest supported version is used. `preview` is lowered with the single stderr line `compile-fixture: Warning: C# language version 'preview' is newer than the newest supported version 15.0; compiling for 15.0.`, and the run still succeeds.
- Fixture selection: a file argument is compiled under its file name (`D.cs`). A directory argument compiles every `*.cs` below it, nested directories included, ordered ordinally by path, and displays each under its forward-slash path relative to the directory (`nested/B.cs`). Non-C# files are ignored. **Each fixture is compiled in its own project**, so two fixtures that declare the same type do not produce CS0101.
- Compilation: a library compilation, so a fixture with no entry point compiles. References are the framework references, so `List<T>` and `System.Linq` resolve. Parse errors count as compile errors. Warnings are neither printed nor counted.
- Standard output for each fixture: the header `== <display-path> == compiles`, or `== <display-path> == <N> error(s)` followed directly by one line per error in source order, formatted as `<display-path>(<line>,<column>): error <ID>: <message>`, which is the form Roslyn's `Diagnostic.ToString()` gives for a tree parsed with that path. After all fixtures comes the summary `COMPILE-FIXTURE: <F> fixture(s) — <C> compiled, <E> with errors`. A run that cannot start prints no summary.
- Errors that stop the run go to standard error and exit with 2: `compile-fixture: fixture not found: <path as given>` and `compile-fixture: no C# fixture found under <directory>`.

The compiler facts the tests assert (CS0246 at 3,13; CS1002 at 3,23; CS0168 being only a warning; CS8967 under C# 10 and not under C# 11) were checked against a direct `CSharpCompilation` (DLL, trusted-platform references) in a scratch app outside the repository. They do not come from any implementation of the command.

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CompileFixtureCommandTests.ExecuteAsyncReportsACompilingFixtureFileAtSuccessExitCode` | — (tool) | `TemporaryDirectoryFixture`, `CompileFixtureCommand.ExecuteAsync` | fails (no command) |
| `CompileFixtureCommandTests.ExecuteAsyncPrintsTheCompileErrorOfANonCompilingFixtureFile` | — | same | fails |
| `CompileFixtureCommandTests.ExecuteAsyncPrintsTheParseErrorOfAFixtureThatDoesNotParse` | — | same | fails |
| `CompileFixtureCommandTests.ExecuteAsyncPrintsEveryErrorOfAFixtureInSourceOrder` | — | same | fails |
| `CompileFixtureCommandTests.ExecuteAsyncDoesNotPrintOrFailOnAWarning` | — (both sides of the severity condition) | same | fails |
| `CompileFixtureCommandTests.ExecuteAsyncCompilesAgainstTheFrameworkReferences` | — | same | fails |
| `CompileFixtureCommandTests.ExecuteAsyncReportsTheSamePositionForACarriageReturnLineFeedFixture` | — (line-ending variant) | same | fails |
| `CompileFixtureCommandTests.ExecuteAsyncCompilesEveryFixtureBelowADirectory` | — | same | fails |
| `CompileFixtureCommandTests.ExecuteAsyncReportsADirectoryOfCompilingFixturesAtSuccessExitCode` | — | same | fails |
| `CompileFixtureCommandTests.ExecuteAsyncCompilesEachFixtureInItsOwnProject` | — | same | fails |
| `CompileFixtureCommandTests.ExecuteAsyncRejectsAMissingFixturePath` | — | same | fails |
| `CompileFixtureCommandTests.ExecuteAsyncRejectsADirectoryWithoutAFixture` | — | same | fails |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncBeforeCSharp11ReportsTheErrorOfThatVersion` (3 rows) | — | same | fails |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncFromCSharp11CompilesTheFixture` (`11`, `latest`) | — | same | fails |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncWithoutLangVersionCompilesForTheNewestVersion` | — | same | fails |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncLowersPreviewToTheNewestVersionWithAWarning` | — | same | fails |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncRejectsAnInvalidLangVersion` | — | same | fails |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncRejectsAMissingLangVersionValue` | — | same | fails |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncRejectsARepeatedLangVersion` | — | same | fails |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncHelpPrintsUsageAtSuccessExitCode` | — | same | fails |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncRejectsAMissingFixturePathArgument` | — | same | fails |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncRejectsASecondFixturePath` | — | same | fails |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncRejectsAnUnknownOption` | — | same | fails |
| `CompileFixtureCommandArgumentTests.ExecuteAsyncTreatsAnOptionLikeArgumentAfterDoubleDashAsTheFixturePath` | — | same | fails |
| `CompileFixtureWrapperExitCodeTests.BashExitsWithZeroForACompilingFixture` (architecture tests) | — | `FixtureDirectory`, `bash` process | fails (script missing, exit 127) |
| `CompileFixtureWrapperExitCodeTests.BashExitsWithOneAndPrintsTheErrorForANonCompilingFixture` | — | same | fails |
| `CompileFixtureWrapperExitCodeTests.BashExitsWithTwoForAMissingFixture` | — | same | fails |

No test carries a `[Requirement]` tag, because no spec covers the tooling. With the command absent the tooling test project does not compile (CS0103 `CompileFixtureCommand`, CS0117 `ExitCodes.CompileErrors`). Against a temporary stub that only threw, which was never committed, every new tooling test failed at runtime and the other 260 tooling tests passed. The three wrapper tests failed on their exit-code assertions because the script does not exist.

### Not covered, and why

- Top-level statements in a fixture: these tests pin a library compilation, where a top-level program reports CS8805. Spec examples are type declarations, so no test pins either behavior.
- The `--` handling of the wrapper itself (`--no-install` after `--`): `ApplyFixWrapperPositionalArgumentTests` covers that for `apply-fix.sh`. A new wrapper copied from it carries the same loop, but no test pins it for `compile-fixture.sh`.
- `scripts/README.md` and `squad/roles/spec-author.md` (the "parsed only" step): these are documentation, and no test reads them except `MarkdownLinkTests` for links.
- The failure classes in the catalog concern analyzers, code fixes, and formatter phases. None of them reaches a standalone compile command.

### Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.CompileFixtureCommand"
scripts/test.sh --project architecture --filter "FullyQualifiedName~CompileFixtureWrapperExitCodeTests"
```

## thoenissen/Reihitsu#2013

There is no test to write: the issue changes only Markdown process files, and no tool behavior changes. Two existing tests guard its "Done when": `MarkdownLinkTests` checks that every relative link and anchor still resolves, and `SquadNoteReferenceTests` checks that no file outside the notes folder refers to a squad note's Markdown file by path. That test catches a note path copied from the issue into a process file; it does not match a bare note slug such as `2026-11-28-arch-tests-shared-helpers`.

### Commands

```shell
scripts/test.sh --project architecture --filter "FullyQualifiedName~MarkdownLinkTests|FullyQualifiedName~SquadNoteReferenceTests"
```

## Follow-up candidates

_None._
