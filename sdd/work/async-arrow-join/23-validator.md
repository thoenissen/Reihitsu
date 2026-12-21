Role: validator
Commit: a70b4fb12bbc58e038492525a61125777bbdcbd1
Verdict: pass

Validated tree: audited SHA ceb7f5c47b2894306613c81dfdaf58e4708d9d68 plus sdd/work/ commits only (checked: `git diff --name-only ceb7f5c... HEAD` lists no path outside sdd/work/).

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider.cs, src/Reihitsu.Formatter/Pipeline/LineBreaks/LineBreakPhase.cs, src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/PropertyLayoutLineBreakRewriter.cs, src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Utilities/ExpressionBodiedTransformUtilities.cs, tests/Reihitsu.Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests.cs, tests/Reihitsu.Formatter.Test/Regression/LineBreaks/MemberArrowJoinTests.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | ok | not run as a separate step; the default run's Analyzer project covers its rows, and the line-count run below ran the self-hosting project's rows |
| scripts/build.sh | ok | Release build succeeded; 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 16978/16978 passed; Formatter 10669/10669; Core 1007/1007; Cli 639 passed, 1 skipped (640 total); ArchitectureTests 331/331; Tooling 485/485; Playground 175/175; 0 failed in every project |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed (the diff adds 564 lines to the RH5110 analyzer test file and 790 to MemberArrowJoinTests.cs) |

Note: the default run's output lists seven projects and no SelfHosting project line; the line-count run reported Reihitsu.SelfHosting.Test.dll with 16 passed. The one skipped Cli test is reported as skipped by the run; not diagnosed.

## Failures
None.

## Log
- Build: /tmp/async-build.log
- Default run (--no-build): /tmp/async-test.log
- Line-count rows: /tmp/async-linecount.log
