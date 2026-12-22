Role: implementer
Commit: fc23acd20bcc2c3f7699f1737ae69beee0b7d786
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `.claude/commands/create-rule-doc.md` | One bullet in the list of *Rule page vs. general notes*, directly after the bullet on comments and directives (the order of `general-notes.md`): blank-line, tab, and space rules report nothing in the text of a string or comment, the documentation rules (`RH8###`) excluded. | The issue's "Done when" |

## Policy owners
`rg -n "inside a string or a comment" .claude squad sdd documentation`: `documentation/rules/general-notes.md` owns the statement; the new bullet names it so that rule pages do not repeat it.

## Production diff size
No change under `src`; one line added in the command file. No new type.

## Deleted special cases
_N/A._

## Tests run
No test covers the text of the command file. `scripts/test.sh --project architecture`: Failed: 0, Passed: 331, Skipped: 0.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
