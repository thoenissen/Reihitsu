Role: validator
Commit: 1842fd3541fffc454aa688cfeacc00c631a03f93
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present, nothing installed |
| build-free check | not build-free | diff touches src/ and tests/ paths |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | Release, 0 errors; see Log |
| scripts/test.sh --no-build | failed | 7 projects: 6 passed, Reihitsu.Analyzer.Test failed (1 test) |
| line-count rows | ok | 16 passed, 0 failed (Reihitsu.SelfHosting.Test) |

Default run per project:
- Reihitsu.Analyzer.Test: Failed 1, Passed 18637, Skipped 0, Total 18638
- Reihitsu.Formatter.Test: Passed 13492, Failed 0, Skipped 0, Total 13492
- Reihitsu.Core.Test: Passed 1126, Failed 0, Skipped 0, Total 1126
- Reihitsu.Cli.Test: Passed 703, Failed 0, Skipped 1, Total 704
- Reihitsu.ArchitectureTests: Passed 367, Failed 0, Skipped 0, Total 367
- Reihitsu.Tooling.Test: Passed 629, Failed 0, Skipped 0, Total 629
- Reihitsu.Playground.Test: Passed 179, Failed 0, Skipped 0, Total 179

## Failures
Reihitsu.Analyzer.Test.Formatter.Formatting.RH6021ColonsMustBeSpacedCorrectlyFormatterTests.VerifyFormatterOutputWithStrayDocumentationCommentBehindColonIsNotReported

Assertion failed. Expected strings to be equal.
Strings have different lengths (expected: 140, actual: 141) and differ at 1 location(s). First difference at index 101.
Formatter output should match the expected fixed code.

expected near: "...nternal class C : B\n{\n    public C()\n        :[[/]]// x\n            base(1)\n    {\n    }\n}"
actual near:   "... class C : B\n{\n    public C()\n        :[[<space>]]/// x\n            base(1)\n    {\n    }..."
difference:    mismatch marked with [[...]]

expected: "internal class B\n{\n    public B(int a)\n    {\n    }\n}\n\ninternal class C : B\n{\n    public C()\n        :/// x\n            base(1)\n    {\n    }\n}"
actual:   "internal class B\n{\n    public B(int a)\n    {\n    }\n}\n\ninternal class C : B\n{\n    public C()\n        : /// x\n            base(1)\n    {\n    }\n}"

Assert.AreEqual(@fixed, formatted)
Stack trace origin: FormatterTestsBase{TAnalyzer}.cs:line 222 via VerifyFormatter, called from RH6021ColonsMustBeSpacedCorrectlyFormatterTests.cs:line 74

## Log
/tmp/validator-build.log (Release build)
/tmp/validator-test.log (default run, --no-build)
/tmp/validator-linecount.log (line-count rows)
