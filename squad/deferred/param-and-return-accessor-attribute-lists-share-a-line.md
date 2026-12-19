# A `param:` and a `return:` accessor attribute list written on separate lines end up on one line

| | |
|---|---|
| Kind | rare shape |
| Component | Formatter, line-break phase: accessor attribute placement (`AttributeTargetFormattingRewriter.TryApplyPlacementToList`, FMT-BREAK-027) |

## Input

```csharp
class C
{
    int P { get; [param: A]
        [return: B]
        set; }
}
```

## Output today

```csharp
class C
{
    int P
    {
        get;
        [param: A] [return: B]
        set;
    }
}
```

FMT-BREAK-027 now states this output: on an owner other than a parameter, a type parameter, or a lambda, the line break behind a `param:` or `typevar:` list is removed whatever token follows it, also a list of another target (specified 2026-12-19, on the lead's decision as a rare shape). Before that it read as if the `return:` list had to start its own line; the placement decides only the gap behind each list, so the gap between two lists of different targets is decided by the first list alone. Stable; no damage. Observed with `scripts/format.sh` on the branch of the run below at `961c4cb`; the run's auditor saw the same output on `main` at `42be213`. No corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-18 | issues #1552, #2059 | #2323 |
| 2026-12-19 | issues #1557, #1131 | #2329 |
