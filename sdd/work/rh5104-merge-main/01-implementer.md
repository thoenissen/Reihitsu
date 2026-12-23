Role: implementer
Commit: the merge commit that adds this file
Verdict: tests pass, except 2 RH6009 cases that also fail on origin/main (0e7e719) without this branch

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Core/CommentPositionUtilities.cs` | Conflict resolved: `GetDocumentingCommentsStart` of `main` is the one walk, and `GetDocumentationStartIndex` of this branch is gone. It takes the check for a documentation comment as a parameter, which this branch's walk had. The declaration is checked before the comments are scanned, as on `main`. | SHARED-COMMENT-001 |
| `src/Reihitsu.Analyzer/Core/CommentBlockLines.cs` | Passes `IsDocumentationComment`, so RH3201 decides as on `main`. | RH3201-002 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5104CommentsMustBeOnTheirOwnLineAnalyzer.cs` | Uses the position instead of the index and passes `SyntaxTriviaUtilities.IsDocumentationCommentTrivia`, so `/***` stays a `/* */` comment. | RH5104-009 |

## Policy owners
`rg "GetDocumentingCommentsStart|GetDocumentationStartIndex" src`: one owner, `CommentPositionUtilities.GetDocumentingCommentsStart`; callers are `IsDocumentingComment`, `CommentBlockLines`, and the RH5104 analyzer.

## Production diff size
Against origin/main, `src`: 4 files changed, 124 insertions(+), 66 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
All in Debug.
- `--project analyzer`, filter on the rules that use `CommentPositionUtilities` directly or through a base or helper (RH3201, RH5033-RH5049, RH5104, RH5110, RH520x, RH530x, RH541x, RH7304, RH7501), its own tests, and the analyzer tests the merged commits changed (RH2001, RH3004, RH3202, RH5111, RH5112, RH60xx, RH7101, SpacingNextToComments): 5803 passed, 2 failed of 5805.
- `--project cost`, filter RH5104, RH3201, CommentPosition, SpacingAnalysisCost: 19 passed.
- `--project architecture`: 367 passed.
- `--project analyzer --filter "FullyQualifiedName~RH6009"` in a clean worktree of origin/main: the same 2 failed, 19 passed of 21.

## Disputed tests or scope
`RH6009OpeningBracesMustBeSpacedCorrectlyFormatterTests.VerifyFormatterSeparatesThePropertyPatternBraceFromACommentBehindABracket`, both data rows, came with thoenissen/Reihitsu#2445. It expects RH6009 on the brace in `(/* c */{ })`. SHARED-SPACING-001 and RH6009-001, changed by thoenissen/Reihitsu#2440, say that a space missing next to a comment is not reported, and the analyzer reports nothing. The specs and the test disagree; the test looks outdated. Not changed: the task allows no change to a test assertion, and the default run fails until it is decided.

## Architecture findings
_None._

## Follow-up candidates
_None_ beyond the disputed test.
