# Lead — rh0001-lone-surrogate

- Issue: thoenissen/Reihitsu#2048 — `agent-filed` (goals are proposals). Labels: bug, analyzer, agent-filed. Milestone 1.7.0.
- Slug: `rh0001-lone-surrogate`
- Branch: `claude/amazing-carson-hg759v` (session-designated). Draft PR: thoenissen/Reihitsu#2079.
- Lane: **behavior change**. Reason: the issue reports a crash (AD0001) but no spec decides the intended output; the run writes a new RH0001 requirement deciding whether and where RH0001 reports a lone surrogate escape, which is a visible diagnostic, so the change needs a change doc next to production code.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.
- Maintainer clarifications: the issue has no comments.

## Maintainer answers

- Batch 1 (shape question, after 01-spec-author): 1A — a lone surrogate escape is reported by RH0001 as invalid JSON syntax, zero-length at the `\` of the first unpaired escape; rest of file not validated, other rules use defaults. 2A — this holds for a lone surrogate escape anywhere in the file, including text RH0001 does not otherwise read; a correctly paired escape stays valid.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Audited SHA

(none yet)

## Open worklist / next step

- 02-spec-author: spec written (change doc Draft, RH0001-003 changed, RH0001-010 added). Open output question for the batch before the test implementer: escape + syntax error in one file — A report at syntax error (today), B first in file (02-spec-author.md).
- Next: skeptic (03-skeptic.md), then batch 2 output questions, then change-doc acceptance (status-only follow-up to spec author with the answer), then test implementer.
