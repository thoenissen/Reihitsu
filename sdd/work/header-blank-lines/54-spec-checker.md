Role: spec checker
Commit: 6b7f7a0c
Verdict: findings

Check of decisions 33 to 35. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The change since `e2c92746` and the whole diff against `origin/main` in the places it touches were read, `sdd/work/` excluded. The cleaner worked at the same time; its changes are not judged. The architecture run used a clone of `6b7f7a0c` outside the repository, removed afterwards.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/changes/2026-12/header-blank-lines.md`, *Special cases*, *Checked and kept*, "The checks of code fixes that also find a directive in trailing trivia" | Low, text only. The bullet reads as the complete list and omits `RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider`, whose check reads the trailing trivia of the previous token and of the `break` statement's tokens for a directive and writes its change without the formatter. Checks that walk all trivia of a node (`RH3103...CanApplyCodeFix`, `RH2001...KeepsEveryCommentAndDirective`) find one there too. Name them, or word the bullet as examples | spec author |

## Checked
1. Change doc: ok. It is `Accepted`, has `Visible output changes`, and states the withheld fix of decision 33 under change 16 and its decision.
2. Specs match the diff: finding 1. SHARED-USING-009 states what `CanSafelyReorder` does, FMT-SWITCH-010 what `SectionCarriesDirectives` reads; `Deleted` matches both checks on `origin/main`; the moved `HoldsSkippedText` is named at its place.
3. IDs: ok; no ID added or removed since the last check.
4. Code owners: ok, by the architecture run.
5. User documentation: ok; no rule page changed since the last check.
6. Open questions: ok; `50`, `51`, and `52` raise no output question, and the follow-up candidates stand in `00-lead.md`.
7. Requirements covered and consistent: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`.
8. Tags: ok. The methods in the table of `51-test-implementer.md` carry SHARED-USING-009, RH7207-001, RH7207-004, and FMT-UNSUP-027 as listed; the SHARED-USING-009 examples named by `50` have rows.
9. Nothing left behind: ok; only `sdd/work/header-blank-lines/`.
