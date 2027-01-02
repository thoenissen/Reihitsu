# No rule reports the column of a wrapped constraint

| | |
|---|---|
| Kind | rare shape |
| Component | a new rule next to RH5203; RH5128, RH5129, and RH5130 leave the column to the formatter |

## Input

```csharp
internal class C
{
    void M<T>()
        where T : class,
            new()
    {
    }
}
```

## Output today

Not reported (`scripts/apply-fix.sh --diagnostics-only` with RH5129 and RH5203: `no-diagnostic` under LF and CRLF). `scripts/format.sh --dry-run` aligns the constraint:

```csharp
    void M<T>()
        where T : class,
                  new()
```

It damages no user code. No file of `src/` or `thoenissen/Scruffy` holds the shape. `wrapped-attribute-argument-column-unreported.md` holds the same gap for attribute arguments.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-02 | constraints-one-per-line | #2592 |
