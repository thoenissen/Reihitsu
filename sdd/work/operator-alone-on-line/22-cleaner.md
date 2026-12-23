Role: cleaner
Commit: e0f2d92515d70f6440b05e381cc8c28871d30558 (audited; comment fix on top)
Verdict: clean

No prompt or handover text was used as an intended fix; the new wording was checked against the test class, `SyntaxNodeActionRecorder`, and `LinearCostVerifier`.

## Formatted
_None._ `scripts/format.sh` on the changed file reported `Formatted 0 of 1 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

Finding 2 of handover 21 (not a warning): the summary of `RecordAsync` in the RH5308 cost test no longer says that its assertion catches AD0001. It says that the diagnostics read there do not include it, and that replaying the calls lets an analyzer exception fail the test. Comment text only.

## Unresolved
_None._

## Checks
- `scripts/verify-text-only.sh --base e0f2d92515d70f6440b05e381cc8c28871d30558 --head worktree`: `TEXT-ONLY PROOF: PASS — base=e0f2d92 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)`
- `scripts/build.sh`: `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH5308"`: 3 passed, 0 failed, 0 skipped.

## Follow-up candidates
_None._
