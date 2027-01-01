Role: validator
Commit: 58064da
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11 SDK already present (11.0.101 at /root/.dotnet), nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Core/ExcludedCodeUtilities.cs, src/Reihitsu.Analyzer.CodeFixes/Rules/Design/RH2005FieldsMustBePrivateCodeFixProvider.cs, tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateConditionalDirectiveTests.cs, tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateNamedAttributeArgumentTests.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free; architecture tests ran in the default run (375 passed) |
| Analyzer self-hosting tests | ok | not run separately; the selfhosting project ran with the filter below (393 passed) |
| scripts/build.sh | ok | Release; 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | per project, see below |
| line-count rows | ok | selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed, 0 skipped |

Per-project results of `scripts/test.sh --no-build --project <p>` (exit code 0 each):

| Project | Passed | Failed | Skipped | Total |
|---|---|---|---|---|
| analyzer | 28570 | 0 | 0 | 28570 |
| formatter | 15568 | 0 | 0 | 15568 |
| core | 1292 | 0 | 0 | 1292 |
| cli | 935 | 0 | 4 | 939 |
| architecture | 375 | 0 | 0 | 375 |
| tooling | 653 | 0 | 0 | 653 |
| playground | 332 | 0 | 0 | 332 |

Lane 1 also ran `scripts/test.sh --no-build --project selfhosting --filter "Name~AnalyzerReportsNoViolationsOnOwnSourceCode|Name~RH2008|Name~RH2111"`: 393 passed, 0 failed, 0 skipped, exit 0. The filter is the one the lead gave, not the full selfhosting project.

All seven default projects ran. None skipped. The 4 skipped cli tests are as the project reports them; the run did not fail on them.

## Failures
None.

## Log
Lane and run logs, outside the repository:
- /tmp/rh2005-build.log (build)
- /tmp/rh2005-analyzer.log, /tmp/rh2005-selfhosting.log (lane 1)
- /tmp/rh2005-formatter.log, /tmp/rh2005-core.log, /tmp/rh2005-cli.log, /tmp/rh2005-architecture.log, /tmp/rh2005-tooling.log, /tmp/rh2005-playground.log (lane 2)
- /tmp/rh2005-linecount.log (line-count rows)
- /tmp/rh2005-lane1.log, /tmp/rh2005-lane2.log (exit codes per command)
Timing log: /home/user/Reihitsu/sdd/work/rh2005-named-attribute-argument/timing.log
