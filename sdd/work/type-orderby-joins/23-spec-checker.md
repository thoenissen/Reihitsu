Role: spec checker
Commit: b7f261e6ae38e810a81cdb87ad7acc064ae388b3
Verdict: consistent

Scope: repair round 3 only (e2120fb, 097389a). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. Change doc: ok. Status `Accepted`. The round adds no visible output change: the exception leaves the class as on `main` (decision 14, a rare class), and the change doc records it under `Decisions` and limits the two places under *Code fixes* that stated the join without it. `Affected requirements` equals the set of requirements whose text differs from merge base c4d9a26b, both ways (compared by script). This closes finding 1 of `18-spec-checker.md`.
2. Specs match the diff: ok. FMT-PIPE-035 states the exception and its cause; FMT-BREAK-014, FMT-BREAK-073, and RH5403-003 point to it; FMT-BREAK-027 is in the `Uses` header. The three new tests assert what these state.
3. IDs: ok, no ID added, retired, or moved.
4. Code owners and `Uses`: ok (architecture run below).
5. User documentation: ok, no rule page is affected.
6. Open questions: ok. Handovers 20 and 21 list none; the follow-up candidates, decision 15 included, are in `00-lead.md`.
7. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   331, Skipped:     0, Total:   331". No new requirement.
8. Tags: ok. The three methods carry the requirements the table of handover 21 lists, and FMT-PIPE-035, the one the spec author named, is tagged. `RH5403StatementMustNotBeOnSingleLineHeaderTests`: 70 passed, 0 failed.
9. `sdd/work/`: ok, only this run's.

The build and runs used a detached worktree outside the repository, removed afterwards.
