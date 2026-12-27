Role: spec author
Commit: 9b89571
Verdict: change doc written

Finding 1 of `10-spec-checker.md` is resolved: the header row *Affected requirements* of the change doc now names FMT-PIPE-027. No requirement text changed.

The header was compared with every requirement section that differs between the merge base with `origin/main` and 9b89571, in all files under `sdd/specs/`. FMT-PIPE-027 was the only one missing; every ID the header names is in the diff, and the five marked `(new)` are the five added. The non-goals of `formatter/pipeline.md` and `cli/reihitsu-format.md` changed and are named; those of `shared/generated-files.md` belong to the new spec.

## Changed requirements

_None._

## Examples for the tests

_None beyond `02`, `04`, and `05`._

## Examples checked

No example changed. `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
