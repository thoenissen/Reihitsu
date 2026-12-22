Role: implementer
Commit: 3525aaa7cecadde6bdd8cb60c8948da309a8b8da
Verdict: tests pass

Repair round 1, finding 1 of `03-auditor.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `.claude/commands/create-rule-doc.md` | *Repository-specific guidance*, second bullet: the parenthetical that listed the shared behaviors now points to *Rule page vs. general notes*, the section of the same file that lists them. | Finding 1 (FC-015, FC-016); no requirement ID |

## Policy owners
`rg -n -i "diagnostics? (reported )?without a (code )?fix" .claude squad sdd/policy.md sdd/README.md AGENTS.md CONTRIBUTING.md documentation`: within the command file, only *Rule page vs. general notes* still lists the shared behaviors. `documentation/rules/general-notes.md` owns the behaviors themselves. The other hits (`sdd/policy.md`, `triage.md`, `skeptic.md`, `test-implementer.md`) name one behavior and list no set.

## Production diff size
No change under `src`, no new type. Delta of the round: one line changed in the command file.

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
