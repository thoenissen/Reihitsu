Role: implementer
Commit: a0ad8fad
Verdict: tests pass

Tooling lane: no spec, so the non-test work follows thoenissen/Reihitsu#2175 (`agent-filed`, proposal goals) and the test implementer's contract (`01-test-implementer.md`). My prompt carried no intended fix or verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/TriviaFreeCommand.cs` (new, public) | Arguments (`--help`/`-h`, `--`, unknown option), defaults (`src/` of the nearest ancestor with `Reihitsu.sln`, and the Scruffy URL), corpus checks before measuring, shallow `git clone --depth 1` of an argument containing `://` into a temp dir (deleted afterwards, short commit named in the report), file selection, parallel measurement, per-corpus report, `TRIVIA-FREE:` line, exit codes `Success`/`Error` | #2175 Work 1; test contract |
| `src/Reihitsu.Tooling/TriviaFreeMeasurement.cs` (new, internal) | Per file: skip check, comment/region removal, directive exclusion, M, A/B through `ReihitsuFormatter.FormatSyntaxTree` after `GetDocumentSkipReason`, validity, normalized comparison, per-gap differences with kind, owner node kind, line, and M/B/A examples | harness `Program.cs` |
| `src/Reihitsu.Tooling/TriviaFreeCommentRemover.cs` (new, internal) | The harness's `CommentRemover`, ported | harness |
| `src/Reihitsu.Tooling/TriviaFreeMinifier.cs` (new, internal) | The harness's `Minify`/`NeedsSpace`, ported | harness |
| `src/Reihitsu.Tooling/TriviaFreeFileResult.cs`, `TriviaFreeGapDifference.cs`, `Enumerations/TriviaFreeFileStatus.cs`, `Enumerations/TriviaFreeGapKind.cs` (new, internal) | Result data | – |
| `scripts/trivia-free.sh`, `scripts/trivia-free/trivia-free.cs`, `scripts/trivia-free/Directory.Build.props` (new) | Wrapper (`--no-install`, `--`) and thin file-based shim, as `compile-fixture.sh`; exit 0 or 2, no private transport code needed since the command has no exit code 1 | #2175 Work 1 |
| `scripts/README.md` | Table row, example, section *The trivia-free measurement* | #2175 Work 1 |
| `sdd/policy.md` | Section *Formatter completeness* (goal, measurement, ordinary-syntax gap = core work, trivia in an unusual gap = rare case, milestone `Backlog`); title extended | #2175 Work 2 |
| `.claude/commands/coordinator.md` | `finish` step 2: *Formatter completeness* item next to the previous release's figure; close-out keeps the `TRIVIA-FREE:` line in the `Status` line so the next check finds it | #2175 Work 3 |

Gap class in the report = gap kind + syntax kind of the smallest node holding both tokens (`blank-missing in Block`), sorted by occurrences; per class the first 5 files and one example (shortest M fragment of at least 25 characters). The harness's prose classes (`classify.py`, GAP/AUTHORED) are not ported: they are hand-written judgments, not a measurement.

Reproduction (Done-when 1): ran this commit's measurement files copied onto a detached worktree of `69c6a114` (removed afterwards), corpora `git archive 69c6a114 src` and the Scruffy clone (`42aefdfcf994`): `src`: files 968, excluded 2, measured 966, passed 5 (0.5 %); Scruffy: files 893, skipped as generated 1, excluded 7, measured 885, passed 5 (0.6 %); `TRIVIA-FREE: 10 / 1851 passed (0.5 %)` — exactly the 2026-12-08 numbers. Gap counts also match: `blank-missing in CompilationUnit` 922+794 = 1,716 occurrences in 920+791 = 1,711 files (G1), `blank-missing in FileScopedNamespaceDeclaration` 955+878 = 1,833 (G2). On this branch's head the default run gives `TRIVIA-FREE: 10 / 1864 passed (0.5 %)` (src has 981 files now) in about 33 s.

