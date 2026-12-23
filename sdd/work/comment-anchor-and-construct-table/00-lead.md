# Lead — comment-anchor-and-construct-table

- Issues: thoenissen/Reihitsu#1097 (`agent-filed`), thoenissen/Reihitsu#1098 (`agent-filed`). Both texts record maintainer decisions of 2026-10-18 on thoenissen/Reihitsu#1058; the text itself is agent-written.
- Branch: `claude/sharp-galileo-x4mwt4`; PR: thoenissen/Reihitsu#2453 (draft)
- Lane: behavior-change — both issues change which comments the region rules report and need a change doc; #1098 also changes the formatter's list-element join. They share the mechanism: the comment-position decision of `sdd/specs/shared/comment-placement.md`.
- Roles run: all of the lane. Skipped: none.
- Maintainer clarifications in issue comments: none (neither issue has comments).

## Intake check (main dedcf31, `scripts/apply-fix.sh --diagnostics-only`, RH5038 and RH5049, LF and CRLF)

- #1097: goal does not hold yet. RH5038 today reports a comment before `.Name` in `a.B().Name` and before `!?.C()`, and does not report one before `?[0]` after a call, before `++`, or before `is Color.Red`. Already as decided: `a.B()`, `?.Q`, `->B()`, `is null`, `+ b`.
- #1098: goal does not hold yet. RH5038 today reports none of the five examples marked "reported"; the two "still exempt" examples are already not reported. The formatter goal was not run.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Next: spec author.
