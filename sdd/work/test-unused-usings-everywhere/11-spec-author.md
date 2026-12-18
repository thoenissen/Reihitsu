Role: spec author
Commit: 825674c
Verdict: text written

Repair round 2, worklist: auditor 10, finding #2 alone (decision #12). Finding #1 belongs to the test implementer; no test was touched. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements
_None._ The repair changes only `scripts/README.md`, the paragraph on unused `using` directives. The false clause "The scripts build in Debug" is replaced: since IDE0005 is an `error` in both configurations, a leftover directive stops `build.sh` and `test.sh` (Release by default, `scripts/build.sh` line 20, `scripts/test.sh` line 40) as well as `format.sh` and the script apps, which `dotnet run` builds in Debug (`format.sh` line 52, and the `dotnet run` lines of `apply-fix.sh`, `benchmark.sh`, `compile-fixture.sh`, `lane-check.sh`, `trace.sh`, `trivia-free.sh`, `verify-text-only.sh`). The change doc makes no claim about the scripts' configuration and stays unchanged.

## Examples for the tests
_None._

## Examples checked
_None_ — no example was written. `scripts/lane-check.sh behavior-change --head worktree`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

## Output questions
_None._

## Internal choices
- Kept the clause and corrected it, naming the configuration of each script group, instead of dropping it (the auditor's other option): it keeps the reader's point that `format.sh` is stopped too, and why the configuration does not matter.

## Follow-up candidates
_None._
