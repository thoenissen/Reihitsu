Role: validator
Commit: 03659bf413ad972845145c84333f3017bd46f318
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet |
| build-free check | not build-free | src/Reihitsu.Tooling/FixtureRunner.cs, tests/Reihitsu.Tooling.Test/Helpers/PeakMemoryScriptRunner.cs, tests/Reihitsu.Tooling.Test/Unit/ApplyFixScriptMemoryTests.cs, tests/Reihitsu.Tooling.Test/Unit/CodeFixRunCommandSweepTests.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; no path under documentation/rules/ |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 24658/0 failed; Formatter 15169/0; Core 1236/0; Cli 930 passed, 4 skipped, 0 failed; ArchitectureTests 368/0; Tooling 642/0; Playground 633/0 |
| line-count rows | ok | SelfHosting filter "Name~RH2008\|Name~RH2111": 16 passed, 0 failed |

## Notes
- The first default run was stopped by the background time limit while the Tooling project was running (the other five projects had passed). It was not a test failure. The full default set was run again once, from start to finish, and that second run is the one reported above. No failure was seen in either run.
- Diff numstat: src/Reihitsu.Tooling/FixtureRunner.cs 28 added, 7 removed; tests add 167 + 125 + 199 lines; scripts/README.md 1 changed. Handover and lead files under sdd/work/apply-fix-memory/ are in the diff as well.
- The line-count rows ran with --no-build against the Release build of this same tree.
- Nothing was pushed. The handover is committed locally with [skip ci].

## Failures
None.

## Log
/root/validator-build.log (build), /root/validator-test2.log (full default run, the reported one), /root/validator-test.log (interrupted first run, kept for reference), /root/validator-linecount.log (line-count rows)
