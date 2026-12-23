Role: test implementer
Commit: 37d1a3b6f1bd924e18b823f78302edee4e7156fb
Verdict: tests written

The merge of `main` (51ea99d) is resolved and committed. No test was added and no expectation changed. No production file was edited by hand.

## Resolution

In all 22 conflict hunks, `main` only re-wrapped lines. This branch had replaced the re-wrapped code: a `Verify` without a diagnostic stands where the withheld-fix assertions stood. So each hunk takes this branch's side, and `main`'s layout stays in the rest of each file.

| File | Hunks |
|---|---|
| `RH6003SemicolonsMustBeSpacedCorrectlyAnalyzerTests.cs` | 4 |
| `RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzerTests.cs` | 1 |
| `RH6008ClosingSquareBracketsMustBeSpacedCorrectlyAnalyzerTests.cs` | 2 |
| `RH6011OpeningGenericBracketsMustBeSpacedCorrectlyAnalyzerTests.cs` | 4 |
| `RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzerTests.cs` | 3 |
| `RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyAnalyzerTests.cs` | 3 |
| `RH6015NullableTypeSymbolsMustNotBePrecededBySpaceAnalyzerTests.cs` | 2 |
| `RH6017IncrementAndDecrementSymbolsMustBeSpacedCorrectlyAnalyzerTests.cs` | 2 |
| `RH6021ColonsMustBeSpacedCorrectlyAnalyzerTests.cs` | 1 |

Merged without a conflict and changed on both sides: the test files of RH6009, RH6010, RH6016, and RH6020, `CostTestCategoryTests.cs` (this branch's `SpacingAnalysisCostTests` entry is kept), and five production files.

For all 19 C# files both sides changed, a comparison without whitespace, plus one of the string literals with their whitespace, shows that `main` equals the merge base and that the merged file equals this branch.

`main` changed more than layout only in `sdd/specs/README.md` and `sdd/specs/requirement-ids.txt`, which merged without a conflict; this branch's changes to both are intact.

## Tests

| Run | Passed | Failed |
|---|---|---|
| Analyzer: RH6001 to RH6022, `SpacingNextToComments`, `RemoveWhitespaceRun` | 517 | 0 |
| Analyzer: RH6023, RH6024 | 76 | 0 |
| Core: `AdjacentTokenSpacing` | 65 | 0 |
| Architecture | 367 | 0 |

## Not covered, and why

The formatter was not run: wrapping this branch's own lines is the cleaner's step. The full test set runs in CI.

## Commands

- `scripts/build.sh --no-install`: 0 warnings, 0 errors
- `scripts/test.sh --no-install --no-build --project analyzer --filter "<FullyQualifiedName~ of each class named above>"`
- `scripts/test.sh --no-install --no-build --project core --filter "FullyQualifiedName~AdjacentTokenSpacing"`
- `scripts/test.sh --no-install --no-build --project architecture`

## Follow-up candidates

_None._
