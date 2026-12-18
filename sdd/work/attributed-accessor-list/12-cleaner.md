Role: cleaner
Commit: 074d5d1 (plus this commit)
Verdict: clean

My prompt carried no intended fix or hoped-for verdict, so I set nothing aside.

## thoenissen/Reihitsu#1552
No change. Finding #2 (below) concerns the shared helper's formatter caller and is recorded under #2059.

## thoenissen/Reihitsu#2059

### Formatted
_None._ `scripts/format.sh` on the 17 changed C# files: "Formatted 0 of 17 file(s)".

### Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| Auditor 09 #2 (stale comment) | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/AttributeTargetFormattingRewriter.cs`, `StandsInOneLineProperty` summary | Summary now says the declaration stands on one line "apart from its attribute lists and from what follows its accessor list, such as an initializer" |

### Unresolved
_None._

### Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project formatter --filter AttributedAccessorListInsideJoinTests`: Passed 6, Failed 0.
- `scripts/verify-text-only.sh --base 074d5d1 --head worktree`: TEXT-ONLY PROOF: PASS (1 changed file, comment/layout-only, trivia: documentation).

### Follow-up candidates
_None._

## Whole run
Clean. The only change is the one summary comment; no compiled behavior moved.
