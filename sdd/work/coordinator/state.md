# Coordinator state

Active milestone: **1.8.0** (milestone 16). Branch: `coordinator`.
Theme (roadmap): T1 code-fix layout (partial write-back, shared lines); T11 part B attribute-list layout; T14 code-fix coverage and shared helpers; plus the 1.7.0 follow-ups placed by triage.

Milestone numbers: Backlog = 20 (parked rare cases, unplanned), 1.8.0 = 16, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. Released: v1.7.0. Milestone 1.7.0 (15) is still open on GitHub (0 open issues): the maintainer closes it.

## Decisions

- 2026-12-08 · way of working: 1A — pilot on 1.9.0: decide per area first. (1) #2175 runs first (after #2156, #2159); (2) the coordinator surveys the milestone (measurement + specs + open issues) into one complete case list and asks the maintainer one question round; answers go onto the issues as comments; (3) implementation runs in small runs against the decided cases; inside the area they file only defects in shipped behavior, everything else goes to `Backlog`. If it works, the same front end for 1.10.0–1.12.0. Comment on #2175.
- 2026-12-08 · recut: 1B — 1.9.0 formatter completeness for trivia-free code, 1.10.0 comments/blank lines/doc-comment formatting, 1.11.0 doc-comment rules and regions, 1.12.0 (21, created by the maintainer) P11 counterparts and the rules' own gaps, Backlog 22 rare cases; 91 moves (`inventory/recut-moves-2026-12-08.txt`), Backlog comments posted. 2A with a setting — #2176 (line-length setting in reihitsu.json, width wrapping). 3A — #2175 (trivia-free script, policy, release-check report); gap issues #2177 (blank lines) #2178 (enum) #2179 (spacing) #2180 (bug: using + assembly attribute, stacked using), all on 1.9.0.
- 2026-12-08 · issue inflow: 1 — milestone `Backlog` (20) created by the maintainer for rare cases (comment/directive/disabled text in an unusual gap, pathological sizes, extensions no real code hits); defects in shipped behavior never go there. 2A — formatter goal: format trivia-free input completely; metric format(minified) == format(original without comments) on a corpus, starting with this repository and thoenissen/Scruffy; first measure the current status. 3A — recut the open issues into thematic milestones, proposed by an inventory and confirmed by the maintainer.
- 2026-12-07 · #2156–#2159 (squad tooling) → 1.8.0 and run before every other 1.8.0 run: `#2156` → `#2157 #2158` → `#2159`. Start-now set sorted by priority (unblockers first, then user-visible leaves, then internal). Comments on all four.
- 2026-12-07 · coordinator command changes: 1A — pull request #2154 opened with the five collected changes.
## Plan

Open issues: 59 on milestone 16 (55 + #2156–#2159), planned as 41 runs (inventory `runs-1.8.0.md`, 2026-12-07).

Runs in progress: none.

Start-now set (given 2026-12-07): `/squad #2156` only. The squad tooling chain runs first: #2156 → #2157 #2158 → #2159.

After #2159 merges, start in this priority order (all conflict-free):
- P1 unblockers: #1774 · #1447 · #1789 · #2148 · #1555 · #1777 · #1081 · #1435 · #2072 · #1436 · #2077 #2092 #2093
- P2 user-visible leaves: #2141 · #1437 · #1554
- P3 internal leaves: #1758 · #1582 · #1606 · #1032 · #1475 #1740 · #2082 · #2090 #2091 · #1772

After-merge list:
- #2077 #2092 #2093 → #2076
- #1435, #2072 → #2027
- #1436 → #1689
- #2148 → #2150; #2148 → #2149 #2146
- #2039 only when no other analyzer run is open (after the start-now analyzer runs merge)
- #1774, #1447, #1789 → #1775 #1961 #1957 → #2066
- #1774, `#1775 #1961 #1957`, #2066 → #1140
- `#1775 #1961 #1957`, #1774, #1777 → #1773 #1443
- #1774, #1081 → #1521 → #1474; #1774, #1521 → #1835
- #1774, #1447, `#1775 #1961 #1957` → #1684
- `line-breaks.md` chain, one at a time: #2122 → #2136 → #1552 #2059 (also after #1555) → #1549 → #1557 #1131 → #2063 → #2117 #2118
- #1583 last

Watch: possibly done, the run verifies: #1436 (static part), #1081 item 2, #1131 Q1, #2082 (Analyzer.Test part), #2090 (coalescing), #1555, #1606 item 2. If #1774 stalls at its design escalation, `#1775 #1961 #1957` may go ahead of it.

## Status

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

1.8.0 runs: `/squad #2156` → `#2157 #2158` → `#2159`, then the prioritized 22 (see Plan), plus `/squad #2175` once #2156 and #2159 have merged. When #2175 merges: survey 1.9.0 (delegate: case list from `scripts/trivia-free.sh`, specs, open 1.9.0 issues) and ask one question round; post the answers on the issues; then plan the 1.9.0 implementation runs. `/coordinator batch` on merges.
