Role: validator
Commit: 7ee190f4c35cffc11b8c7b4a18091ca36d76d73d
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present, nothing installed |
| scripts/build.sh | ok | Release build, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 14344/0 failed; Formatter 9144/0; Core 1003/0; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 282/0; Tooling 336/0; Playground 175/0 |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

Note on the tree: HEAD 7ee190f4 is the audited tree fb1ea278 plus two handover commits (`7b683c9d`, `7ee190f4`). The only changed paths since fb1ea278 are `sdd/work/trivia-free-measurement/*.md`, so the compiled tree is identical to the audited one. The full run was still made on this head.

## Failures
None.

## Log
- /tmp/val-prepare.log
- /tmp/val-build.log
- /tmp/val-test.log
- /tmp/val-linecount.log
