# A `/** */` comment behind a goto label's colon moves to its own line with a blank line in front

| | |
|---|---|
| Kind | rare shape |
| Component | formatter (line-break and blank-line phases around a documentation-comment trivia behind a labeled statement's colon) |

## Input

```csharp
class C
{
    void M()
    {
        goto J;
        J:/** e */;
    }
}
```

## Output today

```csharp
class C
{
    void M()
    {
        goto J;
        J: /** e */ ;
    }
}
```

The comment documents nothing, so it stays where it is written, like `/* */` (FMT-DOC-003, FMT-DOC-014). Produced with `scripts/format.sh`; stable on a second pass. The blank line this entry was written for is gone.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | issues #1559, #1550 | #2375 |
| 2026-12-24 | doc-comments-behind-code | #2452 |
