Role: test implementer
Commit: b626759
Verdict: reproduced

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Nothing was ignored for that reason.

Final outputs are unchanged, and the reproduction is phase-level (skeptic 01, *Premise*). The removals violate FMT-CLEAN-010: the documentation-comment phase and the expression-body method and constructor transforms remove whitespace that the requirement says they keep. Every final-output, entry-point, and code-fix test below passes on this head, as decision 3 requires.

## Tests

New file: `tests/Reihitsu.Formatter.Test/Regression/Cleanup/EndOfLineWhitespaceOwnerTests.cs` (class `EndOfLineWhitespaceOwnerTests`). The phase-level tests read a phase's output through `ObservedPipeline.GetPhaseOutput` under LF and CRLF. Final-output tests use `AssertRuleResult`, which covers LF and CRLF, a second pass, and the phase-alone stability check.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DocumentationPhaseKeepsTheSpacesBehindTheCodeInFrontOfAMovedSingleLineComment` (reproduction, example 1) | FMT-CLEAN-010 | `ObservedPipeline` | fail: the spaces behind `int A;` are removed |
| `StructuralPhaseKeepsTheSpaceBehindTheParameterListOfAConvertedMethod` (reproduction, example 1) | FMT-CLEAN-010 | `ObservedPipeline` | fail: `void M(){N();}` instead of `void M() {N();}` |
| `FinalOutputOfTheSpecExampleHoldsNoWhitespaceAtTheEndOfALine` | FMT-CLEAN-010 | `AssertRuleResult` | pass |
| `DocumentationPhaseAddsNoWhitespaceBehindCodeWrittenDirectlyInFrontOfAMovedComment` (other side: no whitespace) | FMT-CLEAN-010 | `ObservedPipeline` | pass |
| `DocumentationPhaseKeepsTheSpacesBehindTheCodeInFrontOfAMovedDelimitedComment` (D3, count-zero path) | FMT-CLEAN-010 | `ObservedPipeline` | fail |
| `DocumentationPhaseKeepsTheSpacesBehindATrailingBlockCommentInFrontOfAMovedDelimitedComment` (D4) | FMT-CLEAN-010 | `ObservedPipeline` | fail |
| `DocumentationPhaseKeepsTheSpaceBehindATrailingBlockCommentInFrontOfAMovedSingleLineComment` (D5) | FMT-CLEAN-010 | `ObservedPipeline` | fail |
| `DocumentationPhaseKeepsTheSpacesBehindABannerCommentInFrontOfAMovedSingleLineComment` (D6, owning-token leading path) | FMT-CLEAN-010 | `ObservedPipeline` | fail |
| `DocumentationPhaseKeepsTheSpacesBehindAnEnumMemberInFrontOfAMovedDelimitedComment` (D7) | FMT-CLEAN-010 | `ObservedPipeline` | fail |
| `DocumentationPhaseKeepsTheSpacesBehindASplitFieldInFrontOfAMovedSingleLineComment` (D8) | FMT-CLEAN-010 | `ObservedPipeline` | fail |
| `StructuralPhaseKeepsSeveralSpacesBehindTheParameterListOfAConvertedMethod` (E1) | FMT-CLEAN-010 | `ObservedPipeline` | fail |
| `StructuralPhaseKeepsTheSpaceBehindTheParameterListInFrontOfAConstraintClause` (E4) | FMT-CLEAN-010 | `ObservedPipeline` | fail |
| `StructuralPhaseKeepsTheSpaceBehindTheParameterListOfAConvertedConstructor` (E2, no initializer) | FMT-CLEAN-010 | `ObservedPipeline` | fail |
| `StructuralPhaseKeepsTheSpacesAroundTheBaseInitializerOfAConvertedConstructor` (E2, `base`) | FMT-CLEAN-010 | `ObservedPipeline` | fail |
| `StructuralPhaseKeepsSeveralSpacesBehindTheThisInitializerOfAConvertedConstructor` (E3, `this`) | FMT-CLEAN-010 | `ObservedPipeline` | fail |
| `StructuralPhaseAddsNoSpaceBehindAParameterListWrittenDirectlyInFrontOfTheArrow` (other side: no whitespace) | FMT-CLEAN-010 | `ObservedPipeline` | pass |
| `StructuralPhaseKeepsTheSpacesInFrontOfALineBreakItsInputHoldsBehindTheParameterList` (E5, other side: line break in the input) | FMT-CLEAN-010 | `ObservedPipeline` | pass |
| `SpacesInFrontOfAMovedSingleLineCommentAreNotLeftAtTheEndOfTheLine` (D2) | FMT-CLEAN-001 | `AssertRuleResult` | pass |
| `SpacesInFrontOfAMovedDelimitedCommentAreNotLeftAtTheEndOfTheLine` (D3) | FMT-CLEAN-001 | `AssertRuleResult` | pass |
| `SpacesBehindATrailingBlockCommentInFrontOfAMovedDelimitedCommentAreNotLeftAtTheEndOfTheLine` (D4) | FMT-CLEAN-001 | `AssertRuleResult` | pass |
| `SpaceBehindATrailingBlockCommentInFrontOfAMovedSingleLineCommentIsNotLeftAtTheEndOfTheLine` (D5) | FMT-CLEAN-001 | `AssertRuleResult` | pass |
| `SpacesBehindABannerCommentInFrontOfAMovedSingleLineCommentAreNotLeftAtTheEndOfTheLine` (D6) | FMT-CLEAN-001 | `AssertRuleResult` | pass |
| `SpacesBehindAnEnumMemberInFrontOfAMovedDelimitedCommentAreNotLeftAtTheEndOfTheLine` (D7) | FMT-CLEAN-001 | `AssertRuleResult` | pass |
| `SpacesBehindASplitFieldInFrontOfAMovedSingleLineCommentAreNotLeftAtTheEndOfTheLine` (D8) | FMT-CLEAN-001 | `AssertRuleResult` | pass |
| `SpaceBehindTheParameterListInFrontOfAConstraintClauseIsNotLeftAtTheEndOfTheLine` (E4) | FMT-CLEAN-001 | `AssertRuleResult` | pass |
| `SpacesAroundTheInitializerOfAConvertedConstructorAreNotLeftAtTheEndOfALine` (E2, E3) | FMT-CLEAN-001 | `AssertRuleResult` | pass |
| `SpacesBehindAParameterListInFrontOfAnArrowOnTheNextLineAreNotLeftAtTheEndOfTheLine` (E5) | FMT-CLEAN-001 | `AssertRuleResult` | pass |
| `ReihitsuFormatterNodeTrailingLineEndTests.WhitespaceInFrontOfAMovedDocumentationCommentInsideTheTargetIsRemoved` (D1 through `FormatNodeInDocumentAsync`, FC-028) | FMT-CLEAN-001 | `AssertFormatsUnderEveryLineEnding` (first and second pass) | pass |
| `ReihitsuFormatterNodeTrailingLineEndTests.WhitespaceBehindTheParameterListOfAConvertedMethodTargetIsRemoved` (E6, FC-028) | FMT-CLEAN-001 | `AssertFormatsUnderEveryLineEnding` | pass |
| `ReihitsuFormatterNodeTrailingLineEndTests.WhitespaceBehindAConvertedMethodIsRemoved`, `.WithContextWhitespaceBehindTheTargetIsRemoved`, `.SplitFieldWhitespaceBehindTheTargetIsRemoved` (existing; tag added for the node-level write-back exception) | FMT-PIPE-010, FMT-CLEAN-010 | existing | pass |
| `ReihitsuFormatterUsingDirectivesTests.SpacesBetweenDirectivesThatSharedALineAreNotLeftAtTheEndOfALine` (example 2, U1) | FMT-CLEAN-010 | `AssertOrganizes` (`OrganizeUsingDirectivesInDocumentAsync`, LF and CRLF) | pass |
| `ReihitsuFormatterUsingDirectivesTests.SpacesBehindTheFirstOfTwoDirectivesThatSharedALineAreNotLeftAtTheEndOfItsLine` (U1 sibling: no reorder) | FMT-CLEAN-010 | `AssertOrganizes` | pass |
| `RH7201SystemUsingDirectivesMustBePlacedBeforeOtherUsingDirectivesAnalyzerTests.SpacesBetweenDirectivesThatSharedALineAreNotLeftAtTheEndOfALine` (example 2 on the code-fix path; the batch base covers one pass and re-analysis) | FMT-CLEAN-010 | `Verify` | pass |

