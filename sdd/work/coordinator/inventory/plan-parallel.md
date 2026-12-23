# Parallel plan: 1.11.0 (19), 1.12.0 (21), Backlog (20) next to the open 1.10.0 runs

Read-only plan, written 2026-12-23 from `origin/main` at `64c0b2e8` (no open PRs) and the 61 open issues with all their comments (22 in 1.11.0, 35 in 1.12.0, 4 in Backlog). The open 1.10.0 runs hold their whole file sets for the full period: R1, R4, R6, R10–R22 (`git show d8447c87~1:sdd/work/coordinator/inventory/plan-1.10.0.md`). R21's concrete set is taken from the specs that cite SHARED-COMMENT-012 on `main`: `RH5110.md`, `RH5201.md`, `RH5203.md`, `blank-lines.md`, `line-breaks-lists-expressions.md`, `line-breaks-statements.md`, `pipeline.md`, `comment-placement.md`, `fluent-chain-layout.md`.

Registry = `*.resx`, `Resources.Designer.cs`, `.editorconfig`, `sdd/specs/README.md`, package `README.MD`. "OQ" = an output question for the maintainer; `cond.` = only on one reading. Every blocker the issues name (#1446, #1959, #2232, #2357, #2358, #1631, #1260, #1262, #1243, #1161, #1139, #951, #2253, #1093) is closed.

## 1. Issues

### 1.11.0: documentation-comment rules and regions

| Issue | Lane | Mechanism | File set (short) | OQ? | Conflicts with 1.10.0 |
|---|---|---|---|---|---|
| #1091 | behavior-change | P8: documented = the compiler's documentation | `shared/element-documentation.md` SHARED-DOC-005…016, RH8001–RH8033, RH8101, RH8105, RH8107, RH8108, RH8201, RH8203, RH8305, RH8306, RH8309 analyzers+specs; change doc | cond. (instances are decided; report count, Q3a) | R13 (RH8305 tests/spec, the namespaced `<summary>` instance) |
| #1449 | behavior-change | P8b/P8c: bound params, rendered text | `element-documentation.md` SHARED-DOC-009/010/012/014/015, RH8030–RH8033, RH8101–RH8111, RH8202, RH8306; change doc | cond. (several-summaries verdict) | — |
| #1092 | bug-fix | private/non-private group from all parts | `element-documentation.md` SHARED-DOC-002 coverage, RH8001–RH8016 specs+rule pages | no | — |
| #1448 | behavior-change | static constructor is always private | `element-documentation.md` SHARED-DOC-002, RH8017/RH8018 analyzers+specs+pages | no | — |
| #1292 | behavior-change | report on every documentable declaration | `element-documentation.md` scope reqs, RH8102, RH8103, RH8109, RH8110, RH8202 | no | — |
| #1293 | behavior-change | RH8107 owns void members | RH8106, RH8107 analyzers+specs+pages | no | — |
| #1294 | bug-fix | RH8203 constructor match as compiler | RH8203 analyzer+spec | no | — |
| #1349 | behavior-change | RH8306 report set: indexers | RH8306 analyzer+spec+page | no | — |
| #1710 | behavior-change | RH8306 report set: both partial parts | RH8306, `shared/diagnostics.md` SHARED-DIAG-012/004 | **yes** (A/B) | — |
| #1709 | behavior-change | one diagnostic per element | RH8107, RH8202 analyzers+specs | **yes** (A/B ×2) | — |
| #1711 | bug-fix | partial member judged per part | RH8032, RH8033, RH8101, RH8105, RH8108 analyzers (`GetExpandedDocumentationOfPart`) | no | — |
| #1352 | behavior-change | RH8309 `/** */` order, custom element | RH8309 analyzer+fix+spec+page | no | — |
| #1341 | behavior-change | a `///` that documents nothing is ordinary (P13) | RH8301–RH8305, RH8307–RH8309, RH8401 analyzers+fixes+specs, `element-documentation.md` SHARED-DOC-004, `DocumentationCommentCodeFixUtilities` | no | R1 (logical: "documents nothing" is R1's predicate, Core `DocumentationCommentUtilities`), R10 (`DocumentationCommentCodeFixUtilities`), R12 (RH8303 analyzer+spec), R13 (RH8305/RH8307 fix tests, `RH8307.md`) |
| #1355 | behavior-change | the formatter matches tag names case-sensitively | `formatter/documentation-comments.md` FMT-DOC-008, `DocCommentElementNormalizer` | cond. (namespaced forms) | R1, R13, R20 (`documentation-comments.md`, `DocCommentElementNormalizer`) |
| #1356 | behavior-change (new rule) | a known doc tag in the wrong case | new RH8xxx analyzer+fix+spec+page, **registries** | cond. (malformed or namespaced shapes, the squad states them) | R11 (registries) |
| #1712 | behavior-change (new rule or RH8307) | layout of nested doc elements | RH8307 or a new rule (**registries** cond.) | **yes** (which elements, rule or widening) | R13 (`RH8307.md`, RH8307 fix tests); R11 cond. |
| #1354 | behavior-change | prescribed region names; the formatter keeps casing | `formatter/region-formatting.md` FMT-REGION-001/002, the region phase, RH7302 analyzer+fix+spec+page, `shared/member-region-grouping.md` SHARED-REGGROUP-002, RH7401–RH7412 | no (decided) | — |
| #1265 | behavior-change | RH7303 reports every executable position | `shared/type-regions.md` SHARED-TYPEREGION-005/006, `RegionDirectiveUtilities`, RH7303, RH7304, RH7305, RH7305A, RH7308–RH7311 | cond. (RH7304 positions, the widened scope in comment 2) | — |
| #1444 | behavior-change | rules agree with their pages: tabs, `# region`, repeated spaces | RH5601, RH6004, RH6005, RH6021, RH7302 analyzers+fixes+specs | no | R18 (RH6005 analyzer+spec+page), R11 (RH6021 spec, comment gap logic), R10 (logical: the gate triggers on an RH5601 tab) |
| #1083 | behavior-change | tabs in region names only | `analyzer/RH5601.md`, `formatter/cleanup.md` FMT-CLEAN-003, `CleanupPhase`/tab phase | no | R14, R20 (`cleanup.md`, `CleanupPhase`), R10 (logical, RH5601 gate) |
| #1585 | behavior-change | one owner for "generated code" | `formatter/pipeline.md` FMT-PIPE-006, CLI spec, `ReihitsuFormatterHelpers`, `GeneratedFileUtilities`, `PartialMemberUtilities` | **yes** (A/B, CLI file names) | R6, R20, R21 (`pipeline.md`) |

### 1.12.0: layout rules follow the formatter

| Issue | Lane | Mechanism | File set (short) | OQ? | Conflicts with 1.10.0 |
|---|---|---|---|---|---|
| #1158 | behavior-change | RH5108 report set: all parameter lists | RH5108 analyzer+fix+spec+page | no | — (uses `ConstructPartsCodeFixUtilities`, R10's; all four kinds are `ParameterListSyntax`, so no edit is expected) |
| #1843 | behavior-change | as #1158 (class/struct primary ctor) | as #1158 | **yes** (A/B) | — |
| #1155 | behavior-change | RH5111 report set: nested assignments | RH5111 analyzer+fix+spec+page | no | — |
| #1649 | behavior-change | RH5111 report set: compound assignments | as #1155 | **yes** (A/B) | — |
| #1273 | behavior-change | an operator alone on its line | RH5302, RH5308 analyzers+fixes+specs | no | — |
| #2135 | behavior-change | RH5308: nested conditional in parentheses | RH5308 analyzer+fix+spec+page | **yes** (A/B) | — |
| #2120 | behavior-change | report a head whose only wrap the formatter joins | RH5408, RH5401, RH5419 analyzers+specs+pages | **yes** | — |
| #2124 | behavior-change | as #2120 (accessor list behind a wrapped signature) | RH5408 | **yes** (A/B, location) | — |
| #1650 | behavior-change | RH5106/RH5107 report set: indexers | RH5106, RH5107 analyzers+fixes+specs; `ConstructPartsCodeFixUtilities.GetParameterParts` (casts to `ParameterListSyntax`) | **yes** (A/B) | R10 (`ConstructPartsCodeFixUtilities`) |
| #1157 | behavior-change | RH5204 checks every line start | RH5204 analyzer+fix+spec | no | R1 (RH5204 tests) |
| #1272 | behavior-change | RH5305/RH5306 check the whole construct | RH5305, RH5306 analyzers+fixes+specs | no | R1, R12 (logical: the `///` instance's fix output, a blank line before a comment, is FMT-BLANK-011/012) |
| #1271 | behavior-change | RH5301/RH5304 nested initializers | RH5301, RH5304, `shared/initializer-layout.md`, `InitializerLayoutAnalysisUtilities` | no | — |
| #2052 | behavior-change (new rule or RH5304) | nested-initializer braces | RH5304 or a new rule (**registries** cond.) | **yes** (rule or widening) | R11 cond. |
| #1154 | behavior-change | RH5110 record struct | RH5110 analyzer+spec+page | no | R10 (RH5110 fix+spec), R21 (`RH5110.md`) |
| #1844 | behavior-change | the same as #1154 (duplicate) | as #1154 | **yes** (A/B) | as #1154 |
| #1156 | behavior-change | RH5103: the predecessor's last line, top level | RH5103 analyzer+spec, `formatter/line-breaks-statements.md` FMT-BREAK-006 | no | R10 (RH5103 fix+spec), R17 (RH5103 fix), R1, R15, R21 (`line-breaks-statements.md`) |
| #1445 | behavior-change | attribute placement follows the declaration | `shared/attribute-targets.md` SHARED-ATTR-002/003/013/014, RH5502–RH5531 specs+fixes, `TargetAttributePlacementCodeFixProviderBase` | no | R10 (`attribute-targets.md`, `TargetAttributePlacementCodeFixProviderBase`) |
| #1033 | behavior-change | the attribute-fix missing-brace guard | `TargetAttributePlacementCodeFixProviderBase`, `attribute-targets.md` SHARED-ATTR-012 | no | R10 (same two files) |
| #2449 | behavior-change | query expression layout | `formatter/line-breaks.md` FMT-BREAK-077/088, `line-breaks-joins.md` FMT-BREAK-048, `indentation.md` (clauses under `from`), the line-break phase | **yes** (several) | R1 (`indentation.md`) |
| #2145 | behavior-change (new rule) | one switch-expression arm per line | new RH5xxx, `RH5206.md` non-goal, **registries** | no | R11 |
| #2144 | behavior-change (new rule) | argument list `)` on the last argument's line | new RH5xxx, `RH5106.md` non-goal, RH5106 title (`.resx`), **registries** | **yes** (RH5106 rename) | R11 |
| #1827 | behavior-change (new rule) | argument list `(` on the code's line | new RH5xxx, `RH5105.md` non-goal, **registries** | **yes** (is the rule wanted) | R11 |
| #1739 | behavior-change (new rule) | argument list commas end their line | new RH5xxx, `RH5107.md` non-goal, **registries** | no (decided) | R11 |
| #2001 | behavior-change (new rule) | array initializer braces | new RH5xxx, `RH5303.md`/`RH5305.md` non-goals, **registries** | no (decided) | R11 |
| #1930 | behavior-change (new rule) | `and`/`or` combinator does not end a line | new RH5xxx, `RH5302.md` non-goal, **registries** | **yes** (is the rule wanted) | R11 |
| #1988 | behavior-change (new rule or RH5205) | anonymous method block under `delegate` | new rule or RH5205, **registries** cond. | no (output decided) | R11 |
| #2233 | behavior-change (new rule + widening) | embedded statement on its header's line; `if`/`else if` blocks | new RH5xxx, RH5403, RH5405–RH5407, **registries** | **yes** (per-item widening, open points) | R11 |
| #2252 | behavior-change | RH5114 / new rule for extern alias | RH5114 (or a new rule, **registries** cond.), `formatter/using-directives.md` | **yes** | R11 cond. |
| #2251 | behavior-change | RH5501/RH5503 behind a directive + formatter | RH5501, RH5503 analyzers+fixes+specs, the formatter's line start of a file attribute list | **yes** (formatter output) | — |
| #1560 | behavior-change (new rule) | switch label line sharing | new RH5xxx, `RH5103.md` non-goal, **registries** | cond. (`case 1: ;`) | R11, R10 (`RH5103.md`) |
| #2359 | behavior-change (new rules + widenings) | spacing rules for pairs the formatter decides | RH6001, RH6006, RH6007, new RH6xxx, **registries** | **yes** (per pair) | R11, R18 (RH6001 analyzer+spec+page) |
| #1159 | behavior-change (new rule) | attribute argument list layout | new RH51xx, `line-breaks-lists-expressions.md` FMT-BREAK-012 *Why*, **registries** | no (decided) | R11, R4, R21 (`line-breaks-lists-expressions.md`) |
| #2064 | behavior-change (new rule) | `;` behind a type's `}` | new RH5xxx/RH3xxx, RH5110/RH5404 interaction, **registries** | cond. (interaction) | R11, R10, R21 (`RH5110.md`) |
| #1637 | behavior-change (new rule) | wrapped constraints one per line | new RH5xxx, `RH5110.md` non-goal, **registries** | no | R11, R10, R21 (`RH5110.md`) |
| #1638 | behavior-change (new rule) | constraint colon spacing | new RH6xxx, `RH6021.md` non-goal, **registries** | no | R11 |

### Backlog

| Issue | Lane | Mechanism | File set (short) | OQ? | Conflicts with 1.10.0 |
|---|---|---|---|---|---|
| #2439 | tooling | timing-log test counts | `scripts/lib/timing.sh`, `tests/Reihitsu.Tooling.Test` timing tests, `scripts/README.md` (cond.) | no | — (R22 is `dotnet-env.sh`, not `timing.sh`) |
| #2254 | bug-fix | no elastic trivia in fix output, checked by its cause | `shared/code-fixes.md`, code-fix test bases (all fixes), `AttributeTargetUtilities`, RH3005 fix | no | R10, R17 (`code-fixes.md`; R10 RH3005 spec); **file set unknowable** (a by-cause check over every fix can fail any fix) |
| #2074 | bug-fix | one line-start check behind `*/` for members | `MemberLineStartRewriter`, `TokenGapUtilities`, `BlankLineCodeFixUtilities`, `line-breaks-declarations.md` FMT-BREAK-007, `comment-placement.md` SHARED-COMMENT-012 | **yes** (A/B) | R17 (`BlankLineCodeFixUtilities`), R4, R16, R21 (`comment-placement.md`) |
| #1864 | bug-fix | a token behind `*/` starts its line (SHARED-COMMENT-012) | the line-break rewriters (`LineBreakTriviaUtilities`, `ChainLineBreakRewriter`), `comment-placement.md`, `line-breaks-*.md` | **yes** (FMT-BREAK-037 A/B) | R4, R16, R21 (`comment-placement.md`, `line-breaks-lists-expressions.md`); logical with R21 (maintainer: settle together with #1572) |

## 2. Runs

| Run | Issues | Milestone | Predecessors (reason) |
|---|---|---|---|
| P1 | #1349 #1710 | 1.11.0 | — |
| P2 | #1294 | 1.11.0 | — |
| P3 | #1293 | 1.11.0 | — |
| P4 | #1711 | 1.11.0 | — |
| P5 | #1352 | 1.11.0 | — |
| P6 | #1292 | 1.11.0 | — |
| P7 | #1354 | 1.11.0 | — |
| P8 | #1265 | 1.11.0 | — |
| P9 | #1158 #1843 | 1.12.0 | — |
| P10 | #1155 #1649 | 1.12.0 | — |
| P11 | #1273 | 1.12.0 | — |
| P12 | #2120 #2124 | 1.12.0 | — (maintainer: one run) |
| P13 | #2439 | Backlog | — |
| P14 | #1709 | 1.11.0 | P3 (RH8107 analyzer+spec), P6 (RH8202 analyzer+spec) |
| P15 | #1448 | 1.11.0 | P6 (`element-documentation.md`) |
| P16 | #1091 | 1.11.0 | P1 (RH8306), P2 (RH8203), P3/P14 (RH8107: its case-insensitive wording is retired here), P4 (RH8101/RH8105/RH8108; logical: #1711 per part vs #1091's #1130 Q1 merged parts), P5 (RH8309), P6/P15 (`element-documentation.md`), R13 (RH8305 tests and spec) |
| P17 | #1449 | 1.11.0 | P16 (`element-documentation.md` SHARED-DOC-010…013; the issue asks for both change docs to be coordinated) |
| P18 | #1092 | 1.11.0 | P17 (`element-documentation.md` SHARED-DOC-002); logical P16 (comment: decide together with #1091 Q3a) |
| P19 | #1341 | 1.11.0 | P18 (`element-documentation.md` SHARED-DOC-004), P5 (RH8309), P16 (RH8305), R1 (logical predicate, Core `DocumentationCommentUtilities`), R10 (`DocumentationCommentCodeFixUtilities`), R12 (RH8303), R13 (RH8305/RH8307 tests, `RH8307.md`) |
| P20 | #1444 | 1.11.0 | P7 (RH7302 analyzer+spec), R18 (RH6005), R11 (RH6021 spec), R10 (logical: the RH5601 gate) |
| P21 | #1083 | 1.11.0 | P20 (`RH5601.md`), R14 and R20 (`cleanup.md`, `CleanupPhase`), R10 (logical) |
| P22 | #1585 | 1.11.0 | R6, R20, R21 (`pipeline.md`) |
| P23 | #1355 | 1.11.0 | R20 (`documentation-comments.md`, `DocCommentElementNormalizer`; transitively R1, R13) |
| P24 | #2135 | 1.12.0 | P11 (RH5308 analyzer+fix+spec; the maintainer wants it as its own run) |
| P25 | #1650 | 1.12.0 | R10 (`ConstructPartsCodeFixUtilities`) |
| P26 | #1157 | 1.12.0 | R1 (RH5204 tests) |
| P27 | #1272 | 1.12.0 | R1, R12 (the RH5306 fix output for `///` depends on FMT-BLANK-011/012) |
| P28 | #1154 #1844 | 1.12.0 | R10 (RH5110 fix+spec), R21 (`RH5110.md`) |
| P29 | #1445 | 1.12.0 | R10 (`attribute-targets.md`, `TargetAttributePlacementCodeFixProviderBase`) |
| P30 | #1033 | 1.12.0 | P29 (the same two files) |
| P31 | #2449 | 1.12.0 | R1 (`indentation.md`) |
| P32 | #1156 | 1.12.0 | R10 (`RH5103.md`), R17 (RH5103 fix), R1, R15, R21 (`line-breaks-statements.md`), P43 (`RH5103.md`) |
| P33 | #1864 #2074 | Backlog | R21 (`comment-placement.md`, `line-breaks-lists-expressions.md`; logical: the #1572 wording), R17 (`BlankLineCodeFixUtilities`), transitively R4, R16 |
| P34 | #1356 | 1.11.0 | R11 (registries) |
| P35 | #2145 #2144 | 1.12.0 | P34 (registries), P25 (`RH5106.md`; the RH5106 title) — maintainer: one run |
| P36 | #1827 #1739 | 1.12.0 | P35 (registries), P25 (`RH5107.md` non-goal) |
| P37 | #2001 | 1.12.0 | P36 (registries), P27 (`RH5305.md` non-goal) |
| P38 | #1271 #2052 | 1.12.0 | P37 (registries if #2052 becomes a new rule; initializer family, `RH5303.md`) — maintainer: one run |
| P39 | #1930 | 1.12.0 | P38 (registries), P11 (`RH5302.md` non-goal) |
| P40 | #1988 | 1.12.0 | P39 (registries cond.) |
| P41 | #2233 | 1.12.0 | P40 (registries) |
| P42 | #2252 #2251 | 1.12.0 | P41 (registries cond.) — maintainer: one run |
| P43 | #1560 | 1.12.0 | P42 (registries), R10 (`RH5103.md`) |
| P44 | #2359 | 1.12.0 | P43 (registries), R18 (RH6001), R11 (`horizontal-spacing.md`) |
| P45 | #1712 | 1.11.0 | P44 (registries cond.), R13 (`RH8307.md`), P19 (RH8307 analyzer+spec) |
| P46 | #1159 | 1.12.0 | P45 (registries), R4, R21 (`line-breaks-lists-expressions.md` FMT-BREAK-012) |
| P47 | #2064 | 1.12.0 | P46 (registries), P28 and R10/R21 (`RH5110.md`) |
| P48 | #1637 #1638 | 1.12.0 | P47 (registries), P28 (`RH5110.md`), P20 (`RH6021.md`) |
| P49 | #2254 | Backlog | **alone, last**: unknowable file set over every code fix; R10, R17 (`code-fixes.md`), P29, P30 (attribute merge), P33; maintainer: after the `code-fixes.md` runs |

Pairwise check: no two runs of the start-now set share a file except `sdd/specs/requirement-ids.txt` and their own change docs, and none shares a file with an open 1.10.0 run.

## 3. Start-now set (13 runs)

- P1 `/squad #1349 #1710` (1.11.0)
- P2 `/squad #1294` (1.11.0)
- P3 `/squad #1293` (1.11.0)
- P4 `/squad #1711` (1.11.0)
- P5 `/squad #1352` (1.11.0)
- P6 `/squad #1292` (1.11.0)
- P7 `/squad #1354` (1.11.0)
- P8 `/squad #1265` (1.11.0)
- P9 `/squad #1158 #1843` (1.12.0)
- P10 `/squad #1155 #1649` (1.12.0)
- P11 `/squad #1273` (1.12.0)
- P12 `/squad #2120 #2124` (1.12.0)
- P13 `/squad #2439` (Backlog)

To check at the claim: P9 and P1–P6 edit no helper that R10 holds (`ConstructPartsCodeFixUtilities`, `DocumentationCommentCodeFixUtilities`). Their fixes only call it. P7 and P8 both use `RegionDirectiveUtilities`, and only P8 is expected to edit it.

## 4. Waves and the longest chain

A run starts when its own predecessors merge. The waves give the earliest depth.

- **Wave 2, after start-now runs only:** P14 #1709 (P3, P6) · P15 #1448 (P6) · P24 #2135 (P11).
- **Ready when an open 1.10.0 run merges:** P25 #1650 (R10) · P29 #1445 (R10) · P26 #1157 (R1) · P31 #2449 (R1) · P27 #1272 (R1, R12) · P34 #1356 (R11, head of the registry chain) · P23 #1355 (R20) · P22 #1585 (R6, R20, R21) · P28 #1154 #1844 (R10, R21) · P33 #1864 #2074 (R17, R21).
- **Wave 3:** P16 #1091 (P1–P6, P14, P15, R13) · P30 #1033 (P29) · P20 #1444 (P7, R10, R11, R18).
- **Wave 4+:** P17 #1449 → P18 #1092 → P19 #1341 (the doc chain on `element-documentation.md`) · P21 #1083 (after P20, R14, R20).
- **Registry chain (strictly serial, one new-rule run at a time):** R11 → P34 #1356 → P35 #2145 #2144 → P36 #1827 #1739 → P37 #2001 → P38 #1271 #2052 → P39 #1930 → P40 #1988 → P41 #2233 → P42 #2252 #2251 → P43 #1560 → P44 #2359 → P45 #1712 → P46 #1159 → P47 #2064 → P48 #1637 #1638; then P32 #1156 hangs off P43.
- **Alone, last:** P49 #2254.

**Longest chain: 16 runs plus P49:** R11 → P34 → … → P48 → P49. This is the registry chain. It is ordered so that runs with no other waiting predecessor come first and those that wait on R10/R21/R13 come last. Second longest, the documentation chain: P6 → P14 → P16 → P17 → P18 → P19 (6 runs). Third, the region/tab chain: P7 → P20 → P21 (3 runs, held up by R18 and R20 in 1.10.0).

The registry chain is the bottleneck. In 22 hours it cannot finish (one run ≈ 1.5–3 h by the latest notes). Start P34 the moment R11 merges, and keep P35–P38 next, because their other predecessors (P25, P27) clear early.

## 5. Notes

### Hot files

- **Registries:** R11 plus 15 P runs (P34–P48). It is the longest serial chain by far. #1988, #2052, #2252 and #1712 enter it only conditionally: a widening answer takes them out of the chain.
- **`sdd/specs/shared/element-documentation.md`:** #1292, #1448, #1091, #1449, #1092, #1341. The order is serial: P6 → P15 → P16 → P17 → P18 → P19.
- **`RH5110.md`:** #1154/#1844, #2064, #1637, plus R10 and R21. Everything there waits for R21, the last 1.10.0 run.
- **`RH5103.md` / RH5103 fix:** #1156, #1560 (non-goal), plus R10 and R17; #2233 possibly (check at the claim).
- **`attribute-targets.md` + `TargetAttributePlacementCodeFixProviderBase`:** #1445, #1033, #2254, plus R10.
- **`ConstructPartsCodeFixUtilities`** (R10): #1650 edits `GetParameterParts`. #1158, #1272 and #1271 use it; check at the claim.
- **RH8306:** #1349, #1710, #1091, #1449. **RH8107:** #1293, #1709, #1091. **RH8309:** #1352, #1091, #1341. **RH8305:** #1091, #1341, R13.
- **`RH5601.md`:** #1444, #1083. Both also bear on R10's RH5601 tab gate. **RH7302:** #1354, #1444.
- **`RH5106.md`/`RH5107.md`:** #1650, #2144 (non-goal + title), #1739 (non-goal). **`RH5305.md`:** #1272, #2001. **`RH5302.md`/`RH5308.md`:** #1273, #2135, #1930.
- **`pipeline.md`:** #1585 waits for R6, R20, R21. **`cleanup.md`:** #1083 waits for R14, R20. **`documentation-comments.md`:** #1355 waits for R1 → R13 → R20.

### Duplicates and overlaps (no verdicts)

- #1844 duplicates #1154 (RH5110 record struct). Both still hold on `main`: `RH5110-001` names no record struct. They are run together as P28.
- #1843 is contained in #1158 (RH5108 for class and struct primary constructors). `RH5108-001` still names only record and record struct. Run together as P9.
- #1092 and #1091 Q3a: the comments say to decide them together. #1448 was split from #1092. An alternative to P16 → P18 is one run `#1091 #1092`, which saves one serial step but makes P16 heavier.
- #1711 vs #1091 (#1130 Q1): #1711 says each part of a partial member is judged by its own comment (SHARED-DIAG-004). #1091 says the parts are merged as the compiler merges them and nothing is reported when the merged documentation has a summary. These directions may contradict each other, so P4 runs before P16 and the P16 lead should check it.
- #1349 and #1710 decide the RH8306 report set from two sides (indexers, partial parts). They are grouped into one rule as P1.
- #1355, #1356 and #1091 Q5: all about case-sensitive doc tags (formatter, new rule, analyzer verdict).
- #1354 and #1444 (RH7302); #1444 and #1083 (RH5601). #1444's RH6021 part touches #1638's `RH6021.md` non-goal.
- #2052 overlaps #1271 (`Inner = { … }`). The maintainer wants one run, and the run settles the overlap. #2001 belongs to the same initializer family.
- #2144, #1827 and #1739 are all argument-list counterparts (`)`, `(`, commas). The maintainer fixed `#2144 #2145` as one run. The other two are paired as P36.
- The old 1.10.0 triage grouping `#1739 #1159 #1637 #1638 #1560 #1827 #1930 #1988 #2001` (9 issues, in the comments on #2001 and #1988) exceeds the three-issue limit in `squad/several-issues.md`. This plan splits it.
- #1827 vs the chain rule from #892 (closed): whichever rule is built second states which one reports a chain member's `(`.
- #2074, #1864 and R21 (#1572) all decide SHARED-COMMENT-012. The maintainer: settle #1864 and #1572 together, so P33 waits for R21. #1864 also names the RH5302/RH5308 fixes (P11, P24) making no progress on the formatter's output.
- #2233 has an open point: #2412 (vNext, open) would brace those bodies.
- #2359: the triage comment says it runs after #2357 and #2358, both closed.

### Premise looks met on `main` (note only)

- #1033: `TargetAttributePlacementCodeFixProviderBase.HasUnusableEnclosingScope` (the issue's `HasIncompleteEnclosingScope` was renamed) already says that "a missing brace of the list's own declaration, whose braces follow the list, … withhold[s] nothing". SHARED-ATTR-012 is worded "braces that enclose the attribute list". The intake check should run `[A] class C⏎{`.
- #1650: per the issue's own comment, FMT-BREAK-058 now joins the issue's main input. The question still applies, but to fewer inputs.
- #1448: SHARED-DOC-002 currently excludes "a static constructor declared in an interface" from coverage. The input is not specified rather than met.
- Checked and not met: #1355 (`DocCommentElementNormalizer` still uses `OrdinalIgnoreCase`), #1354 (FMT-REGION-001 still capitalizes), #2145 (the RH5206 non-goal still lists arms that share a line), #1444 (RH5601-001 still excludes later `///` lines), #1649 (the RH5111 non-goal still lists compound assignments), #1650 (the RH5106/RH5107 non-goals still list indexers).

### OQ issues

Output questions on the issue: #1710, #1709, #1712, #1585, #1843, #1844, #1649, #1650, #2135, #2120, #2124, #2052, #2144, #1827, #1930, #2233, #2252, #2251, #2359, #2449, #1864, #2074. Conditional: #1091, #1449, #1355, #1356, #1265, #1560, #2064.
