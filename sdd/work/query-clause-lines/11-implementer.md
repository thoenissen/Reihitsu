Role: implementer
Commit: 8dbce0e7
Verdict: tests pass

Structural change for finding 1 of `10-auditor.md` (decision 11 of `00-lead.md`). The prompt pointed at the auditor's suggested change as a suggestion only; the repair was checked against the code and has the same shape. Finding 2 is left to the test implementer.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/QueryClauseLineBreakRewriter.cs` | `LiesInInterpolatedString` has no ancestor walk of its own: it is the root's fact or `StringInterpolationUtilities.IsInsideInterpolation`; summary rewritten | FMT-BREAK-106, FMT-PIPE-024 |
| `src/Reihitsu.Formatter/Utilities/ReihitsuFormatterHelpers.cs` | `CaptureRootConstruct` asks the shared helper directly, because it reads the target in its document | FMT-PIPE-024 |
| `sdd/formatter-architecture.md` | The guard's entry in the line-break phase's row names the shared helper | – |

Why no output changes:

- **The walk.** The old one looked for an `InterpolatedStringExpressionSyntax` ancestor, the helper for an `InterpolationSyntax` one. An expression or statement gets into a string only through an interpolation, so both answer alike for every node except the `InterpolationSyntax` itself (and the string's text parts). The callers pass a query continuation (`ContinuationJoinRewriter`), the formatting root (`QueryClauseLineBreakRewriter.Visit`), and a code fix's target (`CaptureRootConstruct`); no caller was found that passes one of those nodes.
- **The root's fact.** The old walk always ended at the parentless root, so `IsRootIn` always reached the flag there; reading the flag directly is the same condition.

## Policy owners

- Node inside an interpolated string: `rg "IsInsideInterpolation|LiesInInterpolatedString" src` finds one owner, `StringInterpolationUtilities.IsInsideInterpolation` (`Reihitsu.Core`). `LiesInInterpolatedString` only adds the root's fact and is read by the two line-break rewriters.
- This corrects `06-implementer.md`, whose *Policy owners* says that no earlier predicate exists.

## Production diff size

Run:  10 files changed, 198 insertions(+), 16 deletions(-). Round: 2 files changed, 6 insertions(+), 14 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Release build of the solution: 0 warnings, 0 errors. Then, at the same time and with `--no-build`:

- `scripts/test.sh --project formatter` with the filter of `05-test-implementer.md`: 2224 passed, 0 failed.
- `scripts/test.sh --project analyzer` with the filter of `05-test-implementer.md`: 697 passed, 0 failed.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

The cost test was not run again; it was not asked for.

## Disputed tests or scope

_None._

## Architecture findings

_None._ Finding 1 is resolved by this change.

## Follow-up candidates

_None._
