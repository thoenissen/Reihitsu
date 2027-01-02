# RH3106 writes the test for a row of a multi-dimensional array inline instead of asking the shared predicate

| | |
|---|---|
| Kind | cleanup |
| Component | `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer` |

## Input

- `src/Reihitsu.Analyzer/Rules/Clarity/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.cs`: the loop that walks from an array initializer to the outermost one tests whether the parent is an array initializer.
- The shared predicate is `ArrayInitializerUtilities.IsRow` in `Reihitsu.Core`.

## Output today

The two agree: both ask whether an array initializer's parent is an array initializer. Checked by reading both.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | issue #2001 | #2571 |
