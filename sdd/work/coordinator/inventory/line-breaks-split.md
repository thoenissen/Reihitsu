# Splitting `formatter/line-breaks.md`: what the line-break chain really shares

Checked 2026-12-12 against `origin/main` (spec: 9,348 lines, 64 requirements FMT-BREAK-001 to -064). Issues are read with their comments; decisions are the 1.9.0 question round (2026-12-11) and the triage comments.

**Bottom line.** The chain is not held together by the spec file alone. Two groups of runs also share production code: the **join** runs share `JoinedGap` / `JoinedGapUtilities` / `ContinuationJoinRewriter` and the precheck's joined-gap check, and the **attribute/accessor** runs share `AccessorListLayout` / `AttributeTargetFormattingRewriter`. These groups stay serial whatever the spec looks like. The three wrap-engine runs share one new engine and stay serial too. Only #2178, #2232→#2250, #2234, and #2117 #2118 come off the critical path. Gain: 4 to 6 serial steps out of 17. That is moderate, not large.

#2180 is **closed**. #2246 shipped it as FMT-BREAK-064, so the chain still holds 17 runs.

## 1. Runs, spec areas, code

Spec areas use the split in section 2: core, stmt, decl, attr, list, join.

| Run | `line-breaks.md` IDs (area) | Code (`Pipeline/…`) | Other shared files |
|---|---|---|---|
| ~~#2180~~ | 064 (decl), done | — | — |
| #2122 | 056 (join) guard deleted, 024 (attr) qualifier deleted | `Precheck/PrecheckPhase*.cs`, `Core/Utilities/JoinedGapUtilities` (DeclarationTypeName gap), `LineBreaks/Utilities/AccessorListLayout` | `unsupported-syntax.md` (new FMT-UNSUP), `AGENTS.md` phase table, CLI tests |
| #2136 | 024, 025 (attr) | `PrecheckPhase`, `AccessorListLayout` (guard deleted) | `unsupported-syntax.md`, `AGENTS.md`. Same precheck and spec as #2122, so it is serial by triage |
| #1552 #2059 | 024, 032 (attr) | `AccessorListLayout`, `PropertyLayoutLineBreakRewriter`, `DeclarationBraceLineBreakRewriter` (uses the layout), accessor path of `AttributeTargetFormattingRewriter` | — |
| #1549 #2237 | 027, 015 (attr, list); under A also 013, 014 (list) | `AttributeTargetFormattingRewriter`, `LineBreakListRewriter` (FMT-BREAK-027 lambda break) | `structural-transforms.md` (split fix), RH5513, RH5527, RH5528 specs, fixes, and pages (under A), `indentation.md` (only under B) |
| #2234 | 022, 014 (list) | `LineBreakInitializerRewriter` | regression tests. **Logical:** after #1549 #2237, whose answer may remove its input |
| #1557 #1131 | 027 text and `Uses` (attr); no code | — | `structural-transforms.md` (FMT-STRUCT-028/029). **Logical:** #1131 Q2 is the lambda question #1549 answers |
| #2063 | 027 (attr) | `AttributeTargetFormattingRewriter` | RH5530 spec, analyzer, fix (option B) |
| #2117 #2118 | 056, 057, 041 (join) | `ContinuationJoinRewriter`, `JoinedGap`, `JoinedGapUtilities`, `PrecheckPhase.JoinedGap` | possibly the `AGENTS.md` LineBreakPhase row |
| #2178 | 007 and the non-goal "enum member lists" (decl) | `MemberLineStartRewriter` / `DeclarationBraceLineBreakRewriter` (enum list); keep it out of `LineBreakListRewriter` | change doc |
| #2103 #2104 #2108 | 051, 009, plus new join IDs (join) | `JoinedGap`, `JoinedGapUtilities`, `ContinuationJoinRewriter`, `DeclarationSemicolonLineBreakRewriter` (#2108), precheck gap check | none (the tight `..` is R3's spacing) |
| #2097 #2105 #2106 | 041, 048, 052/054 neighbours, plus new join IDs (join) | `JoinedGap`, `JoinedGapUtilities`, `ContinuationJoinRewriter`, precheck | — |
| #2098 #2172 #1550 | 026, 027 (attr) and 056 / `ref` join (join) | `PropertyLayoutLineBreakRewriter` (arrow), `AttributeTargetFormattingRewriter` (`]`), `JoinedGapUtilities` (`ref`) | `indentation.md`, `structural-transforms.md` (FMT-STRUCT-025). Needs R4 |
| #2232 | 002, 004, 006 (stmt) | `LineBreakBlockRewriter`, `BracePlacer` | `indentation.md`, `pipeline.md` (FMT-PIPE-036), `statement-braces.md` (SHARED-BRACE-002), RH5204, RH5403, RH5405–RH5407, `StatementBracesCodeFixProviderBase` |
| #2250 | 006 and the non-goal "unbraced embedded statements" (stmt) | `LineBreakBlockRewriter` | `indentation.md`, `horizontal-spacing.md` (c). **Logical:** generalizes #2232 |
| #2228 | 011, 012, 019, the non-goal "wrap because a line is long" (list) | new wrap engine, `LineBreakListRewriter`, `ChainLineBreakRewriter` | `fluent-chain-layout.md` (SHARED-CHAIN-002), `indentation.md`, `configured-limits.md` (read). Needs R6 |
| #2229 | 017, 018 (list) | engine, `BinaryOperatorLineBreakRewriter`, `TernaryLineBreakRewriter`, `PatternLineStartUtilities` | `indentation.md` (read) |
| #2230 | 021, 022, 046, 038 and the tuple non-goal (list) | engine, `LineBreakInitializerRewriter`, `ArrayInitializerBraceLineBreakRewriter` | — |

