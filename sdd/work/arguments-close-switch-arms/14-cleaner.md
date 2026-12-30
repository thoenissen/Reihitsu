Role: cleaner
Commit: 4c5a99a
Verdict: clean

No intended fix, suspected cause, or hoped-for verdict was in the prompt. This is the run after the second merge of `origin/main` (fe574bc) into the branch. One section covers both issues (thoenissen/Reihitsu#2145, thoenissen/Reihitsu#2144): neither needed a change, and the results belong to the whole tree.

## thoenissen/Reihitsu#2145

Nothing to change; see *Whole run*.

## thoenissen/Reihitsu#2144

Nothing to change; see *Whole run*.

## Whole run

### Formatted

_None._ `scripts/format.sh` over the 18 files of `git diff --name-only origin/main -- '*.cs'`: `Formatted 0 of 18 file(s).`

### Warnings resolved

| Warning | Location | Form-only change |
|---|---|---|

_None._

### Unresolved

_None._

### Checks

- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5101|FullyQualifiedName~RH5102|FullyQualifiedName~RH5106|FullyQualifiedName~RH5117|FullyQualifiedName~RH5118|FullyQualifiedName~WrappedListAnalysisCostTests"`: Passed 495, Failed 0
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH5118|FullyQualifiedName~WrappedListAnalysisCostTests"`: Passed 11, Failed 0 (analyzer assembly; the formatter assembly has no matching test)
- `scripts/test.sh --project architecture`: Passed 368, Failed 0

### Follow-up candidates

_None._
