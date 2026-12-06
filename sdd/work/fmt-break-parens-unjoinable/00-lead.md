# Lead — fmt-break-parens-unjoinable

- Issue: thoenissen/Reihitsu#1442 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.7.0.
- Slug: `fmt-break-parens-unjoinable`
- Branch: `claude/exciting-volta-trncos` (session-designated). Draft PR: thoenissen/Reihitsu#2132.
- Base at claim: `47eb0e4`.
- Lane: **behavior change** — the issue requests changed formatter line-break behavior (items 15, 17, 18) and names a change doc for FMT-BREAK-018/-022/-024/-025.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if there are follow-up candidates. None skipped.

## Context (no maintainer clarifications)

Both issue comments carry the agent footer, so they are agent text, not maintainer clarifications. Summary:
- A comment notes item 18 (parenthesized `case` pattern: `case` alone, `(` on the next line) is still observed on the current formatter.
- A coordinator comment (2026-12-04) planned item 15 to be done with #1830 (linking this issue with `Refs`), and items 17 and 18 in a run of their own that closes this issue. #1830 was closed by #2121, which does not reference #1442; #2121 says a list with a comment, directive, or disabled text between the declaration and its `{` keeps today's output and FMT-BREAK-024 leaves that case undecided. #2116 joins a declaration's type and name and head keywords; #2126 restated which line breaks count for FMT-BREAK-022. Whether item 15 is still open on `main`, wholly or partly, is for the spec author and skeptic to establish on `main` as it is now.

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

- Next: spawn spec author.
