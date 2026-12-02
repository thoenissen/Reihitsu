# Coordinator state

Active milestone: **1.7.0** (milestone 15). Branch: `coordinator`.
Theme (roadmap): T11 part A (line-break joins, extension blocks, switch arms, one-owner refactors); T7 clarity/design/performance/organization rule scope; Playground.

Milestone numbers: 1.7.0 = 15, 1.8.0 = 16, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, vNext = 2. Released: v1.6.0 (tag on 6bb4a8ada). Milestone 1.6.0 (14) is still open on GitHub (0 open issues): the maintainer closes it.

## Decisions

- 2026-12-02 · triage 2026-12-01: 1A placements applied — 1.7.0: #2037 #2038 #2048 #2049 #2050, #2058 (chain, after #1830 #1442), `#2060 #2061` (chain, after #956 #1442; #2061 → 1.8.0 if no shared mechanism); 1.8.0: #2039 (after #2037 #2038), `#1552 #2059`, #2063, #2066; 1.9.0: `#1556 #2040`, #2051, #2065; 1.10.0: `#1271 #2052`, #2062, #2064; vNext: #2046, #2047. Comments posted on #2039 #2040 #2047 #2052 #2058 #2059 #2060 #2061 #2062 #2063 #2064 #2066.
- 2026-11-29 · batch: runs must pass the lead's batch check without escalation 8 — one lane, one shared mechanism, at most 3 issues; singletons over loose bundles (A2b, A1, F0 each stopped on escalation 8 or grew too large).
- 2026-11-29 · triage: 1A placements applied; #2031 A (no look-through), #2030 A (not reported), #2028 A (reported), #2021 A (keep `static`), #2026 A (new rule, vNext); #2015 and #1982 stay without a milestone.
- 2026-11-29 · triage asks placements only; output questions and premise checks belong to the squad runs (see command changes).
- 2026-11-28 · #1645 #1652 #1653: no close by the coordinator; they go into their runs (#1645 #1652 → joins run, #1653 → accessor run), and the squad verifies, pins with a test, or closes.
- 2026-11-28 · #1602: narrowed to "never reported" for an anonymous method in an implicitly typed array whose other elements give no delegate type; own run.
- 2026-11-28 · premise notes posted as comments on #955 #1291 #1298 #1300 #1639 #1645 #1646 #1648 #1652 #1653 #1829 #1863 #1867 #1876 #1905 #1927.
- 2026-11-28 · answers show only the start-now set, no after-merge list; the coordinator keeps its analysis light and leaves premise checks to the squad runs.

## Plan

Open issues: 46 on milestone 15 (all placed in `inventory/runs-1.7.0-v2.md`, which replaces the old run groups A1b, A3, F1, E, J, AC, L).

New in 1.7.0 (triage 2026-12-01): own runs #2037, #2038, #2048, #2049, #2050; on the `line-breaks.md` chain: #2058 after #1830 and #1442, `#2060 #2061` after #956 and #1442. The 2026-11-29 start-now set is reported merged; `batch` re-derives the plan.

Runs in progress: none known.

Start-now set (given 2026-11-29):
/squad #2016 · /squad #2021 · /squad #1338 · /squad #1299 · /squad #1603 #877 · /squad #1602 · /squad #1867 · /squad #1916 · /squad #1816 #1723 · /squad #2023 #2025 · /squad #2024 · /squad #1960 · /squad #1645 · /squad #1652 · /squad #1653

After-merge list:
- #2016 → #2029 → (#2028, #2030 in parallel); #2030 → #2031
- #1603 #877 → #1278
- #1338 → #1845
- #1816 #1723 → #976 and #2022; #976 → #1950
- `line-breaks.md` chain, one at a time: after #2023 #2025, #1960, #2024 → #1785 #1636 → #955 → #1927 → #1648 #1863 → #1646 → #1639 → #1905 → #1875 #1876 → #1829 → #1830 (also after #2024) → #1291 → #1442 → #1889 → #956
- #1785 #1636 and #1960 → #1446 #1959 (off `line-breaks.md`, parallel to the chain)

Watch: #1442 may need a split by item; if #1863 is owned by `PropertyLayoutLineBreakRewriter` alone, run it alone before #1830.

## Coordinator command changes (collected; applied in one pull request to `main` at `finish`)

