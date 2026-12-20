Role: validator
Commit: 207c2e21566a7b671efd89531547dd00786e1ee8
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present: 11.0.101 at /root/.dotnet/dotnet |
| build-free check | not build-free | changed paths under src/ or tests/ (for example tests/Reihitsu.Analyzer.Test/..., tests/Reihitsu.Tooling.Test/..., scripts/test.sh, .github/workflows/CostTests.yml) |
| scripts/test.sh --project architecture | not run | not build-free: default-run path taken |
| Analyzer self-hosting tests | not run | not build-free: default-run path taken |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release, 52 s) |
| scripts/test.sh --no-build | ok | Analyzer 16,887 passed, 6 m 11 s; Formatter 10,411 passed, 1 m 07 s; Core 1,007 passed, 5 s; Cli 509 passed, 1 skipped, 1 m 11 s; ArchitectureTests 311 passed, 55 s; Tooling 443 passed, 28 s; Playground 175 passed, 6 s. Reihitsu.SelfHosting.Test not in the default run (not run). |
| line-count rows | failed | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 14 passed, 2 failed, 16 total, 28 s. Both failures are the analyzer rows. |
| scripts/test.sh --project cost (extra) | ok | Analyzer.Test 33 passed, 2 m 35 s; Formatter.Test 26 passed, 51 s; total 59 tests, about 3 m 26 s of test time |

## Failures
Fully qualified name: `Reihitsu.SelfHosting.Test.Analyzers.AnalyzerSelfHostingTests.AnalyzerReportsNoViolationsOnOwnSourceCode("RH2008MethodsShouldNotExceedTheLineLimitAnalyzer")`

```
  Failed AnalyzerReportsNoViolationsOnOwnSourceCode ("RH2008MethodsShouldNotExceedTheLineLimitAnalyzer") [26 s]
  Error Message:
   Assertion failed.
Project 'Reihitsu.ArchitectureTests' references undiscovered project '/home/user/Reihitsu/tests/Reihitsu.Playground.Test/Reihitsu.Playground.Test.csproj'.
  Stack Trace:
     at Reihitsu.SelfHosting.Test.Utilities.SelfHostingSolution.GetTransitiveProjectReferences(SelfHostingProject project, IReadOnlyDictionary`2 projectsByFilePath) in /home/user/Reihitsu/tests/Reihitsu.SelfHosting.Test/Utilities/SelfHostingSolution.cs:line 350
   at Reihitsu.SelfHosting.Test.Utilities.SelfHostingSolution.GetCompilationReferences(SelfHostingProject project, IReadOnlyDictionary`2 projectsByFilePath, IDictionary`2 compilationCache, ISet`1 compilationStack, String solutionRoot) in /home/user/Reihitsu/tests/Reihitsu.SelfHosting.Test/Utilities/SelfHostingSolution.cs:line 318
   at Reihitsu.SelfHosting.Test.Utilities.SelfHostingSolution.CreateCompilation(SelfHostingProject project, IReadOnlyDictionary`2 projectsByFilePath, IDictionary`2 compilationCache, ISet`1 compilationStack, String solutionRoot) in /home/user/Reihitsu/tests/Reihitsu.SelfHosting.Test/Utilities/SelfHostingSolution.cs:line 229
   at Reihitsu.SelfHosting.Test.Utilities.SelfHostingSolution.<>c__DisplayClass13_0.<Create>b__1(SelfHostingProject project) in /home/user/Reihitsu/tests/Reihitsu.SelfHosting.Test/Utilities/SelfHostingSolution.cs:line 121
   at Reihitsu.SelfHosting.Test.Utilities.SelfHostingSolution.Create() in /home/user/Reihitsu/tests/Reihitsu.SelfHosting.Test/Utilities/SelfHostingSolution.cs:line 121
   at Reihitsu.SelfHosting.Test.Analyzers.AnalyzerSelfHostingTests.GetViolationsByAnalyzer(CancellationToken cancellationToken) in /home/user/Reihitsu/tests/Reihitsu.SelfHosting.Test/Analyzers/AnalyzerSelfHostingTests.cs:line 86
   at Reihitsu.SelfHosting.Test.Analyzers.AnalyzerSelfHostingTests.AnalyzerReportsNoViolationsOnOwnSourceCode(String analyzerName) in /home/user/Reihitsu/tests/Reihitsu.SelfHosting.Test/Analyzers/AnalyzerSelfHostingTests.cs:line 65
```

Fully qualified name: `Reihitsu.SelfHosting.Test.Analyzers.AnalyzerSelfHostingTests.AnalyzerReportsNoViolationsOnOwnSourceCode("RH2111TypesShouldNotExceedTheLineLimitAnalyzer")`

```
  Failed AnalyzerReportsNoViolationsOnOwnSourceCode ("RH2111TypesShouldNotExceedTheLineLimitAnalyzer") [25 s]
  Error Message:
   Assertion failed.
Project 'Reihitsu.ArchitectureTests' references undiscovered project '/home/user/Reihitsu/tests/Reihitsu.Playground.Test/Reihitsu.Playground.Test.csproj'.
  Stack Trace:
     at Reihitsu.SelfHosting.Test.Utilities.SelfHostingSolution.GetTransitiveProjectReferences(SelfHostingProject project, IReadOnlyDictionary`2 projectsByFilePath) in /home/user/Reihitsu/tests/Reihitsu.SelfHosting.Test/Utilities/SelfHostingSolution.cs:line 350
   (stack continues through the same SelfHostingSolution frames as above)
```

## Log
/tmp/val-build.log (build), /tmp/val-default.log (default run, `--no-build`), /tmp/val-linecount.log (line-count rows), /tmp/val-cost.log (`--project cost`). Timing records: `sdd/work/test-duration/timing.log`.
