Role: implementer
Commit: d00f504c7bd11f764122c8f4a95d80cdc83b97bd
Verdict: tests pass

Issue: thoenissen/Reihitsu#2416.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/LaneClassifier.cs` | Production needs `behavior-change` with a change doc and `bug-fix` without one, whatever stands next to it; `TryGetProductionLane`, left with that one decision, is inlined and removed; summary of `TryGetRequiredLane` rewritten | Rows 1 and 2 of *Required result* |
| `src/Reihitsu.Tooling/Enumerations/Lane.cs` | Summary of `BugFix` covers tooling paths and a change that keeps every output | Row 1 |
| `scripts/README.md` | Rule 2 and the exit-code sentence; rule 2 leaves the change-doc decision to `sdd/README.md` | Rows 1 to 3 |
| `squad/lanes.md` | Bug fix and Tooling bullets; the "no lane" clause; a tooling run that gains a production path without a change doc needs `bug-fix`, which is not on the tooling widening order | Row 1 |
| `squad/lead.md` | Lane choice: a production change that keeps intended behavior is a bug fix, with or without tooling paths; a mismatch widens as `lanes.md` describes, no longer only along the orders | Row 1 |
| `sdd/README.md` | The change-doc exemption names a refactoring of production and tooling paths together; the rule is unchanged | Decision 1 |

`scripts/lane-check.sh`, `lane-check.cs`, `LaneCheckCommand`, and `ExitCodes` do not state the old answer and are unchanged. The merged change docs that state it are history and are not edited.

## Policy owners
`rg "TryGetProductionLane|production and tooling|without a change doc" src/Reihitsu.Tooling scripts squad sdd/*.md AGENTS.md CLAUDE.md .claude`: the decision has one code owner, `LaneClassifier.TryGetRequiredLane`; its prose statement is `scripts/README.md`, *The lane check*, summarized in `squad/lanes.md`. Whether a change doc is required is owned by `sdd/README.md`.

## Production diff size
 2 files changed, 10 insertions(+), 33 deletions(-); no new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~LaneC"`: 9 failed, 199 passed, as handed over.
- After it, the same command: 208 passed, 0 failed.
- `scripts/test.sh --project architecture`: 331 passed, 0 failed.
- `scripts/lane-check/lane-check.cs --lane bug-fix --text-only fail` with one CLI and one `scripts/` path: `LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix`.
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

## Disputed tests or scope
Adjacent-fix candidate, two comment lines: the header of `scripts/lane-check.sh` and the summary of `ExitCodes.NoLane` say the lead escalates a diff no lane admits, while `squad/lead.md`, section 3, says the lead decides it. It predates this change and does not concern the table, so it is left as it is.

## Architecture findings
_None._

## Follow-up candidates
_None._
