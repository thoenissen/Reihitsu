Role: validator
Commit: cad4a98
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.101 at /root/.dotnet) |
| build-free check | not build-free | Changed under tests/: CSharpCodeFixVerifierTest{TAnalyzer,TCodeFix}.cs, CodeFixWarningWaveCheckTests.cs, WarningWaveDiagnostics.cs |
| scripts/test.sh --project architecture | not run | Not build-free, so the full run applies |
| Analyzer self-hosting tests | not run | Covered by the default run |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16947/16947; Formatter 10638/10638; Core 1007/1007; Cli 639 passed, 1 skipped, 0 failed; ArchitectureTests 331/331; Tooling 485/485; Playground 175/175; SelfHosting 0 failed |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16/16 passed |

## Failures
None.

## Log
/tmp/validator-test.log (default run), /tmp/validator-build.log (build), /tmp/validator-linecount.log (line-count rows), /tmp/validator-prepare.log (prepare)
