# Lead — rh2004-operator-public

- Issue: thoenissen/Reihitsu#1435 — RH2004 fix adds `public` to operators (behavior change). Labels: enhancement, analyzer, `agent-filed` (goals are proposals). Milestone 1.8.0. No comments.
- Slug: `rh2004-operator-public`
- Branch: `claude/busy-albattani-b82r5h` (session-designated). Draft PR: thoenissen/Reihitsu#2186.
- Lane: **behavior-change** — the issue requests new code-fix behavior: RH2004-006 today excludes operators and conversion operators from the fix's requirement; adding `public` there widens that requirement (change doc).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped.

## Intake check

`scripts/apply-fix.sh RH2004` on `main` (09320fb) over two fixtures, LF and CRLF:

- `struct S { static S operator -(S a) { return a; } }` → fix writes `private static S operator -(S a)` (and `internal struct S`).
- `struct T { static implicit operator int(T t) { return 0; } }` → fix writes `private static implicit operator int(T t)`.

`private` on a user-defined operator does not compile (CS0558). The goal does not hold yet; the run goes on.

## Maintainer clarifications

None on the issue. The issue cites an earlier maintainer decision (round 7b of #912, 2026-10-20, option A of #1254 Q1) choosing that the fix adds `public` to operators. Explicit interface operators are out of scope (handled by #1288, closed).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- 01 spec author done (12333f9): change doc `sdd/changes/2026-12/rh2004-operator-public.md` (Draft), new RH2004-007, 3 visible output changes. Lane check after it: confirmed behavior-change.
- Next: skeptic (02) running; then output-question batch (the change doc's 3 visible changes) before the test implementer.
