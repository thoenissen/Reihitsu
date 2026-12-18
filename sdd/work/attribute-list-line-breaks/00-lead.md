# Lead — attribute-list-line-breaks

- Issues: thoenissen/Reihitsu#1549, thoenissen/Reihitsu#2237 (prompt order). Both carry `agent-filed`: their goals, recommendations, and "Done when" items are proposals. All issue comments carry the agent footer, so none is a maintainer clarification.
- Branch: `claude/hopeful-carson-tbf16t` (session-designated). Draft PR: thoenissen/Reihitsu#2325.
- Slug: `attribute-list-line-breaks`
- Lane: behavior-change, for both issues. Reason: both ask for changed formatter output (and, for #1549's addendum and #2237, changed code-fix and diagnostic behavior of the attribute rules), which needs a change doc and production code. Shared mechanism: the line break inside and behind an attribute list (FMT-BREAK-027 and its neighbours), so one run.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-ups are marked `issue`. None skipped.

## Intake check (main at 6500e32)

`scripts/format.sh` over a fixture (`/tmp/intake`), and `scripts/apply-fix.sh RH5514`:

- #1549 part 1, wraps inside a declaration's attribute list: kept. `[return⏎:Obsolete]` → `[return⏎    : Obsolete]`; `[return:⏎Obsolete]` kept as two lines; `[A⏎]` kept as `[A⏎ ]`. Goal does not hold.
- #1549 part 2 / #2237, lambda behind its attribute list: broken after the list. `Func<int, int> a = [A] (int x) => x;` → `[A]⏎    (int x) => x;`; `var g = [A, B] (int x) => x;` → `[A]⏎    [B]⏎    (int x) => x;`; in an argument list `P([A]⏎  (int x) => x,⏎  1);`; block-bodied lambda broken the same way. Goal does not hold.
- #1549 addendum, split fix for `[method:⏎    A, B]` (RH5514): `no-fix-offered`. Goal does not hold.

## Issue notes

- #1549's colon spacing part was settled by an earlier change (agent comment names C5 / #1548): the open part is the wraps inside a declaration's attribute list and the lambda behind its attribute list. The issue body's addendum says the maintainer decided the join for `[method:⏎A, B]`; the spec author verifies against change docs/specs where that answer is recorded, otherwise it is an output question.
- #2237 asks the same lambda question (recommends B, no change), with the open sub-question of block-bodied lambdas, and names RH5513, RH5527, RH5528, FMT-BREAK-013/014/027 as affected if A. #1549 recommends A for the lambda. Output question for the maintainer.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- Next: spawn spec author (01).
