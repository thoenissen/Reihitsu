Role: spec author
Commit: 63541f66
Verdict: spec written

Repair round 1, findings 1 and 2 of `07-spec-checker.md`. Only the `Affected requirements` headers of the two change docs changed; no requirement, example, or test is affected.

Checked: every requirement section under `sdd/specs/formatter/` that differs between the merge base with `origin/main` and this branch is named in the header of at least one change doc.

## thoenissen/Reihitsu#2357

### Changed requirements

_None._ `sdd/changes/2026-12/opening-bracket-spacing.md`: header gains FMT-INDENT-031 (finding 1).

### Examples for the tests

_None._

### Examples checked

_None changed._

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2358

### Changed requirements

_None._ `sdd/changes/2026-12/spread-slice-spacing.md`: header gains FMT-UNSUP-017 (finding 2).

### Examples for the tests

_None._

### Examples checked

_None changed._

### Output questions

_None._

### Internal choices

_None._

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   331, Skipped:     0, Total:   331, Duration: 1 m - Reihitsu.ArchitectureTests.dll (net11.0)`
