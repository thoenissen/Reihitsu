Role: cleaner
Commit: ed3bbbd
Verdict: clean

Run on the tree after the merge of `origin/main`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted

_None._ `scripts/format.sh --check` over the 33 changed C# files (`git diff --name-only origin/main`): 0 of 33 need formatting. Their checksums are unchanged after the build and the tests, so the fixtures are byte-exact.

## Warnings resolved

_None._

## Unresolved

_None._

## Checks

- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `scripts/test.sh --project analyzer --no-build`, filter RH5601, RH6004, RH6005, RH6021, RH7301, RH7302, RH7109, RH8205, RH8304, RH8305, RH8307, RH8402, RH5103, RH5404: Failed 0, Passed 1624
- `scripts/test.sh --project formatter --no-build`, filter `TabReplacement`, `PhaseColumnOwnership`, `PipelineInvariant`, `Documentation`: Failed 0, Passed 2483
- `scripts/test.sh --project core --no-build`: Failed 0, Passed 1226
- `scripts/test.sh --project cost --no-build`, filter `ReportedTabCheck`: Failed 0, Passed 5 (analyzer assembly; the formatter assembly has no match for this filter)

## Follow-up candidates

_None._
