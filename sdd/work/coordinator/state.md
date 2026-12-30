# Coordinator state

Active milestone: 1.12.0 (milestone 21). Branch: `coordinator`. Roadmap theme: layout rules follow the formatter (P11 counterparts) and the rules' own gaps.

Milestone numbers: Backlog = 20, 1.12.0 = 21, vNext = 2. 1.11.0 = 19 (released as `v1.11.0`; open on GitHub with 0 issues — the maintainer closes it).

Previous release: TRIVIA-FREE: 1841 / 2018 passed (91.2 %) (src 990/1060, Scruffy 851/958) at v1.11.0.

## Decisions

- 2026-12-30 #2541, #2542, #2543 (no milestone) and #2484, #2446, #2412, #2362, #2026 (from vNext): into 1.12.0 (maintainer: everything into the release; vNext except #2340). #2340 stays in vNext. The maintainer asked whether anything speaks against pulling in the Backlog too, and wants 1.12.0 to finish everything.

## Plan

Open issues (18): #2359, #2252, #2251, #2233, #2145, #2144, #2064, #2052, #2001, #1930, #1827, #1739, #1638, #1637, #1560, #1272, #1271, #1159. Merged since start: #2449 (PR #2535), #1156 (PR #2538), #1157 (PR #2534), #1154 #1844 (PR #2537), #1988 (PR #2536, new rule RH5207).

Runs in progress: none.

Graph in `inventory/plan-1.12.0.md` (against c2cfb76f). Shared files the old plan missed: `Reihitsu.sln` (registry: lists every rule page) and the formatter specs whose P11 *Why* sentences name analyzer gaps — `line-breaks-lists-expressions.md`, `line-breaks-joins.md`, `line-breaks-statements.md`, `line-breaks-declarations.md`.

Start-now set (given 2026-12-29 (d)): `/squad #1272`, `/squad #2252 #2251` (the registry run).

After-merge list (one registry run open at a time; chain order is a priority — when a registry run merges, start the first later one whose other predecessors have merged):
- registry chain after `#2252 #2251`: `#2145 #2144` (also needs #1272) → `#1827 #1739` → #2001 → `#1271 #2052` (also needs #1272: `line-breaks-lists-expressions.md`) → #1930 → #2233 → #1560 → #2359 → #1159 → #2064 → `#1637 #1638` (also needs #2359)

Notes: #2251/#2252 formatter part already done by #2246 (FMT-BREAK-064); the analyzer part remains. #2449 requirements moved to `line-breaks.md` (FMT-BREAK-075, FMT-BREAK-048, FMT-INDENT-035); of the formatter-delegating fixes with query tests, only RH5403 (#2233) is in this milestone, so #2233 follows #2449. #1159's FMT-BREAK-012 claim is moot; #1272 instance 5 may already be met; #1271 names #1244 as closing with it, but #1244 is already closed.

## Status

Status 2026-12-30 (e): triage — maintainer placed #2541, #2542, #2543, #2484, #2446, #2412, #2362, #2026 in 1.12.0; milestones set; comments pending until their runs are planned; planning agent placing them (and the Backlog #2493, #2254, #2074, #1864 as candidates) into the graph. Merged since (d): #2539 (#2252 #2251), #2540 (#1272).

Status 2026-12-29 (d): batch — merges since (c): #2535 (#2449), #2538 (#1156), #2534 (#1157), #2537 (#1154 #1844), #2536 (#1988); start-now set given: #1272, #2252 #2251.

Status 2026-12-29 (c): planning done; start-now set of five runs given (#2449, #1156, #1157, #1154 #1844, #1988); after-merge list in Plan.

Status 2026-12-29 (b): started 1.12.0; merged `origin/main` (c2cfb76f) into `coordinator`; planning agent re-deriving the run graph.

## Next

Read `inventory/plan-1.12.0-additions.md` (re-run the planning agent if missing); post one comment per placed issue (milestone and the run's predecessors); answer the maintainer's Backlog and scope question; then `/coordinator batch`.
