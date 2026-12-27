# Coordinator state

Active milestone: **1.10.0** (milestone 18). Branch: `coordinator`.
Theme (roadmap): comments, blank lines, doc-comment formatting, directive and comment line ends.

Milestone numbers: Backlog = 20, 1.10.0 = 18, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. Released: v1.9.0 (finish: TRIVIA-FREE: 1801 / 1971 passed (91.4 %), src 953/1018, Scruffy 848/953). Milestone 1.9.0 (17) still open on GitHub, 0 issues: the maintainer closes it.

Plan source: roadmap.md 1.10.0 and inventory/plan-1.10.0.md (in the history of `coordinator` at d8447c87~1). Runs R1–R22 as named there.

## Decisions

- 2026-12-26 · triage 1A: #2504 → 1.10.0; #2502 had already merged (#2503), so #2504 is its own run, start now (the A fallback). Comment on #2504 corrected; the wrong comment on #2502 deleted.
- 2026-12-26 · triage 1A: #2502 → 1.10.0, own run, start now. Comment posted.
- 2026-12-25 · #2047 1B: stays in vNext.
- 2026-12-25 · maintainer: budget smaller again — focus on 1.10.0 only; no new runs from 1.11.0/1.12.0/Backlog are given. Given but not started from other milestones (#1444, #1272, #1157, #2449, `#2145 #2144`, #2493) are withdrawn unless already running.
- 2026-12-25 · triage 1A: #2494 → 1.10.0, own run, start now. Comment posted.
- 2026-12-25 · triage 1A: #2492 → 1.10.0 (start now), #2493 → Backlog (start any time; moves to 1.10.0 when done), #2484 → vNext. Comments posted.
- 2026-12-24 · maintainer: an issue from another milestone moves to 1.10.0 only once it is done (closed by its merge), not when its run is given; replaces the earlier "move when given" rule. #1157 #2449 #2145 #2144 moved back to 1.12.0. Answers still group runs by source milestone.
- 2026-12-24 · triage 1A: #2483 and #2482 → 1.10.0, own runs, start now. Comments posted.
- 2026-12-24 · triage 1A: #2447 → 1.10.0 (start now), #2469 → 1.10.0 after #1265, #2470 → 1.10.0 after #2290 (R17), #2446 → vNext. Comments posted.
- 2026-12-23 · 1A: runs from 1.11.0/1.12.0/Backlog start beside 1.10.0 and merge when green; each issue moves to 1.10.0 when its run is given (plan: inventory/plan-parallel.md, P runs). Answers list each batch grouped under its source milestone (headings), so the maintainer can prioritize.
- 2026-12-23 · maintainer: plan for maximum parallel work over the next ~22 h (budget); runs may start on the failing main and rebase onto the fix.
- 2026-12-22 · 1.10.0 runs started before the v1.9.0 tag, merged after it (R2 R3 R5 R7 R8 R9).

## Plan

Open issues: 4 on milestone 18 (2026-12-26): #2504 #2494 #1572 #959. #2340 moved to vNext by the maintainer (2026-12-26 12:13).

Merged since (e): #2495 (#2363), #2498 (#2483), #2499 (#2482), #2500 (#2470), #2501 (#2492); earlier #2487 (#2290), #2489 (#2447).

Runs in progress: #2496 (#959; pipeline.md, cleanup.md, documentation-comments.md, line-endings.md, CleanupPhase). Merged: #2503 (#2502). Given, no PR yet: #2494 (RH3102 fix), #2504 (RH5104 fix).

Start-now set: none new (2026-12-26 (c)).

After-merge list: #959 → #1572 (last run; pipeline.md, comment-placement.md, blank-lines.md, line-breaks-statements.md). When #1572, #2494, #2504 are done: `/coordinator finish`.

Out of focus (maintainer 2026-12-25): runs from 1.11.0/1.12.0/Backlog are not given; plan-parallel.md keeps their order.

Source milestone of moved issues (for answers): 1.11.0 — 1349 1710 1294 1293 1711 1352 1292 1354 1265; 1.12.0 — 1158 1843 1155 1649 1273 2120 2124 2135 1650 1445 1033 1157 2449 2145 2144; Backlog — 2439; 1.11.0 also 1709 1448.

P runs (inventory/plan-parallel.md) next: after #1293 + #1292 → #1709; after #1292 → #1448; after #1273 → #2135; after R10 → #1650, #1445; after R1 → #1157, #2449; after R1 + R12 → #1272; after R20 → #1355; after R6 R20 R21 → #1585; after R10 R21 → `#1154 #1844`; after R17 R21 → `#1864 #2074`; new-rule chain after R11, one at a time: #1356 → `#2145 #2144` → `#1827 #1739` → #2001 → `#1271 #2052` → #1930 → #1988 → #2233 → `#2252 #2251` → #1560 → #2359 → #1712 → #1159 → #2064 → `#1637 #1638`; doc chain #1091 (after #1294 #1293 #1711 #1352 #1292 #1349, #1709, #1448, R13) → #1449 → #1092 → #1341; #1444 (after #1354, R10, R11, R18) → #1083 (also R14, R20); #2254 alone, last.

After-merge list (1.10.0 R runs):
- #2441 (R7) → R4 `#1097 #1098` (CommentPositionUtilities, comment-placement.md); → R10 #2291 (R2 R8 merged)
- #2444 (R5) → R6 #2107 (pipeline.md); → R14 #1082 (cleanup.md, CleanupPhase)
- R1 → R12 #1148, R13 #961, R15 #1563
- R4 + R6 → R16 #1661
- R10 + R7 + R11 → R17 #2290
- R1 + R11 → R18 #1077 (R2 merged)
- R1 + R12 → R19 #2363
- R13 + R14 + R6 → R20 #959
- R16 + R19 + R15 + R20 → R21 #1572 (last)
- R22 #2340 blocked until a stable .NET SDK ships Roslyn 5.13 (also shares scripts/lib/dotnet-env.sh).

## Status

Status 2026-12-27 (b): release check done on 366b24df: no finding; TRIVIA-FREE: 1832 / 2008 passed (91.2 %) (src 981/1050, Scruffy 851/958; v1.9.0 on the same corpora gives the same counts); self-hosting clean. Nothing enters; notes written (inventory/release-notes-1.10.0.md).
Status 2026-12-27 (a): finish started — milestone 18 has no open issue and no open PR; release check delegated on origin/main 366b24df (CI of that commit still running) → inventory/release-check-1.10.0.md.
Status 2026-12-26 (f): batch — no merge since (e) besides #2503; nothing new to start; #2340 now in vNext (maintainer). Left: #959 (in #2496) → #1572; #2494, #2504 given, no PR yet.
Status 2026-12-26 (e): triage answered 1A; #2502 already merged (#2503), so given #2504 alone.
Status 2026-12-26 (d): triage asked — #2504 (RH5104 fix joins the tokens around a removed comment) → 1.10.0, one run with #2502 (same fix, RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider) if #2502 has not started, else after it. 1A apply / 1B change; recommended 1A.
Status 2026-12-26 (c): batch — #2495 #2498 #2499 #2500 #2501 merged; nothing new to start; #1572 waits for #959 (#2496); #2494 and #2502 given, no PR yet. SDK still 11.0.101.
Status 2026-12-26 (b): triage answered 1A, applied; given #2502.
Status 2026-12-26 (a): triage asked — #2502 (RH5104 fix vs. a directive behind the comment) → 1.10.0, own run, start now (sibling of #2447 #2492, both merged; RH5104 fix free). 1A apply / 1B change; recommended 1A.
Status 2026-12-25 (f): focus on 1.10.0; remaining 1.10.0 runs: #2363 #959 #2470 #2494 #2492 #2483 #2482, then #1572; #2340 blocked. #2047: 1B, stays in vNext.
Status 2026-12-25 (e): batch — 7 PRs merged, #1148 closed not planned; given #2363 #959 #2470 (1.10.0), #1444 (1.11.0), #1272 (1.12.0). Moved #1356 (done, from 1.11.0) to 1.10.0; #2047 (vNext, done, Playground) asked.
Status 2026-12-25 (d): triage answered 1A, applied; given #2494.
Status 2026-12-25 (c): triage asked — #2494 (RH3102 fix drops the line break behind a comment before `;`) → 1.10.0, own run, start now. 1A apply / 1B change; recommended 1A.
Status 2026-12-25 (b): triage answered 1A, applied; given #2492 (from 1.10.0) and #2493 (from Backlog).
Status 2026-12-25 (a): triage asked — #2492 (RH3201 fix vs. following directive) → 1.10.0, own run, start now (#2447, same shape for RH8302, merged as #2489); #2493 (apply-fix.sh memory) → Backlog, own run, start any time; #2484 (RH2009 without type information, OQ, needs #2481) → vNext. 1A apply / 1B change; recommended 1A.
Status 2026-12-24 (i): moved #1157 #2449 #2145 #2144 back to 1.12.0 (still open); from now on a done issue from another milestone moves to 1.10.0 at the next batch.
Status 2026-12-24 (h): batch — 6 PRs merged; given ten runs (six R runs, #2447, #1157, #2449, `#2145 #2144`); moved #1157 #2449 #2145 #2144 from 1.12.0.
Status 2026-12-24 (g): triage answered 1A, applied; given #2483, #2482.
Status 2026-12-24 (f): triage asked — #2483 (using-block comment, RH7201/RH7207 fixes and formatter) → 1.10.0 own run, start now; #2482 (RH5405 brace fixes, comment behind body) → 1.10.0 own run, start now. 1A apply / 1B change; recommended 1A.
Status 2026-12-24 (e): batch — merged #2471 (#2135), #2472 (#1448), #2473 (#2469), #2453 (R4), #2475 #2476 (CI); open #2474 (#1650), #2452 (R1). Given `#1445 #1033` (from 1.12.0, moved; one run: TargetAttributePlacementCodeFixProviderBase, attribute-targets.md). #1661 waits for #2452 (comment-placement.md, CommentPositionUtilities). Offered: #1356 now with the spec index / package README as a merge-time one-line conflict (exception, maintainer to say). #1709, #2439 given, no PR yet.
Status 2026-12-24 (d): batch — #2462 #2458 #2454 merged; given #1448 #2135 #1650 (moved to 1.10.0) and #2469; #2290 waits for #2452 (RH5104 report set). SDK still 11.0.101.
Status 2026-12-24 (c): batch — 16 PRs merged since (b), main green; start-now #1709 (moved from 1.11.0) and #2439; #2447 corrected to after #2452 (comment posted). SDK still 11.0.101 (#2340 blocked).
Status 2026-12-24 (b): triage answered 1A, applied; given #2447.
Status 2026-12-24 (a): triage asked — #2447 (RH8302 fix vs. directive) → 1.10.0 own run, start now; #2469 (RH7309 fix, region in header) → 1.10.0 after #1265 (type-regions, RH7309); #2470 (RH7501 fix, comment before `}`) → 1.10.0 after R17 #2290 (comment gate may already withhold it); #2446 (new rule: data rows per test method, OQ) → vNext. 1A apply / 1B change; recommended 1A.
Status 2026-12-23 (e): 1A applied; given and moved to 1.10.0 — from 1.11.0: `#1349 #1710` #1294 #1293 #1711 #1352 #1292 #1354 #1265; from 1.12.0: `#1158 #1843` `#1155 #1649` #1273 `#2120 #2124`; from Backlog: #2439.
Status 2026-12-23 (d): plan-parallel.md written (49 P runs over 1.11.0/1.12.0/Backlog; 13 start-now beside 1.10.0). Asked: 1A start now, merge when green, each issue moves to 1.10.0 when given (standing rule) / 1B start now, merge only after the v1.10.0 tag, milestones kept / 1C not now; recommended 1A.
Status 2026-12-23 (c): batch — main 64c0b2e8 (fix pending in another session). Given: R1 `#962 #1533 #2111`, R11 #1160, R4 `#1097 #1098`, R10 #2291, R6 #2107, R14 #1082 (no shared files). Planning agent for 1.11.0/1.12.0/Backlog runs beside 1.10.0 → inventory/plan-parallel.md. 2 issues without milestone (#2446 #2447): next triage.
Status 2026-12-23 (b): #2444 (R5) and #2441 (R7) merged; main fails tests after the merges (contradiction between merged PRs), analyzed in a separate session by the maintainer. Hold: no new run is given until main is green again; the fix PR joins the next batch as a predecessor of runs touching its files.
Status 2026-12-23 (a): started 1.10.0 — merged origin/main 4d58ae3a; 4 early runs merged, 2 in progress; start-now R1 and R11; R4 and R10 wait for #2441, R6 and R14 for #2444.

## Next

Wait for the release check (inventory/release-check-1.10.0.md); if it is missing, run `/coordinator finish` again. Then ask about its findings (A/B/C), write the notes, close out.
