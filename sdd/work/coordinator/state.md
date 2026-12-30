# Coordinator state

Active milestone: 1.12.0 (milestone 21). Branch: `coordinator`. Roadmap theme: layout rules follow the formatter (P11 counterparts) and the rules' own gaps.

Milestone numbers: Backlog = 20, 1.12.0 = 21, vNext = 2. 1.11.0 = 19 (released as `v1.11.0`; open on GitHub with 0 issues — the maintainer closes it).

Previous release: TRIVIA-FREE: 1841 / 2018 passed (91.2 %) (src 990/1060, Scruffy 851/958) at v1.11.0.

## Decisions

- 2026-12-30 #2493, #2254, #2074, #1864: from Backlog into 1.12.0 (1A): #2493 at once, `#1864 #2074` after #2542, #2254 alone and last.
- 2026-12-30 #2544: stays in 1.12.0, last in the registry chain (2A).

- 2026-12-30 #2541, #2542, #2543 (no milestone) and #2484, #2446, #2412, #2362, #2026 (from vNext): into 1.12.0 (maintainer: everything into the release; vNext except #2340). #2340 stays in vNext. The maintainer asked whether anything speaks against pulling in the Backlog too, and wants 1.12.0 to finish everything.

## Plan

Open issues (28): #2359, #2233, #2145, #2144, #2064, #2052, #2001, #1930, #1827, #1739, #1638, #1637, #1560, #1271, #1159, #2541, #2542, #2543, #2484, #2446, #2412, #2362, #2026, #2544, #2493, #2254, #2074, #1864. Merged since start: #2449 (PR #2535), #1156 (PR #2538), #1157 (PR #2534), #1154 #1844 (PR #2537), #1988 (PR #2536, RH5207), #2252 #2251 (PR #2539), #1272 (PR #2540).

Runs in progress: none.

Graph: `inventory/plan-1.12.0.md` (c2cfb76f) and `inventory/plan-1.12.0-additions.md` (b6708279). Shared registry files include `Reihitsu.sln`; the formatter specs whose P11 *Why* names analyzer gaps are shared too.

Start-now set (given 2026-12-30 (f)): `/squad #2145 #2144` (the registry run), `/squad #2412`, `/squad #2542`, `/squad #2362`, `/squad #2484`, and after (g) `/squad #2493`.

After-merge list:
- registry chain (one open at a time; priority order — when one merges, start the first later one whose other predecessors have merged): `#2145 #2144` → #2541 → #2446 → #2543 (also needs #2541, #2542, #2362) → `#1827 #1739` → #2001 → `#1271 #2052` → #1930 → #2233 (also needs #2412) → #1560 (also needs #2412) → #2359 → #1159 → #2064 (also needs #2412) → `#1637 #1638` (also needs #2359) → #2026 → #2544
- #2446 ships with a default limit (10 data rows): try it on this repository's tests before the release (about 140 test methods exceed it).
- after #2542 merges → `/squad #1864 #2074`
- after every other run that touches a code fix → `/squad #2254` (alone, last)

## Status

Status 2026-12-30 (h): batch — no merges and no open PR since (g); nothing in progress; start-now set unchanged (six runs).

Status 2026-12-30 (g): answered 1A, 2A; #2493, #2254, #2074, #1864 moved to 1.12.0, comments posted on them and on #2544; #2493 added to the start-now set.

Status 2026-12-30 (f): comments posted on the eight placed issues; start-now set given. Asked: 1 Backlog (1A take all four: #2493 now, `#1864 #2074` after #2542, #2254 alone last; 1B take #2493 and #2254, leave #1864/#2074 in Backlog; 1C leave the Backlog as is) — recommended 1A; 2 #2544 (2A keep in 1.12.0, last in the registry chain; 2B move to vNext) — recommended 2A.

Status 2026-12-30 (e): triage — maintainer placed #2541, #2542, #2543, #2484, #2446, #2412, #2362, #2026 in 1.12.0; milestones set; comments pending until their runs are planned; planning agent placing them (and the Backlog #2493, #2254, #2074, #1864 as candidates) into the graph. Merged since (d): #2539 (#2252 #2251), #2540 (#1272).

Status 2026-12-29 (d): batch — merges since (c): #2535 (#2449), #2538 (#1156), #2534 (#1157), #2537 (#1154 #1844), #2536 (#1988); start-now set given: #1272, #2252 #2251.

Status 2026-12-29 (c): planning done; start-now set of five runs given (#2449, #1156, #1157, #1154 #1844, #1988); after-merge list in Plan.

Status 2026-12-29 (b): started 1.12.0; merged `origin/main` (c2cfb76f) into `coordinator`; planning agent re-deriving the run graph.

## Next

The maintainer starts `/squad #2145 #2144`, `/squad #2412`, `/squad #2542`, `/squad #2362`, `/squad #2484`, `/squad #2493`; after merges, `/coordinator batch`. Backlog (milestone 20) is empty — the maintainer may close it.
