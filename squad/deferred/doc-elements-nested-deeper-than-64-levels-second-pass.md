# Half-wrapped documentation elements nested deeper than 64 levels need a second formatter run

| | |
|---|---|
| Kind | rare shape |
| Component | formatter documentation-comment phase |

## Input

A documentation comment with 100 elements nested in each other, each half-wrapped; two levels of it:

```csharp
class C
{
    /// <item>a
    /// <item>a
    /// b</item>
    /// b</item>
    int A;
}
```

## Output today

`DocumentationCommentFormattingPhase` stops after `MaximumNormalizationRounds`, 64 rounds. After one `scripts/format.sh` run on 100 levels, 36 elements still have the old shape, and RH8310 reports the nested ones; the second run lays them out, and the third changes nothing. 60 levels need one run. The code fix of RH8310 converges on the input. No code is damaged; no corpus file is known to hold the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | nested-doc-elements | #2523 |
