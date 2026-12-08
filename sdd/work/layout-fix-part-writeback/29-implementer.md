Role: implementer
Commit: the commit that adds this handover (code and handover together)
Verdict: tests pass

Repair round 3. My prompt named decisions 30–34, auditor 26 findings #6 and #7, spec author 27, and the failing tests in 28. It carried no suspected cause and no hoped-for verdict. It did say that decisions 31 and 32 refuse a class by its cause rather than case by case, which restates the decisions, and I worked from them, `26-auditor.md`, `27-spec-author.md`, `28-test-implementer.md`, `20-implementer.md`, and FMT-PIPE-035 as amended in 4e7298c4.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` | Decision 31. `MarkJoinedGaps` (now an instance method taking the part index) looks outward from each removed line break, on both sides, for the nearest gap of the part that held or holds a line break, so only tokens on one line lie between the two. Where that gap gained a line break across one token, the removal is a move (as before). Where it gained one across two or more tokens, the part is recorded failed (`MarkFailed`), and the entry point lays it out in the other mode, as the existing cannot-keep fallback does. Where neither side gained one, it is a join. The check reads only the rewriter's before/after line-break state of the gaps, no token kinds. New private helper `GetDistanceToAddedLineBreak`. Summaries of `KeepAfterLineBreakRewriter` and `MarkJoinedGaps` updated. | FMT-PIPE-035 *Joins inside a part*, *cannot keep* |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/KeptPartLayout.cs` | Decision 32. `GetEnclosingInterpolatedString` returns the innermost enclosing raw interpolated string inside the part when there is one, and only otherwise the innermost interpolated string. So a line in a non-raw hole nested in a raw hole moves with the raw string instead of being set to keep its whitespace. Class summary and parameter doc updated. | FMT-PIPE-035 *The later lines of a part* |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/LayoutModel.cs` | Decisions 32/33, one owner. `GetRawStringShift` returns 0 for a line set with `SetKeepingWhitespace`, and `SetKeepingWhitespace` records the line before it calls `Set`, so the stored column is not converted by a shift. A line `KeptPartLayout` keeps (a column-0 comment line in a raw hole) is therefore no longer moved by `RawStringLineShifts` on top. Only `KeptPartLayout` calls `SetKeepingWhitespace`, so lines outside parts are unaffected. | FMT-PIPE-035 *The later lines of a part* |

## Policy owners
- **Join, move, or refuse for a removed line break inside a part:** `rg -n "MarkJoinedGaps|GetDistanceToAddedLineBreak" src -g '*.cs'` finds only `KeptParts`. One owner; it reads the rewriters' results.
- **Column of a later line inside a part:** `rg -n "KeepsWhitespace|_linesKeepingWhitespace|GetRawStringShift" src -g '*.cs'`: `KeptPartLayout` decides; `LayoutModel` stores it and now also suppresses the raw-string move for a kept line; `IndentationRewriter.WriteLineStart` obeys. `RawStringLineShifts` reads the shift through `LayoutModel.GetRawStringShift` / `GetColumnAfterRawStringShift`, so it no longer moves a line `KeptPartLayout` keeps.
- **Which interpolated string decides for a line:** `rg -n "GetEnclosingInterpolatedString|IsRawString\(" src -g '*.cs'`: only `KeptPartLayout`; it now agrees with `RawStringLineShifts` (enclosing raw string wins, nested comment interiors and nested non-raw literal text excepted by `RawStringLineUtilities.MovesLine`).

## Production diff size
- This round (uncommitted delta before the commit): 3 files changed, 91 insertions(+), 43 deletions(-), all in `src/Reihitsu.Formatter`.
- Run total before this round: `git diff --shortstat origin/main...HEAD -- src` gave 64 files changed, 2131 insertions(+), 178 deletions(-); this round adds the delta above.
- No new type, no new non-private member. New private method `KeptParts.GetDistanceToAddedLineBreak`.

## Deleted special cases
_N/A._

## Tests run
- Focused (RH5101, RH5102, RH5403 classes): `Passed! - Failed: 0, Passed: 297`. The 6 failing runs of 28 pass.
- `--project analyzer`: `Passed! - Failed: 0, Passed: 14334`.
- `--project formatter`: `Passed! - Failed: 0, Passed: 9144`.
- `--project core`: `Passed! - Failed: 0, Passed: 1003`.
- `--project cli`: `Passed! - Failed: 0, Passed: 482, Skipped: 1`.
- `--project architecture`: `Passed! - Failed: 0, Passed: 282`.
- `scripts/build.sh` (Release): 0 warnings, 0 errors (after moving the new static helper in front of the instance method for RH7103; a pure reorder after the test runs).
- `scripts/format.sh` over the three files: no change.
- `scripts/lane-check.sh behavior-change --head worktree`: confirmed.

## Disputed tests or scope
- **Breadth of the refusal (decision 31), for the auditor to probe.** FMT-PIPE-035 refuses on any rewriter result that removes a line break and adds one two or more tokens away on the same line run, not only the chain layout's `?.`/`!.` move. A rewriter that in one pass joins a line break and also breaks a list elsewhere on that line inside a part (each argument to its own line) now refuses the part, where round 2 counted it a join. No test in the analyzer or formatter suites hit this; I did not construct a fixture. This is the spec's literal rule, so it is not disputed, only named.
- `!?.` (three tokens) falls in the same arm and is not tested (28 says so).

## Architecture findings
_None._ This round carries out decisions 31 and 32 by their cause.

## Follow-up candidates
_None._
