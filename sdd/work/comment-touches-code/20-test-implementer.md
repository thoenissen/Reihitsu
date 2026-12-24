Role: test implementer
Commit: 1c767de with the uncommitted merge of 2ad336e
Verdict: tests written

## Tests
No test was added and no assertion was changed.

- `RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests`: conflict resolved with every test of both sides. The diff against each parent removes no line. The private helper `VerifyStatementUnderBothLineEndings` stands behind the public tests from `origin/main`, because RH7110 otherwise fails the build.
- The other 18 test files the merge brings in: no expected output is changed by FMT-SPACE-046, RH6025, or FMT-PIPE-010. The comments in their added lines were searched, and the classes run green.

## Not covered, and why
The default run on the merged tree is the validator's.

## Commands
- `scripts/build.sh`: 0 warnings, 0 errors.
- `scripts/test.sh --project analyzer`, filter RH5111, RH5603, RH6023, RH8203, RH6025: 963 passed, 0 failed.
- `scripts/test.sh --project formatter`, filter Cleanup, `ReihitsuFormatterNodeColumnTests`, and the other formatter test classes the merge changes: 516 passed, 0 failed.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Follow-up candidates
_None._
