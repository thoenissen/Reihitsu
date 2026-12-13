Role: spec checker
Commit: a9e3135
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `src/Reihitsu.Core/EmptyTypeDeclarationSemicolonAnalysisUtilities.cs:253` | The documentation comment of `HasMeaningfulTriviaInFrontOfSemicolon` still says the fixes that format a type declaration are withheld "(RH5110-005, RH5404-004)". RH5110-005 is retired by this diff (the fix is offered there), so the comment contradicts the spec. Only RH5404-004 still withholds. Comment-only change: drop `RH5110-005, ` and name RH5404 alone. | implementer |
| 2 | 2 (decision 14) | `sdd/specs/formatter/pipeline.md`, FMT-PIPE-036, the sentence on the line "aligned to an anchor" / the wrapped condition | No production caller reaches the anchored-line clause any more. RH5403 is the only code fix that passes an `if` of an `else if` as target; its header (condition, wrapped lines included) is now a part that moves with its first token, so a line of the condition is never placed by the depth (the RH5403 analyzer test was renamed to `...KeepsTheWrappedLine...` and its expected column changed). RH5302 passes an expression, and no other caller passes such an `if`. The rest of FMT-PIPE-036 is still reached: the braces, the statements of the body, and the `else` of the target's own `else` clause, through RH5403 (about 25 tests tagged FMT-PIPE-036 in the RH5403 analyzer tests). The clause stays covered by `ReihitsuFormatterDetachedRootTests.ElseIfTargetWithAWrappedConditionKeepsTheAnchoredLineUnderItsAnchor`, the one formatter test that passes the target with no parts. The spec states the other no-caller cases, such as the context entry point, so it should say here that no code fix reaches the anchored-line clause. If the spec author prefers to leave the text as it is, the lead records that as a decision. | spec author |

## Checked
1. Change doc: ok. It exists, is Accepted, has `Visible output changes` and `Decisions`, and has no task list; every visible output change follows decisions 1, 3, 4/7/8, 5, 9, and 12 of `00-lead.md`. The lane is behavior change.
2. Specs match the diff: finding 1 (a source comment, not a spec). Specs: RH5110-003, RH5403-003, RH5404-003, RH5417-003 and FMT-PIPE-035's examples follow the diff, and RH5110-005 is retired in place. FMT-PIPE-038 follows the format, with its example. Finding 2 (decision 14).
3. IDs: ok. FMT-PIPE-038 is in sorted position, and RH5110-005's ledger line stays.
4. Code owners: ok. The architecture suite (SpecConsistencyTests included) passes, and the owners are unchanged apart from the `Uses` lines.
5. User documentation: ok. The diff touches no rule page, and the pages of RH5110, RH5403, RH5404, and RH5417 hold only examples whose outputs the diff does not change.
6. Open questions: ok. The skeptic's and spec author's output questions are resolved by decisions 3, 4, 7, 8, 9, 12, and 13, and the follow-up candidates are listed in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture` gave `Passed!  - Failed: 0, Passed: 302, Skipped: 0, Total: 302`. FMT-PIPE-038 has 7 covering tests.
8. Tags: ok. The added tests carry RH5110-003 (46), RH5403-003 (13), RH5417-003 (11), RH5404-003 (7), FMT-PIPE-038 (7), FMT-PIPE-035 (4), SHARED-FIX-013 (3), and every requirement the spec authors named under `Examples for the tests` is tagged on at least one added test. I did not compare each row of the test implementer's `Tests` table with the tags one by one.
9. Leftovers: ok. `sdd/work/` holds only `fix-scope-p9`.
