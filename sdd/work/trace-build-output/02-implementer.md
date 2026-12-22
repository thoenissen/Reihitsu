Role: implementer
Commit: ea38713 (the state the work started from; the change is in this handover's own commit)
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/trace.sh` | Builds the trace app with `dotnet build` and that build's standard output sent to standard error, exits 2 when the build fails, then runs the app with `dotnet run --no-build` | none (a tool) |
| `scripts/README.md` | *Formatter pipeline trace* states what standard output carries, where the build's diagnostics go, and the result of a failed build | none |

## Policy owners
Which stream build output goes to: `rg -n "dotnet (run|build)" scripts --glob '*.sh'`. Each wrapper that starts an app calls `dotnet run` itself, and `scripts/lib/` holds no shared helper. The other seven are out of scope (`00-lead.md`, decision 1).

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty; nothing under `src` and no new type.

## Deleted special cases
_N/A._

## Tests run
All with `--configuration Debug`.

| Command | Result |
|---|---|
| `scripts/test.sh --project tooling --filter "FullyQualifiedName~TraceScriptBuildOutputTests"`, with the old `trace.sh` | 3 failed, as handed over (run after the change was written, by temporarily restoring the old script) |
| `scripts/test.sh --project tooling --filter "FullyQualifiedName~TraceScriptBuildOutputTests\|FullyQualifiedName~TraceScriptDeepNestingTests"` | 5 passed |
| `TraceScriptDeepNestingTests` with `CustomBeforeMicrosoftCommonTargets` set to the handover's `real.targets` | 2 passed |
| `scripts/test.sh --project architecture` | 331 passed |

`trace.sh` by hand on an unformatted one-line file, `--passes 1`:

- Standard output is byte-identical to the old script's in a plain run, in a run with an empty app cache (`XDG_DATA_HOME` set to an empty directory), and under the `real.targets` injection, where the 507 warning lines are on standard error.
- A missing file and `--passes 0` exit 2 with the trace's own message.
- One warm run took 4.0 s with the change and 4.3 s without; a single sample each.

The injection files were in `/tmp` and are deleted.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
None beyond the seven wrappers in `01-test-implementer.md`.
