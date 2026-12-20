# Run: trivia-free-accepted-gaps

- Issue: thoenissen/Reihitsu#2231 — `agent-filed` (goals are proposals), labels `maintenance`, milestone 1.9.0. No comments.
- Branch: `claude/gifted-wozniak-uhuao3` (session-designated). Draft PR: thoenissen/Reihitsu#2310.
- Slug: `trivia-free-accepted-gaps`.

## Intake check

Text goal checked on `main` (94398a0): the trivia-free section of `scripts/README.md` and *Formatter completeness* in `sdd/policy.md` state no accepted gaps; the report has no accepted count. The goal does not hold yet; the run goes on. The tooling part (classification in `Reihitsu.Tooling`) has no script that runs it as an input before it exists.

## Lane

**Tooling.** Every path the issue names is tooling or test by the lane-check table: `src/Reihitsu.Tooling/**`, `scripts/README.md`, `sdd/policy.md` (agent-instruction file under `sdd/`), and `tests/Reihitsu.Tooling.Test/**`.

Roles: test implementer (the tool has tests) → implementer (also writes the `scripts/README.md` and `sdd/policy.md` text, since the tooling lane has no spec author) → cleaner (C# changes) → spec checker → auditor → validator. Skipped: spec author and skeptic (the tooling lane runs neither).

No visible surface (`squad/maintainer.md`) is touched: `trivia-free.sh` is repository tooling, not the `reihitsu-format` CLI.

## Issue summary (for roles)

The issue proposes: the measurement counts two kinds of differing gaps as accepted rather than failures — (1) `break-missing` where A's line holding the gap's construct fits the line limit and B's line does not exceed it either; (2) `blank-missing` between two statements of a block, two switch-expression arms, or two collection elements. A file whose only differences are accepted gaps passes. The report lists accepted gaps per class apart from failing classes; the quotable line becomes `TRIVIA-FREE: <P> / <N> passed (<rate> %), <G> accepted gaps`. Limit: `formatting.maximumLineLength` from the corpus `reihitsu.json` once that setting exists (it does not exist on `main`), else 150. Read the issue itself for the exact wording.

## Maintainer answers

- Maintainer asked to pause at the next opportunity (after the repair-round-1 test implementer); later said to continue. Resumed 2026-12-20.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane | Tooling | All paths are tooling or test | Tooling is no visible surface | claim |
| 2 | Tests | Report format beyond the quotable line (separate `accepted gap classes` list, literal `<G> accepted gaps` also for 1, per-occurrence count, limit inclusive at 150 measured on B's line without line ending) | Accept the test implementer's choices | Consistent with the existing report and the issue's literal line | Measurement report is tooling | 24fb1fe |
| 4 | Implementer | `break-missing` acceptance reads "A's line" as both A lines next to the gap; array initializers count as collection elements; switch-section statements not accepted | Accept | No input distinguishes the readings; consistent with decision 3 | Tooling | 85dc1be |
| 5 | Implementer | Pass rate stays 10 / 1865 (5523 accepted gaps) because blank lines between type members and at namespace/file level remain failures | Link with `Closes #2231` | The issue's decided output (counting and reporting accepted gaps) is met; it promised no rate | Tooling | 85dc1be |
| 6 | Audit 1 | Finding #1: a `break-missing` gap whose A side holds a blank line is accepted on line length alone | Repair round 1: such a gap is accepted only when its blank line stands at an accepted blank-line position (between block statements, switch-expression arms, collection elements); tests for G1/G2 rejected and G3 accepted | Matches the issue's two accepted kinds and the README text; avoids hiding blank lines the issue does not accept | Tooling | a6ab34f (tests), 6281abd (code) |
| 7 | Resume | `origin/main` moved 29 commits, touching `scripts/README.md`, `sdd/policy.md`, `TriviaFreeCommand.cs` | Merge before the implementer (clean auto-merge, 95c34fc) | Implementer and audit then work on the current base | Tooling | 95c34fc |
| 3 | Tests | Blank lines between switch-section statements, and A-over-limit-while-B-fits case | Leave undecided/uncovered | Issue does not name the first; no input found for the second | Tooling | 24fb1fe |

## Follow-up candidates

- Formatter: uneven spacing inside array-initializer braces from trivia-free input (`new[] {1, 2 }`) — `01-test-implementer.md`, unchecked against a spec. → `register` (code behavior; no damage; no corpus file named).
- Formatter: joining `}, new Item` between array-initializer elements holding object initializers — `01-test-implementer.md`, unchecked against a spec. → `register` (code behavior; no damage; no corpus file named).
- trivia-free measurement: blank lines between type members (`blank-missing in ClassDeclaration`, 4531 in src/, 2775 in Scruffy) and namespace/file-level blank lines keep almost every file failing — accept them in the measurement or close them in the formatter — `02-implementer.md`. → `issue` (tooling follow-up; the filter does not filter tooling). Issue manager: duplicate of #2177, extended with a comment.

## Audited SHA

Audit 1 on 8e821ef: findings #1 (high) and #2 (low, comments). Repair round 1.
Audit 2 (repair) on **7944a26e93b50af6eb4714fe9519d8597f0a248b**: pass (handover 3a220f1). Audited SHA: 7944a26.

## Next step

Audit 2 passed. Next: validator on the final tree → lane check → follow-up filter (issue/register) and issue manager → note + deferred register + delete sdd/work → trigger commit → PR body → ready → watch CI.
