# The squad reaches GitHub's API through `gh api` REST calls

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | none — process change |

## What

Every call to GitHub's API made by the squad's lead, its roles, and the slash commands under `.claude/commands/` goes through `gh api`, the REST API, from `Bash`. Before this change, they went through the GitHub MCP server (`mcp__github__*`), and `squad/lead.md` (*Never*) forbade the `gh` CLI and raw API calls. This change applies thoenissen/Reihitsu#2156.

- **One route.** `squad/github.md`, a new part listed under *Parts* in `squad/README.md`, is the one statement of the route, the reason for it, the routes that are refused, the parameter semantics of `gh api`, and the calls the process uses. `squad/README.md`, *Reaching GitHub*, keeps one sentence with the issue and comment reads every issue-reading role needs and links the part. `CLAUDE.md`, the role files, the wrapper README, and the commands link the part instead of restating it.
- **Refused routes.** GraphQL (`gh api graphql`), the porcelain commands (`gh issue`, `gh pr`), and branch deletion are never used. The *Never* bullet of `squad/lead.md` forbids only these, not `gh api`.
- **Scope of the rule.** The rule covers calls to GitHub's API. `git fetch`, `git push`, and the subscription to a pull request's activity (`squad/lead.md`, section 9) are not API calls and stay as they are.
- **Wrappers.** No wrapper under `.claude/agents/` lists an `mcp__github__*` tool. The roles that read or write GitHub do so through `Bash`, which each of them already has.
- **Ready for review.** The lead marks the pull request ready with the cloud session proxy's endpoint `POST repos/<owner>/<repo>/pulls/<N>/ccr/ready_for_review`. Where that endpoint is unavailable, as in a local session, the lead's final message asks the maintainer to mark the pull request ready.
- **Calls that are not obvious** are written out in `squad/github.md`: parent and sub-issues, attaching a sub-issue by the child's `id`, search, issues per milestone, closing an issue with `state_reason`, the pull requests that link an issue, and the checks of a commit. A call whose `--jq` expression holds a pipe character is a fenced block, not a table cell.

## Why

- **Cloud sessions have no GitHub MCP tools.** A cloud session reaches GitHub through a proxy that passes `gh api` REST calls and exposes no `mcp__github__*` tools. Every role that read an issue therefore already used `gh api`. A role whose instructions named only MCP tools could not do its job: the issue manager, which files the follow-up issues, filed nothing on its first spawn because its role file offered no route that existed. The lead had to break its own *Never* rule in every run to read the issues at all.
- **`gh api` is the one route every session has.** The proxy passes REST reads and writes of issues, comments, labels, milestones, and pull requests. A local session has the same route with an authenticated `gh`. One route means a workflow written in one kind of session works in the other.
- **What the proxy refuses is checked, not assumed.** In a cloud session, `gh api graphql` and `gh issue view` both fail with HTTP 403 and the message "GitHub GraphQL is not available from Claude Code sessions; use the REST API". The porcelain commands are built on GraphQL, so they fail the same way. The same message names the proxy's `ccr/` endpoints, among them `ready_for_review`. Branch deletion was found refused when the issue was written; it was not tried again, because it changes the repository. A rule that only forbids what fails keeps the forbidden list short and true.
- **Every spawn reads `squad/README.md`.** A call table there would cost every role, including the cleaner, the spec checker, the validator, and the test implementer, which never reach GitHub. A part is read only by the roles that need it.

## Visible output changes

None. No output an end user sees changes. The change is to the squad's process files, the role wrappers, `CLAUDE.md`, and the slash commands.

## Decisions

### The ready-for-review call uses the proxy's endpoint

GitHub's REST API has no call that marks a draft pull request ready. It is a GraphQL mutation, and the proxy refuses GraphQL. The cloud proxy offers the step as a REST endpoint of its own, so the lead uses that endpoint and keeps the step in the common case. Only where the endpoint is unavailable does the step fall to the maintainer. The other `ccr/` endpoints are not documented, because no step of the process uses them.

### Milestones stay with the maintainer

Creating or closing a milestone, and clearing an issue's milestone, stay with the maintainer, as they did when the MCP tools could not do them. `gh api` could now do them, but the issue asks for a new route, not for new delegation. `.claude/commands/coordinator.md` and `triage.md` already agree on the rule.

### The call table is a part of its own

The route needs one owner that the lead, the issue manager, the issue-reading roles, and the commands can link. `squad/README.md` keeps only the reads every issue-reading role needs, so those roles do not have to read the part. `CLAUDE.md` names the route and links the part without restating the refused routes. A second copy of that list would drift from the first.

### The *Never* bullet keeps the refusal list

`squad/lead.md` (*Never*) names GraphQL, the porcelain commands, and branch deletion next to the link to `squad/github.md`. The lead reads *Never* as its list of forbidden actions, so each one is named there. This is the one restatement of the list besides `squad/github.md`.

## Alternatives considered

- **Keep the MCP tools as the route and fall back to `gh api` where they are missing.** Rejected: no session in use has the MCP tools, and two routes would double every instruction for no session that uses the first.
- **Let the coordinator create, close, and clear milestones through `gh api`.** Rejected for this change: it is new delegation, which the issue does not ask for. It can be decided on its own.
- **Keep the call table in `squad/README.md`.** Rejected: every spawn reads the README, and most roles never call GitHub.
- **Leave the ready-for-review step always to the maintainer.** Rejected: the endpoint works in cloud sessions, where the squad runs, and the fallback covers the sessions where it does not.
