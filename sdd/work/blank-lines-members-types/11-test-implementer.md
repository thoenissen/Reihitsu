Role: test implementer
Commit: b34e378f
Verdict: tests written (23 of 27 updated; 4 left as written and reported, see *Not covered, and why*)

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It carried one premise I did not follow in every case: that all 27 failures are stale against FMT-BLANK-021/022. 23 are stale. For the other 4, the expected value does not follow from those requirements, so I left them as written: RH5404 (2 rows) and RH7310 (2 tests).

## Tests
Each change adds only the blank line that FMT-BLANK-021 (two members) or FMT-BLANK-021/022 (two different field groups) requires. Nothing else changed, so each test still checks what it checked before. No requirement tags were added or removed.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Formatter.Test/Integration/PhaseCombinationTests.StructuralTransformThenBlankLine` | — (existing tags unchanged) | phases run by hand | expected: a blank line between methods `M` and `N` (FMT-BLANK-021) — pass |
| `PhaseCombinationTests.AllMainPhasesCombined` | — | phases run by hand | expected: a blank line between `}` of `M` and `void N()` — pass |
| `Formatter.Test/Unit/ReihitsuFormatterLineEndingTests.UnicodeTerminatorsThatOutnumberCarriageReturnLineFeedGiveLineFeed` (3 rows) | FMT-PIPE-007 (unchanged) | `AssertFormatted` | expected: `}\n\n    int x;` (method, then field) — pass |
| `ReihitsuFormatterLineEndingTests.UnicodeTerminatorsThatTieWithCarriageReturnLineFeedGiveCarriageReturnLineFeed` (3 rows) | FMT-PIPE-007 (unchanged) | `AssertFormatted` | expected: `}\r\n\r\n    int x;` — pass |
| `Formatter.Test/Regression/Structural/UnionDeclarationStructuralTests.EmptyUnionBodiesOnOneAndTwoLinesBecomeASemicolon` | FMT-STRUCT-017 (unchanged) | `AssertRuleResult` | expected: a blank line between the two top-level unions (type declarations, FMT-BLANK-021) — pass |
| `Analyzer.Test/Formatting/RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests.VerifyFixBehind*MatchesFormattingTheDocument` (5 tests) | RH5111-006 (unchanged) | `VerifyCodeFixMatchesFormatter` | input: `class A` gets a blank line between field `B`, the indexer, field `C`, and method `N`. These are FMT-BLANK-021 gaps: the indexer stands between the two fields, so they are not adjacent. The fix-equals-formatted-document check is unchanged — pass |
| `Analyzer.Test/Formatting/RH7101DoNotCombineFieldsAnalyzerTests.FixFormatsTheInitializersOfTheFieldsItCreates` | RH7101-004 (unchanged) | `Verify` + `AssertFormattingChangesNothing` | source and fixed source: a blank line between `private static bool _f;` and `private Action _a …`. Static fields and instance fields are different groups (FMT-BLANK-022, C1 A). The fix does not touch that gap — pass |
| `Analyzer.Test/Clarity/RH3005UseReadableConditionsMultiLineOperandsTests.SpecExampleALineBreakBetweenTheLeftOperandAndTheOperatorKeepsTheFixOffered` (LF, CRLF) | RH3005-011 (unchanged) | `AssertFormattingChangesNothing` + `VerifyCodeFixWithEndOfLine` | test and fixed code: a blank line between `const int Two = 2;` and `int _a;` (constants and instance fields are different groups) — pass |
| `RH3005UseReadableConditionsMultiLineOperandsTests.FixIsOfferedWhenALineBreakStandsBetweenTheOperatorAndARightOperandOnOneLine` (LF, CRLF) | RH3005-011 (unchanged) | same | same change — pass |
| `Analyzer.Test/Clarity/RH3005UseReadableConditionsOperandLayoutTests.FixLaysOutARightOperandAsFormattingWhereAJoinMovesALaterLineLeftOfTheStatement`, `…WhereALineBreakBehindAConditionalAccessIsRemoved`, `FixOfAComparisonInAReturnStatementMovesTheRightOperandsLaterLine` (LF, CRLF each) | RH3005-009 (unchanged) | `VerifyCodeFixLaysOutAsFormatter` | test and fixed code: a blank line between the last `const int …;` and `int _a;` — pass |

## Not covered, and why
The two expectations below do not follow from the spec, so I left them as written.

- **`Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests.FixRemovesTheSemicolonOfALaidOutNestedTypeInFrontOfAnotherMember` (LF, CRLF): the test stands, and the code is wrong.**
  - Observed: the fix now writes a blank line between nested `class I { … }` (its semicolon removed) and `int  _y;`.
  - The expectation follows from requirements this run left unchanged:
    - RH5404-003: "No blank line is inserted between two members, and the blank lines between them stay as written."
    - FMT-PIPE-035, *Blank lines between parts*: "MUST stay as written: the entry point inserts none and removes none there."
  - The run's own handovers say the same thing. 01-spec-author.md (line 34, line 344) records that RH5404-003 is not changed. 02-skeptic.md (lines 119, 133) says the parts-based fixes "must stay, output unchanged".
  - The defect is in the path where the nested type does not keep its code (the semicolon is removed per FMT-STRUCT-031). Other RH5404 tests with two members pass.
  - This goes to the implementer.
- **`Analyzer.Test/Formatting/RH7310EmptyRegionsShouldBeRemovedAnalyzerTests.CodeFixKeepsASingleBlankLineAndRemovesADoubledOneBetweenMembers` and `…WithCarriageReturnLineFeed`: the spec contradicts itself, so the lead decides.**
  - The fixture is the SHARED-FIX-007 example (`sdd/specs/shared/code-fixes.md`, around line 1623, "a removed region between two members"). Its output is `int _a;`, blank, `int _b;`, blank, `int _c;`. `Verify` still passes against it.
  - SHARED-FIX-007 also requires that "formatting the result changes nothing in that code". The gaps the fix changes are exactly those blank lines between undocumented instance fields of one group, and FMT-BLANK-022 now removes them.
  - So the unchanged spec example and the requirement it illustrates now disagree. No single expected value follows.
  - Suggested resolution, internal only: the spec author changes the example's members to members of different groups or kinds, for example methods, or `int _a;` / `static int s_b;` / `const int C = 1;`. The fix does not depend on member kind. The test fixture then follows the new example.
  - The alternative is that the RH7310 fix removes those blank lines. That changes the fix's visible output and would be a maintainer question.

Also noted, with no test change needed: the RH3005 spec examples (`sdd/specs/analyzer/RH3005.md` lines 145, 178, 214, 243, 417, 450, 471) still write `const int Two = 2;` directly above `int _a;`. That stays correct for the fix, which does not touch the gap. The tests named "SpecExample…" now differ from the example by that one blank line, because they also assert formatter stability. The spec checker may want the examples to match.

## Commands
```shell
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~PhaseCombinationTests|FullyQualifiedName~ReihitsuFormatterLineEndingTests|FullyQualifiedName~UnionDeclarationStructuralTests"
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests|FullyQualifiedName~RH7310EmptyRegionsShouldBeRemovedAnalyzerTests|FullyQualifiedName~RH7101DoNotCombineFieldsAnalyzerTests|FullyQualifiedName~RH3005UseReadableConditions"
```

Whole-project runs (Debug, as the lead asked):
- formatter: Passed 10498 / Failed 0
- analyzer: Passed 16895 / Failed 4 (the RH5404 LF/CRLF rows and the two RH7310 tests above)
- cli: Passed 509 / Failed 0 / Skipped 1
- architecture: Passed 311 / Failed 0

Build note for the cleaner: the Debug build warns `RH7103` (static elements before instance elements) at `src/Reihitsu.Formatter/Pipeline/BlankLines/Utilities/BlankLineEditor.cs(346,24)`. The warning is in production code from round 10.

## Follow-up candidates
_None._ The RH3005 spec-example note is for the spec checker within this run.
