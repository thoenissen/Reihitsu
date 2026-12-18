Role: validator
Commit: c65ea82e66f809bd41657ec9f2d5605dcd1db92c
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | analyzer 16771 passed; formatter 10298 passed; core 1007 passed; cli 509 passed, 1 skipped, of 510; architecture 302 passed; tooling 404 passed; playground 175 passed; 0 failed |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed. Run because the diff adds lines to test files (RH7101DoNotCombineFieldsCommentAndDirectiveTests.cs, RH7101DoNotCombineFieldsTypeShapeTests.cs, ReihitsuFormatterFieldSplitTests.cs, UnsupportedSyntaxEntryPointTests.cs, and others) |

## Failures
None.

## Log
- /tmp/rh1835-prepare.log
- /tmp/rh1835-build.log
- /tmp/rh1835-test.log
- /tmp/rh1835-linecount.log
