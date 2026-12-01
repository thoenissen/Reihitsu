Role: spec checker
Commit: c0af5b8
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

## Checked
1. ok: bug fix lane; no change doc required. `scripts/lane-check.sh bug-fix`: confirmed.
2. ok: no file under `sdd/specs/` or `documentation/` changed; round 1 moved two tests to Core, deleted one unspecified formatter layout test, and edited doc summaries only.
3. ok: no IDs touched.
4. ok: no spec header changed. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.
5. ok: no rule page affected; code fix output unchanged.
6. ok: the two output questions stay under Follow-up candidates in `00-lead.md`; none is written into a spec. The deleted test's cell stays unpinned per FMT-BREAK-027 (follow-up 2).
7. ok: no spec diff, so no new requirement needs coverage.
8. ok: the tests added in round 1 are untagged moves that verify no new requirement (the table lists none); the tagged tests of the earlier rounds are unchanged. Not a finding.
9. ok for now: `sdd/work/` holds only `accessor-list-predicates`; the lead deletes it before publishing.
