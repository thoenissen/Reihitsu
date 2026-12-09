# Lead — RH3004 operand parentheses

- Issue: thoenissen/Reihitsu#1436 — `agent-filed` (goals are proposals). Milestone 1.8.0. No maintainer comments.
- Slug: `rh3004-operand-parentheses`
- Branch: `claude/focused-hypatia-d7xky1` (session-designated); draft PR thoenissen/Reihitsu#2189
- Base at claim: origin/main 2e9d7af
- Lane: **behavior change** — the issue asks the RH3004 fix to be offered (with parentheses) where RH3004-005 now withholds it: a requested change of a code-fix result, needing a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator (all run). Issue manager only if follow-up candidates exist.

## Intake check

`scripts/apply-fix.sh RH3004` over the issue's four examples on main 2e9d7af (fixture outside the repo):

- Goal 1 (`static`/`async` kept on the lambda): **already holds** — `static delegate (int x) { return x; }` → `static (int x) => x`. Specified by RH3004-003 (change doc `sdd/changes/2026-11/rh3004-keeps-static.md`, Accepted) and pinned by `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxModifierTests.cs`. Not part of the run's work (see Decisions taken #1).
- Goal 2 (cast operand / binary operand wrapped in parentheses): **does not hold** — all three operand examples get no fix (RH3004-005 withholds). The run goes on for this goal.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Issue goal "keep `static`/`async`" already holds on main and tests pin it | Drop it from the run's work; PR states it already holds | `agent-filed` goal; the intake check shows it holds and is pinned | Output unchanged from main | — |
| 2 | Spec author | Retire RH3004-005 and add RH3004-012, or rewrite RH3004-005 in place | Retire and add (as drafted) | The requirement's meaning reverses; a new ID keeps old test tags from silently claiming the opposite behavior | Requirement IDs are internal | aae74b2 |

## Follow-up candidates

None from spec author (01).

## Worklist / next step

- Spec author done (01, aae74b2, change doc written, Draft). Lane check confirmed. Next: skeptic (02).
