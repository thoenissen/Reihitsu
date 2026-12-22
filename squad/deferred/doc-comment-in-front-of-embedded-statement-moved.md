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
        while (a)

            /** d */ x = false;
    }
}
```

Produced with `scripts/format.sh`; stable on a second pass. The comment keeps its text and order; no code is damaged; no corpus hit. Related: `doc-comment-behind-goto-label-colon-moved.md`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | embedded-statement-lines | #2383 |
