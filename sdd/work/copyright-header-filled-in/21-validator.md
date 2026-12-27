Role: validator
Commit: 04b2cde00b66fab8f2b87e8482e4dcb97b37831b
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (RH8402 code fix, ConfigurationManager, CopyrightHeaderTemplateResolver, RH0001 and RH8402 tests); also non-Markdown sdd/specs/requirement-ids.txt |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; run as part of the default run |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | see per-project counts below; the first attempt was stopped by the background time limit, not by a test, and the full run was repeated once with the maximum limit |
| line-count rows | ok | 16 passed, 0 failed (`--project selfhosting --filter "Name~RH2008|Name~RH2111"`) |

## Per-project counts (default run, second and complete attempt)
| Project | Passed | Failed | Skipped | Total |
|---|---|---|---|---|
| Reihitsu.Analyzer.Test | 23018 | 0 | 0 | 23018 |
| Reihitsu.Formatter.Test | 14912 | 0 | 0 | 14912 |
| Reihitsu.Core.Test | 1234 | 0 | 0 | 1234 |
| Reihitsu.Cli.Test | 930 | 0 | 4 | 934 |
| Reihitsu.ArchitectureTests | 368 | 0 | 0 | 368 |
| Reihitsu.Tooling.Test | 637 | 0 | 0 | 637 |
| Reihitsu.SelfHosting.Test (line-count rows only) | 16 | 0 | 0 | 16 |

Default run exit code: 0. The four skipped CLI tests are skipped by the suite; they are not failures.

## Failures
None.

## Log
- Default run (complete): /tmp/validator-test2.log
- Default run (first attempt, stopped by the background time limit before the CLI project finished): /tmp/validator-test.log
- Build: /tmp/validator-build.log
- Line-count rows: /tmp/validator-linecount.log
