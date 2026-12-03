Role: spec checker
Commit: 9b00f20
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1, 2 | `sdd/changes/2026-12/extension-block-layout.md` (What, Affected requirements) vs `sdd/specs/analyzer/RH5404.md` RH5404-004 | The diff rewrites RH5404-004 (names the extension block, adds two examples; lead decision 9) but the change doc names it nowhere, while it names FMT-BREAK-007 as a clarification. Minor: add RH5404-004 to the clarified list with one line. No output changes. | spec author |

## Checked
1. Finding 1. Change doc present, Accepted, has `Visible output changes`, no task list; changes 1-6 answered A each under `Decisions` and in `00-lead.md`.
2. Finding 1. Specs (FMT-BREAK-002/007/023, RH5110-001/003, RH5404-003/004) match the diff: formatter rewriters, RH5110 registration, RH5404 provider guard. Format ok; `Uses` drop of SHARED-FIX-001 in RH5404 is fine (no longer referenced).
3. ok. No new IDs; `requirement-ids.txt` untouched.
4. ok. No owner changes; `SpecConsistencyTests` pass as part of the architecture run.
5. ok. `documentation/rules/RH5404.md` exception removed and matches RH5404-003; the `### Correction` sections of RH5404/RH5110 are unchanged. RH5110 page names no kinds.
6. ok. All output questions answered in `00-lead.md` (Batch 1); follow-up candidate from 04 handled as decision 9; none in the specs.
7. ok. `scripts/test.sh --project architecture`: Passed! Failed: 0, Passed: 282, Total: 282. Every changed requirement has a covering `[Requirement]` test.
8. ok. Tags on the new/rewritten RH5404, RH5110, parity, and formatter tests match the `Tests` tables (spot-checked every analyzer-test row); the one untagged test (RH5404 one-pass convergence) is declared untagged. Examples for the tests (FMT-BREAK-002/007/023, RH5110-001/003, RH5404-003/004) are each tagged on a test.
9. ok. `sdd/work/` holds only this run's directory; `scripts/lane-check.sh behavior-change`: confirmed.
