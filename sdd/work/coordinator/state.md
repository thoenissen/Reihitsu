# Coordinator state

Active milestone: **1.9.0** (milestone 17). Branch: `coordinator`.
Theme (roadmap): formatter completeness for trivia-free code — blank lines, spacing, joins, width wrapping with a line-length setting; plus small tooling/docs issues.

Milestone numbers: Backlog = 20, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. Released: v1.8.0 (previous finish: TRIVIA-FREE: 10 / 1868 passed (0.5 %), src 5/983, Scruffy 5/885).

Way of working for 1.9.0 (pilot, decision 2026-12-08, carried over): decide per area first — every output of the milestone is decided by the maintainer in one question round before its run starts (round 1 answered 2026-12-11, decisions on the issues); runs implement decided cases only; inside the area a run files only defects in shipped behavior, everything else goes to the deferred register under the follow-up filter. If it works, the same front end for 1.10.0–1.12.0.

## Decisions

- 2026-12-23 · release check finding 1 → B: #2449 on 1.12.0 (query expression layout, broader look at query syntax).
- 2026-12-22 · maintainer: 1.10.0 runs may start now, merged only after the v1.9.0 tag (overrides parallelism D for these). Given now: #1078 · `#2040 #1556` · `#960 #1579` · #1433 · #1280 · #1080 (no file shared with open 1.9.0 PRs). `#962 #1533 #2111` after #2438 merges; #2107 and `#1097 #1098` after #2431 merges. Every 1.10.0 PR rebases and re-formats after #2429.
- 2026-12-22 · #2176 1A: close at finish, after the release check's trivia-free measurement shows no line over the limit where a break point exists; else findings, stays open. Comment on #2176.
- 2026-12-22 · triage 1A: #2439 → Backlog (maintenance run of its own, after #2433). Comment on #2439.
- 2026-12-22 · maintainer wants 1.9.0 done today: start all open runs now and resolve overlaps at merge (exception to 'no shared file'). #2436 and #2130 given now (text-only overlaps with #2431 in spec files); #2429 stays after #2431 (it must rewrite with the finished wrap) and merges last with a fresh format run after rebase.
- 2026-12-22 · triage 1A: #2436 → 1.9.0 after `#2229 #2230`; #2130 after #2436. Comment on #2436.
- 2026-12-22 · #2340 → 1.10.0 (no stable SDK with Roslyn 5.13). Comment on #2340. The 1.9.0 notes keep the 1.8.0 toolset hint.
- 2026-12-22 · triage 1A: #2430 → 1.9.0 own run; #2429 → 1.9.0 after `#2229 #2230`, alone, last run. Comment on #2429.
- 2026-12-22 · parallelism: D, keep as is (no 1.10.0 runs before the v1.9.0 tag, no docs-only overlaps, no sweep). `#2229 #2230` run together after #2228 (comments on both).
- 2026-12-22 · triage 1A: #2422 → 1.9.0 own run; #2370 after it. Comment on #2422.
- 2026-12-22 · triage 1A: #2421 → 1.9.0 after #2418 and #2417. Comment on #2421.
- 2026-12-22 · triage 1A: #2418 #2416 → 1.9.0 own runs; #2417 → 1.9.0 after #2410; #2412 → vNext. Comment on #2417.
- 2026-12-22 · maintainer: extra capacity only for maintenance tasks, no new thematic areas; questions an issue carries are asked by its squad run, not prepared by the coordinator.
- 2026-12-21 · standing rule: every issue from another milestone that is given as a run moves to the active milestone when it is given (no question).
- 2026-12-21 · 1A #2015 keep today's texts, one owner; 2C #2209 unchanged, spec states quadratic cost; 3A #1460 #1477 #1562 #1819 #1615 #1394 #2015 #2209 → 1.9.0. Comments on #2015 #2209.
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

Open issues: 8 on milestone 17 (2026-12-22). Inventory restored from history: inventory/survey-1.9.0.md, runs-1.9.0.md, line-breaks-split.md.

Claim PRs #2307 #2308 #2309 #2310 merged 2026-12-20.

Merged since Status 2026-12-22 (k): #2423 (#2228) #2428 (#2370) #2432 (#2430) #2435 (deferred register; #1564 closed not planned).

Runs in progress: #2431 (`#2229 #2230`), #2433 (`#2421 #2164`, #2164 moved to 1.9.0), #2434 (#2397).

