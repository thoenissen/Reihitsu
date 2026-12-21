Role: test implementer
Commit: 62d9ee5
Verdict: #2250: tests written; #2232: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer's chat lines that came with the spawn were background only. I worked from `00-lead.md`, `03-skeptic.md`, `04-spec-author.md`, the change doc `sdd/changes/2026-12/embedded-statement-lines.md`, and `git diff origin/main -- sdd/specs`.

Every expected value comes from a spec example, a requirement's sentence, or (for lines the change does not decide, such as blank lines between statements) today's output of `scripts/format.sh` on the same input. The fixtures for those observations were in `/tmp/ti/`. No expected value comes from patched code. I watched every new test fail on 62d9ee5. Each failure was the specified difference: the embedded statement stayed on its owner's line, or the braces stood under the statement's keyword instead of under the label. I compared the diffs, or for the formatter assertions the length differences, against the expected line breaks and columns. Nothing else differed.

## thoenissen/Reihitsu#2250

### Tests

Formatter tests use `AssertRuleResult`: LF and CRLF, a second pass, and the phase-stability check. Analyzer tests run LF and CRLF through `DataRow`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EmbeddedStatementLineBreakTests.EmbeddedStatementOfEachOwnerStartsItsOwnLineOneLevelDeeper` | FMT-BREAK-070 (example 1) | `AssertRuleResult` | fail |
| `…EmbeddedIfLoopEmptyStatementAndCommentedStatementStartTheirOwnLines` | FMT-BREAK-070 (example 2) | `AssertRuleResult` | fail |
| `…EmbeddedStatementSplitInASwitchSectionBracesTheSwitch` | FMT-BREAK-070, FMT-SWITCH-003 (switch example; FC-012) | `AssertRuleResult` | fail |
| `…EmbeddedStatementBehindALabelStandsOneLevelDeeperThanTheLabel` | FMT-BREAK-070 (label example) | `AssertRuleResult` | fail |
| `…EmbeddedStatementOnlyMovesWhenItSharesTheLineOnWhichTheHeaderEnds` | FMT-BREAK-070 (other-side example; FC-003) | `AssertRuleResult` | fail (only the multi-line-header `a--;` moves) |
| `…WhileOfADoWithAnUnbracedBodyStartsItsOwnLine` | FMT-BREAK-070, FMT-BREAK-071 (example 1) | `AssertRuleResult` | fail |
| `…WhileOfADoThatDoesNotShareTheBodysLastLineKeepsItsLine` | FMT-BREAK-070, FMT-BREAK-071 (other-side example) | `AssertRuleResult` | fail |
| `…EmbeddedStatementsOnTheirOwnLinesAreIndentedOneLevelDeeperThanTheirOwner` | FMT-INDENT-004 (new example) | `AssertRuleResult` | pass (the example adds no normative change) |
| `…EmbeddedStatementOfEveryOwnerKindAndOfNestedOwnersStartsItsOwnLine` | FMT-BREAK-070, FMT-BREAK-071 (deconstructing `foreach`, `await foreach`, `await using`, `using`/`fixed` with an expression body; `for for`, `do do`, `lock lock`; FC-016, FC-027) | `AssertRuleResult` | fail |
| `…EmbeddedStatementThatTakesABlockStartsItsOwnLine` | FMT-BREAK-070, FMT-BREAK-071 (`do while {…}`, `checked`, `unchecked`, `unsafe`, `try … finally`, `switch` as body) | `AssertRuleResult` | fail |
| `…EmptyStatementAsTheBodyOfAForAndADoStartsItsOwnLine` | FMT-BREAK-070, FMT-BREAK-071 | `AssertRuleResult` | fail |
| `…EmbeddedStatementThatSpansLinesStartsItsOwnLine` | FMT-BREAK-070, FMT-BREAK-071 (FC-027, multi-line form) | `AssertRuleResult` | fail |
| `…EmbeddedStatementBehindSeveralLabelsAndANestedUsingBehindALabelStandOneLevelDeeper` | FMT-BREAK-070 (`A: B: while`, `L: using using`) | `AssertRuleResult` | fail |
| `…EmbeddedStatementInALambdaAndAnAnonymousMethodBlockStartsItsOwnLine` | FMT-BREAK-070 (parents) | `AssertRuleResult` | fail |
| `…EmbeddedStatementOfATopLevelStatementStartsItsOwnLine` | FMT-BREAK-070, FMT-BREAK-071 (parents) | `AssertRuleResult` | fail |
| `…EmbeddedStatementInALambdaBlockInsideAnInterpolationStartsItsOwnLineFromCSharp11` | FMT-BREAK-070 (parents; C# 11) | `AssertRuleResult` with `LanguageVersion.CSharp11` | fail |
| `…DocumentationCommentInTheGapIsMovedByTheDocumentationPhaseWhenParsed` | FMT-BREAK-070 (`/** */` sentence, parsed; FC-040) | `AssertRuleResult` | pass (output unchanged by the change) |
| `…DocumentationCommentInTheGapStaysBehindTheHeaderWhenNotParsed` | FMT-BREAK-070 (`/** */` sentence, `DocumentationMode.None`; FC-040) | `AssertRuleResult` | fail |
| `…DocumentationCommentInFrontOfTheWhileOfADoStaysBehindTheBody` | FMT-BREAK-071 (gap B `/** */`, both documentation modes) | `AssertRuleResult` | fail |
| `…EmbeddedStatementBehindALineCommentOrADirectiveKeepsItsLine` | FMT-BREAK-070 (gap A `//`, `#pragma`, `#if`/`#else` with disabled text; FC-019, FC-020) | `AssertRuleResult` | pass (gap already holds a line break) |
| `…WhileOfADoBehindALineCommentOrADirectiveKeepsItsLine` | FMT-BREAK-070, FMT-BREAK-071 (gap B `//`, `#pragma`; FC-019, FC-020) | `AssertRuleResult` | fail (the body moves off the `do` line) |
| `ChainedContinuationKeywordTests.UnbracedDoWhileBodyAndWhileStartTheirOwnLines` (was `UnbracedDoWhileBodyStaysUnchanged`) | FMT-BREAK-070, FMT-BREAK-071 | `AssertRuleResult` | fail. It was rewritten from today's kept `do Foo(); while (x);` to the split layout |
| `LabelColonSpacingTests.StatementOfEveryKindBehindALabeledStatementGetsOneSpace` (`G: lock` line only) | FMT-SPACE-042 (tag unchanged) | `AssertRuleResult` | fail. The expected `G: lock (o) M(x, o, y);` became `G: lock (o)` ⏎ `M(x, o, y);` at label + 4 |
| `RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests.VerifyFixMovesTheEmbeddedStatementOfALoopInTheLambdaBlockOntoItsOwnLine` | FMT-BREAK-070 (change doc item 6; FC-030, FC-032) | `VerifyCodeFixWithEndOfLine` | fail |
| `RH5204IndentationMustUseFourSpacesPerScopeLevelFormatterTests.VerifyFormatterKeepsEmbeddedStatementsOnTheirOwnLinesUnreported` | FC-013 (no tag) | `FormatterTestsBase<T>.VerifyFormatter(source)` | pass. The new layout is stable and RH5204-clean today and must stay so |

