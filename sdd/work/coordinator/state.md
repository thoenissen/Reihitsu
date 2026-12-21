# Coordinator state

Active milestone: **1.9.0** (milestone 17). Branch: `coordinator`.
Theme (roadmap): formatter completeness for trivia-free code — blank lines, spacing, joins, width wrapping with a line-length setting; plus small tooling/docs issues.

Milestone numbers: Backlog = 20, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. Released: v1.8.0 (previous finish: TRIVIA-FREE: 10 / 1868 passed (0.5 %), src 5/983, Scruffy 5/885).

Way of working for 1.9.0 (pilot, decision 2026-12-08, carried over): decide per area first — every output of the milestone is decided by the maintainer in one question round before its run starts (round 1 answered 2026-12-11, decisions on the issues); runs implement decided cases only; inside the area a run files only defects in shipped behavior, everything else goes to the deferred register under the follow-up filter. If it works, the same front end for 1.10.0–1.12.0.

## Decisions

- 2026-12-21 · triage 1A: #2381 #2380 #2379 #2372 #2370 → 1.9.0 own runs; #2371 → 1.9.0 after #2381 (SonarCloud.yml Test step). Comments on #2371 #2370.
- 2026-12-20 · round 3: 1A #2357 tight `(`/`[` for declarations, types, attributes (comment on #2357); 3A #2271 closed (completed by #2350). 2A #2358 one space behind `..` of spread and slice pattern with a pattern (comment on #2358). All outputs of 1.9.0 decided again.
- 2026-12-20 · triage 1A: #2360 #2356 #2355 → 1.9.0 own runs; #2357 #2358 → 1.9.0 one run (OQ, decision round before it starts); #2359 → 1.12.0 after `#2357 #2358`; #2363 → 1.10.0; #2362 → vNext. Comments on #2357 #2358 #2359.
- 2026-12-20 · 1.9.0 question round 2: 1A embedded statement of while/for/foreach/using/lock/fixed/do on its own line one level deeper, nested using/lock/fixed indented (not stacked); 2A `L: if (a)` with braces under `if`, RH5204 does not report; 3A #2172 closed (completed, FMT-BREAK-068 in 1.8.0), #2236 closed (not planned, no longer occurs). Comments on #2250 #2232 #2172 #2236. All outputs of 1.9.0 are now decided.
- 2026-12-20 · the four claim runs (#2307–#2310, stalled since 12-13) are finished first.
- 2026-12-13 · one version at a time: 1.9.0 runs started only after the v1.8.0 tag (now tagged).
- 2026-12-11 · 1.9.0 question round 1: 1A with no blank line between two fields (an authored one between undocumented fields removed); 2A `reihitsu.json` `formatting.maximumLineLength` 150 + CLI `--max-line-length`; 3A outermost first; 4A keep authored wraps that fit; 5A enum one per line (shipped in 1.8.0); 6A spacing rows a–g; 7A join rows a–i; 8B keep braces, indented under the label (already so on main).

## Plan

Open issues: 35 on milestone 17 (2026-12-20, v1.8.0 tagged). Inventory restored from history: inventory/survey-1.9.0.md, runs-1.9.0.md, line-breaks-split.md.

Claim PRs #2307 #2308 #2309 #2310 all merged 2026-12-20; the after-merge list is re-derived at the next batch.

Added by triage 2026-12-20 (no predecessors; file overlap checked at the next batch): #2360 (Core `TokenSeparationUtilities`; check against the `#2103 #2104 #2108` run) · #2356 (test csprojs / `scripts/test.sh`) · #2355 (`tests/Reihitsu.Analyzer.Test/Verifiers/`) · `#2357 #2358` (OQ: needs a decision round 3 before it starts; `horizontal-spacing.md`, HorizontalSpacing rules).

Start-now set (given 2026-12-20 (g); file sets in inventory/batch-1.9.0.md, origin/main 4826d711): #2300 · #2288 · #2287 · `#2293 #2315` · #2356 · #2355 · #2360 · `#1559 #1550` · #2098 · #950 · #1095

After-merge list:
- #2098 → `#2103 #2104 #2108` (R8; FMT-BREAK-031 join list in `line-breaks.md`) and → `#1659 #1538` (R12; `structural-transforms.md`)
- R8 → `#2097 #2105 #2106` (R9)
- `#1559 #1550` → `#2250 #2232` (R15; `horizontal-spacing.md`)
- R15 and #2360 → `#2357 #2358` (round 3 decided) (cleanup of `RangeOperatorSpacingRule`'s dot check after #2360)
- R8, R9, #2098 and R15 → #2228 → #2229 → #2230 → close umbrella #2176
- #2340 only when a stable .NET SDK ships Roslyn 5.13 (2026-12-20: latest 11.0.101 ships 5.12.0); else to 1.10.0 at finish

Added by triage 2026-12-21 (file overlap checked at the next batch): #2381 (`SonarCloud.yml` Test step; also #2340 edits its `env:`) → #2371 · #2380 (`TriviaFreeMinifier`) · #2379 (`.editorconfig`, registry) · #2372 (`scripts/compile-fixture/`, `scripts/README.md`) · #2370 (rule pages + analyzer specs; beside no analyzer run).

## Status

Status 2026-12-21 (b): triage answered 1A, applied (6 milestones, 2 comments).
Status 2026-12-21 (a): triage asked — 6 issues. Question 1 (placements), 1A apply / 1B change rows, recommended 1A: #2381 → 1.9.0 own run (SonarCloud.yml Test step) · #2371 → 1.9.0 after #2381 (same step) · #2380 → 1.9.0 own run (TriviaFreeMinifier) · #2379 → 1.9.0 own run (.editorconfig, registry file) · #2372 → 1.9.0 own run (compile-fixture, scripts/README.md) · #2370 → 1.9.0 own run, docs sweep of rule pages + specs, runs beside no analyzer run.
Status 2026-12-20 (i): round 3 question 2 answered 2A, applied.
Status 2026-12-20 (h): round 3 answered 1A 3A, applied. Question 2 (#2358) pending: answered the maintainer's why (spread/slice are list elements, range is an operator; Microsoft Learn code samples: `[.. vowels, .. consonants]`, `[.. var s]`, `numbers[..^1]`; repo src 16 spaced vs 2 tight), recommendation still 2A.
Status 2026-12-20 (g): batch answered with the start-now set above. Round 3 asked (inventory/batch-1.9.0.md, section Round 3, verbatim): 1 #2357 no space before `(`/`[` of declarations, types, attributes: A tight (recommended) / B keep as written; 2 #2358 one space behind `..` of spread and slice pattern with a pattern: A one space (recommended) / B keep; 3 close #2271 as completed by #2350: A close (recommended) / B keep open.
Status 2026-12-20 (f): batch started (origin/main 4826d711; merged #2307 #2308 #2309 #2310 #2364, no PR open); planning agent writes inventory/batch-1.9.0.md (file sets, graph, round 3 drafts for `#2357 #2358` and any other undecided output).
Status 2026-12-20 (e): triage answered 1A, applied (milestones, 3 comments).
Status 2026-12-20 (d): triage asked — 8 issues without milestone; claim PRs #2307–#2310 all merged. Question 1 (placements), options 1A apply / 1B change rows, recommended 1A: #2360 → 1.9.0 own run · #2357 #2358 → 1.9.0 one run (OQ, needs a decision round before it starts) · #2359 → 1.12.0 after `#2357 #2358` (OQ) · #2363 → 1.10.0 (OQ) · #2362 → vNext (idea) · #2356 → 1.9.0 own run · #2355 → 1.9.0 own run.
Status 2026-12-20 (c): round 2 answered 1A 2A 3A, applied; maintainer finishes the four claim runs first.
Status 2026-12-20 (b): start answered. Round 2 asked (inventory/start-1.9.0.md, section Round 2, verbatim): 1 unbraced embedded statement of while/for/foreach/using/lock/fixed/do on its owner's line (#2250 #2232): A own line one level deeper, nested using indented / B as A but nested using/lock/fixed stacked / C keep line, one space; 2 `if` behind a statement label (#2232): A `L: if`, braces under `if`, RH5204 does not report / B braces at the statement's column, RH5403 fix changed to match; 3 closes: #2172 (done by FMT-BREAK-068 in 1.8.0), #2236 (no longer occurs since 1.8.0): A close both / B keep. Recommended 1A 2A 3A.
Status 2026-12-20 (a): start 1.9.0 — origin/main merged; header and pilot way of working written; planning agent checks per issue whether its output is decided, drafts round 2 for the undecided ones, and re-derives the run graph against origin/main.
Status 2026-12-19 (f): bump PR #2339 open; #2340 on 1.9.0 (runs once a stable SDK ships Roslyn 5.13).
Status 2026-12-19 (d): finished 1.8.0, notes given, TRIVIA-FREE: 10 / 1868 passed (0.5 %) (src 5/983, Scruffy 5/885; v1.7.0: 10 / 1858).

## Next

`/coordinator batch` now: #2373–#2378, #2365–#2369 merged since Status g. Then On merges `/coordinator batch` (start-now set of Status g in progress). Check at each batch whether a stable .NET SDK ships Roslyn 5.13 (#2340).
