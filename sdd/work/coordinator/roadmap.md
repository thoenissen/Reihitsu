# Roadmap 1.8.0 – 1.12.0

Condensed from the Phase 6 roadmap (decided by the maintainer 2026-11-16, additions through 2026-11-21) and its themes T1–T16. Open issue lists checked against GitHub on 2026-11-21. Notation: `(OQ)` = needs an output question; `→` = runs after. Run lists are the planned order; `start` and `batch` re-derive the real graph against `main`. Long-term, no release: #122 (Visual Studio extension, vNext).

## 1.12.0 — layout rules follow the formatter (P11 counterparts) and the rules' own gaps (milestone 21)

Carried over from 1.11.0 (2026-12-29): run order in plan-parallel.md (history of `coordinator` at 8d935473), 1.12.0 runs P9–P12, P24–P32, P35–P48 there. New-rule chain, one run at a time (registries): `#2145 #2144` → `#1827 #1739` → #2001 → `#1271 #2052` → #1930 → #1988 → #2233 → `#2252 #2251` → #1560 → #2359 → #1159 → #2064 → `#1637 #1638` (#1712 is done, as RH8310). Backlog: #2254 alone, last.

#2449 (1.9.0 release check, finding 1 B, 2026-12-23): query expression layout — each clause on its own line, also after an `orderby` width wrap; the maintainer wants a broader look at query syntax there.

## Backlog (milestone 20)

Rare cases, unplanned: comment/directive/disabled text in an unusual gap, pathological sizes, extensions no real code hits, optional counterparts. The maintainer takes items out.

Issue lists per milestone: GitHub; reasons in `inventory/milestone-recut.md`.
