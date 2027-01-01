# Lead — type-closing-brace-semicolon, CI repair

- Issue: thoenissen/Reihitsu#2064; PR thoenissen/Reihitsu#2573, published. Lane: behavior-change.
- Record of the run: `squad/notes/2027-01-01-type-closing-brace-semicolon.md`. The spec is `sdd/specs/analyzer/RH3108.md`.
- This is repair round 3, the last one: a red CI check on 72c913e. Every output question is answered; none is open.

## Finding

CI job `selfhosting`, test `AnalyzerReportsNoViolationsOnOwnSourceCode ("RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer")`:

- `tests/Reihitsu.Analyzer.Test/Clarity/RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnotherBuildTests.cs:231` — 13 data rows, limit 10.
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCommentTests.cs:90` — 16 data rows, limit 10.

`main` at 0b87500 is green. The local runs did not include this test.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 15 | CI | Two test methods exceed RH2010's row limit | Test implementer repairs them without losing a case; then cleaner and validator, with the whole self-hosting project | Caused by the PR | Tests only | pending |

## Next step

Test implementer (`01-test-implementer.md`), cleaner (`02-cleaner.md`), validator (`03-validator.md`); then delete this folder, extend the note, correct the PR text about local checks, push without `[skip ci]`.
