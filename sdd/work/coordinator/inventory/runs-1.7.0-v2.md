# 1.7.0 run plan v2 (2026-11-29)

Replaces the run groups in `state.md` *Plan*. Rules applied: one lane per run (lane picked as `squad/lead.md` section 3 picks it), one mechanism (same component, decision, or helper; split when in doubt), at most 3 issues and 2–3 rules, runs open together share no file except `sdd/specs/requirement-ids.txt`, a code fix that formats through `ReihitsuFormatter` follows a formatter run that could change its output. Inputs: the 46 open issues of milestone 15 with all comments (maintainer decisions binding), `state.md`, the three inventories, `origin/main` at 9be4ad2b9. Premises not judged. No run adds a rule, so no `*.resx`, ruleset, spec-index, or package `README.MD` edits are expected.

`sdd/specs/formatter/line-breaks.md` ("LB") is shared by every run marked *chain*; those run one at a time in the order of section 3. Formatter runs that do **not** touch LB: F2 (#2024), F3 (#1960), F4 (#1645), F5 (#1652), F6 (#1653), F7 (#2022), P1 (#1816 #1723), E2 (#1446 #1959). F4–F6 stay off LB only while they add tests in test files of their own and no spec sentence; if one needs a sentence in LB, it joins the chain.

## 1. Runs

| Run | /squad line | Lane | Mechanism | Main files | Predecessors (shared file / link) |
|---|---|---|---|---|---|
| T1 | `/squad #2016` | tests | one shared .NET 11 reference set for analyzer tests | `tests/Reihitsu.Analyzer.Test/Base/AnalyzerTestsBase*.cs`, `Base/CompiledAssemblyReference.cs`, `Base/Net110ReferenceAssemblies.cs`, RH5115/RH5307/RH4102/RH1001/RH1002 test classes, `Shared/CodeFixInteractionTests.cs`, `Verifiers/CodeFixWarningWaveCheckTests.cs`, `scripts/README.md` | — |
| B1 | `/squad #2029` | bug fix | one SHARED-DIAG-005 value-transparency walk | `src/Reihitsu.Analyzer/Base/EqualityComparerArgumentUtilities.cs`, `Core/DebugMessageTextAnalysisUtilities.cs`, RH1001/RH1002/RH2006/RH2007 analyzers and tests | T1 (RH1001/RH1002 test classes) |
| B2 | `/squad #2028` | behavior change | RH2006/RH2007 empty-part messages (decided A) | `DebugMessageTextAnalysisUtilities.cs`, `sdd/specs/shared/debug-message-text.md`, RH2006/RH2007 rule pages and tests | B1 (`DebugMessageTextAnalysisUtilities.cs`) |
| B3 | `/squad #2030` | behavior change | RH1002 builder conversion not reported (decided A) | RH1002 analyzer, `EqualityComparerArgumentUtilities.cs`, `sdd/specs/analyzer/RH1002.md`, RH1002 tests | B1 (RH1002 analyzer, `EqualityComparerArgumentUtilities.cs`) |
| B4 | `/squad #2031` | tests (decided A = today's output; the issue's change doc would widen to behavior change) | SHARED-EQUAL look-through stays Nullable/tuples | `sdd/specs/shared/struct-equality.md`, RH1001/RH1002 test classes | B3 (RH1002 test class); T1 |
| A1 | `/squad #2021` | behavior change | RH3004 fix keeps `static` (decided A) | `RH3004UseLambdaSyntaxCodeFixProvider.cs`, `sdd/specs/analyzer/RH3004.md`, RH3004 tests | — (fix formats via formatter; no planned formatter run changes a one-line lambda) |
| A2 | `/squad #1338` | behavior change | modifier-order kinds of RH7105/RH7106 | `src/Reihitsu.Core/DeclarationModifierUtilities.cs`, `ModifierOrderingUtilities.cs`, `CodeFixes/Base/ModifierOrderingCodeFixProviderBase.cs`, RH7105/RH7106 analyzers, fixes, specs, rule pages, tests, `sdd/specs/shared/modifier-ordering.md` | — |
| A3 | `/squad #1845` | output question open (B recommended = today → tests; A → behavior change) | member-order rules on extension blocks | RH7102–RH7110 analyzers, specs, rule pages, tests; `src/Reihitsu.Core/OrderingDeclarationUtilities.cs` | A2 (RH7105/RH7106 analyzers, specs, rule pages, tests) |
| A4 | `/squad #1299` | behavior change | RH2001 replaceable-only and attribute exemption | RH2001 analyzer and fix, `Extensions/PropertySymbolExtensions.cs`, spec, rule page, tests | — |
| A5 | `/squad #1603 #877` | bug fix | RH3002 parse-check guards (re-parse, decision cache, test hygiene) | RH3002 analyzer, `RH3002TypeArgumentListUtilities.cs`, RH3002 fix, `src/Reihitsu.Core/RewriteParseUtilities.cs`, `TokenSeparationUtilities.cs`, RH3002 tests | — (keep `WouldMergeIntoOneToken`; else it reaches `LineBreakTriviaUtilities.cs` and joins the chain) |
| A6 | `/squad #1278` | behavior change | RH3002/RH3003 report the constructs they name | RH3002/RH3003 analyzers, fixes, specs, rule pages, tests | A5 (RH3002 analyzer and tests; the shared parse check decides the new positions) |
| A7 | `/squad #1602` | behavior change | RH3106 implicitly typed array element never reported (decided) | RH3106 analyzer, `Core/RewriteBindingUtilities.cs`, spec, tests | — |
| A8 | `/squad #1867` | behavior change (output question open) | RH0001 duplicate key | `src/Reihitsu.Analyzer/Data/ConfigurationManager.cs`, RH0001 analyzer, spec, rule page, tests | — |
| A9 | `/squad #1916` | behavior change (output question open) | RH2009 initializer lambdas | RH2009 analyzer, `Core/CognitiveComplexityWalker.cs`, spec, rule page, tests | — |
| P1 | `/squad #1816 #1723` | bug fix | one public formatter query for skip reasons | `src/Reihitsu.Formatter/ReihitsuFormatter.cs`, `Utilities/ReihitsuFormatterHelpers.cs`, `src/Reihitsu.Cli/FormatCommandHandler.cs`, `Cli/Diagnostics/PipelineTraceCommand.cs`, `src/Reihitsu.Playground/PlaygroundFormatter.cs`, `sdd/specs/formatter/pipeline.md` | — |
| P2 | `/squad #976` | behavior change | Playground message for generated input | `PlaygroundFormatter.cs`, `PlaygroundFormatResult.cs`, `Pages/Home.razor.cs`, `sdd/specs/playground/playground.md` | P1 (`PlaygroundFormatter.cs`; needs P1's public query) |
| P3 | `/squad #1950` | bug fix | Playground input-event coalescing and render scope | `Pages/Home.razor`, `Home.razor.cs`, `PlaygroundHighlighter.cs`, Playground tests | P2 (`Home.razor`, `Home.razor.cs`; maintainer comment) |
| F1 | `/squad #2023 #2025` | bug fix | one owner in `LineBreakInitializerRewriter.VisitInitializerExpression` (the `=`/`{` join, the FMT-BREAK-022 sequence) | `Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs`, `LineBreakAssignmentRewriter.cs`, LB | — (*chain* head) |
| F2 | `/squad #2024` | bug fix | accessor-list predicates one owner in Core | `Pipeline/LineBreaks/Utilities/AccessorListLayout.cs`, `LineBreakDetection.cs`, `src/Reihitsu.Core/AttributeTargetUtilities.cs` + Core helper, RH5408 analyzer and fix | — |
| F3 | `/squad #1960` | behavior change | new structural transform removing `;` behind a type's `}` (decided C / A) | new transform, `Pipeline/StructuralTransforms/StructuralTransformPhase.cs`, `sdd/specs/formatter/structural-transforms.md`, `indentation.md` (kept `;` column) | — |
| F4 | `/squad #1645` | tests (today = option A; `Refs`) | pin FMT-BREAK-016 anonymous-object `=` join | a new regression test file | — |
| F5 | `/squad #1652` | tests (today = option A; `Refs`) | pin FMT-BREAK-012 list after an element-interior join | a new regression test file | — |
| F6 | `/squad #1653` | tests (today = option A; `Refs`) | pin interface-indexer accessor list | a new regression test file | — |
| F7 | `/squad #2022` | bug fix | end-of-line whitespace owned by the cleanup phase alone | `DocumentationCommentFormattingPhase.cs`, `ExpressionBodiedConstructorTransform.cs`, `ExpressionBodiedMethodTransform.cs`, `ExpressionBodyToBlockConverter.cs`, `Utilities/TargetWriteBackUtilities.cs`, `EndOfLineWhitespace.cs`, `cleanup.md`, `pipeline.md` (target write-back text) | P1 (`pipeline.md`) |
| E1 | `/squad #1785 #1636` | behavior change | extension block as type-like declaration in the line-break phase | `DeclarationBraceLineBreakRewriter.cs`, `GenericConstraintLineBreakRewriter.cs`, `MemberLineStartRewriter.cs`, LB, `indentation.md` (FMT-INDENT-017), RH5110 analyzer, fix, spec, tests, `sdd/specs/analyzer/RH3202.md` | F1 (LB); F3 (`indentation.md`); F2 (`AttributeTargetUtilities.cs`, if the kind set is derived there) |
| E2 | `/squad #1446 #1959` | behavior change | what RH5404 reports for a type body (decided A for #1959) | RH5404 analyzer, `sdd/specs/analyzer/RH5404.md`, rule page, RH5404 tests and formatter tests | E1 (#1446's formatter half is #1785; fix output on extension blocks); F3 (the RH5404 fix output loses the `;`, per #1960) |
| C1 | `/squad #955` | behavior change (reclassified as extension; part 1 only, part 2 shipped) | colon-ended constructor initializer | `DeclarationBraceLineBreakRewriter.cs` (`EnsureConstructorInitializerOnNewLine`), `Indentation/Contributors/ConstructorInitializerContributor.cs`, LB | E1 (`DeclarationBraceLineBreakRewriter.cs`, LB) |
| J1 | `/squad #1927` | behavior change | six new FMT-BREAK-041 joined gaps | `Core/Enumerations/JoinedGap.cs`, `Core/Utilities/JoinedGapUtilities.cs`, `ContinuationJoinRewriter.cs`, `Precheck/PrecheckPhase.cs`, LB, `unsupported-syntax.md` | C1 (LB) |
| J2 | `/squad #1648 #1863` | behavior change | join of the gap in front of an `=>` (lambda, accessor) | `JoinedGapUtilities.cs` or `PropertyLayoutLineBreakRewriter.cs`, `PrecheckPhase.cs`, LB, `unsupported-syntax.md` | J1 (`JoinedGapUtilities.cs`, `PrecheckPhase.cs`, LB) |
| J3 | `/squad #1646` | behavior change | join of a using alias's `=` | `JoinedGapUtilities.cs` (`GetEqualsGap`), LB, `using-directives.md` | J2 (`JoinedGapUtilities.cs`, LB) |
| J4 | `/squad #1639` | behavior change | join behind `where` | `GenericConstraintLineBreakRewriter.cs` or `JoinedGapUtilities.cs`, LB | J3 (LB, `JoinedGapUtilities.cs`); E1 (`GenericConstraintLineBreakRewriter.cs`) |
| J5 | `/squad #1905` | behavior change | join of a qualified name at its `.` | `JoinedGapUtilities.cs`/new join, `PrecheckPhase.cs`, LB, `indentation.md` | J4 (LB, `JoinedGapUtilities.cs`) |
| J6 | `/squad #1875 #1876` | behavior change | FMT-BREAK-040 attached-part join (postfix `++`/`--`, rank specifier, `stackalloc`) | `src/Reihitsu.Core/AttachedPartGapUtilities.cs` (keep RH5115/RH5116 reach), `AttachedPartLineStartRewriter.cs`, `PrecheckPhase.cs` (FMT-UNSUP-014), LB | J5 (LB, `PrecheckPhase.cs`); T1 (RH5115 test class, if touched) |
| D1 | `/squad #1829` | tests (output question open; A recommended = today, spec statement only) | declaration type/name break kept | LB | J6 (LB) |
| D2 | `/squad #1830` | behavior change | FMT-BREAK-024 accessor list behind a wrapped head | `AccessorListLayout.cs`, `PropertyLayoutLineBreakRewriter.cs`, `LineBreakDetection.cs`, LB, RH5408 formatter tests | D1 (answer of #1829 decides #1830, maintainer comment; LB); F2 (`AccessorListLayout.cs`, `LineBreakDetection.cs`) |
| D3 | `/squad #1291` | docs | P11 statements in FMT-BREAK-018/-021 | LB only | D2 (LB) |
| L1 | `/squad #1442` | behavior change | items 15/17/18: unjoinable accessor list, parenthesized nested conditional, `case (` | `AccessorListLayout.cs`, `TernaryLineBreakRewriter.cs`, `LineBreakInitializerRewriter.cs` (`VisitParenthesizedPattern`), `PatternLineStartUtilities.cs`, LB, `switch-case-braces.md`, `indentation.md` | D3 (LB, FMT-BREAK-018); D2 (`AccessorListLayout.cs`, same decision as item 15); F1 (`VisitParenthesizedPattern`) |
| L2 | `/squad #1889` | behavior change | join of an expression-bodied indexer's parameter list | `LineBreakListRewriter.cs`, LB, `sdd/specs/analyzer/RH5419.md`, `sdd/specs/shared/diagnostics.md` (SHARED-DIAG-010), RH5419 tests | L1 (LB) |
| L3 | `/squad #956` | behavior change | switch-expression arms one per line; argument-list `)` | `LineBreakBlockRewriter.cs` (`VisitSwitchExpression`), `SwitchExpressionContributor.cs`, `LineBreakListRewriter.cs`, LB, `diagnostics.md`, RH5102 spec and tests | L2 (`LineBreakListRewriter.cs`, `diagnostics.md`, LB) |

## 2. Start now

Pairwise disjoint (only `requirement-ids.txt` shared):

- `/squad #2016` (T1)
- `/squad #2021` (A1)
- `/squad #1338` (A2)
- `/squad #1299` (A4)
- `/squad #1603 #877` (A5)
- `/squad #1602` (A7)
- `/squad #1867` (A8)
- `/squad #1916` (A9)
- `/squad #1816 #1723` (P1)
- `/squad #2023 #2025` (F1, LB chain head)
- `/squad #2024` (F2)
- `/squad #1960` (F3)
- `/squad #1645` (F4), `/squad #1652` (F5), `/squad #1653` (F6) — tests in new files of their own

## 3. After merge, in dependency order

Analyzer and Playground:
1. after T1 → `/squad #2029` (B1)
2. after B1 → `/squad #2028` (B2) and `/squad #2030` (B3), in parallel
3. after B3 → `/squad #2031` (B4)
4. after A5 → `/squad #1278` (A6)
5. after A2 → `/squad #1845` (A3)
6. after P1 → `/squad #976` (P2) and `/squad #2022` (F7), in parallel; after P2 → `/squad #1950` (P3)

LB chain (one at a time):
7. after F1, F3, F2 → `/squad #1785 #1636` (E1); after E1 and F3 → `/squad #1446 #1959` (E2, off LB, parallel to the chain)
8. after E1 → `/squad #955` (C1)
9. → `/squad #1927` (J1) → `/squad #1648 #1863` (J2) → `/squad #1646` (J3) → `/squad #1639` (J4) → `/squad #1905` (J5) → `/squad #1875 #1876` (J6)
10. → `/squad #1829` (D1) → `/squad #1830` (D2, also after F2) → `/squad #1291` (D3)
11. → `/squad #1442` (L1) → `/squad #1889` (L2) → `/squad #956` (L3)

Chain length: 15 runs (F1, E1, C1, J1–J6, D1–D3, L1–L3). E1 goes first after F1 because E2 waits on it off the chain; the order of the others does not change the chain's length.

## 4. Old runs split, and why

- A1b `#2029 #2028 #2030 #2031` → B1–B4: lanes differ (#2029 bug fix, #2028/#2030 behavior change, #2031 tests since A = today) and four mechanisms (shared walk, RH2006/7 empty parts, RH1002 builder conversion, SHARED-EQUAL scope).
- A3 `#1603 #877 #1278` → A5 + A6: lane (#1278 behavior change, the others bug fix).
- F1 `#2022 #2023 #2024 #2025` → F1 (#2023 #2025, same method), F2 (#2024), F7 (#2022): mechanism (initializer-rewriter owner vs Core accessor-list predicates vs cleanup ownership across phases).
- E `#1636 #1785 #1446 #1959 #1960` (+#1845) → E1, E2, F3, A3: mechanism (line-break kind lists vs RH5404 analyzer vs a new structural transform vs organization analyzers).
- J (10 issues) → C1, J1–J6, F4, F5: size and mechanism (JoinedGap kinds, `=>` gap, attached parts, constructor initializer), and lane (#1645, #1652 are tests: today = option A).
- AC `#1829 #1830 #1863 #1653` → D1, D2, J2, F6: lane (#1829 and #1653 tests: today's output = recommended option) and mechanism (#1863 is the `=>` gap, joined with #1648).
- L `#956 #1889 #1442` → L1–L3: mechanism (switch arms/argument `)`, indexer parameter list, #1442's three items).

Notes for the leads: #1442 alone spans three items with three components (accessor list, ternary, `case` pattern); if its lead raises escalation 8, the split is by item. J2 assumes #1863 is joined as a gap in front of an `=>` (FMT-UNSUP-013 already refuses comments there); if its owner turns out to be `PropertyLayoutLineBreakRewriter` alone, split #1863 off and run it before D2.
