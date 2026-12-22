Role: spec author
Commit: 4780ac246925f0e5de35df8caea511ea7ffa0bc4
Verdict: spec written

Repair round 1, finding 1 of 07. No intended fix or hoped-for verdict was in the prompt beyond the finding itself.

## Changed requirements
_None._ Two sentences outside requirements are corrected; intended behavior is unchanged:
- `sdd/specs/formatter/cleanup.md`, *Non-goals*: the non-goal is now the replacement of tabs, and names the tabs the phase does receive and remove (FMT-CLEAN-011).
- `sdd/formatter-architecture.md`, `PreparationPhase/TabReplacement` row: "no later phase sees or counts a tab" made the same claim; it now says "a tab there", meaning whitespace trivia and the gaps between directive tokens.

Searched `sdd/` with `rg` for the claim. FMT-PIPE-019 is limited to the whitespace of the code and between directive tokens and excludes a directive's free text and comments, so it stays. Accepted change docs that mention tabs are left as history.

## Examples for the tests
_None._

## Examples checked
- No example changed. The new sentence was checked with `scripts/format.sh` on a file with a tab at the end of `#warning x`, `#if DEBUG // why`, and `#endif`: all three tabs are removed.
- `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 367, Skipped: 0, Total: 367` (run before the one-word edit in `sdd/formatter-architecture.md`).

## Output questions
_None._

## Internal choices
- Corrected the architecture document's row too; alternative: leave it, as its next cell already says free text is not touched.

## Follow-up candidates
_None._
