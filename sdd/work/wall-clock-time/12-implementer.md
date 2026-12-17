Role: implementer
Commit: c8d471f (changes committed on top of it)
Verdict: tests pass

Architecture fix after audit 2: decision 11 of `00-lead.md` (hints 1–3 of `10-auditor.md`). The handed-over tests of `11-test-implementer.md` (34cf3c0) already passed and needed no production change. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/README.md` | *Duration* bullet: replaced "so the duration is the time the agent worked" with the statement that it approximates the agent's time within three known limits: two continuations within one lead prompt share its prompt id and form one span (the wait between them is counted); a message sent to a running agent opens a new prompt, so the gap around it is counted nowhere; the lead's duration includes foreground subagents, not background ones | Decision 11 (hints 1–3) |
| `scripts/usage.sh` | Header: the duration paragraph names the same three limits briefly and points at `scripts/README.md`. The header did not repeat the "time the agent worked" claim; the limits were added so the header does not describe the number more precisely than it is | Decision 11 |

No code changed; the jq logic is untouched.

## Policy owners
_N/A._ Documentation only.

## Production diff size
No change under `src`. This round: 2 files, 4 insertions, 2 deletions (comment and Markdown text only). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project tooling`: `Passed!  - Failed: 0, Passed: 404, Skipped: 0, Total: 404`

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
