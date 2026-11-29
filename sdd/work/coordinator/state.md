# Coordinator state

Active milestone: **1.7.0** (milestone 15). Branch: `coordinator`.
Theme (roadmap): T11 part A (line-break joins, extension blocks, switch arms, one-owner refactors); T7 clarity/design/performance/organization rule scope; Playground.

Milestone numbers: 1.7.0 = 15, 1.8.0 = 16, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, vNext = 2. Released: v1.6.0 (tag on 6bb4a8ada). Milestone 1.6.0 (14) is still open on GitHub (0 open issues): the maintainer closes it.

## Decisions

- 2026-11-29 · batch: runs must pass the lead's batch check without escalation 8 — one lane, one shared mechanism, at most 3 issues; singletons over loose bundles (A2b, A1, F0 each stopped on escalation 8 or grew too large).
- 2026-11-29 · triage: 1A placements applied; #2031 A (no look-through), #2030 A (not reported), #2028 A (reported), #2021 A (keep `static`), #2026 A (new rule, vNext); #2015 and #1982 stay without a milestone.
- 2026-11-29 · triage asks placements only; output questions and premise checks belong to the squad runs (see command changes).
- 2026-11-28 · #1645 #1652 #1653: no close by the coordinator; they go into their runs (#1645 #1652 → joins run, #1653 → accessor run), and the squad verifies, pins with a test, or closes.
- 2026-11-28 · #1602: narrowed to "never reported" for an anonymous method in an implicitly typed array whose other elements give no delegate type; own run.
- 2026-11-28 · premise notes posted as comments on #955 #1291 #1298 #1300 #1639 #1645 #1646 #1648 #1652 #1653 #1829 #1863 #1867 #1876 #1905 #1927.
- 2026-11-28 · answers show only the start-now set, no after-merge list; the coordinator keeps its analysis light and leaves premise checks to the squad runs.

## Plan

