# RH5306: a designation on the line below the closing bracket is not reported

| | |
|---|---|
| Kind | rare shape |
| Component | RH5306 |

## Input

```csharp
return v is [
                1,
                2
            ]
            z;
```

## Output today

RH5306 does not report it. Whole-document formatting joins the designation:

```csharp
return v is [
                1,
                2
            ] z;
```

Observed with `scripts/apply-fix.sh RH5306 <fixture-dir>` and `scripts/format.sh <fixture-dir>`.

## Question

**RH5306 · List patterns should be formatted correctly: a designation below the closing bracket**

Input: as above. Before (`main`): not reported.

After, A: reported, and the fix writes `] z`.

After, B (recommended): unchanged.

Why B: the brackets and the inner patterns, which the rule names, are in place, and the formatter may do more than the rules.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-30 | issue #1272 | #2540 |
