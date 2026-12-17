Role: implementer
Commit: aa91db0
Verdict: tests pass

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `scripts/lib/timing.sh` (new, mode 100755) | Sourced helper, the single owner of the timing log: `reihitsu_timing_enabled` (opt-in check on `REIHITSU_TIMING_LOG`), `reihitsu_timing_now` (epoch and UTC ISO start), `reihitsu_timing_write` (appends one tab-separated line in the pinned key order, role from `SQUAD_ROLE`; a failed append is reported on stderr and never changes the exit code), `reihitsu_timing_run_test` (passes stdout through line by line, reads the last `Passed!`/`Failed!` summary into three counts or `-`, returns the command's exit code; no temp file, Bash 3.2 compatible) | Contract in `01-test-implementer.md`, decision 3 |
| `scripts/test.sh` | Command built once per project; without the log variable it runs exactly as before (stdout stays a terminal); with it, runs through `reihitsu_timing_run_test`, writes one line per project (`scope` `full`/`focused`), then exits with `dotnet`'s code on failure | same |
| `scripts/build.sh` | Same opt-in split; one line per build with `project=Reihitsu.sln`, `scope=-`, counts `-`; exit code kept | same |
| `scripts/usage.sh` | `context_of` adds `duration_seconds` (floor of whole seconds between the earliest and latest response over all prompts and tiers, millisecond-exact; `null` without a response); Markdown spawn table gains a `Duration` column (`H:MM:SS`, unpadded hours, no 24 h wrap) on every tier row; header comment updated | same |
| `scripts/README.md` | New section *The timing log* (variables, line format, opt-in, pipe note); script table rows for `build.sh`/`test.sh` link it; *The usage report* gains a *Duration* bullet and `duration_seconds` | Issue "Done when" |
| `squad/notes/README.md` | Form gains a `Time` section; a rule *Every run's note carries its time* names both sources | Issue "Done when" |
| `squad/lead.md` | Section 8, step 4: the `Time` section comes from the `Duration` column of `usage.sh` and from `sdd/work/<slug>/timing.log`, read before the folder is deleted | Issue "Done when" |
| `squad/README.md` | *Rules for every role*: run `build.sh`/`test.sh` with `SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=<repo root>/sdd/work/<slug>/timing.log`; the log is never staged | Needed for the log to have content (see *Disputed tests or scope*) |

## Policy owners

- `rg -n "fromdateiso8601|Passed!|date -u" scripts src/Reihitsu.Tooling`: no owner before this change; after it, the summary parsing and timing line exist only in `scripts/lib/timing.sh`, the timestamp arithmetic only in `scripts/usage.sh` (`epoch_ms`).

## Production diff size

`git diff --shortstat origin/main...HEAD -- src scripts`: 5 files changed, 198 insertions(+), 17 deletions(-) (no `src` change). New file: `scripts/lib/timing.sh`. No new C# type.

## Deleted special cases

_N/A._

## Tests run

- `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~TimingLogTests|FullyQualifiedName~UsageScript"` — after the change: `Passed! - Failed: 0, Passed: 21`.
- `scripts/test.sh --configuration Debug --project tooling` — `Passed! - Failed: 0, Passed: 386`.
- `scripts/test.sh --configuration Debug --project architecture` — `Passed! - Failed: 0, Passed: 302` (covers the executable mode of `scripts/lib/timing.sh`, the Markdown anchors, the note-reference rule).
- Real `dotnet` smoke check: `REIHITSU_TIMING_LOG=/tmp/tl.log SQUAD_ROLE=implementer scripts/test.sh --configuration Debug --project core` wrote `start=2026-12-17T20:01:05Z seconds=14 script=test.sh project=Reihitsu.Core.Test configuration=Debug scope=full result=success passed=1007 failed=0 skipped=0 role=implementer` (tab-separated), so the summary regex matches the real VSTest output.
- `bash -n` on `test.sh`, `build.sh`, `lib/timing.sh`: no syntax error. `shellcheck` is not installed here.

Not done for the first step: I did not re-run the handed-over tests on the unchanged tree before editing; the test implementer's handover records the 17 failures on 4747152.

## Slowest test classes (decision 2)

Command, run on ff3cbe4 with `main`'s `test.sh` (started before my edits):

```shell
scripts/test.sh --project analyzer --logger "trx;LogFileName=analyzer.trx" --results-directory /tmp/trx-measure
```

Aggregated with a throwaway Python script (sum of `UnitTestResult/@duration` per `TestMethod/@className`; not committed). Release, cloud sandbox. 16,492 tests passed in 619 classes; `dotnet test` reported 11 m 39 s, the whole command 12 m 27 s real (20 m 56 s user); the per-test durations sum to 1,791 s because the tests run in parallel, so a class's sum is its CPU-side share, not wall time it alone adds.

| # | Class (`Reihitsu.Analyzer.Test.` omitted) | Tests | Summed seconds |
|---|---|---|---|
| 1 | `Formatting.ParameterListLayoutCodeFixCostTests` | 3 | 63.2 |
| 2 | `Formatting.RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests` | 169 | 43.3 |
| 3 | `Formatting.RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests` | 234 | 34.5 |
| 4 | `Formatting.RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests` | 2 | 33.1 |
| 5 | `Formatting.RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests` | 90 | 32.4 |
| 6 | `Formatting.RH5404ElementMustNotBeOnSingleLineAnalyzerTests` | 182 | 32.1 |
| 7 | `Formatting.RH5403StatementMustNotBeOnSingleLineAnalyzerTests` | 142 | 28.0 |
| 8 | `Formatting.RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests` | 121 | 28.0 |
| 9 | `Formatting.RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzerTests` | 81 | 27.4 |
| 10 | `Formatting.RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests` | 153 | 23.5 |
| 11 | `Design.RH2001PrivateAutoPropertiesShouldNotBeUsedTriviaTests` | 213 | 23.1 |
| 12 | `Formatting.RH3202ExpressionStyleMethodsShouldNotBeUsedChainedMemberTests` | 62 | 23.1 |
| 13 | `Ordering.RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzerTests` | 159 | 23.0 |
| 14 | `Formatting.RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixCostTests` | 1 | 22.1 |
| 15 | `Ordering.RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsAnalyzerTests` | 91 | 21.1 |
| 16 | `Formatting.RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzerTests` | 108 | 20.7 |
| 17 | `Formatting.RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzerTests` | 126 | 20.6 |
| 18 | `Formatting.RH7101DoNotCombineFieldsCommentAndDirectiveTests` | 160 | 20.6 |
| 19 | `Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests` | 50 | 20.5 |
| 20 | `Formatting.RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests` | 121 | 20.0 |

Caveats: for about 3 of the 12 minutes my Debug test runs of `core`, `tooling`, and `architecture` ran on the same machine, so the absolute numbers are somewhat high. The command's final exit code was 2 with `test.sh: line 172: unexpected EOF`: I edited `test.sh` while that run's Bash was still reading it; the test run itself had already passed and written the TRX file, and the committed script parses (`bash -n`) and passes its tests.

## Disputed tests or scope

- **Scope (small):** `squad/README.md` gains one rule so roles actually set `SQUAD_ROLE` and `REIHITSU_TIMING_LOG`; without it the log stays empty and the lead's `Time` section has no source. The issue's proposal 1 says a squad run points the log into `sdd/work/<slug>/` but names no file for that. The log is left untracked, so a run continued in a fresh session has only the lines written since; the note form says so. The lead may instead choose to commit the log with each stage push.
- **Behavior note:** with the log on, `dotnet test` writes to a pipe instead of a terminal (needed to read the summary without a temp file), so terminal colors are lost in that mode only; documented in `scripts/README.md`. With the log off, the invocation is unchanged.

## Architecture findings

_None._

## Follow-up candidates

_None._
