Role: validator
Commit: f8bfb05f58e4a2992321685b0d9265824066952e
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (RH8401 analyzer, code fix, shared utilities, test files, tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs); also sdd/specs/requirement-ids.txt, which is not Markdown |
| scripts/test.sh --project architecture | not run | not build-free |
| Analyzer self-hosting tests | not run | not build-free; covered by the default run's Analyzer.Test project |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | per project below |
| line-count rows | ok | 16 passed, 0 failed, 0 skipped (Reihitsu.SelfHosting.Test, filter Name~RH2008|Name~RH2111) |

Default run, per project (passed / failed / skipped):
- Reihitsu.Analyzer.Test: 22060 / 0 / 0
- Reihitsu.Formatter.Test: 14847 / 0 / 0
- Reihitsu.Core.Test: 1226 / 0 / 0
- Reihitsu.Cli.Test: 704 / 0 / 1
- Reihitsu.ArchitectureTests: 368 / 0 / 0
- Reihitsu.Tooling.Test: 636 / 0 / 0
- Reihitsu.Playground.Test: 627 / 0 / 0

Line-count rows: 16 / 0 / 0.

## Failures
None.

## Log
Default run output: /tmp/rh8401-test.log
Build output: /tmp/rh8401-build.log
Line-count rows output: /tmp/rh8401-linecount.log
Timing: /home/user/Reihitsu/sdd/work/rh8401-documents-nothing/timing.log

Note: HEAD is f8bfb05, one commit past the 2975732 audit the lead recorded in 00-lead.md; the validator ran on f8bfb05 as checked out.
