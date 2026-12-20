# Run: fixture-runner-robustness

- Issues: thoenissen/Reihitsu#2293 (agent-filed), thoenissen/Reihitsu#2315 (agent-filed). Goals of both are proposals.
- Branch: `claude/determined-sagan-zzrm4i` (session-designated). Draft PR: thoenissen/Reihitsu#2368.
- Slug: `fixture-runner-robustness`
- Lane: **tooling**, for both. Both change only `src/Reihitsu.Tooling` (the fixture runner behind `scripts/apply-fix.sh`), `tests/Reihitsu.Tooling.Test`, and possibly `scripts/README.md`; the lane-check table classifies these as tooling and text. They share one mechanism (the fixture runner), so one run.
- Roles run: test implementer, implementer, cleaner (C# changes), spec checker, auditor, validator. Skipped: spec author and skeptic (the tooling lane runs neither; no spec under `sdd/specs/` covers `Reihitsu.Tooling`).
- Maintainer clarifications: the only comments are triage notes (agent footer) that assign milestone 1.9.0 and pair the two issues in one tooling run; they are agent text, not clarifications.

## Intake check

- #2293: no concrete fixture in the issue, so no script run. On `main` (4826d71), `src/Reihitsu.Tooling/FixtureRunner.cs:346` still requests actions only for `diagnostics[0]`: the goal does not hold yet.
- #2315: ran the issue's generator (N `(`, `a`, N ` + 1)(0)`, inside `dynamic a = 0;` method body) through `scripts/apply-fix.sh --diagnostics-only RH3002` on `main` (4826d71), 3 runs each for N = 6400 and N = 1600: every run exit 0, `no-diagnostic` under LF and CRLF, no stack overflow, no `parse-error`. **The reported bug does not show here** → the test implementer attempts the reproduction first (lead.md section 3).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Reproduction-only pass for #2315 before the lane's roles | One test-implementer spawn: reproduction attempt for #2315 and, for #2293, its tests; if #2315 reproduces, the same pass writes its matrix too | The tooling lane's first role is the test implementer anyway, so no other role sits between the reproduction pass and the matrix pass; one spawn per role for the run | `apply-fix.sh` is repository tooling, not a visible surface | – |

## Follow-up candidates

(none yet)

## Worklist / next step

- Next: test implementer (01).
