# Lead — documentation-rules-every-declaration

- Issue: thoenissen/Reihitsu#1292 (`agent-filed`)
- Branch: `claude/issue-1292-documentation-rules-every-declaration`; draft PR: thoenissen/Reihitsu#2463
- Slug: `documentation-rules-every-declaration`
- Blocker thoenissen/Reihitsu#1260: closed as completed.

## Intake check

Run with `scripts/apply-fix.sh --diagnostics-only` on `main` at `dedcf31`, LF and CRLF. The goal does not hold yet:

- RH8102: silent for a named `<param>` on a class without a primary constructor, a parameterless constructor, a property, and a field; reported for a mismatch on `M(int a, int b)`.
- RH8103: reported on a class; silent on an interface.
- RH8109: silent for `<typeparam name="T">` on a non-generic class, a constructor, a property, and a non-generic method.
- RH8110: reported on a class and an interface. Unnamed elements (`<typeparam name="T">` was used on the constructor) were not run on a constructor.
- RH8202: silent on a class, an interface, a method, and a field.

## Lane

`behavior-change`: the issue requests new diagnostics of existing rules; a change doc is required. Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager only when there are candidates marked `issue`. None skipped.

## Maintainer answers

- Before the run (recorded in the closing comments of thoenissen/Reihitsu#1195 and thoenissen/Reihitsu#1199, round 7b of thoenissen/Reihitsu#912, 2026-10-20): option A for both. RH8102, RH8103, RH8109, RH8110, and RH8202 report on every documentable declaration. These comments carry the agent footer and record the maintainer's round answers.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

- Handed over to a new session at the maintainer's request, because the first session started without the repository. That session continues this claim: same branch, same draft pull request, no new claim.
- Done: claim, `scripts/prepare.sh` (to be run again in the new session), intake check, lane. No role has handed anything over; a spec author was started and stopped without a result.
- Next step: spawn the spec author, handover `01-spec-author.md`.
- Parallel runs with claims in neighbouring rules, from the list of open pull requests: thoenissen/Reihitsu#1293 (RH8107), #1349 and #1710 (RH8306), #1711 (partial member documentation), #1352 (RH8309). Check for overlap when merging `main`.
