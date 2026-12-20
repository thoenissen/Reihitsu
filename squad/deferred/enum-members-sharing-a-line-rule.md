# Enum members that share a line: no rule reports them, the formatter splits them

| | |
|---|---|
| Kind | rare shape |
| Component | new Layout rule candidate (next to RH5404, RH5517, RH5110); formatter FMT-BREAK-065 |

## Input

```csharp
enum E
{
    A, B,
    C
}
```

## Output today

No diagnostic: RH5404, RH5517, and RH5110 each report `no-diagnostic` on the input. Whole-document formatting splits the members:

```csharp
enum E
{
    A,
    B,
    C
}
```

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH5404 <fixture-dir>` (likewise RH5517, RH5110) and `scripts/format.sh --dry-run Input.cs`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2283 | #2281 |
