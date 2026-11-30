# Lead — rh0001-duplicate-keys

- Issue: thoenissen/Reihitsu#1867 — RH0001: a setting written twice in one section of `reihitsu.json` (unconfirmed). Label `agent-filed`: premise and goals are proposals.
- Slug: `rh0001-duplicate-keys`
- Branch: `claude/gifted-meitner-1x2zli` (session-designated); draft PR thoenissen/Reihitsu#2042
- Lane: behavior-change. Reason: the issue asks whether RH0001 should report a key written twice in one section — a possible new diagnostic case (visible output) that no spec decides, plus a spec change to `sdd/specs/analyzer/RH0001.md`. The claim may be wider than the final diff (option B could end as specs + tests).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when there are follow-up candidates.

## Issue summary

Premise (derived from reading `ConfigurationManager`, not run): a key written twice in one section is not reported by RH0001 and the later value replaces the earlier one. Question to the maintainer: A — report the second occurrence as an invalid setting; B — leave it, the later value wins silently, and the spec states that. Done when: the "before" is confirmed by a test, then the answer is written into the RH0001 spec and, for A, implemented with a covering test.

Issue comment (agent text under the maintainer account — a proposal, not a clarification): the parser already reads with `Utf8JsonReader`, so detecting a duplicate key per section would be cheap; the output question should be re-asked with that cost.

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

- Next: spawn spec author (01).

- 01 spec author: shape question (two output questions: what is reported; which occurrence takes effect). Premise confirmed by running. Asked as the first batch; waiting for the maintainer.
