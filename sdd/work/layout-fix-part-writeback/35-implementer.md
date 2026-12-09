Role: implementer
Commit: the commit that adds this handover (code and handover together)
Verdict: tests pass

Architecture finding A″, `00-lead.md` decision 35. I worked from `00-lead.md` (decision 35), `32-auditor.md` (finding #8), `33-spec-author.md` (the numbered order in FMT-PIPE-035 *Joins inside a part*: move, then join, then neither), `34-test-implementer.md`, and `29-implementer.md`. My prompt named those reads and the tests to keep green. It carried no suspected cause or intended fix beyond decision 35 itself.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` | `MarkJoinedGaps` now decides each removed line break in the spec's order. (1) If either side's nearest line-break gap gained a break across one token (`previousDistance == 1 \|\| nextDistance == 1`), it is a move, and the gaps are put back as written, whatever the other side holds. (2) Otherwise, if neither side gained one, it is a join. (3) Otherwise, a break was gained two or more tokens away and the part is refused (`MarkFailed`). Before this change, the refusal (`> 1` on either side) won over a one-token move on the other side. The summaries of `MarkJoinedGaps` and `KeepAfterLineBreakRewriter` now state the order. `GetDistanceToAddedLineBreak` is unchanged. | FMT-PIPE-035 *Joins inside a part*, *A part that cannot keep its lines* |

## Policy owners
- **Join, move, or refuse for a removed line break inside a part:** `rg -n "MarkJoinedGaps|GetDistanceToAddedLineBreak" src -g '*.cs'` finds only `KeptParts` (lines 259, 635, 664, 686, 687). That is one owner, and it reads only the rewriter's before and after line-break state.

## Production diff size
- This change: 1 file changed, 18 insertions(+), 11 deletions(-).
- `git diff --shortstat origin/main -- src` (working tree): 64 files changed, 2188 insertions(+), 180 deletions(-).
- No new type or member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug`: 0 errors.
- `scripts/format.sh` over `KeptParts.cs`: `Formatted 0 of 1 file(s).`
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineAnalyzerTests"`: `Passed! - Failed: 0, Passed: 98`. This covers the 8 failing runs from handover 34, plus the `?.`, `!.`, `!?.`, and `.` tests and the single-token-on-both-sides tests.
- `--project analyzer`: `Passed! - Failed: 0, Passed: 14344`.
- `--project formatter`: `Passed! - Failed: 0, Passed: 9144`.
- `--project core`: `Passed! - Failed: 0, Passed: 1003`.
- `--project cli`: `Passed! - Failed: 0, Passed: 482, Skipped: 1`.
- `--project architecture`: `Passed! - Failed: 0, Passed: 282`.

## Disputed tests or scope
_None._ One consequence to probe: a removed break that has a one-token move on one side is now kept even when the same rewriter pass gained a break two or more tokens away on the other side. That gained break is put back as not written, because every gap of a kept part that is not joined is restored. Case 1 of the spec states exactly this ("whatever is written further away on the other side").

## Architecture findings
_None._ This change carries out decision 35 inside `KeptParts`.

## Follow-up candidates
_None._
