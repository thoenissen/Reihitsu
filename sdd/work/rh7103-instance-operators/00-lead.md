# Lead — rh7103-instance-operators

- Issue: thoenissen/Reihitsu#2072 — RH7103: decide whether a C# 14 instance operator without `static` counts as an instance member. Labels: enhancement, analyzer, `agent-filed` (goals are proposals). Milestone 1.8.0. No comments, so no maintainer clarifications.
- Branch: `claude/dreamy-cori-cj0obd` (session-designated). Draft PR: thoenissen/Reihitsu#2188.
- Slug: `rh7103-instance-operators`.
- Intake check (main 2e9d7af): `scripts/apply-fix.sh RH7103` over the issue's input (class with `public void operator +=(int x)` followed by `public static C operator +(C a, int x)`) gives `no-diagnostic` under LF and CRLF. The goal does not hold yet; the run goes on.
- Lane: behavior-change — the issue asks to change requirement RH7103-002 (which operators count as static), a change to what the analyzer reports; a change doc is required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.
- The issue itself poses the output question (A: keep every operator static; B: an operator without `static` counts as instance, recommended by the issue). It is asked in the batch before the test implementer.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- 01 spec author: verdict shape question (b448023). Output questions 1 (A/B) and 2 (B1/B2, only under B) asked to the maintainer as the run's first batch.
- Next: wait for the answers; then continue the spec author (01) with them for the full draft.