Existing phase-level tests rewritten to the output FMT-CLEAN-010 requires. Decision 3 allows these internal intermediate values to change. Each one now fails on this head:

- `Unit/StructuralTransforms/ExpressionBodiedTransformTests.cs`: 13 expected values `(){` changed to `() {`. The affected tests are `ConvertsExpressionBodiedMethodToBlockBody`, `ConvertsVoidExpressionBodiedMethodToBlockBody`, `ConvertsAsyncTask…`, `ConvertsAsyncGenericTask…`, `ConvertsAsyncVoid…`, `ConvertsNonAsyncTask…`, `ConvertsExpressionBodiedConstructorToBlockBody`, `HandlesMultipleExpressionBodiedMembers`, `ConvertsExpressionBodiedMethodThrowingException`, `ConvertsAsyncValueTask…`, `ConvertsAsyncGenericValueTask…`, and `PreservesDirectiveLeadingSemicolonInMethod`.
- `Integration/StructuralTransformPhaseIntegrationTests.cs`: three tests, `ConvertsExpressionBodiedMethodToBlockBody`, `ConvertsExpressionBodiedVoidMethodToBlockBody`, and `ConvertsExpressionBodiedConstructorToBlockBody`.
- `Integration/PhaseCombinationTests.cs`: three tests.
  - `StructuralTransformThenBlankLine`: `int M() {return 42;}`.
  - `StructuralTransformThenLineBreakThenHorizontalSpacing` and `AllMainPhasesCombined`: `    int M() ` now ends its line with a space. These tests run phases by hand without the cleanup phase.
