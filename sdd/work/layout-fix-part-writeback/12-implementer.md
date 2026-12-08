Role: implementer
Commit: (this commit)
Verdict: tests pass

My prompt named decision 18 and the failing tests in `10-test-implementer.md`. It carried no suspected cause and no hoped-for verdict. The prompt said what the change was ("carry out decision 18"); decision 18 in `00-lead.md` says the same, and I worked from that.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/TokenLayout.cs` | New `Anchor` (`SyntaxToken`, default none): the token the line is laid out from. | FMT-INDENT-030, FMT-PIPE-035 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/LayoutModel.cs` | `Set`, `SetUnlessPlaced`, and `SetContinuation` keep the layout's anchor, so the last write of a line decides it. `ShiftRange` takes an optional anchor and gives it to every line it places; without one, each line keeps its own anchor. The class summary describes the anchor. | FMT-PIPE-035 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/LayoutComputer.cs` | `SetIfFirstOnLine` now requires the anchor. `AlignDelimitedList` records the opening delimiter as the anchor. | FMT-INDENT-030 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/ListElementAligner.cs` | Records the first element as the anchor. `AlignSeparators` takes the anchor. The continuation fallback records the element's first token. | FMT-INDENT-012, -030 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/*.cs` (17 files) | Every alignment contributor passes the token it measures its column from: argument lists, binary operators and patterns, `is`, the conditional, method chains, initializers, anonymous objects, switch expressions, recursive and parenthesized patterns (`PatternAnchor.GetColumn` now also returns its token), query clauses, base types, generic constraints, the constructor initializer, `case … when`, continuation lines, comments, and the lambda block's `ShiftRange`. No column computation changed. | FMT-INDENT-030 |
| `ArgumentAlignmentContributor.GetElementColumnAnchor` (new private method) | The anchor of a wrapped list is its first element when that element stands directly behind the opening delimiter on its line, and the opening delimiter otherwise. The column is still the delimiter's column + 1, which is that element's column. FMT-PIPE-035 says this list hangs from its first argument. | FMT-INDENT-012, FMT-PIPE-035 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/KeptPartLayout.cs` | The approximation is removed: the nearest earlier written line at or left of the line's column, its line stack, and its delta array. Each later line of a part now reads its anchor from the model. When the anchor is a token of the part in front of the line, the line moves by as many columns as that token: its column as placed, with the joins in front of it, less its written column. Otherwise the line moves by the part's shift. The anchor is kept on the layouts this class writes, so the next sweep and the last pass read it too. The class summary was rewritten. | FMT-PIPE-035 (later lines; line laid out from a joined token) |

## Policy owners

- `rg -n "GetAdjustedColumn\(" src/Reihitsu.Formatter`: `LayoutComputer.GetAdjustedColumn` is the one place a token's placed column is measured. `KeptPartLayout.GetDelta` uses it and keeps no copy.
- `rg -n "TokenLayout\(" src/Reihitsu.Formatter`: the anchor is recorded only where a layout is written (the contributors, `LayoutComputer`, `ListElementAligner`, `KeptPartLayout`). Block and directive indentation record none, because their lines are placed by depth.
- The decision "which token a line hangs from" now has one owner, the contributor that places the line. `KeptPartLayout` no longer predicts it (FC-044, decision 18).

## Production diff size

- This round: `git diff --shortstat` reports 23 files changed, 262 insertions(+), 131 deletions(-). All of it is in `src/Reihitsu.Formatter/Pipeline/Indentation`.
- Run total before this round: 38 files changed, 1506 insertions(+), 63 deletions(-), against `origin/main...HEAD -- src` at 23a4d50c.
- No new type. There is one new property (`TokenLayout.Anchor`), one new optional parameter (`LayoutModel.ShiftRange`), and new required parameters on the internal `SetIfFirstOnLine`, `AlignSeparators`, and `PatternAnchor.GetColumn`.

## Deleted special cases

_N/A._

## Tests run

- `scripts/test.sh --configuration Debug --project formatter`: Failed: 0, Passed: 9093. This includes `ReihitsuFormatterLayoutOnlyModeTests.LineWrittenOneColumnLeftOfAJoinedTokenKeepsItsOffsetToThatToken`.
- `scripts/test.sh --configuration Debug --project analyzer`: Failed: 0, Passed: 14087. This includes the LF and CRLF rows of `RH5101…FixKeepsALineWrittenOneColumnLeftOfTheJoinedTokenOneColumnLeftOfIt`.
- `scripts/test.sh --configuration Debug --project cli`: Failed: 0, Passed: 482, Skipped: 1.
- `scripts/test.sh --configuration Debug --project core`: Failed: 0, Passed: 1003.
- `scripts/test.sh --configuration Debug --project architecture`: Failed: 1, Passed: 281. The failure is `SpecStructureTests.UsesListsExactlyTheReferencedRequirements`: "formatter/pipeline.md: RH5303-005 is referenced but missing from Uses". Commit 23a4d50c (spec author 11) added that reference to `pipeline.md`. This round changes no `sdd/specs` file, so the fix belongs to the spec author.
- `scripts/format.sh` over the changed files: 2 files reformatted.
- `scripts/lane-check.sh behavior-change`: confirmed.

## Disputed tests or scope

- Architecture failure from 23a4d50c, above. It is for the spec author: add `RH5303-005` to the `Uses` row of `formatter/pipeline.md`, or drop the reference.
- Scope: the anchor is recorded by every alignment contributor (17 files), not only the four that the FMT-PIPE-035 examples name (argument, chain, binary operator, lambda). Decision 18 asks for "the anchor token of each line". Each edit only passes a token the contributor already measures from, and no column changed. The formatter and analyzer suites pass unchanged.

## Architecture findings

_None._ This round resolves the finding behind decision 18: `KeptPartLayout` now reads the anchor the contributors record.

## Follow-up candidates

_None._
