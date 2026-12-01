Role: implementer
Commit: 1cf2d98
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/LineBreakDetection.cs` | Deleted the forwarding alias `IsAutoPropertyAccessorList` (M6) and its XML summary (lead decision 8, overriding decision 7). No doc comment pointed at the alias: every remaining `cref` names the Core owner `SyntaxNodeUtilities.IsAutoPropertyAccessorList` or the composite, so no comment needed fixing. `using Reihitsu.Core;` stays, because `ShouldNormalizeAccessorListBraces` still uses it | FC-015 |

## Policy owners
- `rg -n "IsAutoPropertyAccessorList\(" src`: the Core owner `SyntaxNodeUtilities.IsAutoPropertyAccessorList` and the call inside the composite. `RH5047…Analyzer.IsAutoPropertyAccessorList` is private and combines the owner-kind check with the Core call, which is that rule's own question and not a copy. The formatter alias is gone.
- `rg -n "LineBreakDetection\.IsAutoPropertyAccessorList" src tests` finds no matches.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 6 files changed, 103 insertions(+), 321 deletions(-). This round: 1 file, 11 deletions. No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug`: 0 Warning(s), 0 Error(s)
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~LineBreak"`: Passed! Failed: 0, Passed: 1640
- `scripts/test.sh --configuration Debug --project core`: Passed! Failed: 0, Passed: 982
- `scripts/test.sh --configuration Debug --project formatter`: Passed! Failed: 0, Passed: 7806

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
