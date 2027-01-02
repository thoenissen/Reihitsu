# No rule reports a wrapped type parameter list

| | |
|---|---|
| Kind | rare shape |
| Component | a new rule next to RH5107 to RH5109, which cover parameter lists |

## Input

```csharp
internal class B<T,
        U, V>
{
}
```

## Output today

Not reported (`scripts/apply-fix.sh --diagnostics-only` with RH5107, RH5108, and RH5109: `no-diagnostic` under LF and CRLF). `scripts/format.sh --dry-run` joins the list:

```csharp
internal class B<T, U, V>;
```

It damages no user code. No file of `src/` or `thoenissen/Scruffy` holds the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-02 | constraints-one-per-line | #2592 |
