Role: validator
Commit: af0a11560cff7ec60c3d0b54001dc1c62fa10ee8
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (BlankLineMemberSpacingRewriter.cs, RH5404/RH7101/FieldGroup/DeclaredNameSpacing/FieldDeclarationSplit/ComplexitySamples test files and the new FieldGroupAccessibilityBlankLineTests.cs); non-Markdown paths also changed |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | run per project, see below |
| line-count rows | ok | 16 passed, 0 failed |

Per-project results of the default set (run as one `scripts/test.sh --no-build --project <name>` call per project, four at a time, as the coordinator asked; the set was not run as one sequential call):

| Project | Passed | Failed | Skipped | Total |
|---|---|---|---|---|
| analyzer | 24668 | 0 | 0 | 24668 |
| formatter | 15184 | 0 | 0 | 15184 |
| core | 1236 | 0 | 0 | 1236 |
| cli | 930 | 0 | 4 | 934 |
| architecture | 368 | 0 | 0 | 368 |
| tooling | 637 | 0 | 0 | 637 |
| playground | 633 | 0 | 0 | 633 |

Line-count rows (`--project selfhosting --filter "Name~RH2008|Name~RH2111"`): 16 passed, 0 failed.

The seven projects are the set the `all)` branch of scripts/test.sh defines; Reihitsu.SelfHosting.Test is outside the default run and only the line-count rows of it were run.

## Failures
None.

## Log
Per-project output, outside the repository: /tmp/validator-runs/analyzer.log, formatter.log, core.log, cli.log, architecture.log, tooling.log, playground.log, linecount.log. Build output: /tmp/validator-build.log.
