Role: spec checker
Commit: 87b99f9
Verdict: findings

No intended fix, cause, or hoped-for verdict was in the prompt.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 | `sdd/changes/2026-12/rh5305-rh5306-whole-list.md`, *Visible output changes* 9 and *Decisions* | Change 9 (both rule pages now name the indentation of four spaces) is listed as a visible output change. No entry under *Decisions* records an answer for it, and none of the maintainer answers in `00-lead.md` names the rule pages. | spec author |
| 2 | 2 | `sdd/specs/analyzer/RH5305.md`, RH5305-004 | The requirement states without exception that every element starts its own line and the closing bracket starts its own line. `FixIsOfferedBehindACommentInATuple` (tagged RH5305-004 and FMT-BREAK-100) expects the fix to write `[1, 2]` on one line inside a tuple. FMT-BREAK-100 demands that output; RH5305-004 does not state it and does not list FMT-BREAK-100. 04-test-implementer.md says `main` does the same, so no output is new. RH5306-004 is worded the same way; a list pattern inside a tuple was not run. | spec author |
| 3 | 6 | SHARED-FIX-019, bullet *The other rule turned off*; `00-lead.md`, *Decisions taken* 3 | Whether the fix is withheld for a misplaced comment whose rule is turned off is a code-fix result (offered or withheld). The spec and `NoFixIsOfferedWhereTheRuleOfTheCommentIsTurnedOff` fix it as withheld. The basis recorded is the lead's decision by analogy with SHARED-FIX-017: no unchanged requirement gives this output for SHARED-FIX-019, the maintainer's answer 2 speaks of a comment another rule reports and does not name the turned-off case, the change doc does not list it, and it is not recorded as following an answered pattern or as a rare input class (`squad/maintainer.md`, *Ask unless an example decides it*). | spec author |

## Checked
1. Change doc required and present, `Accepted`, has `Visible output changes` and `Decisions`, no task list: finding 1. Changes 1 to 8 are covered by an answer or clarification in `00-lead.md`, or by an unchanged requirement (change 2, refused comma: FMT-UNSUP-009; change 4, multi-line comment: SHARED-COMMENT-012, FMT-UNSUP-026).
2. Specs against the `src/` diff: finding 2. The new analyzer check, SHARED-FIX-019, and the FMT-BREAK-022 `Why:` match the code; the RH5207 edit changes no output. No current spec outside the diff was found stating the old exemption (`rg` for `RH5305`, `RH5306`, "list pattern", "collection expression" in `sdd/specs/shared` and the unsupported-syntax spec).
3. IDs: ok. SHARED-FIX-019 is the next free number and sorted in the ledger.
4. Code owners: ok. `MisplacedCommentUtilities` exists and the index matches. `BracketedListLayoutUtilities` is named by no spec (`00-lead.md`, decision 7).
5. Rule pages: ok. Short, no formatter or withheld-fix note, footer present, `Correction` blocks unchanged and in the columns the fix writes.
6. Open questions: finding 3. The spec author's questions 1 to 3 and the skeptic's 4 and 5 are answered; the skeptic's two candidates are under `Follow-up candidates`.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Requirement tags: ok. The attributes of the added and renamed test methods agree with the tables of 04 and 07; every requirement named under `Examples for the tests` is tagged; the cost tests carry none, as listed.
9. `sdd/work/`: ok, only `rh5305-rh5306-whole-list`.
