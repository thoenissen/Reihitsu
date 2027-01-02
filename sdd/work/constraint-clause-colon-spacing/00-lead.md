# Lead — constraint-clause-colon-spacing (CI repair)

- Issue: thoenissen/Reihitsu#1638; PR #2590, published. Lane: behavior-change. The run's record is `squad/notes/2027-01-02-constraint-clause-colon-spacing.md`.
- CI of 42e30d3 (run 53301955113, job `selfhosting`) failed; the same job is green on `main` (bbc7731). One of 8398 tests failed: `AnalyzerReportsNoViolationsOnOwnSourceCode("RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer")`, with two violations:
  - `tests/Reihitsu.Analyzer.Test/Formatting/RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzerTests.cs:194` — 14 data rows, limit 10
  - `tests/Reihitsu.Analyzer.Test/Shared/SpacingNextToCommentsTests.cs:108` — 11 data rows, limit 10
- Every other finished check is green.

## Maintainer answers

Answers 1A to 5A are in `sdd/changes/2027-01/constraint-clause-colon-spacing.md`, *Decisions*.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | CI | Is the failure this PR's? | Yes; repair round 2 of 3 | The job is green on `main`, and both methods got rows in this PR | Only tests change; no expected value does | |

## Follow-up candidates

_None._

## State

- Test implementer (01) and cleaner (02) done.
- On the maintainer's request `main` 3d24ba7 is merged: it goes back to Roslyn 5.12. No file overlaps. The validator that ran on the tree before the merge was stopped; its result does not count.
- Next: validator (03) on the merged tree, default set and the whole self-hosting project; then delete this folder, extend the note, and push with a trigger commit.
