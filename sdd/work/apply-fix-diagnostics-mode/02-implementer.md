Role: implementer
Commit: 24560d6
Verdict: test disputed

The tooling tests all pass (306/306). The verdict is `test disputed` because the architecture project, which is part of the default run, fails on literals in the test implementer's new test file; see *Disputed tests or scope*. My prompt carried no intended fix or suspected cause.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/CodeFixRunCommand.cs` | Parses `--diagnostics-only` (once only; together with `--max-iterations` it is an argument error); third usage line. `ExecuteCoreAsync` keeps the directory and fixture checks both modes share, then branches to `ExecuteCodeFixAsync` (the former body, unchanged output) or the new `ExecuteDiagnosticsAsync` (header `<id> -> <analyzers>`, per-arm `WriteDiagnosticsReport`, `FormatDiagnostic`, `WriteDiagnosticsSummary`). Exit code goes through the existing `GetExitCode`. New `TryParseDiagnosticsOnly` and `GetAnalyzerNames` | issue goal 1; interface from 01-test-implementer.md (decision 1) |
| `src/Reihitsu.Tooling/CodeFixTargetResolver.cs` | New public `TryResolveAnalyzers(id, out analyzers, out error)`. The private overload over candidate analyzers now owns the condition "no analyzer reports '<id>'", and `TryResolve` reuses it | same |
| `src/Reihitsu.Tooling/FixtureRunner.cs` | New `CollectDiagnosticsAsync` (same normalization, parse check, `CreateDocument`, and AD0001 handling as `RunAsync`; outcome `Reported` / `NoDiagnostic` / `AnalyzerFailure` / `ParseError`). `AnalyzeAsync` now takes the analyzers instead of a `CodeFixTarget`. The ID filter and source-order sort moved into `SelectDiagnostics`, which both paths share. Its ordering is unchanged: a stable sort by start, so the code-fix mode still fixes the same first diagnostic | same |
| `src/Reihitsu.Tooling/FixtureDiagnosticsResult.cs` | New type: `Outcome`, `Diagnostics` | same |
| `src/Reihitsu.Tooling/Enumerations/FixtureOutcome.cs` | New member `Reported`, used only by the diagnostics-only mode | same |
| `scripts/apply-fix.sh` | Header comment names the mode and its 0/2 exit codes. No code change: the wrapper already forwards the option and maps 0/2 | issue goal 1 |
| `scripts/README.md` | Script table row, an example line, and a new `### Diagnostics only` subsection (purpose, argument rules, shared behavior, sample output, line format, status table, exit codes). The existing implementation paragraph now sits under `### Implementation`, so it does not fall under the new subsection | issue goal 1 (documentation) |
| `squad/roles/skeptic.md` | *Executing a question*: a bullet for the mode, for a rule's diagnostics, including a rule without a code fix | issue goal 2 |
| `squad/roles/spec-author.md` | Step 8, both example-checking bullets: the mode for the diagnostics of a rule without a code fix | issue goal 2 |
| `squad/roles/issue-manager.md` | Line 27, the "before" output of a follow-up issue: names `--diagnostics-only` for the diagnostics of a rule without a code fix (adjacent fix the lead took in) | issue goal 2 |
| `squad/lead.md` | Section 5, *Reachable "after" outputs*: names the mode. Section 3, *Intake check*: names the mode for a rule without a code fix, and drops "such as a diagnostic of a rule without a code fix" from the inputs no script runs (see scope) | issue goal 2 |

Checked end to end through the wrapper: `scripts/apply-fix.sh --diagnostics-only RH8011 <dir>` on an undocumented public enum listed `Direction.cs(1,13)-(1,22): RH8011: Non-private enums must be documented` under LF and CRLF and exited 0. Adding `--max-iterations 2` printed the refusal and the three usage lines and exited 2.

## Policy owners
- `rg -n "no analyzer reports" src` → only `CodeFixTargetResolver.TryResolveAnalyzers` (private overload), now shared by both modes.
- `rg -n "AnalyzerFailureDiagnosticId|AD0001" src/Reihitsu.Tooling` → `FixtureRunner` only (constant, `RunIterationAsync`, `CollectDiagnosticsAsync`).
- `rg -n "GetDirectoryFixtures|TryParseLanguageVersion" src/Reihitsu.Tooling` → owners unchanged in `CodeFixRunCommand`, reused by the new mode through `ExecuteCoreAsync` and the shared parser.
- Diagnostic ordering and filtering: `FixtureRunner.SelectDiagnostics`, the one owner for both paths.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 5 files changed, 375 insertions(+), 39 deletions(-). New types: `FixtureDiagnosticsResult` and the enum member `FixtureOutcome.Reported`. New public members: `FixtureRunner.CollectDiagnosticsAsync`, which the tests pin, and `CodeFixTargetResolver.TryResolveAnalyzers`.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project tooling` → `Passed! - Failed: 0, Passed: 306, Total: 306`
- `scripts/test.sh --configuration Debug --no-build --project tooling --filter "FullyQualifiedName~FixtureRunnerDiagnosticsTests|FullyQualifiedName~CodeFixRunCommandDiagnosticsOnlyTests|FullyQualifiedName~CodeFixRunCommandLanguageVersionTests"` → `Passed! - Failed: 0, Passed: 41, Total: 41`
- `scripts/build.sh` (Release) → exit 0, no warnings. My first build had three errors in new code (RH2009 on `TryParseArgument`, S4136 overload adjacency, RH5603 trailing newline), and I fixed them before committing.
- `scripts/test.sh --project tooling` (Release) → `Passed! - Failed: 0, Passed: 306, Total: 306`
- `scripts/test.sh --project architecture` → `Failed! - Failed: 1, Passed: 281, Total: 282` (`TestSourcesQuoteNoResourceText`; see below)
- `scripts/format.sh` over the five changed source files → `Formatted 0 of 5 file(s).`
- `scripts/lane-check.sh tooling --head worktree` → `LANE CHECK: confirmed — claimed tooling, diff needs tooling`

## Disputed tests or scope
- **`Reihitsu.ArchitectureTests` … `TestSourcesQuoteNoResourceText` fails on the new test file.** It reports 6 literals in `tests/Reihitsu.Tooling.Test/Unit/CodeFixRunCommandDiagnosticsOnlyTests.cs` that quote resource texts: lines 117 (`Non-private enums must be documented`), 146, 183, 184, 185, and 216 (`Do not combine fields`). The architecture rule asks for such text to be read through the resource class instead. The fix is in the test inputs and expected outputs, which I must not change. It is for the test implementer, for example by building the expected lines from the analyzer's resource or descriptor message. Production code cannot make this test pass. It is part of the default run, so the validator will fail until it is routed.
- **Scope, `squad/lead.md` intake check.** The issue names lead.md for the "Before" lines. With the mode in place, the intake-check sentence "Every other issue has an input no script runs, such as a diagnostic of a rule without a code fix, and gets no intake check" would no longer be true. I named the mode there and dropped that example. This means the lead now runs an intake check for a diagnostic of a rule without a code fix. That is a process change beyond the "Before" lines; the lead decides whether to keep it.
- **Scope, public surface of `Reihitsu.Tooling`.** It gains `CodeFixTargetResolver.TryResolveAnalyzers` (public, alongside the public `TryResolve`) besides the API the tests pin. This is tooling-internal; the project is non-packable.

## Architecture findings
_None._

## Follow-up candidates
_None._ The issue-manager.md candidate was taken in as an adjacent fix by the lead and is done (see *Changes*). The lead kept the `squad/lead.md` intake-check change and `TryResolveAnalyzers`, and routed the architecture-test literals to the test implementer.
