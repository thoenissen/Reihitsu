# Lead — rh3002-shared-parse-check

- Issues (prompt order): thoenissen/Reihitsu#1603 (agent-filed), thoenissen/Reihitsu#877 (agent-filed). Both goals are proposals.
- Branch: `claude/upbeat-heisenberg-1wssgd` (session-designated). Draft PR: #2036.
- Slug: `rh3002-shared-parse-check`
- Lane: **bug fix**.
  - #1603: moves RH3002's private generic-name scan onto the shared `RewriteParseUtilities` check, settles the overlap with `TokenSeparationUtilities.WouldMergeIntoOneToken`, and bounds the recursion of `HaveSameTokensAndStructure`. Production paths, no visible output change intended, so no change doc: bug fix.
  - #877: RH3002 guards backed or replaced by an exact re-parse check (item 1), a per-tree decision cache (item 2), cancellation in the bound test helper (item 3), and fixture hygiene (item 4). Production and test paths, no visible output change intended (the issue forbids changing RH3002's ID, severity, message, or documentation unless required): bug fix.
  - Shared mechanism: the RH3002 decision "does removing this pair still parse the same", and who owns it.
- Roles run: skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. Spec author only on a clarification. Issue manager before publishing if follow-up candidates exist.
- Maintainer clarifications: triage comments on both issues carry the agent footer, so they are agent text, not maintainer clarifications. Their content: #1603 overlaps item 1 of #877; whichever runs first should cover or narrow the other. Both are in this run.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Last step: claim pushed (5bddaf6), draft PR #2036, SDK prepared.
- Next: skeptic (01).