Test files. The runs mostly add new test classes under `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/`. Requirement tags name IDs, not files. Shared test files occur only inside a group: the accessor-list and attribute tests, and the join tests. So the tests are not a binding constraint.

One file-level detail makes the single spec worse than the code. These runs all edit the **same lines**:

- the header's `Uses` row (one line);
- the non-goal bullet "Unbraced embedded statements…, enum member lists, and tuple expressions…", which #2178, #2250, and #2230 each rewrite;
- the non-goal "Starting a wrap…", which #2228 rewrites.

So even unrelated runs conflict on rebase.

## 2. Proposed split (one prefix FMT-BREAK, IDs unchanged)

| File | IDs | Code owners | Lines (approx.) |
|---|---|---|---|
| `line-breaks.md` (kept: phase intro, cross-cutting rules, index of the parts) | 001, 029, 030, 031, 044, 063 | `LineBreakPhase`, `TokenGapNormalizer`, `BracePlacer`, `LineBreakDetection`, `LineBreakTriviaUtilities` | 700 |
| `line-breaks-statements.md` | 002–006, 008, 028, 033–036, 060 | `LineBreakBlockRewriter`, `LineBreakContainedBlockRewriter`, `SwitchCaseWhenLineBreakRewriter` | 1,150 |
| `line-breaks-declarations.md` | 007, 010, 023, 037, 042, 055, 064 | `MemberLineStartRewriter`, `DeclarationBraceLineBreakRewriter`, `GenericConstraintLineBreakRewriter` | 1,000 |
| `line-breaks-attributes-accessors.md` | 024, 025, 026, 027, 032 | `PropertyLayoutLineBreakRewriter`, `AccessorListLayout`, `AttributeTargetFormattingRewriter`, `AttributeTargetFormattingShared` | 410 |
| `line-breaks-lists-expressions.md` | 011–019, 021, 022, 038, 039, 040, 043, 046, 047, 058, 059, 061, 062 | `LineBreakListRewriter`, `ListElementInteriorJoinRewriter`, `ListElementInteriorUtilities`, `LineBreakInitializerRewriter`, `LineBreakAssignmentRewriter`, `BinaryOperatorLineBreakRewriter`, `ChainLineBreakRewriter`, `TernaryLineBreakRewriter`, `PatternLineStartUtilities` | 4,650 |
| `line-breaks-joins.md` | 009, 020, 041, 045, 048–054, 056, 057 | `ContinuationJoinRewriter`, `JoinedGap`, `JoinedGapUtilities`, `AttachedPartLineStartRewriter`, `AttachedPartGapUtilities`, `DeclarationSemicolonLineBreakRewriter` | 1,450 |

