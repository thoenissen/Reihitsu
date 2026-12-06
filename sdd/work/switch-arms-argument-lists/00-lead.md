# Lead — thoenissen/Reihitsu#956

- Issue: thoenissen/Reihitsu#956 — one switch-expression arm per line, and argument lists laid out like parameter lists. Label `agent-filed`: goals are proposals. Milestone 1.7.0.
- Slug: `switch-arms-argument-lists`
- Branch: `claude/squad-956-jd9so1` (designated by the session). Draft PR: #2143.
- Lane: behavior change — the issue requests changed formatter output (new requirements replacing non-goals of `sdd/specs/formatter/line-breaks.md`).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if there are follow-up candidates. None skipped.

## Context from the issue and its comments (summarized; all comments carry the agent footer, so they are context, not maintainer clarifications)

- The issue cites decisions Q4 and Q6 recorded on thoenissen/Reihitsu#918 (an agent-written comment recording them as decisions): one switch-expression arm per line; argument lists laid out like parameter lists (leading comma moves up, a `)` on its own line follows the last argument); formatter only.
- The leading-comma half of part 2 is already done (thoenissen/Reihitsu#1635, FMT-BREAK-012/FMT-BREAK-038). The analyzer rule for commas was split to thoenissen/Reihitsu#1739; this issue stays formatter-only.
- Remaining per the issue's own status section and a later inventory comment: (a) a closing `)` of a multi-line argument list on its own line — either it follows the last argument, or the shape is kept and RH5102 stops reporting it (SHARED-DIAG-010); attribute argument lists named as further instances; (b) one switch-expression arm per line, including a comma that starts a line between arms, and an arm behind a multi-line arm value (anonymous method / block lambda) staying on the closing brace's line. Both are described there as open output choices.
- Triage note: this issue runs alone.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Audited SHA

(none yet)

## Open worklist / next step

- Next: spawn the spec author.
