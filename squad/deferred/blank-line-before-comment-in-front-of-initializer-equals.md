# A comment line between an accessor list and its initializer's `=` gets a blank line in front of it

| | |
|---|---|
| Kind | rare shape |
| Component | Formatter, blank-line and line-break handling of the gap between a property's accessor list and its initializer |

## Input

```csharp
class C
{
    int G1 { get; set; }
    /* g */
    = 1;
}
```

## Output today

```csharp
class C
{
    int G1 { get; set; }

        /* g */
        = 1;
}
```

A blank line is inserted in front of the comment. No code is lost and the output is stable. Observed with `scripts/format.sh` on the branch of the run below at `961c4cb`; the run's skeptic saw the same output on `main` at `42be213`. No corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-18 | issues #1552, #2059 | #2323 |
