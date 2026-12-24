# A `/** */` comment between a loop header and its embedded statement gets a blank line in front

| | |
|---|---|
| Kind | rare shape |
| Component | formatter, documentation-comment phase (FMT-DOC-001 says it does not decide this position) |

## Input

```csharp
class C
{
    void M(bool a, bool x)
    {
        while (a) /** d */ x = false;
    }
}
```

## Output today

```csharp
class C
{
    void M(bool a, bool x)
    {
        while (a) /** d */
            x = false;
    }
}
```

The comment documents nothing, so it stays where it is written, like `/* */` (FMT-DOC-003, FMT-DOC-014). Produced with `scripts/format.sh`; stable on a second pass. The blank line this entry was written for is gone.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | embedded-statement-lines | #2383 |
| 2026-12-24 | doc-comments-behind-code | #2452 |
