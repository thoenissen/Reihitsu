Role: implementer
Commit: 08b292f, merged with a10fb12; this file is part of the merge commit
Verdict: tests pass

The conflicts in `src/` are resolved and the merge is concluded. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes

Only what the merge needed beyond taking both sides:

| File | What changed | Requirement |
|---|---|---|
| `RH3201CommentsMustContainTextCodeFixProvider` | Conflict. This branch's removal by the reported span and main's `DetachesDocumentationComment` are both kept. The guard now judges the reported comment by its own start, so the earlier lines of the same `///` trivia count as comments in front of it. It leaves out only empty `//` and `/* */` comments; an empty `///` or `/** */` stays in, because it would document the declaration itself | RH3201-009, SHARED-COMMENT-003 |
| `CommentTouchUtilities` | Conflict. Main's version: `IsCountedComment` is `DocumentingCommentUtilities.IsOrdinaryComment` | SHARED-TOUCH-001 |
| `DocumentingCommentUtilities` | Conflict. Main's reading of `/***` in `IsDocumentationComment`; this branch's `IsDocumentationOfNothing` and the lookup behind a member in the mode `None`. `IsReadAsDocumentation` is removed | SHARED-COMMENT-001 |
| `CommentLineUtilities`, `CommentBlockLines`, RH5020 analyzer | No conflict. They call `IsDocumentationComment` instead of the removed method | SHARED-COMMENT-001 |

## Policy owners

- `rg "IsReadAsDocumentation" src tests`: nothing left. With main's change it gave the same answer as `IsDocumentationComment`, so it was a second owner of the `/***` question.
- `rg '/\*\*\*' src -g '*.cs'`: one check in code, `DocumentingCommentUtilities.IsMultiLineDocumentationText`; the other hits are comments.
- `rg "IsEmptyComment|GetEmptyComments" src -g '*.cs'`: `CommentBlockLines` only. The fix reads `GetEmptyComments`, and `IsEmptyComment` stays private.
- `rg "IsKeptBehindSource|IsRemovableComment" src -g '*.cs'`: nothing left; main's additions call neither.
- Merged without a conflict and read against the other side, no change needed: the RH8302 fix next to its analyzer, FMT-BREAK-103 in `LineBreakBlockRewriter` and `BracePlacer`, and the RH7501, RH5034, and empty-type code that calls `IsDocumentationComment`.
- `sdd/formatter-architecture.md` agrees with the result and is unchanged by this step.

## Production diff size

`git diff --shortstat origin/main -- src`, on the merged tree: 33 files changed, 789 insertions(+), 465 deletions(-). Against this branch before the merge: 9 files, 104 insertions(+), 85 deletions(-), main's own changes included. No new type in this step.

## Deleted special cases

_N/A._

## Tests run

Release, complete projects, on the merged tree, after `scripts/format.sh` over the six changed files (one was reformatted) and a build with 0 warnings and 0 errors:

| Project | Result |
|---|---|
| architecture | 368 passed |
| core | 1162 passed |
| cli | 703 passed, 1 skipped (Windows only) |
| formatter | 14437 passed |
| analyzer | 21200 passed |

Not run: the separate `selfhosting` project.

Fixtures outside the repository, for inputs where both sides meet:

- Formatter: `/** */`, `///`, and `/***` comments behind and below a `case` label, and in front of statements. The layout equals that of the `//` or `/* */` twin, and a second run changes nothing.
- RH3201 through `scripts/apply-fix.sh`, LF and CRLF: empty lines of a detached `///` comment, several empty `/** */` on one line, and a directive between the two comments. What was removed and what was kept matches RH3201-009.

## Disputed tests or scope

_None._ No test was changed. The tests of decisions 14 and 15 pass.

## Architecture findings

_None._

## Follow-up candidates

None new. One known limit, already in `09-test-implementer.md`: in the mode `None`, an older comment behind code (`int _x; /// First.`) is trailing trivia of the token in front, and the RH3201-009 guard reads only the leading trivia of the declaration, so it does not withhold the fix there. No known caller passes `None` to a code fix.
