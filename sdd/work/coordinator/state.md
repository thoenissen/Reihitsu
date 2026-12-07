# Coordinator state

Active milestone: **1.8.0** (milestone 16). Branch: `coordinator`.
Theme (roadmap): T1 code-fix layout (partial write-back, shared lines); T11 part B attribute-list layout; T14 code-fix coverage and shared helpers; plus the 1.7.0 follow-ups placed by triage.

Milestone numbers: 1.8.0 = 16, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, vNext = 2. Released: v1.7.0. Milestone 1.7.0 (15) is still open on GitHub (0 open issues): the maintainer closes it.

## Decisions

- 2026-12-07 · coordinator command changes: 1A — pull request #2154 opened with the five collected changes.
## Plan

Open issues: 55 on milestone 16, planned as 38 runs (inventory `runs-1.8.0.md`, 2026-12-07).

Runs in progress: none.

Start-now set (given 2026-12-07):
/squad #1774 · /squad #2077 #2092 #2093 · /squad #1435 · /squad #2072 · /squad #1436 · /squad #1437 · /squad #1777 · /squad #1582 · /squad #1789 · /squad #1032 · /squad #1606 · /squad #1758 · /squad #2141 · /squad #1447 · /squad #1475 #1740 · /squad #2082 · /squad #2090 #2091 · /squad #1081 · /squad #1772 · /squad #1554 · /squad #1555 · /squad #2148
Priority if fewer squads run at once: #1774, #2148, #1447, #1789, #1555, #1435, #2072.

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

Status 2026-12-07 (i): start 1.8.0 answered — 38 runs, 22 start now.
Status 2026-12-07 (h): start 1.8.0 — merged origin/main (PR #2154 in) into coordinator; 55 open issues; planning delegated (inventory `runs-1.8.0.md`). Not yet triaged: #2156–#2159.
Status 2026-12-07 (g): PR #2154 opened (coordinator command changes, branch `claude/focused-dirac-k6ut9n`).
Status 2026-12-07 (f): finished 1.7.0, notes given (release check on 3cb9f17b6: no findings; notes in the branch history, commit "1.7.0 release check and notes"). Asked: open the pull request to `main` with the collected coordinator command changes (A open now, B later).

## Next

`/coordinator triage` for #2156–#2159; on merges `/coordinator batch`.
