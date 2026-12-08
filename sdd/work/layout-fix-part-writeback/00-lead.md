# Lead — layout-fix-part-writeback

- Issue: thoenissen/Reihitsu#1774 — `agent-filed` (goals, "Done when", target behavior, and the prescribed shared write-back step are proposals). Milestone 1.8.0.
- Slug: `layout-fix-part-writeback`
- Branch: `claude/dazzling-curie-b6hxr9` (designated by the session)
- Draft PR: thoenissen/Reihitsu#2169
- Lane: behavior-change — requested changed code-fix results (the parts inside a reported construct keep their own code) for RH5101, RH5102, RH5303–RH5308, RH5403, RH5404, RH5417; production paths plus a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Intake check (main f487f27d)

Ran `scripts/apply-fix.sh` on RH5101 and RH5403 fixtures (LF and CRLF). The goal does not hold yet: RH5101 turns the argument `1+2` into `1 + 2` and re-formats a lambda block argument (`int  y = x;` → `int y = x;`, blank line inserted between its two statements); RH5403 on `if (a > 0) { int  y = a; a++; }` writes `int y = a;` and inserts a blank line before `a++;`. The run goes on.

## Clarifications

- The only issue comment is agent text (footer): it folds in the remainder of the closed thoenissen/Reihitsu#1605 — a layout-only mode for the node-level entry point — as the same partial write-back design this issue decides, together with the remainders of thoenissen/Reihitsu#1140 and thoenissen/Reihitsu#1684. No maintainer clarification exists.
- The issue text itself states that a shared write-back step is likely a new type of more than about 100 production lines, i.e. escalation 9 before it is built, and carries an open design question (A/B/C) about multi-line parts, which is an output question.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- Next: spawn spec author (01).
