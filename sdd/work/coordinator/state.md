# Coordinator state

Active milestone: **1.8.0** (milestone 16). Branch: `coordinator`.
Theme (roadmap): T1 code-fix layout (partial write-back, shared lines); T11 part B attribute-list layout; T14 code-fix coverage and shared helpers; plus the 1.7.0 follow-ups placed by triage.

Milestone numbers: Backlog = 20 (parked rare cases, unplanned), 1.8.0 = 16, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. Released: v1.7.0. Milestone 1.7.0 (15) is still open on GitHub (0 open issues): the maintainer closes it.

## Decisions

- 2026-12-11 · triage: 1A — 1.8.0: #2181 #2191 #2192 #2194 #2195 #2204 #2205 #2208 #2217 #2218 #2219 #2221; Backlog: #2187 #2193 #2202 #2203 #2206 #2207 #2209 #2210 #2216 #2220; label `tests` on #2206 #2221. Comments on all 22.
- 2026-12-08 · way of working: 1A — pilot on 1.9.0: decide per area first. (1) #2175 runs first (after #2156, #2159); (2) the coordinator surveys the milestone (measurement + specs + open issues) into one complete case list and asks the maintainer one question round; answers go onto the issues as comments; (3) implementation runs in small runs against the decided cases; inside the area they file only defects in shipped behavior, everything else goes to `Backlog`. If it works, the same front end for 1.10.0–1.12.0. Comment on #2175.
- 2026-12-08 · recut: 1B — 1.9.0 formatter completeness for trivia-free code, 1.10.0 comments/blank lines/doc-comment formatting, 1.11.0 doc-comment rules and regions, 1.12.0 (21, created by the maintainer) P11 counterparts and the rules' own gaps, Backlog 22 rare cases; 91 moves (`inventory/recut-moves-2026-12-08.txt`), Backlog comments posted. 2A with a setting — #2176 (line-length setting in reihitsu.json, width wrapping). 3A — #2175 (trivia-free script, policy, release-check report); gap issues #2177 (blank lines) #2178 (enum) #2179 (spacing) #2180 (bug: using + assembly attribute, stacked using), all on 1.9.0.
- 2026-12-08 · issue inflow: 1 — milestone `Backlog` (20) created by the maintainer for rare cases (comment/directive/disabled text in an unusual gap, pathological sizes, extensions no real code hits); defects in shipped behavior never go there. 2A — formatter goal: format trivia-free input completely; metric format(minified) == format(original without comments) on a corpus, starting with this repository and thoenissen/Scruffy; first measure the current status. 3A — recut the open issues into thematic milestones, proposed by an inventory and confirmed by the maintainer.
- 2026-12-07 · #2156–#2159 (squad tooling) → 1.8.0 and run before every other 1.8.0 run: `#2156` → `#2157 #2158` → `#2159`. Start-now set sorted by priority (unblockers first, then user-visible leaves, then internal). Comments on all four.
- 2026-12-07 · coordinator command changes: 1A — pull request #2154 opened with the five collected changes.
## Plan

Open issues: 50 on milestone 16 (2026-12-09), plus 12 from triage 2026-12-11. Merged since 12-07: squad tooling #2156 (#2161), #2157 #2158 (#2162), #2159 (#2163); #1447 (#2165), #1789 (#2166), #2148 (#2167), #1555 (#2168), #1774 (#2169).

Runs in progress: none (no open PR).

Start-now set (given 2026-12-09, by priority): #1775 #1961 #1957 · #1554 (line-breaks chain head) · #2175 (1.9.0 pilot, first) · #1081 · #1435 · #2072 · #1436 · #2077 #2092 #2093 · #2150 · #2141 · #1437 · #1582 · #1606 · #1032 · #1475 #1740 · #2082 · #2090 #2091 · #1772

After-merge list:
- #2077 #2092 #2093 → #2076
- #1435, #2072 → #2027
- #1436 → #1689
- #1775 #1961 #1957 → #1777 and #1758 (both name `code-fixes.md`), → #2066
- #1774 ✓, `#1775 #1961 #1957`, #2066 → #1140
- `#1775 #1961 #1957`, #1777 → #1773 #1443
- #1081 → #1521 → #1474; #1521 → #1835
- `#1775 #1961 #1957` → #1684
- #2039 only when no other analyzer run is open
- `line-breaks.md` chain, one at a time: #1554 → #2149 #2146 → #2122 → #2136 → #1552 #2059 → #1549 → #1557 #1131 → #2063 → #2117 #2118
- New from triage 2026-12-11, free once no running run shares their files: #2181 · #2191 · #2192 · #2194 (respects the #2039 barrier) · #2204 #2205 · #2217 · #2218 · #2219 · #2221
- #2181 → #1140 (with its other predecessors)
- #2192 → #1773 #1443 (with its other predecessors)
- #1436 → #1689 → #2208
- #2192, `#1773 #1443`, #1684, #1521, #1835 → #2195 → #1583
- #1583 last
- 1.9.0 pilot: #2175 → survey + one question round → 1.9.0 runs

