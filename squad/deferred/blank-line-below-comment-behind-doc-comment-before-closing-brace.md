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

```csharp
class C
{
    void M(int a)
    {
        a++; /** d */ // b
    }
}
```

The formatter removes the blank line, as RH5024 asks. Produced with `scripts/format.sh`; stable on a second pass.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | rh5022-comment-behind-brace | #2442 |
| 2026-12-24 | doc-comments-behind-code | #2452 |
