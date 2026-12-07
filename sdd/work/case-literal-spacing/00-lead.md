# Lead — case-literal-spacing

- Issue: thoenissen/Reihitsu#2134 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.7.0.
- Slug: case-literal-spacing
- Branch: claude/friendly-gates-3k8mt7 (designated by the session). Draft PR: thoenissen/Reihitsu#2152.
- Lane: behavior-change — the issue requests changed formatter output (a space between `case` and a directly following string or character literal); no spec requirement demands it today, so a change doc is required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; none skipped.
- Clarifications: the only comment is an agent-written triage note (agent footer) — not a maintainer clarification. It says the run is separate from the line-break work and that the gap shipped with the keyword-spacing change of thoenissen/Reihitsu#2131. The issue itself limits the question to the `case` keyword; other keywords before a literal are not part of it.
- Process note: the GitHub MCP server is not available in this session; GitHub is reached through `gh api` (REST) instead.

## Maintainer answers

- Q1 (shape, first batch) — gap behind `case` when no space is written: maintainer chose **A** ("as recommended"): one space behind every `case` keyword, in a `case` label and in `goto case`, whatever token follows (literals of every form, `(`, `-`, `>`, `~`, `[`, ...).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

- (dropped) `case>9:` → `case> 9:` — covered by answer 1A; no follow-up.

## State

- Last step: spec author 01 — shape question (1: gap behind `case`, options A–D, A recommended). Asked as the first batch.
- 02-spec-author: change doc `sdd/changes/2026-12/case-keyword-spacing.md` (Draft) + FMT-SPACE-033; commit 2f3ca54; lane check confirmed. Architecture test fails only on the uncovered FMT-SPACE-033 (expected until tests).
- Next: skeptic (03) running; then decide whether the comment rows and the RH5205 row of the change doc are covered by answer 1A, accept the doc, test implementer.
