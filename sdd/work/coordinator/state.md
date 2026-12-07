# Coordinator state

Active milestone: **1.7.0** (milestone 15). Branch: `coordinator`.
Theme (roadmap): T11 part A (line-break joins, extension blocks, switch arms, one-owner refactors); T7 clarity/design/performance/organization rule scope; Playground.

Milestone numbers: 1.7.0 = 15, 1.8.0 = 16, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, vNext = 2. Released: v1.6.0 (tag on 6bb4a8ada). Milestone 1.6.0 (14) is still open on GitHub (0 open issues): the maintainer closes it.

## Decisions

- 2026-12-07 · triage (c): 1A — #2153 → 1.9.0 (spacing runs). Comment posted.
- 2026-12-07 · triage (a): 1A — 1.7.0: #2142 (own run); 1.8.0: #2148 → `#2149 #2146`, #2141, #2150; 1.10.0: `#2144 #2145` after `#2109 #2110`. Comments on all eight.
- 2026-12-06 · triage (e): 1A — 1.7.0: #2134 (own run, parallel); 1.8.0: #2136 (after #2122); 1.10.0: #2135. Comments on all three.
- 2026-12-06 · triage (c): 1A — 1.7.0: chain run `#2127 #2128` after #1442; `#956 #1889` split into `#1889 #2123` then `#956`; parallel docs run `#2129`; 1.8.0: #2122; 1.10.0: `#2120 #2124`, #2130. Comments on all affected issues.
- 2026-12-06 · triage (a): 1A — #2114 closed as completed (shipped by #2116, FMT-BREAK-057); 1.7.0: run `#2115 #2119` (keyword spacing, parallel to the chain); 1.8.0: run `#2117 #2118`; 1.10.0: run `#2120`. Comments on all six.
- 2026-12-05 · triage (d): 1A — 1.7.0: #2102 (run `#1829 #2102`; chain step `#955 #1639 #1829` split), #2099 (docs run `#1291 #2099`); 1.9.0: #2107, #2111 (after #1533 run); 1.10.0: runs `#2103 #2104 #2108`, `#2097 #2105 #2106`, `#2098`, `#2109 #2110`. Comments on all affected issues.
- 2026-12-05 · triage: 1A — 1.8.0 runs `#2077 #2092 #2093` (before #2076) and `#2090 #2091`. Comments on #2076 #2077 #2090 #2091 #2092 #2093.
- 2026-12-04 · 1.7.0 scope: 2C — no cut; the whole `line-breaks.md` chain stays in 1.7.0. Goal: one release per week; keep milestones lean at triage (strict placement), not by cutting. Merge chain issues into fewer runs where they share a mechanism (squad throughput is high; my multi-week estimate was wrong).
- 2026-12-04 · triage: 1A — 1.7.0: #2075 (critical), #2073; 1.8.0: #2072, #2077 (after #2075), #2076 (after #2075 #2077), #2082; 1.9.0: #2074 (with #1864 #1914); 1.10.0: #2083. Comments on #2074 #2076 #2077 #2083.
- 2026-12-02 · triage 2026-12-01: 1A placements applied — 1.7.0: #2037 #2038 #2048 #2049 #2050, #2058 (chain, after #1830 #1442), `#2060 #2061` (chain, after #956 #1442; #2061 → 1.8.0 if no shared mechanism); 1.8.0: #2039 (after #2037 #2038), `#1552 #2059`, #2063, #2066; 1.9.0: `#1556 #2040`, #2051, #2065; 1.10.0: `#1271 #2052`, #2062, #2064; vNext: #2046, #2047. Comments posted on #2039 #2040 #2047 #2052 #2058 #2059 #2060 #2061 #2062 #2063 #2064 #2066.
- 2026-11-29 · batch: runs must pass the lead's batch check without escalation 8 — one lane, one shared mechanism, at most 3 issues; singletons over loose bundles (A2b, A1, F0 each stopped on escalation 8 or grew too large).
- 2026-11-29 · triage: 1A placements applied; #2031 A (no look-through), #2030 A (not reported), #2028 A (reported), #2021 A (keep `static`), #2026 A (new rule, vNext); #2015 and #1982 stay without a milestone.
- 2026-11-29 · triage asks placements only; output questions and premise checks belong to the squad runs (see command changes).
- 2026-11-28 · #1645 #1652 #1653: no close by the coordinator; they go into their runs (#1645 #1652 → joins run, #1653 → accessor run), and the squad verifies, pins with a test, or closes.
- 2026-11-28 · #1602: narrowed to "never reported" for an anonymous method in an implicitly typed array whose other elements give no delegate type; own run.
- 2026-11-28 · premise notes posted as comments on #955 #1291 #1298 #1300 #1639 #1645 #1646 #1648 #1652 #1653 #1829 #1863 #1867 #1876 #1905 #1927.
- 2026-11-28 · answers show only the start-now set, no after-merge list; the coordinator keeps its analysis light and leaves premise checks to the squad runs.

## Plan

Open issues: none on milestone 15 (#2134 via #2152, #2142 via #2151 merged).

Runs in progress: none.

## Coordinator command changes (collected; applied in one pull request to `main` at `finish`)

- Section 4 step 5 and section 2 step 4: the answer shows only the start-now set; drop the after-merge list from the answer (it stays in `Plan`).
- Section 4 step 3 and section 3 step 2: the coordinator does no premise or reachability checks of its own and decides no closes; it plans order and file conflicts only. Premise checks, pinning tests, and closes belong to the squad runs.
- Section 3 (`triage`): ask only the placement question; do not pose the output questions issues carry — the squad run asks them. Inventories for triage report placement and file sets only.
- Section 6 (runs): a run passes `squad/several-issues.md` as written — one lane per issue as `squad/lead.md` section 3 picks it, one shared mechanism (component, decision, or helper; not just an area), at most 3 issues and 2–3 rules or fixes; when in doubt, singletons. The planning agent reads `squad/several-issues.md` and the latest `squad/notes/` before grouping.
- Delegation (section 1): planning agents report file sets and dependencies, not verdicts on issues.

## Status

Status 2026-12-07 (e): finish 1.7.0 started — milestone empty, no open PR; release check delegated on origin/main 3cb9f17b6 (inventory `release-check-1.7.0.md`), previous tag v1.6.0.
Status 2026-12-07 (d): triage applied (1A); #2153 → 1.9.0. 1.7.0 done.
Status 2026-12-07 (c): triage of 1 issue (#2153). Merged since (b): #2151 (#2142), #2152 (#2134); 1.7.0 has no open issue and no run in progress. Asked 1 (placement: #2153 `when` spacing (OQ, low priority) → 1.9.0 spacing run; 1A apply, 1B → 1.7.0); recommended 1A.
Status 2026-12-07 (b): triage applied (1A); 8 milestones set, 9 comments.
Status 2026-12-07 (a): triage of 8 issues (#2141 #2142 #2144 #2145 #2146 #2148 #2149 #2150). Merged since 12-06 (g): #2132 (#1442 #2127), #2137 (#2128), #2139 (#1889 #2123), #2143 (#956), #2147 (#2060 #2061), #2138 #2140 (self-hosting tooling). 1.7.0 open: #2134 only (no PR). Asked 1 (placements: 1.7.0 own run #2142 (FMT-PIPE-004 on FMT-BREAK-014, 1.7.0 join); 1.8.0 #2148 → `#2149 #2146` (one owner for the element-spans-lines judgment + one spec statement), #2141, #2150 (fixes follow the formatter's parameter-list joins); 1.10.0 `#2144 #2145` (new counterpart rules, after `#2109 #2110`); 1A apply, 1B change rows); recommended 1A.
Status 2026-12-06 (g): batch answered — PR #2132 treated as merged (maintainer); #2128 not covered by it, starts now; #2134 assumed running.
Status 2026-12-06 (f): triage applied (1A); 3 milestones set, 3 comments.
Status 2026-12-06 (e): triage of 3 issues (#2134–#2136). Merged since (d): #2131 (#2115 #2119), #2133 (#2129); open PR #2132 (#1442 #2127). 1.7.0 open: #1442 #2127 (PR) #2128 #1889 #2123 #956 #2060 #2061. Asked 1 (placements: 1.7.0 own run #2134 (case + literal spacing, gap in 1.7.0's keyword spacing #2131; horizontal-spacing.md, parallel); 1.8.0 #2136 (FMT-UNSUP, own change, after #2122); 1.10.0 #2135 (RH5308 P11); 1A apply, 1B change rows); recommended 1A.
Status 2026-12-06 (d): triage applied (1A); 7 milestones set, 10 comments; chain updated.
Status 2026-12-06 (c): triage of 7 issues (#2122–#2124, #2127–#2130; #2015 #1982 stay unplaced). Merged since (b): #2112 (#2022), #2121 (#1830), #2125 (#2058), #2126 (#1291 #2099); 1.7.0 open: #1442 #956 #1889 #2060 #2061 #2115 #2119. Asked 1 (placements: 1.7.0 chain run `#2127 #2128` (FMT-BREAK-022 counting of joined/written breaks; defects in 1.7.0's FMT-BREAK-056/-022) after #1442; chain step `#956 #1889` split into `#1889 #2123` (same indexer parameter-list join question) and `#956`; 1.7.0 parallel docs run `#2129` (RH5308.md); 1.8.0 #2122 (FMT-UNSUP declaration, own change); 1.10.0 `#2120 #2124` (RH5408 P11), #2130 (docs, Why claims); 1A apply, 1B change rows); recommended 1A.
Status 2026-12-06 (b): triage applied (1A); 5 milestones set, #2114 closed, 6 comments.
Status 2026-12-06 (a): triage of 6 issues (#2114 #2115 #2117–#2120; #2015 #1982 stay unplaced). Merged since 12-05 (e): #2100 (#1927), #2101 (dependabot), #2112, #2113 (#955 #1639), #2116 (#1829 #2102); draft PR #2121 (#1830) in progress. Asked 1 (placements: close #2114 as completed — shipped by #2116 (FMT-BREAK-057); 1.7.0 own run `#2115 #2119` (keyword spacing after joins, horizontal-spacing.md, parallel to the chain if no file conflict); 1.8.0 run `#2117 #2118` (remaining declaration-head joins, line-breaks.md); 1.10.0 own run `#2120` (RH5408 RH5401 RH5419 report joined heads, P11); 1A apply, 1B change rows); recommended 1A.
Status 2026-12-05 (e): triage applied (1A); 13 milestones set, 15 comments; chain updated.
Status 2026-12-05 (d): triage of 13 issues (#2097–#2099, #2102–#2111; #2015 #1982 stay unplaced). Merged since 12-05 (c): #2094 (C1 #1648 #1863 #1646), #2095 (#2037), #2096 (#2031); open PR #2100 (#1927), #2101 (dependabot). Asked 1 (placements: 1.7.0 #2102 with #1829 — chain step `#955 #1639 #1829` split into `#955 #1639` → `#1829 #2102`; #2099 with #1291 as docs run `#1291 #2099`; 1.9.0 #2107 (comments), #2111 (doc-comment placement, after #1533 run); 1.10.0 join runs `#2103 #2104 #2108`, `#2097 #2105 #2106`, `#2098`, new rules `#2109 #2110`; 1A apply, 1B change rows); recommended 1A.
Status 2026-12-05 (c): batch answered — no merges since (a); start now: chain head #1648 #1863 #1646, #2031, #2037.
Status 2026-12-05 (b): triage applied (1A); 4 milestones set, 6 comments.
Status 2026-12-05 (a): triage of 4 issues (#2090–#2093; #2015 #1982 stay unplaced). Merged since 12-04 (c): #2081 (#2050) #2084 (#2075) #2085 (#2073) #2086 (#2028) #2087 (#1446 #1959) #2088 (#2030) #2089 (#1950). Asked 1 (placements: 1.8.0 run `#2077 #2092 #2093` (RH3002 operator-span utilities, bug-fix lane) before #2076; 1.8.0 run `#2090 #2091` (Playground latency); 1A apply, 1B change rows); recommended 1A.
Status 2026-12-04 (c): batch answered — merged since 12-02: #2067 #2068 #2069 #2070 #2071 #2078 #2079 #2080; chain regrouped from 16 to 13 serial runs; #1442 split by item (comments on #1442 #1830); start-now set as given in (b).
Status 2026-12-04 (b): answers applied (1A, 2C); milestones set on 8 issues; regrouping the `line-breaks.md` chain into fewer runs delegated (inventory `chain-regroup-2026-12-04.md`).
Status 2026-12-04 (a): triage of 8 issues (#2072–#2077, #2082, #2083); maintainer goal stated: finish 1.7.0 now, one release per week. Merged since (b): #2067 (#1636 #1785) #2068 (#2029) #2069 (#1278) #2070 (#1845) #2071 (#976) #2078 (#2038) #2079 (#2048) #2080 (#2049); open PR #2081 (#2050). Asked 1 (placements: 1.7.0 #2075 critical, #2073 small; 1.8.0 #2072, #2077, #2076 after #2075/#2077, #2082; 1.9.0 #2074 with the SHARED-COMMENT-012 run #1864 #1914; 1.10.0 #2083; 1A apply, 1B change rows) and 2 (1.7.0 scope: 2A move the whole `line-breaks.md` chain #2022 #955 #1927 #1648 #1863 #1646 #1639 #1905 #1875 #1876 #1829 #1830 #1291 #1442 #2058 #1889 #956 #2060 #2061 to 1.8.0 as its first block, 1.7.0 = parallel runs only; 2B keep #2022 and #955 in 1.7.0, move the rest; 2C keep everything); recommended 1A, 2A.
Status 2026-12-02 (b): batch answered — all 15 runs of 2026-11-29 merged; 9 runs start now; #2022 joins the `line-breaks.md` chain behind #1785 #1636; #2037 waits for #1845, #1785 #1636, #1446 #1959 (shared test files).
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

Read `inventory/release-check-1.7.0.md` (if missing, rerun the check from origin/main), ask the findings question (A enters / B roadmap / C drop), then write notes and close out per command section 5. Also ask whether to open the pull request with the collected coordinator command changes.
