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
- First batch answered (below). Next: a fresh spec author writes the full draft, handover `02-spec-author.md`; then the skeptic, the second batch if any, and the numbers from the coordinator.

## Running commands

Applies to every role; each spawn prompt points here. No test or check is dropped or run less often for speed.

- Build once, then run independent parts of a slow suite (the test projects) at the same time in one tool call, as far as `scripts/README.md` supports running without a rebuild; never two builds of one tree at once (`MSB3030`), and no more parallel runs than the machine's cores and memory carry.
- A script written to check or measure something finishes in about a minute, unless a reliable answer needs longer.

## Maintainer answers

First batch: the maintainer chose the recommended option of every question, as `01-spec-author.md` shows them (inputs and outputs there are the answer).

| # | Question | Answer |
|---|---|---|
| 1 | How many rules, and their texts | 1A: two Layout rules, warning, on by default, with the texts shown |
| 2 | Which labels are reported | 2A: every `case` and `default` label on the line of the code in front of it: behind the switch's `{`, a label, or a statement |
| 3 | Blocks, and a statement behind a stray `;` | 3A: both reported, the second without a fix while the `;` stands there; a `;` that is itself the first statement is not reported |
| 4 | What the first-statement fix writes | 4A: only the line on which the statement starts moves; the later lines stay as written |
| 5 | The column of a moved label | 5A: under the closest label above that starts its line, otherwise one level below the line of the switch's `{` |

The questions also stated that in every option both fixes are withheld, and the diagnostic stays, when a comment, directive, disabled code, or stray `;` stands in the gap.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.
