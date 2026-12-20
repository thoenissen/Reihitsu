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
        J:

        /** e */;
    }
}
```

Produced with `scripts/format.sh`. Behind a case label the same comment stays on the label's line. The comment keeps its text and order; no corpus hit. A test of the run that added FMT-SPACE-042 (`DocumentationCommentThatAnotherPhaseMovesOffTheLabelsLineKeepsItsGap`) pins this output.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | issues #1559, #1550 | #2375 |
