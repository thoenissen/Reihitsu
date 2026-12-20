# RH5101 and RH5102 each keep a private copy of the argument-list parts and the fix guard

| | |
|---|---|
| Kind | cleanup |
| Component | RH5101 and RH5102 code fixes; `ConstructPartsCodeFixUtilities` |

## Input

- `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5101FirstArgumentShouldBeOnSameLineCodeFixProvider.cs` and `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5102ArgumentsShouldBeOnSingleOrSeparateLinesCodeFixProvider.cs`: each has a private `GetParts(SyntaxNode argumentList)` and the guard `SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(argumentList) == false && ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart(…, GetParts, keepsLinesAboveParts: true) == false`.
- The parameter-list counterpart has one owner: `ConstructPartsCodeFixUtilities.GetParameterParts` and `MayLayOutParameterList` in `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs`.

## Output today

The copies agree: comparing the two provider files line by line on `main` at `e2e198d0` (`Compare-Object`) shows only the type names, diagnostic IDs, titles, spec tags in a documentation comment, and how the argument list is found from the diagnostic node (`FirstAncestorOrSelf` in RH5101, `as ArgumentListSyntax ?? FirstAncestorOrSelf` in RH5102, which select the same node).

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2305 | #2296 |
