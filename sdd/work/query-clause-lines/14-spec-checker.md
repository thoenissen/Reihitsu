Role: spec checker
Commit: 43be8037
Verdict: consistent

The check after the audit repairs: `git diff 1a6cd7a1 HEAD` outside `sdd/work`, against the specs, the change doc, and the test tags of `git diff origin/main...HEAD`. No prompt or handover carried an intended fix, a suspected cause, or a hoped-for verdict for this check.

The repair touches no file under `sdd/specs/` or `sdd/changes/` and no rule page. `origin/main` (1aeac34, RH5207) is one commit ahead of the merge base 2c9067ff, so merging `main` is still to do; that commit is no part of this check.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._ Finding 1 of `09-spec-checker.md` is closed by decision 10 of `00-lead.md` (no repair) and is not raised again.

## Checked
1. Change doc: ok. The repair changes no intended behavior, so the doc needs no amendment.
2. Specs match the diff: ok. The shared helper answers as FMT-BREAK-106 and the "Interpolated string" fact of FMT-PIPE-024 state for every node a repository caller passes. One edge was traced: a root that is itself an `InterpolationSyntax`, outside any other interpolation, no longer gets the fact. No code fix passes one (`rg` over `Reihitsu.Analyzer.CodeFixes`), and `formatter/pipeline.md` leaves such node-level inputs undecided unless a requirement names them. The new test rows assert what FMT-PIPE-035, FMT-BREAK-104, and FMT-SPACE-030 state. `formatter-architecture.md` names the shared helper.
3. IDs: ok. The repair adds none.
4. Code owners and index: ok. No spec header is touched by the repair.
5. User documentation: ok. No rule page is affected.
6. Open questions: ok. The repair raises none.
7. Coverage: ok. `scripts/test.sh --no-build --project architecture` after `scripts/build.sh` (0 warnings, 0 errors): `Passed!  - Failed: 0, Passed: 368, Skipped: 0, Total: 368`.
8. Test tags: ok. The repair adds no test method; the new rows sit on methods whose tags match the `Tests` table of `12-test-implementer.md` (FMT-PIPE-035; FMT-BREAK-100, -104, -105; FMT-SPACE-030).
9. Nothing left behind: ok. The only folder under `sdd/work/` is this run's.
