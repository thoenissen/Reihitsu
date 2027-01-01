# Coordinator state

Active milestone: 1.12.0 (milestone 21). Branch: `coordinator`. Roadmap theme: layout rules follow the formatter (P11 counterparts) and the rules' own gaps.

Milestone numbers: Backlog = 20, 1.12.0 = 21, vNext = 2. 1.11.0 = 19 (released as `v1.11.0`; open on GitHub with 0 issues — the maintainer closes it).

Previous release: TRIVIA-FREE: 1841 / 2018 passed (91.2 %) (src 990/1060, Scruffy 851/958) at v1.11.0.

## Decisions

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

Open issues (17): #2564, #2544, #2359, #2254, #2233, #2064, #2052, #2026, #2001, #1930, #1827, #1739, #1638, #1637, #1560, #1271, #1159. Merged since start: #2449 (PR #2535), #1156 (PR #2538), #1157 (PR #2534), #1154 #1844 (PR #2537), #1988 (PR #2536, RH5207), #2252 #2251 (PR #2539), #1272 (PR #2540), #2145 #2144 (PR #2545, RH5117/RH5118), #2493 (PR #2547), #2362 (PR #2548), #2542 (PR #2549), #2484 (PR #2550), #2412 (PR #2546), #2541 (PR #2551, RH5119), #2074 (PR #2552), #2553 (PR #2557), #2446 (PR #2555, RH2010), #2554 (PR #2556), #2558 (PR #2560), #2543 (PR #2562, RH5050–RH5053), #2565 (PR #2569).

Runs in progress:
- #1930: session https://claude.ai/code/session_01DjPkKurvRVa3QHm3TMCSho, started 2026-12-31 22:30 UTC; PR #2566 ready for review, not merged; assigned RH5309 (no FMT/SHARED number)
- #2233: session https://claude.ai/code/session_01DjPkKvGHccNteDtZnToUMi, started 2026-12-31 22:30 UTC; PR #2567 ready for review, not merged; assigned RH5120, RH5121, FMT-PIPE-045 (no SHARED number)
- #2359: session https://claude.ai/code/session_01DjPkKtm7uLdyXMZ41RU5S7, started 2026-12-31 22:31 UTC; PR #2570 ready for review, not merged; assigned RH6026, RH6027 (no FMT/SHARED number)
- #2544: session https://claude.ai/code/session_01DjPkKxMukiH6KoLWWYSghS, started 2026-12-31 22:31 UTC; PR #2568 ready for review, not merged; assigned RH2011 (no FMT/SHARED number)

Graph: `inventory/plan-1.12.0-rederived.md` (against f3add545, rules of #2563); it replaces the run tables of the two older plans and the registry chain.

Start-now set (6 runs; certain files disjoint; possible new prefixes in brackets, no `FMT-*` expected):
1. `#1827 #1739`
2. #2001
5. #1560
7. `#1637 #1638`
8. #2026
10. #2564

Conditional overlaps, to watch when a run asks for numbers: #2233 / #1560 (`line-breaks-statements.md`, `RH5103.md`), #2359 / `#1637 #1638` (`horizontal-spacing.md`), #1930 / `#1827 #1739` / #2001 (`line-breaks-lists-expressions.md`). A SHARED-FIX number goes to one run at a time. Merge order: the lower rule ID of a range first (RH51##: `#1827 #1739`, #2233, #1560, perhaps #1637; RH53##: #2001, #1930; RH60##: #2359, #1638; RH2###: #2026, #2544).

After-merge list:
- after #1930 and #2001 → `/squad #1271 #2052` (`line-breaks-lists-expressions.md`, `RH5303.md`)
- after #2233 → `/squad #2064` (`structural-transforms.md`)
- after `#1827 #1739`, #1930, and `#1271 #2052` → `/squad #1159` (`line-breaks-lists-expressions.md`, attribute argument commas); it may go before `#1271 #2052`, but not beside it
- after every other run → `/squad #2254` (alone, last)

## Status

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

When runs of the first batch have merged: `/coordinator batch` re-derives the start-now set and asks about the second batch. #1560 waits for #2233, `#1637 #1638` for #2359, `#1827 #1739` and #2001 for #1930, #2026 for #2544 (all at the maintainer's word on overlaps or the ID range); #2564 for #2233 (`code-fixes.md`).

To check in that batch: #2233 now changes the formatter's layout-only mode (FMT-PIPE-045, no braces around an embedded statement that is a part), which the 12-31 graph did not expect; code fixes of the second batch that delegate layout to the formatter and could lay out such a statement go after it.
