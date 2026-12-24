Role: spec checker
Commit: 12655da
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 | `sdd/changes/2026-12/indexer-parameter-list-rules.md`, *Decisions*, "All five rules check the list" | Answer 1A, as `00-lead.md` records it, also decides that the fixes write the formatter's layout (one line). Entries 1 and 2 of *Visible output changes* list that fix result, but no paragraph under *Decisions* records that the maintainer chose it: the first one records only which rules check the list, and "One statement for the five rules" names a difference in layout without saying which or who decided it. One added sentence closes it; no output, requirement, or test changes. | spec author |

## Checked
1. Finding 1. Otherwise: the change doc is required, is `Accepted`, has `Visible output changes` and no plan. Entries 1, 2, and 5 were run against the built code (`scripts/apply-fix.sh`, RH5105 to RH5109, LF and CRLF): reports with and without a fix and the fix results match.
2. ok. The diff's behavior is stated by SHARED-JOIN-004, SHARED-JOIN-005, and RH5105 to RH5109; the removal of `ParameterListParentPolicy` and the helpers moved to `Reihitsu.Core` change no behavior a spec states differently.
3. ok. SHARED-JOIN-004 and -005 are the next free numbers, at their sorted positions; no ledger line removed.
4. ok. `ParameterListLayoutPolicy` exists and matches the index row; no spec names `ParameterListParentPolicy`.
5. ok. The five rule pages match the specs; titles match resources, spec headings, and the package README; no formatter mention or corner-case note added.
6. ok. The four shape questions are answered; no handover holds another open output question or follow-up candidate.
7. ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367". `scripts/lane-check.sh behavior-change`: confirmed.
8. ok. The tags in the new test files agree with the `Tests` table of `05-test-implementer.md`; every requirement under `Examples for the tests` is tagged.
9. ok. `sdd/work/` holds only this run. (`squad/deferred/parameter-list-parent-policy-names-every-owner.md` is still there for the lead to delete, decision 7.)
