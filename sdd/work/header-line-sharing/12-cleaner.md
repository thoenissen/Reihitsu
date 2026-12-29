Role: cleaner
Commit: 3bf9339
Verdict: clean

Repair round 1. The prompt carried no intended fix and no hoped-for verdict. `Commit:` is the tree that was checked.

## thoenissen/Reihitsu#2252

### Formatted
_None._

### Warnings resolved
_None._

### Unresolved
_None._

### Checks
No C# file of this issue changed since 06-cleaner; see *Whole run*.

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

- `scripts/format.sh` over the 2 C# files changed since `bc3d824`: `Formatted 0 of 2 file(s).`
- `scripts/build.sh` (Release): `0 Warning(s)`, `0 Error(s)`.
- Tests, Release, `--no-build`:
  - analyzer `MustFollowPlacementRules|RH5114`: 574 passed, 0 failed.
  - analyzer `Reihitsu.Analyzer.Test.SelfHosting`: 16 passed, 0 failed.
  - architecture, after the last spec edits: 368 passed, 0 failed.
- `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`
