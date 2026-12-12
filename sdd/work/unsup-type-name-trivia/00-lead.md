# Lead — unsup-type-name-trivia (CI repair)

- Issue thoenissen/Reihitsu#2122, PR #2278 (published), branch `claude/fervent-planck-7urr8j`, lane behavior-change. The run's record is `squad/notes/2026-12-12-unsup-type-name-trivia.md`.
- CI repair = repair round 2 of the run (round 1 was a change-doc sentence).

## CI failure (final commit 36e321d)

- Check `sonarcloud` (job 150784255785), which runs the test suites: 1 failure in `Reihitsu.Formatter.Test`:
  `DeclarationTypePrecheckCostTests.LongParameterListOfGenericTypesIsCheckedWithinBudget` — "The time of the node-level check of a long parameter list of generic types under LF line endings must stay within 3 s; it took 3.13 s."
- The same test passed in the `build-and-test` check on the same commit, and in the local validator run.
- The test was added by this PR. Classification: PR-introduced.

## Maintainer answers

See the run note; none new.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Worklist / next step

- Test implementer 01: root cause and repair of the failing cost test.
- Test implementer 01 (e9f35f6): the test's input was 8× the other cost tests; in the parallel suite under coverage it exceeded the budget. Repaired by `ParameterCount = 5000`; a quadratic walk still fails the budget by ~5×. Production unchanged.
- Follow-up candidate: the FMT-UNSUP-024 check roughly doubles the node-level precheck time on a long parameter list (96 → 186 ms at 20k), a constant factor (01-test-implementer.md).
- Next: cleaner 02, validator 03, issue manager 04, delete sdd/work, push with a commit without [skip ci].
