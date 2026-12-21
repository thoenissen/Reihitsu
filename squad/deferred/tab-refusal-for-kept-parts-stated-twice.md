# The tab refusal for kept parts is stated twice: the shared SHARED-FIX-013 check and RH5110's wider check

| | |
|---|---|
| Kind | cleanup |
| Component | `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` (SHARED-FIX-013; RH5404 and the parameter-list fixes), RH5110 code fix (RH5110-003), `KeptParts.Mark` |

## Input

- `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs`: `HoldsTabInFrontOfALineOfAPart`, which withholds a fix for a tab in front of a later line of a kept part that moves.
- `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider.cs`: `HoldsTabOnFirstLineOfAPartThatSpansLines`, which also withholds the fix for a tab anywhere on the line of a kept part's first token, in front of that token, when the part spans lines.
- `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs`: `Mark`, which records a part's column counting a tab as one column, while tab replacement in the target writes it four wide.

## Output today

The two checks disagree on purpose today: only RH5110 refuses a tab on the first line of a part that starts mid-line. Other layout-only fixes may place the later lines of such a part by a column that counts that tab as one; no such input was traced for a fix other than RH5110, and no corpus file has tab-indented lines. Checked by reading both checks and the RH5110-003 and SHARED-FIX-013 texts.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | issue #2098 | #2376 |
