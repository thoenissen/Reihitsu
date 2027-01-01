Role: validator
Commit: 5d4e22c
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 already present at /root/.dotnet |
| build-free check | not build-free | src/ and tests/ paths changed (C# sources, resx, packed README src/Reihitsu.Analyzer.Package/README.MD, tests); rule page documentation/rules/RH5309.md also changed |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free (the full run below covers them) |
| scripts/build.sh | ok | Release; 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | default set, see counts below; exit 0 |
| scripts/test.sh --no-build --project selfhosting | failed | full self-hosting project run as requested: 8069 passed, 1 failed, 8070 total |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed (diff adds lines to test files) |

Counts per test project (default set, `--no-build`):
- Reihitsu.Analyzer.Test: 26861 passed, 0 failed, 0 skipped
- Reihitsu.Formatter.Test: 15462 passed, 0 failed, 0 skipped
- Reihitsu.Core.Test: 1292 passed, 0 failed, 0 skipped
- Reihitsu.Cli.Test: 934 passed, 0 failed, 4 skipped (938 total)
- Reihitsu.ArchitectureTests: 375 passed, 0 failed, 0 skipped
- Reihitsu.Tooling.Test: 653 passed, 0 failed, 0 skipped
- Reihitsu.Playground.Test: 332 passed, 0 failed, 0 skipped
- Reihitsu.SelfHosting.Test (separate run): 8069 passed, 1 failed, 0 skipped (8070 total)

## Failures
Reihitsu.SelfHosting.Test.Repository.WorkingDocumentsTests.WorkingDocumentsDirectoryContainsNoFiles

Error Message:
  Assertion failed. Expected collection to be empty.
  sdd/work/ must be deleted before a pull request is ready, but contains: pattern-combinator-line/00-lead.md, pattern-combinator-line/01-spec-author.md, pattern-combinator-line/02-spec-author.md, pattern-combinator-line/03-skeptic.md, pattern-combinator-line/04-spec-author.md, pattern-combinator-line/05-test-implementer.md, pattern-combinator-line/06-spec-author.md, pattern-combinator-line/07-implementer.md, pattern-combinator-line/08-spec-author.md, pattern-combinator-line/09-cleaner.md, pattern-combinator-line/10-spec-checker.md, pattern-combinator-line/11-spec-author.md, pattern-combinator-line/12-spec-author.md, pattern-combinator-line/13-test-implementer.md, pattern-combinator-line/14-implementer.md, pattern-combinator-line/15-cleaner.md, pattern-combinator-line/16-spec-checker.md, pattern-combinator-line/17-spec-author.md, pattern-combinator-line/18-test-implementer.md, pattern-combinator-line/19-spec-checker.md, pattern-combinator-line/20-auditor.md, pattern-combinator-line/21-spec-author.md, pattern-combinator-line/22-test-implementer.md, pattern-combinator-line/23-implementer.md, pattern-combinator-line/24-cleaner.md, pattern-combinator-line/25-spec-checker.md, pattern-combinator-line/26-auditor.md, pattern-combinator-line/27-spec-author.md, pattern-combinator-line/28-test-implementer.md, pattern-combinator-line/30-spec-checker.md, pattern-combinator-line/31-auditor.md, pattern-combinator-line/32-validator.md, pattern-combinator-line/33-spec-author.md, pattern-combinator-line/34-test-implementer.md, pattern-combinator-line/35-auditor.md, pattern-combinator-line/timing.log
  expected count: 0
  actual count:   36
  Stack Trace: at Reihitsu.SelfHosting.Test.Repository.WorkingDocumentsTests.WorkingDocumentsDirectoryContainsNoFiles() in /home/user/Reihitsu/tests/Reihitsu.SelfHosting.Test/Repository/WorkingDocumentsTests.cs:line 38

## Log
/tmp/val/prepare.log, /tmp/val/build.log, /tmp/val/test.log (default set), /tmp/val/selfhosting.log (full self-hosting project), /tmp/val/linecount.log (line-count rows)