The non-goals move with their area:

- enum members go to declarations;
- embedded statements go to statements;
- tuples and "wrap because long" go to lists and expressions;
- indentation, blank lines, and FMT-STRUCT stay in the core file.

## 3. Graph after the split

Hard edges come from shared code or shared non-`line-breaks` specs. Logical edges come from issue decisions.

- **Attribute/accessor chain (serial, shared code):** #2122 → #2136 → `#1552 #2059` → `#1549 #2237` → `#1557 #1131` → #2063.
  - #2122 → #2136: precheck and `unsupported-syntax.md`.
  - #2136 → L5: `AccessorListLayout`.
  - L5 → L6: `AttributeTargetFormattingRewriter`.
  - L6 → L7 → L8: logical, plus FMT-BREAK-027.
- **Join chain (serial, shared code):** #2122 → `#2117 #2118` → `#2103 #2104 #2108` → `#2097 #2105 #2106`. All of them edit `JoinedGap` and `JoinedGapUtilities`.
- **Join + attribute merge:** `#2098 #2172 #1550` waits for both chains: `AttributeTargetFormattingRewriter` with #2063, `JoinedGapUtilities` with R9, and R4.
- **Wrap engine (serial, one engine):** after R10 (the plan's "joins before wrapping") and R6, `#2228` → `#2229` → `#2230`.
- **Now off the path:**
  - #2234 after `#1549 #2237` (logical only), in parallel with L7 and L8;
  - #2178 has no edge, so it can start any time the milestone allows;
  - #2232 → #2250 (shared `LineBreakBlockRewriter`) has no edge to the others, but shares `indentation.md` with R10 and R7a. Schedule it while R8 and R9 run.
- **Critical path:** split → #2122 → #2136 → L5 → L6 → L7 → L8 → R10 → R7a → R7b → R7c = **11 steps** instead of 17. That saves **6**.
  - With a milestone barrier (1.9.0 only after the whole 1.8.0 chain) the path is 7 + 6 = 13, which saves **4**.
  - Optional: re-batch R10, moving #2172 to the attribute chain and #1550's `ref` join to the join chain. That takes L7 and L8 off R7a's path, which would then be split → #2122 → L9 → R8 → R9 → R10′ → R7a → R7b → R7c = 9 steps.

## 4. Cost and risk

- **Files touched:**
  - the 6 spec files (about 9.3k lines moved, every requirement section byte-identical);
  - the `sdd/specs/README.md` index, with 6 rows and code owners partitioned (SpecStructureTests: a type owns at most one spec);
  - `pipeline.md` line 36, linking the phase to the core file plus parts;
  - the `horizontal-spacing.md` link (stays valid, since `line-breaks.md` remains).
- **What does not change:** IDs and `requirement-ids.txt`. A tag names an ID, so tests' requirement tags stay as they are. The four change docs that name `line-breaks.md` in code spans are history and stay.
- **`Uses`:** recompute it per file. The check excludes the spec's own prefix (`SpecStructureTests.FindUsesProblems`), so FMT-BREAK cross-references between the parts need no `Uses` entries.
- **No anchors:** no anchors point into `line-breaks.md` (MarkdownLinkTests).
- **No change doc:** the split has no behavior change, so it needs no change doc (docs lane).
- **Risk:**
  - The split conflicts with every open line-breaks run. It must land when no line-breaks run is open, that is before #2122 starts.
  - Open issue texts still say "`line-breaks.md`". Leads find the part by ID.
  - The lists-and-expressions part is still 4.6k lines, but only the serial wrap runs edit it.
- **Cheaper alternative:** lock `line-breaks.md` by section rather than by file. The real textual collisions are the `Uses` row, the shared non-goal bullet, and the intro. Merging them on rebase is trivial, but the coordinator's file-level rule forbids it today.
