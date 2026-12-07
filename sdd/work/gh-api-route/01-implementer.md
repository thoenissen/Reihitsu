Role: implementer
Commit: add266f
Verdict: tests pass

No test handover (none ran in this tooling run). I read thoenissen/Reihitsu#2156 and its one comment through `gh api` REST. The launch prompt carried no intended fix or suspected cause.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/README.md` | New section *Reaching GitHub*: every GitHub read and write (lead, roles, slash commands) goes through `gh api` REST from `Bash`; GraphQL, porcelain `gh issue`/`gh pr`, and branch deletion are named as refused. It has a table of the REST calls the process uses: issue, comments, parent/sub-issues, search, issues per milestone, milestones, create/patch issue, comment, attach sub-issue (`sub_issue_id` is the child's `id`, not its number), find/open/read/patch PR, check runs of a commit, merged PRs, release. Marking a draft PR ready has no REST call, so the section says that. | #2156 Done when 1 |
| `squad/lead.md` | Intake step 2 reads issues through `gh api`. *Never* forbids only non-REST routes (GraphQL, porcelain, branch deletion) and no longer forbids `gh api`. Section 8 step 7: REST has no ready-for-review call, so where the session cannot do it, the final message asks the maintainer. | Done when 3 |
| `squad/roles/spec-author.md`, `squad/roles/implementer.md`, `squad/roles/issue-manager.md` | Issue reads (and, for the issue manager, all of its GitHub writes) now point to *Reaching GitHub* instead of MCP tools | Done when 1, 2 |
| `.claude/agents/{spec-author,skeptic,test-implementer,implementer,auditor,issue-manager}.md` | Dropped every `mcp__github__*` entry from `tools:`. The issue-manager wrapper body says `gh api` instead of the MCP server. | Done when 2 |
| `.claude/agents/README.md` | Tools column has no MCP tools. The **GitHub** bullet is rewritten for `gh api` through `Bash`. "the GitHub tools" is removed from the main-session kept list. | Done when 2 |
| `CLAUDE.md` | *Environment*: GitHub is reached through `gh api` (REST); links *Reaching GitHub* | Done when 1 |
| `.claude/commands/triage.md` | `curl` reads of the public API replaced by `gh api` (`--paginate`, PRs filtered out with `--jq`). The apply step uses `gh api -X PATCH` instead of `mcp__github__issue_write`. | Done when 1 |
| `.claude/commands/coordinator.md` | *Reading and writing GitHub* now uses `gh api` for reads and writes. "MCP cannot create/close/clear a milestone" is replaced by "stays with the maintainer: ask for it", so the behavior is unchanged. Dropped the remark that MCP strips the footer. | Done when 1 |
| `.claude/commands/generate-release-notes.md` | PR bodies and the previous release are read with `gh api` (was MCP `pull_request_read` / `curl`) | Done when 1 |
| `.claude/commands/bump-version.md` | Opening the PR names `gh api repos/thoenissen/Reihitsu/pulls` and links *Reaching GitHub* | Done when 1 |

I ran these calls read-only in this session and each worked: `issues/<N>`, `issues/<N>/comments`, `issues/<N>/parent` (404 "No parent issue found" when there is none), `issues/<N>/sub_issues`, `search/issues`, `milestones`, issues with `milestone=none --paginate`, `pulls?head=thoenissen:<branch>`, `pulls/<N>`, `commits/<sha>/check-runs`, `tags`. I did not exercise any write call.

## Policy owners
`rg -n --hidden -i 'mcp__github|github mcp|MCP server|MCP tool|issue_read|curl -sS https://api.github|public REST' --glob '!.git/**' --glob '!sdd/work/**' .` now finds only three mentions, each of which says there are no GitHub MCP tools: `.claude/agents/README.md:25`, `CLAUDE.md:9`, `squad/README.md:86`. The table of GitHub calls has one owner, `squad/README.md` *Reaching GitHub*. Every other file links it.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty (no production change). Whole diff: 17 files, 60 insertions, 34 deletions. No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project architecture --filter "FullyQualifiedName~MarkdownLinkTests"`: Passed 12/12 (new anchors `#reaching-github` resolve)
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282/282
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`

## Disputed tests or scope
- **`squad/lead.md` section 8 step 7 (ready for review):** REST has no call that marks a draft PR ready. It is the GraphQL mutation `markPullRequestReadyForReview`, and the issue reports the proxy refuses GraphQL. The issue did not name this gap. I added the narrowest wording: the final message asks the maintainer to mark the PR ready. That changes what the maintainer is asked to do, so it is the lead's decision. The alternatives are to publish the PR as non-draft from the start (which changes the claim mechanism) or to keep the step and accept that it fails.
- **Coordinator milestones:** the old text barred milestone creation and closing only because MCP could not do it. REST can. I kept the maintainer as the one who does it ("stays with the maintainer: ask for it"), which matches `triage.md` section 4 and coordinator `start` step 2. I did not add milestone-write calls to the README table.

## Architecture findings
_None._

## Follow-up candidates
_None._
