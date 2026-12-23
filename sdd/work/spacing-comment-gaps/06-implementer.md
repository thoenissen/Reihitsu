Role: implementer
Commit: ec329b7
Verdict: test disputed

No intended fix, cause, or hoped-for verdict was in the prompt. The production change is complete. 17 test cases stay red because of how the tests are written, not because of the behavior they describe; with the corrections under *Disputed tests or scope*, made locally and reverted, all 593 pass.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/AdjacentTokenSpacingUtilities.cs` | New `TouchesCommentInFront` and `TouchesCommentBehind` are the one decision whether the whitespace next to a token ends at a comment. New `GetWhitespaceBehind` replaces seven private loops. The two `Determine…Spacing` methods read the decision | SHARED-SPACING-001, SHARED-SPACING-002, RH6016-001, RH6016-002, RH6016-005, RH6021-001, RH6021-002, RH6021-005 |
| `src/Reihitsu.Analyzer/Core/SameLinePrecedingWhitespaceAnalysis.cs` | New `GetSpan` overload for a token, which returns nothing when a comment touches the run | SHARED-SPACING-001 |
| RH6003, RH6011, RH6012, RH6014, RH6015 analyzers | Pass the token to `GetSpan` | their -001 |
| RH6008, RH6017 analyzers | Use the same `GetSpan`; their own condition on the line of the token before is unchanged | their -001 |
| RH6006, RH6007, RH6013, RH6018, RH6019, RH6020, RH6022 analyzers | Private loop replaced by `GetWhitespaceBehind` | their -001 |
| RH6001, RH6005, RH6009, RH6010 analyzers | A side that touches a comment misses no space | RH6001-001, RH6005-001, RH6009-001, RH6010-001 |
| RH6002 analyzer and code fix | `AnalyzeSpacing`, which both use, takes the source text and leaves a side with a comment as written | RH6002-004, RH6002-006 |
| RH6016, RH6021 code fixes | Comments only; the changed results come from `AdjacentTokenSpacingUtilities` | RH6016-005, RH6021-005 |

RH6004, RH6023, RH6024, `CommaSpacingUtilities`, `SetTrailingWhitespace`, and the formatter are unchanged.

## Code owners

For the `Code owners` row of `sdd/specs/shared/spacing-next-to-comments.md` and its row in `sdd/specs/README.md` (not edited here): `AdjacentTokenSpacingUtilities`, which holds the decision, and `SameLinePrecedingWhitespaceAnalysis`, which applies it to the whitespace in front of a token. No new type.

## Policy owners

`rg -n "SyntaxFacts.IsWhitespace|TouchesComment|GetWhitespaceBehind|sourceText\[(end|start)\] == ' '" src`

- Does the whitespace next to a token end at a comment: `AdjacentTokenSpacingUtilities` only.
- Run of spaces and tabs behind a token: `AdjacentTokenSpacingUtilities.GetWhitespaceBehind` only, for the spacing rules. The copies outside them are in `squad/deferred/horizontal-whitespace-skip-copies.md`; none of its listed places was removed, so the entry stays.
- Run in front of a token: `SameLinePrecedingWhitespaceAnalysis.GetSpan`, now also for RH6008 and RH6017.

## Production diff size

` 24 files changed, 197 insertions(+), 140 deletions(-)`. No new type; three new public methods.

## Deleted special cases

_N/A._

## Tests run

- Before the change, the focused run below: 103 failed, 490 passed, 593 total. The failures are the 103 of 05-test-implementer.md; its 503 total differs, the filter also selects other classes.
- `scripts/test.sh --configuration Debug --project analyzer --filter "ClassName~RH600|ClassName~RH601|ClassName~RH602|ClassName~RemoveWhitespaceRun|ClassName~SpacingNextToComments"`: 17 failed, 576 passed, 593 total.
- The same with the test corrections below, since reverted: 593 passed.
- `scripts/test.sh --configuration Debug --project core --filter "ClassName~AdjacentTokenSpacing|ClassName~FormattingTextAnalysis"`: 20 passed.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed.
- `scripts/format.sh` over the changed files: 0 of 24 changed.

## Disputed tests or scope

No assertion about behavior is disputed; these cannot pass whatever the production code does.

1. `SpacingNextToCommentsTests.VerifyGapWithACommentBehindTheTokenIsNotReported`, row `("RH6005", "class C# { public static explicit operator@long(C# a) => 0; }", "")` (1 case). Its control with an empty gap writes `operatorlong`, one identifier, so the fixture does not compile. The comment cells of the row pass. Correction tried: `explicit operator@(int, int)(C# a) => default;`.
2. `VerifyCodeFixWithEndOfLine` on a source with several diagnostics (14 cases, LF and CRLF). The helper applies one fix and compares the result with the text in which all are fixed; its sibling says "use VerifyCodeFixWithEndOfLine for one". The markup-based verification in front of that comparison passes. Correction tried: `VerifyEachCodeFixWithEndOfLine`. The tests:
   - RH6002 `VerifyFixCorrectsOnlyTheSideWithoutAComment`, `VerifyFixOfAnAlignmentCommaCorrectsOnlyTheSideWithoutAComment`, `VerifyFixKeepsACommentThatEndsOrSpansTheLine`
   - RH6016 `VerifyFixCorrectsOnlyTheSideWithoutAComment`, `VerifyFixKeepsACommentThatSpansTheLineOfTheSymbol`
   - RH6021 `VerifyFixCorrectsOnlyTheSideWithoutAComment`, `VerifyFixKeepsACommentThatSpansTheLineOfTheColon`
3. RH6016 `VerifyFixAllClosesTheGapBetweenTwoSymbolsNextToComments` (2 cases). `VerifyFixAllInOneIterationWithEndOfLine` applies one fix per marked diagnostic, three here, but the fix of the first `?` also removes the report of the `.` behind it, so the third finds nothing to fix. Correction tried: `Verify(ConvertEndOfLine(testData, endOfLine), ConvertEndOfLine(fixedData, endOfLine), test => test.NumberOfFixAllIterations = 1)`, which no longer checks the raw line endings.

Scope: three new public members in `Reihitsu.Core`, which no Core test covers directly; the Analyzer tests cover them. `AdjacentTokenSpacingUtilitiesTests` would be the place for direct ones.

## Architecture findings

_None._ Decision 3 of `00-lead.md` is implemented: no rule has a copy of the check.

## Follow-up candidates

_None._