Watch: possibly done, the run verifies: #1436 (static part), #1081 item 2, #1131 Q1, #2082 (Analyzer.Test part), #2090 (coalescing), #1555, #1606 item 2. If #1774 stalls at its design escalation, `#1775 #1961 #1957` may go ahead of it.

## Status

Status 2026-12-11 (b): triage applied (1A) — 12 issues to 1.8.0, 10 to Backlog, `tests` labels, 22 comments.
Status 2026-12-11 (a): triage asked (question 1, placements of 22 issues; inventory/triage-2026-12-11.md). Proposed 1.8.0: #2181 #2191 #2192 #2194 #2195 #2204+#2205 #2208 #2217 #2218 #2219 #2221; Backlog: #2187 #2193 #2202 #2203 #2206 #2207 #2209 #2210 #2216 #2220; labels: `tests` on #2206 #2221. Options 1A apply as proposed / 1B change rows. Recommendation 1A. Open note for batch: #2077's remaining causes split into #2209 #2210 — propose close as split at next batch.
Status 2026-12-09 (a): batch answered — squad tooling chain and #1447 #1789 #2148 #1555 #1774 merged; 21 runs start now; #2149 #2146 joins the line-breaks chain behind #1554; #1777 #1758 wait for #1775 #1961 #1957 (`code-fixes.md`). Untriaged: #2181.
Status 2026-12-08 (e): pilot "decide per area first" for 1.9.0 recorded.
Status 2026-12-08 (d): recut applied (1B); #2175–#2180 filed on 1.9.0; harness saved under `inventory/trivia-free-harness/`. Milestones: 1.8.0 52, 1.9.0 25, 1.10.0 32, 1.11.0 30, 1.12.0 34, Backlog 22, vNext 2.
Status 2026-12-08 (c): trivia-free measurement done (origin/main 69c6a114c; Reihitsu src 966 + Scruffy 885 files; strict pass 0.5 %; no defects in correctness; top gaps: blank lines between members/after usings/namespace, no width-based wrapping at all, enum one-per-line, 6 spacing cases, 2 layout defects); scripts in session scratchpad `trivia-free/`. Recut proposal ready (75 moves, new 1.12.0, Backlog 22). Asked 1 (recut: 1A as proposed with completeness = 1.10.0, 1B completeness = 1.9.0 right after 1.8.0, 1C change rows), 2 (width-based wrapping: 2A line-length limit + wrapping rules as part of completeness, 2B no width wrapping — trivia-free goal limited to blank lines/enums/spacing), 3 (file issue: policy text + metric script as tooling run: 3A file on the completeness milestone, 3B later); recommended 1B, 2A, 3A.
Status 2026-12-08 (b): answers 1 (Backlog), 2A, 3A recorded; delegated: trivia-free measurement (inventory `trivia-free-status.md`) and milestone recut proposal (inventory `milestone-recut.md`).
Status 2026-12-08 (a): maintainer on issue inflow — park rare cases in a milestone; formatter goal: format trivia-free input completely ("almost everything"); thematic milestones. Asked 1 (parking milestone `Parked`: 1A create + rule what goes there, 1B no), 2 (formatter goal + corpus metric format(minified) == format(original without comments): 2A adopt as policy + metric script, 2B goal only), 3 (milestone recut: 3A inventory proposes new thematic milestones and moves, 3B keep 1.9–1.11 themes, only park); recommended 1A, 2A, 3A.
Status 2026-12-07 (j): #2156–#2159 placed on 1.8.0 ahead of all runs (maintainer); start-now set reordered by priority.
Status 2026-12-07 (i): start 1.8.0 answered — 38 runs, 22 start now.
Status 2026-12-07 (h): start 1.8.0 — merged origin/main (PR #2154 in) into coordinator; 55 open issues; planning delegated (inventory `runs-1.8.0.md`). Not yet triaged: #2156–#2159.
Status 2026-12-07 (g): PR #2154 opened (coordinator command changes, branch `claude/focused-dirac-k6ut9n`).
Status 2026-12-07 (f): finished 1.7.0, notes given (release check on 3cb9f17b6: no findings; notes in the branch history, commit "1.7.0 release check and notes"). Asked: open the pull request to `main` with the collected coordinator command changes (A open now, B later).

## Next

On merges `/coordinator batch` (propose closing #2077 as split into #2209 #2210; fold the 12 new 1.8.0 issues into the start-now set). When #2175 merges: survey 1.9.0 and ask one question round.
