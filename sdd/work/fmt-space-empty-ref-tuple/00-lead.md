# Lead — issues thoenissen/Reihitsu#1559, thoenissen/Reihitsu#1550

- Slug: `fmt-space-empty-ref-tuple`
- Branch: `claude/inspiring-ramanujan-p3zz8l` (session-designated)
- Draft PR: thoenissen/Reihitsu#2375
- Lane: behavior change (both issues)

## Issues

| Issue | agent-filed | Lane | Why | Intake check |
|---|---|---|---|---|
| thoenissen/Reihitsu#1559 | yes | behavior change | Requested changed formatter output: one space between a switch label's colon and an empty statement behind it (`case 1:;` → `case 1: ;`) | `scripts/format.sh` on `main` (fbb4eb8): `case 1: ; break;` gives `case 1:; break;`, `case 2:;break;` gives `case 2:;break;` — goal does not hold yet |
| thoenissen/Reihitsu#1550 | yes | behavior change | Requested changed formatter output: one space behind `ref` / `ref readonly` in front of a declaration's tuple type (field, local, `foreach` variable, return type of method / local function / property / indexer / delegate) | `scripts/format.sh` on `main`: `ref(int, int) _f;`, `ref readonly(int, int) M()`, `ref(int, int) r = ref s_t;` are kept; wrapped `ref⏎(int, int) r2` is joined to `ref(int, int) r2` — goal does not hold yet |

Both issues share one mechanism: same-line gaps decided by the horizontal spacing phase (FMT-SPACE). The batch is two issues, one phase, no code fix.

Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when there are `issue` candidates.

## Maintainer clarifications (summarized)

The maintainer's decisions of the 1.9.0 question round are recorded as comments on the issues (the coordinator records every maintainer decision on the issue, `.claude/commands/coordinator.md`).

- #1559 (question 6, row g, answer A): one space between a switch label's colon and an empty statement behind it. The empty statement and the statement behind it stay on the label's line as written; only the gap behind the colon changes. `case 1:;break;` → `case 1: ;break;`; `case 1: ; break;` is kept.
- #1550 (question 6, row c, answer A = reading B of the issue): one space behind `ref` and `ref readonly` in front of a declaration's tuple type, as for a parameter: `ref (int, int) _f;`, `ref readonly (int, int) M()`, `ref (int, int) r = ref s_t;`.
- #1550 (question 7, row i, answer A): a wrapped `ref⏎(int, int) r2 = ref t;` is joined like the same wrap inside an argument, giving `ref (int, int) r2 = ref t;`. Per the issue's update, the join itself is already delivered on `main` (gives `ref(int, int) r2`); with the spacing change it gives `ref (int, int) r2`.
- #1550 maintainer-account comment (agent footer): the gap inside a non-tuple `ref` type of a declaration (`ref⏎int q`) is asked with thoenissen/Reihitsu#2117 — outside this run.

## Maintainer answers

(none in this run yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Do the issue comments headed "Maintainer decision (1.9.0 question round)", posted with the agent footer, count as the maintainer's answers? | Yes, as recorded maintainer answers | The coordinator records every maintainer decision as a comment on the issue (`.claude/commands/coordinator.md`); they name the question round, question, row, and answer | They are taken as the maintainer's answers; nothing is decided beyond them | — |

## Follow-up candidates

(none yet)

## State

- Audited SHA: —
- Last step finished: claim, intake check
- Next step: spawn spec author
