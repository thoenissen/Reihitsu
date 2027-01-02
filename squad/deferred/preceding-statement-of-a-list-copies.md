# Four rules each find the statement in front of a statement with their own code

| | |
|---|---|
| Kind | cleanup |
| Component | RH5019, RH5021, and RH5029 analyzers; RH5103 analyzer and code fix |

## Input

The search for the statement in front of a statement in its list:

- `GetPreviousStatement`, two methods each, in `RH5019YieldStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5021LocalDeclarationsShouldBeFollowedByABlankLineAnalyzer`, and `RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer`
- `AnalyzeStatements` in `RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer`, and `GetPreviousStatement` in its code fix provider

## Output today

The copies of RH5019, RH5021, and RH5029 agree: the direct predecessor in a block or a switch section, an empty statement included. The two of RH5103 agree with each other: they skip empty statements and cover top-level statements too. The two groups differ on purpose, so a shared helper needs both behaviors. Checked by reading the code; the RH5103 tests hold no input on which its analyzer and its fix disagree.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-29 | statement-on-last-line | #2538 |
