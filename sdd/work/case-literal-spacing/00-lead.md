# Lead — case-literal-spacing

- Issue: thoenissen/Reihitsu#2134 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.7.0.
- Slug: case-literal-spacing
- Branch: claude/friendly-gates-3k8mt7 (designated by the session). Draft PR: thoenissen/Reihitsu#2152.
- Lane: behavior-change — the issue requests changed formatter output (a space between `case` and a directly following string or character literal); no spec requirement demands it today, so a change doc is required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; none skipped.
- Clarifications: the only comment is an agent-written triage note (agent footer) — not a maintainer clarification. It says the run is separate from the line-break work and that the gap shipped with the keyword-spacing change of thoenissen/Reihitsu#2131. The issue itself limits the question to the `case` keyword; other keywords before a literal are not part of it.
- Process note: the GitHub MCP server is not available in this session; GitHub is reached through `gh api` (REST) instead.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

- Only if the answer to question 1 is B, C, or D: `case>9:` becomes `case> 9:` (relational pattern spaced on one side) — 01-spec-author.md.

## State

- Last step: spec author 01 — shape question (1: gap behind `case`, options A–D, A recommended). Asked as the first batch.
- Next: wait for the maintainer's answer; then continue the spec author (agent a2879ef1771168c89) with it for the full draft.
