Role: spec checker
Commit: ab38333
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict, and no handover carried one.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. Change doc exactly when required: ok. New rule; `sdd/changes/2026-12/extern-alias-line-rule.md` is `Accepted`, has `Visible output changes`, no task list; batch 1 and batch 2 answers are in `Decisions`. Listed change 4 (no fix across skipped text) has no maintainer answer and is recorded as decided without asking: a fix withheld for a rare input class, which `squad/maintainer.md` puts not in question; the diagnostic it shows follows answer 1A.
2. Specs match the diff: ok. RH5119-001 to -004 and the extended SHARED-USING-010 state the analyzer, the fix, and the widened `GetLineIndentation`; RH5114 edits are a non-goal pointer and one sentence. The fix's whitespace-only guard is wider than RH5119-004's words, but the extra inputs (comments) are withheld by SHARED-FIX-017, so nothing contradicts.
3. IDs: ok. RH5119-001 to -004, sorted in the ledger, no line removed.
4. Code owners and index: ok (architecture run below; `sdd/specs/README.md` has the RH5119 row).
5. User documentation: ok. `documentation/rules/RH5119.md` matches the spec, follows `create-rule-doc` (short, no formatter, no corner cases, footer); category and ID range fit; `RuleDocumentationExampleTests`, `AnalyzerPackageMetadataTests`, and the RH5119 tests: 75 passed, 0 failed.
6. Open questions: ok. All questions of `01`, `02`, and `03` are answered and recorded; `04` has none. The two register candidates are under `Follow-up candidates` in `00-lead.md`; neither is in a spec.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368, Duration: 43 s - Reihitsu.ArchitectureTests.dll (net11.0)`. `scripts/lane-check.sh behavior-change`: confirmed.
8. Requirement tags: ok. Every row of the `Tests` table matches the attributes in the diff; RH5119-001 to -004 and SHARED-USING-010 are each tagged.
9. Nothing left behind: ok. Only `sdd/work/extern-alias-own-line/`.

## Note for the lead
The change doc lies under `2026-12`; a merge in January moves it to `2027-01` (already in `00-lead.md`).
