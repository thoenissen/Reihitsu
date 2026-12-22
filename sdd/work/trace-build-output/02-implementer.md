Role: implementer
Commit: a924217 (the state the correction below started from; the original change is 52e7bec, the correction is in this handover's own commit)
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/trace.sh` | Builds the trace app with `dotnet build` and that build's standard output sent to standard error, exits 2 when the build fails, then runs the app with `dotnet run --no-build` | none (a tool) |
| `scripts/README.md` | *Formatter pipeline trace* states what standard output carries, where the build's diagnostics go, and the result of a failed build | none |

Correction for finding 1 of `04-spec-checker.md` (`00-lead.md`, decision 3): the README paragraph no longer says that standard output carries only the trace in every case; it names the SDK installation, whose messages come first on standard output. The statement about a failed build is narrowed the same way, to "no trace is printed". The comment in `scripts/trace.sh` made the same claim and now speaks of build diagnostics only. No command in a script changed; established by reading `scripts/lib/dotnet-env.sh`, no installation was run.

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

The correction changes a comment and documentation only; `bash -n scripts/trace.sh` passes, and no test was run again for it.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
None beyond the seven wrappers in `01-test-implementer.md`.
