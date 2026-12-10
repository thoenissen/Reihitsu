Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

## thoenissen/Reihitsu#2077
Auditor finding 3 resolved: the `OnSyntaxTree` summary and the class summary of `RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests` are re-wrapped at about 120 characters. Comment only. Findings 1 and 2 are not mine.

## thoenissen/Reihitsu#2092
Covered by Whole run; no per-issue findings.

## thoenissen/Reihitsu#2093
Covered by Whole run; no per-issue findings.

## Whole run

### Formatted
The two re-wrapped files by hand. `scripts/format.sh` over the 6 C# files changed against `origin/main`: "Formatted 0 of 6 file(s)."

### Warnings resolved
_None._

### Unresolved
_None._

### Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3002"`: Passed 472, Failed 0.
- `TEXT-ONLY PROOF: PASS — base=0e364f93 head=worktree — 2 changed file(s) (0 non-compiled, 2 C# comment/layout-only); xml-doc impact: 2 file(s)`

### Follow-up candidates
_None._
