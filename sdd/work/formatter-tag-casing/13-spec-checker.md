Role: spec checker
Commit: c6d20489 (repair round 1, `git diff 11b231a1 c6d20489 -- . ':!sdd/work'`)
Verdict: consistent

Check after repair round 1, against `09-spec-checker.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
The repair changes four files under `tests/` only: no file under `src/`, `sdd/specs/`, `sdd/changes/`, or `documentation/`.

1. Change doc: ok, unchanged. The repair changes no behavior.
2. Specs match the diff: ok. No product behavior changes, and no spec or rule page names the changed or new test types.
3. IDs: ok, unchanged.
4. Code owners: ok. The one new type, `DeepSourceParser`, is a test helper that no spec header names.
5. User documentation: ok, unchanged.
6. Open questions: ok. The repair raises no output question; the follow-ups of `11-test-implementer.md` are under `Follow-up candidates`.
7. Coverage: ok, no requirement added or changed. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Tags: ok. No test added and no tag changed; the tests of rows 11 and 12 guard FC-046, a failure class and no requirement.
9. Nothing left behind: ok. `sdd/work/` holds this run's folder only.
