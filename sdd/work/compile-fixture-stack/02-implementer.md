Role: implementer
Commit: (this commit; see `git log -1 -- sdd/work/compile-fixture-stack/02-implementer.md`)
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/compile-fixture/compile-fixture.cs` | Runs `CompileFixtureCommand.ExecuteAsync` through `Task.Run`, so the command never runs on the main thread; comment states why, worded as in `scripts/apply-fix/apply-fix.cs` | Issue goal (tooling; no spec) |
| `scripts/compile-fixture/Directory.Build.props` | Adds `RuntimeHostConfigurationOption` `System.Threading.DefaultStackSize` = 67108864 (64 MB), with a comment, as in `scripts/apply-fix/Directory.Build.props` | Issue goal |
| `scripts/README.md` | One sentence in *The fixture compiler*: the command works on threads with a fixed 64 MB stack whatever `ulimit -s` the process starts with, so a deeply nested fixture gets the same report in every environment (decision 1 in `00-lead.md`) | Issue goal |

## Policy owners
`rg -n "DefaultStackSize|Task.Run\(" scripts src/Reihitsu.Tooling` — owners: `scripts/apply-fix/` (props + shim) and now `scripts/compile-fixture/` (props + shim). No helper in `Reihitsu.Tooling` owns the stack; each file-based shim sets it for its own process, which is the pattern the issue asks to copy. The other `scripts/*/` directories run no fixture compilation through Roslyn on user input and were not changed.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty (no `src` change). Tooling diff: 3 files, 14 insertions, 2 deletions. No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the fix (changes stashed): `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=... scripts/test.sh --no-install --configuration Debug --project tooling --filter "FullyQualifiedName~CompileFixtureScriptDeepNestingTests"` — `Failed: 2, Passed: 0` (assert on `== Deep.cs == compiles`), as the handover says.
- After the fix: `scripts/test.sh --no-install --configuration Debug --project tooling --filter "FullyQualifiedName~CompileFixture"` — `Passed! - Failed: 0, Passed: 30, Skipped: 0, Total: 30`.
- `scripts/test.sh --no-install --project architecture` — `Passed! - Failed: 0, Passed: 331, Skipped: 0, Total: 331`.
- `scripts/format.sh scripts/compile-fixture/compile-fixture.cs` — skipped the file as having syntax errors (the `#:` file-based-app directives); no formatting applied, same as for the apply-fix shim.

## Disputed tests or scope
_None._

## Architecture findings
_None._ (The 64 MB stack setting is now duplicated in two shims' `Directory.Build.props`; both import `scripts/CodeStyle.props`, but moving the option there would also give it to shims that do not need it. Two copies of a one-line option do not meet the *Architecture findings* causes; noted only.)

## Follow-up candidates
_None._
