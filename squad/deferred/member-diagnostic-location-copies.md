# The location of a member's diagnostic is chosen in two helpers

| | |
|---|---|
| Kind | cleanup |
| Component | `OrderingDeclarationUtilities.GetDiagnosticLocation` and RH2004 |

## Input

`src/Reihitsu.Core/OrderingDeclarationUtilities.cs` and `src/Reihitsu.Analyzer/Rules/Design/RH2004AccessModifierMustBeDeclaredAnalyzer.cs`: `GetDiagnosticLocation` in each maps a member declaration to the token its diagnostic stands on, with the same `switch`. The copy in RH2004 is private.

## Output today

The copies agree for every declaration kind both name, checked by reading both on `main` at `92b97eed`. Only the shared helper names the finalizer; the copy in RH2004 falls back to the whole declaration for one.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | exclusive-extension-blocks | #2575 |
