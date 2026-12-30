Role: cleaner
Commit: d899536
Verdict: clean

No intended fix, suspected cause, or hoped-for verdict was in the prompt. One section covers both issues (thoenissen/Reihitsu#2145, thoenissen/Reihitsu#2144): neither needed a change, and the results belong to the whole tree.

## thoenissen/Reihitsu#2145

Nothing to change; see *Whole run*.

## thoenissen/Reihitsu#2144

Nothing to change; see *Whole run*.

## Whole run

### Formatted

_None._ `scripts/format.sh` over the 18 files of `git diff --name-only origin/main...HEAD -- '*.cs'`: `Formatted 0 of 18 file(s).`

The two-dot diff against `origin/main` (801420c) also lists files that differ only because `origin/main` moved past the merge base (b670827), such as `src/Reihitsu.Tooling/FixtureRunner.cs`; the run did not change them and they were not formatted. `origin/main` is not merged into the branch.

### Warnings resolved

_None._

### Unresolved

_None._

### Checks

- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5101|…~RH5102|…~RH5106|…~RH5117|…~RH5118|…~WrappedListAnalysisCostTests"`: Passed 495, Failed 0
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH5118|FullyQualifiedName~WrappedListAnalysisCostTests"`: Passed 11, Failed 0 (analyzer assembly; the formatter assembly has no matching test)
- `scripts/test.sh --project architecture --filter "FullyQualifiedName~CostTestCategoryTests"`: Passed 7, Failed 0

### Follow-up candidates

_None._
