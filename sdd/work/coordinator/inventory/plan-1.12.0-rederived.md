# Run graph, re-derived: 1.12.0 (milestone 21)

Read-only plan, written 2026-12-31 against `origin/main` at `f3add545` (RH5050–RH5053, #2562), under the registry rule of #2563. It replaces the run tables of `plan-1.12.0.md` and `plan-1.12.0-additions.md`. Milestone: 18 open issues, 15 runs; no open pull request. All bodies and comments were read.

Terms: **certain** = the issue, or a sentence on `main` that the change makes false, requires the edit. **cond.** = only on one reading of the run; the evidence is named. Not listed per run: the registry files (each run only adds its own entries there; no run is expected to change an existing title, `RH5301`/`RH5304` in R3 cond.), the new rule's own files, change docs, `squad/` files.

Evidence for "a new-rule run edits a formatter spec only where its *Why* names the gap": #2551 (RH5119) edited no formatter spec; #2536 (RH5207) only `indentation.md`; #2545 (RH5117/RH5118) the two *Why* sentences that named the gap, plus `pipeline.md`. Evidence for prefixes: the new-rule-only runs #2536, #2545, #2551, #2555 added no `FMT-*`/`SHARED-*` number; widenings and fix changes did (#2540 SHARED-FIX-019, #2549 SHARED-ATTR-033, #2552 SHARED-FIX-020, #2557 SHARED-BRACE-004).

LBLE = `sdd/specs/formatter/line-breaks-lists-expressions.md`.

## 1. Runs

| Run | Issues | Lane | Files, certain | Files, cond. | Adds to prefix | Output question | Predecessors |
|---|---|---|---|---|---|---|---|
| R1 | #1827 #1739 | behavior-change, 2 new rules (RH51##) | `line-breaks-joins.md` FMT-BREAK-039 *Why* ("No analyzer rule reports such an argument list"); non-goals of `RH5105.md` ("Argument lists"), `RH5107.md` ("The commas of an argument list"), `RH5102.md` ("The position of a comma in an argument list") | LBLE FMT-BREAK-012 (*Why* names no comma gap, stays true); `RH5115.md`, `RH5101.md`, `RH5118.md`, `RH6002.md` non-goals; `fluent-chain-layout.md` (its non-goal names RH5115/RH5116); `AttachedPartLineBreakCodeFixProviderBase` (RH5115/RH5116 base); `ConstructPartsCodeFixUtilities` (`GetArgumentParts` already covers both list kinds) | none | yes (#1827: wanted at all, span) | — |
| R2 | #2001 | behavior-change, new rule (RH53##) | non-goals of `RH5303.md` ("Array initializers and collection expressions … RH5305") and `RH5305.md` ("collection and array initializers — RH5303") | LBLE FMT-BREAK-046 (*Why* names no gap); `initializer-layout.md`, `InitializerLayoutAnalysisUtilities`; `ConstructPartsCodeFixUtilities` (`GetInitializerElementParts` exists) | none | no (decided, option B) | — |
| R3 | #1271 #2052 | behavior-change (widening; #2052 rule or widening) | `RH5301`/`RH5304` analyzers, fixes, specs, pages, tests; LBLE FMT-BREAK-021 *Why* ("no rule reports an object initializer assigned inside an object initializer") | `initializer-layout.md`, `InitializerLayoutAnalysisUtilities`; `RH5303.md` non-goal (names RH5301/RH5304) | SHARED-INIT or SHARED-FIX possible | yes (#2052) | R4 (LBLE, certain on both sides); R2 (`RH5303.md`, the SHARED-INIT files: cond. on R3's side, unclear area) |
| R4 | #1930 | behavior-change, new rule (RH53##) | `RH5302.md` non-goal ("the pattern combinators `and` and `or`"); LBLE FMT-BREAK-017 *Why* ("a combinator the rule does not report") | `indentation.md` FMT-INDENT-019 (*Why* names no gap) | none | yes (wanted at all) | — |
| R5 | #2233 | behavior-change (new rule RH51## + widenings) | `RH5403` analyzer/fix/spec/page (RH5403-001: "An empty block on one line MUST NOT be reported"); `line-breaks-statements.md` FMT-BREAK-073 *Why* ("No analyzer rule reports an embedded statement on its owner's line"); `structural-transforms.md` FMT-STRUCT-001 *Why* ("No rule reports the body of another statement"); `statement-braces.md` SHARED-BRACE-001 *Why* (same claim); `RH5103.md` non-goal (embedded statement) | `RH5402.md` and `RH5405.md`–`RH5407.md` with their analyzers (item 3, `else if`); `statement-blocks.md`, `StatementBlockParentPolicy`; `code-fixes.md`; `ConstructPartsCodeFixUtilities` | SHARED-BLOCK, SHARED-BRACE possible | yes (per item) | — (#2412, #2553 merged) |
| R6 | #1560 | behavior-change, new rule (RH51##) | own rule files only | `statement-blank-lines.md` SHARED-STMT-007 (lists the fixes that use its column); `line-breaks-statements.md` FMT-BREAK-034/035 (*Why* names no gap); `RH5103.md` (names no switch label); `RH5117.md` non-goal ("The sections and labels of a switch statement"); `BlankLineCodeFixUtilities` | none (editing SHARED-STMT-007 is a file matter) | cond. (`case 1: ;`; fix or none) | — |
| R7 | #2359 | behavior-change (new rules RH60## + widenings) | `RH6001`, `RH6006`, `RH6007` analyzers, fixes, specs, pages; non-goals that name the pairs: `RH6009.md` (`{1, 2 }`), `RH6016.md` (`::`, `..`), `RH6024.md` (`..`) as far as each pair is taken | `horizontal-spacing.md` (no *Why* names an analyzer gap); `RH6022.md`, `RH6005.md`; `AdjacentTokenSpacingUtilities`, `RemoveWhitespaceRunCodeFixProviderBase`; `whitespace-removal-fixes.md`, `spacing-next-to-comments.md`; `SpacingAnalysisCostTests.cs` | SHARED-WS, SHARED-SPACING possible | yes (per pair) | — |
| R8 | #1159 | behavior-change, 1–2 new rules (RH51##) | LBLE FMT-BREAK-012 *Why* (the issue's *Done when*); `sdd/README.md` P11, whose new-rule example is exactly `[A(⏎1)]` | `RH5101.md`, `RH5102.md`, `RH5118.md` non-goals; `ConstructPartsCodeFixUtilities` (`MayLayOutArgumentList` takes `ArgumentListSyntax` only) | none | no (decided; one rule or two in the change doc) | R4, R3 (LBLE, certain); R1 (#1739 covers the commas of attribute argument lists: which rule reports `[A(1⏎, 2)]`; FMT-BREAK-012, `RH5102.md` cond.) |
| R9 | #2064 | behavior-change, new rule (RH3### or RH5###) | `structural-transforms.md` FMT-STRUCT-031 *Why* ("No analyzer rule reports the semicolon"); `RH3102.md` non-goal (the semicolon after a type declaration) | `RH5110.md` (RH5110-003, RH5110-005), `RH5404.md` (RH5404-004), `RH5113.md` | none | cond. (interaction with RH5110/RH5404) | R5 (`structural-transforms.md`, certain on both sides) |
| R10 | #1637 #1638 | behavior-change, 2 new rules (RH5###, RH60##) | `RH5110.md` non-goal (line breaks inside a clause); `line-breaks-declarations.md` FMT-BREAK-037 *Why* ("this layout is a formatter-only decision"); `RH6021.md` non-goal (constraint-clause colon) | `horizontal-spacing.md` FMT-SPACE-009 (names no gap); `AdjacentTokenSpacingUtilities`; `token-gap-fixes.md`; `ConstructPartsCodeFixUtilities`; `SpacingAnalysisCostTests.cs` | none (reuses SHARED-GAP-001, SHARED-SPACING-001/002) | no | — |
| R11 | #2026 | behavior-change, new rule (RH2###), no fix | own rule files only | `ordering-accessibility.md` SHARED-ORDACC-005 | none | cond. (exemptions, location) | — |
| R12 | #2544 | behavior-change, new rule (RH2###), no fix | the 8 test files the issue lists (`TemporaryDirectoryFixture.cs` ×2, `TriviaFreeCommandArgumentTests.cs`, `FixtureDirectory.cs`, `BuildOutputDirectoriesTests.cs`, `BuildConfigurationTests.cs`, `RepositoryRootTests.cs`, `AnalyzerViolationReportTests.cs`), confirmed by grep | `line-count.md` SHARED-LINES-003, `LineCountAnalyzerBase` (test detection) | SHARED-LINES possible | yes (members, scope are proposals) | — |
| R13 | #2564 | bug-fix | `RH8401…CodeFixProvider.cs`, `RH5104…CodeFixProvider.cs` and their tests | `RH8401.md`, `RH5104.md`; `code-fixes.md` SHARED-FIX-003 (example) | none (SHARED-FIX-003 exists) | no | — |
| R14 | #2565 | tooling | `StandInDotnetFixture.cs` and/or `scripts/lane-check.sh` | `scripts/README.md`, `ScriptConcurrentBuildTests.cs` | none | no | — |
| R15 | #2254 | bug-fix | `code-fixes.md`; the code-fix test bases; `AttributeTargetUtilities`, `AttributeListMergeSeparators`, RH3005 fix; any fix the check fails | — | SHARED-FIX (certain) | no | every other run (R1–R10 and R13 touch code fixes; R11, R12, R14 by the maintainer's "alone and last") |

### Grouping

No grouping was changed. `#1637 #1638` is the weakest: the two share a construct (the constraint clause) but not a mechanism (a list layout through the formatter, a one-token gap), and no certain file. The rule "one shared mechanism, not just a code area" would allow two singletons, which could be open together.

#2359 is one issue but names three rules and about four new ones, more than "two or three rules or fixes". The rule limits a batch, so the run stands, but the lead may propose a split.

### Drift since the older plans

- Old hard edges that no longer hold: every registry edge; #2359 → `#1637 #1638` (`horizontal-spacing.md`: neither side has a sentence to correct); #2233 → #1560 (`RH5103.md` names no switch label, FMT-BREAK-034/035 name no gap); `#1827 #1739` → #2001 (LBLE: neither side has a sentence to correct); #1159 → #2064.
- New edge: #2233 → #2064. #2412 (#2546) wrote "No rule reports the body of another statement" into FMT-STRUCT-001, the file #2064 must edit.
- New shared file on #1159: `sdd/README.md` uses its input as the P11 example.
- #2233's text is older than #2412: the formatter now braces those bodies, and FMT-BREAK-073 holds only for bodies left unbraced. The change doc `brace-embedded-statements.md` rejects a rule of its own for unbraced bodies. The new rule reports the line, not the missing braces, but its fix target (unbraced, on its own line) is no longer what formatting the document writes. That is for the run's output questions.

## 2. Start-now set (11 runs, priority order)

1. R1 `#1827 #1739`
2. R2 `#2001`
3. R4 `#1930`
4. R5 `#2233`
5. R6 `#1560`
6. R7 `#2359`
7. R10 `#1637 #1638`
8. R11 `#2026`
9. R12 `#2544`
10. R13 `#2564`
11. R14 `#2565`

### Pairwise check

**Certain files:** disjoint for all 55 pairs. Every spec that more than one run might touch has at most one certain owner in the set: LBLE → R4; `line-breaks-joins.md`, `RH5102/5105/5107.md` → R1; `RH5303/5305.md` → R2; `line-breaks-statements.md`, `structural-transforms.md`, `statement-braces.md`, `RH5103/5403.md` → R5; `RH6001/6006/6007/6009/6016/6024.md` → R7; `line-breaks-declarations.md`, `RH5110/6021.md` → R10; the temp-directory tests → R12; the RH8401/RH5104 fixes → R13; the lane-check files → R14. R6 and R11 own no shared file for certain.

**Prefixes:** no `FMT-*` addition is expected from any run (no formatter behavior changes). `SHARED-*`: BLOCK/BRACE only R5, WS/SPACING only R7, LINES only R12. If R5, R7, or R13 turns out to need a SHARED-FIX number, the coordinator gives that prefix to one run at a time.

**Logical links:** none. No run changes the formatter, so no formatter-delegating fix waits. R14's stand-in uses `TemporaryDirectoryFixture`, which R12 changes inside; the files differ.

**Conditional overlaps, to check at each spec draft (the second run named waits, or avoids the edit):**

| File | Runs | Condition |
|---|---|---|
| LBLE | R4; R1, R2 | R1 leaves FMT-BREAK-012 and R2 leaves FMT-BREAK-046 as written |
| `line-breaks-statements.md`, `RH5103.md` | R5; R6 | R6 edits neither |
| `horizontal-spacing.md`, `AdjacentTokenSpacingUtilities` | R7; R10 | R10 edits neither |
| `code-fixes.md` | R13, R5, R1 | at most one edits it |
| `ConstructPartsCodeFixUtilities` | R1; R2, R5, R10 | existing helpers suffice, or one run at a time |
| `WrappedListAnalysisCostTests.cs`, `SpacingAnalysisCostTests.cs` | R1/R2/R10; R7/R10 | each run writes a cost-test class of its own (as #2551 did); neither file is a registry file |
| `AnalyzerPackageMetadataTests.cs` | every new-rule run | it lists rules whose message differs from the title, and is not on the registry list; safe when message and title are equal |

The thinnest pair is R5 + R6. If the coordinator wants no conditional pair, R6 is the one to hold.

**Alternatives checked:** R3 in place of R4 needs R2 held as well (−1). R8 in place of R4 needs R1 held (−1). R9 in place of R5 gives the same count. No choice allows more runs side by side than this one, apart from splitting `#1637 #1638` (+1).

**Rule IDs:** RH51## is asked for by R1 (two), R5, R6, and perhaps R10; RH53## by R2 and R4; RH60## by R7 and R10; RH2### by R11 and R12. The gap test forces the lower ID of a range to merge first, so runs of one range can be open together but merge in ID order.

## 3. After-merge list

- after #1930 and #2001 → `/squad #1271 #2052` (LBLE FMT-BREAK-021 next to FMT-BREAK-017; `RH5303.md` and the SHARED-INIT files)
- after #2233 → `/squad #2064` (`structural-transforms.md` FMT-STRUCT-001 next to FMT-STRUCT-031). Condition: with `#1637 #1638` still open, it must not edit `RH5110.md`
- after `#1827 #1739`, #1930, and `#1271 #2052` → `/squad #1159` (LBLE FMT-BREAK-012; the comma of an attribute argument list). It can go before `#1271 #2052` when #1930 and `#1827 #1739` have merged and #2001 has not: the two only exclude each other
- after every other run → `/squad #2254` (alone, last)

Longest path from now: #1930 or #2001 → `#1271 #2052` → #1159 → #2254, four runs deep.
