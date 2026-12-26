Role: spec checker
Commit: 73f0316
Verdict: consistent

The prompt carried no intended fix, cause, or hoped-for verdict. The diff checked is `git diff origin/main...HEAD`.

## Findings
_None._

## Checked
1. Change doc: ok. Required (FMT-USING-013 added, existing requirements changed), `Accepted`, no task list, `Visible output changes` present, and `Decisions` records the answers to questions 1 to 8.
2. Specs match the diff: ok. The five production files are stated by FMT-USING-013, FMT-USING-011, SHARED-USING-010, FMT-PIPE-030, and FMT-CLEAN-010; a search of `sdd/specs` for statements about the text in front of the block found none that contradicts the diff. The examples were not run again by hand; the examples-for-the-tests cases are asserted by the run's tests, which this role did not run again.
3. IDs: ok. FMT-USING-013 is the next free number and is in the ledger at its sorted position; nothing is removed or renumbered.
4. Code owners: ok. No type is added, renamed, or removed; the architecture tests pass.
5. User documentation: ok. No rule page changes; no diagnostic is added or changed.
6. Open questions: ok. Questions 1 to 8 are answered; the three out-of-scope candidates of 02 and 03 are under `Follow-up candidates` in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368". `scripts/lane-check.sh behavior-change`: confirmed.
8. Requirement tags: ok. The `[Requirement]` attributes of both new test files agree with the `Tests` table of 06; FMT-USING-013 and FMT-USING-011 are tagged.
9. Nothing left behind: ok. `sdd/work/` holds only this run's folder.
