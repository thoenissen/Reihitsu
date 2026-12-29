# Run graph: 1.12.0 (milestone 21)

Read-only plan, written 2026-12-29 against `origin/main` at `c2cfb76f` (Bump version to 1.11.0, #2533). No open PRs. The milestone has 24 open issues, and all their bodies and comments were read. The plan replaces the 1.12.0 part of `git show 8d935473:sdd/work/coordinator/inventory/plan-parallel.md`.

Registry = `src/Reihitsu.Analyzer/AnalyzerResources.resx`, `src/Reihitsu.Analyzer.CodeFixes/CodeFixResources.resx` + `CodeFixResources.cs`, `.editorconfig`, `sdd/specs/README.md`, `src/Reihitsu.Analyzer.Package/README.MD`, and **`Reihitsu.sln`** (its `Documentation` folder lists every rule page; RH8310 #2523 and RH6025 #2451 both edited it; the old plan did not list it). "OQ" = output question; `cond.` = only on one reading.

All the blockers that issues name are closed: #951, #1161, #1139, #1631, #2232, #2250, #2357, #2358, #1959, #1446. #2412, which #2233 names as an open point, is open in vNext and is not a blocker.

## 1. Issues

| Issue | Lane | File set (short, on `c2cfb76f`) | Registries? | OQ? |
|---|---|---|---|---|
| #2449 | behavior-change (formatter) | `formatter/line-breaks.md` FMT-BREAK-077/088; `line-breaks-joins.md` FMT-BREAK-048; `line-breaks-lists-expressions.md` FMT-BREAK-075 (orderby one line / one per line); `indentation.md` FMT-INDENT-035; `formatter-architecture.md` LineBreakPhase row; `LineBreakListRewriter`, `JoinedGapUtilities`, `WidthWrapMarks`, `WidthConstruct`, `QueryClauseContributor`; formatter tests; analyzer tests whose formatter-delegated fix output holds a query (cond.): `RH3202…AnalyzerTests`, `RH3202…MaximumLineLengthTests`, `RH5102…AnalyzerTests`, `RH5403…AnalyzerTests`, `RH5403…HeaderTests`, `RH5115…FormatterTests` | no | **yes** (several) |
| #1156 | behavior-change | RH5103 analyzer+fix+spec+page+tests; `line-breaks-statements.md` FMT-BREAK-006 | no | no |
| #1157 | behavior-change | RH5204 analyzer+fix+spec+page+tests | no | no |
| #1154 | behavior-change | RH5110 analyzer+fix+spec+page+tests; `line-breaks-declarations.md` FMT-BREAK-023 (its *Why* names the record-struct gap) | no | no |
| #1844 | behavior-change (duplicate of #1154) | as #1154 | no | **yes** (A/B) |
| #1272 | behavior-change | RH5305, RH5306 analyzers+fixes+specs+pages+tests; `line-breaks-lists-expressions.md` FMT-BREAK-022 (*Why*: "no rule reports … a list pattern with an inner pattern over several lines") | no | no |
| #2252 | behavior-change | RH5114 analyzer+fix+spec+page+tests (the silence test for extern aliases); cond. a new rule for an extern alias's line start; cond. `formatter/using-directives.md` FMT-USING (*Why* names RH5114), `shared/using-directive-ordering.md` | cond. (new rule) | **yes** |
| #2251 | behavior-change | RH5501, RH5503 analyzers+fixes+specs+pages+tests; `TargetAttributePlacementAnalyzerBase` / `TargetAttributePlacementCodeFixProviderBase` (cond.), `shared/attribute-targets.md` (cond.) | no | cond. (the formatter part is already decided by FMT-BREAK-064) |
| #2145 | behavior-change (new rule) | new RH5xxx; `RH5206.md` non-goal; `line-breaks-lists-expressions.md` FMT-BREAK-060 *Why* ("RH5206 does not report arms that share a line") | **yes** | no |
| #2144 | behavior-change (new rule) | new RH5xxx; `RH5106.md` and `RH5102.md` non-goals; `line-breaks-joins.md` FMT-BREAK-059 *Why* ("no rule reports it"); RH5106 title (`.resx`) cond. | **yes** | **yes** (RH5106 rename) |
| #1827 | behavior-change (new rule) | new RH5xxx; `RH5105.md` non-goal; `line-breaks-joins.md` FMT-BREAK-039 *Why* ("No analyzer rule reports such an argument list"); RH5115/RH5116 scope note | **yes** | **yes** (is it wanted, ID/span) |
| #1739 | behavior-change (new rule) | new RH5xxx; `RH5107.md` and `RH5102.md` non-goals; `line-breaks-lists-expressions.md` FMT-BREAK-012 (cond.) | **yes** | no (decided) |
| #2001 | behavior-change (new rule) | new RH5xxx; `RH5303.md` and `RH5305.md` non-goals; `line-breaks-lists-expressions.md` FMT-BREAK-046 (cond.) | **yes** | no (decided, option B) |
| #1271 | behavior-change | RH5301, RH5304 analyzers+fixes+specs+pages; `shared/initializer-layout.md`; `InitializerLayoutAnalysisUtilities`; `line-breaks-lists-expressions.md` FMT-BREAK-021 *Why* (names the RH5304 gaps) | no | no |
| #2052 | behavior-change (new rule or RH5304) | RH5304 or a new rule; same family as #1271 | cond. | **yes** (rule or widening) |
| #1930 | behavior-change (new rule) | new RH5xxx; `RH5302.md` non-goal; `line-breaks-lists-expressions.md` FMT-BREAK-017 *Why* (a combinator the rule does not report) | **yes** | **yes** (is it wanted) |
| #1988 | behavior-change (new rule or RH5205) | new rule or RH5205; `RH5205.md` non-goal | cond. | no (output decided; rule vs widening in the run) |
| #2233 | behavior-change (new rule + widenings) | new RH5xxx (embedded statement on its header line, decided); RH5403, RH5405–RH5407 analyzers/specs/tests; `RH5103.md` non-goal (embedded statement); `line-breaks-statements.md` FMT-BREAK-073 *Why* ("No analyzer rule reports an embedded statement on its owner's line") | **yes** | **yes** (per-item, open points) |
| #1560 | behavior-change (new rule) | new RH5xxx; `RH5103.md` non-goal; `line-breaks-statements.md` FMT-BREAK-034/035 (cond.) | **yes** | cond. (`case 1: ;`) |
| #2359 | behavior-change (new rules + widenings) | RH6001, RH6006, RH6007 analyzers+fixes+specs+pages; new RH6xxx; `formatter/horizontal-spacing.md` | **yes** (cond. per pair) | **yes** (per pair) |
| #1159 | behavior-change (new rule) | new RH51xx; `RH5101.md`/`RH5102.md` non-goals; `line-breaks-lists-expressions.md` FMT-BREAK-012 *Why* | **yes** | no (decided) |
| #2064 | behavior-change (new rule) | new RH5xxx/RH3xxx; `RH5110.md`, `RH5404.md` (interaction); `formatter/structural-transforms.md` FMT-STRUCT-031 (cond.) | **yes** | cond. (interaction) |
| #1637 | behavior-change (new rule) | new RH5xxx; `RH5110.md` non-goal; `line-breaks-declarations.md` FMT-BREAK-037 (cond.) | **yes** | no |
| #1638 | behavior-change (new rule) | new RH6xxx; `RH6021.md` non-goal; `horizontal-spacing.md` FMT-SPACE-009 (cond.) | **yes** | no |

### Drift since the old plan

- **#2251 / #2252:** #2246 (merged 2026-12-12 09:35, after both issues were filed at 2026-12-11 23:24) added FMT-BREAK-064. Since then the formatter starts every extern alias, using directive, and file attribute list that sits behind a `;` or a `]` on its own line. The issues' "today's output" is stale for the formatter. What remains is analyzer work (RH5114, RH5501, RH5503) and the extern-alias rule question.
- **#2449:** FMT-BREAK-077 and FMT-BREAK-088 are now in `line-breaks.md`, not in `line-breaks-lists-expressions.md` (spec split, #2276). The query-related requirements are FMT-BREAK-075 (`line-breaks-lists-expressions.md`), FMT-BREAK-048 (`line-breaks-joins.md`) and FMT-INDENT-035 (`indentation.md`).
- **#1159:** the FMT-BREAK-012 *Why* sentence no longer claims that RH5101/RH5102/RH5109 cover attribute argument lists, so that part of *Done when* is moot. FMT-BREAK-012 is still the file it shares.
- **#1272:** RH5306-001 already counts `///` and `/** */` as comments of any kind (#2486). The guard that instance 4 asks to remove is still there, and instance 5 (the blank line before `///`) may already be met; check at intake.
- **#1271:** it says #1244 "can close with this issue", but #1244 is already closed (Maintenance).
- **New hot spot the old plan missed:** the P11 sentences in formatter *Why* paragraphs name the analyzer gaps, so each counterpart run edits the formatter spec too. `line-breaks-lists-expressions.md` is shared by #2449, #1272, #2145, #1271, #1930, #1159 and, cond., #1739 and #2001. `line-breaks-joins.md` is shared by #2449, #2144 and #1827. `line-breaks-statements.md` is shared by #1156, #2233 and #1560. `line-breaks-declarations.md` is shared by #1154, #1637 and, cond., #2252/#2251.
- Old-plan 1.12.0 runs that are now closed: P9, P10, P11, P12, P24, P25, P29, P30. #1712 (P45) is closed in 1.11.0.

## 2. Runs

Formatter-delegating fixes whose tests hold a query: RH3202, RH5102, RH5403, and the RH5115 formatter test. Of the 24 issues, only #2233 touches one of them (RH5403). It therefore follows #2449.

| Run | Issues | Predecessors (reason) |
|---|---|---|
| Q1 | #2449 | — |
| Q2 | #1156 | — |
| Q3 | #1157 | — |
| Q4 | #1154 #1844 | — (duplicates, one run) |
| Q5 | #2252 #2251 | — (maintainer: one run; registry slot now) |
| Q6 | #1272 | Q1 (`line-breaks-lists-expressions.md`: FMT-BREAK-022 vs FMT-BREAK-075) |
| Q7 | #2145 #2144 | Q5 (registries); Q1 (`line-breaks-lists-expressions.md` FMT-BREAK-060, `line-breaks-joins.md` FMT-BREAK-059); Q6 (`line-breaks-lists-expressions.md`) — maintainer: one run |
| Q8 | #1827 #1739 | Q7 (registries, `RH5102.md` non-goal, `line-breaks-joins.md` FMT-BREAK-039/059, `line-breaks-lists-expressions.md`) |
| Q9 | #2001 | Q8 (registries, `line-breaks-lists-expressions.md`); Q6 (`RH5305.md` non-goal) |
| Q10 | #1271 #2052 | Q9 (registries cond., `RH5303.md`, `line-breaks-lists-expressions.md` FMT-BREAK-021) — maintainer: one run |
| Q11 | #1930 | Q10 (registries, `line-breaks-lists-expressions.md` FMT-BREAK-017) |
| Q12 | #1988 | Q11 (registries cond.) |
| Q13 | #2233 | Q12 (registries); Q1 (RH5403 tests, and RH5403's fix delegates to the formatter with query inputs); Q2 (`RH5103.md`, `line-breaks-statements.md`) |
| Q14 | #1560 | Q13 (registries, `RH5103.md`, `line-breaks-statements.md`); Q2 (`RH5103.md`) |
| Q15 | #2359 | Q14 (registries) |
| Q16 | #1159 | Q15 (registries); Q8/Q11 (`line-breaks-lists-expressions.md` FMT-BREAK-012, `RH5102.md`) |
| Q17 | #2064 | Q16 (registries); Q4 (`RH5110.md`) |
| Q18 | #1637 #1638 | Q17 (registries, `RH5110.md`); Q4 (`RH5110.md`, `line-breaks-declarations.md`); Q15 (`horizontal-spacing.md`) |

**Registry order.** Only one registry run is open at a time. The order follows the old chain, with Q5 pulled to the front. When a registry run merges, start the first later one whose other predecessors have merged; the chain order is a priority, not a hard edge. Example: if Q1 or Q6 is still open when Q5 merges, Q12 #1988 or Q15 #2359 can take the slot ahead of Q7.

## 3. Start-now set

- Q1 `/squad #2449`
- Q2 `/squad #1156`
- Q3 `/squad #1157`
- Q4 `/squad #1154 #1844`
- Q5 `/squad #2252 #2251` (the only registry run)

Why Q5 and not the old chain head #2145 #2144: #2145 edits FMT-BREAK-060 in `line-breaks-lists-expressions.md` and #2144 edits FMT-BREAK-059 in `line-breaks-joins.md`. #2449 also edits both files (FMT-BREAK-075, FMT-BREAK-048). #2449 is the formatter run that the delegating fixes follow. Q5 shares no file with Q1–Q4.

Pairwise check: Q1–Q5 share no file except `sdd/specs/requirement-ids.txt`, with one condition to check at the claim. Q5 must leave `line-breaks-declarations.md` alone (FMT-BREAK-064 needs no edit; Q4 owns FMT-BREAK-023 there). If Q5 finds it must edit that file, it waits for Q4.

## 4. After-merge list

- after #2449 merges → `/squad #1272`
- after #2252 #2251 and #2449 and #1272 merge → `/squad #2145 #2144`
- then `#1827 #1739` → `#2001` → `#1271 #2052` → `#1930` → `#1988` → `#2233` (also needs #2449 and #1156) → `#1560` (also needs #1156) → `#2359` → `#1159` → `#2064` (also needs #1154) → `#1637 #1638` (also needs #1154 and #2359)
