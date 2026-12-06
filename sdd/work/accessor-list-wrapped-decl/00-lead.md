# Lead — thoenissen/Reihitsu#1830

- Issue: thoenissen/Reihitsu#1830 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.7.0.
- Slug: `accessor-list-wrapped-decl`
- Branch: `claude/eager-dijkstra-kl0gnu` (session-designated). Draft PR: thoenissen/Reihitsu#2121.
- Base at claim: `a13a845` (origin/main).
- Lane: **behavior change**. Reason: the issue asks for changed formatter output (an accessor list that today is expanded stays on one line) and raises output questions; FMT-BREAK-024 is to be clarified, so a change doc is expected.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if there are follow-up candidates. None skipped.

## Context from the issue's comments (all agent text, carrying the agent footer — proposals, not maintainer clarifications)

- Triage note: planned for 1.7.0 after thoenissen/Reihitsu#1829 (now closed) and #953; the output question is to be asked in this run.
- Coordinator plan: item 15 of thoenissen/Reihitsu#1442 (an accessor list that cannot be joined because of a comment or a line break in its declaration is expanded instead of left as written) uses the same accessor-list code and was planned alongside this run, linked with `Refs`.
- A later change (FMT-BREAK-056, thoenissen/Reihitsu#2116) now joins `public int⏎P { get; set; }`; per that note the property case of the issue remains only where a comment in the gap keeps the line break (`public int // c⏎P { get; set; }`).
- thoenissen/Reihitsu#2054 (closed, PR) pinned the one-line list for an indexer wrap the phase joins (before `[`/`]`) and extended this issue with the indexer members of a declaration that stays over several lines. Related open: thoenissen/Reihitsu#2058 (two-pass indexer layout), thoenissen/Reihitsu#2059 (attributed accessor list behind a joined declaration).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | GitHub MCP server is not available in this session; how to read and write GitHub? | Use `gh api` (REST) read-only for issue reads by roles; the lead uses `gh api` for the PR | The session's environment offers only `gh api`; no MCP tools exist | Tooling only | – |
| 3 | Spec author | Ask the issue's two questions as one? | Yes, one shape question (property behind a comment; declarations that stay wrapped) | One decision; separate answers could contradict | Internal question layout | 6865b2c |
| 2 | Start | Is thoenissen/Reihitsu#1442 part of the run? | No: the prompt names only #1830. Where #1442 item 15's inputs coincide with #1830's case (an accessor list behind a declaration the phase cannot join), they are neighbours of the run's question; the PR may link #1442 with `Refs` | `lead.md` §1 and `several-issues.md`: only the prompt selects issues | Scope only | – |

## Follow-up candidates

- If B is chosen: RH5408 does not report a multi-line auto-accessor list behind a wrapped property signature that the formatter would collapse (rule gap per P11) — 01-spec-author.

## Audited SHA

(none yet)

## Worklist / next step

- 01-spec-author: shape question (1 question, options A/B/C, recommended B). Asked to maintainer as batch 1; waiting.
- Next: continue spec author with the answer for the full draft.
