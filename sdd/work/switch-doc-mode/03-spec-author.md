Role: spec author
Commit: d74f311
Verdict: spec written

The spec part of 28d27b7 is reverted, as `00-lead.md`, *Decisions taken*, row 4 decides. `git diff origin/main -- sdd/specs` is empty. This replaces the statements of `01-spec-author.md`.

## Changed requirements

_None._ FMT-BREAK-006, FMT-BREAK-033, FMT-BREAK-034, and FMT-BREAK-035 read as on `origin/main` again.

## Examples for the tests

_None._

## Examples checked

No example was added or changed. `scripts/test.sh --project architecture`: 331 passed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
