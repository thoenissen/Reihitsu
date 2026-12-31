# Run header-blank-lines-ci

- Issue: thoenissen/Reihitsu#2543; pull request 2562, published; branch `claude/issue-2543-header-blank-lines`; lane behavior-change
- This folder holds the CI repair of the published pull request; the note `squad/notes/2026-12-31-header-blank-lines.md` is the record of the run.

## State

- CI of `d1114025`: the job `selfhosting` fails: RH2010 (more than 10 data rows on a test method) reports four test methods this pull request adds. Reproduced on the same commit with `scripts/test.sh --project selfhosting --filter "Name~RH2010"`:
  - `tests/Reihitsu.Analyzer.Test/Formatting/HeaderBlockBlankLineTestsBase{TAnalyzer,TCodeFix}.cs:133`: 18 rows
  - `tests/Reihitsu.Analyzer.Test/Formatting/HeaderElementBlankLineTestsBase{TAnalyzer,TCodeFix}.cs:613`: 14 rows
  - `tests/Reihitsu.Core.Test/UsingDirectiveOrderingSafetySkippedTextTests.cs:117`: 12 rows
  - `tests/Reihitsu.Formatter.Test/Unit/Precheck/UnsupportedSkippedTextTests.cs:125`: 11 rows
- Every other finished job is green; `tooling`, `cost`, and `sonarcloud` were still running.
- Next step: test implementer (`01-test-implementer.md`), then cleaner (`02-cleaner.md`) and validator (`03-validator.md`)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | CI | A CI failure after the third repair round is resolved by narrowing | Repaired in the tests, without narrowing | Only the form of four test methods is wrong; there is no behavior to take back | Tests only; the cases and their expected values stay | with the repair |
