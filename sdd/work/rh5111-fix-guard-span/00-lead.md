# Run rh5111-fix-guard-span

- Issue: thoenissen/Reihitsu#2050 — `agent-filed` (goals are proposals). No issue comments.
- Slug: `rh5111-fix-guard-span`
- Branch: `claude/lucid-tesla-40t732` (session-designated); draft PR thoenissen/Reihitsu#2081
- Lane: behavior-change — the issue asks to change whether the RH5111 code fix is offered (a visible code-fix result), which needs a change doc and production code.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped.
- Maintainer clarifications: none.

## Maintainer answers

Q1 (shape question from 01-spec-author.md, A/B/C on the RH5111 fix guard): the maintainer chose **B** — withhold the RH5111 fix only for a comment, directive, or excluded code in the two gaps around the `=`, for every construct kind RH5111 reports; elsewhere the fix is offered wherever the formatter formats the construct. Covers neighbours 1a–1f as shown under B in 01-spec-author.md.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Continue the spec author for the full draft, or spawn fresh? | Fresh agent | Its context grew ~83k tokens and its cache is cold (>5 min), above the ~50k cold threshold | Process only | — |

## Follow-up candidates

- RH5111 / formatter: an `#if` inside an indexer target re-indents the active branch and the `]` out of line with the excluded branch (whole-document formatting; the RH5111 fix reaches it under B). Named in `02-spec-author.md`, *Follow-up candidates*.

## State

- Audited SHA: —
- Open worklist: —
- Last step: spec author 01 handed over `shape question`; Q1 asked as first batch.
- Last step: spec author 02 — change doc written (Draft), spec diff RH5111-005 at a4e5ae6; lane check confirmed behavior-change.
- Next step: skeptic (03) on the spec diff; then accept change doc, output batch if any, test implementer.
