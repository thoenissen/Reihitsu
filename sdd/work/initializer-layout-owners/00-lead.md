# Lead — initializer-layout-owners

- Issues: thoenissen/Reihitsu#2023 (`agent-filed`), thoenissen/Reihitsu#2025 (`agent-filed`) — both goals are proposals.
- Slug: `initializer-layout-owners`
- Branch: `claude/dazzling-knuth-27moin` (designated by the session)
- Draft PR: thoenissen/Reihitsu#2045
- Lane: **bug-fix**

## Lane and reason

- #2023: two line-break rewriters (`LineBreakInitializerRewriter`, `LineBreakAssignmentRewriter`) both remove the line break between an assignment's `=` and an assigned collection initializer's `{`. The issue expects no visible change; it changes production code to give the decision one owner, plus a spec sentence naming the owner. Production paths without a change doc: bug fix.
- #2025: FMT-BREAK-022's core sequence is implemented four times in `LineBreakInitializerRewriter`; the issue asks to share the helper with the property pattern clause, parenthesized pattern, and complex element initializer, with no output change. Production paths without a change doc: bug fix.
- Shared mechanism: both are about single ownership of layout decisions inside `LineBreakInitializerRewriter` (formatter line-break phase). One run, one lane.

## Roles

Spec author (for the owner-naming clarification of #2023 and any FMT-BREAK-022 wording), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Maintainer's clarifications

None: neither issue has comments.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 2 | Spec author | Which requirement owns the `=`/`{` gap of an assigned collection initializer (#2023) | FMT-BREAK-016 (assignment), FMT-BREAK-021 defers | FMT-BREAK-016 owns every other gap behind an assignment operator; FMT-UNSUP-020 covers that gap | Spec wording only; outputs unchanged | 89aabad |
| 1 | Start | GitHub access: the session has no GitHub MCP server; only `gh api` (REST) is available | Read and write issues/PR through `gh api` | The environment provides no other path | Tooling only | – |

## Follow-up candidates

(none yet)

## Audited SHA

(none yet)

## Open worklist / next step

- Done: spec author (01, 89aabad): #2023 spec written (FMT-BREAK-016 names itself the owner of the `=`/`{` gap, FMT-BREAK-021 defers; new example); #2025 no spec change. Lane check: confirmed. Pushed.
- Next: skeptic running (02) — then output questions if any, then test implementer.
