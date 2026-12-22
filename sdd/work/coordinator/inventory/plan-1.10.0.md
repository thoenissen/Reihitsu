# Plan 1.10.0 (milestone 18) — runs, waves, dependency graph

Read-only plan, written 2026-12-22 from `origin/main` at `709b14e0` and the 27 open issues with all comments. Base: `main` after the v1.9.0 tag (PRs #2431, #2433, #2434, #2437, #2438 and the repo-wide reformat #2429 merged). 22 runs, one blocked.

File sets name the file that *defines* each requirement (`### <ID>` heading), not the specs that only cite it. "OQ" = the issue carries an output question for the maintainer (`cond.` = only if the run finds that output must change).

## 1. Issues

| Issue | Lane | Mechanism | File set (short) | OQ? | Notes |
|---|---|---|---|---|---|
| #2291 | behavior-change | code-fix gate: no fix while an RH5601 tab is in the document | gate in `ReihitsuCodeFixProviderBase` (or one helper); tab withholding in `StatementBracesCodeFixProviderBase`, `TargetAttributePlacementCodeFixProviderBase`, `ConstructPartsCodeFixUtilities`, `TrailingCommaCodeFixHelper`, `DocumentationCommentCodeFixUtilities`, RH3004/RH3201/RH5011/RH5103/RH5104/RH5110/RH5202/RH7004 fixes, Core `SyntaxIndentationUtilities`, `RawStringLiteralUtilities`; specs `shared/code-fixes.md`, `shared/statement-blank-lines.md` (SHARED-STMT-007), `attribute-targets.md`, `ordering-move-safety.md`, `statement-braces.md`, `whitespace-removal-fixes.md`, analyzer RH3004/RH3005/RH5011/RH5103/RH5110/RH5202/RH7004; change doc; their fix tests | no | widest file set of the milestone; maintainer: own run before #2290 |
| #2290 | behavior-change | code-fix gate: no fix where a comment RH5104 reports shares a line with code | gate helper next to #2291's; comment cases in `StatementShouldBePrecededByABlankLineCodeFixProviderBase`, `BlankLineCodeFixUtilities`, `CommentSafeSpanReplacementCodeFixProviderBase`, RH5001–RH5019/RH5021/RH5029/RH3208/RH5103/RH5011 fixes; `code-fixes.md`, `statement-blank-lines.md`, those analyzer specs; change doc | **yes** (scope A lines / B document) | under B the file set widens to every fix with a comment case (incl. `whitespace-removal-fixes.md`, `operator-spacing.md`) |
| #2340 | tooling | build toolchain | `Directory.Build.props`, `scripts/lib/dotnet-env.sh`, `.github/workflows/{SonarCloud,deploy-pages,release}.yml`, contributor docs | no | **blocked** until a stable SDK ships Roslyn 5.13 |
| #962 | behavior-change (bug label, reclassified extension, OQ) | which documentation comment is relocated (FMT-DOC-001 predicate) | `formatter/documentation-comments.md` FMT-DOC-001/003, `formatter/blank-lines.md` FMT-BLANK-012, `DocumentationCommentFormattingPhase`, Core `DocumentationCommentUtilities.DocumentsFollowingCode`, `BlankLineTriviaBoundaryRewriter.IsInlineDocumentation`; formatter regression tests | **yes** (reading A/B, B recommended) | `DocumentsFollowingCode` is also read by `Analyzer/Core/DocumentationAnalysisUtilities` (SHARED-DOC-004): a change there widens to analyzers unless the formatter gets its own predicate |
| #1533 | behavior-change | same predicate, delimited form (`IsMovableDelimitedDocumentation`) | `documentation-comments.md` FMT-DOC-001, `formatter/indentation.md` FMT-INDENT-006, `formatter/line-breaks-statements.md` FMT-BREAK-003, `DocumentationCommentFormattingPhase`; tests `ReihitsuFormatterNodeBlankLineTests`, `InlineDocumentationCommentIndentationTests`, `LineStartIndentationTests`, RH5204 tests | **yes** (A/C, C recommended) | remaining part only: behind `{` and behind an earlier comment (switch-label part done) |
| #2111 | behavior-change (bug label, OQ) | same predicate: `/** */` inside a query expression | as #962 + one regression test | **yes** | an instance of #962 reading B; triage: after #1533's run |
| #1077 | bug-fix (no change doc, maintainer) | a non-documenting `/** */` is an ordinary comment for spacing | analyzers+specs RH6001, RH6005, RH6009, RH6011, RH6023, RH6024 (+ `OperatorSpacingCodeFixProviderBase` for RH6023/24 fix output), rule pages; `formatter/horizontal-spacing.md` FMT-SPACE-014, `SpacingPolicy`; tests | no | its formatter *relocation* instances (`List /** c */ <int>`, `new int[]/** y */{`, `case/** d */"x"`, `class C:/** x */B`) are #962's predicate; folds in #957 part 2 (`int _a  /** x */;`) |
| #1078 | behavior-change | spacing rules ignore a gap that touches a comment | analyzers+specs+rule pages RH6003, RH6006, RH6007, RH6011, RH6012, RH6013–RH6022 (RH6021 incl.), `shared/whitespace-removal-fixes.md` SHARED-WS-002, `shared/token-gap-fixes.md` SHARED-GAP-001; change doc | no | analyzer only; the missing-space gap goes to #1160 |
| #1160 | behavior-change (new rule) | a comment does not touch code: new RH60xx rule + formatter inserts the space | new analyzer + fix + `sdd/specs/analyzer/RH60xx.md` + `documentation/rules/RH60xx.md`; registries `AnalyzerResources.resx`/`Designer.cs`, `CodeFixResources.resx`, package `README.MD`, spec index `sdd/specs/README.md`; `horizontal-spacing.md` FMT-SPACE-013, `SpacingPolicy`/`HorizontalSpacingRewriter`; change doc | no (decided) | only run of 1.10.0 that touches registry files; must land with or after #1078 |
| #2040 | behavior-change | space behind a delimited comment that follows `(` (FMT-SPACE-013) | `horizontal-spacing.md` FMT-SPACE-013, `HorizontalSpacingPhase`, `SpacingPolicy`; formatter tests | **yes** (A/B, B recommended) | #1160's decided output (one space on each side of a comment) already implies reading B |
| #1556 | behavior-change (bug label, behavior question) | same gap, in front of a parameter's attribute list | as #2040 | **yes** (no requirement found) | triage: one run with #2040 |
| #1097 | behavior-change | exemption table of the region comment rules: chain anchor, `is`/`as` | `shared/comment-placement.md` SHARED-COMMENT-004/007/008/009, `Analyzer/Core/CommentPositionUtilities`, `CommentRegionAnalyzerBase`, RH5035/38/39/43/44/46/47/49 analyzers+specs; change doc | no | flips two pinned tests |
| #1098 | behavior-change | same exemption table: a construct owns only what is inside its braces/arms | `comment-placement.md` SHARED-COMMENT-004/006, same analyzers/base/helper and specs; `formatter/line-breaks-lists-expressions.md` FMT-BREAK-015 + the line-break list-element join; change doc | no | the formatter join reads the same table |
| #960 | behavior-change (triage: extension) | whitespace at the end of a directive line (no message text) | `formatter/cleanup.md` FMT-CLEAN-001/003 + the non-goal paragraph, `CleanupPhase` (`NormalizeDirectiveTriviaTabs`); tests | no | |
| #1579 | behavior-change | whitespace behind a directive's message text | `cleanup.md`, `CleanupPhase` | cond. (only if narrower scope) | same non-goal paragraph as #960 |
| #1082 | behavior-change | a file ending in a directive/`///` ends without a line break | `cleanup.md` FMT-CLEAN-005/007, `CleanupPhase.RemoveTrailingEndOfLineTrivia`, `analyzer/RH5603.md` (clarification); tests | cond. (the "left unchanged" clause, whitespace-only last line A/B) | carries #1720's `///` case |
| #959 | behavior-change | line ends inside comments and disabled text | `formatter/pipeline.md` FMT-PIPE-002/007, `cleanup.md` FMT-CLEAN-001/004, `documentation-comments.md` FMT-DOC-006/008/011, `formatter/line-endings.md` FMT-EOL-001/004, `CleanupPhase`, `DocCommentElementNormalizer`, `LineEndingNormalizationPhase`, `formatter-architecture.md` ownership rows; RH8305 regression test | no | three ownerships; issue allows splitting PRs after the change doc |
| #961 | behavior-change (triage: extension) | XML element normalization of `///` | `documentation-comments.md` FMT-DOC-008/009/010, `DocCommentElementNormalizer`; RH8305/RH8307 fix tests (they delegate to the formatter), maybe `analyzer/RH8307.md` | no | |
| #2107 | behavior-change | comment behind an expression body's `;` after the block conversion | `formatter/structural-transforms.md` FMT-STRUCT-006, `formatter/pipeline.md` FMT-PIPE-013, expression-body structural transform; RH3202/RH3203 fix tests (delegate) | **yes** (A/B) | |
| #1148 | behavior-change | scope of FMT-BLANK-011 (blank line before a line-leading comment) | `blank-lines.md` FMT-BLANK-011, `BlankLineTriviaBoundaryRewriter`, `BraceBlankLinePolicy`, Core `SyntaxTriviaUtilities` (RH5020/RH8303 owner), RH5020 and RH8303 analyzers+specs; change doc | no | many inputs in comments (`?`, `=`, chain link, `}`/`else`, attribute list) |
| #2363 | behavior-change | blank line next to a non-conditional directive directly above code (FMT-BLANK-026) | `blank-lines.md` FMT-BLANK-026, `BlankLineEditor`, `BlankLineMemberSpacingRewriter`; tests for four gaps | **yes** (A/B/C) | |
| #1080 | bug-fix | RH5022 with a trailing comment on `{` | RH5022 analyzer (+fix), `analyzer/RH5022.md`; tests | no | RH5022 uses SHARED-WS-001 (`whitespace-removal-fixes.md`); the run should not need to edit it |
| #1280 | behavior-change | RH3201 paragraph rule: comment kinds alike, trailing empty comment | RH3201 analyzer + fix, `analyzer/RH3201.md`, rule page; tests | no | RH3201-001 on `main` still reports `int _b; //` — goal not met |
| #1433 | behavior-change | RH5104 report set (`///` tails, after interpolated raw strings) | RH5104 analyzer + fix, `analyzer/RH5104.md` RH5104-001/002, Core `FormattingTextAnalysisUtilities.GetStringLineIndices`; change doc | no | Q6 superseded; blocker #951 closed; RH5204 must not change |
| #1563 | tests | FMT-BREAK-008: comment between a switch label and a section's `{` | `line-breaks-statements.md` FMT-BREAK-008; formatter tests | cond. (only if the move is preferred) | |
| #1661 | tests (issue says docs; Done-when requires a test) | SHARED-COMMENT-001: `/***` decided as the compiler parses it | `comment-placement.md` SHARED-COMMENT-001, maybe `structural-transforms.md` FMT-STRUCT-030, `CommentPositionUtilities` tests | cond. (which reading) | |
| #1572 | tests | SHARED-COMMENT-012 stated once, construct specs point at it | `comment-placement.md` SHARED-COMMENT-012 + every construct spec that restates it (`blank-lines.md`, `line-breaks-*.md`, `pipeline.md`, `shared/fluent-chain-layout.md`, RH5110/RH5201/RH5203 specs, …); tagged tests per construct | cond. (a construct whose output would change) | file set spans nearly every formatter spec |

## 2. Runs

| Run | Issues | Lane | Predecessors (reason) |
|---|---|---|---|
| R1 | #962 #1533 #2111 | behavior-change | — |
| R2 | #1078 | behavior-change | — |
| R3 | #2040 #1556 | behavior-change | — |
| R4 | #1097 #1098 | behavior-change | — |
| R5 | #960 #1579 | behavior-change | — |
| R6 | #2107 | behavior-change | — |
| R7 | #1433 | behavior-change | — |
| R8 | #1280 | behavior-change | — |
| R9 | #1080 | bug-fix | — |
| R10 | #2291 | behavior-change | R2 (`shared/whitespace-removal-fixes.md`: SHARED-WS-002 vs. its tab sentence), R7 (RH5104 fix + `RH5104.md`), R8 (`RH3201CommentsMustContainTextCodeFixProvider` + tests) |
| R11 | #1160 | behavior-change | R2 (logical: lands with or after #1078, which hands it the comment gap; RH6021 spec), R3 (`horizontal-spacing.md` FMT-SPACE-013, `SpacingPolicy`) |
| R12 | #1148 | behavior-change | R1 (`blank-lines.md` FMT-BLANK-012/011, `BlankLineTriviaBoundaryRewriter`; logical: its `/** c */` list inputs depend on FMT-DOC-001's reading) |
| R13 | #961 | behavior-change | R1 (`documentation-comments.md`) |
| R14 | #1082 | behavior-change | R5 (`cleanup.md`, `CleanupPhase`) |
| R15 | #1563 | tests | R1 (`line-breaks-statements.md` FMT-BREAK-003/008; logical: `case 1: /** d */ {` follows the relocation decision) |
| R16 | #1661 | tests | R4 (`comment-placement.md`, `CommentPositionUtilities`), R6 (`structural-transforms.md`, FMT-STRUCT-030) |
| R17 | #2290 | behavior-change | R10 (maintainer order; `code-fixes.md`, `statement-blank-lines.md`, RH5011/RH5103 fixes), R7 (logical: the gate is "a comment RH5104 reports"; RH5104 detection), R11 (logical: #1160's new fix corrects exactly a comment that shares a line with code — the gate must exempt it, like RH5104's own fix) |
| R18 | #1077 | bug-fix | R1 (logical: "documents nothing" is R1's predicate; its relocation instances become R1's tests), R2 (RH6011 analyzer, spec, rule page), R11 (`horizontal-spacing.md`, `SpacingPolicy`; logical: #1160's comment kinds include a non-documenting `/** */`) |
| R19 | #2363 | behavior-change | R1 and R12 (`blank-lines.md`; `BlankLineEditor`) |
| R20 | #959 | behavior-change | R13 (`documentation-comments.md`, `DocCommentElementNormalizer`), R14 (`cleanup.md`, `CleanupPhase`), R6 (`pipeline.md`) |
| R21 | #1572 | tests | R16 (`comment-placement.md`), R19 (`blank-lines.md`), R15 (`line-breaks-statements.md`), R20 (`pipeline.md`); transitively R1, R4, R6, R12 |
| R22 | #2340 | tooling | blocked: external (stable .NET SDK with Roslyn 5.13); no file overlap with any 1.10.0 run |

Pairwise check: within each wave below, no two runs share a file except `sdd/specs/requirement-ids.txt` (and each run's own change doc).

## 3. Waves

- **Wave 1 — start at the v1.9.0 tag (9 runs):** R1 `/squad #962 #1533 #2111`, R2 `/squad #1078`, R3 `/squad #2040 #1556`, R4 `/squad #1097 #1098`, R5 `/squad #960 #1579`, R6 `/squad #2107`, R7 `/squad #1433`, R8 `/squad #1280`, R9 `/squad #1080`.
- **Wave 2 (7 runs):** R10 #2291 after R2+R7+R8 · R11 #1160 after R2+R3 · R12 #1148 after R1 · R13 #961 after R1 · R14 #1082 after R5 · R15 #1563 after R1 · R16 #1661 after R4+R6.
- **Wave 3 (4 runs):** R17 #2290 after R10+R7+R11 · R18 #1077 after R1+R2+R11 · R19 #2363 after R1+R12 · R20 #959 after R13+R14+R6.
- **Wave 4 (1 run):** R21 #1572 after R15+R16+R19+R20.
- **Blocked:** R22 #2340 (starts whenever the SDK ships; parallel to anything).

A run starts as soon as its own predecessors merge; the waves are the earliest depth, not batches.

**Critical path: 4 runs**, e.g. R1 → R12 → R19 → R21 (#962/#1533/#2111 → #1148 → #2363 → #1572), equally R1 → R13 → R20 → R21 and R5 → R14 → R20 → R21. Without the #1572 tail the code chains are 3 deep: R2/R7/R8 → R10 → R17 (#2291 → #2290) and R2/R3 → R11 → R17/R18. R1 heads the most chains (R12, R13, R15, R18, R19) — start it first and keep it small; its OQs (#962 A/B, #1533 A/C, #2111) gate four later runs.

## 4. Graph

```mermaid
flowchart LR
    R1["R1 #962 #1533 #2111<br/>doc-comment relocation"]
    R2["R2 #1078<br/>spacing rules skip comment gaps"]
    R3["R3 #2040 #1556<br/>space behind a comment"]
    R4["R4 #1097 #1098<br/>region comment exemption table"]
    R5["R5 #960 #1579<br/>directive line ends"]
    R6["R6 #2107<br/>comment behind expression body"]
    R7["R7 #1433<br/>RH5104 report set"]
    R8["R8 #1280<br/>RH3201 paragraphs"]
    R9["R9 #1080<br/>RH5022 brace comment"]
    R10["R10 #2291<br/>code-fix tab gate"]
    R11["R11 #1160<br/>new rule: comment touches code"]
    R12["R12 #1148<br/>FMT-BLANK-011 scope"]
    R13["R13 #961<br/>doc element normalization"]
    R14["R14 #1082<br/>file ends in a directive"]
    R15["R15 #1563<br/>FMT-BREAK-008 comment"]
    R16["R16 #1661<br/>SHARED-COMMENT-001 /***"]
    R17["R17 #2290<br/>code-fix comment gate"]
    R18["R18 #1077<br/>non-doc /** */ spacing"]
    R19["R19 #2363<br/>FMT-BLANK-026 pragma"]
    R20["R20 #959<br/>line ends inside trivia"]
    R21["R21 #1572<br/>SHARED-COMMENT-012"]
    R22["R22 #2340<br/>drop Compilers.Toolset"]

    R2 --> R10
    R7 --> R10
    R8 --> R10
    R2 --> R11
    R3 --> R11
    R1 --> R12
    R1 --> R13
    R5 --> R14
    R1 --> R15
    R4 --> R16
    R6 --> R16
    R10 --> R17
    R7 --> R17
    R11 --> R17
    R1 --> R18
    R2 --> R18
    R11 --> R18
    R1 --> R19
    R12 --> R19
    R13 --> R20
    R14 --> R20
    R6 --> R20
    R16 --> R21
    R19 --> R21
    R15 --> R21
    R20 --> R21

    classDef wave1 fill:#d4f4dd,stroke:#2e7d32,color:#000
    classDef blocked fill:#eeeeee,stroke:#9e9e9e,stroke-dasharray: 5 5,color:#555
    class R1,R2,R3,R4,R5,R6,R7,R8,R9 wave1
    class R22 blocked
```

## 5. Notes

### Hot files and how the plan breaks the chains

- `sdd/specs/formatter/documentation-comments.md` (#962, #1533, #2111, #961, #959; #1077's relocation part): the three relocation issues share one predicate and become one run (R1), which removes two edges; #961 and #959 follow serially (R13 → R20).
- `sdd/specs/formatter/blank-lines.md` (#962 via FMT-BLANK-012, #1148, #2363, #1572): R1 → R12 → R19 → R21 — the longest chain. #2363 is a leaf; it can swap with #1148 if its OQ is answered first, at the same depth.
- `sdd/specs/formatter/horizontal-spacing.md` + `SpacingPolicy` (#2040, #1556, #1160, #1077): R3 → R11 → R18. Alternative: one run `#1160 #2040 #1556` (one mechanism; #1160's decided output answers #2040's question) — saves a run but moves #2040/#1556 out of wave 1; depth unchanged.
- `sdd/specs/shared/comment-placement.md` + `CommentPositionUtilities` (#1097, #1098, #1661, #1572): #1097 and #1098 must touch the same helper, base, and eight rule specs anyway, so they are one run (R4); the rule count does not grow by combining, since both name the same rules. If the lead splits it (escalation 8), #1098 follows #1097 and R16 moves one wave later (not on the critical path).
- `sdd/specs/formatter/cleanup.md` + `CleanupPhase` (#960, #1579, #1082, #959): #960 and #1579 share the non-goal paragraph and the directive-trivia cleanup (R5). Alternative: `#959 #960 #1579` as one run (one mechanism: line-end whitespace inside trivia) — removes R5 → R14 → R20 as a chain but makes two cheap issues wait on #959's three ownerships; not chosen.
- `sdd/specs/shared/code-fixes.md` / `statement-blank-lines.md` and the fixes (#2291, #2290): placed after the wave-1 analyzer runs that touch RH3201, RH5104, and `whitespace-removal-fixes.md`, so they run beside formatter runs only. If #2290's scope answer is B, its file set reaches every fix with a comment case; then R18 (#1077, RH6023/RH6024 fix and `operator-spacing.md`) must not be open with it — order R18 before R17.
- `sdd/specs/formatter/pipeline.md` (#2107 FMT-PIPE-013, #959 FMT-PIPE-002/007, #1572): serial R6 → R20 → R21. #2291 may delete a tab clause in pipeline.md (the node-level column requirement) — not an edge, check at R10's claim (R6 is earlier anyway).
- `sdd/formatter-architecture.md` (phase ownership table): R1, R4, R5, R20 may each touch a row — not a registry file, but the coordinator may want R5/R20 not to edit the Cleanup row at the same time (they are serial anyway).

### Overlaps with the 1.9.0 PRs (base = main after them)

- PR #2433 (#2421, #2164) changes `scripts/lib/dotnet-env.sh` — #2340 (R22) edits the same file.
- PR #2431 (#2229, #2230) changes `formatter-architecture.md`, `pipeline.md`, `line-breaks.md`, `line-breaks-lists-expressions.md`, `line-breaks-declarations.md`, Cli `README.MD` — touched by R4 (FMT-BREAK-015), R6, R20, R21.
- PR #2437 (#2130) changes `structural-transforms.md`, `line-breaks-*.md`, `attribute-targets.md` — R6, R16, R4, R21; `attribute-targets.md` also R10.
- PR #2438 (#2436) changes `line-breaks-statements.md`, `structural-transforms.md`, `pipeline.md`, `unsupported-syntax.md`, `sdd/policy.md`, `squad/failure-classes.md`, `FieldDeclarationSplitTransform` — R1, R15, R6, R16, R20. It also states that the formatter never receives `DocumentationMode.None`, which bears on #1661 (its "when the compiler does not parse documentation comments" clause, formatter side) and on the formatter part of #962/#1533 inputs; #1433 Q3 is an analyzer case and stays reachable.
- PR #2434 (#2397) changes `shared/fluent-chain-layout.md` and the spec index `sdd/specs/README.md` — R21 and R11 (index).
- #2429 (repo-wide reformat at the default width) touches all of `src/` and `tests/` — every run rebases on it.

### Duplicates and overlaps between issues (no verdicts)

- #2111 is an instance of #962 reading B (a documentation comment inside an expression).
- #1077's formatter relocation instances are #962's predicate; its remaining scope is the spacing rules RH6001/6005/6009/6011/6023/6024 and FMT-SPACE-014.
- #1533 (moves more `/** */`) and #962 (moves fewer) decide the same FMT-DOC-001 predicate in opposite directions; #1533's comment names #1077 as overlapping.
- #1563's input `case 1: /** d */ /* c */ {` touches #1533's switch-label decision (FMT-BREAK-033–035, done) and R1's predicate.
- #1148's indexer `/** c */` inputs: whether FMT-DOC-001 decides that blank line is open — R1 answers it first.
- #2040 and #1556 ask a question #1160's decided output already answers (one space on each side of a comment); #1078 hands the comment gap to #1160.
- #1160's new fix vs. #2290's gate: the fix corrects exactly a comment sharing a line with code, which the gate withholds; the later run (R17) states the exemption.
- #960, #1579, and #959 replace one non-goal paragraph of `cleanup.md`; #1082 carries #1720's `///` case.
- #1433 Q3 (`/// tail` only reported with `DocumentationMode.None`) and #1077's RH5104 instance (`/** tail */`, #1117 Q2) are the same P6/P13 shape; the inventory comment on #1077 lists the comment-placement part as done — intake check.
- #1280's goals are not met on `main` (RH3201-001 still reports `int _b; //`), although #1077's inventory comment lists "the RH3201 instance (#1280)" under "already done".
- #1572 and #1864 (Backlog): the SHARED-COMMENT-012 wording is to be settled together with #1864's decision (maintainer comment on #1572).
- #2291 / #2290: maintainer order; #2290 also needs #1433's RH5104 report set settled.

### OQ issues

Output questions on the issue: #2290 (scope A/B), #2363 (A/B/C), #2107 (A/B), #2040 (A/B), #1556 (requirement missing), #962 (A/B), #1533 (A/C), #2111. Conditional: #1563, #1082, #1661, #1572, #1579. R1 carries three OQs in one stop.
