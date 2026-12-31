Role: validator
Commit: 7db56cf3ad04e157596f03e0f0c1c539a8a26ef3
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | diff changes src/ and tests/ paths (for example src/Reihitsu.Analyzer.CodeFixes/Base/HeaderElementBlankLineCodeFixProviderBase.cs, tests/Reihitsu.Analyzer.Test/Formatting/HeaderElementBlankLineTestsBase{TAnalyzer,TCodeFix}.cs) |
| scripts/test.sh --project architecture | not run | not a build-free diff; architecture ran as part of the default set |
| Analyzer self-hosting tests | not run | not a build-free diff; the rule-page condition does not apply |
| scripts/build.sh | ok | Release, 0 warning(s), 0 error(s), 49.09 s |
| scripts/test.sh --no-build (default set, run per project with --project) | failed | Projects: analyzer 26538 passed / 0 failed; formatter 15608 / 0; core 1271 / 0; cli 930 passed, 4 skipped / 0; playground 332 / 0; architecture 375 / 0; tooling 641 passed / 1 failed (642 total). Selfhosting and cost projects are not in the default set |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed |

Per project, default set (each run through `scripts/test.sh --project <name>`, each project built first with the same prefix):

| Project | Passed | Failed | Skipped |
|---|---|---|---|
| Reihitsu.Analyzer.Test | 26538 | 0 | 0 |
| Reihitsu.Formatter.Test | 15608 | 0 | 0 |
| Reihitsu.Core.Test | 1271 | 0 | 0 |
| Reihitsu.Cli.Test | 930 | 0 | 4 |
| Reihitsu.Playground.Test | 332 | 0 | 0 |
| Reihitsu.ArchitectureTests | 375 | 0 | 0 |
| Reihitsu.Tooling.Test | 641 | 1 | 0 |

Timing lines were appended to sdd/work/header-blank-lines/timing.log with role validator.

## Failures
Reihitsu.Tooling.Test, test `ScriptsStartedAtOnceSucceed` with arguments `("lane-check.sh",["tooling","--base","HEAD","--head","HEAD"],True)` (tests/Reihitsu.Tooling.Test/Unit/ScriptConcurrentBuildTests.cs, line 122):

```
Assertion failed. Expected values to be equal.
TEXT-ONLY PROOF: stand-in report
TEXT-ONLY PROOF: stand-in report
/tmp/ReihitsuToolingTest/225b2cba8df845e3b497dc3a4fafbc66/repository/scripts/lane-check.sh: line 125: printf: write error: Broken pipe

expected: 0
actual:   2
Assert.AreEqual(0, exitCode)
```

This run was not repeated, as the role requires. The failure is reported as it occurred, for the lead to route.

## Log
Full captured output, outside the repository: /tmp/validator/build.log (build), /tmp/validator/analyzer.log, /tmp/validator/formatter.log, /tmp/validator/core.log, /tmp/validator/cli.log, /tmp/validator/playground.log, /tmp/validator/architecture.log, /tmp/validator/tooling.log, /tmp/validator/linecount.log (line-count rows).
