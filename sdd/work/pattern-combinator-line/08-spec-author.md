Role: spec author
Commit: f1b5bcb
Verdict: change doc written

Carries out decision 9.

- Moved `sdd/changes/2026-12/rh5309-pattern-combinators.md` to `sdd/changes/2027-01/rh5309-pattern-combinators.md`; its `Date` is now `2027-01`.
- References: outside `sdd/work/`, no file names the doc's path. Its two relative links (`../../README.md`, `../../policy.md`) hold, because the folder depth is the same. The mentions in `02-spec-author.md` and `07-implementer.md` are history and stay.
- Text compared with `07-implementer.md`, the answer to escalation 9, and, by reading, the analyzer, the code fix, and `PatternChainUtilities`: no statement needed a correction. The doc names no type and no owner, so the move to `Reihitsu.Core` and the two types that stay there contradict nothing in it. The report conditions, the withheld fix, Fix All, and "the formatter's output does not change" agree with what was built.

## Changed requirements

_None._

## Examples for the tests

_None._ No example changed.

## Examples checked

_None._ No example changed; no build and no test was run, as instructed. The architecture tests have not run on the moved file.

## Output questions

_None._

## Internal choices

- The change doc does not mention the shared types in `Reihitsu.Core`: they are structure, not intended behavior, and the specs' *Code owners* already name them. The alternative was to add a decision for escalation 9, which the run's note records.

## Follow-up candidates

_None._