Open issues (52 + 10 from triage 2026-11-29: #2016 #2021 #2022 #2023 #2024 #2025 #2028 #2029 #2030 #2031): #862 #877 #955 #956 #968 #973 #976 #1278 #1290 #1291 #1295 #1296 #1297 #1298 #1299 #1300 #1338 #1350 #1442 #1446 #1452 #1517 #1519 #1602 #1603 #1636 #1639 #1645 #1646 #1648 #1652 #1653 #1654 #1723 #1785 #1816 #1829 #1830 #1845 #1863 #1867 #1875 #1876 #1889 #1905 #1916 #1927 #1937 #1950 #1959 #1960 #1989.

New runs (triage 2026-11-29): `/squad #2016` → A1b `/squad #2029 #2028 #2030 #2031`; F1 `/squad #2022 #2023 #2024 #2025` (formatter, one at a time; before AC and L); `/squad #2021`. #2027 → 1.8.0, #2026 → vNext.

Runs in progress: none (no open pull requests on 2026-11-28).

Rule applied: `sdd/specs/formatter/line-breaks.md` is shared by every formatter run (and #1291), so formatter runs go one at a time; the refactor issues stay one run (as in the roadmap) instead of the inventory's three.

Start-now set (given 2026-11-28):
- F0 refactor: `/squad #1517 #1519 #1654 #862 #1937 #1989`
- A1 equality: `/squad #1290 #1295 #1296 #1297`
- A2a organization: `/squad #968 #1338` (shares Core ordering/modifier utilities and Organization fix bases with #1845)
- A2b small widenings: `/squad #973 #1298 #1300 #1350 #1452`
- A2c RH2001: `/squad #1299`
- A3 RH3002/RH3003: `/squad #1603 #877 #1278` (#1603 keeps `TokenSeparationUtilities.WouldMergeIntoOneToken`, else it touches LineBreakPhase files)
- P1 formatter query: `/squad #1816 #1723`
- A8 RH0001: `/squad #1867`
- A9 RH2009: `/squad #1916`
- A7 RH3106: `/squad #1602`

After-merge list:
- after P1 → `/squad #976`; after #976 → `/squad #1950` (Home.razor, PlaygroundFormatter.cs)
- after F0 → E `/squad #1636 #1785 #1446 #1959 #1960`
- after E and A2a → `/squad #1845`
- after E → J `/squad #1639 #1645 #1646 #1648 #1652 #1927 #1875 #1876 #1905 #955` (#955 part 1 only)
- after J → AC `/squad #1829 #1830 #1863 #1653`
- after AC → L `/squad #956 #1889 #1442` (#1442 whole, item 15 included)
- after L → `/squad #1291` (only FMT-BREAK-018/-021 left)

Premise notes for the runs (from the inventories): Before blocks of #1639 #1646 #1863 #1905 #1927 are stale since FMT-INDENT-034 (today = their option B); #1648, #1876, #955 partly shipped; #1829's option A is today's output (spec statement only); #1300 drop the fix clause (RH2002 has no fix); #1298 `const string E = ""` already reported; #1867 option A is cheap (`Utf8JsonReader` sees duplicate keys); #1291 struct-equality part done. Posted as comments (3A).

## Coordinator command changes (collected; applied in one pull request to `main` at `finish`)

- Section 4 step 5 and section 2 step 4: the answer shows only the start-now set; drop the after-merge list from the answer (it stays in `Plan`).
- Section 4 step 3 and section 3 step 2: the coordinator does no premise or reachability checks of its own and decides no closes; it plans order and file conflicts only. Premise checks, pinning tests, and closes belong to the squad runs.
- Section 3 (`triage`): ask only the placement question; do not pose the output questions issues carry — the squad run asks them. Inventories for triage report placement and file sets only.
- Section 6 (runs): a run passes `squad/several-issues.md` as written — one lane per issue as `squad/lead.md` section 3 picks it, one shared mechanism (component, decision, or helper; not just an area), at most 3 issues and 2–3 rules or fixes; when in doubt, singletons. The planning agent reads `squad/several-issues.md` and the latest `squad/notes/` before grouping.
- Delegation (section 1): planning agents report file sets and dependencies, not verdicts on issues.

## Status

Status 2026-11-29 (c): batch started — no merges since (b), no runs in progress; re-planning every unstarted 1.7.0 run under the stricter grouping rule (inventory `runs-1.7.0-v2.md`).
Status 2026-11-29 (b): triage applied — milestones/labels set on 12 issues, decision comments on #2021 #2026 #2028 #2030 #2031; command change collected: triage asks placements only.
Status 2026-11-29 (a): triage of 14 issues without a milestone (inventory `inventory/triage-2026-11-29.md`); asked 1 (placements: 1.7.0 new run A1b `#2029 #2028 #2030 #2031` after `#2016`, new formatter run F1 `#2022 #2023 #2024 #2025` before AC and L, own runs `#2021` and `#2016`; #2027 → 1.8.0; #2026 → vNext; #2015 and #1982 stay without a milestone; 1A apply, 1B change rows), output questions 2 (#2031: 2A as today, 2B look through), 3 (#2030: 3A not reported, 3B as today), 4 (#2028: 4A reported, 4B as today), 5 (#2021: 5A keep static, 5B as today), 6 (#2026: 6A new rule, 6B not reported); recommended 1A, 2A, 3A, 4A, 5A, 6A.
Status 2026-11-28 (d): coordinator command changes collected for `finish`.
Status 2026-11-28 (c): answers applied (1: squads check, 2A, 3A); #1602 comment and 16 premise comments posted; `/squad #1602` added to the start-now set.
Status 2026-11-28 (b): planning done; start-now set given; asked 1 (close #1645 as shipped, #1652/#1653 as already giving option A: 1A close all three, 1B close #1645, pin #1652/#1653 in runs J/AC with `Refs`) and 2 (RH3106 #1602: 2A not reported, own run; 2B as today, close), and 3 (post the premise notes as comments: 3A yes, 3B no).
Status 2026-11-28 (a): start 1.7.0 — merged origin/main (6bb4a8ada) into coordinator; planning delegated (formatter runs, analyzer/playground runs).
Status 2026-11-28 (k, 1.6.0): finished 1.6.0, notes given.

## Next

Wait for merges (at `finish`: open the pull request with the collected coordinator command changes); the maintainer runs `/coordinator batch` when new runs are needed.
