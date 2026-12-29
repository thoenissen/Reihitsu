# Coordinator state

Active milestone: 1.11.0 (milestone 19). Branch: `coordinator`. Roadmap theme: documentation-comment rules and regions.

Milestone numbers: Backlog = 20, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. 1.10.0 = 18 (released as `v1.10.0`; still open on GitHub with 0 issues — the maintainer closes it).

Previous release: TRIVIA-FREE: 1832 / 2008 passed (91.2 %) (src 981/1050, Scruffy 851/958) at v1.10.0.

## Decisions

- 2026-12-28 #2531: placed in 1.11.0 (triage 1A), a run of its own with no predecessors.

- 2026-12-28 #2529: placed in 1.11.0 (triage 1A), a run of its own after #1092.

- 2026-12-27 #2520, #2521, #2522: placed in 1.11.0 (triage 1A). #2520 and #2522 are runs of their own with no predecessors; #2521 runs after #2522.

- 2026-12-27 #2514, #2515, #2516: placed in 1.11.0 (triage 1A). #2514 and #2515 are runs of their own with no predecessors; #2516 runs after #2515.

## Plan

Open issues: none. Merged since start: #2531 (PR #2532), #1450 (PR #2512), #1355 (PR #2513), #1585 (PR #2510), #1341 (PR #2509), #1444 (PR #2508), #1091 (PR #2511), #1083 (PR #2517), #2514 (PR #2518), #2515 (PR #2519), #2522 (PR #2525), #2516 (PR #2526), #1712 (PR #2523, new rule RH8310), #1449 (PR #2524), #2520 (PR #2527), #2529 (PR #2530), #2521 (PR #2528). Closed by the maintainer without a PR: #1092.

Runs in progress: none.

Start-now set: none.

After-merge list: none.

## Status

Status 2026-12-29 (q): finish — milestone 19 has no open issue and no run in progress; release check delegated on `origin/main` f6e47bf3, writing `inventory/release-check-1.11.0.md`.

Status 2026-12-28 (p): batch — no merges since (o); no open PR; #2531 still open and unclaimed; start-now set unchanged: #2531.

Status 2026-12-28 (o): triage (n) answered 1A; milestone set and comment posted on #2531; start-now set given: #2531.

Status 2026-12-28 (n): triage asked (question 1, placements): #2531 → 1.11.0, own run, no predecessors. Options 1A apply as proposed, 1B change rows; recommended 1A. Noted while reading: merged since (m) — #2530 (#2529), #2528 (#2521); #1092 closed by the maintainer 2026-12-28 without a PR of its own; milestone 19 has no other open issue; `batch` applies them.

Status 2026-12-28 (m): batch — no merges since (l); #2521 in progress (PR #2528); #1092 has no claim PR yet; start-now set unchanged: #1092.

Status 2026-12-28 (l): triage (k) answered 1A; milestone set and comment posted on #2529.

Status 2026-12-28 (k): triage asked (question 1, placements): #2529 → 1.11.0, own run after #1092 (both edit `shared/element-documentation.md`: SHARED-DOC-017 vs SHARED-DOC-002). Options 1A apply as proposed, 1B change rows; recommended 1A. Noted while reading: merged since (j) — #2527 (#2520); #2521 in progress (PR #2528); `batch` applies them.

Status 2026-12-28 (j): batch — merges since (h): #2525 (#2522), #2526 (#2516), #2523 (#1712), #2524 (#1449); start-now set given: #2520, #2521; #1092 held behind #2520 (`element-documentation.md`).

Status 2026-12-27 (i): the maintainer clarified that releases are not mixed: no 1.12.0 run starts while 1.11.0 is active; the 1.12.0 note on #1712 was removed from Plan.

Status 2026-12-27 (h): batch — merges since (e): #2511 (#1091), #2517 (#1083), #2518 (#2514), #2519 (#2515); start-now set given: #1449, #1712, #2516, #2522; #2520 held behind #1449 and #1712.

Status 2026-12-27 (g): triage (f) answered 1A; milestones set and comments posted on #2520, #2521, #2522.

Status 2026-12-27 (f): triage asked (question 1, placements): #2520 → 1.11.0, own run, no predecessors; #2522 → 1.11.0, own run, no predecessors; #2521 (OQ) → 1.11.0, own run after #2522 (both edit the region formatting phase and `formatter/region-formatting.md`). Options 1A apply as proposed, 1B change rows; recommended 1A. Noted while reading: merged since (e) — #2511 (#1091), #2517 (#1083), #2518 (#2514), #2519 (#2515); `batch` applies them.

Status 2026-12-27 (e): batch — no merges since (d); #1091 in progress (PR #2511); #1712 held behind #1091 (spec index); start-now set given: #1083, #2514, #2515.

Status 2026-12-27 (d): triage answered 1A; milestones set and comments posted on #2514, #2515, #2516.

Status 2026-12-27 (c): triage asked (question 1, placements): #2514 → 1.11.0, own run, no predecessors; #2515 (OQ) → 1.11.0, own run, no predecessors; #2516 (OQ) → 1.11.0, own run after #2515 (both name the RH8402 code fix and `RH8402.md`). Options 1A apply as proposed, 1B change rows; recommended 1A. Noted while reading: merged since (b) — #2512 (#1450), #2513 (#1355), #2510 (#1585), #2509 (#1341), #2508 (#1444); #1091 in progress (PR #2511) — `batch` applies them.

Status 2026-12-27 (b): planning done; start-now set of six runs given; after-merge list in Plan.

Status 2026-12-27 (a): started 1.11.0; merged `origin/main` (09564af0) into `coordinator`; planning agent re-deriving the run graph.

## Next

Continue `finish`: read `inventory/release-check-1.11.0.md` (re-run the check if it is missing), then ask about its findings (A/B/C) or write the notes.