## Policy owners
- Formatting entry point and skip: `rg -n "GetDocumentSkipReason|FormatSyntaxTree" src --glob '*.cs'` — owners `ReihitsuFormatter.GetDocumentSkipReason`/`FormatSyntaxTree` (reused), callers `FormatCommandHandler`, `PipelineTraceCommand`.
- Language version: `rg -n "MaxSupportedLanguageVersion" src` — `LanguageVersionResolver.MaxSupportedLanguageVersion` (reused, as `CompileFixtureCommand` and the CLI default).
- CLI file selection: `rg -n '"\.g\.cs"|Designer\.cs|"bin"|"obj"' src tests --glob '*.cs'` — owners `Reihitsu.Cli.GeneratedFileUtilities.IsGeneratedFile` (internal) and `FormatCommandHandler.IsInBuildOutputDirectory` (private); existing restatements in `tests/Reihitsu.ArchitectureTests` (`BuildOutputDirectories`, `SelfReferentialTrackerReferenceTests._generatedFileSuffixes`). Not reusable without a production change — see *Architecture findings*; `TriviaFreeCommand.SelectFiles` restates both rules.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 8 files changed, 1858 insertions(+) — all under `src/Reihitsu.Tooling/` (tooling, not production by the lane table). New types: `TriviaFreeCommand` (public), `TriviaFreeMeasurement`, `TriviaFreeCommentRemover`, `TriviaFreeMinifier`, `TriviaFreeFileResult`, `TriviaFreeGapDifference`, `TriviaFreeFileStatus`, `TriviaFreeGapKind` (internal). No change under `src/Reihitsu.Cli` or any other shipped project. `scripts/lane-check.sh tooling` on a0ad8fad: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~TriviaFreeCommand"` — Passed 24, Failed 0 (both test classes; they failed with CS0103 before).
- `scripts/test.sh --configuration Debug --project tooling` — Passed 333, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture` — Passed 282, Failed 0.
- `scripts/build.sh --configuration Debug` — 0 errors, 1 warning (below).

## Disputed tests or scope
- **Release build warning for the cleaner:** `TriviaFreeCommand.cs`, `RunGitAsync`: `S4036 Use an absolute path for this command` on `new ProcessStartInfo("git")`. Under Release (`TreatWarningsAsErrors`) it is an error, so `dotnet run -c Release` of the shim fails until it is resolved; the wrapper therefore runs the shim in the default configuration, like the other shims. The test file `TriviaFreeCommandArgumentTests.cs` starts `git` the same way.
- **Scope note:** the issue names one script; the C# side is about 1,850 lines across 8 new types (the harness's logic split into repo-style types). No public member beyond `TriviaFreeCommand.ExecuteAsync`; no new package or project reference.
- **Default `src/` corpus resolution** is my choice (tooling-internal): the nearest ancestor of the current directory holding `Reihitsu.sln`, else `src/` under the current directory. Untested (needs the network and the repository root), as the test handover states.

## Architecture findings
- **CLI file selection restated in `Reihitsu.Tooling`.** Components: `Reihitsu.Cli` (`GeneratedFileUtilities.IsGeneratedFile`, `FormatCommandHandler.IsInBuildOutputDirectory`) and `TriviaFreeCommand.SelectFiles`. Shared decision: which `*.cs` files below a directory `reihitsu-format` formats (not in a `bin`/`obj` segment below the root; not `.Designer.cs`/`.g.cs`/`.g.i.cs`). The CLI's checks are internal/private and `Reihitsu.Tooling` does not reference `Reihitsu.Cli`; reusing them needs a project reference, `InternalsVisibleTo("Reihitsu.Tooling")` in `src/Reihitsu.Cli/Properties/AssemblyInfo.cs`, and `IsInBuildOutputDirectory` made internal — about 3 lines, which I built and tested, then reverted, because they are production paths and the lane check gives *no lane* for production next to tooling without a change doc. The restatement is the narrow fix; its XML summary names the CLI as the owner. The same rule is already restated twice in `tests/Reihitsu.ArchitectureTests`.

## Follow-up candidates
- Move the CLI's file selection (bin/obj segments, generated-file names) to one owner that the CLI, `Reihitsu.Tooling`, and the architecture tests share (for example in `Reihitsu.Core`, or `InternalsVisibleTo` as above), and delete the restatements — structural cause: one rule stated in four places.
