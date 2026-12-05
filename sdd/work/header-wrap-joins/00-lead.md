# Lead — issues #955, #1639

- Branch: `claude/squad-955-1639-s78ax3` (designated by the session)
- Draft PR: thoenissen/Reihitsu#2113
- Slug: `header-wrap-joins`
- Base at claim: `origin/main` 1251eb0
- Lane: **behavior change**

## Issues

| Issue | agent-filed | Lane on its own | Reason |
|---|---|---|---|
| thoenissen/Reihitsu#955 | yes | behavior change | Triage reclassified it as an extension: no requirement covers a colon-ended constructor initializer. Later comments (agent text) say part 2 — the wrap after `where T :` — already ships as FMT-BREAK-037; only part 1, the wrapped constructor-initializer colon, remains. To be verified, not taken as fact. |
| thoenissen/Reihitsu#1639 | yes | behavior change | Requests new formatter behavior for a wrap between `where` and the type parameter; needs a change doc. Its "Before" block is reported as outdated (agent comment: since FMT-INDENT-034 the type parameter already sits one level deeper than `where`, i.e. the issue's option B); the output question needs a fresh Before from `main`. |

Shared mechanism: the line-break phase joining wraps inside a member header (constructor initializer, constraint clause). One lane, two issues — no split needed.

Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when there are follow-up candidates.

## Maintainer clarifications

- Triage (2026-12-05, maintainer-decided per the comment): the planned run of #955, #1639, #1829 is split; this run covers #955 and #1639; #1829 runs later with #2102.
- All other comments carry the agent footer and are proposals, not clarifications.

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
