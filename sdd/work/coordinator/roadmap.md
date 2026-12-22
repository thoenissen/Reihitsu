# Roadmap 1.8.0 – 1.12.0

Condensed from the Phase 6 roadmap (decided by the maintainer 2026-11-16, additions through 2026-11-21) and its themes T1–T16. Open issue lists checked against GitHub on 2026-11-21. Notation: `(OQ)` = needs an output question; `→` = runs after. Run lists are the planned order; `start` and `batch` re-derive the real graph against `main`. Long-term, no release: #122 (Visual Studio extension, vNext).

## 1.9.0 — formatter completeness for trivia-free code (milestone 17)

Starts only after the v1.8.0 tag (decision 2026-12-13: one version at a time). Already shipped in 1.8.0: #2180, #2178.

After the v1.8.0 tag: the open claim PRs #2307 (`#1440 #2179 #2153`), #2308 (#2227), #2309 (`#2177 #2065`), #2310 (#2231) may finish and merge; then the rest of the plan below. The survey, decisions, and run plan files of the deleted 1.8.0 inventory stay readable in the branch history (commit 8c516af7: `inventory/survey-1.9.0.md`, `inventory/runs-1.9.0.md`, `inventory/line-breaks-split.md`). Close umbrella #2176 when #2230 merges.

#2340 (from the 1.8.0 bump PR #2339): remove the `Microsoft.Net.Compilers.Toolset` reference and `DOTNET_ROLL_FORWARD=LatestMajor` once a stable .NET SDK ships Roslyn 5.13. Own run, no predecessor; it can start only when such an SDK exists — at each 1.9.0 batch check whether it does; if none has shipped by the 1.9.0 finish, it moves to the next milestone (as the issue says). Files: `Directory.Build.props`, `scripts/lib/dotnet-env.sh`, the `env:` blocks of `SonarCloud.yml`, `deploy-pages.yml`, `release.yml`. The 1.9.0 notes drop or keep the 1.8.0 toolset hint depending on it.

Pilot "decide per area first": survey `inventory/survey-1.9.0.md`, decisions of 2026-12-11 on the issues (comments), run plan `inventory/runs-1.9.0.md`. New issues: #2227 (setting) #2228 #2229 #2230 (wrapping, split from umbrella #2176, closed after #2230) #2231 (measurement counts kept layout).

Also (triage 2026-12-13): `#2293 #2315` (tooling), #2300, #2287, #2288 — no predecessors; #2231 → #2271 (`scripts/README.md`).

Runs (predecessors):
- start now: `#2177 #2065` (R2, first among behavior changes) · `#1440 #2179 #2153` (R3) · `#2227` (R6) · `#2231` (R14)
- After #2275 (spec split, 1.8.0) the chain is re-planned per file in state.md Plan. Before:
- `line-breaks.md` was one serial chain shared with 1.8.0: `#2149 #2146` → `#2180` (R1) → rest of the 1.8.0 chain → `#2178` (R5) → `#2103 #2104 #2108` (R8) → `#2097 #2105 #2106` (R9) → `#2098 #2172 #1550` (R10, also after R4) → `#2228` (R7a, also after R6) → `#2229` (R7b) → `#2230` (R7c); `#2232` in the same chain after the 1.8.0 runs, before #1157
- after `#1549 #2237` and #2234 (1.8.0) → `#2236`
- R3 → `#1559 #1550` (R4)
- R2 → `#1518 #950` (R11) → `#1659 #1538` (R12); R2 → `#1095` (R13)

## 1.10.0 — comments, blank lines, doc-comment formatting, directive and comment line ends (milestone 18)

#2340 (moved from 1.9.0 on 2026-12-22): remove the `Microsoft.Net.Compilers.Toolset` reference and `DOTNET_ROLL_FORWARD=LatestMajor` once a stable .NET SDK ships Roslyn 5.13; own run, no predecessor; check at each 1.10.0 batch.

Triage 2026-12-13: #2291 (tab gate, decided) → #2290 (comment gate, OQ scope), same code fixes.

## 1.11.0 — documentation-comment rules and regions (milestone 19)

## 1.12.0 — layout rules follow the formatter (P11 counterparts) and the rules' own gaps (milestone 21)

## Backlog (milestone 20)

Rare cases, unplanned: comment/directive/disabled text in an unusual gap, pathological sizes, extensions no real code hits, optional counterparts. The maintainer takes items out.

Issue lists per milestone: GitHub; reasons in `inventory/milestone-recut.md`.
