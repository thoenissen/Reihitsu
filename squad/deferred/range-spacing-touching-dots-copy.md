# The range spacing rule restates the shared token-separation decision for touching dots

| | |
|---|---|
| Kind | cleanup |
| Component | `RangeOperatorSpacingRule.TouchesWithADot` and `TokenSeparationUtilities.WouldMergeIntoOneToken` |

## Input

`TouchesWithADot` in `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/RangeOperatorSpacingRule.cs` decides whether a range operator touches a dot of its neighbour; `WouldMergeIntoOneToken` in `src/Reihitsu.Core/TokenSeparationUtilities.cs` now makes the same decision for touching dot tokens.

## Output today

The copies agree on every input that parses: checked by the audit of the run that corrected the shared predicate, which ran `..` followed by `..`, `.5`, `5`, `x` and `^` through both. The rule could ask the shared predicate instead.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | range-dots-join | #2374 |
