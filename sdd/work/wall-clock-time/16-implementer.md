Role: implementer
Commit: e662562 (changes committed on top of it)
Verdict: tests pass

Repair round 2: decision 12 of `00-lead.md` (finding #6 of `15-auditor.md`, its architecture finding, and hint 2). The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's decision.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/README.md` | *Spawns stay apart* no longer says what the `Prompts` column counts. A new **Prompts** bullet holds the one definition: the user lines sharing one `promptId`, starting at the earliest of them; a response belongs to the latest prompt started at or before it, or to `-`; the `Prompts` column, the `--json` per-prompt rows, and the *Duration* count by it. It says that the prompt id a `SendMessage` continuation or a message to a running agent carries is inferred, not observed yet. *Duration* now words its limits as following from that definition, as conditions ("where two instructions share a prompt id …", "where a new prompt starts while the agent is still working …"), not as observed mechanisms. The background-subagent limit now says what holds (hint 2): a background subagent adds to the lead's duration only the time the lead keeps responding meanwhile | Decision 12 |
| `scripts/usage.sh` | Header, comments only: the "prompt" paragraph refers to `prompted_responses` and to `scripts/README.md` ("Prompts") and no longer restates the definition. The duration paragraph's three limits are replaced by a reference to README *Duration*. The `prompts_def` comment says what the jq groups by (`promptId`, earliest start, `<=`), drops "every later prompt is a continuation (SendMessage)", and points at README "Prompts" | Decision 12 |

No jq program and no C# file changed; `git diff scripts/usage.sh` changes only `#` lines.

## Policy owners
What a prompt is, as prose: `rg -n "counts the instructions|continuation adds|Spawns stay apart|each SendMessage continuation"` outside `sdd/work/` now finds only README *Spawns stay apart*, which no longer defines it. The one definition is README *Prompts*; the code owner stays `prompted_responses`. `squad/notes/README.md` line 42 ("sums each prompt's span and leaves out the waits between a continued spawn's prompts") is consistent with it and unchanged.

## Production diff size
No change under `src`. This round: 2 files, 9 insertions, 9 deletions (Markdown and Bash comments). No new type.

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
