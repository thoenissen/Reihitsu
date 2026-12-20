# RH5011 fix on a `case` or `default` label behind `break;` on the same line: the label's column is stated nowhere

| | |
|---|---|
| Kind | rare shape |
| Component | RH5011 code fix (RH5011-005, SHARED-STMT-007) |

## Input

```csharp
switch (a)
{
    case 0: break; default: break;
}
```

## Output today

```csharp
switch (a)
{
    case 0: break;

    default: break;
}
```

The label moves below a blank line into the column of its sibling label, and keeps `break;` behind it. `case 0: break; case 1: break;` gives the same layout with `case 1:`. RH5011-005 and SHARED-STMT-007 state the column of a moved statement only; no RH5011 test applies the fix to this line.

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh RH5011 <fixture-dir>` (the switch inside a method; `fixed`, 1 iteration, LF and CRLF).

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2289 | #2279 |
