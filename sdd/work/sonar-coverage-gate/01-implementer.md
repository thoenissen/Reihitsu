Role: implementer
Commit: a19972a
Verdict: tests pass

The prompt carried no intended fix or suspected cause beyond the issue text; the issue's hypothesis about `binaries/` was checked and is not the cause (see below).

## Cause established

Reproduced the workflow's *Test* step locally (`dotnet-coverage` 18.12.0, Release build from `scripts/build.sh`, same `dotnet test` arguments) and read the XML reports with a small script that lists, per module, the line ranges of one source file.

- `Reihitsu.Core.Test` alone: one `Reihitsu.Core.dll` module (id `3613EC3B…`). `BlankLineSpacingPolicy.cs` has ranges only on statement lines, all `covered="yes"`; brace lines have no range at all, because the Release build emits no sequence points on braces.
- `Reihitsu.Tooling.Test` alone: every product assembly appears **twice** — `Reihitsu.Core`, `Reihitsu.Analyzer`, `Reihitsu.Analyzer.CodeFixes`, `Reihitsu.Formatter`, `Reihitsu.Tooling` — plus `Reihitsu.ApplyFix.dll` and `verify-text-only.dll`. The first copy is the Release build (same id `3613EC3B…`). The second (e.g. Core id `AE409E16…`, 0.35 % line coverage; Formatter 0 %) is a Debug build: its ranges include every brace line (`{` at 24, `}` at 28, 39, 43, 48, 53, 57, … of `BlankLineSpacingPolicy.cs`), almost all `covered="no"`.
- Origin of the second copy: `dotnet-coverage collect` instruments every child process. Tooling tests run the file-based apps under `scripts/` (`apply-fix.sh`, `verify-text-only.sh`) through `dotnet run`, which builds them and the Reihitsu projects they reference in Debug into `~/.local/share/dotnet/runfile/<app>-<hash>/bin/debug/` (found there: `Reihitsu.Core.dll`). `binaries/` is used only as build-time analyzers (`Directory.Build.props`) and never appears as a module.
- Effect in SonarCloud: statement lines are hit in the Release copy, so they read covered; brace lines exist only in the Debug copy, with 0 hits, so they read uncovered. This matches the issue's observation exactly (every uncovered new line is a brace line whose statements are hit; `LabelColonSpacingUtilities.cs`, `FixtureRunner.cs` 503/505/509/512 are in Core and Tooling, both duplicated).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `.github/dotnet-coverage.settings.xml` (new) | dotnet-coverage settings: `ModulePaths/Include` = `.*[\\/]bin[\\/]Release[\\/].*`, so only modules of the workflow's Release build are measured; comment states why | thoenissen/Reihitsu#2381 |
| `.github/workflows/SonarCloud.yml` | *Test* step passes `--settings .github/dotnet-coverage.settings.xml` to `dotnet-coverage collect`; one comment line pointing at the settings file | thoenissen/Reihitsu#2381 |

The file is named `dotnet-coverage.settings.xml` because `.gitignore` line 147 ignores `coverage*.xml`.

Verification with the settings, full workflow loop over all six projects plus `dotnet-coverage merge` (all tests passed; 10 min locally):
- Tooling report: the six Release modules keep their ids and identical coverage; the Debug copies, `ApplyFix` and `verify-text-only` are gone.
- Merged `coverage.xml`: one module per assembly; product line coverage Core 96.98 %, Formatter 98.03 %, Analyzer 96.50 %, CodeFixes 95.59 %, Cli 89.93 %, Tooling 89.88 %, Playground 98.23 %.
- `BlankLineSpacingPolicy.cs`, `LabelColonSpacingUtilities.cs`, `RH5029…Analyzer.cs`: every listed line covered; `FixtureRunner.cs` 504–515: covered, braces 503/505/509/512 no longer listed.

What is not proven locally: the gate result on SonarCloud itself; that shows only on the PR's `sonarcloud` job. No maintainer choice about the gate is needed by this evidence.

## Policy owners
_N/A_ — no C# policy touched. `rg "dotnet-coverage|SonarCloud.yml"` over `*.md`/`*.cs`: only `tests/Reihitsu.ArchitectureTests/General/TestScriptProjectSelectionTests.cs`, which parses the test loop; it passes.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty (no production change). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 331, Skipped: 0, Total: 331`
- `scripts/lane-check.sh tooling`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`
- Workflow loop with settings (local `dotnet-coverage`): Analyzer 17047 passed, Formatter 10722, Core 1077, Cli 639 (+1 skipped), Tooling 485, Playground 175.

## Disputed tests or scope
_None._ The cleaner has nothing to do: no C# or build file changed.

## Architecture findings
_None._

## Follow-up candidates
_None._
