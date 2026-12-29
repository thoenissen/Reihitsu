Role: cleaner
Commit: 266d285
Verdict: clean

The prompt carried no intended fix and no hoped-for verdict.

## thoenissen/Reihitsu#2252

### Formatted
_None._

### Warnings resolved
_None._

### Unresolved
_None._

### Checks
See *Whole run*.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2251

### Formatted
_None._

### Warnings resolved
_None._

### Unresolved
_None._

### Checks
See *Whole run*.

### Follow-up candidates
_None._

## Whole run

- `scripts/format.sh` over the 13 changed C# files (`git diff --name-only origin/main...HEAD -- '*.cs'`): `Formatted 0 of 13 file(s).`
- `scripts/build.sh` (Release): `0 Warning(s)`, `0 Error(s)`.
- Tests, Release, `--no-build`:
  - analyzer `MustFollowPlacementRules|RH5114`: 569 passed, 0 failed.
  - formatter `LineStartTests|UsingDirective|AttributeList`: 1050 passed, 0 failed.
  - analyzer `Reihitsu.Analyzer.Test.SelfHosting`: 16 passed, 0 failed.
  - architecture: 368 passed, 0 failed.
- `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`
