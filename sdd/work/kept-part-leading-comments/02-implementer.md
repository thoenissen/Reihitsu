Role: implementer
Commit: the merge commit "Merge origin/main into claude/determined-planck-f2dywb [skip ci]" (parents dd0ddcb and 94398a0)
Verdict: tests pass

Scope: the `src/` side of the merge of `origin/main` 94398a0 (#2296, #2278) into this run's branch. No test was changed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider.cs` | Conflict resolved: main's shared `GetParameterParts` and `MayLayOutParameterList`, with this branch's `keepsLinesAboveParts: true` | RH5107-003, RH5107-004, SHARED-FIX-013, FMT-PIPE-037 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider.cs` | Same resolution; the branch's private `GetParts` gives way to main's shared `GetParameterParts` | RH5109-003, RH5109-004, SHARED-FIX-013, FMT-PIPE-037 |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs` | main's new `MayLayOutParameterList` calls `HoldsTabInFrontOfALineOfAPart` with this branch's signature (construct, `GetParameterParts`, `keepsLinesAboveParts: true`); its summary names the lines-above check | SHARED-FIX-013, FMT-PIPE-037 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider.cs` | main's new caller of `FormatAroundPartsAsync` passes `keepsLinesAboveParts: true` | RH5105-003, SHARED-FIX-013 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5106ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider.cs` | same | RH5106-003, SHARED-FIX-013 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5108ParameterListMustFollowDeclarationCodeFixProvider.cs` | same | RH5108-003, SHARED-FIX-013 |

### Callers main brought in or changed of the members this PR changed

- `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`: RH5105, RH5106, RH5108 (new under #2296), RH5107, RH5109 (changed). All five pass `keepsLinesAboveParts: true`, as `01-spec-author.md` says SHARED-FIX-013 requires (only RH5303-005 and RH5304-004 opt out).
- `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart`: one new caller, `MayLayOutParameterList` (main), which RH5105–RH5109 all use. It now passes `keepsLinesAboveParts: true`, matching the layout call.
- `KeptParts`, `KeptLinesAbove`, `SyntaxIndentationUtilities`, `ReihitsuFormatter`: main changes none of them and adds no caller of them (`git diff 8a963c3 origin/main -- src` touches none of these files, and no added line names them).
- Auto-merged production files (`JoinedGap`, `JoinedGapUtilities`, `ContinuationJoinRewriter`, `LineBreakListRewriter`, `ListElementInteriorJoinRewriter`, `PrecheckPhase*`): none touches the kept-part or lines-above path. #2278 makes comments and directives inside a declaration head unsupported; the lines above a part are the leading trivia of the part's first token, which no FMT-UNSUP-017/024 gap covers. For RH5105/RH5106/RH5108, RH5105-004/RH5106-004/RH5108-004 withhold every list with a comment or directive first, so the lines-above path cannot change their output; the full test run confirms no interaction.

## Policy owners
`rg -n "GetParameterParts|MayLayOutParameterList|private static IEnumerable<TextSpan> GetParts" src --glob '*.cs'`: the parameter-list parts and offer verdict have one owner each, `ConstructPartsCodeFixUtilities.GetParameterParts` and `ConstructPartsCodeFixUtilities.MayLayOutParameterList` (from main); the branch's private copies in RH5107 and RH5109 are gone.

## Production diff size
`git diff --shortstat origin/main -- src` (working tree before commit): 26 files changed, 813 insertions(+), 238 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug`: Build succeeded, 0 warnings, 0 errors.
- Focused (analyzer project, classes of RH5101–RH5109, RH5303–RH5308, RH5403, RH5404, RH5417, RH3005, and `ParameterListLayoutCodeFixCostTests`): Passed! - Failed: 0, Passed: 2028.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed! - Failed: 0, Passed: 16352.
- `scripts/test.sh --configuration Debug --project formatter`: Passed! - Failed: 0, Passed: 9596.
- `scripts/test.sh --configuration Debug --project core`: Passed! - Failed: 0, Passed: 1007.
- `scripts/test.sh --configuration Debug --project cli`: Passed! - Failed: 0, Passed: 495, Skipped: 1.
- `scripts/test.sh --configuration Debug --project architecture`: Passed! - Failed: 0, Passed: 295.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
