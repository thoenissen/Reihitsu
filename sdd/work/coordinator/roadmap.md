# Roadmap 1.8.0 – 1.12.0

Condensed from the Phase 6 roadmap (decided by the maintainer 2026-11-16, additions through 2026-11-21) and its themes T1–T16. Open issue lists checked against GitHub on 2026-11-21. Notation: `(OQ)` = needs an output question; `→` = runs after. Run lists are the planned order; `start` and `batch` re-derive the real graph against `main`. Long-term, no release: #122 (Visual Studio extension, vNext).

## 1.8.0 — code-fix layout equals formatter layout (milestone 16, active)

Theme: T1 code-fix layout (partial write-back, shared lines); T11 part B attribute-list layout; T14 code-fix coverage and shared helpers. The run plan lives in `state.md` (`Plan`) and `inventory/runs-1.8.0.md`.

## 1.9.0 — formatter completeness for trivia-free code (milestone 17)

Every gap of ordinary syntax is decided from the tokens, measured by #2175 (format(minified) == format(original without comments)). Core: #2177 blank lines, #2176 width wrapping with a line-length setting (design run, output questions), #2178 enums, #2179 spacing, #2180, plus the moved join/spacing/switch-brace issues.

## 1.10.0 — comments, blank lines, doc-comment formatting, directive and comment line ends (milestone 18)

## 1.11.0 — documentation-comment rules and regions (milestone 19)

## 1.12.0 — layout rules follow the formatter (P11 counterparts) and the rules' own gaps (milestone 21)

## Backlog (milestone 20)

Rare cases, unplanned: comment/directive/disabled text in an unusual gap, pathological sizes, extensions no real code hits, optional counterparts. The maintainer takes items out.

Issue lists per milestone: GitHub; reasons in `inventory/milestone-recut.md`.
