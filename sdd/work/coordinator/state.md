# Coordinator state

Active milestone: **1.9.0** (milestone 17). Branch: `coordinator`.
Theme (roadmap): formatter completeness for trivia-free code — blank lines, spacing, joins, width wrapping with a line-length setting; plus small tooling/docs issues.

Milestone numbers: Backlog = 20, 1.9.0 = 17, 1.10.0 = 18, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. Released: v1.8.0 (previous finish: TRIVIA-FREE: 10 / 1868 passed (0.5 %), src 5/983, Scruffy 5/885).

Way of working for 1.9.0 (pilot, decision 2026-12-08, carried over): decide per area first — every output of the milestone is decided by the maintainer in one question round before its run starts (round 1 answered 2026-12-11, decisions on the issues); runs implement decided cases only; inside the area a run files only defects in shipped behavior, everything else goes to the deferred register under the follow-up filter. If it works, the same front end for 1.10.0–1.12.0.

## Decisions

- 2026-12-13 · one version at a time: 1.9.0 runs started only after the v1.8.0 tag (now tagged).
- 2026-12-11 · 1.9.0 question round 1: 1A with no blank line between two fields (an authored one between undocumented fields removed); 2A `reihitsu.json` `formatting.maximumLineLength` 150 + CLI `--max-line-length`; 3A outermost first; 4A keep authored wraps that fit; 5A enum one per line (shipped in 1.8.0); 6A spacing rows a–g; 7A join rows a–i; 8B keep braces, indented under the label (already so on main).

## Plan

Open issues: 35 on milestone 17 (2026-12-20, v1.8.0 tagged). Inventory restored from history: inventory/survey-1.9.0.md, runs-1.9.0.md, line-breaks-split.md.

Runs in progress (claim PRs, started before the tag, may merge now): #2307 (`#1440 #2179 #2153`), #2308 (#2227), #2309 (`#2177 #2065`), #2310 (#2231).

Start-now set and after-merge list: being re-derived (planning agent, inventory/start-1.9.0.md).

## Status

Status 2026-12-20 (a): start 1.9.0 — origin/main merged; header and pilot way of working written; planning agent checks per issue whether its output is decided, drafts round 2 for the undecided ones, and re-derives the run graph against origin/main.
Status 2026-12-19 (f): bump PR #2339 open; #2340 on 1.9.0 (runs once a stable SDK ships Roslyn 5.13).
Status 2026-12-19 (d): finished 1.8.0, notes given, TRIVIA-FREE: 10 / 1868 passed (0.5 %) (src 5/983, Scruffy 5/885; v1.7.0: 10 / 1858).

## Next

When inventory/start-1.9.0.md is in: record question round 2 in Status, answer with the start-now set (decided runs only) and round 2; apply answers as comments on the issues.
