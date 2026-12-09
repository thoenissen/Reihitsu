Role: implementer
Commit: a4bcd7e
Verdict: tests pass

Scope of this round: decision row 14 of `00-lead.md`, the merge of the two backward argument scans. No test changed, no spec changed.

## thoenissen/Reihitsu#2077

No change in this round.

## thoenissen/Reihitsu#2092

No change in this round.

## thoenissen/Reihitsu#2093

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002TypeArgumentListUtilities.cs` | Deleted `ClosesPrecedingTypeArgumentList`. `WouldJoinTypeArgumentListAcrossArguments` now calls `IsPrecededByOpeningArgument(arguments, index, out var precedingDeclarationEnd) && CanCloseTypeArgumentList(argument, precedingDeclarationEnd)` in its place | RH3002-004 (output unchanged) |

Why the output cannot change: the deleted method walked back from `index - 1` with the same two tests as `IsPrecededByOpeningArgument` (`CanOpenTypeArgumentList` returns the opening argument's `declarationEnd`, `CanContinueTypeArgumentList == false` stops the scan) and then applied `CanCloseTypeArgumentList` to `arguments[index]`. `index` comes from `IndexOf(arguments, argument)`, so `arguments[index]` is `argument`. Every path returns the same value as before, and the calls run in the same order. The XML summary of `WouldJoinTypeArgumentListAcrossArguments` describes behavior, not helper names, so it still holds (FC-031). The method still has a second call to `IsPrecededByOpeningArgument` on the continuing branch. I left it there: caching the first result would add a variable and a branch, delete no lines, and it is not part of row 14.

### Policy owners
`rg -n "CanOpenTypeArgumentList\(arguments\[" src/Reihitsu.Analyzer --glob '*.cs'`: one owner is left, `IsPrecededByOpeningArgument` (line 266).

## Whole run

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 3 files changed, 157 insertions(+), 205 deletions(-). This round: 1 file, 2 insertions(+), 26 deletions(-). No new type or member. One private member was removed.

### Deleted special cases
_N/A._

### Tests run
- `scripts/format.sh` over the changed file: formatted 0 of 1 file(s).
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3002"`: Passed, Failed 0, Passed 469, Total 469.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed, Failed 0, Passed 14381, Total 14381.

### Disputed tests or scope
_None._

### Architecture findings
_None._

### Follow-up candidates
_None._