- `Unit/Pipeline/PhaseTreeRoundTripTests.StructuralTransformPhaseOutputReadsTheCreatedReturnAndTheLiteralAsTwoTokens`: `int Get() {return 42;}`. The summary is updated too (see *Not covered* item 1).
- `Unit/DocumentationComments/DelimitedDocumentationRelocationPhaseTests.cs`: 14 tests now keep the whitespace at the end of the line the moved comment leaves, for example `int A; \n    /** doc */ int B;`, and `/** a */ \n    /// b`. The class summary said "removes the whitespace in front of it" (FC-031) and now says it keeps it. The affected tests are:
  - `StartsNewLineInFrontOfDelimitedDocumentationBehindFieldWithCodeBehindIt`, `…EndingFieldLine`, `…BehindEnumMember`, `…BehindTrailingBlockComment`, `…BehindMultiLineTrailingBlockComment`;
  - `StartsNewLineOnlyInFrontOfFirstOfTwoDelimitedDocumentationComments`, `KeepsBlockCommentBehindMovedDelimitedDocumentation`;
  - `…FollowedByRegionDirective`, `…FollowedByActiveConditionalSection`;
  - `KeepsTextOfMovedMultiLineDelimitedDocumentation`, `StartsNewLinesInFrontOfDelimitedAndFollowingSingleLineDocumentation`, `…BehindStatement`, `…BehindUsingDirective`.
- Left as is because it still holds: `StartsNewLineInFrontOfDelimitedDocumentationWrittenDirectlyBehindField` (no whitespace), plus every `AssertUnchanged` test. In `ExpressionBodiedTransformTests`, the finalizer, operator, and conversion expectations (`~C() {…}`, `operator +(C a, C b) {…}`) already keep the space.

How I found the existing tests that change:
- `rg` for `(){` and for the moved-comment shapes in the test projects.
- A throwaway worktree in `/tmp`, deleted afterwards, with the five removals dropped. I used it only to list which tests fail: 32 formatter failures, all phase-level, and none in the analyzer suite (13870 passed) or the CLI suite (482 passed). It is also how I confirmed that every new test can pass once the phases keep the whitespace (8612 of 8612 formatter tests).
- Every expected value comes from FMT-CLEAN-010's text: the old expectation, with the whitespace kept at the end of the line in front of the line break. None was copied from the patched output.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| FMT-CLEAN-010 example 1, documentation-comment phase | LF, CRLF | pipeline phase output (`ObservedPipeline`) | reproduced | observed: line `    int A;` with no whitespace; expected: `    int A;   ` |
| FMT-CLEAN-010 example 1, structural phase | LF, CRLF | pipeline phase output | reproduced | observed: `    void M(){N();}`; expected: `    void M() {N();}` |
| Same input, final output | LF, CRLF, second pass | whole document (`AssertRuleResult`) | as specified | equals the example's output block |
| D1 inside a node-level target | LF, CRLF | `FormatNodeInDocumentAsync` | as specified | no whitespace at a line end |
| E6 converted method target | LF, CRLF | `FormatNodeInDocumentAsync` | as specified | no whitespace at a line end |
| U1 `using Foo;   using System;` | LF, CRLF | `OrganizeUsingDirectivesInDocumentAsync` and the RH7201 fix | as specified | `using System;`, a blank line, `using Foo;`, with no whitespace at a line end |

## Not covered, and why

