# Lead — formatter-skip-query

- Issues: thoenissen/Reihitsu#1816 (`agent-filed`), thoenissen/Reihitsu#1723 (`agent-filed`) — goals are proposals.
- Branch: `claude/ecstatic-darwin-kqz7sm` (session-designated). Draft PR: thoenissen/Reihitsu#2044.
- Slug: `formatter-skip-query`
- Lane: **bug-fix**.
  - #1816: the ordered whole-document skip checks (syntax errors, generated source, hiding carrier) are stated in several callers, and one of them already drifted; a production-only consolidation with unchanged output, no change doc.
  - #1723: the Playground keeps a private copy of the formatter's syntax-error check; same mechanism (a formatter skip decision copied by a caller), production-only, unchanged output.
  - Both share the mechanism: one formatter query owns the whole-document skip decision.
- Roles run: skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. Spec author only for a clarification (bug-fix lane).
- Maintainer clarifications: none. The only issue comment (on #1816) carries the agent footer, so it is agent text: it plans both issues as one run and says the shape of the new formatter member is decided in this run.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | #1816 says the shape of a new public formatter member is an owner decision | Decided by the lead, not escalated | No assembly is a public API (`maintainer.md`); code implementing the issue's own fix, a new type included, is not escalation 9 | The API is internal; the issues require unchanged CLI, trace, and Playground output | — |
| 2 | Start | GitHub MCP server unavailable in this session | Use `gh api` (REST) for PR and issue reads/writes | Only tool the harness provides | Tooling only | — |

## Follow-up candidates

(none yet)

## Audited SHA

(none yet)

## Worklist / next step

- Next: spawn the skeptic.
