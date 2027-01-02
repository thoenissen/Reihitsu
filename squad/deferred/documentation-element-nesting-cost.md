# Formatting time grows quadratically with the nesting depth of documentation elements

| | |
|---|---|
| Kind | rare shape |
| Component | formatter documentation-comment phase |

## Input

A documentation comment with N elements nested in each other, each tag on a line of its own:

```csharp
class C
{
    /// <para>
    /// <para>
    /// Text
    /// </para>
    /// </para>
    int A;
}
```

Nested `<summary>` elements behave the same, also with all tags on one line.

## Output today

The output is right. An audit measured quadratic growth in the phase, 0.13 s for 4,000 nested summaries, about as on `main`. With `scripts/format.sh`, start-up and build check included, 1,000, 2,000, and 4,000 nested `<para>` take 2.5 s, 2.7 s, and 3.3 s, and nested `<summary>` 2.5 s, 3.0 s, and 3.7 s. No code is damaged; no corpus file is known to hold the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | formatter-tag-casing | #2513 |
