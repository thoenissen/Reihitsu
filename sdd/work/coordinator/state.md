# Coordinator state

Active milestone: 1.11.0 (milestone 19). Branch: `coordinator`. Roadmap theme: documentation-comment rules and regions.

Milestone numbers: Backlog = 20, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. 1.10.0 = 18 (released as `v1.10.0`; still open on GitHub with 0 issues — the maintainer closes it).

Previous release: TRIVIA-FREE: 1832 / 2008 passed (91.2 %) (src 981/1050, Scruffy 851/958) at v1.10.0.

## Decisions

- 2026-12-27 #2520, #2521, #2522: placed in 1.11.0 (triage 1A). #2520 and #2522 are runs of their own with no predecessors; #2521 runs after #2522.

- 2026-12-27 #2514, #2515, #2516: placed in 1.11.0 (triage 1A). #2514 and #2515 are runs of their own with no predecessors; #2516 runs after #2515.

## Plan

Open issues (7): #1449, #1092, #1712, #2516, #2520, #2521, #2522. Merged since start: #1450 (PR #2512), #1355 (PR #2513), #1585 (PR #2510), #1341 (PR #2509), #1444 (PR #2508), #1091 (PR #2511), #1083 (PR #2517), #2514 (PR #2518), #2515 (PR #2519).

Runs in progress: none.

Start-now set (given 2026-12-27 (h)): `/squad #1449`, `/squad #1712`, `/squad #2516`, `/squad #2522`.

After-merge list:
- after #1449 merges → `/squad #1092` (`element-documentation.md`, `DocumentationAnalysisUtilities.MatchesAccessibilityGroup`, `SplitElementDocumentationAnalyzerBase`)
- after #1449 and #1712 merge → `/squad #2520`. The RH8107/RH8202 withhold check of SHARED-DOC-028, which #2520 extends to RH8204, lives in `shared/element-documentation.md` (#1449's spec) and `DocumentationCommentCodeFixUtilities.cs` (#1712's fix goes through its `FormatDocumentationElementInDocumentAsync`).
- after #2522 merges → `/squad #2521` (region formatting phase, `formatter/region-formatting.md`)

## Status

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

The maintainer starts `/squad #1449`, `/squad #1712`, `/squad #2516`, `/squad #2522`; after merges, `/coordinator batch`.
