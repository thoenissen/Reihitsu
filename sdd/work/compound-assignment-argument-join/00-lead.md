# Lead — compound-assignment-argument-join

- Issue: thoenissen/Reihitsu#1652 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.7.0.
- Branch: `claude/determined-noether-9jidl9` (session-designated). Draft PR: thoenissen/Reihitsu#2055.
- Slug: `compound-assignment-argument-join`
- Lane: **tests** — the issue asks which layout an argument list gets once the wrap inside a compound-assignment argument is joined; no requirement decides it. A coordinator comment on the issue (agent text, not a maintainer clarification) reports that `main` already produces the issue's option A (`M(x += 1, y);`). If confirmed, the run specifies and pins existing behavior: spec + tests, no production change.
- Roles run: spec author, skeptic, test implementer, cleaner, spec checker, validator. Skipped: implementer and auditor (tests lane has none). Issue manager only if follow-up candidates exist.
- Maintainer clarifications: none (the only comment is agent text).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Scope of the new requirement: assignment joins only, or every join inside a list element | Assignment joins only (FMT-BREAK-047) | Covers the issue; the general rule would put the member-access case in question and leave the tests lane | It states the output `main` already writes for the issue's case | 3506251 |

## Follow-up candidates

- Member access split inside one argument (`M(e.⏎B, y)`, `M(e⏎.B, y)`) is joined but the list stays multi-line (`M(e.B,⏎  y)`); carries the output question as drafted in `01-spec-author.md` (recommended `M(e.B, y);`).

## Worklist / next step

- Done: spec author (01, commit 3506251, FMT-BREAK-047 added, FMT-BREAK-012 pointer). Lane check tests: OK.
- Next: skeptic (02), then the output-question batch (issue's question with its neighbours) before the test implementer.