### Existing tests checked against the changed outputs

I ran an `rg` over every test project for an unbraced loop, `using`, `lock`, or `fixed` body on its header's line, outside `while (…);` footers. I checked each hit:
- `ChainedContinuationKeywordTests` and `LabelColonSpacingTests`: changed, see above.
- `NonVerbatimInterpolationLineBreakTests.UsingStatementInInterpolationKeepsItsLineInCSharp10`: left. FMT-BREAK-044 keeps the line under C# 10.
- `PipelineInvariantTests` (`foreach … if (c == 'z') return "z";`): left. It asserts only invariants.
- `RH5403StatementMustNotBeOnSingleLineAnalyzerTests` lines 2899/2908 and 3338/3347 (`while (b) if …` fix results): left. The parts-based RH5403 fix keeps `main`'s result (Q12' C).
- Left because their fixes keep the loop as written and do not format it as a node:
  - `RH5103…` 1195/1210;
  - `RH5011…` 1437, 1591/1605, 1961/1975;
  - `RH5405…` 2257.

  This is a claim. The validator's full run will confirm or refute it.
- Everything else was a false positive: escaped `\n` in strings, or loop headers whose body is a block.
- I ran the formatter classes with hits (BlockStatementHeadComment, the Precheck `Unsupported*`, ContinuationJoin, StatementSemicolonJoin, ForEachInSpacing, LayoutComputer, SwitchSectionSharedLocal, PostfixOperatorJoin, CompoundAssignmentLayout, PipelineInvariant, BracePlacer, SpacingPolicy, RangeOperatorSpacing): 1291 passed on 62d9ee5.

