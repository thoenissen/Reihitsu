# Runs of 1.8.0 (milestone 16) — dependency graph

Planned 2026-12-07 against `origin/main` 7de0d6443 (v1.7.0), 55 open issues. Placements decided at triage (issue comments) are kept; lanes are those the lead would claim (`squad/lead.md` §3). "Shares" names concrete files; `sdd/specs/requirement-ids.txt` is ignored.

Key bottlenecks on `main`:
- `sdd/specs/formatter/line-breaks.md` is edited by nine formatter runs, so they form one serial chain (L1–L9).
- `src/Reihitsu.Analyzer.CodeFixes/Core/BlankLineCodeFixUtilities.cs` is edited by #1447, #1775/#1961/#1957, #1684, and #1583.
- `sdd/specs/shared/code-fixes.md` (SHARED-FIX-007, shared-line rule) is edited by #1775 and #1773/#1443.
- The RH5417 provider and spec are edited by #1774, #1775 (RH5417-003), and #1443.

## Runs

| run | issues | lane | shared mechanism / files | predecessors | why |
|---|---|---|---|---|---|
| D1 | #1774 | behavior-change (design escalation) | shared write-back step in `CodeFixes/Core/` (new type); RH5101, RH5102, RH5303–RH5308, RH5403, RH5404, RH5417 providers and specs | — | The release's design gate. Kept alone: #1140 is bug-fix per triage P5-2, and its remainder depends on this design. |
| D2 | #1140 | bug-fix | P9 remainder: RH5110, RH5403/RH5404 headers, RH5401, RH5408, RH5412–RH5416 providers and specs; `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` | D1, S2, S3 | Needs D1's step. Shares the empty-type base with #1961 and #2066. Its file set is broad, so it runs alone among code-fix-layout runs. |
| A1 | #2077 #2092 #2093 | bug-fix | RH3002 analysis time: `RH3002*` analyzer and utilities, `Core/RewriteParseUtilities.cs`, `RH3002.md` | — | Triage-decided run. |
| A2 | #2076 | behavior-change | RH3002 analyzer, fix, spec | A1 | Triage: runs after A1, same files. May report in repository code (self-hosting). |
| A3 | #1435 | behavior-change | RH2004 fix, `RH2004.md`, rule page | — | Shares the RH2004 fix with A5. |
| A4 | #2072 | behavior-change (OQ) | `Core/OrderingDeclarationUtilities.IsStatic`, RH7103 analyzer, fix, spec, page | — | Triage: own run. Shares `OrderingDeclarationUtilities` with A5. |
| A5 | #2027 | bug-fix | `Core/OrderingDeclarationUtilities`, `NamingAccessibilityClassifier`, `DocumentationAnalysisUtilities`, RH2004 analyzer and fix | A3, A4 | Shares the RH2004 fix with A3 and the Core helper with A4. |
| A6 | #1436 | behavior-change | RH3004 fix and `RH3004.md` (RH3004-003/005) | — | Static part shipped in #2033. The parentheses in operand positions remain. |
| A7 | #1689 | behavior-change (OQ) | RH7004 fix, `RH7004.md`, `ordering-move-safety.md`, `Core/SyntaxIndentationUtilities`; the folded-in #1601 raw-string part touches the RH3004 fix and RH3004-007/008 | A6 | Shares the RH3004 files with A6. |
| A8 | #1437 | behavior-change | RH7501 fix, `RH7501.md` | — | singleton |
| A9 | #1777 | behavior-change (OQ) | RH5113 provider, RH5113 test, `RH5113.md` | — | singleton |
| A10 | #1582 | bug-fix | RH5114 provider (inline doc-comment pair still on main, lines 94–95) | — | singleton |
| A11 | #1789 | bug-fix | `Base/TargetAttributePlacementCodeFixProviderBase.cs` (`HasUnusableEnclosingScope`) | — | Shares the base with S2 (#1775), so it goes first. |
| A12 | #1032 | bug-fix | `CodeFixResources.resx` and `CodeFixResources.cs` (registry) | — | The only 1.8.0 run on the code-fix resx. |
| A13 | #1606 | tests (item 2 may make it an output question) | specs of RH3001, RH3005, RH3101, RH3105, and RH3201, and their fix tests | — | Its fixes call `RewriteParseUtilities`, which A1 may change. That is a logical neighbour, not a shared file. |
| A14 | #1758 | bug-fix | RH5107 fix and `RH5107.md` | — | Roadmap's "shared-line run" member, but shares no helper with it. It delegates to FMT-BREAK-011/012 comma layout, which no open formatter run changes. |
| A15 | #2141 | behavior-change (OQ) | RH5419 provider, `RH5419.md`, `shared/diagnostics.md` | — | Triage: own run. #2149 refactors the indexer judgment without changing output. |
| A16 | #2150 | behavior-change (OQ) | RH5109 provider and `RH5109.md`; the fix would delegate parameter-list layout to the formatter | L1 | Code fix after the formatter run that changes parameter-list output (#2148). |
| S1 | #1447 | behavior-change (OQ) | `BlankLineCodeFixUtilities.InsertBlankLineBefore` (drop the flag); statement base; RH3208 and RH5030 callers; `shared/statement-blank-lines.md` (SHARED-STMT-004) | — | Has no link to D1, so it can start now. |
| S2 | #1775 #1961 #1957 | bug-fix | sibling-line break owner `FormatMemberOnLinesOfItsOwnAsync` / `SharesLineWithSiblingMember` in `BlankLineCodeFixUtilities.cs`; `TargetAttributePlacementCodeFixProviderBase`; `code-fixes.md` SHARED-FIX-007; `RH3202.md`, `RH5417.md`, `RH5511.md` | S1, A11, D1 | The issue comments name this helper as the cause of #1961 and #1957. Waits for D1 because of `RH5417.md` and `code-fixes.md`. |
| S3 | #2066 | behavior-change | empty-type fix base, `shared/empty-type-declarations.md` (SHARED-EMPTY-005) | S2 | Triage: after #1961. |
| S4 | #1773 #1443 | behavior-change (OQ) | SHARED-FIX-007 shared-line scope in `code-fixes.md`; RH5417 provider and spec; RH6023, RH6024, RH5111, and RH5113 shared-line tests | S2, D1, A9 | Shares SHARED-FIX-007 with S2, RH5417 with D1, and the RH5113 test with A9. |
| W1 | #1521 | behavior-change | `ReihitsuFormatter.cs` and `TargetWriteBackUtilities` node-level write-back; `formatter/pipeline.md` (FMT-PIPE-010/018) | D1, T3 | Roadmap: after #1774. Shares `pipeline.md` with T3 (#1081). |
| W2 | #1474 | tests (may become bug-fix) | `ReihitsuFormatter.cs`, `pipeline.md` (FMT-PIPE-010/018) | W1 | Same mechanism as W1 in a different lane, so it runs as a separate run. |
| W3 | #1684 | bug-fix | `BlankLineCodeFixUtilities` (column prediction), statement base, RH3208, RH5103, `Core/SyntaxIndentationUtilities`, `statement-blank-lines.md`, `after-brace.md` | D1, S1, S2 | Depends on D1's layout-only/write-back answer (#1605 was folded into #1774). The issue closes if delegating is impossible. |
| W4 | #1835 | behavior-change (OQ) | RH7101 fix, `RH7101.md`, `code-fixes.md` (SHARED-FIX-010) | D1, W1 | Triage comment places it after #1774's design. It probably formats through the context entry point that W1 changes. |
| C1 | #1475 #1740 | bug-fix (issues propose tooling or tests; the change is in `src/`) | delete dead public Core methods: `DocumentationCommentUtilities.ShiftContinuationExteriorMarkers`, `UsingDirectiveOrderingUtilities.OrderUsings`, and their tests | — | Both are still on main. |
| C2 | #1583 | bug-fix | a single trailing-whitespace trim owner in Core. It replaces copies in `BlankLineCodeFixUtilities`, `DeclarationModifierUtilities`, `GetOnlyMemberExpressionBodyRewriteUtilities`, `TriviaListUtilities`, and `LineBreakTriviaUtilities`. It rewrites callers in `ChainLineBreakRewriter`, `TernaryLineBreakRewriter`, `ArrayInitializerBraceLineBreakRewriter`, `TargetWriteBackUtilities`, and `ExpressionBodyToBlockConverter` | S1, S2, W1, W3, L2, A5 | Its file set crosses both formatter and code-fix helpers, so it runs late. |
| T1 | #2082 | tooling | host-reference copies in Formatter.Test, Core.Test, SelfHosting.Test, and `Tooling/FixtureRunner.cs` | — | The Analyzer.Test part already shipped in #2078. |
| T2 | #2090 #2091 | bug-fix | Playground (`PlaygroundHighlighter`, `Home.razor(.cs)`) | — | Triage-decided run. |
| T3 | #1081 | tests | `RH5025.md` (RH5025-001 sibling braces), `formatter/pipeline.md` FMT-PIPE-007 (U+0085/U+2028), tests | — | Item 2 (lone `\r`) is already done. |
| T4 | #1772 | docs | `sdd/changes/2026-11/comma-behind-comment-unsupported.md` | — | singleton |
| T5 | #2039 | tooling | `Reihitsu.Analyzer.Test.csproj` / `.editorconfig`, about 180 analyzer test files | barrier: the start-now analyzer runs (A1, A3, A4, A6, A8–A15, S1, D1) | Maintainer: runs while no other analyzer run is open. |
| F1 | #1554 | behavior-change (OQ) | `BlankLinePhase`, `formatter/blank-lines.md` | — | Does not touch `line-breaks.md`. |
| F2 | #1555 | bug-fix | one attribute-list split: `Core/AttributeTargetUtilities`, `Base/TargetAttributeListShapeCodeFixProviderBase`, `AttributeListShapeUtilities`, `AttributeListSplitTransform`, and the accessor path in `AttributeTargetFormattingRewriter`; `shared/attribute-targets.md`, `formatter/structural-transforms.md` | — | Roadmap: verify on main and close if no reachable difference. |
| L1 | #2148 | behavior-change (OQ) | `LineBreakListRewriter` (parameter attribute join), `line-breaks.md` | — | Triage: before L2. |
| L2 | #2149 #2146 | bug-fix (#2146 alone would be docs) | one owner for "element spans lines" in `LineBreakListRewriter` and the `IsMultiLine…` helpers; `line-breaks.md` | L1 | Triage-decided run. |
| L3 | #2122 | behavior-change (FMT-UNSUP) | `PrecheckPhase`, `unsupported-syntax.md`, `AGENTS.md` phase table, CLI tests; deletes guards behind FMT-BREAK-056 and FMT-BREAK-024 in `line-breaks.md` | L2 (chain) | Triage: own run, before #2136. |
| L4 | #2136 | behavior-change (FMT-UNSUP) | same precheck, spec, and `AGENTS.md`; accessor-list layout guard; FMT-BREAK-024 | L3 | Triage: after #2122, each shape in a change of its own. |
| L5 | #1552 #2059 | behavior-change (OQ) | FMT-BREAK-024 attributed accessor lists; accessor-list layout; FMT-BREAK-032 in `AttributeTargetFormattingRewriter` | L4, F2 | Triage-decided pair. Shares FMT-BREAK-024 and the accessor-list layout with L3 and L4. |
| L6 | #1549 | behavior-change (OQ) | FMT-BREAK-027 and FMT-BREAK-015: wraps in a declaration's attribute list, a lambda behind its list; `AttributeTargetFormattingRewriter` | L5 (chain), F2 | Triage: before #2063. |
| L7 | #1557 #1131 | tests | FMT-BREAK-027 `Uses` and SHARED-ATTR references; `param:`/`typevar:` on other owners; `line-breaks.md`, `structural-transforms.md` (FMT-STRUCT-028/029) | L6, F2 | Logical link: #1131's Q2 (break after a lambda's attribute list) is the decision #1549 reopens, so it follows L6. |
| L8 | #2063 | behavior-change (OQ) | FMT-BREAK-027 comment between brackets; `AttributeTargetFormattingRewriter`; RH5530 under option B | L6, L7 | Triage: after #1557 and #1549. |
| L9 | #2117 #2118 | behavior-change (OQ) | declaration-head joins in `ContinuationJoinRewriter` and `JoinedGapUtilities.GetGap`; `line-breaks.md` (FMT-BREAK-056/057); possibly the `AGENTS.md` LineBreakPhase row | L8 (chain) | Triage-decided pair. Has no hard edge, so it can take any free slot in the chain. |

