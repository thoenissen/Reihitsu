Role: implementer
Commit: 555d3448
Verdict: test disputed

The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore. It did carry a premise that was partly wrong. The lead's decision 5 ("FMT-BLANK-021/022 give the same outputs, two fields of one group") holds for the two `BlankLinePhaseDocumentationCommentTests`. It does not hold for `StructuralTransformThenBlankLine`. The cleaner placed that test in the same file, but it lives in `tests/Reihitsu.Formatter.Test/Integration/PhaseCombinationTests.cs` and is about two methods, not two fields. See *Disputed tests or scope*.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Utilities/BlankLineEditor.cs` | New `HasCommentStartingItsLine(SyntaxTriviaList, bool)`. It reads the gap with the existing `ReadGapLines` and reports whether a comment of the gap starts its line, either on its own line or glued to the token that starts the token's line. A documentation comment written behind the code in front of the gap does not start its line. | FMT-BLANK-022, FMT-BLANK-012 |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineMemberSpacingRewriter.cs` | `ApplyFieldGroupSpacing`: the "comment in front of the second declaration → blank line above the first comment" branch now applies only when such a comment starts its line. Before, it applied to any comment trivia in the gap. A documentation comment stranded behind the first field now gets no blank line, and the gap stays as written, because the leading blank-line run in front of the comment is empty. Summary updated (FC-031). | FMT-BLANK-022, FMT-BLANK-012 |

## Policy owners
- Gap-line reading: `rg -n "ReadGapLines\(" src` found only `BlankLineEditor`. The new query reuses it instead of a second line scanner.
- Comment predicate: `SyntaxTriviaUtilities.IsCommentTrivia` in `Reihitsu.Core`, reused.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 10 files changed, 706 insertions(+), 59 deletions(-) before this round. This round adds 37 insertions and 4 deletions in 2 files. No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~BlankLine|FullyQualifiedName~PhaseCombinationTests"`: Passed 999 / Failed 2 (`StructuralTransformThenBlankLine`, `AllMainPhasesCombined`, disputed below). `InsertsNoLineBreakInFrontOfSingleLineDocumentationBehindField` and `InsertsNoLineBreakInFrontOfDelimitedDocumentationEndingFieldLine` now pass.
- The whole formatter project (Debug, as the lead directed): Passed 10489 / Failed 9. All 9 are disputed below.
- The whole analyzer project (Debug): Passed 16879 / Failed 20. All 20 are disputed below.
- The whole CLI project (Debug): Passed 509 / Failed 0 / Skipped 1.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 311 / Failed 0.

## Disputed tests or scope
Every remaining failure has the same cause class: **a stale expectation in a test file this branch did not touch** (`git diff origin/main...HEAD` is empty for each file). Each test expects no blank line in a gap where FMT-BLANK-021 now requires one, or keeps blank lines that FMT-BLANK-022 now removes. In every case the formatter's output matches the spec, so the code does not match any of these tests. None of them asserts a requirement this run left unchanged. They go to the test implementer: the expected output, and for the format-is-stable assertions the test input, needs the blank lines of FMT-BLANK-021/022.

Formatter (`tests/Reihitsu.Formatter.Test`):
- `Integration/PhaseCombinationTests.StructuralTransformThenBlankLine` expects `int M() {return 42;}` and `int N() {return 99;}` without a blank line. They are two methods, so FMT-BLANK-021 inserts one.
- `Integration/PhaseCombinationTests.AllMainPhasesCombined`: the same, between methods `M` and `N`.
- `Unit/ReihitsuFormatterLineEndingTests.UnicodeTerminatorsThatTieWithCarriageReturnLineFeedGiveCarriageReturnLineFeed` (3 data rows) and `UnicodeTerminatorsThatOutnumberCarriageReturnLineFeedGiveLineFeed` (3 rows) expect method `M` directly followed by field `int x;`. FMT-BLANK-021 inserts a blank line.
- `Regression/Structural/UnionDeclarationStructuralTests.EmptyUnionBodiesOnOneAndTwoLinesBecomeASemicolon` expects two top-level unions without a blank line. Under FMT-BLANK-021 (#2065, type declarations) they get one.

Analyzer (`tests/Reihitsu.Analyzer.Test`):
- `Formatting/RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests.VerifyFixBehind*MatchesFormattingTheDocument` (5 tests): the source's `class A` writes field, indexer, field, and method without blank lines. `VerifyCodeFixMatchesFormatter` formats the whole document, which inserts FMT-BLANK-021's blank lines, while the fix, scoped to its node, leaves `class A` alone. The input needs the blank lines.
- `Formatting/RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests.FixRemovesTheSemicolonOfALaidOutNestedTypeInFrontOfAnotherMember` (LF, CRLF) expects nested `class I` directly followed by `int _y;`. FMT-BLANK-021 inserts a blank line, since a nested type is a member.
- `Formatting/RH7310EmptyRegionsShouldBeRemovedAnalyzerTests.CodeFixKeepsASingleBlankLineAndRemovesADoubledOneBetweenMembers` and `...WithCarriageReturnLineFeed` assert that `int _a;`, blank line, `int _b;`, blank line, `int _c;` is stable under formatting. These are undocumented instance fields of one group, so FMT-BLANK-022 removes the blank lines. The test's premise ("keeps a single blank line between members") needs members of different groups, or the expectation without blank lines.
- `Formatting/RH7101DoNotCombineFieldsAnalyzerTests.FixFormatsTheInitializersOfTheFieldsItCreates` asserts that `private static bool _f;` directly followed by `private Action _a` is stable. Static and instance fields are different groups (C1), so FMT-BLANK-022/021 insert a blank line.
- `Clarity/RH3005UseReadableConditionsMultiLineOperandsTests.SpecExampleALineBreakBetweenTheLeftOperandAndTheOperatorKeepsTheFixOffered` and `FixIsOfferedWhenALineBreakStandsBetweenTheOperatorAndARightOperandOnOneLine`, and `Clarity/RH3005UseReadableConditionsOperandLayoutTests.FixLaysOutARightOperandAsFormattingWhere*` (2 tests) and `FixOfAComparisonInAReturnStatementMovesTheRightOperandsLaterLine`, LF and CRLF each (10 rows): the input has `const int ...;` directly followed by `int _a;`. Constants and instance fields are different groups, so a blank line is inserted.

My earlier handover (08) reported every touched class green, but it ran only the classes the test implementer had changed, so it missed these untouched tests. Validator note: the self-hosting test project was not run locally (the default run leaves it out).

## Architecture findings
_None._

## Follow-up candidates
_None._
