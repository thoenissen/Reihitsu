Role: spec author
Commit: 39bff86
Verdict: spec written

Repair of finding 1 of `18-spec-checker.md` and of decision 11 in `00-lead.md`. No normative text changed.

## Changed requirements

- None. `ArrayInitializerUtilities` is a code owner in the header of `sdd/specs/analyzer/RH5310.md` and in the RH5310 row of `sdd/specs/README.md`.
- The change doc has one unnumbered entry at the end of `Visible output changes`, *Bug fix in the formatter: U+0085, U+2028, and U+2029 inside a string*, marked as decided by the unchanged FMT-BREAK-046. Cases 1 to 9 and `Decisions` are unchanged.

## Examples for the tests

_None._ The fix already has its tests.

## Examples checked

- FMT-BREAK-046, the new change-doc entry, one file for each of the three characters in place of `⏎`: `scripts/format.sh` of `origin/main` leaves the input unchanged; `scripts/format.sh` of the branch gives the shown output, and a second run formats 0 files. `scripts/compile-fixture.sh`: inputs and outputs compile.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The entry has a heading without a number, so that the numbers keep matching `Decisions`; the alternative, a case 10, would have no decision to match.
- The entry shows the formatter only. Code fixes that format such an array were not run on it.

## Follow-up candidates

_None._
