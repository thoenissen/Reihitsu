# Run nested-doc-elements

- Issue: thoenissen/Reihitsu#1712 (`agent-filed`: goals are proposals)
- Branch: `claude/zen-cannon-2xy8cc`; draft PR: #2523
- Lane: `behavior-change` — requested new diagnostic behavior (a new rule or an extension of RH8307), with a change doc. All roles run.
- Intake check: goal does not hold yet. `scripts/apply-fix.sh RH8307` on the example of the issue: `no-diagnostic` (LF and CRLF); `scripts/format.sh` moves the `<para>` tags onto lines of their own.
- Maintainer clarifications: no comments on the issue. An accepted change doc (`sdd/changes/2026-11/documentation-rules-reported-elements.md`, *Decisions*) limits RH8307 to top-level elements and leaves nested elements, and whether they become a new rule, to a feature of its own.

## Maintainer answers

Batch 1, the four output questions of `01-spec-author.md`; the maintainer accepted every recommendation:

- **1A** — a new rule RH8310 (warning, on by default, code fix with Fix All), titled as in question 1; RH8307 is unchanged. This also answers escalation 5 (a new rule).
- **2A** — every nested element the formatter lays out is checked: all except the inline elements (the existing complete list) and everything inside `<code>`.
- **3A** — each element is judged on its own; a reported element inside another reported one is reported too.
- **4A** — an end tag behind the last content line, and content beside the end of a start tag that spans lines, are not reported.

Batch 2, the texts of RH8310 (question 1 of `02-spec-author.md`):

- **B** — the code fix title is `Normalize nested XML documentation element text layout`, because RH8307 and RH8310 can both be offered on one element with different results. The message is the title; the rule page is accepted as drafted.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Accept the internal choices of `02-spec-author.md` | Accepted as recommended | Each follows a recorded decision or an unchanged requirement | Outputs follow from 1A to 4A and unchanged requirements | ca42aac |
| 2 | Skeptic | Architecture finding: which nested elements are laid out would get a second owner in RH8310 | Change the structure in this run: `Reihitsu.Core` becomes the one owner of the decision (inline elements, everything inside `<code>`, the inherited namespace); the formatter and RH8310 both use it. No new type, well below 100 lines. RH8205 keeps its own walk; the register entry stays | The class is common code, so refusing is no option, and a narrow fix would add a copy | Formatter output is unchanged | d6641f9 |
| 3 | Skeptic | Cost: quadratic in the reported elements of one comment when built as RH8307 | RH8310 is linear in the size of the comment, with cost tests for many siblings and for deep nesting | FC-046 | Reports are the same | d6641f9 |
| 4 | Skeptic | Spec wording: `as the parser reads them` in RH8310-001; RH8310 in the non-goals of RH8301 and RH8309 | Accepted; leave SHARED-FIX-015 out of RH8310-005 | Wording only | No output changes | e8fa188 |
| 5 | Test implementer | `<para>&#32;` with the end tag on the next line: RH8310 names no reading of a character reference to white space | Reported, as RH8307 reports it and the formatter lays it out (`03-skeptic.md`, cell 4); no test, a rare shape | Covered by answer 2A (what the formatter lays out) | The answered pattern gives exactly one output; list it in the PR | |
| 6 | Cleaner | A second cleaner run after merging `origin/main` (#2525)? | Skipped | No path is changed on both sides, the merge had no conflict, the cleaner had just run on the branch's files, and `scripts/build.sh` on the merged tree gives 0 warnings | No file of the run changed | |
| 7 | Repair 1 | Should RH8310-002 say that a character reference to white space is not white space? | No clause; the change doc records the case | RH8307-002 has the same wording; a clause needs a test for a rare shape | The output is the one decision 5 records | 2e8de50 |

## Follow-up candidates

- `register` (`03-skeptic.md`) — RH8307 is quadratic in the reported elements of one comment. No damage, no corpus hit.
- `register` (`03-skeptic.md`) — the formatter needs a second run for half-wrapped elements nested deeper than 64 levels. No damage, no corpus hit.

## State

- Done: spec author, `shape question` (`01-spec-author.md`).
- Skeptic: `proceed` (`03-skeptic.md`).
- Spec amendment done, change doc `Accepted` (`04-spec-author.md`, e8fa188).
- Tests written (`05-test-implementer.md`, 573d737).
- Implemented (`06-implementer.md`, d6641f9).
- Test follow-up done (`07-test-implementer.md`, 697ab61); the timing log also holds runs of its copy that fail on purpose.
- Cleaner: `clean` (`08-cleaner.md`); `origin/main` efa8bef merged, Release build green.
- Spec checker: one finding (`09-spec-checker.md`): decision 5 is missing in the change doc.
- Repair round 1, worklist: finding 1, owner spec author (`10-spec-author.md`), Markdown only, so no cleaner run. Done, 2e8de50. Spec checker: `consistent` (`11-spec-checker.md`). Next: auditor, full audit (`12`), validator (`13`).
- Audit: `pass`, audited SHA aa650ab42730386c9a20f7efcf4fe6b10558a723 (`12-auditor.md`). Next: validator (`13`), then publish (lead.md section 8). No candidate is marked `issue`, so no issue manager run.
- For the commit that writes the note: `squad/deferred/documentation-element-stack-walk-copies.md` names the formatter file for `GetLaidOutElements`, now in `DocumentationCommentUtilities`; correct it with a sighting.
