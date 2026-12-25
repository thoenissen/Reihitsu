Role: validator
Commit: b0f5dd320f6a9d7b26b8faaa3f0aec9a36b77b64
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.101 at /root/.dotnet) |
| build-free check | not build-free | src/ and tests/ paths changed (2 src files, 9 test files, 2 analyzer test files); no output from the check beyond these paths |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; no rule page under documentation/rules/ changed anyway |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 21450/21450 passed; Formatter 14600/14600; Core 1195/1195; Cli 703 passed, 1 skipped, 0 failed; ArchitectureTests 368/368; Tooling 636/636; Playground 627/627; exit 0 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed (diff adds lines to test files: RH5205 +79, RH5404 +40, DirectiveBelowCommentBlankLineTests +804, HeaderGapDirectiveBlankLineTests +1236, MemberGapDirectiveBlankLineTests +107, SwitchSectionDirectiveBlankLineTests +257, SwitchingAndRestoringDirectiveBlankLineTests +1738, HeaderElementLineStartTests +17, BlankLinePhaseDirectiveGapCostTests +192, DeclarationClosingBraceSemicolonRemovalTests +10) |

Notes: the default run and the line-count rows ran at the same time after the build, on the same checkout, with --no-build for both.

## Failures
None.

## Log
Default run output: /tmp/validator-test-default.log
Line-count rows output: /tmp/validator-linecount.log
Build output: /tmp/validator-build.log
Timing log: /home/user/Reihitsu/sdd/work/pragma-blank-line-placement/timing.log
