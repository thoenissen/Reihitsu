# The condition for an accessor list the line-break phase joins is written out in three places

| | |
|---|---|
| Kind | cleanup |
| Component | `AccessorListLayout.Apply` (line-break phase), `PrecheckPhase.FindTriviaInFrontOfAccessorList` (precheck), `RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer` |

## Input

Each of these combines the same two `Reihitsu.Core` predicates, `SyntaxNodeUtilities.IsAutoPropertyAccessorListWithoutInteriorCommentOrDirective` and `SyntaxNodeUtilities.HasAttributedAccessor`, to decide which property or indexer accessor list is a list of plain auto accessors that the line-break phase collapses onto the declaration's line:

- `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/AccessorListLayout.cs`, `Apply`;
- `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.AccessorListGap.cs`, `FindTriviaInFrontOfAccessorList`;
- the RH5408 analyzer.

One Core predicate for "a list the layout joins" would make the precheck's refusal and the layout's collapse agree by construction.

## Output today

The copies agree: the auditor of the run that added the precheck copy traced the layout's collapse branch and the precheck's scope to the same two predicates and the same trivia lists, and the precheck and layout tests of FMT-UNSUP-025 and FMT-BREAK-024 pass together.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-17 | issue #2136 | #2318 |
| 2026-12-18 | issues #1552, #2059 | #2323 |