## Start-now set

Every run with no predecessor. Pairwise they share no file.

```
/squad #1774
/squad #2077 #2092 #2093
/squad #1435
/squad #2072
/squad #1436
/squad #1437
/squad #1777
/squad #1582
/squad #1789
/squad #1032
/squad #1606
/squad #1758
/squad #2141
/squad #1447
/squad #1475 #1740
/squad #2082
/squad #2090 #2091
/squad #1081
/squad #1772
/squad #1554
/squad #1555
/squad #2148
```

This is 22 runs. If fewer squads can run at once, prefer D1 (the gate), L1 (first link of the chain), S1, A11, F2, and A3/A4, because these unblock the most successors.

## After merge (in order; each starts once its predecessors have merged)

1. #2076 ← A1
2. #2027 ← #1435, #2072
3. #1689 ← #1436
4. #2150 ← #2148
5. #2149 #2146 ← #2148
6. #2039: the barrier. It runs once the start-now analyzer runs have merged and while no other analyzer run is open. Formatter, Playground, and docs runs may continue alongside it.
7. #1775 #1961 #1957 ← #1774, #1447, #1789
8. #2066 ← S2
9. #1140 ← #1774, S2, #2066
10. #1773 #1443 ← S2, #1774, #1777
11. #1521 ← #1774, #1081
12. #1474 ← #1521
13. #1684 ← #1774, #1447, S2
14. #1835 ← #1774, #1521
15. Line-breaks chain: #2122 ← L2; #2136 ← #2122; #1552 #2059 ← #2136, #1555; #1549 ← L5, #1555; #1557 #1131 ← #1549; #2063 ← L7; #2117 #2118 ← #2063
16. #1583 ← S1, S2, #1521, #1684, L2, #2027 (last)

