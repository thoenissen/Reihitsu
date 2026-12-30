# The RH5114 and RH5119 code fixes hold the same method that splits a line in front of a directive

| | |
|---|---|
| Kind | cleanup |
| Component | `RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider` and `RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCodeFixProvider` |

## Input

`ApplyCodeFixAsync` in both providers under `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/`: it replaces the gap between the previous token and the directive with a line break and the indentation of the block's first directive.

## Output today

The copies agree, checked by comparing both: they differ only in the directive's type and in how the block's first directive is found. The indentation has one owner, `UsingDirectiveOrderingUtilities.GetLineIndentation`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-30 | extern-alias-own-line | #2551 |
