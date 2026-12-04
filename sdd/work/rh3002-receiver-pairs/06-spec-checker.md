Role: spec checker
Commit: 09803d7
Verdict: consistent

Prompt check: the prompt named the issue, slug, lane, and handovers. It carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

## Checked
1. ok. The change doc `sdd/changes/2026-12/rh3002-pairs-between-type-argument-brackets.md` exists because RH3002-004 changes behavior. It has a `Visible output changes` section and no task list, and its Status is `Accepted`. `Decisions` records maintainer answers 1A and 2A, the inner-pair scope (lead decision 1), and the directive case.
2. ok. The spec change to RH3002-004 (second paragraph, `Why:`, new examples) matches the diff. Each new example has the markup `{|RH3002:…|}` and a fixed block where a fix exists. The directive example states "no code fix". The `Why:` is present.
3. ok. No requirement was added, retired, or renumbered. `requirement-ids.txt` and `sdd/specs/README.md` are not in the diff, and RH3002-004 is in the ledger.
4. ok. No spec header or owner changed. `scripts/test.sh --project architecture` gave `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.
5. ok. No rule page is in the diff. The change doc's "The rule page stays" decision explains why: it narrows a corner case. RH3002 and its page are unchanged.
6. ok. Output questions 1 and 2 are answered under `Maintainer answers` in `00-lead.md`. The skeptic's follow-up candidate (overlapping paragraphs of RH3002-004) is under `Follow-up candidates`. No question is written into the spec.
7. ok. The architecture result is quoted under check 4. RH3002-004 changed and no active requirement was added, so there is no new requirement to cover. The new class and the changed tests carry `[Requirement("RH3002-004")]`.
8. ok. Every test method the diff adds or changes carries the tags the test implementer's `Tests` table lists. I checked the new class (`RH3002-004`, plus `-001`, `-002`, `-011` where the table lists them) and the changed and new tests in `AmbiguousShapeTests` and `TypeArgumentListJoinTests`. The renamed `OperandNotStartingABinaryOperandOfLessThanIsNotReported` carries only `RH3002-004`, as the table says. All three examples named under `Examples for the tests` are tagged. The `M3` line is covered by the `ParenthesesAroundTypeShapedMiddleArgument…` test (RH3002-004). The not-reported example is covered by the receivers, tuple, and nested-invocation tests. The inner-pair example is covered by `ReceiverInsideAPairBetween…` and `PairDirectlyInsideAPairBetween…`. The inherited `FixAllCorrectsEveryDiagnostic` verifies no listed requirement.
9. ok. The only `sdd/work/` directory is this run's (`rh3002-receiver-pairs`), which the lead deletes before publishing.
