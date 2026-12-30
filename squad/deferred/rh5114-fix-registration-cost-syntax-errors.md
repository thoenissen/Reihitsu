# RH5114 fix over many using directives on one line with a syntax error in every gap: the registration may cost quadratic time

| | |
|---|---|
| Kind | rare shape |
| Component | `RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider.TryGetEditablePreviousToken` |

## Input

One line with many using directives and a token that the parser skips in every gap:

```csharp
using System; ) using System.IO; ) using System.Linq; ) using System.Text;
```

No file under `src/` holds the shape; `thoenissen/Scruffy` was not searched.

## Output today

The output is not affected; only the time is. The method reads all diagnostics of the tree for every fix it registers. The cost was not measured for RH5114. The same pattern in a throwaway version of the RH5119 fix took 74 times as long for eight times the input, where linear cost gives about 8.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-30 | extern-alias-own-line | #2551 |
