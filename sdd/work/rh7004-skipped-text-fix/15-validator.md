Role: validator
Commit: f200f237f5c354f877c26dc0a04e9a19c89f546b
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present, nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider.cs; tests/Reihitsu.Analyzer.Test/Formatting/RH7004UsingDeclarationsShouldNotBeUsedSkippedTextTests.cs |
| scripts/test.sh --project architecture | not run | not build-free; the architecture project ran in the default set below |
| Analyzer self-hosting tests | not run | not a build-free diff; the default set covers the analyzer package README |
| scripts/build.sh | ok | Release, 0 warning(s), 0 error(s) |
| scripts/test.sh --no-build | ok | analyzer: 28059 passed, 0 failed, 0 skipped; formatter: 15519 passed, 0 failed, 0 skipped; core: 1292 passed, 0 failed, 0 skipped; cli: 934 passed, 0 failed, 4 skipped; architecture: 375 passed, 0 failed, 0 skipped; tooling: 653 passed, 0 failed, 0 skipped; playground: 332 passed, 0 failed, 0 skipped. Run as seven parallel --project calls (analyzer+formatter in one group, the other five in another), covering every project of the default set |
| line-count rows | ok | selfhosting, filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed, 0 skipped. Run because the diff adds 824 lines to a test file |

## Failures
None.

## Log
Build output: /tmp/rh7004-build.log
Per-project test output: /tmp/rh7004-test/<project>.log (analyzer, formatter, core, cli, architecture, tooling, playground); line-count rows: /tmp/rh7004-test/linecount.log
Timing: sdd/work/rh7004-skipped-text-fix/timing.log
