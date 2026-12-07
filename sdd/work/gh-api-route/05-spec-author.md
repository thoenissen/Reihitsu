Role: spec author
Commit: 274fe56
Verdict: change doc written

Spawned for one file only, the process change doc (`00-lead.md`, decision 5). The launch prompt carried no intended fix, suspected cause, or hoped-for verdict.

Change doc: `sdd/changes/2026-12/squad-github-through-gh-api.md` (commit 35b701c). Status `Accepted`, as in every existing process change doc, because it lists no visible output change. `Affected requirements: none — process change`. It names no run note: the Why states the reason itself (cloud sessions have no GitHub MCP tools; `gh api` is the one route both kinds of session have; the refusals; README read by every spawn). Its decisions are the ready-for-review endpoint, milestones staying with the maintainer, the call table as its own part, and the *Never* bullet keeping the refusal list (decisions 2–4).

Claims I verified in this session: `gh api graphql` and `gh issue view` both return HTTP 403 with "GitHub GraphQL is not available from Claude Code sessions; use the REST API", and the message names `POST …/pulls/{n}/ccr/ready_for_review`. I did not try branch deletion because it is a write. The doc says that refusal is taken from the issue.

## Changed requirements
_None — process change._

## Examples for the tests
_None._

## Examples checked
_None — the doc has no C# examples._

Checks:
- `scripts/lane-check.sh tooling --head worktree` (doc staged): `LANE CHECK: confirmed — claimed tooling, diff needs tooling`
- `scripts/test.sh --configuration Debug --project architecture`: `Passed!  - Failed:     0, Passed:   282, Skipped:     0, Total:   282`

## Output questions
_None._

## Internal choices
- Slug `squad-github-through-gh-api`, with no `Depends on`. No earlier change doc owns the GitHub route.

## Follow-up candidates
_None._
