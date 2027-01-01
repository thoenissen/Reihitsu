Role: cleaner
Commit: 8b0f86f4a04da374841dcfe05c6de5c7f5ab1d81
Verdict: clean

Finding 6 of `21-auditor.md` only, comment change. The prompt carried no suspected cause or hoped-for verdict.

## Comment changed
Summary of `FormatAroundPartsAsync` in `src/Reihitsu.Formatter/ReihitsuFormatter.KeptParts.cs`: "A part that cannot keep its code, such as one with a later line that would start left of the target's line, is laid out as if it were no part, so the target is laid out again without it, until every part that is left keeps its code (FMT-PIPE-035)."

## Formatted
_None._ (`scripts/format.sh --force`: "Formatted 0 of 1 file(s).")

## Warnings resolved
_None._

## Unresolved
_None._

## Checks
- The build inside `scripts/format.sh`: 0 warnings, 0 errors. `scripts/build.sh` and tests were not run (comment-only change).
- `scripts/verify-text-only.sh --base ece80523 --head worktree`, run before the commit: "TEXT-ONLY PROOF: PASS — base=ece80523 head=worktree — 3 changed file(s) (2 non-compiled, 1 C# comment/layout-only); xml-doc impact: 1 file(s)"

## Follow-up candidates
_None._
