Role: implementer
Commit: bb691a1
Verdict: tests pass

## thoenissen/Reihitsu#2120

### Changes

| File | What changed | Requirement |
|---|---|---|
| `JoinedConstructUtilities` | `IsTuple` names a tuple type, so the existing tuple join, its counting, and the node-level facts cover it | FMT-BREAK-100, FMT-BREAK-097 |
| `JoinedConstructLineBreakRewriter` | One element per line for a tuple type that keeps a line break | FMT-BREAK-100 |
| `JoinedGap`, `JoinedGapUtilities` | Two gaps, `FunctionPointerType` and `ArrayBrackets`, stated by `GetTypeInteriorGap`. The precheck gives them no reason of their own, as for `RefTypeKeyword` | FMT-BREAK-102 |
| `ContinuationJoinRewriter` | Joins both gaps, not across trivia, and leaves calling conventions that hold trivia as written | FMT-BREAK-102 |
| `ListElementInteriorJoinRewriter`, `GenericConstraintLineBreakRewriter`, `LineBreakPhase` | Comments only: both rewriters skip the two gaps through `GetGap` | FMT-BREAK-102 |
| `Reihitsu.Core/SyntaxNodeUtilities` | `IsHeadWrapped`: the first and last token of the head stand on different lines | SHARED-JOIN-003 |
| RH5401 and RH5419 analyzers | Report a wrapped head | RH5401-001, RH5419-001 |

### Tests run

- The formatter command of 05, Debug: 116 failed, 387 passed before the change, as 05 states; 503 passed after it.
- The analyzer command of 05, Debug, both issues: 212 failed, 446 passed before; 658 passed after.

## thoenissen/Reihitsu#2124

### Changes

| File | What changed | Requirement |
|---|---|---|
| RH5408 analyzer | Measures the code in front of the initializer's value and behind it, not the value; a comment in the head or inside the value no longer silences the rule | RH5408-001 to RH5408-003, RH5408-005 |
| `SyntaxNodeUtilities.CanJoinSignatureOntoAccessorList` | Lost its one-line condition; only the gap in front of the `{` counts | RH5408-001, RH5408-003 |

### Tests run

The analyzer command above. `--project core --filter "FullyQualifiedName~SyntaxNodeUtilitiesTests"`: 119 passed.

## Whole run

### Cleanup of decision 10

`SyntaxNodeUtilities.IsJoinedAccessorList` is the one statement of "a list the layout joins". `AccessorListLayout.Apply`, `PrecheckPhase.FindTriviaInFrontOfAccessorList`, and the RH5408 analyzer read it. The register entry is deleted.

### Policy owners

- `rg "SyntaxNodeUtilities\.IsJoinedAccessorList" src`: the three readers above; no copy of the condition is left.
- `rg "IsHeadWrapped" src`: RH5401 and RH5419. RH5408 measures from the head through the value in one span, so it needs no separate head check.
- `rg "JoinedGap\.(FunctionPointerType|ArrayBrackets)" src`: stated in `JoinedGapUtilities`, joined in `ContinuationJoinRewriter`.
- `rg "TupleTypeSyntax" src/Reihitsu.Formatter`: the join in `JoinedConstructUtilities`, the layout in `JoinedConstructLineBreakRewriter`, the existing alignment, and an existing spacing rule.

### Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 14 files changed, 167 insertions(+), 61 deletions(-). No new type; two enum members.

### Deleted special cases

_N/A._

### Further tests run

All in Debug, before the commit; `scripts/format.sh` over the 14 files had nothing to change.

- `--project architecture`: 367 passed.
- `--project formatter`, filter `Precheck|Unsupported|LineBreak|Accessor|Join|Constraint`: 8790 passed.
- `--project analyzer`, filter `RH5108|RH5109|RH5308|RH3202|RH5530|RH5531`: 696 passed.
- A throwaway program outside the repository, deleted since:
  - Two sources with tuple, function-pointer, and array types in many positions, with a line break, blank line, comment, or `#if` group put into the gaps: 12312 inputs, 3819 of them refused as unsupported. For the others, a second pass changed nothing, the tokens (braces not compared) and the number of comments and directives were kept, and no such type without a comment or directive kept a line break, brackets with a size apart.
  - Three declarations with runs of tokens removed: 1395 inputs, no `AD0001` from the three analyzers.

### Disputed tests or scope

- Two new public members in `Reihitsu.Core`: `IsHeadWrapped` (two analyzers) and `IsJoinedAccessorList` (decision 10).
- `CanJoinSignatureOntoAccessorList` stays, although only RH5408 calls it: its 13 remaining tests pass unchanged.

### Architecture findings

_None._

### Follow-up candidates

_None._
