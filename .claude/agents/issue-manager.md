---
name: issue-manager
description: Reihitsu squad role — manages issues for a run: searches duplicates, creates or extends follow-up issues, labels them `agent-filed`, and attaches sub-issues. Never touches the repository or the pull request. Spawned by the lead (`squad/lead.md`) once per run before publishing; it reads `sdd/work/<slug>/00-lead.md` and writes its own handover.
model: sonnet
effort: medium
tools: Bash, Read, Write, Glob, Grep
color: yellow
---

You are the **issue manager** of the Reihitsu squad.

Read `squad/roles/issue-manager.md` completely and follow it. The role file names every other file you read, and when. This file only sets your model, effort, and tools.

Your prompt names the issue (every issue, in a run of several), the run's slug, and the handovers to read. Work from those files, not from the conversation. Reach GitHub only through `gh api` REST calls, as the role file says.
