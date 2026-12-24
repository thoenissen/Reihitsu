Role: spec author
Commit: 9d67c23
Verdict: change doc written

The spec diff, the rule pages, and the texts of answer 4A are written with it. Change doc: `sdd/changes/2026-12/indexer-parameter-list-rules.md` (`Draft`).

## Changed requirements

- SHARED-JOIN-004 — An indexer's parameter list is checked where the indexer has no expression body — added
- SHARED-JOIN-005 — The fix puts an indexer's parameter list on one line where the formatter does — added
- RH5105-001, RH5106-001, RH5107-001, RH5108-001, RH5109-001 — what is reported — changed: each refers to SHARED-JOIN-004, with an indexer example
- RH5105-003, RH5106-003, RH5107-003, RH5108-003, RH5109-003 — what the fix writes — changed: each refers to SHARED-JOIN-005, with an indexer example
- FMT-BREAK-011 — Parameter lists hug their declaration — clarified (*Why* only)
- Non-goals of RH5105 to RH5109 (now only the expression-bodied indexer) and of RH5419 (pointer) — changed

Texts: the values of `RH5105Title`, `RH5105MessageFormat`, `RH5106Title`, and `RH5106MessageFormat` in `AnalyzerResources.resx`; `RH5105Title` and `RH5106Title` in `CodeFixResources.resx`; the titles of the two rule pages and specs; the two package README rows. All five rule pages: *Description* and *How to fix it*.

## Examples for the tests

SHARED-JOIN-004, SHARED-JOIN-005, and the indexer examples of RH5105-001, -003, RH5106-001, -003, RH5107-001, -003, RH5108-001, -003, RH5109-001, -003.

Existing tests that quote a changed text: none. A search of `tests/` for the four old texts found nothing.

Existing test on an indexer's list: `ListsWithoutAParameterInParenthesesAreNotReported` in `RH5108ParameterListMustFollowDeclarationAnalyzerTests` holds an expression-bodied indexer that is not reported. Its expected output stays right under answer 2A; its documentation comment says that the bracketed list of an indexer is not reported, which now holds for an expression-bodied indexer only. No other test of the five rules holds an indexer.

Outside my files: the `<summary>` comments of `RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer` and `RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer` (line 14 of each) quote the old titles.

## Examples checked

The 28 new indexer code blocks of the specs and the change doc were extracted with the diagnostic markup removed.

- All 28: `scripts/compile-fixture.sh` — compile.
- One-line results of RH5105-003 to RH5109-003, SHARED-JOIN-005 (first three indexers), and entry 1 of the change doc: `scripts/format.sh --force` on the input gives the shown output.
- SHARED-JOIN-004, third example: `scripts/apply-fix.sh --diagnostics-only RH5419` reports the five indexers of `C` and not the one of `I`.
- Reported spans, and the withheld fixes of SHARED-JOIN-005: the change is not built, so each list was run as a method's list. The five rules report the method twin at the token the example marks, and no rule offers a fix for the last SHARED-JOIN-005 example.
- Result for a parameter that spans lines (SHARED-JOIN-005, last indexer; entry 2 of the change doc): compiles; derived. The RH5107 fix on the method twin moves `int b = 1 +⏎2` as one piece in the same way. Whole-document formatting writes `+` at the start of the last line instead, as it does for a method.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` fails because no test tags SHARED-JOIN-004 and SHARED-JOIN-005 yet.
- `scripts/test.sh --project analyzer`, filter `RuleDocumentation` or `SelfHosting`: 16 passed.

## Output questions

_None._ The case of RH5105-005 on an indexer (a parameter that spans lines from the line of the `[`) is reported without a fix, as answer 3A gives it: as for a method.

## Internal choices

- The two decisions stand once, in `shared/line-join-rules.md`, and the five specs refer to them; alternative: five copies, or a new shared spec, which would hold two requirements.
- "Accessors" in the answers is specified by its cause, an indexer declaration without an expression body, so an indexer with `get => …;` is checked; alternative: a list of accessor forms.
- The rule pages name indexers with accessors, because the pages of RH5105, RH5106, and RH5108 list the constructs they check and the reports are new in the normal case.
- The word "argument" in the RH5106 title stays, as question 4 showed it.

## Follow-up candidates

_None._