- Section 4 step 5 and section 2 step 4: the answer shows only the start-now set; drop the after-merge list from the answer (it stays in `Plan`).
- Section 4 step 3 and section 3 step 2: the coordinator does no premise or reachability checks of its own and decides no closes; it plans order and file conflicts only. Premise checks, pinning tests, and closes belong to the squad runs.
- Section 3 (`triage`): ask only the placement question; do not pose the output questions issues carry — the squad run asks them. Inventories for triage report placement and file sets only.
- Section 6 (runs): a run passes `squad/several-issues.md` as written — one lane per issue as `squad/lead.md` section 3 picks it, one shared mechanism (component, decision, or helper; not just an area), at most 3 issues and 2–3 rules or fixes; when in doubt, singletons. The planning agent reads `squad/several-issues.md` and the latest `squad/notes/` before grouping.
- Delegation (section 1): planning agents report file sets and dependencies, not verdicts on issues.

## Status

Status 2026-12-02 (a): triage applied (1A) — milestones set on 20 issues, decision comments on 12; nothing left without a milestone except #2015 #1982.
Status 2026-12-01 (a): triage of 20 issues without a milestone (inventory `inventory/triage-2026-12-01.md`; #2015 #1982 stay unplaced); asked 1 (placements: 1.7.0 own runs #2037, #2038, #2048, #2049, #2050; #2058 and run `#2060 #2061` on the `line-breaks.md` chain (#2058 after #1830 #1442; #2060 #2061 after #956 #1442); 1.8.0: #2039 (after #2037 #2038), `#1552 #2059`, #2063, #2066; 1.9.0: `#1556 #2040`, #2051, #2065; 1.10.0: `#1271 #2052`, #2062, #2064; vNext: #2046, #2047; 1A apply, 1B change rows); recommended 1A. Agent reports the whole 2026-11-29 start-now set merged: `/coordinator batch` is due after the answer.
Status 2026-11-29 (d): batch answered — new plan (one lane, one mechanism, ≤3 issues per run); 15 runs start now.
Status 2026-11-29 (c): batch started — no merges since (b), no runs in progress; re-planning every unstarted 1.7.0 run under the stricter grouping rule (inventory `runs-1.7.0-v2.md`).
Status 2026-11-29 (b): triage applied — milestones/labels set on 12 issues, decision comments on #2021 #2026 #2028 #2030 #2031; command change collected: triage asks placements only.
Status 2026-11-29 (a): triage of 14 issues without a milestone (inventory `inventory/triage-2026-11-29.md`); asked 1 (placements: 1.7.0 new run A1b `#2029 #2028 #2030 #2031` after `#2016`, new formatter run F1 `#2022 #2023 #2024 #2025` before AC and L, own runs `#2021` and `#2016`; #2027 → 1.8.0; #2026 → vNext; #2015 and #1982 stay without a milestone; 1A apply, 1B change rows), output questions 2 (#2031: 2A as today, 2B look through), 3 (#2030: 3A not reported, 3B as today), 4 (#2028: 4A reported, 4B as today), 5 (#2021: 5A keep static, 5B as today), 6 (#2026: 6A new rule, 6B not reported); recommended 1A, 2A, 3A, 4A, 5A, 6A.
Status 2026-11-28 (d): coordinator command changes collected for `finish`.
Status 2026-11-28 (c): answers applied (1: squads check, 2A, 3A); #1602 comment and 16 premise comments posted; `/squad #1602` added to the start-now set.
Status 2026-11-28 (b): planning done; start-now set given; asked 1 (close #1645 as shipped, #1652/#1653 as already giving option A: 1A close all three, 1B close #1645, pin #1652/#1653 in runs J/AC with `Refs`) and 2 (RH3106 #1602: 2A not reported, own run; 2B as today, close), and 3 (post the premise notes as comments: 3A yes, 3B no).
Status 2026-11-28 (a): start 1.7.0 — merged origin/main (6bb4a8ada) into coordinator; planning delegated (formatter runs, analyzer/playground runs).
Status 2026-11-28 (k, 1.6.0): finished 1.6.0, notes given.

## Next

`/coordinator batch` — the whole 2026-11-29 start-now set has merged; re-derive the 1.7.0 plan including the issues added by triage 2026-12-01. At `finish`: open the pull request with the collected coordinator command changes.
