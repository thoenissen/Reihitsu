Role: cleaner
Commit: 9ddc5bb
Verdict: clean

Repair round 1: cleaning of the repair, and decision 15 of `00-lead.md`.

## Formatted
_None._ `scripts/format.sh` over the 11 C# files of `git diff --name-only origin/main...HEAD` reported `Formatted 0 of 11 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Comment correction (decision 15)
`.github/workflows/SonarCloud.yml`, the comment above `Sonarscanner begin`, one line; nothing else in the file changed. It now says that the coverage loop of the Test step leaves the tooling tests out, instead of that no test of the workflow runs Reihitsu.Tooling. This matches `scripts/README.md`, *The tooling tests in CI*, the project list of the loop, and the `Test (without Sonar)` step, which runs the default run.

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded.`, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --no-build --project tooling --filter "FullyQualifiedName~TestScript|FullyQualifiedName~ScriptConcurrentBuildTests"`: 143 passed, 0 failed, 0 skipped.
- `scripts/test.sh --no-build --project architecture`: 375 passed, 0 failed, 0 skipped.

## Follow-up candidates
_None._
