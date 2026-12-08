Role: implementer
Commit: cbf06a6
Verdict: tests pass

This is the repair pass for decisions 13 and 15 in 00-lead.md. My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named only the worklist and the limits of decisions 13 and 15.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/AttributeTargetUtilities.cs` | `MergeAttributeListGroup` now drops the leading whitespace and line breaks of the merged list's `]`. It uses the same allowlist the method already applies to joined tokens: only whitespace and end-of-line trivia, so any other kind keeps the bracket as written. The merge strips the trailing trivia of every merged attribute, so the `]` can no longer start a line. Its leftover indentation used to stay as spaces in front of `]` (`[A, B           ]`), and only the spacing phase's second pass removed them. The XML summary now says this (FC-031). | FMT-STRUCT-029, FMT-SPACE-004, FMT-PIPE-004 (one pass) |

Cause: the `]` of the first list is neither a gap token nor rebuilt by the merge, so the whitespace in front of it survived the merge, while the line break ahead of it (the attribute's trailing trivia) was removed. This is a cheap syntactic check on the one token the merge already rewrites. It is not a prediction of another phase.

The fix sits in the shared merge, so it covers every owner the merge serves. That includes the indexer parameter and the type parameter of decision 15, so that test passes with no further code. The same merge also backs the RH55xx list-shape code fixes (`Spaced` separators). The analyzer project stays green.

## Policy owners
- `rg -n "MergeAttributeListGroup\(" src --type cs`: the one implementation is in `AttributeTargetUtilities` (Core). Its callers are `AttributeListShapeUtilities.MergeAttributeLists` (formatter) and `TargetAttributeListShapeCodeFixProviderBase` (code fixes). No copy was added.
- `rg -n "WithCloseBracketToken|CloseBracketToken.WithLeadingTrivia" src --type cs`: the only other hits are collection and list-pattern rewrites in `LineBreakInitializerRewriter`, which are unrelated.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 20 insertions(+), 10 deletions(-).
- This round's delta: 1 file, 12 insertions(+), 1 deletion(-).
- No new type and no new member.

## Deleted special cases
_N/A._

## Tests run
Debug configuration, on cbf06a6:
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~AttributeListStructuralFinalOutputTests"`: before the change, Failed 3, Passed 38 (the three tests 07-test-implementer.md names). After it, Passed 41, Failed 0.
- `scripts/test.sh --configuration Debug --project formatter`: Passed 9130, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 13973, Failed 0.
- `scripts/test.sh --configuration Debug --project core`: Passed 1003, Failed 0.
- `scripts/test.sh --configuration Debug --project cli`: Passed 482, Skipped 1, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Failed 0.
- `scripts/format.sh src/Reihitsu.Core/AttributeTargetUtilities.cs`: Formatted 0 of 1.

## Disputed tests or scope
Decision 15's adjacent fix, the indexer parameter and type parameter test (`LineBreakInFrontOfTheClosingBracketOfTheFirstMergedListOfAnIndexerParameterOrTypeParameterIsJoined`), needed nothing beyond the same change. It passes, so it can stay in the run.

The change also reaches an input outside the tested class: a blank line in front of the first merged list's `]` (`[A⏎⏎    ] [B]`). This is the input of the test that decision 14 dropped. The merge now drops that blank line together with the whitespace. I probed it with `scripts/format.sh` on cbf06a6: one pass gives `void U([A, B] int x, int y)`, and a second pass leaves it unchanged. That is the layout FMT-STRUCT-029 and answer 2A describe, not `main`'s stable wrap. No test pins it. The lead decides whether to note it in the PR's Review notes.

## Architecture findings
_None._

## Follow-up candidates
_None._
