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

- Spec author handed over `shape question` (01). Asked output questions 1 (A/B) and 2 (boundary, only if 1A) as the first batch; answered 1A, 2A. Next: continue the spec author (agent ab7ce8ccf82401bef) with the answer for the full draft, then skeptic.
