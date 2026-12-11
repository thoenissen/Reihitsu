# Lead — chained-members-fix-order

- Issue: thoenissen/Reihitsu#2192 — SHARED-FIX-007: single fixes of chained members give the same result in any order. Labels `bug`, `analyzer`, `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/kind-keller-jieiil` (session-designated). Draft PR: #2245.
- Slug: `chained-members-fix-order`.
- Lane: **behavior-change**.
  - Reason: the issue's required output is an open question whose readings (B, C) change what a single fix writes for chained members; the condition *The line begins with a member* is specified today as read on the document the fix is applied to (SHARED-FIX-007), so today's order-dependent result follows the spec as written. Changing it is a changed requirement with a visible output, so it needs a change doc.
  - Roles run: spec author → skeptic → (output questions) → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.
- Intake check: none. The case needs the single fixes applied in a non-document order; `scripts/apply-fix.sh` applies them in its own order and cannot select one, so no repository script runs the issue's input. The skeptic keeps the premise check, and the test implementer's reproduction confirms it.
- Maintainer clarifications on the issue: none. The one comment is an agent triage note (milestone 1.8.0; issues #1773 and #1443 touch the same owner and run after this one).

## Maintainer answers

- Q1 (shape question, 01-spec-author.md): a member that starts behind the end of the member in front of it — answer **B** ("as recommended"): the fix on a chained member already gives it its own lines in the column of the line where the chain's first member starts and moves the next member to the next line; the line where the chain starts decides (a chain starting on a one-line type header stays as today). Every order of single fixes then gives the Fix All result. The RH5412–RH5418 withholding at the same boundary is to be shown concretely in the next batch.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Continue the spec author with the answer, or spawn fresh? | Fresh agent | Context growth 77.8k with a cold cache, above the 50k mark (lead.md section 4) | Process only | — |

## Follow-up candidates

(none yet)

## State

- Last step finished: spec author handed over `shape question` (01-spec-author.md, question 1, options A–D, recommends B).
- Maintainer answered Q1: B.
- Spec author full draft done (02-spec-author.md, d3bdcb6): change doc Draft; open output questions 1 (empty types, RH5412–RH5416/RH5418) and 2 (comment tail); item 3 lists further visible changes following answer 1B.
- Next step: skeptic; then batch 2 (questions of 02 plus skeptic's).
