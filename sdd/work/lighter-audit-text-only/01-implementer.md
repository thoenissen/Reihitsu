Role: implementer
Commit: see the commit that adds this handover (parent 804ff2e)
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `CLAUDE.md` | *The squad*: "one thin wrapper per role that sets ..." now reads "one thin wrapper per role, and a second one for the auditor's reduced audit, each of which sets ...", matching `.claude/agents/README.md` | Maintainer answer in `00-lead.md` (go-ahead to edit `CLAUDE.md`) |

## Policy owners
_N/A._ Markdown-only change; the wording follows its owner, `.claude/agents/README.md`, line 3.

## Production diff size
No change under `src`; no new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/verify-text-only.sh --base 51d250f --head worktree`: `TEXT-ONLY PROOF: PASS — base=51d250f head=worktree — 2 changed file(s) (2 non-compiled, 0 C# comment/layout-only); xml-doc impact: none`
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`

## Disputed tests or scope
None. Note: the prompt named head 386a2ba; the checkout's HEAD was 804ff2e ("Start maintainer change for #2344"), which carries `00-lead.md` on top of 51d250f. Worked from 804ff2e.

## Architecture findings
_None._

## Follow-up candidates
_None._
