# Coordinator state

Active milestone: 1.12.0 (milestone 21). Branch: `coordinator`. Roadmap theme: layout rules follow the formatter (P11 counterparts) and the rules' own gaps.

Milestone numbers: Backlog = 20, 1.12.0 = 21, vNext = 2. 1.11.0 = 19 (released as `v1.11.0`; open on GitHub with 0 issues — the maintainer closes it).

Previous release: TRIVIA-FREE: 1841 / 2018 passed (91.2 %) (src 990/1060, Scruffy 851/958) at v1.11.0.

## Decisions

- 2027-01-02 #2603 to #2617, #2623 to #2626: into 1.12.0 (`#2624 #2625` one run, the others singletons, #2605 after #2589). #2618 to #2622: vNext.
- 2027-01-02 #2593, #2595 to #2598 (no milestone): the maintainer handles them without the coordinator; do not plan, place, or offer them.
- 2027-01-02 #1638: a run of its own, split from #1637.
- 2027-01-02 #2589, #2578, #2340: from vNext into 1.12.0.
- 2027-01-02 #2340: go back to Roslyn 5.12 and remove the toolset reference; the upgrade comes with the next release, once the SDK ships it, without an issue.
- 2027-01-02 the coordinator monitors the sessions less; the maintainer handles the questions of the runs in their sessions.
- 2027-01-02 #2585, #2586: closed as not planned by the maintainer; #2589 is in vNext.
- 2027-01-02 #2585, #2586: into 1.12.0; planned as one run (both change when the RH2005 fix is withheld), before #2254.
- 2027-01-01 #2582: into 1.12.0, a run of its own, before #2254.
- 2027-01-01 batch size: not everything has to run in parallel (maintainer).
- 2027-01-01 #2576, #2577: into 1.12.0, each a run of its own, before #2254; #2578: to vNext (1A).
- 2026-12-31 batch size: start at most half of the start-now set of (y) and split the overlapping runs into two batches (maintainer).
- 2026-12-31 #2564, #2565: into 1.12.0 (maintainer: everything into the milestone). Each a run of its own; #2564 before #2254.
- 2026-12-31 process: a session challenges and implements parallel registry runs — registry files in three categories, rule IDs reserved, `FMT-*`/`SHARED-*` numbers assigned by the coordinator over `send_message` (its removal from the deny list approved). Merged as PR #2563.
- 2026-12-30 #1864: closed as not planned (2A).
- 2026-12-30 #2558: into 1.12.0 (maintainer).
- 2026-12-30 #2553, #2554: into 1.12.0 (maintainer). #2553 after #2412; #2233 after #2553. #2554 has no predecessor.

- 2026-12-30 #2493, #2254, #2074, #1864: from Backlog into 1.12.0 (1A): #2493 at once, `#1864 #2074` after #2542, #2254 alone and last.
- 2026-12-30 #2544: stays in 1.12.0, last in the registry chain (2A).

- 2026-12-30 #2541, #2542, #2543 (no milestone) and #2484, #2446, #2412, #2362, #2026 (from vNext): into 1.12.0 (maintainer: everything into the release; vNext except #2340). #2340 stays in vNext. The maintainer asked whether anything speaks against pulling in the Backlog too, and wants 1.12.0 to finish everything.

## Plan

Open issues (22): #2626, #2625, #2624, #2623, #2617, #2616, #2615, #2614, #2613, #2612, #2611, #2610, #2609, #2608, #2607, #2606, #2605, #2604, #2603, #2589, #2578, #2254. Merged since start: #2449 (PR #2535), #1156 (PR #2538), #1157 (PR #2534), #1154 #1844 (PR #2537), #1988 (PR #2536, RH5207), #2252 #2251 (PR #2539), #1272 (PR #2540), #2145 #2144 (PR #2545, RH5117/RH5118), #2493 (PR #2547), #2362 (PR #2548), #2542 (PR #2549), #2484 (PR #2550), #2412 (PR #2546), #2541 (PR #2551, RH5119), #2074 (PR #2552), #2553 (PR #2557), #2446 (PR #2555, RH2010), #2554 (PR #2556), #2558 (PR #2560), #2543 (PR #2562, RH5050–RH5053), #2565 (PR #2569), #1930 (PR #2566, RH5309), #2544 (PR #2568, RH2011), #2359 (PR #2570, RH6026/RH6027), #2233 (PR #2567, RH5120/RH5121), #2564 (PR #2574), #2026 (PR #2575, RH2112), #2064 (PR #2573, RH3108), #1560 (PR #2572, RH5122/RH5123), #2001 (PR #2571, RH5310), #2577 (PR #2581), #2576 (PR #2580), #1827 #1739 (PR #2579, RH5124/RH5125, FMT-BREAK-107), #2582 (PR #2584), #1271 #2052 (PR #2583), #1159 (PR #2587, RH5126/RH5127), #2340 (PR #2591), #1638 (PR #2590, RH6028), #1637 (PR #2592, RH5128 to RH5130).

