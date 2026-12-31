# lane-check-broken-pipe

- Issue: thoenissen/Reihitsu#2565 (`agent-filed`; its goals are proposals)
- Branch: `claude/issue-2565-lane-check-broken-pipe`; pull request: #2569
- Lane: `tests`. The issue proposes `tooling`; decision 1 leaves only paths under `tests/` to change, and those need the `tests` lane.
- Intake check: no script runs the reported input (a race inside a test), so none was run. Read on `main`: `lane-check.sh` pipes the changed paths into `dotnet run` twice under `pipefail`; the stand-in `dotnet` reads neither input.
- Roles: test implementer, cleaner, spec checker, validator. Skipped: spec author (no spec covers the scripts, and none is added); skeptic (in this lane it checks a spec diff against the code, and there is none; the lead settled reachability, decision 1).

## Maintainer answers

_None._ The issue's one comment is agent text: it places the issue in 1.12.0 as a run of its own.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | The issue's "Done when" allows a change of the stand-in or of the script | The stand-in changes; `scripts/lane-check.sh` stays as it is | `LaneCheckCommand` reads its input to the end before it returns success for a lane or for `--wording-paths`, so the script never meets a checker that succeeded without reading; only the stand-in does that (`sdd/policy.md`, *Supported inputs*) | Test infrastructure only | |
| 2 | Start | Lane | `tests` instead of the proposed `tooling` | Follows from decision 1 | Internal | |
| 3 | Start | Skeptic | Skipped | No spec diff to check | Internal | |
| 4 | Spec check | A class summary claims that no real app but the classifier reads standard input | Corrected by the cleaner | `reihitsu-format` reads a line for its confirmation of a large run | Comment only | 0c1b3e2 |

## Follow-up candidates

_None._

## State

Done: test implementer, cleaner, spec checker (consistent), comment correction. Next: validator, then publish (`squad/lead.md`, section 8).
