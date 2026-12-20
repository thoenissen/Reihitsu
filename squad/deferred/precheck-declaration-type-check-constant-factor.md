# A parameter list with tens of thousands of parameters: the declaration-type check adds a constant factor to the precheck

| | |
|---|---|
| Kind | rare shape |
| Component | formatter precheck, the FMT-UNSUP-024 check (`PrecheckPhase.DeclarationType.cs`, `FindTriviaInsideDeclarationType` per descendant) |

## Input

One method whose parameter list holds N parameters of type `List<List<Dictionary<int, string>>>`:

```csharp
void M(List<List<Dictionary<int, string>>> p1, /* … */ List<List<Dictionary<int, string>>> pN) { }
```

The longest parameter list in the corpus has 15 parameters.

## Output today

`FindUnsupportedSyntax` on the method, Release, warm, best of three:

| Parameters | Time |
|---|---|
| 15 | under 1 ms |
| 10,000 | 92 ms |
| 20,000 | 180 ms |
| 40,000 | 365 ms |

The growth is linear. The issue measured 96 ms at 20,000 parameters before the check was added and 186 ms with it; the time without the check was not re-measured.

Measured on `main` at `e2e198d0` with a file-based harness that references `Reihitsu.Tooling` and calls `ReihitsuFormatter.FindUnsupportedSyntax`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2304 | #2278 |