### Not covered, and why

- **Body of an `if`/`else` that FMT-STRUCT-001 leaves unbraced**, and **`else if` on its `else` line.** The change adds no condition there; both are a kept non-goal. The `else if` is pinned inside `EmbeddedIfLoopEmptyStatementAndCommentedStatementStartTheirOwnLines` (`while (b) if (x) { } else if (y)`). The layout of an unbraced `if` with a directive is pinned by `LayoutComputerTests.ComputeHandlesUnbracedElseIfChainWithoutAccumulatingIndentation`.
- **Non-verbatim interpolation under C# 10.** Pinned by `UsingStatementInInterpolationKeepsItsLineInCSharp10`.
- **Gap A, a `/* */` on one line.** Pinned by example 2 (`/* c */`).
- **Gap A, a multi-line `/* */`.** Pinned by the other-side example (`/* p` ⏎ `q */`).
- **Gap B, `/* d */` and a multi-line comment.** Pinned by the FMT-BREAK-071 examples.
- **Detached `FormatNode` versus `FormatNodeInDocumentAsync` (FC-028).** The decision belongs to `LineBreakPhase`, which every entry point runs. The RH5205 test covers the in-document path, and whole-document formatting covers the rest. The other fixes named in change doc item 6 are not covered: RH3004, RH5111, and the fluent-chain fixes. They reach the same rule only through `ReihitsuFormatter.FormatNodeInDocumentAsync`/`…WithContextAsync` over a node holding a lambda block. That is a shared entry point, but each fix chooses its own target, so this is the argued one-test-per-mechanism choice the skeptic recommended, not a static proof.
- **FC-004 / FC-021 (comments relocated).** The comment cells above assert that every comment stays on its line.
- **FC-038 to FC-043.** No shape is declared unsupported.
- **FC-046.** The change adds no walk on the analyzer path.
- **FC-022 to FC-026, FC-029, FC-036, FC-045.** These cannot reach a line break in front of an embedded statement.

## thoenissen/Reihitsu#2232

### Tests

