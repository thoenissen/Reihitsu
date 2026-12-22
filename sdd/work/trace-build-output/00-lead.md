# Lead: trace-build-output

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2410 (`agent-filed`: its goals are proposals) |
| Branch | `claude/hopeful-davinci-eja075` (designated by the session) |
| Draft PR | #2411 |
| Lane | tooling: the issue names `scripts/trace.sh` and its test, no production path |
| Roles | test implementer, implementer, cleaner (when a C# or build file changes), spec checker, auditor, validator, issue manager when there are candidates |
| Skipped | spec author, skeptic: the tooling lane does not run them |
| Intake check | none: the reported failure needs a build that emits warnings, which no repository script takes as input |

Maintainer clarifications: none. The one comment on the issue carries the agent footer. #2401, named there as open, is merged and in this branch's base.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Test implementer | Fix only `trace.sh`, or the seven other wrappers that print build diagnostics on standard output too? | Only `trace.sh`; the others become a follow-up | The issue and its Done-when need only `trace.sh`; seven more scripts each need their own tests, which is not a small adjacent fix | Repository scripts are tooling, not a visible surface | - |
| 2 | Test implementer | Where does the error of a failed build go? | Standard error, exit code 2, standard output empty, as `BuildErrorIsReportedOnStandardError` asserts | Standard output carries the trace report; `scripts/README.md` states exit code 2 for execution failures and names no stream | As above | bb4f8d2 |
| 3 | Spec checker | The README says standard output carries only the trace, but an SDK installation also prints there: narrow the sentence or redirect the installer? | Narrow the sentence; the installer output becomes part of the follow-up | The installer output comes from `scripts/lib/dotnet-env.sh`, which every wrapper shares, and does not occur where an SDK is present | Scripts are not a visible surface | 4f18d20 |
| 4 | Repair 1 | Run the cleaner again after the README correction? | No | No C# or build file changed since `03-cleaner.md` | Process only | - |
| 5 | Repair 2 | Correct the two texts that name `dotnet run` as the building command? | Yes, by a fresh implementer | The diff made them untrue | Process text only | 72e28ce |
| 6 | Repair 2 | Run the cleaner and the spec checker again after the two wording corrections? | No; the auditor reads both sentences with the whole diff | No C# or build file changed, and only the sentence the finding quoted and its twin did | Process only | - |
| 7 | Audit | Finding 1: no test pins that build warnings reach standard error | Repair round 3, by a fresh test implementer; then cleaner, spec checker, and an audit of the repair | The README states the behavior the change adds | Scripts are not a visible surface | - |

## Follow-up candidates

- `issue` (tooling, not filtered): `apply-fix.sh`, `compile-fixture.sh`, `trivia-free.sh`, `lane-check.sh`, `format.sh`, `benchmark.sh`, and `verify-text-only.sh` print the build diagnostics of `dotnet run` on standard output; `lane-check.sh` reads that output as `--exclude` arguments. Named in `01-test-implementer.md`. The same follow-up names that `scripts/lib/dotnet-env.sh` prints its SDK-installation output on standard output despite `--quiet`, for every wrapper, `trace.sh` included (`04-spec-checker.md`).
- `issue` (tooling, not filtered): wrappers that build `src/Reihitsu.Cli` at the same time can fail on the locked `Reihitsu.Cli.<version>.nupkg` (`GeneratePackageOnBuild`); it also happens with the script on `main`. Named in `07-auditor.md`.

## State

- Last finished: auditor (one medium finding). Next: repair round 3 (test implementer), cleaner, spec checker, auditor on the repair, validator, issue manager, publish.
- In CI, watch that the `sonarcloud` job also completes `Sonarscanner end`, since a new test starts a failing build between begin and end.
- Audited SHA: 41053aff70523b9d676d264853202ebb981aa990 (full audit, finding 1 open).
