Role: implementer
Commit: (this commit; see `git log -1 -- sdd/work/trace-deep-nesting/02-implementer.md`)
Verdict: tests pass

The prompt carried no intended fix. The issue body proposes one (`Task.Run` plus the stack setting, optionally in a shared props file); as an `agent-filed` issue it is a proposal, and the shape chosen below follows FC-015 (one owner per policy), not the issue's wording.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/ThreadStack.props` (new) | Sole owner of `RuntimeHostConfigurationOption System.Threading.DefaultStackSize = 67108864` for the script apps, with the reason | none (tool); issue "Done when" |
| `scripts/trace/Directory.Build.props` | Imports `../ThreadStack.props`; header comment names it | same |
| `scripts/trace/trace.cs` | Runs `PipelineTraceCommand.ExecuteAsync` through `Task.Run`, with a comment on why | same |
| `scripts/apply-fix/Directory.Build.props`, `scripts/compile-fixture/Directory.Build.props` | Their private copies of the stack option replaced by the import of `../ThreadStack.props` (behavior unchanged) | FC-015 |
| `scripts/apply-fix/apply-fix.cs`, `scripts/compile-fixture/compile-fixture.cs` | Comment now names `ThreadStack.props` as the stack owner (comment only) | FC-031 |
| `scripts/README.md` | Trace section: one sentence on the fixed 64 MB stack; implementation paragraph names the `ThreadStack.props` import | — |

## Policy owners
`rg -n "DefaultStackSize" scripts src tests` before the change: `scripts/apply-fix/Directory.Build.props`, `scripts/compile-fixture/Directory.Build.props` (two private copies). After: `scripts/ThreadStack.props` only.
`rg -n "Task.Run" scripts`: `apply-fix.cs`, `compile-fixture.cs`, now `trace.cs` (one line per shim entry point; not a shareable policy).

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty (no `src` change). No new type. One new MSBuild file, `scripts/ThreadStack.props`.

## Deleted special cases
_N/A._

## Tests run
```
scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~DeepNesting" --no-install
Passed!  - Failed:     0, Passed:     7, Skipped:     0, Total:     7
scripts/test.sh --project architecture --no-install
Passed!  - Failed:     0, Passed:   331, Skipped:     0, Total:   331
```
The `DeepNesting` filter covers the two new `TraceScriptDeepNestingTests` cases and the existing `ApplyFixScriptDeepNestingTests` and `CompileFixtureScriptDeepNestingTests`, which confirm that the two sibling tools behave the same with the shared import. `scripts/format.sh` skips the three `.cs` shims as syntax-invalid (their `#:` directives), as on `main`. `scripts/lane-check.sh tooling`: confirmed.

## Disputed tests or scope
- Scope: besides the trace app, the change touches `scripts/apply-fix` and `scripts/compile-fixture` (two props files, two comment lines). This replaces their copies of the stack option with the shared `ThreadStack.props` and does not add a third copy. The issue names this option. Their behavior is unchanged, and their deep-nesting tests pass. If the lead wants the narrower shape, the alternative is a third private copy in `scripts/trace/Directory.Build.props`, with the siblings reverted.

## Architecture findings
_None._

## Follow-up candidates
_None._

## Repair round 1

Finding 1 of `04-spec-checker.md` (comment on `scripts/ThreadStack.props`): the header's first sentence no longer claims that the importers are all the apps that parse or format C#. It now lists apply-fix, compile-fixture, and trace as the importers and names trivia-free as an app that parses and formats C# without importing the file. This changes a comment only, so no test was run. Whether trivia-free should import the file is still the open question the issue left unchecked, and it is the lead's to decide.
