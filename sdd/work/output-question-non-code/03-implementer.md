Role: implementer
Commit: 242305bd67d94597d94f8bcf5c0b734f1f835451
Verdict: tests pass

Repair round 1; worklist: spec checker 02, finding 1. The prompt carried no intended fix or hoped-for verdict beyond pointing at the finding's own suggestion, which I checked rather than took on trust.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `sdd/asking-the-maintainer.md` | *Output questions*: item 5 (*Why*) moved back directly under item 4, so items 1-5 form one numbered list; the routing paragraph for surfaces that are not code now follows the list, before "No requirement IDs...". Its text is unchanged ("items 2 to 4" still names the right items). The diff against `origin/main` in this section is now one added paragraph only. | 02 finding 1 |

## Policy owners
Unchanged from 01: `sdd/asking-the-maintainer.md` owns the output-question shape; no new repeat added.

## Production diff size
None: `git diff --shortstat origin/main...HEAD -- src` is empty. Round delta: `sdd/asking-the-maintainer.md`, 1 insertion, 1 deletion (a moved line).

## Deleted special cases
_N/A._

## Tests run
- `scripts/lane-check.sh tooling --head worktree` → `LANE CHECK: confirmed — claimed tooling, diff needs tooling`
- `scripts/test.sh --project architecture` → `Passed! - Failed: 0, Passed: 295`

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
