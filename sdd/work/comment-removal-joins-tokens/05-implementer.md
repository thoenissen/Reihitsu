Role: implementer
Commit: c69d4ba
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider.cs` | New guard `SeparatesTokensThatWouldMerge`, called in `RegisterCodeFixesCoreAsync`: no fix when the comment stands on one line, the token in front ends at the comment, the token behind starts right behind the spaces removed with it, and `TokenSeparationUtilities.WouldMergeIntoOneToken` says the two merge | RH5104-012, SHARED-FIX-003 |
| the same | `GetTokenInFrontOfComment` extracted from `GetCodeInFrontOfComment` and `StandsDirectlyBehindLiteral`, which held the same lookup; the guard is its third caller. No behavior change | none |

## Policy owners
`rg -n "WouldMergeIntoOneToken|KeepsTheTokensApart|ParsesAsWritten" src`
- Whether two tokens merge when they touch: `TokenSeparationUtilities` in `Reihitsu.Core`, reused unchanged (decision 6).
- Whether a rewritten document parses as written: `RewriteParseUtilities.ParsesAsWritten`, wrapped by RH3201's private `KeepsTheTokensApart`; neither used nor changed (decision 6).
- Which spaces are removed behind the comment: `SkipTrailingHorizontalWhitespace` in the provider, which `GetCommentRemoval` and the guard both call.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`:  1 file changed, 47 insertions(+), 13 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5104"`: 25 failed, 385 passed, 410 total, the counts the handover names.
- After the change, the same command: 0 failed, 410 passed.
- `scripts/test.sh --configuration Debug --project cost --filter "FullyQualifiedName~RH5104"`: Passed! - Failed: 0, Passed: 10, Skipped: 0, Total: 10, Duration: 6 s - Reihitsu.Analyzer.Test.dll (net11.0)
- `scripts/test.sh --configuration Debug --project architecture`: 0 failed, 368 passed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
