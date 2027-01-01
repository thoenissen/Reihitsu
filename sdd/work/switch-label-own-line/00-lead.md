# Run: switch-label-own-line

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1560 (`agent-filed`: goals are proposals), no comments |
| Branch | `claude/issue-1560-switch-label-own-line` from `origin/main` 92b97ee |
| Pull request | thoenissen/Reihitsu#2572 (draft, claim) |
| Lane | behavior-change — the issue asks for a new analyzer rule |
| Roles run | all: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when a candidate is marked `issue` |
| Roles skipped | none |
| Intake check | none possible: the requested rule does not exist, so no script runs its input; the skeptic keeps the premise check |
| Started by | the coordinator session (`@parent`); rule IDs and new FMT-*/SHARED-* numbers are requested from it after the first output-question batch, before the test implementer |
| Timing log prefix | `SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/switch-label-own-line/timing.log` |

## Maintainer clarifications

None.

## State

- Done: claim. Next: spec author.
- Audited SHA: none.
- Open worklist: none.
- Claimed and `scripts/prepare.sh` done (SDK 11.0.101 in `/root/.dotnet`); spec author done with verdict `shape question`, handover `01-spec-author.md`.
- Waiting: output questions 1 to 5 of `01-spec-author.md` are posted to the maintainer as the first batch, labels unchanged, A recommended in each. Next: record the answers here, then a fresh spec author writes the full draft (the first one is large and its cache is cold).

## Running commands

Applies to every role; each spawn prompt points here. No test or check is dropped or run less often for speed.

- Build once, then run independent parts of a slow suite (the test projects) at the same time in one tool call, as far as `scripts/README.md` supports running without a rebuild; never two builds of one tree at once (`MSB3030`), and no more parallel runs than the machine's cores and memory carry.
- A script written to check or measure something finishes in about a minute, unless a reliable answer needs longer.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.
