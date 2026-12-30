# Run rh5305-rh5306-whole-list

- **Issue:** thoenissen/Reihitsu#1272 (`agent-filed`; its goals are proposals, but its "Decision" section records maintainer decisions, see below)
- **Branch / PR:** `claude/nice-lovelace-4bl1zu` / #2540 (draft)
- **Lane:** behavior change. RH5305 and RH5306 report more shapes, so a change doc is required.
- **Roles:** all of the lane: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager only when a candidate is marked `issue`.
- **Blockers named by the issue:** #1161 and #1139, both closed as completed.
- **Next step:** repair round 1: test implementer (11) for the missing tests of 10-spec-author.md on the tree merged with main; then cleaner (12), spec checker (13), auditor (14), validator (15).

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
3. Batch of five, asked before the test implementer; numbered 1 to 5 in the chat (01-spec-author.md questions 1 to 3, 02-skeptic.md questions 4 and 5). Answered "as recommended", A for all five:
   1. A comment that starts the line of `]` in the wrong column: reported, fix offered.
   2. A comment in front of `[` that only RH5104 reports: reported, fix stays offered. Asked as covering a comment on the same line behind `not`, `and`, `or`, `case`, a cast, and a lambda's `=>` as well.
   3. An element behind a comma that starts the line, and `]` behind an element also in the column of `[`: reported, fix offered.
   4. A comment behind `]` whose line the fix does not change: reported, fix offered. Where the fix would change that line: no fix.
   5. A comma alone on its line: reported, fix offered.
4. Batch before the auditor. Answered "as recommended", A for both: 4.1 the fix is withheld whether the rule that reports the comment is on or off; 4.2 both rule pages name the indentation as the branch has it.
   1. Is the fix withheld when the rule that forbids the comment is turned off? (`main`: offered; the branch withholds.)
   2. The indentation phrase in both rule pages.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec | One shared requirement or one per rule for the withheld fix | SHARED-FIX-019, named by both specs | One statement of one rule | Where a rule is stated is internal | 9be34bc |
| 2 | spec | Issue goal "no blank line before `///`" | Dropped | The formatter writes that blank line above `//` too, so the kinds are alike (P13) | SHARED-FIX-007, unchanged, demands the output | 9be34bc |
| 3 | spec | Does a comment count when the rule that forbids it is off | Withdrawn: a visible output that no example decides (09-spec-checker.md, finding 3); asked as question 4.1 | - | It was in question | 9be34bc |
| 4 | skeptic | Architecture finding: "another rule forbids a comment here" has no owner the fixes can reach | The rules' own verdict stays the one owner and is made readable for the fixes, as RH5104's already is; no second list of places or tokens. If one list of the rules is needed, a test fails when a comment-placement rule is missing from it | A copy would drift (FC-015) | Structure only; what the comment rules report stays | 022e4ef (row 5); row 4: 4e9c31a |
| 5 | skeptic | Four wording repairs of 02-skeptic.md, *Internal choices* | Taken: 1 (drop the rule list), 2, 3; 4, since question 5 of the batch is answered A | They correct the text, no output | No output changes | 022e4ef (row 5); row 4: 4e9c31a |
| 6 | implementation | RH5207 held a private copy of the line-start condition and now calls the shared method | Taken in as an adjacent cleanup | Small, in a counterpart of the changed code, covered by RH5207's tests | No output changes; its tests pass unchanged | 4e9c31a |
| 7 | implementation | `BracketedListLayoutUtilities` is named by no spec as an owner | Accepted | A type may be owned by one spec only, and it serves two rules | Spec ownership is internal | 4e9c31a |

## Follow-up candidates

- RH5303/RH5301: fix stays offered behind the same misplaced comment (02-skeptic.md) - `register`: no damage, no corpus file.
- RH5306: a designation on the line below `]` is not reported (02-skeptic.md) - `register`: no damage, no corpus file.
