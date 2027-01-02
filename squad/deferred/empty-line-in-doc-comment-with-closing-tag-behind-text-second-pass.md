# The formatter needs two passes for a documentation comment with an empty source line inside and the closing tag behind text

| | |
|---|---|
| Kind | rare shape |
| Component | Formatter, documentation comments (FMT-PIPE-004) |

## Input

```csharp
class C
{
    /// <summary>

    /// x</summary>
    void M()
    {
    }
}
```

## Output today

The first pass removes the empty line, and the second one moves the closing tag to its own line:

```csharp
class C
{
    /// <summary>
    /// x</summary>
    void M()
    {
    }
}
```

```csharp
class C
{
    /// <summary>
    /// x
    /// </summary>
    void M()
    {
    }
}
```

Run with `scripts/format.sh`, twice. No text is lost. No file under `src/` holds the shape; `thoenissen/Scruffy` was not searched.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-28 | excluded-string-region-lines | #2528 |
