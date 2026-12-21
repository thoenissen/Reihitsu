Role: implementer
Commit: (this commit; see `git log -1 -- sdd/work/trace-deep-nesting/09-implementer.md`)
Verdict: tests pass

CI repair round 2, per `00-lead.md` decision 5 (overturns decision 1).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/ThreadStack.props` | Deleted | Decision 5: every script app imports exactly one shared file (`BuildConfigurationTests`) |
| `scripts/apply-fix/Directory.Build.props`, `scripts/apply-fix/apply-fix.cs` | Restored byte-for-byte to the merge base 9d2887a (own 64 MB stack block, comment names `Directory.Build.props`) | Decision 5 |
| `scripts/compile-fixture/Directory.Build.props`, `scripts/compile-fixture/compile-fixture.cs` | Restored byte-for-byte to the merge base 9d2887a | Decision 5 |
| `scripts/trace/Directory.Build.props` | Imports only `CodeStyle.props`; carries its own `System.Threading.DefaultStackSize` = 64 MB block with a comment in the shape of its two siblings | Issue #2389 goal; decision 5 |
| `scripts/trace/trace.cs` | Comment names `Directory.Build.props` instead of `ThreadStack.props` (reflowed to 120 columns) | FC-031 |
| `scripts/README.md` | Trace implementation paragraph: "its local `Directory.Build.props` ... and fixes the thread stack size" instead of naming the shared `ThreadStack.props` | Consistency |

Against `origin/main`, the `scripts/` diff is now only the trace app (`Directory.Build.props`, `trace.cs`) and two README sentences.

## Policy owners
`grep -rn "DefaultStackSize\|ThreadStack" scripts src tests`: `scripts/apply-fix/Directory.Build.props`, `scripts/compile-fixture/Directory.Build.props`, `scripts/trace/Directory.Build.props` — three local owners, as decision 5 chose; no remaining `ThreadStack` reference in scripts, src, or tests.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty (no `src` change). Round delta: 8 files under `scripts/`, 40 insertions, 30 deletions; no new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project selfhosting --filter "FullyQualifiedName~BuildConfigurationTests"`: Passed 22, Failed 0 (includes `EveryScriptAppImportsOneSharedCodeStyleFile` and `SharedScriptFileEnforcesCodeStyleWithDocumentationGeneration`).
- `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~DeepNesting"`: Passed 7, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 331, Failed 0.
- `scripts/format.sh scripts/trace/trace.cs`: formatted 0 of 1 (skipped as syntax error: the file-based app `#:` directives, as on `main`).

## Disputed tests or scope
None. Note for the lead: `squad/notes/2026-12-21-trace-deep-nesting.md` line 56 still describes decision 1's shared `ThreadStack.props`; that file is the lead's, so I left it.

## Architecture findings
None.

## Follow-up candidates
None.
