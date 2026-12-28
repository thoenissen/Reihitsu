Role: validator
Commit: 8b41daf1d8104b94f2ae9590b7928f745f40598e
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider.cs, tests/Reihitsu.Analyzer.Test/Documentation/RH8309XmlDocumentationElementsMustFollowPrescribedOrderUnclosedValueTests.cs |
| scripts/test.sh --project architecture | not run | full run applies to a non-build-free diff |
| Analyzer self-hosting tests | not run | covered by the default run |
| scripts/build.sh | ok | Release, 0 warning(s), 0 error(s) |
| scripts/test.sh --no-build | ok | see per-project results below |
| line-count rows | ok | 16 passed, 0 failed, 0 skipped (Reihitsu.SelfHosting.Test) |

Per-project results of scripts/test.sh --no-build:
- Reihitsu.Analyzer.Test: Passed 23975, Failed 0, Skipped 0, Total 23975
- Reihitsu.Formatter.Test: Passed 14982, Failed 0, Skipped 0, Total 14982
- Reihitsu.Core.Test: Passed 1234, Failed 0, Skipped 0, Total 1234
- Reihitsu.Cli.Test: Passed 930, Failed 0, Skipped 4, Total 934
- Reihitsu.ArchitectureTests: Passed 368, Failed 0, Skipped 0, Total 368
- Reihitsu.Tooling.Test: Passed 637, Failed 0, Skipped 0, Total 637
- Reihitsu.Playground.Test: Passed 633, Failed 0, Skipped 0, Total 633

Notes on the run:
- The run used the tree at 8b41daf. The auditor's audited SHA fd2d132 is an ancestor of HEAD; the commits between them (793c334, 110aa5f, f79214d, 0ac27ba, and later state commits) change only `sdd/work/rh8309-unclosed-quote/00-lead.md` and `16-auditor.md`, so the code under test is the audited code.
- The lead's prompt named the branch head; this run validated that head.

## Failures
None.

## Log
/home/user/rh8309-test-full.log (default run, with exit 0)
/home/user/rh8309-linecount.log (line-count rows)
/tmp/rh8309-build.log (Release build)
