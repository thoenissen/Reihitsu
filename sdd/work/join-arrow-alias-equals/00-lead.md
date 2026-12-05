# Lead — join-arrow-alias-equals

- Branch: `claude/serene-sagan-03rg22` (designated by the session)
- PR: thoenissen/Reihitsu#2094 (draft claim)
- Base at claim: `4ed267c` (origin/main)
- Slug: `join-arrow-alias-equals`
- Lane: **behavior change**

## Issues

| Issue | agent-filed | Lane | Reason |
|---|---|---|---|
| thoenissen/Reihitsu#1648 — a lambda `=>` written alone on its line is joined | yes | behavior change | requested change of formatter output (layout of a lambda arrow below its parameter list); needs a change doc |
| thoenissen/Reihitsu#1863 — an accessor's `=>` on its own line is joined onto the accessor keyword's line | yes | behavior change | requested change of formatter output (accessor arrow layout); needs a change doc |
| thoenissen/Reihitsu#1646 — the `=` of a using alias below its name is joined onto the alias line | yes | behavior change | requested change of formatter output (using-alias `=` layout); needs a change doc |

Shared mechanism: the formatter's line-break decision for a token written at the start of its own line (an arrow or an alias `=`) that is joined onto the preceding line. Three issues, no code fix, one component (the formatter) — the batch size is fine.

Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Clarifications (comments on the issues)

All three comments are coordinator notes under the maintainer's account with the agent footer, so they are agent text (proposals), not maintainer clarifications:

- #1648: observed on `main` at `6bb4a8ada`: the gap *behind* a lambda's `=>` is already joined (FMT-BREAK-041); only the gap *in front of* `=>` remains open. To be verified by the run.
- #1863: the issue's Before block is outdated: since the continuation indent change (FMT-INDENT-034), `get⏎=> _v;` keeps the `=>` line with a continuation indent, which is the issue's option B. The output question needs a new Before.
- #1646: the issue's Before block is outdated: since FMT-INDENT-034, `using Alias⏎= System.String;` keeps the `=` line with a continuation indent (the issue's option B). The output question needs a new Before.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- Next: spawn the spec author (change doc + spec diff; output questions for each issue with real Before outputs).
