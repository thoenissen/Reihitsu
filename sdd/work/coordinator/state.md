# Coordinator state

Active milestone: **1.9.0** (milestone 17). Branch: `coordinator`.
Theme (roadmap): formatter completeness for trivia-free code — blank lines, spacing, joins, width wrapping with a line-length setting; plus small tooling/docs issues.

Milestone numbers: Backlog = 20, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. Released: v1.8.0 (previous finish: TRIVIA-FREE: 10 / 1868 passed (0.5 %), src 5/983, Scruffy 5/885).

Way of working for 1.9.0 (pilot, decision 2026-12-08, carried over): decide per area first — every output of the milestone is decided by the maintainer in one question round before its run starts (round 1 answered 2026-12-11, decisions on the issues); runs implement decided cases only; inside the area a run files only defects in shipped behavior, everything else goes to the deferred register under the follow-up filter. If it works, the same front end for 1.10.0–1.12.0.

## Decisions

- 2026-12-21 · triage 1A: #2399 #2398 → 1.9.0 own runs; #2397 → Backlog.
- 2026-12-21 · Backlog runs #2220 #2206 #2203 #2187 #1330 moved to 1.9.0 (1A) and given as start-now runs.
- 2026-12-21 · triage 1A: #2389 → 1.9.0, own run, no predecessor.
- 2026-12-21 · triage 1A: #2381 #2380 #2379 #2372 #2370 → 1.9.0 own runs; #2371 → 1.9.0 after #2381 (SonarCloud.yml Test step). Comments on #2371 #2370.
- 2026-12-20 · round 3: 1A #2357 tight `(`/`[` for declarations, types, attributes (comment on #2357); 3A #2271 closed (completed by #2350). 2A #2358 one space behind `..` of spread and slice pattern with a pattern (comment on #2358). All outputs of 1.9.0 decided again.
- 2026-12-20 · triage 1A: #2360 #2356 #2355 → 1.9.0 own runs; #2357 #2358 → 1.9.0 one run (OQ, decision round before it starts); #2359 → 1.12.0 after `#2357 #2358`; #2363 → 1.10.0; #2362 → vNext. Comments on #2357 #2358 #2359.
- 2026-12-20 · 1.9.0 question round 2: 1A embedded statement of while/for/foreach/using/lock/fixed/do on its own line one level deeper, nested using/lock/fixed indented (not stacked); 2A `L: if (a)` with braces under `if`, RH5204 does not report; 3A #2172 closed (completed, FMT-BREAK-068 in 1.8.0), #2236 closed (not planned, no longer occurs). Comments on #2250 #2232 #2172 #2236. All outputs of 1.9.0 are now decided.
- 2026-12-20 · the four claim runs (#2307–#2310, stalled since 12-13) are finished first.
- 2026-12-13 · one version at a time: 1.9.0 runs started only after the v1.8.0 tag (now tagged).
- 2026-12-11 · 1.9.0 question round 1: 1A with no blank line between two fields (an authored one between undocumented fields removed); 2A `reihitsu.json` `formatting.maximumLineLength` 150 + CLI `--max-line-length`; 3A outermost first; 4A keep authored wraps that fit; 5A enum one per line (shipped in 1.8.0); 6A spacing rows a–g; 7A join rows a–i; 8B keep braces, indented under the label (already so on main).

## Plan

Open issues: 22 on milestone 17 (2026-12-21). Inventory restored from history: inventory/survey-1.9.0.md, runs-1.9.0.md, line-breaks-split.md.

Claim PRs #2307 #2308 #2309 #2310 merged 2026-12-20.

Merged since Status 2026-12-21 c: #2384 (`#1659 #1538`) #2385 (#2380) #2386 (#2381) #2387 (#2379) #2388 (#2372).

Runs in progress: #2382 (R8 `#2103 #2104 #2108`), #2383 (R15 `#2250 #2232`).

Start-now set (2026-12-21 (f)+(h), origin/main 9d2887a4; #2371 closed 20:25): #2389 · #2220 · #2206 · #2203 · #2187 · #1330 (the last five from Backlog, inventory/backlog-parallel.md) — mutually disjoint and disjoint from #2382 #2383 #2389; no output decision. Still in Backlog: #2015 (OQ error text; after #2187), #2209 (OQ; after #2206), #2254 (runs alone), #2216 (OQ AOT trade-off), #2074 #1864 (SHARED-COMMENT-012 decisions with #1572; after #2382 #2383).

After-merge list:
- R8 → `#2097 #2105 #2106` (R9; join code, `line-breaks.md` FMT-BREAK-031 list)
- R15 → `#2357 #2358` (RS; `horizontal-spacing.md`; outputs decided in round 3)
- R8 and R15 → #2370 (both change analyzer specs; R8 also `documentation/rules/RH5113.md`; #2370 runs beside no run that changes a rule page or analyzer spec)
- R8, R9 and R15 → #2228 → #2229 → #2230 → close umbrella #2176
- #2340 only when a stable .NET SDK ships Roslyn 5.13 (2026-12-21: latest still 11.0.101 / Roslyn 5.12.0); else to 1.10.0 at finish

## Status

Status 2026-12-21 (k): triage answered 1A, applied.
Status 2026-12-21 (j): triage asked — 3 issues. Question 1, 1A apply / 1B change rows, recommended 1A: #2399 → 1.9.0 own run (SelfHosting.Test RepositoryRoot) · #2398 → 1.9.0 own run (Tooling.Test deep-nesting helpers) · #2397 → Backlog (architecture test for dead Core members; open points, may remove FluentChain.AttachedParts and touch specs).
Status 2026-12-21 (i): answered 1A — five Backlog issues moved to 1.9.0.
Status 2026-12-21 (h): Backlog check done; proposed 5 Backlog runs. Asked: 1 milestone of the five when started — A move to 1.9.0 (recommended) / B stay in Backlog.
Status 2026-12-21 (g): maintainer has spare capacity, asks what else can run in parallel, possibly from Backlog; planning agent writes inventory/backlog-parallel.md (Backlog issues disjoint from #2382 #2383 #2371 #2389).
Status 2026-12-21 (f): batch — 5 merges, R8/R15 in progress; start-now #2371 #2389; #2370 now also after R8.
Status 2026-12-21 (e): triage answered 1A, applied.
Status 2026-12-21 (d): triage asked — 1 issue. Question 1: #2389 → 1.9.0 own run, no predecessor (scripts/trace/, scripts/README.md); 1A apply / 1B change, recommended 1A.
Status 2026-12-21 (c): batch — all eleven runs of Status g merged; start-now set given (7 runs), after-merge list rebuilt.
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

`/coordinator batch` now (#2382 #2391–#2396 merged; #2383 in progress; new #2399 #2398). Then On merges `/coordinator batch` (in progress or to start: #2382 #2383 #2389 #2220 #2206 #2203 #2187 #1330). Check at each batch whether a stable .NET SDK ships Roslyn 5.13 (#2340).
