# Coordinator state

Active milestone: 1.11.0 (milestone 19). Branch: `coordinator`. Roadmap theme: documentation-comment rules and regions.

Milestone numbers: Backlog = 20, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. 1.10.0 = 18 (released as `v1.10.0`; still open on GitHub with 0 issues — the maintainer closes it).

Previous release: TRIVIA-FREE: 1832 / 2008 passed (91.2 %) (src 981/1050, Scruffy 851/958) at v1.10.0.

## Decisions

- 2026-12-27 #2520, #2521, #2522: placed in 1.11.0 (triage 1A). #2520 and #2522 are runs of their own with no predecessors; #2521 runs after #2522.

- 2026-12-27 #2514, #2515, #2516: placed in 1.11.0 (triage 1A). #2514 and #2515 are runs of their own with no predecessors; #2516 runs after #2515.

## Plan

Open issues (8): #1091, #1449, #1092, #1083, #1712, #2514, #2515, #2516. Merged since start: #1450 (PR #2512), #1355 (PR #2513), #1585 (PR #2510), #1341 (PR #2509), #1444 (PR #2508).

Runs in progress: `/squad #1091` (PR #2511). Its diff touches `sdd/specs/README.md` (spec index, a registry file), `PartialMemberUtilities.cs`, the RH8205 analyzer, RH8001–RH8309 specs and pages, and `shared/element-documentation.md`.

Start-now set (given 2026-12-27 (e)): `/squad #1083`, `/squad #2514`, `/squad #2515`.

Added by triage (f) (not yet given as start-now): `/squad #2520` (no predecessors); `/squad #2522` (no predecessors); after #2522 merges → `/squad #2521`.

After-merge list:
- after #1091 merges → `/squad #1449` (`element-documentation.md`, `DocumentationAnalysisUtilities`, RH8030–RH8033, RH8101, RH8105, RH8108, RH8306)
- after #1091 merges → `/squad #1712` (#1091 holds `sdd/specs/README.md`; #1712, if it becomes a new rule, needs every registry file; once it starts, it must not run at the same time as the 1.12.0 new-rule head `#2145 #2144`)
- after #1449 merges → `/squad #1092` (`element-documentation.md`, `DocumentationAnalysisUtilities.MatchesAccessibilityGroup`, `SplitElementDocumentationAnalyzerBase`)
- after #2515 merges → `/squad #2516` (the RH8402 code fix, `RH8402.md`)

## Status

Status 2026-12-27 (g): triage (f) answered 1A; milestones set and comments posted on #2520, #2521, #2522.

Status 2026-12-27 (f): triage asked (question 1, placements): #2520 → 1.11.0, own run, no predecessors; #2522 → 1.11.0, own run, no predecessors; #2521 (OQ) → 1.11.0, own run after #2522 (both edit the region formatting phase and `formatter/region-formatting.md`). Options 1A apply as proposed, 1B change rows; recommended 1A. Noted while reading: merged since (e) — #2511 (#1091), #2517 (#1083), #2518 (#2514), #2519 (#2515); `batch` applies them.

Status 2026-12-27 (e): batch — no merges since (d); #1091 in progress (PR #2511); #1712 held behind #1091 (spec index); start-now set given: #1083, #2514, #2515.

Status 2026-12-27 (d): triage answered 1A; milestones set and comments posted on #2514, #2515, #2516.

Status 2026-12-27 (c): triage asked (question 1, placements): #2514 → 1.11.0, own run, no predecessors; #2515 (OQ) → 1.11.0, own run, no predecessors; #2516 (OQ) → 1.11.0, own run after #2515 (both name the RH8402 code fix and `RH8402.md`). Options 1A apply as proposed, 1B change rows; recommended 1A. Noted while reading: merged since (b) — #2512 (#1450), #2513 (#1355), #2510 (#1585), #2509 (#1341), #2508 (#1444); #1091 in progress (PR #2511) — `batch` applies them.

Status 2026-12-27 (b): planning done; start-now set of six runs given; after-merge list in Plan.

Status 2026-12-27 (a): started 1.11.0; merged `origin/main` (09564af0) into `coordinator`; planning agent re-deriving the run graph.

## Next

`/coordinator batch`: apply the merges since (e) (#2511, #2517, #2518, #2519) and the triage additions of (f).
