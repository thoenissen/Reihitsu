Role: validator
Commit: f7f20a2d6353f391d7a0d0ade6488392af378001
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 already present at /root/.dotnet; nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Core/ExcludedCodeUtilities.cs, src/Reihitsu.Analyzer.CodeFixes/Rules/Design/RH2005FieldsMustBePrivateCodeFixProvider.cs, tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateConditionalDirectiveTests.cs, tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateNamedAttributeArgumentTests.cs (and sdd/specs/requirement-ids.txt, a non-Markdown path); the full run applies |
| scripts/test.sh --project architecture | not run | full run instead of build-free steps; architecture project also ran in the default set (see below) |
| Analyzer self-hosting tests | ok | part of the analyzer project run (28570 passed) |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | analyzer 28570/28570; formatter 15568/15568; core 1292/1292; cli 935 passed, 4 skipped, 0 failed; architecture 375/375; tooling 653/653; playground 332/332 |
| line-count rows | ok | selfhosting filter "Name~RH2008\|Name~RH2111": 16/16 passed |

Run in two parallel lanes after the single build, as the lead's decision 9 directed. Every command was prefixed with SQUAD_ROLE=validator and REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/rh2005-named-attribute-argument/timing.log.

## Failures
None.

## Log
Build: /tmp/rh2005-validator-build.log
Lane 1 (analyzer, then line-count rows): /tmp/rh2005-lane1-analyzer.log, /tmp/rh2005-lane1-linecount.log
Lane 2 (formatter, core, cli, architecture, tooling, playground): /tmp/rh2005-lane2-formatter.log, /tmp/rh2005-lane2-core.log, /tmp/rh2005-lane2-cli.log, /tmp/rh2005-lane2-architecture.log, /tmp/rh2005-lane2-tooling.log, /tmp/rh2005-lane2-playground.log (combined exit codes in /tmp/rh2005-lane2.log)