Start-now set (given 2026-12-22 (q), origin/main 3073d748): `#2229 #2230` (wrap engine, line-breaks-lists-expressions.md, rewriters) · #2430 (create-rule-doc.md) · #2421 (scripts/*, dotnet-env.sh, scripts/README.md, Analyzer.Package csproj) · #1564 (moved to 1.9.0; line-breaks.md FMT-BREAK-033) · #2397 (moved to 1.9.0; ArchitectureTests, FluentChain.cs, fluent-chain-layout.md, spec index)

After-merge list:
- `#2229 #2230` → #2176 closed by the coordinator at finish (after the trivia-free measurement)
- `#2229 #2230` (#2431) → #2436 (policy.md, failure-classes.md, test-implementer.md, line-breaks-lists-expressions.md, structural-transforms.md, pipeline.md) → #2130 (line-breaks.md, structural-transforms.md; move to 1.9.0 when given); #1564 closed not planned
- `#2421 #2164` run together (#2433); #2431 and #2433 both touch scripts/README.md
- every other run → #2429 (runs alone; repo-wide rewrite at the default max line length; last run of 1.9.0)

## Status

Status 2026-12-23 (c): finding 1 answered B → #2449 (1.12.0). Nothing enters; notes written (inventory/release-notes-1.9.0.md).
Status 2026-12-23 (b): release check done on 51ea99d0 (inventory/release-check-1.9.0.md): no blocker; TRIVIA-FREE: 1801 / 1971 passed (91.4 %) (src 953/1018, Scruffy 848/953; v1.8.0 re-measured 10 / 1939); self-hosting clean; #2176 closed (no over-long line with a break point). Asked: finding 1 (one-line query: clause after a wrapped orderby stays behind the last ordering, spec-conformant) — A into 1.9.0 / B 1.12.0 (layout) / C drop; recommended C, as a deferred-register entry.
Status 2026-12-23 (a): finish started — 1.9.0 has only #2176 open (closes at finish by decision); #2431 #2433 #2437 #2438 merged, #2429 closed by the maintainer; open PRs #2440–#2445 are 1.10.0 (merge after the tag). Release check delegated on origin/main 51ea99d0 → inventory/release-check-1.9.0.md.
Status 2026-12-22 (ab): 1.10.0 wave 1 given early (6 runs, merge after the v1.9.0 tag); R1 after #2438, R4 R6 after #2431.
Status 2026-12-22 (aa): #2176 answered 1A, applied. Merge order given: #2438 → #2437; #2433 any time; #2431 after the spec PRs; #2429 after #2431, merged last.
Status 2026-12-22 (z): asked — close umbrella #2176 by hand: 1A at finish, after the release check's trivia-free measurement shows no line over the limit where a break point exists (its last done-when) / 1B right after #2431 merges; recommended 1A. No PR closes #2176 (#2431 closes only #2229 #2230).
Status 2026-12-22 (y): triage answered 1A, applied.
Status 2026-12-22 (x): triage asked — #2439 (timing log counts) → Backlog (internal tooling, not needed for 1.9.0; shares scripts/lib/timing.sh / scripts/README.md with #2433); 1A apply / 1B change (e.g. → 1.9.0 after #2433), recommended 1A. #2434 (#2397) merged.
Status 2026-12-22 (w): 1.10.0 planned ahead (roadmap.md; inventory/plan-1.10.0.md, graph-1.10.0.md): 22 runs, wave 1 nine runs at the v1.9.0 tag.
Status 2026-12-22 (v): given #2436 #2130 now beside #2431 #2433 #2434; #2429 as soon as #2431 merges, merged last.
Status 2026-12-22 (u): batch — no merge since (t); nothing new to start; #2164 moved to 1.9.0 (in #2433).
Status 2026-12-22 (t): triage answered 1A, applied.
Status 2026-12-22 (s): triage asked — #2436 → 1.9.0 after `#2229 #2230` (#2431: line-breaks-lists-expressions.md, pipeline.md), then #2130 after #2436 (structural-transforms.md) and #2431 (line-breaks.md); 1A apply / 1B change, recommended 1A. Noted: #1564 closed not planned; #2431 and #2433 both touch scripts/README.md.
Status 2026-12-22 (r): #2340 moved to 1.10.0.
Status 2026-12-22 (q): batch — #2228 #2370 merged; start-now five runs; #1564 #2397 moved to 1.9.0.
Status 2026-12-22 (p): triage answered 1A, applied. #2423 (#2228) and #2428 (#2370) merged.
Status 2026-12-22 (o): triage asked — #2430 → 1.9.0 own run, start now (create-rule-doc.md) · #2429 → 1.9.0 after `#2229 #2230`, runs alone (repo-wide rewrite at default max line length; also the 'default limit tried on own code' agreement); 1A apply / 1B change, recommended 1A.
Status 2026-12-22 (n): answered D and yes to combining; `#2229 #2230` planned as one run.
Status 2026-12-22 (m): maintainer asks whether runs can be combined. Answered: combining shortens serial chains, does not add parallelism; proposed `#2229 #2230` as one run after #2228 (same wrap engine, lane, decided outputs); #1564+#2130 only if both docs lane; #2421+#2164 no shared mechanism. Pending: ok for `#2229 #2230`, and the A–D choice of Status l.
Status 2026-12-22 (l): maintainer asks how to work more in parallel (large budget). Asked: A start 1.10.0 runs now, PRs merge only after the v1.9.0 tag (recommended) / B allow docs-only overlaps (READMEs, spec text) between open runs / C fill the Backlog with maintenance: /process-review plus a findings sweep / D keep as is; combinable.
Status 2026-12-22 (k): batch — 3 merges; start-now #2370; #2421 now after #2228 (scripts/README.md).
Status 2026-12-22 (j): batch — 3 merges; start-now #2422 #2417; RS and #2228 in progress.
Status 2026-12-22 (i): triage answered 1A, applied.
Status 2026-12-22 (h): triage asked — #2422 → 1.9.0 own run, can start now (#1053 merged as #2415); #2370 then after #2422 (rule pages); 1A apply / 1B change, recommended 1A.
Status 2026-12-22 (g): batch — 6 merges; start-now RS, #2228, #1641; #2422 unplaced.
Status 2026-12-22 (f): triage answered 1A, applied.
Status 2026-12-22 (e): triage asked — #2421 → 1.9.0 after #2418 (#2419) and #2417 (shared scripts/lib/dotnet-env.sh, scripts/README.md); 1A apply / 1B change, recommended 1A.
Status 2026-12-22 (d): triage answered 1A, applied (4 milestones, 1 comment).
Status 2026-12-22 (c): triage asked — 4 issues. Question 1, 1A apply / 1B change rows, recommended 1A: #2418 → 1.9.0 own run (Reihitsu.Cli.csproj package on build) · #2417 → 1.9.0 after #2410 (#2411; same build-output-on-stdout cause) · #2416 → 1.9.0 own run (squad asks which rule gives way) · #2412 (OQ) → vNext (new formatter feature, bracing loop bodies; maintainer wants no new thematic area now).
Status 2026-12-22 (b): maintenance-only capacity — #2216 #1053 moved to 1.9.0 and given; remaining maintenance issues wait (#2164 #1641 #1564 #2130 #2397) or run alone (#2254); #1661 #1563 #1572 open the comment area (1.10.0), left.
Status 2026-12-22 (a): batch — 8 merges; start-now #2015; R15 R9 #2411 in progress.
Status 2026-12-21 (o): answered 1A 2C 3A, applied (2 comments, 8 milestones); standing rule recorded.
Status 2026-12-21 (n): six more runs proposed. Asked (inventory/more-parallel.md, Task A verbatim): 1 #2015 `--lang-version` message: A keep texts, one owner (recommended) / B capital I everywhere / C lower-case i everywhere; 2 #2209 RH3002 cost: A size bound / B combined Fix All check / C unchanged + spec states quadratic cost (recommended); 3 the six runs and #2015 #2209 move to 1.9.0 when started: A yes (recommended) / B stay in their milestones.
Status 2026-12-21 (m): maintainer wants more Backlog runs; none startable without a decision or running alone. Planning agent writes inventory/more-parallel.md: questions for #2015 #2209, and decision-free disjoint runs from 1.10.0–1.12.0 and Backlog.
Status 2026-12-21 (l): batch — 7 merges; start-now R9, #2399, #2398; R15 in progress.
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

Apply the answer to finding 1 (Status 2026-12-23 b). If nothing enters: write inventory/release-notes-1.9.0.md, commit, close out (section 5 step 5).
