# Roadmap 1.8.0 – 1.12.0

Condensed from the Phase 6 roadmap (decided by the maintainer 2026-11-16, additions through 2026-11-21) and its themes T1–T16. Open issue lists checked against GitHub on 2026-11-21. Notation: `(OQ)` = needs an output question; `→` = runs after. Run lists are the planned order; `start` and `batch` re-derive the real graph against `main`. Long-term, no release: #122 (Visual Studio extension, vNext).

## 1.10.0 (active since 2026-12-23; plan in state.md) — comments, blank lines, doc-comment formatting, directive and comment line ends (milestone 18)

#2340 (moved from 1.9.0 on 2026-12-22): remove the `Microsoft.Net.Compilers.Toolset` reference and `DOTNET_ROLL_FORWARD=LatestMajor` once a stable .NET SDK ships Roslyn 5.13; own run, no predecessor; check at each 1.10.0 batch.

Triage 2026-12-13: #2291 (tab gate, decided) → #2290 (comment gate, OQ scope), same code fixes.

Plan 2026-12-22 (inventory/plan-1.10.0.md, graph-1.10.0.md, in the history of `coordinator` at d8447c87; base origin/main 709b14e0 plus the remaining 1.9.0 PRs). 22 runs, critical path 4.
- After the v1.9.0 tag → merge the early runs (PRs #2440–#2445): #1078, `#2040 #1556`, `#960 #1579`, #1433, #1280, #1080; then start `#962 #1533 #2111` (first), #2107, `#1097 #1098`. Started early 2026-12-22: #1078, `#2040 #1556`, `#960 #1579`, #1433, #1280, #1080; `#962 #1533 #2111` after #2438 merges; #2107, `#1097 #1098` after #2431 merges.
- Wave 1, at the v1.9.0 tag: `#962 #1533 #2111` (R1, start first: heads five runs) · #1078 · `#2040 #1556` · `#1097 #1098` · `#960 #1579` · #2107 · #1433 · #1280 · #1080
- Wave 2: #2291 (after #1078, #1433, #1280) · #1160 (after #1078, `#2040 #1556`) · #1148 (after R1) · #961 (after R1) · #1082 (after `#960 #1579`) · #1563 (after R1) · #1661 (after `#1097 #1098`, #2107)
- Wave 3: #2290 (after #2291, #1433, #1160) · #1077 (after R1, #1078, #1160) · #2363 (after R1, #1148) · #959 (after #961, #1082, #2107)
- Wave 4: #1572 (after #1661, #2363, #1563, #959)
- Blocked: #2340 (SDK)

## 1.11.0 — documentation-comment rules and regions (milestone 19)

## 1.12.0 — layout rules follow the formatter (P11 counterparts) and the rules' own gaps (milestone 21)

#2449 (1.9.0 release check, finding 1 B, 2026-12-23): query expression layout — each clause on its own line, also after an `orderby` width wrap; the maintainer wants a broader look at query syntax there.

## Backlog (milestone 20)

Rare cases, unplanned: comment/directive/disabled text in an unusual gap, pathological sizes, extensions no real code hits, optional counterparts. The maintainer takes items out.

Issue lists per milestone: GitHub; reasons in `inventory/milestone-recut.md`.
