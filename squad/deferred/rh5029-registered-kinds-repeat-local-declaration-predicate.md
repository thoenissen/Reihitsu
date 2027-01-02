# RH5029's registered statement kinds repeat the kinds the shared local-declaration predicate accepts

| | |
|---|---|
| Kind | cleanup |
| Component | RH5029, `BlankLineSpacingPolicy` (`Reihitsu.Core`) |

## Input

- `src/Reihitsu.Analyzer/Rules/Layout/RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer.cs`: the constructor registers `SyntaxKind.LocalDeclarationStatement` and `SyntaxKind.ExpressionStatement`.
- `src/Reihitsu.Core/BlankLineSpacingPolicy.cs`: `IsLocalDeclaration(StatementSyntax)` accepts a local declaration statement and an expression statement that is a deconstruction declaration (SHARED-BLANK-009).

The two statement kinds are stated in both places; a third kind the predicate starts to accept would not be reported by RH5029 until its registration is updated.

## Output today

The copies agree: both name exactly the two kinds. Checked by reading both files at the run's audited tree; the RH5029 deconstruction tests and the `BlankLineSpacingPolicyTests` pass on it.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | deconstruction-local-declaration | #2378 |