## Notes

- **Stale roadmap.** The 1.8.0 section counts 31 open issues; there are now 55. It also plans multi-lane, multi-mechanism batches: `#1773 #1775 #1447 #1443 #1758 #1957 #1961` (7 issues), `#1435 #1436 #1437 #1689 #1777` (5), `#1032 #1475 #1582 #1583 #1740 #1789` (6), `#1549 #1552 #1554 #1557 #1131` (behavior-change plus tests), and `#1606 #1081 #1772` (tests plus docs). These are split above. The "two output-question rounds at start" plan is obsolete because each run asks its own questions. `state.md` Decisions does not yet record the triage placements listed in the task; they are in the issue comments.
- **Design gate #1774 (and #1140) blocks** #1140, #1521, #1474, #1684, #1835, #1775/#1961/#1957 (file-level: `RH5417.md` and `code-fixes.md`), and through them #2066, #1773/#1443, and #1583. If D1 stalls at its design escalation, S2 could go before D1. The only overlap is `RH5417.md` (RH5417-003) and SHARED-FIX-007 wording; that would be a swap, not a parallel run.
- **Possibly done; the run verifies:**
  - #1436: the `static` part shipped in #2033 (RH3004-003). The parentheses in operand positions (RH3004-005) remain.
  - #1081: item 2 is in FMT-PIPE-007.
  - #1131: Q1 is in FMT-BREAK-012.
  - #1140: much of it was fixed by #1760.
  - #2082: the Analyzer.Test copies were consolidated in #2078; five copies remain on main.
  - #2090: event coalescing shipped in #2089 before the issue was filed.
  - #1555: the roadmap says to close it if there is no reachable difference.
  - #1552 and #2059: FMT-BREAK-024 was reworked in #2121, #2054, and #2125, but the sentence on attributed accessors still says "not decided".
  - #1957: the cause is unestablished. #2035 (RH2001) and #2112 (end-of-line whitespace) touched nearby code.
  - #1606: the roadmap says item 2 (the RH3201 column-0 output) was to be split out as a fix-output bug. The issue body still holds it.
