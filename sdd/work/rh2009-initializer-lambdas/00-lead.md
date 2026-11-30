# Lead — rh2009-initializer-lambdas

- Issue: thoenissen/Reihitsu#1916 — RH2009: lambdas outside every judged member (field, property, event initializer) — `agent-filed` (goals are proposals).
- Slug: `rh2009-initializer-lambdas`
- Branch: `claude/sweet-franklin-0nz7fi` (session-designated); draft PR thoenissen/Reihitsu#2043
- Lane: **behavior change** — the issue requests new reporting behavior of RH2009 (a diagnostic where none is reported today), so a change doc and production change are expected.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.
- Maintainer clarifications on the issue: none (no comments). The issue carries a drafted output question (report the initializer lambda on its own vs. leave it unreported); it is not yet answered and goes into the batch before the test implementer.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Last step: spec author 01 handed over `shape question` (87cc7d4): Q1 how initializer lambdas are judged (A judge initializer like expression-bodied property, report on name / B lambda on its own at `=>` / C not reported), Q2 constructor initializers (A stay unjudged / B judged).
- Next: waiting for maintainer answers to Q1, Q2; then continue spec author 01 (or fresh) for the full draft.
