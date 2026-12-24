# The tokens that form a member-access link's operator are stated in two chain models

| | |
|---|---|
| Kind | cleanup |
| Component | Reihitsu.Core `FluentChain` and `FluentChainUtilities`, analyzer core `FluentChainAnalysisHelper` |

## Input

- `src/Reihitsu.Core/FluentChain.cs`: `GetLinkOperatorTokens`, which calls itself the one statement
- `src/Reihitsu.Core/FluentChainUtilities.cs`: `GetLinkOperator`
- `src/Reihitsu.Analyzer/Core/FluentChainAnalysisHelper.cs`: private `GetReceiver`, `IsOperatorStart`, and `IsMemberLink`

## Output today

The copies agree on `.`, `?.`, `!.`, and `!?.`; only the last one knows `->`. Checked by tracing each form through the code; tests pin each form.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | issues #1097, #1098 | #2453 |
