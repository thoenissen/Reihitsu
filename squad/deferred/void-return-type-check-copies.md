# The return type of a documented declaration is judged as `void` in two helpers

| | |
|---|---|
| Kind | cleanup |
| Component | `DocumentationAnalysisUtilities.IsVoidReturnType` and `DocumentationAnalysisUtilities.TryGetNonVoidReturnType` |

## Input

`src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs`: `IsVoidReturnType` and `TryGetNonVoidReturnType` each hold the same `switch` that reads the return type of a method, delegate, operator, or conversion operator, and the same check for the `void` keyword.

## Output today

The copies agree: for these four declaration kinds, exactly one of the two returns `true`, checked by reading both on `main` at `dedcf313`. For any other declaration, both return `false`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | rh8107-owns-void-members | #2460 |
