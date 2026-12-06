Role: validator
Commit: 7f2010dbea815c04b8030482b47fbde4a574c8eb
Verdict: pass

## thoenissen/Reihitsu#1829

Result for this issue is in `## Whole run`; the build and test runs cover the whole tree, not one issue.

## thoenissen/Reihitsu#2102

Result for this issue is in `## Whole run`; the build and test runs cover the whole tree, not one issue.

## Whole run

Validated tree: 7f2010dbea815c04b8030482b47fbde4a574c8eb. HEAD of the branch was bba97df when the run finished; the two commits after 7f2010d (706a3ae, bba97df) touch only `sdd/work/decl-type-name-join/` files, so no compiled file differs from the validated tree.

| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 already present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | Release build succeeded: 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 13901 passed / 0 failed / 0 skipped; Formatter 8734 / 0 / 0; Core 1003 / 0 / 0; Cli 482 passed / 0 failed / 1 skipped; ArchitectureTests 282 / 0 / 0; Tooling 288 / 0 / 0; Playground 175 / 0 / 0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed / 0 failed / 0 skipped (the diff adds lines to test files) |

## Failures

None.

## Log

Full output outside the repository:
- /tmp/validator-decl/prepare.log
- /tmp/validator-decl/build.log
- /tmp/validator-decl/test.log (default run; exit 0)
- /tmp/validator-decl/linecount.log (line-count rows; exit 0)