Runs in progress:
- #2589: session https://claude.ai/code/session_01DjPkKwziniS3WiK8EjrCrs, started 2027-01-02 15:30 UTC; draft PR #2602
- #2604: session https://claude.ai/code/session_01DjPkKuGyFgkRJBEtWLJRkS, started 2027-01-02 16:52 UTC; draft PR #2635
- #2623: session https://claude.ai/code/session_01DjPkKupvNuXMVYpMLZQxaT, started 2027-01-02 16:52 UTC; draft PR #2628
- #2615: session https://claude.ai/code/session_01DjPkKvkMKRBBprcYkNSGRR, started 2027-01-02 16:53 UTC; draft PR #2629; assigned FMT-SPACE-047
- #2606: session https://claude.ai/code/session_01DjPkKvNLFMBYnxJ7LzVWgb, started 2027-01-02 16:53 UTC; draft PR #2630
- #2612: session https://claude.ai/code/session_01DjPkKxGWJuuyBRveL1kHFn, started 2027-01-02 16:53 UTC; draft PR #2631
- #2626: session https://claude.ai/code/session_01DjPkKwTc2SEnZV41n3MwFA, started 2027-01-02 16:53 UTC; draft PR #2636
- #2608: session https://claude.ai/code/session_01DjPkKxH92EbB86TmxQCpmV, started 2027-01-02 16:53 UTC; draft PR #2632
- #2610: session https://claude.ai/code/session_01DjPkKxro5VDMvXra679XLW, started 2027-01-02 16:53 UTC; draft PR #2634
- #2613: session https://claude.ai/code/session_01DjPkKw9Z5Wy6vfthtuUJoB, started 2027-01-02 16:53 UTC; draft PR #2633

