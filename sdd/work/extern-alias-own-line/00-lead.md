# Lead state — extern-alias-own-line

- Issue: thoenissen/Reihitsu#2541, `agent-filed` (goals are proposals). Milestone 1.12.0.
- Branch `claude/keen-feynman-0ks27s`, PR #2551 (draft claim).
- Intake check: a new rule; no script can run a rule that does not exist, so no script check. No rule under `src/` reports an extern alias directive's line start, and `sdd/specs/analyzer/RH5114.md` lists it as a non-goal. The goal does not hold yet.
- Lane: `behavior-change` — a new rule. Roles: all (spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator); skipped: none.
- Clarifications: the only issue comment is agent text (order of runs: before #2543, which decides the blank line behind the extern alias block). The runs it waits for are merged.
- The issue itself names two output questions (behind a namespace's opening brace; a comment on the line). Both are open.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## Next step

Batch 1 asked: the three shape questions of `01-spec-author.md`. Waiting for the answers; then continue the spec author for the full draft.
