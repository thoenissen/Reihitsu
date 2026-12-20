Role: test implementer
Commit: (this commit)
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It carried the lead's decisions 8 and 9 (00-lead.md), which I followed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Analyzer.Test/Formatting/RH7310EmptyRegionsShouldBeRemovedAnalyzerTests.CodeFixKeepsASingleBlankLineAndRemovesADoubledOneBetweenMembers` | SHARED-FIX-007 (unchanged tag) | `Verify` + `AssertFormattingChangesNothing` | fixture (`RegionsBetweenMembersTestCode` / `…FixedCode`) follows the new SHARED-FIX-007 example: `const int A = 1;`, `static int s_b;`, `int _c;`; output keeps one blank line between each — pass (was red) |
| `RH7310…CodeFixKeepsASingleBlankLineAndRemovesADoubledOneBetweenMembersWithCarriageReturnLineFeed` | SHARED-FIX-007 | same, CRLF | same fixture — pass (was red) |
| `RH7310…CodeFixRemovesTheRegionAndTheBlankLinesAfterIt` | RH7310-004, SHARED-FIX-007 (unchanged tags) | `Verify` | follows the new RH7310-004 example: `int _a;` becomes `const int A = 1;` — pass |
| `RH7310…CodeFixRemovesTheRegionWithCarriageReturnLineFeed` | RH7310-004, SHARED-FIX-008 (unchanged tags) | `ApplyCodeFixAsync` | same change, CRLF — pass |
| `Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests.FixRemovesTheSemicolonOfALaidOutNestedTypeInFrontOfAnotherMember` (LF, CRLF) | RH5404-003 (unchanged tag) | `VerifyCodeFixWithEndOfLine` | expected now holds a blank line between `}` of the laid-out `class I` and `int  _y;` (decision 9); summary rewritten to say so — pass (was red) |
| `RH5404…NestedTypeSemicolonTests.VerifySpecificationExampleOfAMemberBehindNestedTypesThatLoseAndKeepTheirCodeIsFixed` (LF, CRLF) — new | RH5404-003 | `VerifyEachCodeFixWithEndOfLine` | the new RH5404-003 H/J example, both sides of the condition: `H` (nested `I` laid out, semicolon gone, blank line in front of `int  _y;`) and `J` (nested `K` keeps its code and semicolon, `int  _y;` directly behind it, no blank line) — pass |
| `Analyzer.Test/Clarity/RH3005UseReadableConditionsAnalyzerTests`: `ConstantLeftArgumentBeforeAGreaterThanArgumentIsReportedWithoutACodeFix`, `ConstantLeftArgumentWhoseSwapStillReadsAsAComparisonIsFixed`, `ConstantLeftArgumentBeforeAGreaterThanOrEqualArgumentIsFixed`, `ConstantLeftArgumentWithAnAdditionBeforeAGreaterThanArgumentIsFixed`, `FixAllLeavesAComparisonThatWouldReadAsAGenericNameReported`, `FixAllLeavesTheComparisonThatWouldCompleteAGenericReadingReported`, `FixAllSwapsComparisonsThatTogetherStillReadAsComparisons` | RH3005-008 (and SHARED-FIX-002 where already tagged; tags unchanged) | `Verify` / `VerifyNoCodeFixIsOffered` | test and fixed code: a blank line between `const int Max = 1;` and `int G;`, as in the changed RH3005-008 examples (13 occurrences) — pass |

Which requirement the RH3005 tests mirror: 13-spec-author.md names "RH3005-005/008". The RH3005-005 section (spec lines 496–545) holds no `const` field and was not changed by e85f6254; every changed block from spec line 607 on belongs to RH3005-008. So the updated tests are the RH3005-008 ones, all the tests in the file that write `const int Max = 1;` directly above `int G;`.

## Not covered, and why
- `RH7310…CodeFixKeepsTheBlankLineInFrontOfTheRemovedRegionWhereTheRemovalJoinsBlankLines` keeps `int _a;`. It mirrors no spec example and does not assert formatter stability; its subject is which whitespace-only blank line stays.
- RH5404 J side alone (nested type that keeps its code, then a member) was not pinned by any existing test (`rg "int  _y" tests/Reihitsu.Analyzer.Test/Formatting/RH5404*`: only the H-side test and an unrelated attribute test), so the new spec-example test covers it. The H side is pinned twice now (the updated test and the spec example), which matches how the file already pairs a single-case test with a spec-example test.
- The new RH5404 test passes on the current head: the code already writes these outputs (12-implementer.md); the test pins the spec example, it does not drive a change. The updated H-side test was red before the change (decision 9).
- Other RH3005 tests that still write `const int Two = 2;` directly above `int _a;` (`RH3005UseReadableConditionsOperandLayoutTests`, e.g. lines 87, 353, 546, 607, 666) are outside the list 13 gave; they do not assert formatter stability and pass either way. Left as written.
- Failure classes: the change is test-only and follows spec examples; no production condition moved in this round, so no new matrix cells.

## Commands
```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests|FullyQualifiedName~RH7310EmptyRegionsShouldBeRemovedAnalyzerTests|FullyQualifiedName~RH3005UseReadableConditionsAnalyzerTests"
```
Focused: Passed 164 / Failed 0.

Whole-project runs (Debug, as the lead asked; Release fails on the known RH7103 at `BlankLineEditor.cs:346`, which is the cleaner's):
- formatter: Passed 10498 / Failed 0
- analyzer: Passed 16901 / Failed 0 (16895 + 4 previously red now green, + 2 new rows)
- cli: Passed 509 / Failed 0 / Skipped 1
- architecture: Passed 311 / Failed 0

## Follow-up candidates
_None._
