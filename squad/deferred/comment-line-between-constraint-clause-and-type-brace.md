# A comment line between a type's last constraint clause and its `{`

| | |
|---|---|
| Kind | rare shape |
| Component | RH5110 code fix (RH5110-003, the gap behind the last clause) and whole-document formatting |

## Input

```csharp
class F<T> where T : class
    // c
{
}
```

## Output today

```csharp
class F<T>
    where T : class

// c
{
}
```

Observed with `scripts/apply-fix.sh RH5110 <fixture-dir>` on the branch of PR #2316 at `4703daf`, under LF and CRLF; whole-document formatting gives the same layout. The comment is kept and the result compiles, but a blank line is inserted above it and it moves to column 0.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-13 | fix-scope-p9 (issue #1140) | #2316 |
