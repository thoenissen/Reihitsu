Role: implementer
Commit: df32a1a
Verdict: tests pass

Repair round 1: decision 27. My prompt carried no suspected cause.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `Analyzer.CodeFixes/Core/DocumentationCommentCodeFixUtilities.cs` | `CanRemoveElement` takes the source text again and also withholds the fix when the new private `IsFollowedBySlashOrAsterisk` finds, behind the element on its line and past spaces and tabs, a `/` or a `*`. A `*` directly followed by `/` in a `/** */` comment is the end of the comment and does not count | SHARED-DOC-028, decision 27 |
| `Analyzer.CodeFixes/Rules/Documentation/RH8107…`, `RH8202…CodeFixProvider.cs` | read the source text and pass it | RH8107-006, RH8202-003 |

The check reads characters only; nothing computes the text a removal leaves.

## Policy owners

`rg -n 'CanRemoveElement\(|IsFollowedBySlashOrAsterisk\(|IsHorizontalWhitespace\(' src -g '*.cs'`

- Whether the removal fix is offered: `CanRemoveElement`, one owner, one call in each of the two providers.
- Spaces and tabs: `DocumentationCommentCodeFixUtilities.IsHorizontalWhitespace`, reused. `RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider` has a private copy that this run did not add or touch.

## Production diff size

From the merge base with `origin/main`, `src`: 38 files changed, 1101 insertions(+), 561 deletions(-). This change: 3 files changed, 51 insertions(+), 6 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

`scripts/format.sh` on the five C# files changed since ca075eb, tests included: it wrapped one parameter list of the new method. Then one Release and one Debug build of the solution, each 0 warnings and 0 errors. Then at the same time, with `--configuration Debug --no-build`:

- `--project analyzer` with the filter of 18: 3162 passed, 0 failed; it includes the 56 rows that 29 reports as failing. I did not run them before the change
- `--project core`: 1226 passed, 0 failed
- `--project cost --filter "FullyQualifiedName~Documentation"`: 38 and 2 passed, 0 failed
- `--project architecture`: 368 passed, 0 failed, before this handover was written

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
