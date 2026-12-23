Role: test implementer
Commit: merge of origin/main (2ad336e) into 5389934, not committed yet
Verdict: tests written

## Tests

Conflict in `RH5108ParameterListMustFollowDeclarationAnalyzerTests`: both sides added tests at the same place, so both blocks stay, unchanged. No other test file changed.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixIsWithheldForATabInFrontOfALaterLineOfAParameter` (this run) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `ARawStringThatWouldStartLeftOfColumnZeroKeepsItsValue` (this run) | FMT-PIPE-035, SHARED-FIX-013, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | green |
| every test origin/main added, from `SpecExampleListsOfPrimaryConstructorsExtensionBlocksAndAnonymousFunctionsAreReported` to `FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves` | as tagged on origin/main | as on origin/main | green |

`FixAlignsAParameterOnOneLineWithATabInFrontOfIt`, which origin/main still holds, stays removed: SHARED-FIX-015 withholds the fix there (`05-test-implementer.md`).

## Fixtures with a tab that came in with origin/main

Searched the lines `git diff 844f4c1...origin/main -- tests` adds for a tab character, `\t`, `\u0009`, `\x09`, and the marker `→`. One fixture holds a tab:

- `ExpressionBodySemicolonCommentTests.EveryFormOfCommentBehindTheSemicolonFollowsTheCreatedClosingBrace`, row "Tab in front of the comment": a formatter test (FMT-STRUCT-006), not a code-fix test. SHARED-FIX-015 is about code fixes only, so its output stays. Green, not changed.

## Not covered, and why

- A tab in a file with one of the parameter lists RH5108 newly reports (class, struct, lambda, anonymous method, extension block, interface): the condition is asked of the diagnostic's document and not of the owner of the list, in `ReihitsuCodeFixProviderBase` for every fix; the withheld test above pins it for RH5108.

## Commands

All passed on the merged tree:

- `scripts/test.sh --project analyzer --filter <the 23 analyzer classes origin/main changed or added>` — 1,131 tests, the classes changed on both sides (RH3202, RH5108, RH5603) included
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111|FullyQualifiedName~RH6023|FullyQualifiedName~RH5601|FullyQualifiedName~RH5108"` — 703 tests
- `scripts/test.sh --project formatter --filter <the 10 formatter classes origin/main changed or added>` — 371 tests
- `scripts/test.sh --project architecture` — 367 tests, `CostTestCategoryTests` (changed on both sides) included
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH8203|FullyQualifiedName~RH8309|FullyQualifiedName~ReportedTabCheckCostTests|FullyQualifiedName~ParameterListLayoutCodeFixCostTests"`

## Follow-up candidates

_None._
