# RH5011 fix on a `case` or `default` label behind `break;` on the same line

| | |
|---|---|
| Kind | rare shape |
| Component | RH5011 code fix (RH5011-010, RH5122-004) |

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

The label moves below a blank line into the column of its sibling label, and keeps `break;` behind it. `case 0: break; case 1: break;` gives the same layout with `case 1:`. RH5011-010 states this layout, with the column RH5122-004 gives a moved label, and RH5011 tests cover it, so nothing is open here any more.

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh RH5011 <fixture-dir>` (the switch inside a method; `fixed`, 1 iteration, LF and CRLF).

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2289 | #2279 |
| 2027-01-01 | switch-label-own-line, which specified the column | #2572 |
