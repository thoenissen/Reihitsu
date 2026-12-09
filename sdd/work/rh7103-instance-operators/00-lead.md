# Lead — rh7103-instance-operators

- Issue: thoenissen/Reihitsu#2072 — RH7103: decide whether a C# 14 instance operator without `static` counts as an instance member. Labels: enhancement, analyzer, `agent-filed` (goals are proposals). Milestone 1.8.0. No comments, so no maintainer clarifications.
- Branch: `claude/dreamy-cori-cj0obd` (session-designated). Draft PR: thoenissen/Reihitsu#2188.
- Slug: `rh7103-instance-operators`.
- Intake check (main 2e9d7af): `scripts/apply-fix.sh RH7103` over the issue's input (class with `public void operator +=(int x)` followed by `public static C operator +(C a, int x)`) gives `no-diagnostic` under LF and CRLF. The goal does not hold yet; the run goes on.
- Lane: behavior-change — the issue asks to change requirement RH7103-002 (which operators count as static), a change to what the analyzer reports; a change doc is required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.
- The issue itself poses the output question (A: keep every operator static; B: an operator without `static` counts as instance, recommended by the issue). It is asked in the batch before the test implementer.

## Maintainer answers

- Batch 1 (shape questions from 01-spec-author.md): maintainer chose 1B and 2B1, as recommended — an operator or conversion operator counts as an instance member exactly when it has no `static` modifier, so a static operator after an instance operator of the same group is reported and moved by the existing fix, for every case listed under question 1; the CS0558 input of question 2 is reported too.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- 01 spec author: verdict shape question (b448023). Output questions 1 (A/B) and 2 (B1/B2, only under B) asked to the maintainer as the run's first batch.
- Answers received (1B, 2B1). 01 spec author full draft: change doc written (0ad2a61), `sdd/changes/2026-12/rh7103-instance-operators.md` (Draft). Lane check confirmed behavior-change.
- Next: skeptic (02) running; then accept change doc (status-only follow-up to spec author if needed), test implementer.
