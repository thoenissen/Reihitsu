Role: validator
Commit: f949809
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet, nothing installed |
| build-free check | not build-free | changed paths under tests/: LineCountSelfHostingTests.cs, BuildConfigurationTests.cs, FormatterSourceCatalog.cs, RepositoryRoot.cs, RepositoryRootTests.cs, SelfHostingSolution.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; no rule page under documentation/rules/ changed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 17057/17057; Formatter 11745/11745; Core 1071/1071; Cli 668 passed, 1 skipped (669); ArchitectureTests 331/331; Tooling 506/506; Playground 175/175. Failed 0 in every project |
| line-count rows | ok | `--no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed, 0 skipped |

Notes:
- The first default run was stopped at its background time limit during the Tooling project, so it was incomplete and is not reported. The default run was then repeated once in full on the same tree, and that complete run is the one reported above.
- `Reihitsu.SelfHosting.Test` is outside the default run by design (scripts/README.md, "The default test run"); its 16 line-count rows are the ones run here.
- The SelfHosting project's other rows were not run, since the validator role does not add projects to the default set.

## Failures
None.

## Log
/tmp/val-test2.log (default run, complete), /tmp/val-linecount.log (line-count rows), /tmp/val-build.log (build), /tmp/val-prepare.log (prepare). Timing log: /home/user/Reihitsu/sdd/work/self-hosting-build-output-root/timing.log
