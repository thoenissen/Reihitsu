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
| 2 | Test implementer | #2315 reproduces only with a reduced process stack (`ulimit -s` 1024/2048), not at the default 8192 KB | Accept as reproduced; tests run `scripts/apply-fix.sh` in a child bash with `ulimit -s` | The crash and the unstable verdict the issue reports both show; the stack size differs between machines, so a stable verdict must not depend on it | Tooling only | e63ad01 |
| 3 | Test implementer | #2293 goal "say which diagnostic produced the result" / per-diagnostic status has no defined output format | Dropped: the runner tries diagnostics in source order and applies the first offered action; no per-diagnostic status line. PR states the difference | The issue's purpose (a withheld first fix no longer hides a later offered one) is met by the tested behavior; agent-filed goal | `apply-fix.sh` output is tooling, not a visible surface | e63ad01 |
| 4 | Test implementer | Cost of the deep-nesting tests (up to 7 script runs of ~16 s) | Accept | A stack overflow kills the process, so only a child process can test it; the cost is bounded | Tooling only | e63ad01 |
| 5 | Test implementer | `scripts/compile-fixture.sh` crashes the same way at `ulimit -s 1024`, N = 6400 | Follow-up, not an adjacent fix | Different entry point with its own test cost; tooling follow-ups are not filtered | Tooling only | – |
| 6 | Implementer | #2315 fix lives in `scripts/apply-fix/Directory.Build.props` and `apply-fix.cs`, outside the paths 00-lead named | Accept | A runtimeconfig option of a library does not reach the app; both files are tooling and the change is small | Tooling only | 02f8056 |
| 7 | Auditor | Hints: README "classified the same way in every environment" with a 64 MB-exhausting fixture; `NoFixOffered` summary; `RegisteredActions` not asserted for a later fixed diagnostic | Leave as is | Non-blocking; a fixture past 64 MB still fails identically everywhere, so the README sentence holds; the other two are pre-existing or rare | Tooling only | – |

## Follow-up candidates

- `scripts/compile-fixture.sh` (`CompileFixtureCommand`) crashes with `Stack overflow` on the #2315 fixture (N = 6400) at `ulimit -s 1024` — from 01-test-implementer.md — `issue` (tooling follow-ups are not filtered) → filed as thoenissen/Reihitsu#2372

## Worklist / next step

- 01 test implementer done (e63ad01): #2293 reproduced, #2315 reproduced (reduced stack).
- 02 implementer done (02f8056, c37e20e): 13/13 handed-over tests pass.
- 03 cleaner done (36a72fb): clean.
- 04 spec checker done (2e8c5d0): consistent.
- 05 auditor done (60b111d), audited SHA a2256e1: #2293 pass; #2315 pass, text cleanup (FC-031 test class summary comment in ApplyFixScriptDeepNestingTests.cs).
- 06 cleaner done (8acf72a): comment fixed; TEXT-ONLY PROOF: PASS vs a2256e1, no second audit.
- Next: validator (07).
