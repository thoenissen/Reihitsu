Role: implementer
Commit: the commit that adds this file
Verdict: tests pass

No build or test was run for this text cleanup, as the lead's task states; the validator follows.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/failure-classes.md`, FC-040 | Finding 1 of `04-auditor.md`: the conclusion "so both get the same syntax tree" was too wide. It is now limited to the documentation mode, and names preprocessor symbols as a parse option that can still make the CLI and a code fix differ | _N/A._ (process text) |

Checked: `FormatCommandHandler.cs:152` starts from the default parse options and changes only the language version, so the CLI defines no preprocessor symbols. *Supported inputs* in `sdd/policy.md` states that `Parse` and `Diagnose` both turn the comments into documentation comments.

Finding 2 is the cleaner's and is not touched here.

## Policy owners
Unchanged: `sdd/policy.md`, *Supported inputs*; FC-040 points there.

## Production diff size
No file under `src`, in the run's implementer changes or in this round.

## Deleted special cases
_N/A._

## Tests run
_None._

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