The node-level tests are in `ReihitsuFormatterDetachedRootTests` and use `AssertFormatsTarget`: LF and CRLF, a space or a tab inside the target, and a second pass. The RH5403 tests are in the new class `RH5403StatementMustNotBeOnSingleLineLabelTests`, a `BatchCodeFixTestsBase` with its own Fix All scenario. They could not go in `RH5403StatementMustNotBeOnSingleLineAnalyzerTests`, because that type would exceed RH2111's 3000-line limit. The old test `FixOfAnIfBehindALabelPutsTheBracesUnderTheIf` was removed from that class and replaced by the first test below.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5403…LabelTests.FixOfAnIfBehindALabelPutsTheBracesUnderTheLabel` (replaces `…UnderTheIf`, whose braces under `if` at column 11 the change reverses) | FMT-PIPE-036, FMT-PIPE-041, RH5403-003, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` + `AssertFormattingChangesNothing` | fail |
| `…FixOfStatementsBehindLabelsPutsTheBracesUnderTheFirstLabel` | FMT-PIPE-041, RH5403-003 (label example; FC-008: two diagnostics with one target) | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `…FixOfAnIfBehindALabelAndACommentPutsTheBracesUnderTheLabel` | FMT-PIPE-041 (comment example) | `VerifyCodeFixWithEndOfLine` | fail |
| `…FixOfAnIfBehindACaseLabelOrAStatementAndALabelPutsTheBracesUnderTheLabel` | FMT-PIPE-041, RH5403-003 (third example; change doc item 5) | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `…FixOfAnIfBehindAMultiLineCommentBehindALabelPutsTheBracesUnderTheIf` | FMT-PIPE-041 (colon-line condition, other side) | `VerifyCodeFixWithEndOfLine` | pass |
| `…FixOfAnIfBehindALabelIndentedWithTabsCountsEachTabInFrontOfTheLabelAsOneColumn` | FMT-PIPE-041 (column counted as FMT-PIPE-017 counts it) | `VerifyCodeFixWithEndOfLine` | fail |
| `…FixOfALoopOrALockBehindALabelPutsTheBracesUnderTheLabel` | FMT-PIPE-041 ("whatever the target's kind": `while`, `lock`, `for`) | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `…FixOfAnIfWithAnElseIfBehindALabelPutsEveryBraceUnderTheLabel` | FMT-PIPE-041 (behind `c++;`, inner block FMT-PIPE-036) | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `…FixAllCorrectsEveryDiagnostic` (base scenario: `L: if/else`, `D: do`) | (FC-008) | `GetFixAllScenario` | fail |
| `ReihitsuFormatterDetachedRootTests.LabeledIfTargetGetsItsBracesAndItsElseUnderTheLabel` | FMT-PIPE-041 (example 1, `if`) | `AssertFormatsTarget` | fail |
| `….LabeledDoTargetGetsItsBracesAndItsWhileUnderTheLabel` | FMT-PIPE-041 (example 1, `do`) | `AssertFormatsTarget` | fail |
| `….TargetBehindTwoLabelsOnOneLineGetsItsBracesUnderTheFirstLabel` | FMT-PIPE-041 (example 1, `A: B:`) | `AssertFormatsTarget` | fail |
| `….TargetBehindACaseLabelAndALabelGetsItsBracesUnderTheLabel` | FMT-PIPE-041 (example 3, column 20) | `AssertFormatsTarget` | fail |
| `….TargetBehindAnotherStatementAndALabelGetsItsBracesUnderTheLabel` | FMT-PIPE-041 (example 3, column 13) | `AssertFormatsTarget` | fail |
| `….TargetBehindALabelWithTheLabeledStatementAsContextGetsItsBracesUnderTheLabel` | FMT-PIPE-041 (`FormatNodeInDocumentWithContextAsync` paragraph) | `AssertFormatsTarget` with context | pass (the RH3208 path already gives column 20) |
| `….TargetBehindALabelBelowALabelOnALineOfItsOwnGetsItsBracesUnderTheLabelOnItsLine` | FMT-PIPE-041 (`A:` ⏎ `B:`, `A` outdented) | `AssertFormatsTarget` | fail |
| `….TargetOnALineOfItsOwnBelowItsLabelGetsItsBracesUnderItself` | FMT-PIPE-041 (colon line, other side) | `AssertFormatsTarget` | pass |
| `….TargetBehindAMultiLineCommentBehindTheLabelGetsItsBracesUnderItsKeyword` | FMT-PIPE-041 (colon line, other side) | `AssertFormatsTarget` | pass |
| `….EmbeddedIfOfALoopBehindALabelGetsItsBracesUnderItsKeyword` | FMT-PIPE-041 (FC-002: direct parent, `W: while (b) if`) | `AssertFormatsTarget` | pass |
| `….ElseIfTargetOnTheLineOfALabelGetsItsBracesWhereTheLineStarts` | FMT-PIPE-036, FMT-PIPE-041 (`c++; L: if … else if`: line start 8, not label 13) | `AssertFormatsTarget` | pass |
| `….LabeledIfWithAnElseIfTargetGetsEveryBraceUnderTheLabel` | FMT-PIPE-041 | `AssertFormatsTarget` | fail |
| `….LabeledTryTargetGetsItsBracesAndItsFinallyUnderTheLabel` | FMT-PIPE-041 (`finally` continuation keyword) | `AssertFormatsTarget` | fail |
| `….LabeledIfTargetWithAWrappedConditionKeepsTheAnchoredLineUnderItsAnchor` | FMT-PIPE-041 (anchored line follows its anchor) | `AssertFormatsTarget` | fail |
| `….TargetBehindACommentAndALabelGetsItsBracesUnderTheLabel` | FMT-PIPE-041 (anchor matrix: `/* */` in front of the label, column 16) | `AssertFormatsTarget` | fail |
| `….TargetBehindAnEnclosingOpeningBraceAndALabelGetsItsBracesUnderTheLabel` | FMT-PIPE-041 (anchor matrix: `if (b) {` in front, column 17) | `AssertFormatsTarget` | fail |
| `….TargetBehindALambdasOpeningBraceAndALabelGetsItsBracesUnderTheLabel` | FMT-PIPE-041 (anchor matrix: `Run(() => {` in front, column 20) | `AssertFormatsTarget` | fail |
| `….TargetBehindALabelAndADocumentationCommentGetsItsBracesUnderTheLabel` | FMT-PIPE-041 (`/** */` between colon and statement; FC-040) | `AssertFormatsTarget` | fail. Today the braces stand at column 11, the column of the `/**`, not under `K` |
| `RH3208…AnalyzerTests.FixLaysOutTheBlockFromTheFirstLabelBehindACaseLabelOrAnotherStatement` | RH3208-003, FMT-PIPE-041 (columns 20 and 13; guards decision 4's shared owner) | `VerifyFixAllInOneIterationWithEndOfLine` | pass (RH3208's output does not change) |

