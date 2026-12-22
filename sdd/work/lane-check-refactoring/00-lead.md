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

Which claims cover which required lane is unchanged. `scripts/README.md`, `squad/lanes.md`, `squad/lead.md`, `sdd/README.md`, and every comment or message that states the old answer agree with the table.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Which rule gives way for production next to tooling without a change doc? | The lane check: the diff needs `bug-fix`. The change-doc rule stays as it is | A change doc records changed intended behavior; one that records "nothing changes" is noise. `bug-fix` runs every role `tooling` runs, plus the skeptic, so no check is lost. The lane check reads paths and cannot tell whether an output changes; whether a change doc is required stays the decision `sdd/README.md` gives the lead | Process and tooling only | d00f504c |
| 2 | Start | Does wording next to tooling without a change doc get a lane too? | No, unchanged | An accepted change doc decided it, for its own reason: no spec author would write the visible text | Process and tooling only | – |
| 3 | Implementer | Two comments (`scripts/lane-check.sh` header, `ExitCodes.NoLane` summary) say the lead escalates a diff no lane admits; `lead.md`, section 3, says the lead decides it | Adjacent fix: both say the lead decides it. Routed to the cleaner; no test, a departure from *Scope*, since only comments change | Same statement of the same verdict, two lines, in the components the run changes | Comments only | 3506ca8a |
| 4 | Spec checker | A third comment says the same (`LaneCheckCommandTests.cs:163`) | Same fix, by a fresh cleaner; counted as repair round 1. The spec checker does not run again: the auditor, which runs next, reads the one changed comment word | Comment only | Comments only | cleaner's second commit |

## Follow-up candidates

_None._

## State

Done: test implementer, implementer. Done: cleaner, spec checker. Next: cleaner (decision 4), auditor, validator.
