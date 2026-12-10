Role: spec checker
Commit: cc51451
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 | `sdd/changes/2026-12/rh7501-blank-before-break.md`, `## Decisions` | The section holds three design decisions but does not record the maintainer's answers to the visible output changes (Q1 = A: blank lines in front of the moved `break` removed; Q2 = A: comment moves only when no blank line separates it). They appear only in *Why* ("The maintainer chose both outputs") and *Alternatives considered*. The role file asks for the answer in `Decisions`. The `///` alignment and the withheld multi-line-comment fix are lead decisions 2, 4, and 7 (`00-lead.md`, rare input classes, no ask), and are not recorded there either. Add one entry for each answer and each decision. | spec author |

## Checked
1. Change doc: required (RH7501-004 changes intended behavior) and present, `Status: Accepted`, has `Visible output changes`, no task list. Finding 1 (Decisions content).
2. ok. RH7501-004 follows the format (normative sentence, `Why:`, markup examples). The diff's behavior (blank-line split, `///` alignment, multi-line withholding) is each stated. No requirement contradicts it.
3. ok. No ID added, none retired; `requirement-ids.txt` is untouched and correctly so.
4. ok. Code owners are unchanged and exist; `sdd/specs/README.md` needs no change. `Uses` gained SHARED-FIX-006 and SHARED-FIX-007, both of which exist.
5. ok. `documentation/rules/RH7501.md` is short, has no formatter mention and the footer. The Correction equals the fix output: `RuleDocumentation` tests passed 7 of 7, which includes the RH7501 example that failed before the fix. No withheld-fix note on the page.
6. ok. No open output questions in `01` or `03` (the skeptic's questions were routed in `00-lead.md` decisions 1 to 10). Follow-up candidates: none.
7. `scripts/test.sh --project architecture`: Passed! Failed: 0, Passed: 282, Total: 282. RH7501-004 is an existing requirement, covered by 24 `[Requirement("RH7501-004")]` tests.
8. ok. All 24 test methods in the new `...BlankLineTests` class carry `[Requirement("RH7501-004")]`, and `04`'s table lists them all (plus the inherited Fix All test). The spec's example families (blank lines, only-statement, comments, `///`, negative example) are each covered. `lane-check.sh behavior-change`: confirmed.
9. ok. Only `sdd/work/rh7501-blank-before-break/` exists under `sdd/work/` (the lead deletes it before publishing).
