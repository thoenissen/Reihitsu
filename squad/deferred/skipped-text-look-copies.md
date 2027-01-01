# The look for text the parser skips in a token's trivia is stated privately in several places

| | |
|---|---|
| Kind | cleanup |
| Component | `HeaderElementGapUtilities`, `TargetAttributePlacementCodeFixProviderBase`, RH3001 code fix, `UsingDirectiveOrderingSafety`, `ReihitsuCodeFixProviderBase`, RH7004 code fix |

## Input

The gap between two tokens, the trailing trivia of the first and the leading trivia of the second:

- `src/Reihitsu.Analyzer/Core/HeaderElementGapUtilities.cs`: private `HoldsSkippedText`
- `src/Reihitsu.Analyzer.CodeFixes/Base/TargetAttributePlacementCodeFixProviderBase.cs`: private `HoldsSkippedText`
- `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3001NotOperatorShouldNotBeUsedCodeFixProvider.cs`: inline, over the gap behind the operator

Both trivia lists of one token:

- `src/Reihitsu.Core/UsingDirectiveOrderingSafety.cs`: inline

The one trivia list that holds a position, asked for every code fix:

- `src/Reihitsu.Analyzer.CodeFixes/Base/ReihitsuCodeFixProviderBase.cs`: `StandsNextToSkippedText`

Every trivia of a whole node:

- `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider.cs`: inline in `TryCreateChanges`, over the using declaration

## Output today

The copies agree on what counts: a trivia of the kind `SkippedTokensTrivia`, nothing else. They differ only in the trivia they look at, as listed. Checked by reading all six.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | issue #2564 | #2574 |
| 2027-01-01 | rh7004-skipped-text-fix | #2580 |
