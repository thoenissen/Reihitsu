Role: test implementer
Commit: 1208f375cde696147eb94673accbe3c17cabefc4
Verdict: tests written

Test files, all in `tests/Reihitsu.Analyzer.Test/Formatting/`: three new classes `RH5405…`, `RH5406…`, and `RH5407…ConditionalDirectiveTests`, and changes in the two existing classes `RH5406…AnalyzerTests` and `RH5407…AnalyzerTests`.

## Tests

Every test runs under LF and CRLF, except `NoFixIsOfferedForAConditionalGroupThatStartsInFrontOfTheBody` (existing, LF).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzerTests.NoFixIsOfferedForAConditionalGroupThatEndsBehindTheBody` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | green |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzerTests.NoFixIsOfferedForAConditionalGroupThatStartsInFrontOfTheBody` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | green |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzerTests.NoFixIsOfferedForAConditionalGroupWhollyInsideTheBody` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzerTests.NoFixIsOfferedForDisabledTextOfTheBody` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5407UseBracesConsistentlyAnalyzerTests.NoFixIsOfferedForAConditionalGroupThatEndsBehindAnElseBody` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | green |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.FixIsOfferedOnlyForTheInnerBodyInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyRemainingDiagnostics` | red |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.FixIsOfferedForTheInnerBodyOfALoopInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.NoFixIsOfferedForNestedIfsOnOneLineInFrontOfAnIfDirective` | SHARED-BRACE-003, SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.NoFixIsOfferedForAnEmptyStatementThatEndsACallInAnotherBuild` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.FixIsOfferedForTheElseBehindAHeaderWithAConditionalGroupAndForAHeaderWithAPragmaPair` | SHARED-BRACE-004 | `VerifyRemainingDiagnostics` | red |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.NoFixIsOfferedForABodyOnTheLastLineOfAHeaderWithAConditionalGroup` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.NoFixIsOfferedForAConditionalGroupDirectlyBehindTheIfKeyword` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.NoFixIsOfferedForAnElseIfWithAConditionalGroupInItsCondition` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.FixIsOfferedForAnIfBehindAConditionalGroup` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.FixIsOfferedForBothIfsAroundAnElseInAConditionalGroup` | SHARED-BRACE-004 | `VerifyEachCodeFixWithEndOfLine` | green |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.FixIsOfferedForTheLastElseIfInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.FixIsOfferedForTheLastElseInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5405BracesMustNotBeOmittedConditionalDirectiveTests.FixAllBracesTheBodiesInsideAndBesideABodyInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyRemainingDiagnostics` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForABodyThatEndsInAnIfInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForBodiesThatEndInAnIfOrATryInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedInFrontOfAGroupTheBuildCompiles` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedInFrontOfAnEmptyGroup` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedWhereTriviaStandsInFrontOfTheIfDirective` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForAnElseIfLadderThatEndsInAnIfWithoutElse` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForAStatementWhoseOwnBodyEndsInAnIf` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForAnIfWhoseElseEndsInAnIf` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForATryInFrontOfAnUncompiledFinally` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForATryInFrontOfAnUncompiledCatch` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForATryWithAFinallyInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForATryAsTheBodyOfAnElse` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.FixIsOfferedInFrontOfAnIfDirectiveBehindAnElseAndInFrontOfTheElseDirectiveOfTheOwnGroup` | SHARED-BRACE-004 | `VerifyEachCodeFixWithEndOfLine` | green |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.FixIsOfferedWhereALaterBranchOfTheOwnGroupHoldsANestedIfDirective` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.FixIsOfferedInFrontOfTheElifAndTheEndIfDirectiveOfTheOwnGroup` | SHARED-BRACE-004 | `VerifyEachCodeFixWithEndOfLine` | green |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedWhereAFurtherGroupStartsBehindTheOwnGroup` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedWhereANestedGroupStartsDirectlyBehindTheBody` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.FixIsOfferedForABodyThatEndsInAnIfInFrontOfAPragmaDirective` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.FixIsOfferedInFrontOfAnIfDirectiveForABodyThatEndsWithTheBlockOfALoop` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.FixIsOfferedInFrontOfAnIfDirectiveForABodyThatEndsWithTheSwitch` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.FixIsOfferedInFrontOfAnIfDirectiveForABodyThatEndsWithTheDoStatement` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.FixIsOfferedInFrontOfAnIfDirectiveForABodyThatEndsWithTheCallWithALambda` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForATopLevelBodyInFrontOfAnIfDirectiveAtTheEndOfTheFile` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.FixIsOfferedForATopLevelLoopInFrontOfAnIfDirectiveAtTheEndOfTheFile` | SHARED-BRACE-004 | `Verify` | green |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForAConditionalGroupInFrontOfAnElseOrInAnArgumentListOfTheBody` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForAConditionalGroupBehindTheElseInsideTheBody` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForAConditionalGroupInTheBlockOfALambdaInTheBody` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForAConditionalGroupInTheBlockOfTheBody` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.NoFixIsOfferedForAMultiLineBodyBehindAHeaderWithAConditionalGroup` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsConditionalDirectiveTests.FixAllBracesTheBodiesInsideAndBesideABodyInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyRemainingDiagnostics` | red |
| `RH5407UseBracesConsistentlyConditionalDirectiveTests.NoFixIsOfferedForATryInFrontOfAnIfDirectiveAndTheElse` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5407UseBracesConsistentlyConditionalDirectiveTests.NoFixIsOfferedForAnElseBodyThatEndsInAnIfInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5407UseBracesConsistentlyConditionalDirectiveTests.NoFixIsOfferedForATryAsTheBodyOfAnElseInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5407UseBracesConsistentlyConditionalDirectiveTests.NoFixIsOfferedForAnElseBodyWithAConditionalGroupInside` | SHARED-BRACE-004 | `VerifyNoCodeFixIsOffered` | red |
| `RH5407UseBracesConsistentlyConditionalDirectiveTests.FixIsOfferedForAnElseBodyInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5407UseBracesConsistentlyConditionalDirectiveTests.FixIsOfferedForAnElseBodyBehindAnIfWithConditionalGroupsInItsHeaderAndItsBody` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5407UseBracesConsistentlyConditionalDirectiveTests.FixIsOfferedForAnIfBodyInFrontOfAnElseWithAConditionalGroupInItsBody` | SHARED-BRACE-004 | `VerifyCodeFixWithEndOfLine` | green |
| `RH5407UseBracesConsistentlyConditionalDirectiveTests.FixAllBracesTheElseBodiesBesideOneInFrontOfAnIfDirective` | SHARED-BRACE-004 | `VerifyRemainingDiagnostics` | red |

