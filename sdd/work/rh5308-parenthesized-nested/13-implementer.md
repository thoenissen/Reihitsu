Role: implementer
Commit: 4c65b8507c05d7f1d9bad500aee04d2d6773f034
Verdict: tests pass

Merge of `origin/main` (1ff316b) into the branch, row 7 of *Decisions taken*. The commit above is the merge commit; its parents are 5d32651 and 1ff316b.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider.cs` | The one conflict. The only change of `origin/main` in this file is the rename `RootConstruct` to `RootConstructs` inside `IsParenthesizedBranchInJoinedConstruct`, which this run deletes. The file is this branch's version, byte for byte; no use of the enum is left in it | RH5308-004, -007 (retired) |

Everything else merged without a conflict and is unedited.

## Policy owners

_N/A._ The merge touches no policy.

## Production diff size

4 files changed, 107 insertions(+), 97 deletions(-) against `origin/main`, the same as before the merge. No new type.

## Deleted special cases

_N/A._

## Tests run

| Command | Result |
|---|---|
| `scripts/build.sh` (Release, merged tree) | succeeded, 0 warnings, 0 errors |
| `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5308"` | 263 passed, 0 failed, 0 skipped |
| `scripts/test.sh --project architecture` | 368 passed, 0 failed, 0 skipped |

Warnings the merged `.editorconfig` raises in this run's files: none.

## Disputed tests or scope

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
