Role: cleaner
Commit: a897d92
Verdict: clean

Repair round 2: cleaning of the repair, and decision 16 of `00-lead.md`.

## Formatted
_None._ `scripts/format.sh` over the 11 C# files of `git diff --name-only origin/main...HEAD` reported `Formatted 0 of 11 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Comment correction (decision 16)
`.github/workflows/ToolingTests.yml`, the head comment above `jobs`; nothing else in the file changed. It now says that the coverage loop of the SonarCloud workflow leaves the tooling tests out, instead of that the workflow does. This matches `scripts/README.md`, *The tooling tests in CI*, the project list of the `Test` step of `SonarCloud.yml`, and its `Test (without Sonar)` step, which runs the default run.

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded.`, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --no-build --project tooling --filter "FullyQualifiedName~TestScript|FullyQualifiedName~ScriptConcurrentBuildTests"`: 143 passed, 0 failed, 0 skipped.
- `scripts/test.sh --no-build --project architecture`: 375 passed, 0 failed, 0 skipped.

## Follow-up candidates
_None._

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 16, which it named as a task.
