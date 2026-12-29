# Coordinator state

Active milestone: 1.12.0 (milestone 21). Branch: `coordinator`. Roadmap theme: layout rules follow the formatter (P11 counterparts) and the rules' own gaps.

Milestone numbers: Backlog = 20, 1.12.0 = 21, vNext = 2. 1.11.0 = 19 (released as `v1.11.0`; open on GitHub with 0 issues — the maintainer closes it).

Previous release: TRIVIA-FREE: 1841 / 2018 passed (91.2 %) (src 990/1060, Scruffy 851/958) at v1.11.0.

## Decisions

## Plan

Open issues (24): #2449, #2359, #2252, #2251, #2233, #2145, #2144, #2064, #2052, #2001, #1988, #1930, #1844, #1827, #1739, #1638, #1637, #1560, #1272, #1271, #1159, #1157, #1156, #1154. Runs in progress: none.

Graph re-derived against `origin/main` c2cfb76f in `inventory/plan-1.12.0.md`. Shared files the old plan missed: `Reihitsu.sln` (it lists every rule page, so it counts as a registry), and the formatter specs whose P11 *Why* sentences name analyzer gaps — `line-breaks-lists-expressions.md`, `line-breaks-joins.md`, `line-breaks-statements.md`, `line-breaks-declarations.md`.

Start-now set (given 2026-12-29 (c)): `/squad #2449`, `/squad #1156`, `/squad #1157`, `/squad #1154 #1844`, `/squad #1988` (the only registry run).

Coordinator deviation from the agent's plan: the agent put `#2252 #2251` in the registry slot, on condition that it leaves `line-breaks-declarations.md` alone (FMT-BREAK-064 lives there, beside #1154's FMT-BREAK-023). A prompt carries no file fence, so `#2252 #2251` waits for #1154. #1988 (RH5205 or a new rule; shares no formatter spec) takes the slot.

After-merge list (one registry run open at a time; chain order is a priority — when a registry run merges, start the first later one whose other predecessors have merged):
- after #2449 merges → `/squad #1272` (`line-breaks-lists-expressions.md`)
- registry chain after #1988: `#2252 #2251` (also needs #1154) → `#2145 #2144` (also needs #2449, #1272) → `#1827 #1739` → #2001 → `#1271 #2052` → #1930 → #2233 (also needs #2449, #1156) → #1560 (also needs #1156) → #2359 → #1159 → #2064 (also needs #1154) → `#1637 #1638` (also needs #1154, #2359)

Notes: #2251/#2252 formatter part already done by #2246 (FMT-BREAK-064); the analyzer part remains. #2449 requirements moved to `line-breaks.md` (FMT-BREAK-075, FMT-BREAK-048, FMT-INDENT-035); of the formatter-delegating fixes with query tests, only RH5403 (#2233) is in this milestone, so #2233 follows #2449. #1159's FMT-BREAK-012 claim is moot; #1272 instance 5 may already be met; #1271 names #1244 as closing with it, but #1244 is already closed.

## Status

Status 2026-12-29 (c): planning done; start-now set of five runs given (#2449, #1156, #1157, #1154 #1844, #1988); after-merge list in Plan.

Status 2026-12-29 (b): started 1.12.0; merged `origin/main` (c2cfb76f) into `coordinator`; planning agent re-deriving the run graph.

## Next

The maintainer starts the five runs of the start-now set; after merges, `/coordinator batch`. Maintainer: close milestone 1.11.0 on GitHub.
