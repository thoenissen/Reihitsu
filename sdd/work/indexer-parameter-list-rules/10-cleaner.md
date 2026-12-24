Role: cleaner
Commit: ecbe57f
Verdict: clean

Pass after repair round 1, on the tree with the merge of `origin/main`. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ (`scripts/format.sh` over the 22 existing C# files of `git diff origin/main...HEAD`: 0 of 22 formatted. The one deleted file, `ParameterListParentPolicy.cs`, is left out.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh --no-incremental` (Release, with the severities 1ff316b raised to warning): Build succeeded, 0 Warning(s), 0 Error(s). `scripts/README.md` and the role file name no further check for suggestion findings; the build reports them.
- Analyzer, RH5105 to RH5109 and `ParameterListLayoutCodeFixCostTests`: 800 passed, 0 failed.
- Formatter, `ParameterList` and `LineBreakPhase`: 311 passed, 0 failed.
- Core, `SyntaxNodeUtilities`: 119 passed, 0 failed.

## Follow-up candidates
_None._
