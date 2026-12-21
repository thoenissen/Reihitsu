Role: validator
Commit: 2e7437f62394c1e1c339b31164e435e57cf4a352
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet (no install) |
| build-free check | not build-free | `scripts/trace/Directory.Build.props`, `scripts/trace/trace.cs`, `tests/Reihitsu.Tooling.Test/Unit/TraceScriptDeepNestingTests.cs` |
| scripts/test.sh --project architecture | not run | diff is not build-free; architecture tests run in the default set |
| Analyzer self-hosting tests | not run | diff is not build-free; covered by the default run |
| scripts/build.sh | ok | Build succeeded; 0 warnings, 0 errors |
| scripts/test.sh --no-build | failed | Analyzer 17047/0 failed; Formatter 10723/0; Core 1077/0; Cli 639 passed, 0 failed, 1 skipped; ArchitectureTests 331/0; Tooling 497/0; Playground 175/0. Selfhosting is not in the default set |
| line-count rows | ok | 16 passed, 0 failed (`--filter "Name~RH2008|Name~RH2111"`) |
| scripts/test.sh --no-build --project selfhosting (full project, extra step from the lead) | failed | 6934 passed, 1 failed, 0 skipped, 6935 total |

The default run's exit code was 0 (all seven projects green). The full selfhosting run exited 1. The two `BuildConfigurationTests` that failed CI on the previous head are not in the failure list: all 22 `BuildConfigurationTests` pass in this run.

## Failures
- `Reihitsu.SelfHosting.Test.Repository.WorkingDocumentsTests.WorkingDocumentsDirectoryContainsNoFiles` (tests/Reihitsu.SelfHosting.Test/Repository/WorkingDocumentsTests.cs:line 38)

  ```
  Assertion failed. Expected collection to be empty.
  sdd/work/ must be deleted before a pull request is ready, but contains: trace-deep-nesting/00-lead.md, trace-deep-nesting/09-implementer.md, trace-deep-nesting/10-cleaner.md, trace-deep-nesting/timing.log

  expected count: 0
  actual count:   4

  Assert.IsEmpty(files)
  ```

  This assertion reads the working tree of `sdd/work/`. The run's files are still there, and this handover adds `11-validator.md` to that directory, so the assertion stays red until `sdd/work/trace-deep-nesting/` is removed. The lead's plan (`00-lead.md` State) already deletes `sdd/work` before the push. I did not remove anything, and the verdict stays `fail` on the tree as it is now.

## Log
- Default run, full output: /tmp/validator-default.log
- Line-count rows: /tmp/validator-linecount.log
- Full selfhosting project: /tmp/validator-selfhosting.log
- Build: /tmp/validator-build.log
