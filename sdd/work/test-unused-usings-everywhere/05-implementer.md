Role: implementer
Commit: c46f6ae
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, handovers 01 to 04, and the accepted change doc `sdd/changes/2026-12/unused-usings-fail-every-build.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `Directory.Build.props` | `EnforceCodeStyleInBuild` set once, unconditioned, with a comment naming the dependency on the `DocumentationFile` of the Debug and Release groups | change doc, *One setting for the repository*; *The rule depends on documentation generation* |
| `.editorconfig` | The `[tests/Reihitsu.Analyzer.Test/**.cs]` section became `[*.cs]` (IDE0005 `error`), comment updated | change doc, *One setting*; *Severity `error`* |
| `src/Reihitsu.Analyzer`, `src/Reihitsu.Core`, `src/Reihitsu.Formatter`, `tests/Reihitsu.Analyzer.Test` `*.csproj` | Per-project `EnforceCodeStyleInBuild` removed (and the Analyzer.Test comment that described it) | change doc, *One setting* |
| `scripts/CodeStyle.props` (new) | The script apps' shared owner: `EnforceCodeStyleInBuild` and `GenerateDocumentationFile`, both `true`, unconditioned | change doc, *The script apps share one owner* |
| `scripts/*/Directory.Build.props` (seven apps) | One `<Import Project="$(MSBuildThisFileDirectory)../CodeStyle.props" />` each, comment extended | same |
| `scripts/README.md` | One paragraph after the intro: the rule, its owners, and that a leftover directive stops a Debug-building script such as `format.sh` | change doc, *Severity `error`*, effect on the scripts |
| 202 `.cs` files in ten projects | Unused `using` directives removed | change doc, *The directives that are unused today are removed* |

How the directives were removed: `dotnet format style Reihitsu.sln --diagnostics IDE0005 --severity error` with the new setting in place, then `scripts/format.sh --force` over the 202 files. `dotnet format` dropped the blank line before a using group when it removed that group's first directive (two files, `BlankLineCollapserTests.cs` and `AnalyzerSelfHostingTests.cs`, RH7207 warnings in the Debug build); `format.sh` restored the separation. Every removed or added line in the C# diff is a `using` directive (the only added lines are the BOM moving to the new first directive); no comment, directive, or other trivia was lost.

Counts: 202 files, exactly the per-project file counts of the change doc's table. The diff removes 251 directive lines. They form 233 contiguous runs, which matches the change doc's 233 "directives": IDE0005 in the build reports one diagnostic per run of adjacent unnecessary directives, so the change doc's column counts diagnostics, not lines. Per project (files / lines): Analyzer 27/46, CodeFixes 36/40, Core 3/4, Formatter 36/39, Tooling 1/1, ArchitectureTests 1/1, Cli.Test 11/13, Formatter.Test 84/104, SelfHosting.Test 1/1, Tooling.Test 2/2. The spec checker may want the change doc's column header to say "diagnostics" (text only; I did not edit the change doc).

## Policy owners
`rg -n "EnforceCodeStyleInBuild|IDE0005" --glob '!**/bin/**' --glob '!**/obj/**' --glob '!sdd/**' .` after the change: the setting is in `Directory.Build.props` (solution) and `scripts/CodeStyle.props` (script apps); the severity is in `.editorconfig` only. The remaining hits are comments, `scripts/README.md`, the tests in `BuildConfigurationTests.cs`, and `squad/deferred/foreign-line-break-inside-delimited-doc-comment.md` (unrelated mention). No per-project copy remains.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 106 files changed, 23 insertions(+), 163 deletions(-) — all `using` removals and the three csproj lines. No new type. New file outside `src`: `scripts/CodeStyle.props`.

## Deleted special cases
_N/A._

## Tests run
All runs are in `timing.log` under `role=implementer`.

- `scripts/build.sh --configuration Debug` before removal: failed with `error IDE0005` in `src/Reihitsu.Core` (the setting takes effect). After removal and `format.sh`: 0 errors. `scripts/build.sh` (Release): 0 warnings, 0 errors.
- `scripts/test.sh --project selfhosting --filter "FullyQualifiedName~Reihitsu.SelfHosting.Test.Repository.BuildConfigurationTests"`: `Passed! - Failed: 0, Passed: 14`.
- `scripts/test.sh` (default run): Analyzer 16799 passed; Formatter 10347; Core 1007; Cli 509 passed, 1 skipped; Architecture 302; Tooling 404; Playground 175; 0 failed. The first attempt was stopped by my own background time limit while the Analyzer tests were still running, not by a failure. The rerun completed.
- Script apps: `dotnet build scripts/<app>/<app>.cs` exits 0 for all seven.

**One-time planted-directive check (decision #6).** I added `using System.Text.RegularExpressions;` as the first line of the file, ran `dotnet build <project> -c <config> --no-incremental`, restored the file, and rebuilt:

| Project | File | Debug planted | Release planted | Restored |
|---|---|---|---|---|
| `src/Reihitsu.Core` | `BlankLineSpacingPolicy.cs` | `(1,1): error IDE0005`, 1 error | `(1,1): error IDE0005`, 2 errors | 0 errors, both configurations |
| `tests/Reihitsu.Core.Test` | `AccessorOrderingUtilitiesTests.cs` | `(1,1): error IDE0005`, 1 error | `(1,1): error IDE0005`, 2 errors | 0 errors, both configurations |
| `scripts/benchmark` (`dotnet build scripts/benchmark/benchmark.cs`) | `benchmark.cs`, after the `#:` lines | `(32,1): error IDE0005` | — (script apps build in Debug) | exit 0 |

The second Release error is `RH7207` (the planted line has no blank line before the next group), which a Release build reports through `TreatWarningsAsErrors`. `Reihitsu.Core.Test` did not enforce code style before this change, so its failing Debug build shows that the root setting reaches it. Every planted file was restored, and `git diff` shows none of them changed beyond the intended removals.

## Disputed tests or scope
_None._ The production paths match the change doc's table. `scripts/README.md` gained one paragraph, which the change doc's statement of the effect on the scripts calls for.

## Architecture findings
_None._

## Follow-up candidates
_None._
