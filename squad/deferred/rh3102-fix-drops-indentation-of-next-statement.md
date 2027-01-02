# RH3102 fix moves the statement behind an empty statement into the first column

| | |
|---|---|
| Kind | rare shape |
| Component | RH3102 code fix (RH3102-003) |

## Input

```csharp
class C
{
    void M(int i)
    {
        ; i++;
    }
}
```

## Output today

`scripts/apply-fix.sh RH3102 <fixture-dir>` gives (LF and CRLF)

```csharp
class C
{
    void M(int i)
    {
i++;
    }
}
```

Only whitespace is lost, and whole-document formatting restores it. The formatter moves `i++;` onto its own line, so formatted code does not hold the shape. No file of `src/` holds it.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-30 | attribute-list-in-front | #2549 |
| 2027-01-01 | switch-label-own-line, for `; break;` on the line below a `case` label: `break;` lands in the first column | #2572 |