`FixAllCorrectsEveryDiagnostic` of the three new classes (inherited, tagged SHARED-FIX-001 and SHARED-FIX-002) is a green guard: an `#if` stands behind each of two bodies that end in neither an `if` nor a `try`.

Result of the last run: 85 of 397 failed, 312 passed. 75 failures are "No code fix may be offered for the diagnostic …"; the other 10 are the five partial-result tests (two line endings each), whose only difference from the expected text is the pair of braces around the withheld body. `scripts/test.sh --project architecture`: 368 passed, 0 failed; `EveryRequirementOfAnEnforcedSpecIsCovered` is green now. It ran before the last edit, which only added one diagnostic marker and changed a summary.

### Existing tests changed

- `RH5406…AnalyzerTests.FixIsOfferedForAConditionalGroupWhollyInsideTheBody` became `NoFixIsOffered…`: expectation reversed, tag SHARED-BRACE-003 to SHARED-BRACE-004.
- `RH5406…AnalyzerTests.FixIsOfferedForDisabledTextOfTheBodyWithTheLineEndingOfTheDocument` became `NoFixIsOfferedForDisabledTextOfTheBody`: expectation reversed, tag SHARED-FIX-008 to SHARED-BRACE-004.
- `RH5406…AnalyzerTests.NoFixIsOfferedForAnotherLineBreakInsideDisabledTextOfTheBody`: removed (decision 6).
- `NoFixIsOfferedForAConditionalGroupThatEndsBehindTheBody`, `…ThatStartsInFrontOfTheBody` (RH5406), `…ThatEndsBehindAnElseBody` (RH5407): tag only, SHARED-BRACE-003 to SHARED-BRACE-004.
- No other test of RH5405, RH5406, or RH5407 holds a conditional directive whose result the change alters: the rest of the three existing classes was run and needs no change.

## Not covered, and why

- SHARED-BRACE-003, `#pragma` pair wholly inside the body: pinned by `RH5406…AnalyzerTests.FixIsOfferedForAPragmaWarningPairWhollyInsideTheBody`.
- SHARED-FIX-008, new example: pinned on both sides in `RH7107PropertyAccessorsMustFollowOrderAnalyzerTests` (run, green).
- SHARED-BRACE-004, the RH5406 report on the result of the RH5405 example: the same shape as `NoFixIsOfferedForABodyThatEndsInAnIfInFrontOfAnIfDirective`.
- A directive between the header and the body: pinned by the SHARED-BRACE-003 tests of the three existing classes.
- Formatter output, idempotency, node-level entry points: unchanged by the run; every FMT-STRUCT-003 condition is pinned by `EmbeddedStatementConditionalDirectiveTests` and `DirectivePreservationTests` in `Reihitsu.Formatter.Test`. Run on this head: 82 passed, 0 failed.
- The shared owner in `Reihitsu.Core` (decision 5): no direct Core test, because its member does not exist yet; the fix tests here and the formatter tests above reach it from both callers.
- FC-046, *Cost on the analyzer path*: no test. `TryCreateChanges` already walks the trivia of the whole root once per diagnostic (`SyntaxTriviaUtilities.SplitsDirectivePair`), and a check of the header and body and of the ancestors of the last token stays below that walk. This holds only while the new check visits each node of the body or of that ancestor chain at most once per diagnostic and does not recurse per nesting level.
- FC-006, FC-018, FC-022 to FC-025, FC-029, FC-036, FC-038 to FC-045, FC-010 to FC-014: not reached; the change withholds a fix and builds no new code, name, column, or declared shape.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5405|FullyQualifiedName~RH5406|FullyQualifiedName~RH5407|FullyQualifiedName~RH7107"`
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~EmbeddedStatement|FullyQualifiedName~DirectivePreservation"` (guards for the moved formatter code)
- `scripts/test.sh --project architecture`

## Follow-up candidates

_None._
