# Lead — lane-check-refactoring

- Issue: thoenissen/Reihitsu#2416 (`agent-filed`; no comments, no maintainer clarifications)
- Branch: `claude/clever-feynman-mjprac`; PR #2420 (draft claim)
- Lane: `tooling` — every path the issue names is tooling or test; `sdd/README.md` is text.
- Intake check (text goal, read on `main`): does not hold. `sdd/README.md`, *When a change doc is required*, exempts a refactoring that keeps every output; rule 2 of `scripts/README.md`, *The lane check*, and `LaneClassifier.TryGetProductionLane` give production next to tooling without a change doc no lane. No accepted change doc decides the case: `sdd/changes/2026-11/squad-wording-lane-and-ci-only-watch.md` decides only wording next to tooling.
- Roles run: test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: spec author and skeptic (the tooling lane runs neither).

## Required result

Decision 1 below, stated as behavior:

| Categories in the diff | Lane needed |
|---|---|
| production + tooling, no change doc (with or without text, tests, wording) | `bug-fix` (today: no lane) |
| production + tooling, change doc | `behavior-change` (unchanged) |
| wording + tooling, no production, no change doc | no lane (unchanged) |
| any unknown path | no lane (unchanged) |

A `bug-fix` claim covers a diff that needs `tooling`, also one that carries a change doc (today: mismatch; decision 5). A `tooling` claim still does not cover a diff that needs `bug-fix` or `wording`; every other pair is unchanged. The widening orders are docs → wording → tests → bug fix → behavior change, and docs → tests → tooling → bug fix → behavior change. `scripts/README.md`, `squad/lanes.md`, `squad/lead.md`, `sdd/README.md`, and every comment or message that states the old answer agree with the table.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Which rule gives way for production next to tooling without a change doc? | The lane check: the diff needs `bug-fix`. The change-doc rule stays as it is | A change doc records changed intended behavior; one that records "nothing changes" is noise. `bug-fix` runs every role `tooling` runs, plus the skeptic, so no check is lost. The lane check reads paths and cannot tell whether an output changes; whether a change doc is required stays the decision `sdd/README.md` gives the lead | Process and tooling only | d00f504c |
| 2 | Start | Does wording next to tooling without a change doc get a lane too? | No, unchanged | An accepted change doc decided it, for its own reason: no spec author would write the visible text | Process and tooling only | – |
| 3 | Implementer | Two comments (`scripts/lane-check.sh` header, `ExitCodes.NoLane` summary) say the lead escalates a diff no lane admits; `lead.md`, section 3, says the lead decides it | Adjacent fix: both say the lead decides it. Routed to the cleaner; no test, a departure from *Scope*, since only comments change | Same statement of the same verdict, two lines, in the components the run changes | Comments only | 3506ca8a |
| 4 | Spec checker | A third comment says the same (`LaneCheckCommandTests.cs:163`) | Same fix, by a fresh cleaner; counted as repair round 1. The spec checker does not run again: the auditor, which runs next, reads the one changed comment word | Comment only | Comments only | 8d9caf4c |
| 5 | Auditor (finding 1) | A `bug-fix` claim fails while the run's diff holds tooling without production. Let it cover `tooling`, or document a way out? | It covers `tooling`; repair round 2 | `bug-fix` runs every role `tooling` runs, which is the stated meaning of covering; the widening from tooling to bug fix then lies on an order instead of being an exception | Process and tooling only | 8e259954 |
| 6 | Auditor (finding 2) | No test pins that `tests` and `docs` claims do not cover a diff that needs `tooling` | Test implementer adds the missing pairs; repair round 3. The cleaner and the spec checker do not run again: only test data rows change, the test implementer formats them, the validator's Release build fails on any warning, and no document or requirement tag is touched | Rows of an existing data-driven test | Tests only | 8b5ce65d |

## Follow-up candidates

_None._

## State

Audited: 5138d460 (finding 1 closed; finding 2 medium, test gap). Repair round 3 of 3 open, worklist: finding 2 by decision 6. Done: test implementer. Next: auditor (repair only), validator.
