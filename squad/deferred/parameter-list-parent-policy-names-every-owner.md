# `ParameterListParentPolicy.IsClosingParenthesisCovered` lists every owner of a parameter list and never returns `false`

| | |
|---|---|
| Kind | cleanup |
| Component | `ParameterListParentPolicy` (Reihitsu.Analyzer), read by RH5105 and RH5106 |

## Input

- `src/Reihitsu.Analyzer/Core/ParameterListParentPolicy.cs`: `IsClosingParenthesisCovered` names 15 kinds of parent; `IsOpeningParenthesisCovered` is the same list without the parenthesized lambda.
- `RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer` and `RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer` ask it after registering for every `ParameterListSyntax`.

RH5107, RH5108, and RH5109 check every `ParameterListSyntax` without such a list.

## Output today

The list names every owner of a `ParameterListSyntax` that Roslyn 5.13 has, checked by reflection over its public types, so the check changes no diagnostic: RH5106 needs no list, and RH5105 only the exception for the lambda.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | rh5108-parameter-list-kinds | #2466 |