Graph: `inventory/plan-register-formatter.md` and `inventory/plan-register-analyzer.md` (file sets against fdd86243 and the branch of #2589, which holds only specs so far; its code is a forecast).

Start-now set (0 runs next to #2589; no certain file shared; possible new prefixes in brackets):

Possible overlap with #2589: 8 `structural-transforms.md` (other requirements), 9 `shared/code-fixes.md` SHARED-FIX-013; weaker 4 `diagnostics.md`, 5 and 7 their code-fix providers, 6 `SyntaxTriviaUtilities`. A SHARED-FIX or SHARED-DIAG number goes to #2589 first.

After-merge list:
- after #2604 → `/squad #2603` (`PrecheckPhase`, `unsupported-syntax.md`, when the run refuses the input)
- after #2615 → `/squad #2607` (`horizontal-spacing.md`, FMT-SPACE)
- after #2603 and #2610 → `/squad #2609` (`KeptDocumentationComments`, `structural-transforms.md`)
- after #2589 → `/squad #2605` (RH2005 fix), `/squad #2611` (`RH3001.md`), `/squad #2616` (RH51## range, SHARED-FIX-013), `/squad #2624 #2625` (`RH5127.md`)
- after #2589 and #2623 → `/squad #2617` (`ReihitsuCodeFixProviderBase`, RH5310 tests)
- after #2589 and #2609 → `/squad #2614` (`RH7201.md` to `RH7207.md`, FMT-USING)
- after #2589 and `#2624 #2625` → `/squad #2578` (diagnostics of many rules; OQ). Its file set under answer A or B covers many analyzers, so it runs without other analyzer runs
- after every other run → `/squad #2254` (alone, last)

## Status

Status 2027-01-02 (bx): all nine runs have claimed their issues. #2615 asked for a number; assigned FMT-SPACE-047 (free on `main`; no other run holds the prefix).

Status 2027-01-02 (bw): answered `all`. Starting #2604, #2623, #2615, #2606, #2612, #2626, #2608, #2610, #2613 in this order; `Runs in progress` shows which have started.

Status 2027-01-02 (bv): batch — no merge of a run since (bu); #2589 in progress (draft PR #2602). Asked: which runs of the start-now set to start (numbers 1–9 as in `Plan`; `all`, numbers, `only <N>` for the first N, or `none`) — recommended `only 7`; 8 and 9 are the likeliest to share a spec with #2589.

Status 2027-01-02 (bu): answered 1A; milestones set, comments on #2605, #2624, #2625.

Status 2027-01-02 (bt): triage — 24 new issues from the evaluation of the deferred register, #2603 to #2626 (#2593, #2595 to #2598 stay with the maintainer). Asked: 1A 19 issues into 1.12.0: #2603 to #2617, #2623 to #2626 (`#2624 #2625` as one run, the others singletons; #2605 after #2589; all before #2254), and the 5 cleanups #2618 to #2622 into vNext / 1B change rows — recommended 1A. (OQ): #2608, #2623.

Status 2027-01-02 (bs): answered yes. Starting #2589; `Runs in progress` shows whether it has started.

Status 2027-01-02 (br): batch — #2592 merged (#1637); nothing of 1.12.0 in progress. Outside the milestone: #2593 is claimed (draft PR #2600, not started by the coordinator); #2595 to #2598 (process review) have no milestone. Asked: start #2589 (yes or no) — recommended yes.

Status 2027-01-02 (bq): #2591 (#2340) and #2590 (#1638) merged; only #1637 is in progress.

Status 2027-01-02 (bp): #2340 is ready for review (PR #2591). For the release notes, as its run reports: a file with a `#!` line in an inactive `#if` branch is now skipped as a file with a syntax error, and the analyzer package loads in SDK 11.0.101 again.

Status 2027-01-02 (bo): #1637 asked for numbers; assigned RH5128, RH5129, RH5130 (free on `main`; no other run in the RH51## range).

Status 2027-01-02 (bn): answered yes. Starting #1637; `Runs in progress` shows whether it has started.

Status 2027-01-02 (bm): batch — #2587 merged (#1159); #2340 and #1638 in progress as drafts. Asked: start #1637 (yes or no) — recommended yes.

Status 2027-01-02 (bl): #1638 asked for a number; assigned RH6028 (free on `main`; no other run in the RH60## range).

Status 2027-01-02 (bk): answered: start both. Starting #2340, #1638 in this order; `Runs in progress` shows which have started.

Status 2027-01-02 (bj): answer to (bi): everything of vNext goes into 1.12.0; placed and commented. The start was not answered. Asked: start #2340 and #1638 now (`all`, `1`, `2`, or `none`) — recommended `all`.

Status 2027-01-02 (bi): the maintainer wants to use the doubled allowance until 2027-01-03 16:00 local and asked what else can start. Asked: start #1638 now, split from #1637 (yes or no), and move #2589 from vNext into 1.12.0 (yes or no) — recommended yes to both.

Status 2027-01-02 (bh): (bf) is settled: #2585, #2586 closed, #2589 in vNext, both found on GitHub.

Status 2027-01-02 (bg): #1159 asked for numbers; assigned RH5126, RH5127 (free on `main`; no other run in progress).

Status 2027-01-02 (bf): the run for `#2585 #2586` ended without a change (PR #2588 closed unmerged); it reports that the maintainer decided that code fixes are judged only by the defines of the analyzed build, filed as #2589 (no milestone). #2585, #2586 are open and superseded by it: do not start them again. Asked: 1A close #2585, #2586 as not planned / 1B keep; 2A #2589 into 1.12.0, a run of its own after #1159 and `#1637 #1638`, before #2254 (both change `shared/code-fixes.md`) / 2B vNext — recommended 1A, 2A, since RH2005-006 to -008 are new in 1.12.0 and #2589 takes parts of them back.

Status 2027-01-02 (be): answered as recommended (`1, 2`). Starting #1159, `#2585 #2586` in this order; `Runs in progress` shows which have started. Held for the possible overlap with #1159: `#1637 #1638`; the next `batch` asks about it.

Status 2027-01-02 (bd): batch — #2583 (#1271 #2052) and #2584 (#2582) merged; no open PR, nothing in progress. #2585, #2586 placed in 1.12.0, comments posted. Asked: which runs of the start-now set to start (numbers 1–3 as in `Plan`; `all`, numbers, `only <N>` for the first N, or `none`) — recommended `1, 2`; 3 later because of the possible overlap with 1.

Status 2027-01-01 (bc): both runs are published (#2583, #2584), CI pending, not merged. `#1271 #2052` left `ConstructPartsCodeFixUtilities` unchanged, so `#1637 #1638` no longer overlaps it there. New issues without a milestone: #2585, #2586 (RH2005 fix); `/coordinator triage` places them.

Status 2027-01-01 (bb): answered as recommended (`1, 2`). Starting `#1271 #2052`, #2582 in this order; `Runs in progress` shows which have started. Held for the possible overlap in `ConstructPartsCodeFixUtilities`: `#1637 #1638`; the next `batch` asks about it.

Status 2027-01-01 (ba): batch — #2579 merged (#1827 #1739); no open PR, nothing in progress. Asked: which runs of the start-now set to start (numbers 1–3 as in `Plan`; `all`, numbers, `only <N>` for the first N, or `none`) — recommended `1, 2`; 3 later because of the possible overlap with 1.

Status 2027-01-01 (az): `#1827 #1739` is ready for review (PR #2579), the last run in progress.

Status 2027-01-01 (ay): #2580 merged (#2576). `#1827 #1739` asked for numbers; assigned RH5124, RH5125, and FMT-BREAK-107 (free on `main`; no other run in progress). The run now edits `line-breaks-lists-expressions.md` and changes the formatter, so `#1271 #2052`, #1159, and `#1637 #1638` stay behind its merge.

Status 2027-01-01 (ax): answered yes; #2582 placed in 1.12.0, comment posted. It can start now (#2577 has merged), but no start is approved yet.

Status 2027-01-01 (aw): #2581 merged (#2577). #2576 is ready for review (PR #2580). Asked: #2582 into 1.12.0, a run of its own before #2254 (yes or no) — recommended yes; its predecessor #2577 has merged.

Status 2027-01-01 (av): #2577 is ready for review (PR #2581). New issue without a milestone: #2582 (RH2005 fix, field used as a named attribute argument); `/coordinator triage` places it.

Status 2027-01-01 (au): answered: as recommended, but not everything has to run in parallel. Starting `#1827 #1739`, #2576, #2577 in this order; `Runs in progress` shows which have started. Held for `ConstructPartsCodeFixUtilities`, which `#1827 #1739` uses too: `#1271 #2052`, `#1637 #1638`; the next `batch` asks about them.

Status 2027-01-01 (at): batch — no merge since (as), no open PR, nothing in progress. Asked: which runs of the start-now set to start (numbers 1–5 as in `Plan`; `all`, numbers, `only <N>` for the first N, or `none`) — recommended `all`.

Status 2027-01-01 (as): answered 1A; milestones set and comments posted on #2576, #2577, #2578. No open issue is without a milestone.

Status 2027-01-01 (ar): #2571 merged (#2001); the second batch is complete, nothing in progress. Triage — asked: 1 placements of the three issues without a milestone: #2576 → 1.12.0, a run of its own; #2577 → 1.12.0, a run of its own; #2578 (OQ) → vNext. 1A apply as proposed (recommended); 1B change rows (`1B: #2578 → 1.12.0`: it then runs alone, after every other run but before #2254).

Status 2027-01-01 (aq): #2572 merged (#1560). #2001 is ready for review (PR #2571), the last run in progress.

Status 2027-01-01 (ap): #2573 merged (#2064). #2001 (PR #2571) and #1560 (PR #2572) are published, CI running. New issue without a milestone: #2578 (rules in a file with a syntax error, output question, changes many rules), next to #2576 and #2577; `/coordinator triage` places them.

Status 2027-01-01 (ao): #2575 merged (#2026). #2064 is ready for review (PR #2573); PR #2572 (#1560) has taken over `main` and no longer conflicts.

Status 2027-01-01 (an): #2574 merged (#2564). #2026 is ready for review (PR #2575). PR #2572 (#1560) is dirty since that merge; its run is told to take over `main`.

Status 2027-01-01 (am): #2564 is ready for review (PR #2574). New issues without a milestone: #2576 (RH7004), #2577 (RH2005); `/coordinator triage` places them.

Status 2027-01-01 (al): #1560 asked for two rule IDs; assigned RH5122 and RH5123 (free on `main`; no other run in progress holds an ID of RH51##). New overlap: #1560 and #2564 both edit `sdd/specs/shared/code-fixes.md`, in different requirements; a trial merge conflicts only there. Whichever merges second takes over `main`.

Status 2027-01-01 (ak): #2026 asked for one rule ID; assigned RH2112 (free on `main`; no other run in progress holds an ID of RH21##).

Status 2027-01-01 (aj): #2001 asked for one rule ID; assigned RH5310 (free on `main`; no other run in progress holds an ID of RH53##).

Status 2027-01-01 (ai): #2064 asked for one rule ID; assigned RH3108 (free on `main`; no other run in progress holds an ID of RH31##).

Status 2027-01-01 (ah): #2564 asked for one SHARED-FIX number; assigned SHARED-FIX-021 (free on `main`; no other run in progress adds to SHARED-FIX). The prefix is held until PR #2574 merges.

Status 2027-01-01 (ag): answered `1 to 5`: #2001, #1560, #2064, #2026, #2564. Starting them in this order; `Runs in progress` shows which have started. `#1827 #1739` and `#1637 #1638` are not approved; the next `batch` asks about them.

Status 2027-01-01 (af): batch — merged since (ae): #2567 (#2233); the first batch is complete, no open PR, nothing in progress. FMT-PIPE-045 is on `main`, so no run waits for it. Asked: which runs of the start-now set to start (numbers 1–7 as in `Plan`; `all`, numbers, `only <N>` for the first N, or `none`) — recommended `only 5`.

Status 2027-01-01 (ae): merged since (ad): #2566 (#1930), #2568 (#2544), #2570 (#2359). #2233 is ready for review (PR #2567), its CI still running. The second batch is not re-derived yet.

Status 2027-01-01 (ad): #2569 merged (#2565). #2233 asked for numbers; assigned RH5120, RH5121, and FMT-PIPE-045 (free on `main`; no other run in progress holds an ID of RH51## or an FMT-PIPE number).

Status 2026-12-31 (ac): #1930 asked for one rule ID; assigned RH5309 (free on `main`; no other run in progress holds an ID of RH53##).

Status 2026-12-31 (ab): #2359 asked for two rule IDs; assigned RH6026 and RH6027 (free on `main`; no other run in progress holds an ID of RH60##).

Status 2026-12-31 (aa): #2544 asked for one rule ID; assigned RH2011 (free on `main`; no other run in progress holds an ID of RH20##).

Status 2026-12-31 (z): answered: at most half, overlaps split into two batches. First batch, no conditional overlap and no shared rule-ID range: #1930, #2233, #2359, #2544, #2565. Starting them in this order; `Runs in progress` shows which have started. Second batch, not approved yet, to be asked about by the next `batch`: `#1827 #1739`, #2001, #1560, `#1637 #1638`, #2026, #2564.

Status 2026-12-31 (y): batch — graph re-derived, comments on #2564 and #2565. Asked: which runs of the start-now set to start (numbers 1–11 as in `Plan`; `all`, numbers, `only <N>` for the first N, or `none`) — recommended `all`.

Status 2026-12-31 (x): triage — #2564, #2565 moved to 1.12.0 (maintainer), comments pending until the graph is re-derived. Batch started: no open PR, nothing in progress, no merge since (w); planning agent re-deriving the graph against `origin/main` (f3add545) under the rules of #2563.

Status 2026-12-31 (w): #2543 merged (PR #2562); nothing in progress. New issues without a milestone: #2564 (bug, RH8401/RH5104 next to skipped text), #2565 (tooling, lane-check.sh broken pipe).

Status 2026-12-31 (v): #2543 asked for one more number; assigned FMT-UNSUP-027 (free on `main`, no other run in progress).

Status 2026-12-31 (u): #2543 asked for numbers; assigned RH5050–RH5053 and FMT-BLANK-027/-028 (free on `main`, no other run in progress). The answer was delivered, so messages work in both directions with an active run.

Status 2026-12-31 (t): `send_message` available here. A reply to the process session failed: "Cannot send events to inactive session". Coordinator → active run is still untested; a run whose session went inactive after publishing cannot be told to take over `main`, so the maintainer tells it.

Status 2026-12-31 (s): PR #2563 merged; `origin/main` (368f1a38) merged into `coordinator`, so `send_message` is no longer denied on it.

Status 2026-12-31 (r): PR #2563 open (process). Its session's test message arrived here, so run → coordinator delivery works; the other direction is untested, `send_message` is still denied.

Status 2026-12-31 (q): process session started at the maintainer's request; it opens a PR for the decision above.

Status 2026-12-31 (p): answered `all`; #2543 started with the worded prompt and a title.

Status 2026-12-31 (o): batch — merges since (n): #2560 (#2558); no open PR, nothing in progress. Asked: which runs to start (`/squad #2543`; `all` or `none`) — recommended `all`.

Status 2026-12-30 (n): PR #2561 merged — the coordinator command on `main` starts runs with the worded prompt and a session title.

Status 2026-12-30 (m): maintainer asked to test another prompt wording; the session for #2558 was created with a prompt that opens with words: "Run the squad on issue #2558: invoke the `squad` skill with the argument `#2558`, exactly as if I had typed `/squad #2558`." It works: the run claimed the issue with draft PR #2560 one minute later.

Status 2026-12-30 (l): answered 1 `all`, 2A. #1864 closed as not planned, comment posted. Start of `/squad #2558` failed, no session created: `create_session` refuses a prompt that opens with `/`. Not retried; the line was given to the maintainer to start.

Status 2026-12-30 (k): #2558 moved to 1.12.0 (maintainer), comment posted. Batch — merges since (j): #2552 (#2074), #2557 (#2553), #2555 (#2446), #2556 (#2554); no open PR, nothing in progress. Asked: 1 which runs to start (`/squad #2558`; `all` or `none`) — recommended `all`; 2 #1864 (2A close as not planned; 2B keep, as a run of its own) — recommended 2A.

Status 2026-12-30 (j): #2553, #2554 moved to 1.12.0 (maintainer). Batch — merges since (i): #2546 (#2412), #2551 (#2541); `#1864 #2074` in progress (PR #2552); start-now set given: #2446, #2553, #2554.

Status 2026-12-30 (i): batch — merges since (h): #2545 (#2145 #2144), #2547 (#2493), #2548 (#2362), #2549 (#2542), #2550 (#2484); #2412 in progress (PR #2546); start-now set given: #2541, #1864 #2074.

Status 2026-12-30 (h): batch — no merges and no open PR since (g); nothing in progress; start-now set unchanged (six runs).

Status 2026-12-30 (g): answered 1A, 2A; #2493, #2254, #2074, #1864 moved to 1.12.0, comments posted on them and on #2544; #2493 added to the start-now set.

Status 2026-12-30 (f): comments posted on the eight placed issues; start-now set given. Asked: 1 Backlog (1A take all four: #2493 now, `#1864 #2074` after #2542, #2254 alone last; 1B take #2493 and #2254, leave #1864/#2074 in Backlog; 1C leave the Backlog as is) — recommended 1A; 2 #2544 (2A keep in 1.12.0, last in the registry chain; 2B move to vNext) — recommended 2A.

Status 2026-12-30 (e): triage — maintainer placed #2541, #2542, #2543, #2484, #2446, #2412, #2362, #2026 in 1.12.0; milestones set; comments pending until their runs are planned; planning agent placing them (and the Backlog #2493, #2254, #2074, #1864 as candidates) into the graph. Merged since (d): #2539 (#2252 #2251), #2540 (#1272).

Status 2026-12-29 (d): batch — merges since (c): #2535 (#2449), #2538 (#1156), #2534 (#1157), #2537 (#1154 #1844), #2536 (#1988); start-now set given: #1272, #2252 #2251.

Status 2026-12-29 (c): planning done; start-now set of five runs given (#2449, #1156, #1157, #1154 #1844, #1988); after-merge list in Plan.

Status 2026-12-29 (b): started 1.12.0; merged `origin/main` (c2cfb76f) into `coordinator`; planning agent re-deriving the run graph.

## Next

After each merge: `/coordinator batch` asks about the runs of the after-merge list whose predecessors have merged.
