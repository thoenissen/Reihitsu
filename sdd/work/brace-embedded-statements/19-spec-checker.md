Role: spec checker
Commit: 2667306480f77aa9b618d3e573cad7545b618f30
Verdict: findings

Repair round 1: the branch's own commits since 47922b6, and what `origin/main` (523b28b) brought in.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 8 | `tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineDisabledTextTests.cs` | `17b-spec-author.md` names FMT-STRUCT-003 and FMT-PIPE-024 under `Examples for the tests` (decision 11). The two tests added for those shapes carry only `[Requirement("FMT-STRUCT-003")]`, and `git diff origin/main...HEAD -- tests` adds no `FMT-PIPE-024` tag anywhere, so the changed requirement has no new or newly tagged test. | test implementer |

## Checked
1. Change doc: ok. A per-requirement comparison of `sdd/specs` between `origin/main` and HEAD gives 16 changed requirements, all in `Affected requirements`, and that row names no other. Status `Accepted`; batches 3 to 5 are reflected in `Decisions` and items 9 and 10.
2. Specs against the diff: ok. FMT-STRUCT-003 states the four conditions `CanWrap` applies; FMT-PIPE-024 states the new fact as `ReihitsuFormatter` supplies it to the target and the context. The refusal of decision 12 (a group still open at the end of a node-level target) stays unstated by that decision; not raised.
3. IDs: ok, the repair adds, retires, and renumbers none.
4. Code owners and index: ok, no header or owner changed by the branch's repair; `SpecConsistencyTests` is part of the run under 7.
5. User documentation: ok, the repair affects no rule page; the pages `main` brought in (RH2009, RH5106, RH5117, RH5118) are not affected by the branch.
6. Open questions: ok. The two of `13-spec-author.md` are answered (batch 4), batch 5 replaces part of them; `15`, `17a`, and `17b` raise none. Follow-up candidates are in `00-lead.md`.
7. ok. No new requirement. `scripts/test.sh --project architecture` in a detached worktree of 2667306 (removed afterwards): `Passed!  - Failed: 0, Passed: 368, Skipped: 0, Total: 368`.
8. Finding 1. Every other test method the repair adds carries the requirement the handovers list.
9. ok, only `sdd/work/brace-embedded-statements/`.

Specs from `main`: nothing stale. Its added examples with a loop show braced bodies (RH2009, Playground), its field grouping (FMT-BLANK-022) changes no example the branch adds or edits, and the merged `structural-transforms.md` and `pipeline.md` text does not touch the braces of bodies.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
