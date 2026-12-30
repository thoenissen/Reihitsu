Role: spec checker
Commit: 8962605
Verdict: consistent

For the amendment of batch 3 (`3ceef1c...HEAD`) and its agreement with the rest of the diff against `origin/main`. My prompt carried no intended fix, suspected cause, or hoped-for verdict, and no handover carried one.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. Change doc exactly when required: ok. Still `Accepted`, `Visible output changes` has the new item 6, no task list. Its first two inputs are the batch 3 answers; the others follow the reason of answer 2B, recorded under `Decisions`, *Incomplete directives*, and as decision 7 in `00-lead.md`. `Affected requirements` names RH5119-005.
2. Specs match the diff: ok. RH5119-001's new sentence holds through `EndsHeaderElement` (no `;`, no report); RH5119-005 through `HasAliasKeyword` on the directive, on the directive in front, and in `GetFirstDirective`. Neither RH5119-002 to -004 nor RH5114 contradicts it.
3. IDs: ok. RH5119-005 is the next free number, sorted in the ledger; no line removed or moved.
4. Code owners and index: ok; the amendment adds no type.
5. User documentation: ok. Rule page and package README are unchanged and still match; incomplete input is a corner case a page does not carry. `RuleDocumentationExampleTests`, `AnalyzerPackageMetadataTests`, and RH5119: 92 passed, 0 failed.
6. Open questions: ok. Batch 3 is answered and recorded; `10`, `11`, and `12` leave none open; `11` to `13` name no follow-up candidate.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368, Duration: 54 s - Reihitsu.ArchitectureTests.dll (net11.0)`. `scripts/lane-check.sh behavior-change`: confirmed.
8. Requirement tags: ok. The rows of `11-test-implementer.md` match the attributes; every example of RH5119-005 and the new example of RH5119-001 have a tagged test.
9. Nothing left behind: ok. Only `sdd/work/extern-alias-own-line/`.

## Notes for the lead (not findings)
- RH5119-005 says that an `extern` without `alias` is not an extern alias directive "wherever this spec or SHARED-USING-010 names" one. SHARED-USING-010 also names it as the element a split-off *using* directive shares a line with (RH5114 fix, `namespace N; extern X; using System;`), where RH5114 and its fix behave as on `main`. Read literally, SHARED-USING-010 no longer states the indentation for that input; no requirement states a different output, so nothing contradicts.
- Decision 2 in `00-lead.md` says no input was found where skipped text and any syntax error differ. The change doc now names one (`namespace ; extern alias X;`).
- The change doc lies under `2026-12`; a merge in January moves it to `2027-01` (already in `00-lead.md`).
