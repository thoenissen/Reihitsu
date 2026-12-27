# Coordinator state

Active milestone: 1.11.0 (milestone 19). Branch: `coordinator`. Roadmap theme: documentation-comment rules and regions.

Milestone numbers: Backlog = 20, 1.11.0 = 19, 1.12.0 = 21, vNext = 2. 1.10.0 = 18 (released as `v1.10.0`; still open on GitHub with 0 issues — the maintainer closes it).

Previous release: TRIVIA-FREE: 1832 / 2008 passed (91.2 %) (src 981/1050, Scruffy 851/958) at v1.10.0.

## Decisions

- 2026-12-27 #2514, #2515, #2516: placed in 1.11.0 (triage 1A). #2514 and #2515 are runs of their own with no predecessors; #2516 runs after #2515.

## Plan

Open issues (10 at start, plus #2514, #2515, #2516 from triage): #1091, #1449, #1092, #1341, #1444, #1083, #1355, #1585, #1450, #1712, #2514, #2515, #2516. Runs in progress: none.

Graph re-derived against `origin/main` 09564af0 in `inventory/plan-1.11.0.md` (all singletons).

Start-now set (given 2026-12-27): `/squad #1091`, `/squad #1341`, `/squad #1444`, `/squad #1355`, `/squad #1585`, `/squad #1450`.

Added by triage (not yet given as start-now): `/squad #2514` (no predecessors); `/squad #2515` (no predecessors); after #2515 merges → `/squad #2516`.

After-merge list:
- after #1091 merges → `/squad #1449` (`element-documentation.md` SHARED-DOC-010…015, `DocumentationAnalysisUtilities`, RH8030–RH8033, RH8101, RH8105, RH8108, RH8306)
- after #1449 merges → `/squad #1092` (`element-documentation.md`, `DocumentationAnalysisUtilities.MatchesAccessibilityGroup`, `SplitElementDocumentationAnalyzerBase`)
- after #1444 merges → `/squad #1083` (RH5601 analyzer+fix+spec+page, `FormattingTextAnalysisUtilities`)
- after #1355 merges → `/squad #1712` (formatter documentation phase via `FormatDocumentationElementInDocumentAsync`). As a new rule, #1712 holds every registry file: it does not run at the same time as the 1.12.0 new-rule head `#2145 #2144`.

Notes: #1341 is largely done on main (PR #2486, PR #2457); the RH8401 instance and its change doc remain, so it left the documentation chain. #1083's set drifted: FMT-CLEAN-003 is retired, so it is now `tab-replacement.md` FMT-TAB-002 and `TabReplacementPhase`. Watch: if #1091 ends up editing `PartialMemberUtilities.cs`, which #1585 edits, the run that claims it second waits for the other to merge.

## Status

Status 2026-12-27 (d): triage answered 1A; milestones set and comments posted on #2514, #2515, #2516.

Status 2026-12-27 (c): triage asked (question 1, placements): #2514 → 1.11.0, own run, no predecessors; #2515 (OQ) → 1.11.0, own run, no predecessors; #2516 (OQ) → 1.11.0, own run after #2515 (both name the RH8402 code fix and `RH8402.md`). Options 1A apply as proposed, 1B change rows; recommended 1A. Noted while reading: merged since (b) — #2512 (#1450), #2513 (#1355), #2510 (#1585), #2509 (#1341), #2508 (#1444); #1091 in progress (PR #2511) — `batch` applies them.

Status 2026-12-27 (b): planning done; start-now set of six runs given; after-merge list in Plan.

Status 2026-12-27 (a): started 1.11.0; merged `origin/main` (09564af0) into `coordinator`; planning agent re-deriving the run graph.

## Next

`/coordinator batch`: apply the merges since (b) (#2508, #2509, #2510, #2512, #2513) and the triage additions.
