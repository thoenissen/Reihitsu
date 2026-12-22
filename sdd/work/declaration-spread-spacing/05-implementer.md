Role: implementer
Commit: 9e2d488b
Verdict: tests pass

The prompt carried no intended fix, cause, or hoped-for verdict. Short name: HS = `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing`.

## thoenissen/Reihitsu#2357

### Changes

| File | What changed | Requirement |
|---|---|---|
| HS`/Rules/OpeningBracketSpacingRule.cs` (new) | No space in front of the brackets the requirement lists | FMT-SPACE-043 |
| HS`/Utilities/SpacingPolicy.cs` | The rule behind the `when` operand rule; summary | FMT-SPACE-002 |
| HS`/Rules/ArgumentListSpacingRule.cs` | Summary only: names the owner of an attribute's argument list | FMT-SPACE-043 |
| `sdd/specs/formatter/horizontal-spacing.md`, `sdd/specs/README.md` | `Code owners` and its index row, both new rules | none |
| `sdd/formatter-architecture.md` | The sentence on which joined gaps the spacing phase reads, both new rules | none |

### Policy owners

- Which list a bracket opens, for rank specifiers, indexers, and parameter lists: `rg -n "JoinedGapUtilities" src -g'*.cs'` and `rg -n "ArrayRankSpecifier|IndexerParameterList|ParameterListOpenParen" src/Reihitsu.Formatter`. Owner: `JoinedGapUtilities.GetGap`, which the rule reads (decision 4). `GetGap` asks for the gap behind the left token first; no left token of the test rows shadows a bracket.
- `GetGap` names no attribute argument list, calling-convention list, or fixed-size buffer, because it states the gaps the precheck refuses a comment in. The rule checks these three by node kind.
- A lambda with a return type is in `GetGap`'s parameter-list gap; `LambdaReturnTypeSpacingRule` stands earlier in the order and keeps its one space.

### Deleted special cases

_N/A._

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2358

### Changes

| File | What changed | Requirement |
|---|---|---|
| HS`/Rules/SpreadAndSliceSpacingRule.cs` (new) | One space behind the `..` of a spread and of a slice with a pattern | FMT-SPACE-044 |
| HS`/Utilities/SpacingPolicy.cs` | The rule as the last one; summary | FMT-SPACE-002 |
| HS`/Rules/RangeOperatorSpacingRule.cs` | Summary only: the gap between a spread's and a range's `..` is the new rule's | FMT-SPACE-040 |

### Policy owners

- Which `..` belongs to a spread or a slice with a pattern: `rg -n "SpreadElementSyntax|SlicePatternSyntax|SpreadOrSlice" src/Reihitsu.Formatter`. Owner: `JoinedGapUtilities.GetGap` (`JoinedGap.SpreadOrSlice`), which the rule reads.

### Deleted special cases

_N/A._

### Disputed tests or scope

_None._

### Architecture findings

_None._

### Follow-up candidates

_None._

## Whole run

- Production diff size: 5 files changed, 105 insertions(+), 7 deletions(-). New types: `OpeningBracketSpacingRule`, `SpreadAndSliceSpacingRule`. No new public or shared member.
- Before the change, the handed-over classes failed as `04-test-implementer.md` says: formatter 147 of 1300, analyzer 6 of 446.
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --no-build --project formatter`, filter `FullyQualifiedName~` for `Spacing`, `AnonymousMethodAlignmentTests`, `IndexerParameterListJoinTests`, `SpreadAndSlice`, `UnsupportedTokenAloneGapCommentTests`, `UnsupportedDeclaration`, `UnsupportedJoinedGap`: Failed 0, Passed 2369.
- `scripts/test.sh --configuration Debug --no-build --project analyzer`, filter `FullyQualifiedName~` for `RH3202Express`, `RH5204Ind`, `RH5203Multi`, `RH5305Coll`: Failed 0, Passed 446.
- `scripts/test.sh --configuration Debug --no-build --project architecture`: Failed 0, Passed 331.
- `scripts/format.sh --force` over the two changed HS directories: no change.
- `int a [3];` without `fixed` opens the same node kind as a fixed-size buffer; the CLI skips it as a syntax error, so the rule does not reach it.
