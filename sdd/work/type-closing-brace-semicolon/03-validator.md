Role: validator
Commit: 2ad2b9ef1eb66a31333615148f506a23f513fdbd
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (14 C# files, src/Reihitsu.Analyzer.Package/README.MD, plus .resx and sdd/documentation files) |
| scripts/test.sh --project architecture | not run | diff is not build-free; the architecture project ran inside the default run (375 of 375 passed) |
| Analyzer self-hosting tests | not run separately | not a build-free diff; the Analyzer project of the default run covers them (27743 of 27743 passed) |
| scripts/build.sh | ok | Build succeeded, 0 Warning(s), 0 Error(s) |
| scripts/test.sh --no-build | ok | default run, all seven projects green (counts below) |
| line-count rows | not run | replaced by the whole self-hosting project, as the lead asked; that run has one failure (below) |
| scripts/test.sh --no-build --project selfhosting (unfiltered) | failed | Reihitsu.SelfHosting.Test: 8229 passed, 1 failed, 0 skipped, 8230 total |

### Counts per project (default run, --no-build)
| Project | Passed | Failed | Skipped | Total |
|---|---|---|---|---|
| Reihitsu.Analyzer.Test | 27743 | 0 | 0 | 27743 |
| Reihitsu.Formatter.Test | 15513 | 0 | 0 | 15513 |
| Reihitsu.Core.Test | 1292 | 0 | 0 | 1292 |
| Reihitsu.Cli.Test | 934 | 0 | 4 | 938 |
| Reihitsu.ArchitectureTests | 375 | 0 | 0 | 375 |
| Reihitsu.Tooling.Test | 653 | 0 | 0 | 653 |
| Reihitsu.Playground.Test | 332 | 0 | 0 | 332 |

Self-hosting (unfiltered): Reihitsu.SelfHosting.Test 8229 passed, 1 failed, 0 skipped, 8230 total.

## Failures
Reihitsu.SelfHosting.Test.Repository.WorkingDocumentsTests.WorkingDocumentsDirectoryContainsNoFiles

```
  Failed WorkingDocumentsDirectoryContainsNoFiles [16 ms]
  Error Message:
   Assertion failed. Expected collection to be empty.
sdd/work/ must be deleted before a pull request is ready, but contains: type-closing-brace-semicolon/00-lead.md, type-closing-brace-semicolon/01-test-implementer.md, type-closing-brace-semicolon/02-cleaner.md, type-closing-brace-semicolon/timing.log

expected count: 0
actual count:   4

Assert.IsEmpty(files)
  Stack Trace:
     at Reihitsu.SelfHosting.Test.Repository.WorkingDocumentsTests.WorkingDocumentsDirectoryContainsNoFiles() in /home/user/Reihitsu/tests/Reihitsu.SelfHosting.Test/Repository/WorkingDocumentsTests.cs:line 38
```

Note for the lead, not a diagnosis: this run's working folder `sdd/work/type-closing-brace-semicolon/` still exists (it holds this handover too), and the check asserts that `sdd/work/` is empty. The lead's plan already deletes that folder before the pull request is ready. The row is reported as a failure of this tree.

## Log
- Build: /tmp/val-build.log
- Default run: /tmp/val-default.log
- Self-hosting run: /tmp/val-selfhosting.log
- Timing: sdd/work/type-closing-brace-semicolon/timing.log
