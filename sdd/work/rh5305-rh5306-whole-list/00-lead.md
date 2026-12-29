# Run rh5305-rh5306-whole-list

- **Issue:** thoenissen/Reihitsu#1272 (`agent-filed`; its goals are proposals, but its "Decision" section records maintainer decisions, see below)
- **Branch / PR:** `claude/nice-lovelace-4bl1zu` / #2540 (draft)
- **Lane:** behavior change. RH5305 and RH5306 report more shapes, so a change doc is required.
- **Roles:** all of the lane: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager only when a candidate is marked `issue`.
- **Blockers named by the issue:** #1161 and #1139, both closed as completed.
- **Next step:** skeptic; then the output questions of 01-spec-author.md and the skeptic's in one batch.

## Intake check (main at d5716cb)

Run with `scripts/apply-fix.sh`, LF and CRLF alike.

| Goal | On `main` |
|---|---|
| RH5305: elements out of column, brackets in one column | not reported; goal open |
| RH5305: `3` on the last line of a multi-line element | not reported; goal open |
| RH5306: `v is [{ Length: 1,⏎ Rank: 1 }, "b",⏎ "c"]` | not reported; goal open |
| RH5306: a comment inside, in front of `[` on its own line, or behind `]` | not reported; the goal contradicts answer 9 of `sdd/changes/2026-12/comment-that-documents-nothing.md`; question 1 |
| RH5306: a directive inside | not reported; goal open, no later answer covers it |
| RH5306: `v is // c⏎[…]` | reported already |
| RH5306: `///` treated like `//` | holds already: neither is reported (same change doc, answer 9) |

RH5305 on the same comment shapes: reported. Its fix is offered for a comment on a line of its own inside or in front, and for a directive inside; it is withheld for a comment behind an element or behind `]` (SHARED-FIX-017).

## Maintainer clarifications

- Decided on 2026-10-20 (comment on #1216, footer of an agent, filed as the maintainer's round 7a decisions): remove the guard that exempts list patterns with a comment or directive; multi-line inner patterns and the column of the elements are the rules' own gaps (P11); comment kinds are treated alike (P13).

## Maintainer answers

1. Is a list pattern with a comment reported by RH5306? Answered: all four shapes asked are reported (a comment inside on its own line; behind an inner pattern; behind `]`; on its own line between `is` and `[`). This replaces answer 9 of `comment-that-documents-nothing.md`. The fix stays offered for the first; the fourth gets no fix, because the comment does not belong at that place and another rule should report it. The comment behind `]` is an invalid comment as well.
   - Existing rules checked: RH5049 reports the comment between `is` and `[`; RH5104 reports the one behind `]`, and RH5041 too inside a declarator. No new rule is needed.
2. Boundary of the withheld fix (confirmation of the rule in answer 1). Answered "as recommended": no fix is offered when the comment in front of `[` is one that another rule reports as misplaced. This holds for RH5306 and RH5305. The shapes shown:
   - `v is // same line⏎[1,⏎2]` (RH5049 reports the comment): reported, no fix; today the fix is offered.
   - `int[] f =⏎// in front⏎[1,⏎2];` (RH5042 reports the comment), RH5305: reported, no fix; today the fix is offered.
   - a switch arm `// two items⏎[1,⏎2] => true` (a valid place): reported by RH5306, the fix is offered and lays out the pattern as the formatter does; today not reported.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec | One shared requirement or one per rule for the withheld fix | SHARED-FIX-019, named by both specs | One statement of one rule | Where a rule is stated is internal | 9be34bc |
| 2 | spec | Issue goal "no blank line before `///`" | Dropped | The formatter writes that blank line above `//` too, so the kinds are alike (P13) | SHARED-FIX-007, unchanged, demands the output | 9be34bc |
| 3 | spec | Does a comment count when the rule that forbids it is off | Yes | As SHARED-FIX-017 does | Follows an unchanged principle for the same kind of guard | 9be34bc |

## Follow-up candidates

- RH5305/RH5306: a comma alone on its line inside a wrapped list (01-spec-author.md). To be asked with question 3 of the spec author as its neighbour; not a follow-up unless that answer leaves it out.
