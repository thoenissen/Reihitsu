Role: implementer
Commit: 02f8056
Verdict: #2293: tests pass; #2315: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Issue #2315 proposes two fixes. I chose a fixed thread stack. Mapping a stack overflow to `parse-error` is not possible, because .NET cannot catch a stack overflow.

## thoenissen/Reihitsu#2293

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/FixtureRunner.cs` | New `RegisterFirstOfferedActionsAsync`. It asks the provider for actions on each diagnostic in source order and returns the actions of the first diagnostic that gets any. `RunIterationAsync` uses it instead of `diagnostics[0]`. Summaries of `RunAsync` and `RunIterationAsync` updated (FC-031) | none (no spec covers `Reihitsu.Tooling`); tests from 01 |
| `scripts/README.md` | Status table: `fixed (N action(s), …)` now says `N` counts the actions of the first fixed diagnostic. `no-fix-offered` now means no action for any diagnostic left, and its diff shows the fixes already applied. New paragraph: each iteration fixes the first diagnostic that is offered an action, in source order | keeps the docs true |

`RegisteredActions` keeps its documented meaning: the actions registered for the first fixed diagnostic.

### Policy owners
- `rg -n "RegisterActionsAsync|RegisterCodeFixesAsync" src scripts --glob '*.cs'`:
  - `FixtureRunner` is the runner's only owner of action registration.
  - `DocumentOrderFixAllProvider` and `ReihitsuCodeFixProviderBase` are analyzer code-fix infrastructure, not the runner's policy.

### Production diff size
See *Whole run*.

### Deleted special cases
_N/A._

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2315

### Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/apply-fix/Directory.Build.props` | Sets `RuntimeHostConfigurationOption System.Threading.DefaultStackSize = 67108864` (64 MB). Every thread the runtime starts, thread-pool threads included, then gets a fixed stack instead of the process's `ulimit -s`. Comment explains why | none; tests from 01 |
| `scripts/apply-fix/apply-fix.cs` | Runs `CodeFixRunCommand.ExecuteAsync` through `Task.Run`, so no work runs on the main thread. The main thread's stack is still `ulimit -s`, and the option above does not reach it | none; tests from 01 |
| `scripts/README.md` | One sentence: the runner works on threads with a fixed 64 MB stack, whatever `ulimit -s` the process starts with | keeps the docs true |

Facts behind the approach, measured with a throwaway app in `/tmp/stk` (not committed), recursion depth before `TryEnsureSufficientExecutionStack` fails:
- With `ulimit -s 1024`, thread-pool threads get about 19,000 frames and the main thread about 18,600. At the default 8 MB both get about 171,000. So thread-pool threads follow `ulimit -s`.
- `DOTNET_DefaultStackSize` has no effect on .NET 11.0.1.
- `DOTNET_Thread_DefaultStackSize` and the runtimeconfig option `System.Threading.DefaultStackSize` both give thread-pool threads the configured size under `ulimit -s 1024`. They do not change the main thread.

Manual check: `ulimit -s 1024; scripts/apply-fix.sh --diagnostics-only RH3002 /tmp/deep` on N = 6400 gave `no-diagnostic` for both arms, exit 0, in 17 s. That is the same result as at 8 MB.

Limit: a fixture nested deeply enough to exhaust 64 MB in an unguarded Roslyn parser path (`LanguageParser.ScanType`) still crashes. It now crashes the same way in every environment.

The fix lives in the apply-fix shim, not in `Reihitsu.Tooling`, for two reasons:
- A library's `RuntimeHostConfigurationOption` does not flow into the app's runtimeconfig.
- The thread-pool stack size is a property of the host process.

`scripts/compile-fixture` does not get the same treatment. It remains the follow-up already recorded in 00-lead.md.

### Policy owners
- `rg -n "DefaultStackSize|maxStackSize|new Thread\(" src scripts tests`:
  - The only owner of the runner's stack size is `scripts/apply-fix/Directory.Build.props`.
  - The other hit, `RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests`, is a test thread of its own and is unrelated.

### Deleted special cases
_N/A._

### Disputed tests or scope
- Scope note: the change touches the shim and its props under `scripts/apply-fix/`, which 00-lead.md did not name. It does not touch `Reihitsu.Tooling`. Both are tooling.
- `scripts/format.sh scripts/apply-fix/apply-fix.cs` skips the file as having syntax errors. The cause is the `#:` directives of a file-based app, and the skip existed before this change. The file is formatted by hand.

### Architecture findings
_None._

### Follow-up candidates
_None_ beyond the `compile-fixture.sh` candidate already in 00-lead.md.

## Whole run

### Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 35 insertions(+), 3 deletions(-).
- Outside `src`: `scripts/apply-fix/Directory.Build.props` (+11), `scripts/apply-fix/apply-fix.cs` (+3 −1), `scripts/README.md`.
- New type: none. New method: `FixtureRunner.RegisterFirstOfferedActionsAsync` (private).

### Tests run
- Before the change, `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~FixtureRunnerSeveralDiagnosticsTests|FullyQualifiedName~CodeFixRunCommandSeveralDiagnosticsTests|FullyQualifiedName~ApplyFixScriptDeepNestingTests"`: Failed 9, Passed 4. This matches 01: 6 failed for #2293 and 3 for #2315.
- After the change, the same filter: `Passed! - Failed: 0, Passed: 13, Skipped: 0, Total: 13`.
- `scripts/test.sh --configuration Debug --project tooling` (the whole small tooling project, to check for regressions): `Passed! - Failed: 0, Passed: 485`.
- `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 331`.
