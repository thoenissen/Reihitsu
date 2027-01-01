Role: spec checker
Commit: aedc8b40e9b98beaabc75dd45ac94c2b03ec3f21
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Compared against the merge base 92b97ee (`git diff origin/main...HEAD`): `origin/main` has moved to 0b87500, which this branch does not hold yet.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/analyzer/RH5122.md` RH5122-004, second paragraph; `sdd/specs/shared/code-fixes.md` SHARED-FIX-007 ("every fix that moves a `case` or `default` label onto a new line, depart from it too"); change doc, *What*, last bullet ("These four are all the existing fixes that move a label onto a new line") | False. Fixes that lay their construct out through the formatter also move labels onto new lines, in the formatter's column and not as departures: `scripts/apply-fix.sh` RH5301 (switch in a lambda in an object initializer), RH5205 (switch in a statement lambda), and RH3208 (switch in an expression-bodied local function) each turn `switch (x) { case 1: case 2:` into braces and labels on lines of their own. The claim holds for the four fixes that move only the label behind the code they correct; it needs that scope. Their output is unchanged by this run, so no output question. The question the maintainer answered said "every other fix leaves it where it is", which is wrong for these; the lead may want to know | spec author |
| 2 | 2 | `BlankLineCodeFixUtilities`, class summary ("the indentation of every `case` or `default` label that a fix moves onto a new line (RH5122-004)") | The same over-claim in a source comment | implementer |

## Checked
1. Change doc: ok. Required, present, `Accepted`, has `Visible output changes` and `Decisions`, no task list. Items 1 to 5, 9, and 10 have the maintainer's answer. Items 6 (fix withheld for a rare class), 7 (follows SHARED-DIAG-011), and 8 (new rule pages) have none of their own; none is an output question under `squad/maintainer.md`.
2. Specs match the diff: 1, 2. The two analyzers, the two new fixes, the RH5011 fix, and the SHARED-BRACE-002 fixes match their requirements as read. The titles and messages in both `.resx` files, the two code-fix titles in `CodeFixResources.resx` included, equal item 9 of the change doc.
3. IDs: ok. RH5011-010, RH5122-001 to -007, and RH5123-001 to -007 are sorted in the ledger, no line removed against the merge base; `main` has taken none of them (it added SHARED-FIX-021).
4. Code owners and index: ok (architecture run below).
5. User documentation: ok. Both new pages match their specs, have the footer, and do not mention the formatter; `RuleDocumentation` and `AnalyzerPackageMetadata` tests, 13 passed, 0 failed. Package README, `.editorconfig`, and `Reihitsu.sln` hold both rules.
6. Open questions: ok. The two of `02-spec-author.md` (the first as widened by the skeptic) are answered and in the change doc's `Decisions`; `04-spec-author.md` has none; follow-up candidates are in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed: 0, Passed: 375, Skipped: 0, Total: 375".
8. Tags: ok. The tags of the added tests agree with the `Tests` table of `05-test-implementer.md`, and every requirement under the spec author's `Examples for the tests` is tagged.
9. Nothing left behind: ok. `sdd/work/` holds this run only.