1. **Spec conflict (finding for the spec author or lead): FMT-PIPE-021's first example** (`sdd/specs/formatter/pipeline.md`, around line 1280) says the structural phase's output "reads `int Get(){return 42;}`". FMT-CLEAN-010 requires `int Get() {return 42;}` for the same input (`int Get() => 42;`). I changed `PhaseTreeRoundTripTests.StructuralTransformPhaseOutputReadsTheCreatedReturnAndTheLiteralAsTwoTokens` to `int Get() {return 42;}`, following FMT-CLEAN-010. The example sentence has to be updated to match. Only an intermediate phase output is involved; no visible output.
2. **Documentation-comment cells with a directive on the line in front of the comment.** Not reachable: a directive starts its line (skeptic 01, *Breaking inputs*).
3. **`=>` gap with a comment or directive** (matrices *Both sides of a removed token* and *Trivia in a gap*). The precheck refuses these (FMT-UNSUP-013). The reachable cells are covered:
   - no whitespace: `StructuralPhaseAddsNoSpace…`;
   - one space: the converted method and constructor tests;
   - several spaces: `…SeveralSpaces…`;
   - a line break in the input: `…InFrontOfALineBreakItsInputHolds…`.
4. **Finalizer, operator, conversion, and local-function transforms.** They remove nothing today. `ExpressionBodiedTransformTests` already pins the kept space for `~C() {…}`, `operator +(…) {…}`, and `implicit operator int(C c) {…}`.
5. **`FormatNode` and `FormatSyntaxTree` (FC-028).** No separate test. `rg -n "FormattingPipeline\.Execute" src/Reihitsu.Formatter/ReihitsuFormatter.cs` shows that every formatting entry point runs the same `FormattingPipeline.Execute`, which ends in `CleanupPhase`, and the whitespace in question lies inside the root. The node-level path is tested through `FormatNodeInDocumentAsync`.
6. **Matrix *Documentation-comment ownership*, documentation-mode axis (FC-040).** No separate test. The change does not move a comment or a declaration; only whitespace beside the moved comment changes. All final-output tests show the comment still in front of the member it documented.
7. **Matrices *Parents of the handled node*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*, and *Tab width*.** Their conditions do not hold:
   - the change handles no new node type;
   - it builds no new token pair, because a kept space only separates `)` from `{`, `where`, or `:`;
   - it picks no element by position;
   - it computes no column.
8. **`ExpressionBodyToBlockConverter.ExtractSignificantTrivia`, the `TargetWriteBackUtilities` sites, and the using builder's removal outside the two examples.** Out of scope or kept (decisions 1, 2, and 6). The existing `ReihitsuFormatterNodeTrailingLineEndTests` and `ReihitsuFormatterFieldSplitTests` pin the write-back.
9. **Failure classes that cannot reach the change:**
   - FC-004, FC-019, FC-020, FC-021: no join, and no comment is moved differently;
   - FC-006, FC-022 to FC-027, FC-029, FC-036: no rewrite semantics, identifiers, or nested layout change;
   - FC-007 to FC-009, FC-018, FC-030: no code fix changes;
   - FC-011: no new loop;
   - FC-013, FC-014: no analyzer change;
   - FC-038 to FC-043: no unsupported shape is declared;
   - FC-037: not a comment-only change.

   FC-010, FC-012, and FC-017 are covered by the `AssertRuleResult` final-output tests (LF and CRLF, second pass, each phase alone on the output). FC-015 and FC-016 are covered by the phase-level tests for each remover and its siblings. FC-031 is covered by the updated test summaries; the production comments are the implementer's. FC-033, FC-034, and FC-035 are covered by the actual reported shapes, both line endings, the node-level and code-fix surfaces, and values derived from the spec.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~EndOfLineWhitespaceOwnerTests|FullyQualifiedName~ReihitsuFormatterNodeTrailingLineEndTests|FullyQualifiedName~ReihitsuFormatterUsingDirectivesTests|FullyQualifiedName~DelimitedDocumentationRelocationPhaseTests|FullyQualifiedName~ExpressionBodiedTransformTests|FullyQualifiedName~PhaseCombinationTests|FullyQualifiedName~StructuralTransformPhaseIntegrationTests|FullyQualifiedName~PhaseTreeRoundTripTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7201SystemUsingDirectivesMustBePlacedBeforeOtherUsingDirectivesAnalyzerTests"
scripts/test.sh --project architecture
```

On this head:
- the formatter filter runs 175 tests: 45 fail, all of them the phase-level tests listed above as failing now, and 130 pass;
- RH7201: 36 passed;
- architecture: 282 passed. `EveryRequirementOfAnEnforcedSpecIsCovered` now passes.

## Follow-up candidates

_None._ The FMT-PIPE-021 example (*Not covered* item 1) is inside this run's scope.
