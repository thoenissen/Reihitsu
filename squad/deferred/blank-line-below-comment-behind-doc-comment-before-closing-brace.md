# A blank line in front of a closing brace, below an ordinary comment that follows a documentation comment on a statement's line

| | |
|---|---|
| Kind | rare shape |
| Component | the formatter's blank-line phase (FMT-BLANK-007), RH5024 |

## Input

```csharp
class C
{
    void M(int a)
    {
        a++; /** d */ // b

    }
}
```

## Output today

The formatter leaves the code unchanged, blank line included, although RH5024 reports the blank line. Observed with `scripts/format.sh` and `scripts/apply-fix.sh --diagnostics-only RH5024 <fixture-dir>`, the latter under LF and CRLF.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | rh5022-comment-behind-brace | #2442 |