### Existing tests checked against the changed outputs

- `FixOfAnIfBehindALabelPutsTheBracesUnderTheIf`: replaced, see above.
- Kept, and they pass:
  - `FixOfAnIfBehindAnotherStatementPutsTheBracesUnderTheIf` and `FixOfAnIfOnTheLineOfALoopHeaderPutsTheBracesUnderTheIf`: the other side of FMT-PIPE-041, with `main`'s output kept (Q12' C).
  - Every existing RH3208-003 test.
- No RH5204 test changes: RH5204 is unchanged (Q13).

### Not covered, and why

- **RH5204 on the fix's output for `K:`/`J:`.** RH5204 reports it, as the maintainer accepted. The tests assert RH5403 only, so the RH5204 diagnostics are deliberately not asserted.
- **A directive or `//` comment between the colon and the statement.** It puts the statement on its own line, which is the "own line" side that `TargetOnALineOfItsOwnBelowItsLabel…` covers.
- **`J: { … }`**, where the labeled statement itself is the RH5403 target. It is not in FMT-PIPE-041's scope, and no condition of the change reaches it.
- **Detached `FormatNode` (FC-028).** FMT-PIPE-041 applies only to the node-in-document entry points, which have a document column.
- **FC-031** (stale summaries of `ComputeElseIfLine`/`RootElseIfLine`). Not testable; it is for the auditor.
- **FC-046.** The outward walk through labeled statements is linear in the labels on one line.
- **FC-038 to FC-043.** No unsupported shape.

## Whole run

### Commands

```shell
export PATH=/root/.dotnet:$PATH
P="SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/embedded-statement-lines/timing.log"
env $P scripts/test.sh --no-install --project formatter --filter "FullyQualifiedName~EmbeddedStatementLineBreakTests|FullyQualifiedName~ChainedContinuationKeywordTests|FullyQualifiedName~LabelColonSpacingTests|FullyQualifiedName~ReihitsuFormatterDetachedRootTests|FullyQualifiedName~NonVerbatimInterpolationLineBreakTests"
env $P scripts/test.sh --no-install --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine|FullyQualifiedName~RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests|FullyQualifiedName~RH5204IndentationMustUseFourSpacesPerScopeLevelFormatterTests"
env $P scripts/test.sh --no-install --project architecture
```

Results on 62d9ee5 with these tests:
- Formatter filter: 33 failed (all new or changed tests listed above as `fail`), the rest passed.
- Analyzer filter: 17 failed (7 RH5403 label tests × LF/CRLF, `FixAllCorrectsEveryDiagnostic`, and the RH5205 test × LF/CRLF), the rest passed.
- Architecture: 331 passed. `EveryRequirementOfAnEnforcedSpecIsCovered` now finds tagged tests for FMT-BREAK-070, FMT-BREAK-071, and FMT-PIPE-041.

The test files were formatted with `scripts/format.sh`.

### Follow-up candidates

_None._