- **Still open on main (checked):** #1032 (resx entries present), #1475, #1740, #1582 (inline pair at lines 94–95), #1583 (the copies remain), #1789 (the mirror remains).
- **Registry files:** only #1032 touches `*.resx` (`CodeFixResources.resx`). No run is expected to touch a ruleset, the spec index, or the package `README.MD`. `AGENTS.md` (phase-ownership table) is touched by #2122 and #2136, and possibly by #2117/#2118; all three are in the serial chain.
- **Doubtful groupings:**
  - #2149 #2146: #2146 alone is docs, but the maintainer decided the run.
  - #1557 #1131: both are tests-lane FMT-BREAK-027 spec work, but the mechanisms differ (owner placement vs `Uses` list).
  - #1475 #1740: both delete dead Core API; the issues propose different lanes.
  - The roadmap's `#1774 #1140` and `#1521 #1474 #1684 #1835` mix lanes, so they are split here.
  - #1835 after #1521 rests on a probable, unconfirmed use of the context entry point.
- **Low-risk parallel pairs, noted but not ordered:**
  - #1758 (RH5107 delegating parameter-list layout) runs alongside #2148. RH5107 inputs are leading-comma wraps, which #2148 does not change.
  - #1555 runs alongside #2148. They are near each other in `AttributeListStructuralFinalOutputTests`, but no shared production file is known.
  - #1606 runs alongside A1 (`RewriteParseUtilities`).
- **Repository-wide risk:**
  - #2076 (RH3002 reports more positions) and #2072 option B may need self-hosting fixes across the repository. If so, that run's file set becomes unknowable, and it runs alone.
  - #2039 edits about 180 analyzer test files; that is why it is a barrier.
