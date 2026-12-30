@AGENTS.md

# Reihitsu — Claude-specific notes

Everything above is imported from `AGENTS.md`, which holds the repository instructions for every agent and names the files that hold the rest. This file adds only what applies to Claude Code.

## Environment

Claude runs in a Linux cloud sandbox, so let the repository scripts install .NET 11 into `$HOME/.dotnet` when no `11.*` SDK is present — the sandbox is fresh on every session, so `--no-install` does not apply here. GitHub's API is reached through `gh api` REST calls from `Bash`; [`squad/github.md`](squad/github.md) states why, which routes are refused, and the calls.

## Asking the maintainer

`AskUserQuestion` is the question dialog that `sdd/asking-the-maintainer.md` restricts: use it only for a short question whose options fit in their labels and need no code or background. Every other question — every squad escalation and every output question included — is a chat message in the format `sdd/asking-the-maintainer.md` describes, so its C# blocks render with highlighting, and you end your turn after posting it.

## The squad

Issues are implemented by the squad described in [`squad/README.md`](squad/README.md). Start a run with `/squad <issue>`, or with `/squad <issue> <issue> ...` for one run with one pull request over several issues: the session agent becomes the lead and follows [`squad/lead.md`](squad/lead.md).

The roles are defined as subagents under `.claude/agents/`, one thin wrapper per role, and a second one for the auditor's reduced audit, each of which sets model, effort, and tools and points at `squad/roles/<role>.md`. Continue an agent with `SendMessage` (a deferred tool: load it with `ToolSearch` first) where `squad/lead.md` says to continue; otherwise spawn a role by its `subagent_type` and pass no model argument, so re-tuning a role stays a one-line frontmatter change; [`.claude/agents/README.md`](.claude/agents/README.md) records the current assignment.

The lead manages the pull request; the `issue-manager` agent manages issues, so in a squad run only it writes to the issue tracker, once before the PR is published.

The lead subscribes to the published pull request's activity, instead of polling, only until the CI of its final commit is decided, and then unsubscribes, as `squad/lead.md` section 9 describes; later review comments, the merge, and closed issues no longer reach the session, and the maintainer sends further changes in the chat.

## Compact instructions

These are a hint to the summarizer, not a guarantee; the safeguard is `sdd/work/<slug>/00-lead.md`. When the conversation is compacted, keep: the squad run's slug, lane, issue numbers, branch, and PR number; the audited SHA; the path `sdd/work/<slug>/00-lead.md` with the rule that it holds the maintainer's answers, the decisions taken, the follow-up candidates, and the open worklist; and the last step finished and the next one. Drop handover contents, tool output, and role transcripts: all of it is in files. After a compaction, re-read `00-lead.md` and the latest handovers before acting.

## Custom slash commands

| Command | Purpose |
|---|---|
| `/squad` | Run the squad on one or more GitHub issues, as its lead |
| `/coordinator` | Steer one release milestone: `start`, `triage`, `batch`, and `finish` (release check and release notes); it starts the squad runs the maintainer approves |
| `/process-review` | Evaluate the squad's run notes and the deferred register for runtime and cost, propose process changes, and file the accepted ones as issues |
| `/triage` | Assess open issues without a milestone and assign milestones and labels after the maintainer confirms |
| `/create-rule-doc` | Write or update rule markdown under `documentation/rules/`; it owns the rule-page format |
| `/add-resource-texts` | Add or update localized resource strings |
| `/bump-version` | Raise the version, rebuild the analyzer binaries under `binaries/`, and publish the bump as a pull request; publishing the GitHub release sets the tag |
| `/generate-release-notes` | Write user-facing release notes for a release compared with the previous tag, as one copyable Markdown block |
